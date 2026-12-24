using System.Text.RegularExpressions;
using SteamCGUI.Models;
using SteamCGUI.Terminal;

namespace SteamCGUI.Session;

public enum SessionState
{
    Stopped,
    Starting,
    Ready,
    Busy,
    WaitingForInput
}

public enum PromptKind
{
    Password,
    GuardCode
}

public sealed record CommandResult(string Command, IReadOnlyList<string> Lines, string? Error)
{
    public bool Succeeded => Error is null;

    public CommandResult ThrowIfFailed() => Succeeded ? this : throw new InvalidOperationException(Error);
}

public sealed record SessionProgress(string Text, double? Percent);

public sealed partial class SteamSession(SynchronizationContext context) : IDisposable
{
    private const string Prompt = "Steam>";
    private const short Columns = 500;
    private const short Rows = 50;
    private static readonly TimeSpan SettleTime = TimeSpan.FromMilliseconds(350);
    private static readonly TimeSpan SettleLimit = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan EchoLimit = TimeSpan.FromSeconds(3);

    private readonly Lock _sync = new();
    private readonly SemaphoreSlim _commandGate = new(1, 1);
    private readonly SemaphoreSlim _startGate = new(1, 1);
    private readonly HashSet<string> _secrets = [];
    private readonly List<string> _captured = [];
    private PseudoConsoleProcess? _process;
    private TerminalScreen? _screen;
    private System.Threading.Timer? _settle;
    private TaskCompletionSource<bool>? _ready;
    private TaskCompletionSource<bool>? _pending;
    private TaskCompletionSource? _exited;
    private string _command = "";
    private bool _echoSeen;
    private bool _promptSeen;
    private bool _inputRequested;
    private bool _updated;
    private bool _cancelled;
    private DateTime _commandStarted;
    private DateTime _promptTime;
    private string? _password;
    private string? _guardCode;
    private string? _lastAccount;

    public event Action<string>? LineReceived;

    public event Action? StateChanged;

    public event Action<PromptKind>? InputRequested;

    public event Action<SessionProgress>? ProgressChanged;

    public string Executable { get; set; } = "";

    public IReadOnlyList<string> StartupCommands { get; set; } = [];

    public SessionState State { get; private set; }

    public string? Account { get; private set; }

    public string CurrentCommand { get; private set; } = "";

    public bool IsRunning => State != SessionState.Stopped;

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        await _startGate.WaitAsync(cancellationToken);
        try
        {
            if (_process is not null)
            {
                return;
            }

            if (!File.Exists(Executable))
            {
                throw new FileNotFoundException("SteamCMD is not set up. Open Settings to install it or choose an existing copy.");
            }

            for (var attempt = 1; ; attempt++)
            {
                if (await LaunchAsync(cancellationToken))
                {
                    break;
                }

                if (!_updated || attempt == 4)
                {
                    throw new InvalidOperationException("SteamCMD closed before it was ready. Check the console output.");
                }

                Emit("SteamCMD updated itself and is restarting.");
                await Task.Delay(1000, cancellationToken);
            }

            string[] initial = ["@ShutdownOnFailedCommand 0", "@NoPromptForPassword 0", .. StartupCommands];
            foreach (var command in initial)
            {
                await SendAsync(command, cancellationToken);
            }
        }
        finally
        {
            _startGate.Release();
        }
    }

    public async Task<CommandResult> ExecuteAsync(string command, CancellationToken cancellationToken = default)
    {
        command = CommandText.SingleLine(command.Trim());
        if (command.Length == 0)
        {
            throw new FormatException("Enter a command.");
        }

        var parts = CommandText.Split(command);
        if (parts.Count is 3 or 4 && parts[0].ToLowerInvariant() is "login" or "logon" && parts.Count > 2)
        {
            return await LoginAsync(parts[1], parts[2], parts.ElementAtOrDefault(3), cancellationToken);
        }

        await _commandGate.WaitAsync(cancellationToken);
        try
        {
            await StartAsync(cancellationToken);
            return await SendAsync(command, cancellationToken);
        }
        finally
        {
            _commandGate.Release();
        }
    }

    public async Task<CommandResult> LoginAsync(string userName, string? password = null, string? guardCode = null, CancellationToken cancellationToken = default)
    {
        var command = $"login {CommandText.Quote(userName.Trim())}";
        await _commandGate.WaitAsync(cancellationToken);
        try
        {
            await StartAsync(cancellationToken);
            lock (_sync)
            {
                _password = string.IsNullOrEmpty(password) ? null : password;
                _guardCode = string.IsNullOrWhiteSpace(guardCode) ? null : guardCode.Trim();
            }

            return await SendAsync(command, cancellationToken);
        }
        finally
        {
            lock (_sync)
            {
                _password = null;
                _guardCode = null;
            }

            _commandGate.Release();
        }
    }

    public async Task EnsureLoggedInAsync(string? preferredAccount, CancellationToken cancellationToken = default)
    {
        if (Account is not null)
        {
            return;
        }

        var account = _lastAccount ?? (string.IsNullOrWhiteSpace(preferredAccount) ? "anonymous" : preferredAccount);
        (await LoginAsync(account, cancellationToken: cancellationToken)).ThrowIfFailed();
    }

    public void SubmitInput(string text)
    {
        PseudoConsoleProcess? process;
        lock (_sync)
        {
            AddSecret(text);
            process = _process;
        }

        process?.Write(CommandText.SingleLine(text) + "\r");
        SetState(SessionState.Busy);
    }

    public void AddSecret(string? text)
    {
        if (text is { Length: > 3 })
        {
            lock (_sync)
            {
                _secrets.Add(text);
            }
        }
    }

    public async Task CancelAsync()
    {
        var account = Account ?? _lastAccount;
        await KillAsync(true);
        await StartAsync();
        if (account is not null)
        {
            await LoginAsync(account);
        }
    }

    public async Task StopAsync()
    {
        if (State == SessionState.Ready)
        {
            Task exited;
            lock (_sync)
            {
                exited = _exited?.Task ?? Task.CompletedTask;
                _process?.Write("quit\r");
            }

            try
            {
                await exited.WaitAsync(TimeSpan.FromSeconds(8));
                return;
            }
            catch (TimeoutException)
            {
            }
        }

        await KillAsync(false);
    }

    public void Dispose()
    {
        PseudoConsoleProcess? process;
        lock (_sync)
        {
            process = _process;
            _process = null;
            _settle?.Dispose();
        }

        process?.Dispose();
    }

    private async Task KillAsync(bool cancelled)
    {
        Task exited;
        lock (_sync)
        {
            if (_process is null)
            {
                return;
            }

            _cancelled = cancelled;
            exited = _exited?.Task ?? Task.CompletedTask;
            _process.Kill();
        }

        await exited.WaitAsync(TimeSpan.FromSeconds(15));
    }

    private async Task<bool> LaunchAsync(CancellationToken cancellationToken)
    {
        TaskCompletionSource<bool> ready;
        PseudoConsoleProcess process;
        var executable = Path.GetFullPath(Executable);
        lock (_sync)
        {
            _updated = false;
            _cancelled = false;
            _inputRequested = false;
            _promptSeen = false;
            _pending = null;
            _ready = ready = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _exited = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var screen = new TerminalScreen(Columns, Rows);
            screen.LineCompleted += OnLine;
            _screen = screen;
            _settle?.Dispose();
            _settle = new System.Threading.Timer(_ => OnSettled());
            _process = process = PseudoConsoleProcess.Start(executable, "", Path.GetDirectoryName(executable)!, Columns, Rows);
            process.Output += OnOutput;
            process.Exited += code => OnExited(process, code);
        }

        SetState(SessionState.Starting);
        process.BeginRead();
        await using var registration = cancellationToken.Register(process.Kill);
        return await ready.Task.WaitAsync(TimeSpan.FromMinutes(15), cancellationToken);
    }

    private async Task<CommandResult> SendAsync(string command, CancellationToken cancellationToken)
    {
        TaskCompletionSource<bool> pending;
        PseudoConsoleProcess process;
        lock (_sync)
        {
            process = _process ?? throw new InvalidOperationException("SteamCMD is not running.");
            _captured.Clear();
            _command = command;
            _echoSeen = false;
            _promptSeen = false;
            _commandStarted = DateTime.UtcNow;
            _pending = pending = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _settle?.Change(EchoLimit + SettleTime, Timeout.InfiniteTimeSpan);
        }

        CurrentCommand = command;
        SetState(SessionState.Busy);
        process.Write(command + "\r");
        bool completed;
        await using (cancellationToken.Register(process.Kill))
        {
            completed = await pending.Task;
        }

        string[] lines;
        bool cancelled;
        lock (_sync)
        {
            lines = [.. _captured];
            cancelled = _cancelled;
        }

        var name = CommandText.Split(command).FirstOrDefault("").ToLowerInvariant();
        var error = FindError(lines);
        if (!completed)
        {
            if (cancelled || cancellationToken.IsCancellationRequested)
            {
                throw new OperationCanceledException("The command was cancelled.");
            }

            if (name is not ("quit" or "exit" or "runscript"))
            {
                error ??= "SteamCMD closed while running the command.";
            }
        }

        TrackAccount(name, command, lines, ref error);
        CurrentCommand = "";
        if (completed)
        {
            SetState(SessionState.Ready);
        }

        return new CommandResult(command, lines, error);
    }

    private void TrackAccount(string name, string command, string[] lines, ref string? error)
    {
        switch (name)
        {
            case "logoff" or "logout" or "clear_credentials":
                Account = null;
                _lastAccount = null;
                break;
            case "login" or "logon" or "login_offline" or "login_with_pat" or "runscript":
                var confirmed = lines.Any(line => line.Contains("user info...OK", StringComparison.OrdinalIgnoreCase)
                    || line.Contains("Logged in OK", StringComparison.OrdinalIgnoreCase));
                if (!confirmed && !(name == "login_offline" && error is null))
                {
                    if (name != "runscript")
                    {
                        Account = null;
                        error ??= "Steam did not confirm the sign-in. Check the console output.";
                    }

                    break;
                }

                var match = lines.Select(line => AccountPattern().Match(line)).LastOrDefault(result => result.Success);
                Account = match is not null ? match.Groups[1].Value
                    : lines.Any(line => line.Contains("anonymously", StringComparison.OrdinalIgnoreCase)) ? "anonymous"
                    : name is "login" or "logon" or "login_offline" ? CommandText.Split(command).ElementAtOrDefault(1) ?? "anonymous"
                    : "Signed in";
                _lastAccount = Account == "Signed in" ? null : Account;
                error = name == "runscript" ? error : null;
                break;
        }

        if (!IsProcessAlive())
        {
            Account = null;
        }
    }

    private bool IsProcessAlive()
    {
        lock (_sync)
        {
            return _process is not null;
        }
    }

    private static string? FindError(IEnumerable<string> lines) => lines
        .FirstOrDefault(line => ErrorPattern().IsMatch(line))?.Trim();

    private void OnOutput(string text)
    {
        PromptKind? request = null;
        string? automatic = null;
        lock (_sync)
        {
            if (_screen is not { } screen)
            {
                return;
            }

            screen.Write(text);
            var current = screen.CurrentLine;
            var trimmed = current.TrimEnd();
            if (trimmed == Prompt && (_pending is null || _echoSeen))
            {
                MarkPrompt();
            }

            var overdue = _promptSeen && DateTime.UtcNow - _promptTime > SettleLimit;
            if ((_promptSeen || _pending is not null && !_echoSeen) && !overdue)
            {
                _settle?.Change(SettleTime, Timeout.InfiniteTimeSpan);
            }

            ReportProgress(current);
            var prompt = trimmed.StartsWith(Prompt, StringComparison.Ordinal) ? Match.Empty : InputPattern().Match(trimmed);
            if (!prompt.Success)
            {
                _inputRequested = false;
            }
            else if (!_inputRequested)
            {
                _inputRequested = true;
                var kind = trimmed.Contains("password", StringComparison.OrdinalIgnoreCase) ? PromptKind.Password : PromptKind.GuardCode;
                automatic = kind == PromptKind.Password ? _password : _guardCode;
                if (kind == PromptKind.Password)
                {
                    _password = null;
                }
                else
                {
                    _guardCode = null;
                }

                request = kind;
            }
        }

        if (request is not { } requested)
        {
            return;
        }

        if (automatic is not null)
        {
            SubmitInput(automatic);
            return;
        }

        SetState(SessionState.WaitingForInput);
        context.Post(_ => InputRequested?.Invoke(requested), null);
    }

    private void MarkPrompt()
    {
        if (!_promptSeen)
        {
            _promptSeen = true;
            _promptTime = DateTime.UtcNow;
        }
    }

    private void OnLine(string line)
    {
        var text = line;
        var prompted = false;
        while (text.StartsWith(Prompt, StringComparison.Ordinal))
        {
            text = text[Prompt.Length..];
            prompted = true;
        }

        if (_pending is not null && !_echoSeen && text.Trim() == _command)
        {
            _echoSeen = true;
            Emit(Prompt + Redact(text));
            return;
        }

        if (prompted && _pending is not null && _echoSeen)
        {
            MarkPrompt();
        }

        if (text.Contains("Update complete", StringComparison.OrdinalIgnoreCase) || text.Contains("Downloading update", StringComparison.OrdinalIgnoreCase))
        {
            _updated = true;
        }

        text = Redact(text);
        _captured.Add(text);
        ReportProgress(text);
        Emit(text);
    }

    private string Redact(string text)
    {
        foreach (var secret in _secrets)
        {
            text = text.Replace(secret, "[hidden]", StringComparison.Ordinal);
        }

        return text;
    }

    private void ReportProgress(string line)
    {
        SessionProgress? progress = null;
        var update = UpdatePattern().Match(line);
        var bootstrap = BootstrapPattern().Match(line);
        if (update.Success)
        {
            var percent = double.Parse(update.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
            var done = long.Parse(update.Groups[3].Value);
            var total = long.Parse(update.Groups[4].Value);
            progress = total > 0
                ? new SessionProgress($"{update.Groups[1].Value}: {Format.Bytes(done)} of {Format.Bytes(total)}", percent)
                : new SessionProgress(update.Groups[1].Value, null);
        }
        else if (bootstrap.Success)
        {
            progress = new SessionProgress(bootstrap.Groups[2].Value.Trim(), double.Parse(bootstrap.Groups[1].Value));
        }
        else if (line.Contains("Steam Mobile app", StringComparison.OrdinalIgnoreCase) || line.Contains("Waiting for confirmation", StringComparison.OrdinalIgnoreCase))
        {
            progress = new SessionProgress("Approve the sign-in in the Steam Mobile app", null);
        }

        if (progress is not null)
        {
            context.Post(_ => ProgressChanged?.Invoke(progress), null);
        }
    }

    private void OnSettled()
    {
        TaskCompletionSource<bool>? ready = null;
        TaskCompletionSource<bool>? pending = null;
        lock (_sync)
        {
            if (_process is null || _inputRequested)
            {
                return;
            }

            if (_pending is not null)
            {
                if (_promptSeen)
                {
                    pending = _pending;
                    _pending = null;
                }
                else if (!_echoSeen)
                {
                    if (DateTime.UtcNow - _commandStarted > EchoLimit && _screen?.CurrentLine.TrimEnd() == Prompt)
                    {
                        _echoSeen = true;
                        MarkPrompt();
                    }

                    _settle?.Change(SettleTime, Timeout.InfiniteTimeSpan);
                }
            }
            else if (_promptSeen)
            {
                ready = _ready;
                _ready = null;
            }
        }

        if (ready is not null)
        {
            SetState(SessionState.Ready);
            ready.TrySetResult(true);
        }

        pending?.TrySetResult(true);
    }

    private void OnExited(PseudoConsoleProcess process, int code)
    {
        TaskCompletionSource<bool>? ready;
        TaskCompletionSource<bool>? pending;
        TaskCompletionSource? exited;
        lock (_sync)
        {
            if (!ReferenceEquals(_process, process))
            {
                return;
            }

            _screen?.Flush();
            _screen = null;
            _process = null;
            ready = _ready;
            pending = _pending;
            exited = _exited;
            _ready = null;
            _pending = null;
            Account = null;
        }

        process.Dispose();
        Emit($"SteamCMD closed with code {code}.");
        SetState(SessionState.Stopped);
        ready?.TrySetResult(false);
        pending?.TrySetResult(false);
        exited?.TrySetResult();
    }

    private void Emit(string line) => LineReceived?.Invoke(line);

    private void SetState(SessionState state)
    {
        State = state;
        context.Post(_ => StateChanged?.Invoke(), null);
    }

    [GeneratedRegex(@"^\s*(ERROR!|FAILED\b|Command not found)|\b(ERROR|FAILED) \(|^Not logged on|^No subscription", RegexOptions.IgnoreCase)]
    private static partial Regex ErrorPattern();

    [GeneratedRegex(@"Logging in user '([^']+)'", RegexOptions.IgnoreCase)]
    private static partial Regex AccountPattern();

    [GeneratedRegex(@"^(?:[a-z][^""]{0,80})?\b(password|code)[^:""]{0,40}:$", RegexOptions.IgnoreCase)]
    private static partial Regex InputPattern();

    [GeneratedRegex(@"Update state \(0x[0-9a-f]+\) ([^,]+), progress: ([\d.]+) \((\d+) / (\d+)\)", RegexOptions.IgnoreCase)]
    private static partial Regex UpdatePattern();

    [GeneratedRegex(@"^\[\s*(\d+)%\]\s*(.+)$")]
    private static partial Regex BootstrapPattern();
}

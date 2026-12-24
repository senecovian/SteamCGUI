using SteamCGUI.Models;
using SteamCGUI.Pages;
using SteamCGUI.Services;
using SteamCGUI.Session;

namespace SteamCGUI.Forms;

public partial class MainForm : Form
{
    private readonly AppServices _services;
    private readonly Dictionary<ToolStripButton, PageControl> _pages;
    private ToolStripButton _current;
    private PromptDialog? _prompt;
    private bool _closing;

    public MainForm(AppSettings settings)
    {
        InitializeComponent();
        Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!);
        _services = new AppServices(settings, SynchronizationContext.Current!);
        _pages = new Dictionary<ToolStripButton, PageControl>
        {
            [accountNavigation] = accountPage,
            [appsNavigation] = appsPage,
            [appInfoNavigation] = appInfoPage,
            [workshopNavigation] = workshopPage,
            [downloadsNavigation] = downloadsPage,
            [publishNavigation] = publishPage,
            [buildNavigation] = buildPage,
            [commandsNavigation] = commandsPage,
            [variablesNavigation] = variablesPage,
            [scriptsNavigation] = scriptsPage
        };
        foreach (var page in _pages.Values)
        {
            page.Attach(_services);
        }

        consolePanel.Attach(_services);
        workshopPage.QueueRequested += () => Navigate(downloadsNavigation);
        downloadsPage.PageRequested += async address =>
        {
            Navigate(workshopNavigation);
            await workshopPage.OpenAsync(address);
        };
        _services.ScriptLineAdded += _ => Navigate(scriptsNavigation);
        _services.Session.StateChanged += UpdateSession;
        _services.Session.ProgressChanged += UpdateProgress;
        _services.Session.InputRequested += RequestInput;
        _current = FindStartPage();
        ShowPage(_current);
        UpdateSession();
    }

    private async void MainForm_Shown(object? sender, EventArgs e) => await Dialogs.GuardAsync(this, async () =>
    {
        _pages[_current].OnActivated();
        if (!File.Exists(_services.Settings.EffectiveSteamCmdPath) && !SetUpSteamCmd())
        {
            return;
        }

        if (_services.Settings.StartSessionAutomatically)
        {
            await _services.Session.StartAsync();
        }

        if (_services.Settings.SignInAutomatically)
        {
            await _services.Session.EnsureLoggedInAsync(_services.Settings.AccountName);
        }
    });

    private bool SetUpSteamCmd()
    {
        var install = new TaskDialogCommandLinkButton("Download SteamCMD", "Get it from Valve and prepare it");
        var choose = new TaskDialogCommandLinkButton("Use an existing copy", "Choose steamcmd.exe in Settings");
        var page = new TaskDialogPage
        {
            Caption = Application.ProductName,
            Heading = "SteamCMD is not set up yet",
            AllowCancel = true,
            Buttons = { install, choose, TaskDialogButton.Cancel }
        };
        var choice = TaskDialog.ShowDialog(this, page);
        if (choice == install)
        {
            using var dialog = new SetupDialog(_services);
            return dialog.ShowDialog(this) == DialogResult.OK;
        }

        if (choice == choose)
        {
            OpenSettings();
        }

        return File.Exists(_services.Settings.EffectiveSteamCmdPath);
    }

    private void Navigation_Click(object? sender, EventArgs e) => Navigate((ToolStripButton)sender!);

    private void Navigate(ToolStripButton target)
    {
        ShowPage(target);
        _pages[target].OnActivated();
    }

    private void ShowPage(ToolStripButton target)
    {
        _current = target;
        foreach (var (button, page) in _pages)
        {
            button.Checked = button == target;
            page.Visible = button == target;
        }

        UpdateNavigation();
    }

    private void UpdateNavigation()
    {
        ToolStripSeparator? separator = null;
        var hasButton = false;
        foreach (ToolStripItem item in navigationStrip.Items)
        {
            if (item is ToolStripSeparator next)
            {
                next.Available = false;
                separator = hasButton ? next : null;
                continue;
            }

            item.Available = item == _current || IsShown(item);
            if (!item.Available)
            {
                continue;
            }

            separator?.Available = true;
            separator = null;
            hasButton = true;
        }
    }

    private static string PageKey(ToolStripItem item) => (string)item.Tag!;

    private bool IsShown(ToolStripItem item) => !_services.Settings.HiddenPages.Contains(PageKey(item));

    private ToolStripButton FindStartPage() =>
        _pages.Keys.FirstOrDefault(button => PageKey(button) == _services.Settings.StartPage && IsShown(button))
        ?? _pages.Keys.FirstOrDefault(IsShown)
        ?? accountNavigation;

    private void UpdateSession()
    {
        var session = _services.Session;
        stateLabel.Text = session.State switch
        {
            SessionState.Starting => "Starting SteamCMD",
            SessionState.WaitingForInput => "Waiting for your input",
            SessionState.Busy => $"Running {session.CurrentCommand.Split(' ')[0]}",
            var state => state.ToString()
        };
        accountLabel.Text = session.Account switch
        {
            null => "Not signed in",
            "anonymous" => "Signed in anonymously",
            var account => $"Signed in as {account}"
        };
        startButton.Enabled = session.State == SessionState.Stopped;
        stopButton.Enabled = session.IsRunning;
        cancelButton.Enabled = session.State is SessionState.Busy or SessionState.WaitingForInput;
        var busy = session.State is SessionState.Starting or SessionState.Busy;
        progressBar.Visible = busy;
        progressBar.Style = ProgressBarStyle.Marquee;
        if (!busy)
        {
            progressLabel.Text = "";
        }

        if (session.State != SessionState.WaitingForInput)
        {
            _prompt?.Close();
        }
    }

    private void UpdateProgress(SessionProgress progress)
    {
        progressLabel.Text = progress.Text;
        progressBar.Style = progress.Percent is null ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
        if (progress.Percent is { } percent)
        {
            progressBar.Value = (int)Math.Clamp(percent, 0, 100);
        }
    }

    private void RequestInput(PromptKind kind)
    {
        if (_prompt is not null || _closing)
        {
            return;
        }

        using var prompt = new PromptDialog(kind);
        _prompt = prompt;
        var result = prompt.ShowDialog(this);
        _prompt = null;
        if (_services.Session.State == SessionState.WaitingForInput)
        {
            _services.Session.SubmitInput(result == DialogResult.OK ? prompt.Input : "");
        }
    }

    private async void StartButton_Click(object? sender, EventArgs e) => await Dialogs.GuardAsync(this, () => _services.Session.StartAsync());

    private async void StopButton_Click(object? sender, EventArgs e) => await Dialogs.GuardAsync(this, async () =>
    {
        _services.Downloads.Cancel();
        await _services.Session.StopAsync();
    });

    private async void CancelButton_Click(object? sender, EventArgs e) => await Dialogs.GuardAsync(this, async () =>
    {
        _services.Downloads.StopAfterCurrent();
        await _services.Session.CancelAsync();
    });

    private void ConsoleButton_CheckedChanged(object? sender, EventArgs e) => splitContainer.Panel2Collapsed = !consoleButton.Checked;

    private void SettingsButton_Click(object? sender, EventArgs e) => OpenSettings();

    private void OpenSettings()
    {
        var theme = _services.Settings.Theme;
        using var dialog = new SettingsDialog(_services, [.. _pages.Keys.Select(button => new PageOption(PageKey(button), button.Text!))]);
        dialog.ShowDialog(this);
        if (IsShown(_current))
        {
            UpdateNavigation();
        }
        else
        {
            Navigate(FindStartPage());
        }

        if (_services.Settings.Theme != theme)
        {
            Dialogs.ShowInformation(this, "The new theme is used the next time SteamCGUI starts.");
        }
    }

    private void AboutButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new AboutDialog();
        dialog.ShowDialog(this);
    }

    private async void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_closing)
        {
            return;
        }

        if (e.CloseReason == CloseReason.WindowsShutDown)
        {
            _closing = true;
            _services.Downloads.SaveQueue();
            _services.SaveSettings();
            _services.Dispose();
            return;
        }

        e.Cancel = true;
        var session = _services.Session;
        if (!scriptsPage.ConfirmDiscard()
            || session.State == SessionState.Busy && !Dialogs.Confirm(this, "SteamCMD is still working. Stop it and close?", "Close"))
        {
            return;
        }

        _closing = true;
        Enabled = false;
        _services.Downloads.Cancel();
        try
        {
            await session.StopAsync();
        }
        catch (TimeoutException)
        {
        }

        _services.Downloads.SaveQueue();
        _services.SaveSettings();
        _services.Dispose();
        BeginInvoke(Close);
    }
}

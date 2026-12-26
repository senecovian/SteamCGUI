using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;
using SteamCGUI.Models;
using SteamCGUI.Session;

namespace SteamCGUI.Services;

public sealed partial class DownloadManager(SteamSession session, SteamWeb web, AppSettings settings)
{
    private CancellationTokenSource? _cancellation;
    private bool _stopAfterCurrent;

    public ObservableCollection<QueueItem> Queue { get; } = new(JsonFile.Read<List<QueueItem>>(AppPaths.Queue).Select(Reset));

    public ObservableCollection<LibraryItem> Library { get; } = new(JsonFile.Read<List<LibraryItem>>(AppPaths.Library));

    public bool IsRunning => _cancellation is not null;

    public QueueItem? Current { get; private set; }

    public int Succeeded { get; private set; }

    public int Failed { get; private set; }

    public event Action? StateChanged;

    public static IReadOnlyList<string> ParseIds(string text) =>
        [.. LinkPattern().Matches(text).Select(match => match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value).Distinct()];

    public async Task<int> AddAsync(IEnumerable<WorkshopDetails> details, uint fallbackAppId)
    {
        var added = 0;
        foreach (var detail in details)
        {
            if (detail.IsCollection || Queue.Any(item => item.Id == detail.Id))
            {
                continue;
            }

            var appId = detail.AppId != 0 ? detail.AppId : fallbackAppId;
            Queue.Add(new QueueItem
            {
                Id = detail.Id,
                AppId = appId,
                Title = detail.Title.Length > 0 ? detail.Title : detail.Id,
                Game = appId == 0 ? "" : await web.GetGameNameAsync(appId),
                Size = detail.Size,
                Updated = detail.Updated,
                Error = appId == 0 ? "Set the game App ID first" : ""
            });
            added++;
        }

        SaveQueue();
        return added;
    }

    public async Task RunAsync()
    {
        if (IsRunning)
        {
            return;
        }

        using var cancellation = new CancellationTokenSource();
        _cancellation = cancellation;
        _stopAfterCurrent = false;
        Succeeded = 0;
        Failed = 0;
        StateChanged?.Invoke();
        try
        {
            while (!_stopAfterCurrent && Queue.FirstOrDefault(item => item.Status == QueueStatus.Ready && item.AppId != 0) is { } item)
            {
                Current = item;
                StateChanged?.Invoke();
                await session.EnsureLoggedInAsync(settings.AccountName, cancellation.Token);
                await DownloadAsync(item, cancellation.Token);
                if (item.Status == QueueStatus.Failed)
                {
                    Failed++;
                }
                else
                {
                    Succeeded++;
                }
            }
        }
        finally
        {
            _cancellation = null;
            Current = null;
            SaveQueue();
            StateChanged?.Invoke();
        }
    }

    public void StopAfterCurrent() => _stopAfterCurrent = true;

    public void Cancel()
    {
        _stopAfterCurrent = true;
        _cancellation?.Cancel();
    }

    public void RetryFailed()
    {
        foreach (var item in Queue.Where(item => item.Status == QueueStatus.Failed))
        {
            Reset(item);
            item.NotifyChanged();
        }

        SaveQueue();
    }

    public void Remove(IEnumerable<QueueItem> items)
    {
        foreach (var item in items.Where(item => item.Status is QueueStatus.Ready or QueueStatus.Failed).ToArray())
        {
            Queue.Remove(item);
        }

        SaveQueue();
    }

    public void Move(QueueItem item, int offset)
    {
        var index = Queue.IndexOf(item);
        var target = index + offset;
        if (index < 0 || target < 0 || target >= Queue.Count)
        {
            return;
        }

        Queue.Move(index, target);
        SaveQueue();
    }

    public void Sort(string property, bool descending)
    {
        Func<QueueItem, IComparable> key = property switch
        {
            nameof(QueueItem.Game) => item => item.Game,
            nameof(QueueItem.AppId) => item => item.AppId,
            nameof(QueueItem.Id) => item => ulong.TryParse(item.Id, out var id) ? id : 0UL,
            nameof(QueueItem.Size) => item => item.Size,
            nameof(QueueItem.StatusText) => item => item.StatusText,
            _ => item => item.Title
        };
        QueueItem[] sorted = descending ? [.. Queue.OrderByDescending(key)] : [.. Queue.OrderBy(key)];
        for (var index = 0; index < sorted.Length; index++)
        {
            Queue.Move(Queue.IndexOf(sorted[index]), index);
        }

        SaveQueue();
    }

    public async Task SetAppAsync(IEnumerable<QueueItem> items, uint appId)
    {
        var name = await web.GetGameNameAsync(appId);
        foreach (var item in items.Where(item => item.Status is QueueStatus.Ready or QueueStatus.Failed))
        {
            item.AppId = appId;
            item.Game = name;
            Reset(item);
            item.NotifyChanged();
        }

        SaveQueue();
    }

    public async Task<int> CheckUpdatesAsync()
    {
        var details = (await web.GetDetailsAsync(Library.Select(item => item.Id))).ToDictionary(detail => detail.Id);
        foreach (var item in Library)
        {
            if (details.TryGetValue(item.Id, out var detail) && detail.Error is null)
            {
                item.UpdateAvailable = detail.Updated > item.Updated;
                item.NotifyChanged();
            }
        }

        SaveLibrary();
        return Library.Count(item => item.UpdateAvailable);
    }

    public void SaveQueue() => JsonFile.Write(AppPaths.Queue, Queue.ToList());

    public void SaveLibrary() => JsonFile.Write(AppPaths.Library, Library.ToList());

    private async Task DownloadAsync(QueueItem item, CancellationToken cancellationToken)
    {
        SetStatus(item, QueueStatus.Downloading);
        try
        {
            string? source = null;
            var error = "";
            for (var attempt = 1; attempt <= Math.Max(1, settings.DownloadAttempts) && source is null; attempt++)
            {
                var suffix = settings.ValidateWorkshopDownloads ? " validate" : "";
                var result = await session.ExecuteAsync($"workshop_download_item {item.AppId} {item.Id}{suffix}", cancellationToken);
                var success = result.Lines.Select(line => SuccessPattern().Match(line)).FirstOrDefault(match => match.Success);
                if (success is not null)
                {
                    source = success.Groups[1].Value;
                    break;
                }

                error = Explain(result.Error ?? "SteamCMD did not report a finished download.");
                if (!TransientPattern().IsMatch(error))
                {
                    break;
                }

                await Task.Delay(TimeSpan.FromSeconds(3 * attempt), cancellationToken);
                await session.EnsureLoggedInAsync(settings.AccountName, cancellationToken);
            }

            if (source is null)
            {
                SetStatus(item, QueueStatus.Failed, error);
                return;
            }

            SetStatus(item, QueueStatus.Saving);
            var existing = Library.FirstOrDefault(entry => entry.Id == item.Id);
            var path = await Task.Run(() => Save(item, source, existing?.Path), CancellationToken.None);
            var entry = existing ?? new LibraryItem { Id = item.Id };
            entry.AppId = item.AppId;
            entry.Title = item.Title;
            entry.Game = item.Game;
            entry.Path = path;
            entry.Size = item.Size;
            entry.Updated = item.Updated;
            entry.Downloaded = DateTime.Now;
            entry.UpdateAvailable = false;
            if (existing is null)
            {
                Library.Add(entry);
            }
            else
            {
                entry.NotifyChanged();
            }

            SaveLibrary();
            Queue.Remove(item);
            SaveQueue();
        }
        catch (OperationCanceledException)
        {
            SetStatus(item, QueueStatus.Ready);
            throw;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            SetStatus(item, QueueStatus.Failed, exception.Message);
        }
    }

    private string Save(QueueItem item, string source, string? existing)
    {
        if (string.IsNullOrWhiteSpace(settings.DownloadFolder))
        {
            return source;
        }

        var name = settings.UseTitlesForFolders ? $"{SafeName(item.Title)} ({item.Id})" : item.Id;
        var target = Path.Combine(settings.DownloadFolder, item.AppId.ToString(), name);
        if (Path.Exists(target) && !target.Equals(existing, StringComparison.OrdinalIgnoreCase))
        {
            throw new IOException($"The destination already exists: {target}");
        }

        var staging = target + ".partial";
        if (Directory.Exists(staging))
        {
            Directory.Delete(staging, true);
        }

        FileSystem.CopyDirectory(source, staging);
        if (Directory.Exists(target))
        {
            Directory.Delete(target, true);
        }

        Directory.Move(staging, target);
        return target;
    }

    private void SetStatus(QueueItem item, QueueStatus status, string error = "")
    {
        item.Status = status;
        item.Error = error;
        item.NotifyChanged();
    }

    private static QueueItem Reset(QueueItem item)
    {
        item.Status = QueueStatus.Ready;
        item.Error = item.AppId == 0 ? "Set the game App ID first" : "";
        return item;
    }

    private static string SafeName(string title)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var name = new string([.. title.Select(character => invalid.Contains(character) ? '_' : character)]).Trim(' ', '.');
        return name.Length > 80 ? name[..80].Trim() : name;
    }

    private static string Explain(string error) => FailurePattern().Match(error) is { Success: true } match
        ? match.Groups[1].Value switch
        {
            "Failure" or "Access Denied" or "No subscription" => $"{match.Groups[1].Value}. Sign in with an account that owns the game",
            var reason => reason
        }
        : error;

    [GeneratedRegex(@"[?&]id=(\d{5,20})|(?<![\w/=.])(\d{5,20})(?![\w/])")]
    private static partial Regex LinkPattern();

    [GeneratedRegex(@"Success\. Downloaded item \d+ to ""(.+?)"" \(\d+ bytes\)")]
    private static partial Regex SuccessPattern();

    [GeneratedRegex(@"Download item \d+ failed \(([^)]*)\)", RegexOptions.IgnoreCase)]
    private static partial Regex FailurePattern();

    [GeneratedRegex(@"timeout|timed out|connection|busy|locked", RegexOptions.IgnoreCase)]
    private static partial Regex TransientPattern();
}

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SteamCGUI.Controls;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class DownloadsPage : PageView
{
    private const string ListFilter = "Text files (*.txt)|*.txt";
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private QueueItem? _shownItem;
    private DateTime _itemStarted;
    private string _statusPrefix = "";
    private bool _wasRunning;

    public DownloadsPage()
    {
        InitializeComponent();
    }

    public event Action<string>? PageRequested;

    public event Action? BrowserRequested;

    protected override void OnAttached()
    {
        DataContext = Services.Downloads;
        _timer.Tick += (_, _) => UpdateElapsed();
        Services.Downloads.StateChanged += UpdateState;
        Services.Downloads.Queue.CollectionChanged += (_, _) => Dispatcher.BeginInvoke(UpdateButtons);
        Services.Downloads.Library.CollectionChanged += (_, _) => Dispatcher.BeginInvoke(UpdateButtons);
        UpdateButtons();
    }

    private void UpdateState()
    {
        var downloads = Services.Downloads;
        if (downloads.IsRunning)
        {
            ShowRunning(downloads);
        }
        else
        {
            _timer.Stop();
            if (_wasRunning)
            {
                ShowFinished(downloads);
            }
        }

        _wasRunning = downloads.IsRunning;
        UpdateButtons();
    }

    private void ShowRunning(DownloadManager downloads)
    {
        if (!_wasRunning || !ReferenceEquals(_shownItem, downloads.Current))
        {
            _itemStarted = DateTime.Now;
            _shownItem = downloads.Current;
        }

        if (!_wasRunning)
        {
            stopButton.IsEnabled = true;
            cancelButton.IsEnabled = true;
        }

        var done = downloads.Succeeded + downloads.Failed;
        var remaining = downloads.Queue.Count(item => item.AppId != 0 && item.Status != QueueStatus.Failed);
        statusTitle.Text = downloads.Current is { } current ? $"Downloading {current.Title}" : "Preparing the download";
        _statusPrefix = $"Item {done + 1} of {Math.Max(done + remaining, done + 1)}";
        UpdateElapsed();
        ShowStatus("\uE896", "AccentTextFillColorPrimaryBrush", true);
        _timer.Start();
    }

    private void ShowFinished(DownloadManager downloads)
    {
        var (succeeded, failed) = (downloads.Succeeded, downloads.Failed);
        if (succeeded + failed == 0)
        {
            statusTitle.Text = "The download was stopped";
            statusDetail.Text = "Unfinished items are still in the queue.";
            ShowStatus("\uE946", "TextFillColorSecondaryBrush", false);
        }
        else if (failed == 0)
        {
            statusTitle.Text = succeeded == 1 ? "1 item was downloaded" : $"{succeeded} items were downloaded";
            statusDetail.Text = downloads.Queue.Count == 0 ? "The queue is finished." : "Some items are still in the queue.";
            ShowStatus("\uE73E", "SystemFillColorSuccessBrush", false);
        }
        else
        {
            statusTitle.Text = $"{succeeded} downloaded, {failed} failed";
            statusDetail.Text = "The Status column in the queue shows what went wrong.";
            ShowStatus("\uE7BA", "SystemFillColorCriticalBrush", false);
        }

        retryFailedButton.Visibility = failed > 0 ? Visibility.Visible : Visibility.Collapsed;
        showDownloadedButton.Visibility = succeeded > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ShowStatus(string glyph, string brush, bool running)
    {
        statusCard.Visibility = Visibility.Visible;
        statusGlyph.Text = glyph;
        statusGlyph.SetResourceReference(ForegroundProperty, brush);
        statusProgress.Visibility = running ? Visibility.Visible : Visibility.Collapsed;
        stopButton.Visibility = statusProgress.Visibility;
        cancelButton.Visibility = statusProgress.Visibility;
        dismissButton.Visibility = running ? Visibility.Collapsed : Visibility.Visible;
        retryFailedButton.Visibility = Visibility.Collapsed;
        showDownloadedButton.Visibility = Visibility.Collapsed;
    }

    private void UpdateElapsed()
    {
        var elapsed = DateTime.Now - _itemStarted;
        var size = _shownItem?.SizeText is { Length: > 0 } text ? $", {text}" : "";
        statusDetail.Text = $"{_statusPrefix}{size}, {(int)elapsed.TotalMinutes}:{elapsed.Seconds:00} elapsed";
    }

    private void UpdateButtons()
    {
        var downloads = Services.Downloads;
        startButton.Visibility = downloads.IsRunning ? Visibility.Collapsed : Visibility.Visible;
        startButton.IsEnabled = downloads.Queue.Any(item => item.Status == QueueStatus.Ready && item.AppId != 0);
        queueEmpty.Visibility = downloads.Queue.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        libraryEmpty.Visibility = downloads.Library.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        checkItem.IsEnabled = downloads.Library.Count > 0;
        var queued = queueGrid.SelectedItems.Count;
        removeItem.IsEnabled = queued > 0;
        setAppItem.IsEnabled = queued > 0;
        upItem.IsEnabled = queued == 1 && queueGrid.SelectedIndex > 0;
        downItem.IsEnabled = queued == 1 && queueGrid.SelectedIndex < downloads.Queue.Count - 1;
        var selected = libraryGrid.Selection<LibraryItem>();
        installButton.IsEnabled = selected.Count > 0;
        uninstallItem.IsEnabled = selected.Any(item => item.InstalledPaths.Count > 0);
        updateItem.IsEnabled = selected.Count > 0;
        deleteItem.IsEnabled = selected.Count > 0;
        modFolderItem.IsEnabled = selected.Count == 1;
        openItem.IsEnabled = selected.Count == 1;
        pageItem.IsEnabled = selected.Count == 1;
    }

    private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        e.Handled = true;
        if (Services is not null)
        {
            UpdateButtons();
        }
    }

    private void DismissButton_Click(object sender, RoutedEventArgs e) => statusCard.Visibility = Visibility.Collapsed;

    private void ShowDownloadedButton_Click(object sender, RoutedEventArgs e)
    {
        tabs.SelectedItem = libraryTab;
        statusCard.Visibility = Visibility.Collapsed;
    }

    private void BrowserButton_Click(object sender, RoutedEventArgs e) => BrowserRequested?.Invoke();

    private uint FallbackAppId() => appBox.Text.Trim().Length == 0 ? 0 : Dialogs.ParseAppId(appBox.Text);

    private async Task AddAsync(string text)
    {
        var added = await WorkshopActions.AddAsync(this, Services, text, FallbackAppId());
        linksBox.Clear();
        if (added == 0)
        {
            Dialogs.ShowInformation(this, "Nothing new was added to the queue.");
        }
    }

    private async void AddButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(() => AddAsync(linksBox.Text));

    private void LinksBox_PreviewDragOver(object sender, DragEventArgs e)
    {
        e.Handled = true;
        e.Effects = e.Data.GetDataPresent(DataFormats.UnicodeText) ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private void LinksBox_PreviewDrop(object sender, DragEventArgs e)
    {
        e.Handled = true;
        if (e.Data.GetData(DataFormats.UnicodeText) is string text)
        {
            linksBox.AppendText(text + Environment.NewLine);
        }
    }

    private async void StartButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(Services.Downloads.RunAsync);

    private void StopButton_Click(object sender, RoutedEventArgs e)
    {
        Services.Downloads.StopAfterCurrent();
        stopButton.IsEnabled = false;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Services.Downloads.Cancel();

    private async void RetryButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        Services.Downloads.RetryFailed();
        await Services.Downloads.RunAsync();
    });

    private void RemoveButton_Click(object sender, RoutedEventArgs e) => Services.Downloads.Remove(queueGrid.Selection<QueueItem>());

    private void UpButton_Click(object sender, RoutedEventArgs e) => MoveSelected(-1);

    private void DownButton_Click(object sender, RoutedEventArgs e) => MoveSelected(1);

    private void MoveSelected(int offset)
    {
        if (queueGrid.Selection<QueueItem>().FirstOrDefault() is not { } item)
        {
            return;
        }

        foreach (var column in queueGrid.Columns)
        {
            column.SortDirection = null;
        }

        Services.Downloads.Move(item, offset);
        queueGrid.SelectedItem = item;
        queueGrid.ScrollIntoView(item);
    }

    private void QueueGrid_Sorting(object sender, DataGridSortingEventArgs e)
    {
        e.Handled = true;
        var descending = e.Column.SortDirection == ListSortDirection.Ascending;
        foreach (var column in queueGrid.Columns)
        {
            column.SortDirection = null;
        }

        e.Column.SortDirection = descending ? ListSortDirection.Descending : ListSortDirection.Ascending;
        Services.Downloads.Sort(e.Column.SortMemberPath, descending);
    }

    private async void SetAppButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(() =>
        SetAppAsync(queueGrid.Selection<QueueItem>()));

    private async Task SetAppAsync(IReadOnlyList<QueueItem> items)
    {
        await Services.Downloads.SetAppAsync(items, Dialogs.ParseAppId(appBox.Text));
        UpdateButtons();
    }

    private async void ImportButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        if (ChooseFile(ListFilter + AllFilesFilter) is { } file)
        {
            await AddAsync(await File.ReadAllTextAsync(file));
        }
    });

    private async void ExportButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        var ids = Services.Downloads.Queue.Select(item => item.Id).Concat(Services.Downloads.Library.Select(item => item.Id)).Distinct();
        if (ChooseSaveFile(ListFilter, "txt") is { } file)
        {
            await File.WriteAllLinesAsync(file, ids.Select(ItemAddress));
        }
    });

    private static string ItemAddress(string id) => $"https://steamcommunity.com/sharedfiles/filedetails/?id={id}";

    private void OpenButton_Click(object sender, RoutedEventArgs e) => OpenSelected();

    private void LibraryGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Grids.IsOnRow(e))
        {
            OpenSelected();
        }
    }

    private void OpenSelected()
    {
        if (libraryGrid.Selection<LibraryItem>().FirstOrDefault() is not { } item)
        {
            return;
        }

        if (Directory.Exists(item.Path))
        {
            Dialogs.Open(item.Path);
        }
        else
        {
            Dialogs.ShowError(this, $"The folder no longer exists: {item.Path}");
        }
    }

    private void PageButton_Click(object sender, RoutedEventArgs e)
    {
        var id = libraryGrid.Selection<LibraryItem>().FirstOrDefault()?.Id;
        if (id is not null)
        {
            PageRequested?.Invoke(ItemAddress(id));
        }
    }

    private async void CheckButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        var count = await Services.Downloads.CheckUpdatesAsync();
        Dialogs.ShowInformation(this, count == 0 ? "Everything is up to date." : $"Updates are available for {count} items.");
    });

    private async void UpdateButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        var selected = libraryGrid.Selection<LibraryItem>();
        if (selected.Count == 0)
        {
            return;
        }

        foreach (var group in selected.GroupBy(item => item.AppId))
        {
            await Services.Downloads.AddAsync(await Services.Web.GetDetailsAsync(group.Select(item => item.Id)), group.Key);
        }

        await Services.Downloads.RunAsync();
    });

    private async void InstallButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        foreach (var item in libraryGrid.Selection<LibraryItem>())
        {
            var rule = Services.Games.GetRule(item.AppId, item.Game);
            var folder = Services.Games.FindModFolder(rule)
                ?? throw new InvalidOperationException($"No mod folder is known for {item.Game}. Use Set mod folder first.");
            item.InstalledPaths = await Task.Run(() => ModInstaller.Install(item, rule, folder));
            item.NotifyChanged();
            Services.Downloads.SaveLibrary();
            UpdateButtons();
        }
    });

    private async void UninstallButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        foreach (var item in libraryGrid.Selection<LibraryItem>())
        {
            await Task.Run(() => ModInstaller.Uninstall(item));
            item.NotifyChanged();
            Services.Downloads.SaveLibrary();
            UpdateButtons();
        }
    });

    private void ModFolderButton_Click(object sender, RoutedEventArgs e)
    {
        if (libraryGrid.Selection<LibraryItem>().FirstOrDefault() is not { } item)
        {
            return;
        }

        var current = Services.Games.FindModFolder(Services.Games.GetRule(item.AppId, item.Game)) ?? "";
        if (ChooseFolder(current) is { } folder)
        {
            Services.Settings.ModFolders[item.AppId.ToString()] = folder;
            Services.SaveSettings();
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        var items = libraryGrid.Selection<LibraryItem>();
        if (items.Count == 0 || !Dialogs.Confirm(this, $"Move {items.Count} downloaded items to the Recycle Bin?", "Delete"))
        {
            return;
        }

        foreach (var item in items)
        {
            await Task.Run(() => ModInstaller.Recycle([item.Path]));
            Services.Downloads.Library.Remove(item);
            Services.Downloads.SaveLibrary();
        }
    });
}

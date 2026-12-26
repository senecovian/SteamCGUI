using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SteamCGUI.Controls;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class DownloadsPage : PageView
{
    private const string ListFilter = "Text files (*.txt)|*.txt";

    public DownloadsPage()
    {
        InitializeComponent();
    }

    public event Action<string>? PageRequested;

    protected override void OnAttached()
    {
        DataContext = Services.Downloads;
        Services.Downloads.StateChanged += UpdateButtons;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        var running = Services.Downloads.IsRunning;
        startButton.IsEnabled = !running;
        stopButton.IsEnabled = running;
        cancelButton.IsEnabled = running;
    }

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

    private void RetryButton_Click(object sender, RoutedEventArgs e) => Services.Downloads.RetryFailed();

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
        Services.Downloads.SetAppAsync(queueGrid.Selection<QueueItem>(), Dialogs.ParseAppId(appBox.Text)));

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
        }
    });

    private async void UninstallButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        foreach (var item in libraryGrid.Selection<LibraryItem>())
        {
            await Task.Run(() => ModInstaller.Uninstall(item));
            item.NotifyChanged();
            Services.Downloads.SaveLibrary();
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

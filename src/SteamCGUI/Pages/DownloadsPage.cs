using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class DownloadsPage : PageControl
{
    public DownloadsPage()
    {
        InitializeComponent();
    }

    public event Action<string>? PageRequested;

    protected override void OnAttached()
    {
        queueGrid.DataSource = Services.Downloads.Queue;
        libraryGrid.DataSource = Services.Downloads.Library;
        Services.Downloads.StateChanged += UpdateButtons;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        var running = Services.Downloads.IsRunning;
        startButton.Enabled = !running;
        stopButton.Enabled = running;
        cancelButton.Enabled = running;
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

    private async void AddButton_Click(object? sender, EventArgs e) => await GuardAsync(() => AddAsync(linksBox.Text));

    private void LinksBox_DragEnter(object? sender, DragEventArgs e) =>
        e.Effect = e.Data?.GetDataPresent(DataFormats.UnicodeText) == true ? DragDropEffects.Copy : DragDropEffects.None;

    private void LinksBox_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.UnicodeText) is string text)
        {
            linksBox.AppendText(text + Environment.NewLine);
        }
    }

    private async void StartButton_Click(object? sender, EventArgs e) => await GuardAsync(Services.Downloads.RunAsync);

    private void StopButton_Click(object? sender, EventArgs e)
    {
        Services.Downloads.StopAfterCurrent();
        stopButton.Enabled = false;
    }

    private void CancelButton_Click(object? sender, EventArgs e) => Services.Downloads.Cancel();

    private void RetryButton_Click(object? sender, EventArgs e) => Services.Downloads.RetryFailed();

    private void RemoveButton_Click(object? sender, EventArgs e) => Services.Downloads.Remove(queueGrid.SelectedItems<QueueItem>());

    private void UpButton_Click(object? sender, EventArgs e) => MoveSelected(-1);

    private void DownButton_Click(object? sender, EventArgs e) => MoveSelected(1);

    private void MoveSelected(int offset)
    {
        if (queueGrid.SelectedItems<QueueItem>().FirstOrDefault() is not { } item)
        {
            return;
        }

        Services.Downloads.Move(item, offset);
        queueGrid.ClearSelection();
        var index = Services.Downloads.Queue.IndexOf(item);
        queueGrid.CurrentCell = queueGrid[0, index];
        queueGrid.Rows[index].Selected = true;
    }

    private async void SetAppButton_Click(object? sender, EventArgs e) => await GuardAsync(() =>
        Services.Downloads.SetAppAsync(queueGrid.SelectedItems<QueueItem>(), Dialogs.ParseAppId(appBox.Text)));

    private async void ImportButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        if (importDialog.ShowDialog(this) == DialogResult.OK)
        {
            await AddAsync(await File.ReadAllTextAsync(importDialog.FileName));
        }
    });

    private async void ExportButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        var ids = Services.Downloads.Queue.Select(item => item.Id).Concat(Services.Downloads.Library.Select(item => item.Id)).Distinct();
        if (exportDialog.ShowDialog(this) == DialogResult.OK)
        {
            await File.WriteAllLinesAsync(exportDialog.FileName, ids.Select(ItemAddress));
        }
    });

    private static string ItemAddress(string id) => $"https://steamcommunity.com/sharedfiles/filedetails/?id={id}";

    private void OpenButton_Click(object? sender, EventArgs e) => OpenSelected();

    private void LibraryGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            OpenSelected();
        }
    }

    private void OpenSelected()
    {
        if (libraryGrid.SelectedItems<LibraryItem>().FirstOrDefault() is not { } item)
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

    private void PageButton_Click(object? sender, EventArgs e)
    {
        var id = libraryGrid.SelectedItems<LibraryItem>().FirstOrDefault()?.Id;
        if (id is not null)
        {
            PageRequested?.Invoke(ItemAddress(id));
        }
    }

    private async void CheckButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        var count = await Services.Downloads.CheckUpdatesAsync();
        Dialogs.ShowInformation(this, count == 0 ? "Everything is up to date." : $"Updates are available for {count} items.");
    });

    private async void UpdateButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        var selected = libraryGrid.SelectedItems<LibraryItem>();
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

    private async void InstallButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        foreach (var item in libraryGrid.SelectedItems<LibraryItem>())
        {
            var rule = Services.Games.GetRule(item.AppId, item.Game);
            var folder = Services.Games.FindModFolder(rule)
                ?? throw new InvalidOperationException($"No mod folder is known for {item.Game}. Use Set mod folder first.");
            item.InstalledPaths = await Task.Run(() => ModInstaller.Install(item, rule, folder));
        }

        LibraryChanged();
    });

    private async void UninstallButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        foreach (var item in libraryGrid.SelectedItems<LibraryItem>())
        {
            await Task.Run(() => ModInstaller.Uninstall(item));
        }

        LibraryChanged();
    });

    private void ModFolderButton_Click(object? sender, EventArgs e)
    {
        if (libraryGrid.SelectedItems<LibraryItem>().FirstOrDefault() is not { } item)
        {
            return;
        }

        folderDialog.InitialDirectory = Services.Games.FindModFolder(Services.Games.GetRule(item.AppId, item.Game)) ?? "";
        if (folderDialog.ShowDialog(this) == DialogResult.OK)
        {
            Services.Settings.ModFolders[item.AppId.ToString()] = folderDialog.SelectedPath;
            Services.SaveSettings();
        }
    }

    private async void DeleteButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        var items = libraryGrid.SelectedItems<LibraryItem>();
        if (items.Count == 0 || !Dialogs.Confirm(this, $"Move {items.Count} downloaded items to the Recycle Bin?", "Delete"))
        {
            return;
        }

        foreach (var item in items)
        {
            await Task.Run(() => ModInstaller.Recycle([item.Path]));
            Services.Downloads.Library.Remove(item);
        }

        LibraryChanged();
    });

    private void LibraryChanged()
    {
        Services.Downloads.SaveLibrary();
        Services.Downloads.Library.ResetBindings();
    }
}

using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Forms;

public partial class SettingsDialog : Form
{
    private readonly AppServices _services;

    public SettingsDialog(AppServices services, IReadOnlyList<PageOption> pages)
    {
        InitializeComponent();
        _services = services;
        var settings = services.Settings;
        themeBox.SelectedItem = settings.Theme;
        foreach (var page in pages)
        {
            pagesList.Items.Add(page, !settings.HiddenPages.Contains(page.Key));
        }

        FillStartPages([.. pagesList.CheckedItems.Cast<PageOption>()], settings.StartPage);
        steamBox.PlaceholderText = settings.EffectiveSteamCmdPath;
        steamBox.Text = settings.SteamCmdPath;
        downloadBox.Text = settings.DownloadFolder;
        attemptsBox.Value = Math.Clamp(settings.DownloadAttempts, 1, 10);
        startBox.Checked = settings.StartSessionAutomatically;
        validateBox.Checked = settings.ValidateWorkshopDownloads;
        titlesBox.Checked = settings.UseTitlesForFolders;
    }

    private void FillStartPages(IReadOnlyList<PageOption> pages, string? selected)
    {
        startPageBox.Items.Clear();
        startPageBox.Items.AddRange([.. pages]);
        startPageBox.SelectedItem = pages.FirstOrDefault(page => page.Key == selected) ?? pages.FirstOrDefault();
    }

    private void PagesList_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (!IsHandleCreated)
        {
            return;
        }

        var shown = pagesList.Items.Cast<PageOption>()
            .Where((_, index) => index == e.Index ? e.NewValue == CheckState.Checked : pagesList.GetItemChecked(index));
        FillStartPages([.. shown], (startPageBox.SelectedItem as PageOption)?.Key);
    }

    private bool TrySave()
    {
        if (startPageBox.SelectedItem is not PageOption startPage)
        {
            Dialogs.ShowError(this, "Keep at least one page in the menu.");
            return false;
        }

        var settings = _services.Settings;
        var program = steamBox.Text.Trim();
        if (program.Length > 0 && !File.Exists(program))
        {
            Dialogs.ShowError(this, "The chosen SteamCMD program does not exist.");
            return false;
        }

        settings.Theme = themeBox.SelectedItem as string ?? "System";
        settings.StartPage = startPage.Key;
        settings.HiddenPages = [.. pagesList.Items.Cast<PageOption>().Except(pagesList.CheckedItems.Cast<PageOption>()).Select(page => page.Key)];
        settings.SteamCmdPath = program;
        settings.DownloadFolder = downloadBox.Text.Trim();
        settings.DownloadAttempts = (int)attemptsBox.Value;
        settings.StartSessionAutomatically = startBox.Checked;
        settings.ValidateWorkshopDownloads = validateBox.Checked;
        settings.UseTitlesForFolders = titlesBox.Checked;
        _services.SaveSettings();
        return true;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (TrySave())
        {
            DialogResult = DialogResult.OK;
        }
    }

    private void SteamButton_Click(object? sender, EventArgs e)
    {
        if (steamDialog.ShowDialog(this) == DialogResult.OK)
        {
            steamBox.Text = steamDialog.FileName;
        }
    }

    private void DownloadButton_Click(object? sender, EventArgs e)
    {
        folderDialog.InitialDirectory = downloadBox.Text;
        if (folderDialog.ShowDialog(this) == DialogResult.OK)
        {
            downloadBox.Text = folderDialog.SelectedPath;
        }
    }

    private void SetupButton_Click(object? sender, EventArgs e)
    {
        if (TrySave())
        {
            using var dialog = new SetupDialog(_services);
            dialog.ShowDialog(this);
        }
    }

    private void DataButton_Click(object? sender, EventArgs e) => Dialogs.Open(AppPaths.Data);

    private void LogsButton_Click(object? sender, EventArgs e)
    {
        var folder = Path.Combine(Path.GetDirectoryName(_services.Settings.EffectiveSteamCmdPath)!, "logs");
        if (Directory.Exists(folder))
        {
            Dialogs.Open(folder);
        }
        else
        {
            Dialogs.ShowInformation(this, "SteamCMD has not written any logs yet.");
        }
    }
}

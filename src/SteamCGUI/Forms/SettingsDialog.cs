using SteamCGUI.Services;

namespace SteamCGUI.Forms;

public partial class SettingsDialog : Form
{
    private readonly AppServices _services;

    public SettingsDialog(AppServices services)
    {
        InitializeComponent();
        _services = services;
        var settings = services.Settings;
        themeBox.SelectedItem = settings.Theme;
        steamBox.PlaceholderText = settings.EffectiveSteamCmdPath;
        steamBox.Text = settings.SteamCmdPath;
        downloadBox.Text = settings.DownloadFolder;
        attemptsBox.Value = Math.Clamp(settings.DownloadAttempts, 1, 10);
        startBox.Checked = settings.StartSessionAutomatically;
        validateBox.Checked = settings.ValidateWorkshopDownloads;
        titlesBox.Checked = settings.UseTitlesForFolders;
    }

    private bool TrySave()
    {
        var settings = _services.Settings;
        var program = steamBox.Text.Trim();
        if (program.Length > 0 && !File.Exists(program))
        {
            Dialogs.ShowError(this, "The chosen SteamCMD program does not exist.");
            return false;
        }

        settings.Theme = themeBox.SelectedItem as string ?? "Dark";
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

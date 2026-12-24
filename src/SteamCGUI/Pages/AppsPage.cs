using System.Text.RegularExpressions;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class AppsPage : PageControl
{
    private readonly SortableBindingList<InstalledApp> _apps = [];
    private readonly SortableBindingList<LibraryFolder> _libraries = [];

    public AppsPage()
    {
        InitializeComponent();
        appsGrid.DataSource = _apps;
        librariesGrid.DataSource = _libraries;
        platformBox.SelectedIndex = 0;
        bitnessBox.SelectedIndex = 0;
        processorBox.SelectedIndex = 0;
    }

    protected override void OnAttached() => folderBox.Text = Services.Settings.InstallFolder;

    private Dictionary<string, string> CurrentValues() => new()
    {
        ["App ID"] = appBox.Text.Trim(),
        ["Beta branch"] = betaBox.Text.Trim(),
        ["Beta password"] = betaPasswordBox.Text
    };

    private async void UpdateButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        Dialogs.ParseAppId(appBox.Text);
        var command = Services.Catalog["app_update"];
        var values = CurrentValues();
        values["Validate"] = validateBox.Checked.ToString();
        values["Language"] = languageBox.Text.Trim();
        var text = command.Build(values);
        var session = Services.Session;
        session.AddSecret(betaPasswordBox.Text);
        await session.StartAsync();
        await SetPlatformAsync("@sSteamCmdForcePlatformType", platformBox);
        await SetPlatformAsync("@sSteamCmdForcePlatformBitness", bitnessBox);
        await SetPlatformAsync("@sSteamCmdForcePlatformCPU", processorBox);
        var folder = folderBox.Text.Trim();
        if (folder.Length == 0)
        {
            folder = Path.GetDirectoryName(Path.GetFullPath(Services.Settings.EffectiveSteamCmdPath))!;
        }

        await RunAsync("force_install_dir", folder);
        await session.EnsureLoggedInAsync(Services.Settings.AccountName);
        var result = await session.ExecuteAsync(text);
        Services.Settings.InstallFolder = folderBox.Text.Trim();
        Services.SaveSettings();
        result.ThrowIfFailed();
        await RefreshListsAsync();
    });

    private async Task SetPlatformAsync(string variable, ComboBox box)
    {
        var value = box.SelectedIndex <= 0 ? "\"\"" : box.Text;
        await Services.Session.ExecuteAsync($"{variable} {value}");
    }

    private async void AppButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        var name = CommandName(sender);
        var appId = Dialogs.ParseAppId(appBox.Text).ToString();
        (await RunAsync(name, appId)).ThrowIfFailed();
        if (name == "app_uninstall")
        {
            await RefreshListsAsync();
        }
    });

    private async void AppItem_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
        (await OpenCommandAsync(CommandName(sender), CurrentValues()))?.ThrowIfFailed());

    private async void PlainItem_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
        (await RunAsync(CommandName(sender))).ThrowIfFailed());

    private async void RefreshButton_Click(object? sender, EventArgs e) => await GuardAsync(RefreshListsAsync);

    private async Task RefreshListsAsync()
    {
        var apps = await RunAsync("apps_installed");
        _apps.Replace(apps.Lines.Select(line => AppPattern().Match(line)).Where(match => match.Success)
            .Select(match => new InstalledApp(uint.Parse(match.Groups[1].Value), match.Groups[2].Value, match.Groups[3].Value.Trim())));
        var libraries = await RunAsync("library_folder_list");
        _libraries.Replace(libraries.Lines.Select(line => LibraryPattern().Match(line)).Where(match => match.Success)
            .Select(match => new LibraryFolder(match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value)));
    }

    private void AppsGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (appsGrid.ContainsFocus && appsGrid.SelectedItems<InstalledApp>().FirstOrDefault() is { } app)
        {
            appBox.Text = app.AppId.ToString();
        }
    }

    private void AppsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && appsGrid.SelectedItems<InstalledApp>().FirstOrDefault() is { } app && Directory.Exists(app.Folder))
        {
            Dialogs.Open(app.Folder);
        }
    }

    private void SearchButton_Click(object? sender, EventArgs e) => SearchApp(appBox);

    private void BrowseButton_Click(object? sender, EventArgs e) => Browse(folderDialog, folderBox);

    [GeneratedRegex(@"^AppID (\d+) : ""(.*)"" : (.*)$")]
    private static partial Regex AppPattern();

    [GeneratedRegex(@"^Index \d+,.*? Path ""(.*?)"".*?Disk Space (.+?), Apps (\d+)")]
    private static partial Regex LibraryPattern();
}

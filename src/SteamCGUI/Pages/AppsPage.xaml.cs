using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SteamCGUI.Controls;
using System.Text.RegularExpressions;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class AppsPage : PageView
{
    private readonly ObservableCollection<InstalledApp> _apps = [];
    private readonly ObservableCollection<LibraryFolder> _libraries = [];

    public AppsPage()
    {
        InitializeComponent();
        appsGrid.ItemsSource = _apps;
        librariesGrid.ItemsSource = _libraries;
    }

    protected override void OnAttached() => folderBox.Text = Services.Settings.InstallFolder;

    private Dictionary<string, string> CurrentValues() => new()
    {
        ["App ID"] = appBox.Text.Trim(),
        ["Beta branch"] = betaBox.Text.Trim(),
        ["Beta password"] = betaPasswordBox.Password
    };

    private async void UpdateButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        Dialogs.ParseAppId(appBox.Text);
        var command = Services.Catalog["app_update"];
        var values = CurrentValues();
        values["Validate"] = (validateBox.IsChecked == true).ToString();
        values["Language"] = languageBox.Text.Trim();
        var text = command.Build(values);
        var session = Services.Session;
        session.AddSecret(betaPasswordBox.Password);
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

    private async void AppButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        var name = CommandName(sender);
        var appId = Dialogs.ParseAppId(appBox.Text).ToString();
        (await RunAsync(name, appId)).ThrowIfFailed();
        if (name == "app_uninstall")
        {
            await RefreshListsAsync();
        }
    });

    private async void AppItem_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
        (await OpenCommandAsync(CommandName(sender), CurrentValues()))?.ThrowIfFailed());

    private async void PlainItem_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
        (await RunAsync(CommandName(sender))).ThrowIfFailed());

    private async void RefreshButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(RefreshListsAsync);

    private async Task RefreshListsAsync()
    {
        var apps = await RunAsync("apps_installed");
        _apps.Replace(apps.Lines.Select(line => AppPattern().Match(line)).Where(match => match.Success)
            .Select(match => new InstalledApp(uint.Parse(match.Groups[1].Value), match.Groups[2].Value, match.Groups[3].Value.Trim())));
        var libraries = await RunAsync("library_folder_list");
        _libraries.Replace(libraries.Lines.Select(line => LibraryPattern().Match(line)).Where(match => match.Success)
            .Select(match => new LibraryFolder(match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value)));
    }

    private void AppsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (appsGrid.IsKeyboardFocusWithin && appsGrid.Selection<InstalledApp>().FirstOrDefault() is { } app)
        {
            appBox.Text = app.AppId.ToString();
        }
    }

    private void AppsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Grids.IsOnRow(e) && appsGrid.Selection<InstalledApp>().FirstOrDefault() is { } app && Directory.Exists(app.Folder))
        {
            Dialogs.Open(app.Folder);
        }
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e) => SearchApp(appBox);

    private void BrowseButton_Click(object sender, RoutedEventArgs e) => Browse(folderBox);

    [GeneratedRegex(@"^AppID (\d+) : ""(.*)"" : (.*)$")]
    private static partial Regex AppPattern();

    [GeneratedRegex(@"^Index \d+,.*? Path ""(.*?)"".*?Disk Space (.+?), Apps (\d+)")]
    private static partial Regex LibraryPattern();
}

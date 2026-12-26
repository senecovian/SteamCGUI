using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using SteamCGUI.Controls;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class AppInfoPage : PageView
{
    private readonly ObservableCollection<AppBranch> _branches = [];
    private readonly ObservableCollection<AppDepot> _depots = [];

    public AppInfoPage()
    {
        InitializeComponent();
        branchesGrid.ItemsSource = _branches;
        depotsGrid.ItemsSource = _depots;
    }

    private async void LoadButton_Click(object sender, RoutedEventArgs e) => await LoadInfoAsync();

    private async void AppBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            await LoadInfoAsync();
        }
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e) => SearchApp(appBox);

    private async Task LoadInfoAsync() => await GuardAsync(async () =>
    {
        var appId = Dialogs.ParseAppId(appBox.Text).ToString();
        loadButton.IsEnabled = false;
        try
        {
            await Services.Session.EnsureLoggedInAsync(Services.Settings.AccountName);
            KeyValues? info = null;
            for (var attempt = 0; attempt < 4 && info is null; attempt++)
            {
                if (attempt > 0)
                {
                    await RunAsync("app_info_request", appId);
                    await Task.Delay(1500);
                }

                var result = await RunAsync("app_info_print", appId);
                var start = result.Lines.ToList().FindIndex(line => line.Trim() == $"\"{appId}\"");
                if (start >= 0)
                {
                    info = KeyValues.Parse(string.Join('\n', result.Lines.Skip(start)), true)[appId];
                    if (info is { Children.Count: 0 })
                    {
                        info = null;
                    }
                }
            }

            ShowInfo(info ?? throw new InvalidOperationException("Steam returned no information for this App ID. The account may not have access."));
        }
        finally
        {
            loadButton.IsEnabled = true;
        }
    });

    private void ShowInfo(KeyValues info)
    {
        titleText.Text = info.Find("common", "name")?.Value ?? $"App {info.Name}";
        infoTree.ItemsSource = info.Children;
        emptyText.Visibility = Visibility.Collapsed;
        var depots = info["depots"];
        _branches.Replace(depots?["branches"]?.Children.Select(branch => new AppBranch(branch.Name, branch.Get("buildid"),
            long.TryParse(branch.Get("timeupdated"), out var time) ? DateTimeOffset.FromUnixTimeSeconds(time).LocalDateTime.ToString("g") : "",
            branch.Get("pwdrequired") == "1" ? "Required" : "", branch.Get("description"))) ?? []);
        _depots.Replace(depots?.Children.Where(depot => depot.Value is null && ulong.TryParse(depot.Name, out _)).Select(CreateDepot) ?? []);
    }

    private static AppDepot CreateDepot(KeyValues depot)
    {
        var manifest = depot.Find("manifests", "public");
        var size = manifest?.Get("size") is { Length: > 0 } listed ? listed : depot.Get("maxsize");
        var identifier = manifest?.Value ?? manifest?.Get("gid") ?? "";
        var platform = string.Join(' ', new[] { depot.Find("config", "oslist")?.Value, depot.Find("config", "osarch")?.Value }.Where(part => !string.IsNullOrEmpty(part)));
        var name = depot.Get("name") is { Length: > 0 } title ? title : depot.Get("depotfromapp") is { Length: > 0 } source ? $"Shared from app {source}" : "";
        return new AppDepot(depot.Name, name, platform, long.TryParse(size, out var bytes) ? Format.Bytes(bytes) : "", identifier);
    }

    private async void DownloadDepotButton_Click(object sender, RoutedEventArgs e) => await DownloadDepotAsync();

    private async void DepotsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Grids.IsOnRow(e))
        {
            await DownloadDepotAsync();
        }
    }

    private async Task DownloadDepotAsync() => await GuardAsync(async () =>
    {
        var depot = depotsGrid.Selection<AppDepot>().FirstOrDefault();
        await Services.Session.EnsureLoggedInAsync(Services.Settings.AccountName);
        (await OpenCommandAsync("download_depot", new Dictionary<string, string>
        {
            ["App ID"] = appBox.Text.Trim(),
            ["Depot ID"] = depot?.Id ?? "",
            ["Target manifest ID"] = depot?.Manifest ?? ""
        }))?.ThrowIfFailed();
    });

    private async void CommandItem_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
        (await OpenCommandAsync(CommandName(sender), new Dictionary<string, string> { ["App ID"] = appBox.Text.Trim() }))?.ThrowIfFailed());

    private async void CopyButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(() =>
    {
        if (infoTree.SelectedItem is KeyValues node && (node.Value ?? node.ToString()) is { Length: > 0 } text)
        {
            Clipboard.SetText(text);
        }

        return Task.CompletedTask;
    });
}

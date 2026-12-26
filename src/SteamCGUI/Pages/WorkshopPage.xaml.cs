using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class WorkshopPage : PageView
{
    private const string Home = "https://steamcommunity.com/workshop/";
    private Task? _initialization;

    public WorkshopPage()
    {
        InitializeComponent();
        backButton.IsEnabled = false;
        forwardButton.IsEnabled = false;
    }

    public event Action? QueueRequested;

    public override async void OnActivated()
    {
        if (_initialization is null or { IsFaulted: true })
        {
            await GuardAsync(() => NavigateAsync(Home));
        }
    }

    public Task OpenAsync(string address) => GuardAsync(() => NavigateAsync(address));

    private async Task NavigateAsync(string address)
    {
        if (_initialization is null or { IsFaulted: true })
        {
            _initialization = InitializeBrowserAsync();
        }

        await _initialization;
        webView.CoreWebView2.Navigate(address);
    }

    private async Task InitializeBrowserAsync()
    {
        try
        {
            CoreWebView2Environment.GetAvailableBrowserVersionString();
        }
        catch (WebView2RuntimeNotFoundException)
        {
            throw new InvalidOperationException("The Workshop browser needs the Microsoft Edge WebView2 Runtime. Links can still be pasted in Workshop downloads.");
        }

        var environment = await CoreWebView2Environment.CreateAsync(null, AppPaths.Browser);
        await webView.EnsureCoreWebView2Async(environment);
        var core = webView.CoreWebView2;
        ApplyColorScheme();
        Services.SettingsSaved += ApplyColorScheme;
        core.SourceChanged += (_, _) => UpdateAddress();
        core.HistoryChanged += (_, _) => UpdateAddress();
        core.NavigationStarting += (_, e) =>
        {
            if (!e.Uri.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !e.Uri.StartsWith("about:", StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;
            }
        };
        core.LaunchingExternalUriScheme += (_, e) => e.Cancel = true;
        core.NewWindowRequested += (_, e) =>
        {
            e.Handled = true;
            if (e.Uri.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                core.Navigate(e.Uri);
            }
        };
    }

    private void ApplyColorScheme() => webView.CoreWebView2.Profile.PreferredColorScheme = Services.Settings.Theme switch
    {
        "Light" => CoreWebView2PreferredColorScheme.Light,
        "Dark" => CoreWebView2PreferredColorScheme.Dark,
        _ => CoreWebView2PreferredColorScheme.Auto
    };

    private void UpdateAddress()
    {
        var core = webView.CoreWebView2;
        addressBox.Text = core.Source;
        backButton.IsEnabled = core.CanGoBack;
        forwardButton.IsEnabled = core.CanGoForward;
        var item = core.Source.Contains("/filedetails", StringComparison.OrdinalIgnoreCase) && DownloadManager.ParseIds(core.Source).Count > 0;
        queueButton.IsEnabled = item;
        downloadButton.IsEnabled = item;
    }

    private void BackButton_Click(object sender, RoutedEventArgs e) => webView.CoreWebView2?.GoBack();

    private void ForwardButton_Click(object sender, RoutedEventArgs e) => webView.CoreWebView2?.GoForward();

    private void ReloadButton_Click(object sender, RoutedEventArgs e) => webView.CoreWebView2?.Reload();

    private async void HomeButton_Click(object sender, RoutedEventArgs e) => await OpenAsync(Home);

    private async void GameButton_Click(object sender, RoutedEventArgs e)
    {
        if (FindApp() is { } app)
        {
            await OpenAsync($"https://steamcommunity.com/app/{app.AppId}/workshop/");
        }
    }

    private async void AddressBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        e.Handled = true;
        var text = addressBox.Text.Trim();
        var address = text.All(char.IsAsciiDigit) && text.Length > 0 ? $"https://steamcommunity.com/sharedfiles/filedetails/?id={text}"
            : text.Contains("://") ? text : $"https://{text}";
        if (Uri.TryCreate(address, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https")
        {
            await OpenAsync(uri.AbsoluteUri);
        }
    }

    private async void QueueButton_Click(object sender, RoutedEventArgs e) => await AddCurrentAsync(false);

    private async void DownloadButton_Click(object sender, RoutedEventArgs e) => await AddCurrentAsync(true);

    private async Task AddCurrentAsync(bool start) => await GuardAsync(async () =>
    {
        var added = await WorkshopActions.AddAsync(this, Services, webView.CoreWebView2.Source, 0);
        if (start)
        {
            QueueRequested?.Invoke();
            await Services.Downloads.RunAsync();
        }
        else if (added == 0)
        {
            Dialogs.ShowInformation(this, "Nothing new was added to the queue.");
        }
    });
}

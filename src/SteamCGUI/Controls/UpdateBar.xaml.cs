using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using SteamCGUI.Models;
using SteamCGUI.Services;
using SteamCGUI.Windows;

namespace SteamCGUI.Controls;

public partial class UpdateBar : UserControl
{
    private AppServices _services = null!;
    private AppRelease? _release;
    private CancellationTokenSource? _cancellation;

    public UpdateBar() => InitializeComponent();

    public event Action? RestartRequested;

    private UpdateService Updates => _services.Updates;

    public void Attach(AppServices services) => _services = services;

    public void Cancel() => _cancellation?.Cancel();

    public async Task StartAsync()
    {
        _ = Updates.CleanUpAsync();
        if (!_services.Settings.CheckForUpdates)
        {
            return;
        }

        try
        {
            _release = await Updates.CheckAsync();
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException or JsonException)
        {
            return;
        }

        if (_release is null)
        {
            return;
        }

        if (_services.Settings.InstallUpdatesAutomatically && _release.CanInstall)
        {
            await InstallAsync(_release);
        }
        else
        {
            ShowAvailable(_release);
        }
    }

    public async Task CheckAsync()
    {
        if (_cancellation is not null)
        {
            return;
        }

        if (await Updates.CheckAsync() is { } release)
        {
            _release = release;
            ShowAvailable(release);
            await ShowNotesAsync(release);
        }
        else if (Updates.IsRestartNeeded)
        {
            ShowInstalled();
        }
        else
        {
            Dialogs.ShowInformation(this, $"SteamCGUI {App.ProductVersion} is the latest version.");
        }
    }

    private async Task<bool> InstallAsync(AppRelease release)
    {
        if (_cancellation is not null)
        {
            return false;
        }

        using var cancellation = new CancellationTokenSource();
        _cancellation = cancellation;
        progressBar.Value = 0;
        Show($"Downloading SteamCGUI {release.Version}", "You can keep using the program.", null, true);
        try
        {
            await Updates.InstallAsync(release, new Progress<double>(value => progressBar.Value = value), cancellation.Token);
            ShowInstalled();
            return true;
        }
        catch (OperationCanceledException)
        {
            ShowAvailable(release);
        }
        catch (Exception exception)
        {
            ShowAvailable(release);
            detailText.Text = exception.Message;
        }
        finally
        {
            _cancellation = null;
        }

        return false;
    }

    private async Task ShowNotesAsync(AppRelease release)
    {
        if (Dialogs.ShowDialog(new UpdateWindow(release), this))
        {
            await UpdateAsync(release);
        }
    }

    private async Task UpdateAsync(AppRelease release)
    {
        if (await InstallAsync(release))
        {
            RestartRequested?.Invoke();
        }
    }

    private void ShowAvailable(AppRelease release) =>
        Show($"SteamCGUI {release.Version} is available", $"You have version {App.ProductVersion}.", release.CanInstall ? "Update now" : "Open download page", false);

    private void ShowInstalled() =>
        Show($"SteamCGUI {_release?.Version} is installed", "Restart the program to use it.", "Restart now", false);

    private void Show(string title, string detail, string? action, bool downloading)
    {
        titleText.Text = title;
        detailText.Text = detail;
        actionButton.Content = action;
        actionButton.Visibility = action is null ? Visibility.Collapsed : Visibility.Visible;
        progressBar.Visibility = downloading ? Visibility.Visible : Visibility.Collapsed;
        cancelButton.Visibility = progressBar.Visibility;
        closeButton.Visibility = downloading ? Visibility.Collapsed : Visibility.Visible;
        notesButton.Visibility = downloading || Updates.IsRestartNeeded ? Visibility.Collapsed : Visibility.Visible;
        Visibility = Visibility.Visible;
    }

    private async void NotesButton_Click(object sender, RoutedEventArgs e) => await Dialogs.GuardAsync(this, () => ShowNotesAsync(_release!));

    private async void ActionButton_Click(object sender, RoutedEventArgs e) => await Dialogs.GuardAsync(this, async () =>
    {
        if (_release is not { } release || Updates.IsRestartNeeded && Equals(actionButton.Content, "Restart now"))
        {
            RestartRequested?.Invoke();
        }
        else if (release.CanInstall)
        {
            await UpdateAsync(release);
        }
        else
        {
            Dialogs.Open(UpdateService.PageOf(release));
        }
    });

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Cancel();

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Visibility = Visibility.Collapsed;
}

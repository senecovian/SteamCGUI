using System.ComponentModel;
using System.Windows;
using SteamCGUI.Services;
using SteamCGUI.Session;

namespace SteamCGUI.Windows;

public partial class SetupWindow : Window
{
    private readonly AppServices _services;
    private readonly CancellationTokenSource _cancellation = new();
    private bool _finished;

    public SetupWindow(AppServices services)
    {
        InitializeComponent();
        _services = services;
    }

    private async void Window_ContentRendered(object? sender, EventArgs e)
    {
        var session = _services.Session;
        session.ProgressChanged += OnProgress;
        var succeeded = false;
        try
        {
            await session.StopAsync();
            var folder = Path.GetDirectoryName(Path.GetFullPath(_services.Settings.EffectiveSteamCmdPath))!;
            var progress = new Progress<double>(value => SetProgress(value));
            await SteamCmdInstaller.InstallAsync(_services.Web, folder, progress, _cancellation.Token);
            statusText.Text = "Preparing SteamCMD";
            SetProgress(null);
            await session.StartAsync(_cancellation.Token);
            succeeded = true;
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception)
        {
            Dialogs.ShowError(this, exception.Message);
        }
        finally
        {
            session.ProgressChanged -= OnProgress;
            _finished = true;
            DialogResult = succeeded;
        }
    }

    private void OnProgress(SessionProgress progress)
    {
        statusText.Text = progress.Text;
        SetProgress(progress.Percent);
    }

    private void SetProgress(double? percent)
    {
        progressBar.IsIndeterminate = percent is null;
        progressBar.Value = Math.Clamp(percent ?? 0, 0, 100);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => _cancellation.Cancel();

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (!_finished)
        {
            e.Cancel = true;
            _cancellation.Cancel();
        }
    }
}

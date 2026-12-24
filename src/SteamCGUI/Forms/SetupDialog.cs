using SteamCGUI.Services;
using SteamCGUI.Session;

namespace SteamCGUI.Forms;

public partial class SetupDialog : Form
{
    private readonly AppServices _services;
    private readonly CancellationTokenSource _cancellation = new();
    private bool _finished;

    public SetupDialog(AppServices services)
    {
        InitializeComponent();
        _services = services;
    }

    private async void SetupDialog_Shown(object? sender, EventArgs e)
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
            statusLabel.Text = "Preparing SteamCMD";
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
            DialogResult = succeeded ? DialogResult.OK : DialogResult.Cancel;
        }
    }

    private void OnProgress(SessionProgress progress)
    {
        statusLabel.Text = progress.Text;
        SetProgress(progress.Percent);
    }

    private void SetProgress(double? percent)
    {
        progressBar.Style = percent is null ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
        if (percent is { } value)
        {
            progressBar.Value = (int)Math.Clamp(value, 0, 100);
        }
    }

    private void CloseButton_Click(object? sender, EventArgs e) => _cancellation.Cancel();

    private void SetupDialog_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_finished)
        {
            e.Cancel = true;
            _cancellation.Cancel();
        }
    }
}

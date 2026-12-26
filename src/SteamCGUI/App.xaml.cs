using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using SteamCGUI.Services;

namespace SteamCGUI;

public partial class App : Application
{
    private Mutex? _instance;

    public string? RestartProgram { get; set; }

    public static string ProductVersion => typeof(App).Assembly.GetName().Version?.ToString(4) ?? "";

    public void ApplyTheme(string theme) => ThemeMode = theme switch
    {
        "Light" => ThemeMode.Light,
        "Dark" => ThemeMode.Dark,
        _ => ThemeMode.System
    };

    private void App_Startup(object sender, StartupEventArgs e)
    {
        var settings = AppSettings.Load();
        ApplyTheme(settings.Theme);
        _instance = new Mutex(true, @"Local\SteamCGUI", out var first);
        if (!first)
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            Dialogs.ShowInformation(null, "SteamCGUI is already running.");
            Shutdown();
            return;
        }

        var window = new MainWindow(settings);
        MainWindow = window;
        window.Show();
    }

    private void App_Exit(object sender, ExitEventArgs e)
    {
        _instance?.Dispose();
        if (RestartProgram is { } program)
        {
            Process.Start(new ProcessStartInfo(program) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(program) })?.Dispose();
        }
    }

    private void App_SessionEnding(object sender, SessionEndingCancelEventArgs e) => (MainWindow as MainWindow)?.CloseForShutdown();

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        if (MainWindow is { IsVisible: true } window)
        {
            e.Handled = true;
            Dialogs.ShowError(window, e.Exception.Message);
        }
    }
}

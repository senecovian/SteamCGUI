using SteamCGUI.Forms;
using SteamCGUI.Services;

namespace SteamCGUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var settings = AppSettings.Load();
        Application.SetColorMode(settings.Theme switch
        {
            "Light" => SystemColorMode.Classic,
            "System" => SystemColorMode.System,
            _ => SystemColorMode.Dark
        });
        using var instance = new Mutex(true, @"Local\SteamCGUI", out var first);
        if (!first)
        {
            TaskDialog.ShowDialog(new TaskDialogPage { Caption = "SteamCGUI", Text = "SteamCGUI is already running.", Icon = TaskDialogIcon.Information });
            return;
        }

        Application.Run(new MainForm(settings));
    }
}

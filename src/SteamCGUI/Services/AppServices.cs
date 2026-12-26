using SteamCGUI.Models;
using SteamCGUI.Session;

namespace SteamCGUI.Services;

public sealed class AppServices : IDisposable
{
    public AppServices(AppSettings settings, SynchronizationContext context)
    {
        Settings = settings;
        Session = new SteamSession(context);
        Downloads = new DownloadManager(Session, Web, settings);
        Games = new GameLibrary(settings);
        Updates = new UpdateService(Web, Environment.ProcessPath!, typeof(AppServices).Assembly.GetName().Version!);
        foreach (var variable in Catalog.Variables)
        {
            variable.ApplyAtStartup = settings.StartupVariables.ContainsKey(variable.Name);
        }

        ApplySettings();
    }

    public event Action<string>? ScriptLineAdded;

    public event Action? SettingsSaved;

    public AppSettings Settings { get; }

    public bool IsConsoleVisible { get; set; }

    public SteamSession Session { get; }

    public SteamWeb Web { get; } = new();

    public CommandCatalog Catalog { get; } = new();

    public DownloadManager Downloads { get; }

    public GameLibrary Games { get; }

    public UpdateService Updates { get; }

    public void ApplySettings()
    {
        Session.Executable = Settings.EffectiveSteamCmdPath;
        Session.StartupCommands = [.. Settings.StartupVariables.Select(pair => $"{pair.Key} {CommandText.Quote(pair.Value)}")];
    }

    public void SaveSettings()
    {
        Settings.Save();
        ApplySettings();
        SettingsSaved?.Invoke();
    }

    public void AddScriptLine(string command) => ScriptLineAdded?.Invoke(command);

    public void Dispose()
    {
        Session.Dispose();
        Web.Dispose();
    }
}

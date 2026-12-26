namespace SteamCGUI.Services;

public sealed class AppSettings
{
    public string Theme { get; set; } = "System";
    public string StartPage { get; set; } = "account";
    public List<string> HiddenPages { get; set; } = [];
    public string SteamCmdPath { get; set; } = "";
    public string DownloadFolder { get; set; } = "";
    public string AccountName { get; set; } = "";
    public bool StartSessionAutomatically { get; set; } = true;
    public bool ShowConsoleAtStart { get; set; }
    public bool HideConsoleOnWorkshopPages { get; set; } = true;
    public bool CheckForUpdates { get; set; } = true;
    public bool InstallUpdatesAutomatically { get; set; }
    public bool SignInAutomatically { get; set; }
    public bool ValidateWorkshopDownloads { get; set; } = true;
    public bool UseTitlesForFolders { get; set; }
    public int DownloadAttempts { get; set; } = 3;
    public string InstallFolder { get; set; } = "";
    public Dictionary<string, string> StartupVariables { get; set; } = [];
    public Dictionary<string, string> ModFolders { get; set; } = [];
    public List<string> CommandHistory { get; set; } = [];

    public string EffectiveSteamCmdPath => SteamCmdPath.Length > 0 ? SteamCmdPath : Path.Combine(AppPaths.SteamCmd, "steamcmd.exe");

    public static AppSettings Load() => JsonFile.Read<AppSettings>(AppPaths.Settings);

    public void Save() => JsonFile.Write(AppPaths.Settings, this);
}

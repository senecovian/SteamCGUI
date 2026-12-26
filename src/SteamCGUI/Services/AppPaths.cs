namespace SteamCGUI.Services;

public static class AppPaths
{
    public static string Data { get; } = FindDataFolder();

    public static string Settings => Path.Combine(Data, "settings.json");

    public static string Queue => Path.Combine(Data, "queue.json");

    public static string Library => Path.Combine(Data, "library.json");

    public static string Games => Path.Combine(Data, "games.json");

    public static string SteamCmd => Path.Combine(Data, "steamcmd");

    public static string Browser => Path.Combine(Data, "browser");

    public static string Builds => Path.Combine(Data, "builds");

    private static string FindDataFolder()
    {
        var portable = Path.Combine(Path.GetDirectoryName(Environment.ProcessPath)!, "data");
        try
        {
            Directory.CreateDirectory(portable);
            var probe = Path.Combine(portable, Path.GetRandomFileName());
            File.WriteAllText(probe, "");
            File.Delete(probe);
            return portable;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SteamCGUI");
        }
    }
}

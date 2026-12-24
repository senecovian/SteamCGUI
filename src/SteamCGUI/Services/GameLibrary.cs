using Microsoft.Win32;
using SteamCGUI.Models;

namespace SteamCGUI.Services;

public sealed class GameLibrary(AppSettings settings)
{
    private readonly Dictionary<uint, GameRule> _rules = JsonFile.ReadResource<List<GameRule>>("games.json").ToDictionary(rule => rule.AppId);

    public GameRule GetRule(uint appId, string name)
    {
        var rule = _rules.GetValueOrDefault(appId) ?? new GameRule { AppId = appId, Name = name };
        return settings.ModFolders.TryGetValue(appId.ToString(), out var folder) ? rule with { Folder = folder } : rule;
    }

    public string? FindModFolder(GameRule rule)
    {
        if (rule.Folder.Length == 0)
        {
            return null;
        }

        if (Path.IsPathFullyQualified(rule.Folder))
        {
            return rule.Folder;
        }

        var parts = rule.Folder.Split('/', 2);
        var root = parts[0] switch
        {
            "@home" => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "@documents" => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "@roaming" => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            _ => null
        };
        if (root is not null)
        {
            return Path.GetFullPath(Path.Combine(root, parts[1]));
        }

        return FindGameFolder(rule.AppId) is { } game ? Path.GetFullPath(Path.Combine(game, rule.Folder)) : null;
    }

    private static string? FindGameFolder(uint appId)
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
        if (key?.GetValue("SteamPath") is not string steam)
        {
            return null;
        }

        var folders = new List<string> { steam };
        var index = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
        if (File.Exists(index) && KeyValues.Parse(File.ReadAllText(index), true)["libraryfolders"] is { } libraries)
        {
            folders.AddRange(libraries.Children.Select(library => library.Get("path")).Where(path => path.Length > 0));
        }

        foreach (var folder in folders)
        {
            var manifest = Path.Combine(folder, "steamapps", $"appmanifest_{appId}.acf");
            if (!File.Exists(manifest))
            {
                continue;
            }

            var directory = KeyValues.Parse(File.ReadAllText(manifest), true)["AppState"]?.Get("installdir");
            if (!string.IsNullOrEmpty(directory))
            {
                return Path.Combine(folder, "steamapps", "common", directory);
            }
        }

        return null;
    }
}

using Microsoft.VisualBasic.FileIO;
using SteamCGUI.Models;

namespace SteamCGUI.Services;

public static class ModInstaller
{
    public static List<string> Install(LibraryItem item, GameRule rule, string destination)
    {
        if (!Directory.Exists(item.Path))
        {
            throw new DirectoryNotFoundException($"The downloaded files are missing: {item.Path}");
        }

        List<(string Source, string Target)> plan = rule.Format switch
        {
            "files" => [.. Files(item.Path, rule.Extensions).Select(file => (file, Path.Combine(destination, Path.GetFileName(file))))],
            "gma" => [.. Files(item.Path, [".gma"]).Select((file, index) => (file, Path.Combine(destination, index == 0 ? item.Id : $"{item.Id}_{index + 1}")))],
            "zomboid" => [.. ZomboidMods(item.Path).Select(folder => (folder, Path.Combine(destination, Path.GetFileName(folder))))],
            _ => [(item.Path, Path.Combine(destination, item.Id))]
        };
        if (plan.Count == 0)
        {
            throw new InvalidDataException(rule.Format == "gma"
                ? "The item has no .gma archive. Older compressed Garry's Mod items are not supported."
                : "The item has no files this game can load.");
        }

        var conflict = plan.Select(entry => entry.Target)
            .FirstOrDefault(path => Path.Exists(path) && !item.InstalledPaths.Contains(path, StringComparer.OrdinalIgnoreCase));
        if (conflict is not null)
        {
            throw new IOException($"Something that SteamCGUI did not install is already there: {conflict}");
        }

        Uninstall(item);
        Directory.CreateDirectory(destination);
        var installed = new List<string>();
        try
        {
            foreach (var (source, target) in plan)
            {
                installed.Add(target);
                if (rule.Format == "gma")
                {
                    GmaArchive.Extract(source, target);
                }
                else if (Directory.Exists(source))
                {
                    FileSystem.CopyDirectory(source, target);
                }
                else
                {
                    File.Copy(source, target);
                }
            }
        }
        catch
        {
            Recycle(installed);
            throw;
        }

        return installed;
    }

    public static void Uninstall(LibraryItem item)
    {
        Recycle(item.InstalledPaths);
        item.InstalledPaths.Clear();
    }

    public static void Recycle(IEnumerable<string> paths)
    {
        foreach (var path in paths)
        {
            if (Directory.Exists(path))
            {
                FileSystem.DeleteDirectory(path, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
            }
            else if (File.Exists(path))
            {
                FileSystem.DeleteFile(path, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
            }
        }
    }

    private static IEnumerable<string> Files(string folder, IReadOnlyList<string> extensions) =>
        Directory.EnumerateFiles(folder, "*", System.IO.SearchOption.AllDirectories)
            .Where(file => extensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase));

    private static IEnumerable<string> ZomboidMods(string folder)
    {
        var mods = Path.Combine(folder, "mods");
        return Directory.Exists(mods) ? Directory.EnumerateDirectories(mods) : [];
    }
}

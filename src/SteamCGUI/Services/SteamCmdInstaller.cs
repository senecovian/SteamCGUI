using System.IO.Compression;

namespace SteamCGUI.Services;

public static class SteamCmdInstaller
{
    private const string Address = "https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip";

    public static async Task InstallAsync(SteamWeb web, string folder, IProgress<double> progress, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(folder);
        var archive = Path.Combine(folder, "steamcmd.zip");
        try
        {
            await web.DownloadAsync(Address, archive, progress, cancellationToken);
            await ZipFile.ExtractToDirectoryAsync(archive, folder, true, cancellationToken);
        }
        finally
        {
            File.Delete(archive);
        }
    }
}

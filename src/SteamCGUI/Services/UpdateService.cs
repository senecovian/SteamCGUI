using System.Security.Cryptography;
using System.Text.Json.Serialization;
using SteamCGUI.Models;

namespace SteamCGUI.Services;

public sealed class UpdateService(SteamWeb web, string program, Version current)
{
    private const string Project = "https://github.com/senecovian/SteamCGUI/releases/";
    private const string Latest = "https://api.github.com/repos/senecovian/SteamCGUI/releases/latest";
    private const string AssetName = "SteamCGUI.exe";
    private const string DigestPrefix = "sha256:";
    private Version _onDisk = current;

    public string Program => program;

    public bool IsRestartNeeded { get; private set; }

    private string Package => program + ".new";

    private string Previous => program + ".old";

    public static string PageOf(AppRelease release) => $"{Project}tag/{Uri.EscapeDataString(release.Tag)}";

    public async Task<AppRelease?> CheckAsync(CancellationToken cancellationToken = default)
    {
        var release = await web.FindAsync<Release>(Latest, cancellationToken);
        if (release is null || !Version.TryParse(release.Tag.TrimStart('v', 'V'), out var parsed))
        {
            return null;
        }

        var version = new Version(parsed.Major, parsed.Minor, Math.Max(parsed.Build, 0), Math.Max(parsed.Revision, 0));
        if (version <= _onDisk)
        {
            return null;
        }

        var asset = release.Assets.Find(item => item.Name.Equals(AssetName, StringComparison.OrdinalIgnoreCase)
            && item.Address.StartsWith(Project, StringComparison.OrdinalIgnoreCase)
            && item.Digest?.StartsWith(DigestPrefix, StringComparison.Ordinal) == true);
        return new AppRelease(version, release.Tag, release.Notes ?? "", asset?.Address ?? "", asset?.Digest?[DigestPrefix.Length..] ?? "");
    }

    public async Task InstallAsync(AppRelease release, IProgress<double> progress, CancellationToken cancellationToken)
    {
        try
        {
            await web.DownloadAsync(release.Address, Package, progress, cancellationToken);
            await using (var stream = File.OpenRead(Package))
            {
                var hash = Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken));
                if (!hash.Equals(release.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException("The downloaded update is damaged. Try again.");
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            Replace();
            _onDisk = release.Version;
            IsRestartNeeded = true;
        }
        catch (UnauthorizedAccessException exception)
        {
            throw new InvalidOperationException($"SteamCGUI cannot change files in {Path.GetDirectoryName(program)}. Download the update from GitHub instead.", exception);
        }
        finally
        {
            TryDelete(Package);
        }
    }

    public async Task CleanUpAsync()
    {
        TryDelete(Package);
        for (var attempt = 0; attempt < 10 && !IsRestartNeeded && !TryDelete(Previous); attempt++)
        {
            await Task.Delay(1000);
        }
    }

    private void Replace()
    {
        if (IsRestartNeeded)
        {
            File.Move(Package, program, true);
            return;
        }

        File.Delete(Previous);
        File.Move(program, Previous);
        try
        {
            File.Move(Package, program);
        }
        catch
        {
            File.Move(Previous, program);
            throw;
        }
    }

    private static bool TryDelete(string path)
    {
        try
        {
            File.Delete(path);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private sealed record Release(
        [property: JsonPropertyName("tag_name")] string Tag,
        [property: JsonPropertyName("body")] string? Notes,
        [property: JsonPropertyName("assets")] List<Asset> Assets);

    private sealed record Asset(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("browser_download_url")] string Address,
        [property: JsonPropertyName("digest")] string? Digest);
}

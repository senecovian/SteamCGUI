namespace SteamCGUI.Models;

public sealed record AppRelease(Version Version, string Tag, string Notes, string Address, string Sha256)
{
    public bool CanInstall => Address.Length > 0;
}

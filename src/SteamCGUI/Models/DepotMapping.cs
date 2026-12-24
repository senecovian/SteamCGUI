namespace SteamCGUI.Models;

public sealed class DepotMapping
{
    public string DepotId { get; set; } = "";
    public string LocalPath { get; set; } = "*";
    public string DepotPath { get; set; } = ".";
    public bool Recursive { get; set; } = true;
    public string Exclusions { get; set; } = "";
}

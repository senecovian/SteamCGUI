namespace SteamCGUI.Models;

public sealed record PageOption(string Key, string Title)
{
    public override string ToString() => Title;
}

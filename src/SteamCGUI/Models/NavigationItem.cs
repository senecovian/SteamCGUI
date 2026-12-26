namespace SteamCGUI.Models;

public sealed record NavigationItem(string Key, string Title, string Glyph, string Group)
{
    public static IReadOnlyList<NavigationItem> Pages { get; } =
    [
        new("account", "Account", "\uE77B", "Steam"),
        new("apps", "Apps and servers", "\uE71D", "Steam"),
        new("appInfo", "App info and depots", "\uE946", "Steam"),
        new("workshop", "Workshop browser", "\uE774", "Workshop"),
        new("downloads", "Workshop downloads", "\uE896", "Workshop"),
        new("publish", "Workshop publishing", "\uE898", "Workshop"),
        new("build", "App builds", "\uE7B8", "Advanced"),
        new("commands", "All commands", "\uE756", "Advanced"),
        new("variables", "Variables", "\uE9E9", "Advanced"),
        new("scripts", "Scripts", "\uE943", "Advanced")
    ];

    public static NavigationItem Settings { get; } = new("settings", "Settings", "\uE713", "");

    public override string ToString() => Title;
}

public sealed class PageChoice(NavigationItem page) : ObservableModel
{
    public NavigationItem Page => page;

    public bool IsShown { get; set; }
}

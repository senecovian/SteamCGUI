namespace SteamCGUI.Models;

public sealed record InstalledApp(uint AppId, string Name, string Folder);

public sealed record LibraryFolder(string Path, string DiskSpace, string Apps);

public sealed record AppBranch(string Name, string BuildId, string Updated, string PasswordRequired, string Description);

public sealed record AppDepot(string Id, string Name, string Platform, string Size, string Manifest);

using System.Text.Json.Serialization;

namespace SteamCGUI.Models;

[JsonConverter(typeof(JsonStringEnumConverter<QueueStatus>))]
public enum QueueStatus
{
    Ready,
    Downloading,
    Saving,
    Failed
}

public sealed class QueueItem : ObservableModel
{
    public string Id { get; set; } = "";
    public uint AppId { get; set; }
    public string Title { get; set; } = "";
    public string Game { get; set; } = "";
    public long Size { get; set; }
    public long Updated { get; set; }
    public QueueStatus Status { get; set; }
    public string Error { get; set; } = "";

    [JsonIgnore]
    public string SizeText => Format.Bytes(Size);

    [JsonIgnore]
    public bool IsActive => Status is QueueStatus.Downloading or QueueStatus.Saving;

    [JsonIgnore]
    public string StatusText => (Status, Error.Length > 0) switch
    {
        (QueueStatus.Ready, true) => Error,
        (QueueStatus.Ready, false) => "Waiting",
        (QueueStatus.Saving, _) => "Copying files",
        (_, true) => $"{Status}: {Error}",
        _ => Status.ToString()
    };
}

public sealed class LibraryItem : ObservableModel
{
    public string Id { get; set; } = "";
    public uint AppId { get; set; }
    public string Title { get; set; } = "";
    public string Game { get; set; } = "";
    public string Path { get; set; } = "";
    public long Size { get; set; }
    public long Updated { get; set; }
    public DateTime Downloaded { get; set; }
    public List<string> InstalledPaths { get; set; } = [];
    public bool UpdateAvailable { get; set; }

    [JsonIgnore]
    public string SizeText => Format.Bytes(Size);

    [JsonIgnore]
    public string StatusText => (UpdateAvailable, InstalledPaths.Count > 0) switch
    {
        (true, true) => "Installed, update available",
        (true, false) => "Update available",
        (false, true) => "Installed",
        _ => "Downloaded"
    };
}

public sealed record WorkshopDetails(string Id, uint AppId, string Title, long Size, long Updated, IReadOnlyList<string> Children, string? Error)
{
    public bool IsCollection => Children.Count > 0;

    public override string ToString() => Title.Length > 0 ? $"{Title} ({Id})" : Id;
}

public sealed record StoreApp(uint AppId, string Name);

public sealed record GameRule
{
    public uint AppId { get; init; }
    public string Name { get; init; } = "";
    public string Folder { get; init; } = "";
    public string Format { get; init; } = "folder";
    public IReadOnlyList<string> Extensions { get; init; } = [];
}

public static class Format
{
    public static string Bytes(long value)
    {
        if (value <= 0)
        {
            return "";
        }

        string[] units = ["B", "KB", "MB", "GB", "TB"];
        var size = (double)value;
        var unit = 0;
        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        return $"{size:0.##} {units[unit]}";
    }
}

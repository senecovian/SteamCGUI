using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SteamCGUI.Models;

namespace SteamCGUI.Services;

public sealed class SteamWeb : IDisposable
{
    private const string Remote = "https://api.steampowered.com/ISteamRemoteStorage/";
    private readonly HttpClient _client = new() { Timeout = TimeSpan.FromSeconds(60), DefaultRequestHeaders = { { "User-Agent", "SteamCGUI" } } };
    private readonly Dictionary<string, string> _games = JsonFile.Read<Dictionary<string, string>>(AppPaths.Games);

    public async Task<IReadOnlyList<StoreApp>> SearchAppsAsync(string text, CancellationToken cancellationToken = default)
    {
        using var document = await _client.GetFromJsonAsync<JsonDocument>(
            $"https://steamcommunity.com/actions/SearchApps/{Uri.EscapeDataString(text)}", cancellationToken);
        return document is null || document.RootElement.ValueKind != JsonValueKind.Array ? []
            : [.. document.RootElement.EnumerateArray().Select(item => new StoreApp((uint)Number(item, "appid"), Text(item, "name")))];
    }

    public async Task<string> GetGameNameAsync(uint appId, CancellationToken cancellationToken = default)
    {
        var key = appId.ToString();
        if (_games.TryGetValue(key, out var cached))
        {
            return cached;
        }

        try
        {
            using var document = await _client.GetFromJsonAsync<JsonDocument>(
                $"https://store.steampowered.com/api/appdetails?filters=basic&appids={key}", cancellationToken);
            if (document is not null && document.RootElement.TryGetProperty(key, out var entry)
                && entry.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object)
            {
                var name = Text(data, "name");
                _games[key] = name;
                JsonFile.Write(AppPaths.Games, _games);
                return name;
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException)
        {
        }

        return $"App {key}";
    }

    public async Task<IReadOnlyList<WorkshopDetails>> GetDetailsAsync(IEnumerable<string> ids, CancellationToken cancellationToken = default)
    {
        var requested = ids.Distinct().ToArray();
        var children = new Dictionary<string, List<string>>();
        var results = new List<WorkshopDetails>();
        foreach (var batch in requested.Chunk(100))
        {
            using var collections = await PostAsync("GetCollectionDetails/v1/", "collectioncount", batch, cancellationToken);
            foreach (var item in Entries(collections, "collectiondetails"))
            {
                if (Number(item, "result") == 1 && item.TryGetProperty("children", out var list) && list.ValueKind == JsonValueKind.Array)
                {
                    children[Text(item, "publishedfileid")] = [.. list.EnumerateArray().Select(child => Text(child, "publishedfileid"))];
                }
            }

            using var details = await PostAsync("GetPublishedFileDetails/v1/", "itemcount", batch, cancellationToken);
            foreach (var item in Entries(details, "publishedfiledetails"))
            {
                var id = Text(item, "publishedfileid");
                var result = Number(item, "result");
                results.Add(new WorkshopDetails(id, (uint)Number(item, "consumer_app_id"), Text(item, "title"), Number(item, "file_size"),
                    Number(item, "time_updated"), children.GetValueOrDefault(id) ?? [],
                    result == 1 ? null : "The item is private, removed or not visible to anonymous requests."));
            }
        }

        return results;
    }

    public async Task<T?> FindAsync<T>(string address, CancellationToken cancellationToken) where T : class
    {
        using var response = await _client.GetAsync(address, cancellationToken);
        return response.StatusCode == HttpStatusCode.NotFound
            ? null
            : await response.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<T>(cancellationToken);
    }

    public async Task DownloadAsync(string address, string path, IProgress<double> progress, CancellationToken cancellationToken)
    {
        using var response = await _client.GetAsync(address, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        var total = response.Content.Headers.ContentLength;
        await using var source = await response.Content.ReadAsStreamAsync(cancellationToken);
        await using var target = File.Create(path);
        var buffer = new byte[81920];
        long written = 0;
        int count;
        while ((count = await source.ReadAsync(buffer, cancellationToken)) > 0)
        {
            await target.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
            written += count;
            if (total > 0)
            {
                progress.Report(100.0 * written / total.Value);
            }
        }
    }

    public void Dispose() => _client.Dispose();

    private async Task<JsonDocument> PostAsync(string method, string countName, string[] ids, CancellationToken cancellationToken)
    {
        var fields = new Dictionary<string, string> { [countName] = ids.Length.ToString() };
        for (var index = 0; index < ids.Length; index++)
        {
            fields[$"publishedfileids[{index}]"] = ids[index];
        }

        using var content = new FormUrlEncodedContent(fields);
        using var response = await _client.PostAsync(Remote + method, content, cancellationToken);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
    }

    private static IEnumerable<JsonElement> Entries(JsonDocument document, string name) =>
        document.RootElement.TryGetProperty("response", out var response) && response.TryGetProperty(name, out var list)
        && list.ValueKind == JsonValueKind.Array ? list.EnumerateArray() : [];

    private static string Text(JsonElement element, string name) => element.TryGetProperty(name, out var value) ? value.ToString() : "";

    private static long Number(JsonElement element, string name) => long.TryParse(Text(element, name), out var value) ? value : 0;
}

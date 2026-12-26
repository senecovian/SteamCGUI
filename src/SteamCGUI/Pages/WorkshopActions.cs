using System.Windows;
using SteamCGUI.Models;
using SteamCGUI.Services;
using SteamCGUI.Windows;

namespace SteamCGUI.Pages;

public static class WorkshopActions
{
    public static async Task<int> AddAsync(DependencyObject owner, AppServices services, string text, uint fallbackAppId)
    {
        var ids = DownloadManager.ParseIds(text);
        if (ids.Count == 0)
        {
            throw new FormatException("No Workshop links or item IDs were found.");
        }

        var visited = new HashSet<string>(ids);
        var items = new List<WorkshopDetails>();
        var pending = new Queue<WorkshopDetails>(await services.Web.GetDetailsAsync(ids));
        while (pending.TryDequeue(out var detail))
        {
            if (!detail.IsCollection)
            {
                items.Add(detail);
                continue;
            }

            var children = await services.Web.GetDetailsAsync(detail.Children.Where(visited.Add));
            var dialog = new CollectionWindow(detail.Title, children);
            if (!Dialogs.ShowDialog(dialog, owner))
            {
                continue;
            }

            foreach (var child in dialog.SelectedItems)
            {
                pending.Enqueue(child);
            }
        }

        return await services.Downloads.AddAsync(items, fallbackAppId);
    }
}

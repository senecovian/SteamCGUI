using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SteamCGUI.Controls;

public static class Grids
{
    public static IReadOnlyList<T> Selection<T>(this DataGrid grid) =>
        [.. grid.SelectedItems.OfType<T>().OrderBy(item => grid.Items.IndexOf(item))];

    public static bool IsOnRow(MouseButtonEventArgs e)
    {
        var current = e.OriginalSource as Visual;
        while (current is not null and not DataGridRow)
        {
            current = VisualTreeHelper.GetParent(current) as Visual;
        }

        return current is not null;
    }
}

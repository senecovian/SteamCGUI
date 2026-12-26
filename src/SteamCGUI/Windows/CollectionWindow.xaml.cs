using System.Windows;
using SteamCGUI.Models;

namespace SteamCGUI.Windows;

public partial class CollectionWindow : Window
{
    private readonly IReadOnlyList<WorkshopDetails> _items;

    public CollectionWindow(string title, IReadOnlyList<WorkshopDetails> items)
    {
        InitializeComponent();
        _items = items;
        titleText.Text = title;
        itemsList.ItemsSource = items;
        Select(items.Where(item => item.Error is null));
    }

    public IReadOnlyList<WorkshopDetails> SelectedItems => [.. _items.Where(itemsList.SelectedItems.Contains)];

    private void Select(IEnumerable<WorkshopDetails> items)
    {
        WorkshopDetails[] selection = [.. items];
        itemsList.UnselectAll();
        foreach (var item in selection)
        {
            itemsList.SelectedItems.Add(item);
        }
    }

    private void ToggleButton_Click(object sender, RoutedEventArgs e) => Select(_items.Except(SelectedItems));

    private void AddButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}

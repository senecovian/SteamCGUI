using SteamCGUI.Models;

namespace SteamCGUI.Forms;

public partial class CollectionDialog : Form
{
    public CollectionDialog(string title, IEnumerable<WorkshopDetails> items)
    {
        InitializeComponent();
        titleLabel.Text = title;
        foreach (var item in items)
        {
            itemsList.Items.Add(item, item.Error is null);
        }
    }

    public IReadOnlyList<WorkshopDetails> SelectedItems => [.. itemsList.CheckedItems.Cast<WorkshopDetails>()];

    private void ToggleButton_Click(object? sender, EventArgs e)
    {
        for (var index = 0; index < itemsList.Items.Count; index++)
        {
            itemsList.SetItemChecked(index, !itemsList.GetItemChecked(index));
        }
    }
}

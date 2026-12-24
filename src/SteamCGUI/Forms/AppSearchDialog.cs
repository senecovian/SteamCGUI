using System.ComponentModel;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Forms;

public partial class AppSearchDialog : Form
{
    private readonly SortableBindingList<StoreApp> _results = [];
    private readonly SteamWeb _web;

    public AppSearchDialog(SteamWeb web)
    {
        InitializeComponent();
        _web = web;
        resultsGrid.DataSource = _results;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public StoreApp? SelectedApp { get; private set; }

    private async void SearchButton_Click(object? sender, EventArgs e) => await SearchAsync();

    private async void SearchBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await SearchAsync();
        }
    }

    private async Task SearchAsync()
    {
        var text = searchBox.Text.Trim();
        if (text.Length == 0)
        {
            return;
        }

        searchButton.Enabled = false;
        await Dialogs.GuardAsync(this, async () =>
        {
            var results = await _web.SearchAppsAsync(text);
            if (!IsDisposed)
            {
                _results.Replace(results);
            }
        });
        searchButton.Enabled = true;
    }

    private void ResultsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            Choose();
        }
    }

    private void ChooseButton_Click(object? sender, EventArgs e) => Choose();

    private void Choose()
    {
        SelectedApp = resultsGrid.SelectedItems<StoreApp>().FirstOrDefault();
        if (SelectedApp is not null)
        {
            DialogResult = DialogResult.OK;
        }
    }
}

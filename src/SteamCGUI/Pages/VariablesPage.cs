using SteamCGUI.Models;

namespace SteamCGUI.Pages;

public partial class VariablesPage : PageControl
{
    private readonly SortableBindingList<SteamVariable> _visible = [];

    public VariablesPage()
    {
        InitializeComponent();
        variablesGrid.DataSource = _visible;
    }

    protected override void OnAttached()
    {
        Services.Catalog.Changed += FillGrid;
        FillGrid();
    }

    private SteamVariable? Selected => variablesGrid.SelectedItems<SteamVariable>().FirstOrDefault();

    private void FillGrid()
    {
        var search = searchBox.Text.Trim();
        _visible.Replace(Services.Catalog.Variables.Where(variable =>
            (!changedBox.Checked || variable.ApplyAtStartup || variable.Value != variable.DefaultValue)
            && (variable.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || variable.Description.Contains(search, StringComparison.OrdinalIgnoreCase))));
    }

    private void SearchBox_TextChanged(object? sender, EventArgs e) => FillGrid();

    private void ChangedBox_CheckedChanged(object? sender, EventArgs e) => FillGrid();

    private void VariablesGrid_SelectionChanged(object? sender, EventArgs e)
    {
        var variable = Selected;
        setButton.Enabled = variable is not null;
        defaultButton.Enabled = variable is not null;
        valueBox.Text = variable is null ? "" : Services.Settings.StartupVariables.GetValueOrDefault(variable.Name, variable.Value);
        startupBox.Checked = variable?.ApplyAtStartup == true;
    }

    private async void RefreshButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        refreshButton.Enabled = false;
        try
        {
            await Services.Catalog.RefreshAsync(Services.Session);
        }
        finally
        {
            refreshButton.Enabled = true;
        }
    });

    private async void SetButton_Click(object? sender, EventArgs e) => await SetAsync(valueBox.Text, startupBox.Checked);

    private async void DefaultButton_Click(object? sender, EventArgs e) => await SetAsync(Selected?.DefaultValue ?? "", false);

    private async void ValueBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await SetAsync(valueBox.Text, startupBox.Checked);
        }
    }

    private async Task SetAsync(string value, bool keep) => await GuardAsync(async () =>
    {
        if (Selected is not { } variable)
        {
            return;
        }

        (await Services.Session.ExecuteAsync($"{variable.Name} {CommandText.Quote(value)}")).ThrowIfFailed();
        variable.Value = value;
        variable.ApplyAtStartup = keep;
        if (keep)
        {
            Services.Settings.StartupVariables[variable.Name] = value;
        }
        else
        {
            Services.Settings.StartupVariables.Remove(variable.Name);
        }

        Services.SaveSettings();
        _visible.ResetItem(_visible.IndexOf(variable));
        valueBox.Text = value;
        startupBox.Checked = keep;
    });
}

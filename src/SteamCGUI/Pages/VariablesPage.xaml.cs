using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SteamCGUI.Models;

namespace SteamCGUI.Pages;

public partial class VariablesPage : PageView
{
    private readonly ObservableCollection<SteamVariable> _visible = [];

    public VariablesPage()
    {
        InitializeComponent();
        variablesGrid.ItemsSource = _visible;
    }

    protected override void OnAttached()
    {
        Services.Catalog.Changed += FillGrid;
        FillGrid();
    }

    private SteamVariable? Selected => variablesGrid.SelectedItem as SteamVariable;

    private void FillGrid()
    {
        var search = searchBox.Text.Trim();
        _visible.Replace(Services.Catalog.Variables.Where(variable =>
            (changedBox.IsChecked != true || variable.ApplyAtStartup || variable.Value != variable.DefaultValue)
            && (variable.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || variable.Description.Contains(search, StringComparison.OrdinalIgnoreCase))));
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => FillGrid();

    private void ChangedBox_Click(object sender, RoutedEventArgs e) => FillGrid();

    private void VariablesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var variable = Selected;
        editPanel.IsEnabled = variable is not null;
        selectedText.Text = variable?.Name ?? "Select a variable to change it";
        valueBox.Text = variable is null ? "" : Services.Settings.StartupVariables.GetValueOrDefault(variable.Name, variable.Value);
        startupBox.IsChecked = variable?.ApplyAtStartup == true;
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        refreshButton.IsEnabled = false;
        try
        {
            await Services.Catalog.RefreshAsync(Services.Session);
        }
        finally
        {
            refreshButton.IsEnabled = true;
        }
    });

    private async void SetButton_Click(object sender, RoutedEventArgs e) => await SetAsync(valueBox.Text, startupBox.IsChecked == true);

    private async void DefaultButton_Click(object sender, RoutedEventArgs e) => await SetAsync(Selected?.DefaultValue ?? "", false);

    private async void ValueBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            await SetAsync(valueBox.Text, startupBox.IsChecked == true);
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
        variable.NotifyChanged();
        valueBox.Text = value;
        startupBox.IsChecked = keep;
    });
}

using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using SteamCGUI.Controls;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Windows;

public partial class AppSearchWindow : Window
{
    private readonly ObservableCollection<StoreApp> _results = [];
    private readonly SteamWeb _web;

    public AppSearchWindow(SteamWeb web)
    {
        InitializeComponent();
        _web = web;
        resultsGrid.ItemsSource = _results;
        searchBox.Focus();
    }

    public StoreApp? SelectedApp { get; private set; }

    private async void SearchButton_Click(object sender, RoutedEventArgs e) => await SearchAsync();

    private async void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            await SearchAsync();
        }
    }

    private async Task SearchAsync()
    {
        var text = searchBox.Text.Trim();
        if (text.Length == 0 || !searchButton.IsEnabled)
        {
            return;
        }

        searchButton.IsEnabled = false;
        await Dialogs.GuardAsync(this, async () =>
        {
            _results.Replace(await _web.SearchAppsAsync(text));
            resultsGrid.SelectedIndex = 0;
        });
        searchButton.IsEnabled = true;
    }

    private void ResultsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Grids.IsOnRow(e))
        {
            Choose();
        }
    }

    private void ChooseButton_Click(object sender, RoutedEventArgs e) => Choose();

    private void Choose()
    {
        SelectedApp = resultsGrid.SelectedItem as StoreApp;
        if (SelectedApp is not null)
        {
            DialogResult = true;
        }
    }
}

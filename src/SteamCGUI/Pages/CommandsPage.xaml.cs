using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SteamCGUI.Models;

namespace SteamCGUI.Pages;

public partial class CommandsPage : PageView
{
    public CommandsPage()
    {
        InitializeComponent();
    }

    protected override void OnAttached()
    {
        Services.Catalog.Changed += FillList;
        FillList();
    }

    private void FillList()
    {
        var search = searchBox.Text.Trim();
        var selected = editor.Command?.Name;
        CommandDefinition[] matches =
        [
            .. Services.Catalog.Commands.Where(command => command.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || command.Description.Contains(search, StringComparison.OrdinalIgnoreCase))
                .OrderBy(command => command.Category).ThenBy(command => command.Name)
        ];
        var view = new ListCollectionView(matches);
        view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(CommandDefinition.Category)));
        commandList.ItemsSource = view;
        commandList.SelectedItem = Array.Find(matches, command => command.Name == selected);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => FillList();

    private void CommandList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (commandList.SelectedItem is CommandDefinition command && !ReferenceEquals(command, editor.Command))
        {
            editor.SetCommand(command);
            buttonPanel.IsEnabled = true;
        }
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

    private async void RunButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        var text = editor.Build();
        foreach (var secret in editor.Secrets)
        {
            Services.Session.AddSecret(secret);
        }

        Services.ShowConsole();
        (await RunAsync(editor.Command!, text)).ThrowIfFailed();
    });

    private async void ScriptButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(() =>
    {
        Services.AddScriptLine(editor.Build());
        return Task.CompletedTask;
    });

    private async void CopyButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(() =>
    {
        Clipboard.SetText(editor.Build());
        return Task.CompletedTask;
    });
}

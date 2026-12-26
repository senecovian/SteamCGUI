using System.Windows;
using SteamCGUI.Services;

namespace SteamCGUI.Windows;

public partial class ResultWindow : Window
{
    public ResultWindow(string command, string text)
    {
        InitializeComponent();
        titleText.Text = command;
        resultBox.Text = text;
    }

    private async void CopyButton_Click(object sender, RoutedEventArgs e) => await Dialogs.GuardAsync(this, () =>
    {
        Clipboard.SetText(resultBox.Text);
        return Task.CompletedTask;
    });
}

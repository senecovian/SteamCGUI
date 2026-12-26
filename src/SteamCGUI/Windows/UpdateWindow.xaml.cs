using System.Windows;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Windows;

public partial class UpdateWindow : Window
{
    private readonly AppRelease _release;

    public UpdateWindow(AppRelease release)
    {
        InitializeComponent();
        _release = release;
        titleText.Text = $"SteamCGUI {release.Version}";
        detailText.Text = $"You have version {App.ProductVersion}.";
        updateButton.Visibility = release.CanInstall ? Visibility.Visible : Visibility.Collapsed;
        notesBox.Document = ReleaseNotes.Create(release.Notes.Length > 0 ? release.Notes : "This release has no description.");
    }

    private void UpdateButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;

    private void PageButton_Click(object sender, RoutedEventArgs e) => Dialogs.Open(UpdateService.PageOf(_release));
}

using System.Windows;

namespace SteamCGUI.Windows;

public partial class WelcomeWindow : Window
{
    public WelcomeWindow()
    {
        InitializeComponent();
    }

    public bool DownloadChosen { get; private set; }

    private void DownloadButton_Click(object sender, RoutedEventArgs e)
    {
        DownloadChosen = true;
        DialogResult = true;
    }

    private void ExistingButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}

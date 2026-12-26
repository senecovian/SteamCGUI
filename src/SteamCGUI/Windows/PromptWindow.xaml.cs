using System.Windows;
using SteamCGUI.Session;

namespace SteamCGUI.Windows;

public partial class PromptWindow : Window
{
    private readonly bool _password;

    public PromptWindow(PromptKind kind)
    {
        InitializeComponent();
        _password = kind == PromptKind.Password;
        promptText.Text = _password
            ? "Enter the password for this Steam account."
            : "Enter the Steam Guard code from your email or the Steam Mobile app.";
        passwordBox.Visibility = _password ? Visibility.Visible : Visibility.Collapsed;
        codeBox.Visibility = _password ? Visibility.Collapsed : Visibility.Visible;
        if (_password)
        {
            passwordBox.Focus();
        }
        else
        {
            codeBox.Focus();
        }
    }

    public string Input => _password ? passwordBox.Password : codeBox.Text;

    private void SubmitButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}

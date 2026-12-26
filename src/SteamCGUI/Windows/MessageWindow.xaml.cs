using System.Windows;

namespace SteamCGUI.Windows;

public enum MessageKind
{
    Information,
    Question,
    Error
}

public partial class MessageWindow : Window
{
    public MessageWindow(MessageKind kind, string message, string accept, string? cancel)
    {
        InitializeComponent();
        messageText.Text = message;
        acceptButton.Content = accept;
        if (cancel is null)
        {
            cancelButton.Visibility = Visibility.Collapsed;
            acceptButton.IsDefault = true;
            acceptButton.IsCancel = true;
            acceptButton.Focus();
        }
        else
        {
            cancelButton.Content = cancel;
            cancelButton.Focus();
        }

        var (glyph, brush) = kind switch
        {
            MessageKind.Error => ("\uEA39", "SystemFillColorCriticalBrush"),
            MessageKind.Question => ("\uE7BA", "SystemFillColorCautionBrush"),
            _ => ("\uE946", "AccentTextFillColorPrimaryBrush")
        };
        symbol.Text = glyph;
        symbol.SetResourceReference(ForegroundProperty, brush);
    }

    private void AcceptButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}

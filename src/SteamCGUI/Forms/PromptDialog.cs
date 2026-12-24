using SteamCGUI.Session;

namespace SteamCGUI.Forms;

public partial class PromptDialog : Form
{
    public PromptDialog(PromptKind kind)
    {
        InitializeComponent();
        inputBox.UseSystemPasswordChar = kind == PromptKind.Password;
        promptLabel.Text = kind == PromptKind.Password
            ? "Enter the password for this Steam account."
            : "Enter the Steam Guard code from your email or the Steam Mobile app.";
    }

    public string Input => inputBox.Text;
}

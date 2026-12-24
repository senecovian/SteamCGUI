using SteamCGUI.Services;

namespace SteamCGUI.Forms;

public partial class AboutDialog : Form
{
    public AboutDialog()
    {
        InitializeComponent();
        nameLabel.Text = $"{Application.ProductName} {typeof(AboutDialog).Assembly.GetName().Version?.ToString(3)}, by {Application.CompanyName}";
        licenseBox.Text = JsonFile.ReadResourceText("LICENSE").ReplaceLineEndings();
        licenseBox.Select(0, 0);
    }
}

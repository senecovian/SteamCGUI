using SteamCGUI.Session;

namespace SteamCGUI.Pages;

public partial class AccountPage : PageControl
{
    public AccountPage()
    {
        InitializeComponent();
    }

    protected override void OnAttached()
    {
        nameBox.Text = Services.Settings.AccountName;
        rememberBox.Checked = Services.Settings.AccountName.Length > 0;
        automaticBox.Checked = Services.Settings.SignInAutomatically;
    }

    private async void SignInButton_Click(object? sender, EventArgs e) => await SignInAsync(nameBox.Text.Trim());

    private async void AnonymousButton_Click(object? sender, EventArgs e) => await SignInAsync("anonymous");

    private async void SignIn_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await SignInAsync(nameBox.Text.Trim());
        }
    }

    private async Task SignInAsync(string account) => await GuardAsync(async () =>
    {
        if (account.Length == 0)
        {
            throw new FormatException("Enter your Steam account name.");
        }

        var anonymous = account.Equals("anonymous", StringComparison.OrdinalIgnoreCase);
        var password = anonymous ? null : passwordBox.Text;
        var code = anonymous ? null : guardBox.Text;
        passwordBox.Clear();
        guardBox.Clear();
        if (!anonymous)
        {
            Services.Settings.AccountName = rememberBox.Checked ? account : "";
        }

        Services.Settings.SignInAutomatically = automaticBox.Checked;
        Services.SaveSettings();
        layout.Enabled = false;
        try
        {
            Show(await Services.Session.LoginAsync(account, password, code));
        }
        finally
        {
            layout.Enabled = true;
        }
    });

    private async void SignOutButton_Click(object? sender, EventArgs e) => await GuardAsync(async () => Show(await RunAsync("logoff")));

    private async void ClearButton_Click(object? sender, EventArgs e) => await GuardAsync(async () => Show(await RunAsync("clear_credentials")));

    private async void OutputButton_Click(object? sender, EventArgs e) => await GuardAsync(async () => Show(await RunAsync(CommandName(sender))));

    private async void CommandItem_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        if (await OpenCommandAsync(CommandName(sender)) is { } result)
        {
            Show(result);
        }
    });

    private void Show(CommandResult result)
    {
        outputBox.Text = string.Join(Environment.NewLine, result.Lines);
        result.ThrowIfFailed();
    }
}

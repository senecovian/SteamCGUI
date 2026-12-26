using System.Windows;
using System.Windows.Input;
using SteamCGUI.Session;

namespace SteamCGUI.Pages;

public partial class AccountPage : PageView
{
    public AccountPage()
    {
        InitializeComponent();
    }

    public override bool IsCompact => true;

    protected override void OnAttached()
    {
        nameBox.Text = Services.Settings.AccountName;
        rememberBox.IsChecked = Services.Settings.AccountName.Length > 0;
        automaticBox.IsChecked = Services.Settings.SignInAutomatically;
    }

    private async void SignInButton_Click(object sender, RoutedEventArgs e) => await SignInAsync(nameBox.Text.Trim());

    private async void AnonymousButton_Click(object sender, RoutedEventArgs e) => await SignInAsync("anonymous");

    private async void SignIn_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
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
        var password = anonymous ? null : passwordBox.Password;
        var code = anonymous ? null : guardBox.Text;
        passwordBox.Clear();
        guardBox.Clear();
        if (!anonymous)
        {
            Services.Settings.AccountName = rememberBox.IsChecked == true ? account : "";
        }

        Services.Settings.SignInAutomatically = automaticBox.IsChecked == true;
        Services.SaveSettings();
        layout.IsEnabled = false;
        try
        {
            Show(await Services.Session.LoginAsync(account, password, code));
        }
        finally
        {
            layout.IsEnabled = true;
        }
    });

    private async void SignOutButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () => Show(await RunAsync("logoff")));

    private async void ClearButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () => Show(await RunAsync("clear_credentials")));

    private async void OutputButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () => Show(await RunAsync(CommandName(sender))));

    private async void CommandItem_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        if (await OpenCommandAsync(CommandName(sender)) is { } result)
        {
            Show(result);
        }
    });

    private void Show(CommandResult result)
    {
        Services.ShowConsole();
        result.ThrowIfFailed();
    }
}

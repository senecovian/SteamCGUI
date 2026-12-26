using System.Diagnostics;
using System.Windows;
using SteamCGUI.Models;
using SteamCGUI.Windows;

namespace SteamCGUI.Services;

public static class Dialogs
{
    public static async Task GuardAsync(DependencyObject owner, Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception)
        {
            if (FindWindow(owner) is { } window)
            {
                ShowError(window, exception.Message);
            }
        }
    }

    public static void ShowError(DependencyObject? owner, string message) =>
        ShowDialog(new MessageWindow(MessageKind.Error, message, "OK", null), owner);

    public static void ShowInformation(DependencyObject? owner, string message) =>
        ShowDialog(new MessageWindow(MessageKind.Information, message, "OK", null), owner);

    public static bool Confirm(DependencyObject owner, string question, string action) =>
        ShowDialog(new MessageWindow(MessageKind.Question, question, action, "Cancel"), owner);

    public static bool ShowDialog(Window dialog, DependencyObject? owner)
    {
        if (owner is not null && FindWindow(owner) is { } window)
        {
            dialog.Owner = window;
        }
        else
        {
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        return dialog.ShowDialog() == true;
    }

    public static void Open(string target) => Process.Start(new ProcessStartInfo(target) { UseShellExecute = true })?.Dispose();

    public static uint ParseAppId(string text) => uint.TryParse(text.Trim(), out var appId) && appId > 0
        ? appId
        : throw new FormatException("Enter a numeric App ID, or use Search.");

    public static bool IsSensitive(string command)
    {
        var parts = CommandText.Split(command);
        return parts.Count > 0 && (parts[0].ToLowerInvariant() is "login" or "logon" && parts.Count > 2
            || parts[0].Equals("set_steam_guard_code", StringComparison.OrdinalIgnoreCase)
            || command.Contains("password", StringComparison.OrdinalIgnoreCase));
    }

    private static Window? FindWindow(DependencyObject owner) => Window.GetWindow(owner) is { IsVisible: true } window ? window : null;
}

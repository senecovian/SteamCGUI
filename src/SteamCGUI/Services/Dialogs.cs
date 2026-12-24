using System.Diagnostics;
using SteamCGUI.Models;

namespace SteamCGUI.Services;

public static class Dialogs
{
    public static async Task GuardAsync(Control owner, Func<Task> action)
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
            if (!owner.IsDisposed)
            {
                ShowError(owner, exception.Message);
            }
        }
    }

    public static void ShowError(Control owner, string message) => Show(owner, message, TaskDialogIcon.Error);

    public static void ShowInformation(Control owner, string message) => Show(owner, message, TaskDialogIcon.Information);

    public static bool Confirm(Control owner, string question, string action)
    {
        var accept = new TaskDialogButton(action);
        var page = new TaskDialogPage
        {
            Caption = Application.ProductName,
            Heading = question,
            Icon = TaskDialogIcon.Warning,
            AllowCancel = true,
            Buttons = { accept, TaskDialogButton.Cancel },
            DefaultButton = TaskDialogButton.Cancel
        };
        return TaskDialog.ShowDialog(owner.FindForm()!, page) == accept;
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

    private static void Show(Control owner, string message, TaskDialogIcon icon)
    {
        var page = new TaskDialogPage { Caption = Application.ProductName, Text = message, Icon = icon, AllowCancel = true };
        if (owner.FindForm() is { } form)
        {
            TaskDialog.ShowDialog(form, page);
        }
        else
        {
            TaskDialog.ShowDialog(page);
        }
    }
}

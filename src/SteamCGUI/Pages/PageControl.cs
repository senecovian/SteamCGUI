using System.ComponentModel;
using SteamCGUI.Forms;
using SteamCGUI.Models;
using SteamCGUI.Services;
using SteamCGUI.Session;

namespace SteamCGUI.Pages;

public class PageControl : UserControl
{
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    protected AppServices Services { get; private set; } = null!;

    public void Attach(AppServices services)
    {
        Services = services;
        OnAttached();
    }

    public virtual void OnActivated()
    {
    }

    protected virtual void OnAttached()
    {
    }

    protected Task GuardAsync(Func<Task> action) => Dialogs.GuardAsync(this, action);

    protected async Task<CommandResult> RunAsync(CommandDefinition command, string text)
    {
        if (command.Confirm && !Dialogs.Confirm(this, $"Run {command.Name}?", "Run"))
        {
            throw new OperationCanceledException();
        }

        return await Services.Session.ExecuteAsync(text);
    }

    protected async Task<CommandResult> RunAsync(string name, params string[] values)
    {
        var command = Services.Catalog[name];
        var arguments = command.Parameters.Zip(values).ToDictionary(pair => pair.First.Name, pair => pair.Second);
        return await RunAsync(command, command.Build(arguments));
    }

    protected async Task<CommandResult?> OpenCommandAsync(string name, IReadOnlyDictionary<string, string>? values = null)
    {
        using var dialog = new CommandDialog(Services, Services.Catalog[name], values);
        return dialog.ShowDialog(this) == DialogResult.OK ? await RunAsync(dialog.Command, dialog.CommandText) : null;
    }

    protected static string CommandName(object? sender) => (string)((ToolStripItem)sender!).Tag!;

    protected static void Browse(FolderBrowserDialog dialog, TextBox target)
    {
        dialog.InitialDirectory = target.Text;
        if (dialog.ShowDialog(target.FindForm()) == DialogResult.OK)
        {
            target.Text = dialog.SelectedPath;
        }
    }

    protected void SearchApp(TextBox target)
    {
        using var dialog = new AppSearchDialog(Services.Web);
        if (dialog.ShowDialog(this) == DialogResult.OK && dialog.SelectedApp is { } app)
        {
            target.Text = app.AppId.ToString();
        }
    }
}

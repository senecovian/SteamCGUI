using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SteamCGUI.Models;
using SteamCGUI.Services;
using SteamCGUI.Session;
using SteamCGUI.Windows;

namespace SteamCGUI.Pages;

public class PageView : UserControl
{
    protected const string VdfFilter = "Valve data files (*.vdf)|*.vdf";
    protected const string AllFilesFilter = "|All files (*.*)|*.*";

    protected AppServices Services { get; private set; } = null!;

    public virtual bool IsCompact => false;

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
        var dialog = new CommandWindow(Services, Services.Catalog[name], values);
        return Dialogs.ShowDialog(dialog, this) ? await RunAsync(dialog.Command, dialog.CommandText) : null;
    }

    protected void ShowResult(CommandResult? result)
    {
        if (result is null)
        {
            return;
        }

        result.ThrowIfFailed();
        var text = string.Join(Environment.NewLine, result.Lines).Trim();
        if (text.Length > 0 && !Services.IsConsoleVisible)
        {
            Dialogs.ShowDialog(new ResultWindow(CommandText.Split(result.Command)[0], text), this);
        }
    }

    protected static string CommandName(object sender) => (string)((FrameworkElement)sender).Tag;

    protected string? ChooseFolder(string initial)
    {
        var dialog = new OpenFolderDialog();
        if (Directory.Exists(initial))
        {
            dialog.InitialDirectory = initial;
        }

        return dialog.ShowDialog(Window.GetWindow(this)) == true ? dialog.FolderName : null;
    }

    protected void Browse(TextBox target) => target.Text = ChooseFolder(target.Text.Trim()) ?? target.Text;

    protected string? ChooseFile(string filter)
    {
        var dialog = new OpenFileDialog { Filter = filter };
        return dialog.ShowDialog(Window.GetWindow(this)) == true ? dialog.FileName : null;
    }

    protected string? ChooseSaveFile(string filter, string extension)
    {
        var dialog = new SaveFileDialog { Filter = filter, DefaultExt = extension };
        return dialog.ShowDialog(Window.GetWindow(this)) == true ? dialog.FileName : null;
    }

    protected StoreApp? FindApp()
    {
        var dialog = new AppSearchWindow(Services.Web);
        return Dialogs.ShowDialog(dialog, this) ? dialog.SelectedApp : null;
    }

    protected void SearchApp(TextBox target) => target.Text = FindApp()?.AppId.ToString() ?? target.Text;
}

using System.Windows;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Windows;

public partial class CommandWindow : Window
{
    private readonly AppServices _services;

    public CommandWindow(AppServices services, CommandDefinition command, IReadOnlyDictionary<string, string>? values)
    {
        InitializeComponent();
        _services = services;
        editor.SetCommand(command, values);
    }

    public CommandDefinition Command => editor.Command!;

    public string CommandText { get; private set; } = "";

    private void RunButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryBuild(out var text))
        {
            return;
        }

        foreach (var secret in editor.Secrets)
        {
            _services.Session.AddSecret(secret);
        }

        CommandText = text;
        DialogResult = true;
    }

    private void ScriptButton_Click(object sender, RoutedEventArgs e)
    {
        if (TryBuild(out var text))
        {
            DialogResult = false;
            _services.AddScriptLine(text);
        }
    }

    private bool TryBuild(out string text)
    {
        try
        {
            text = editor.Build();
            return true;
        }
        catch (FormatException exception)
        {
            text = "";
            Dialogs.ShowError(this, exception.Message);
            return false;
        }
    }
}

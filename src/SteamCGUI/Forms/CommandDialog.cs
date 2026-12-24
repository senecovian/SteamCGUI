using System.ComponentModel;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Forms;

public partial class CommandDialog : Form
{
    private readonly AppServices _services;

    public CommandDialog(AppServices services, CommandDefinition command, IReadOnlyDictionary<string, string>? values)
    {
        InitializeComponent();
        _services = services;
        editor.SetCommand(command, values);
    }

    public CommandDefinition Command => editor.Command!;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string CommandText { get; private set; } = "";

    private void RunButton_Click(object? sender, EventArgs e)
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
        DialogResult = DialogResult.OK;
    }

    private void ScriptButton_Click(object? sender, EventArgs e)
    {
        if (TryBuild(out var text))
        {
            _services.AddScriptLine(text);
            DialogResult = DialogResult.Cancel;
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

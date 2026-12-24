using System.ComponentModel;
using SteamCGUI.Models;

namespace SteamCGUI.Controls;

public partial class CommandEditor : UserControl
{
    private CommandArguments? _arguments;

    public CommandEditor()
    {
        InitializeComponent();
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CommandDefinition? Command { get; private set; }

    public IEnumerable<string> Secrets => Command is null || _arguments is null ? [] : Command.Parameters
        .Where(parameter => parameter.Type == ParameterType.Secret)
        .Select(parameter => _arguments.Values.GetValueOrDefault(parameter.Name, ""))
        .Where(value => value.Length > 0);

    public void SetCommand(CommandDefinition command, IReadOnlyDictionary<string, string>? values = null)
    {
        Command = command;
        _arguments = new CommandArguments(command);
        if (values is not null)
        {
            foreach (var parameter in command.Parameters)
            {
                if (values.TryGetValue(parameter.Name, out var value) && value.Length > 0)
                {
                    _arguments.Values[parameter.Name] = value;
                }
            }
        }

        nameLabel.Text = command.Name;
        descriptionLabel.Text = command.Description;
        descriptionLabel.Visible = command.Description.Length > 0;
        propertyGrid.SelectedObject = _arguments;
        UpdatePreview();
    }

    public string Build() => Command is null || _arguments is null
        ? throw new FormatException("Choose a command first.")
        : Command.Build(_arguments.Values);

    protected override void OnLayout(LayoutEventArgs e)
    {
        descriptionLabel.MaximumSize = new Size(Math.Max(100, layout.ClientSize.Width - 8), 0);
        base.OnLayout(e);
    }

    private void PropertyGrid_PropertyValueChanged(object? sender, PropertyValueChangedEventArgs e) => UpdatePreview();

    private void UpdatePreview()
    {
        try
        {
            var text = Build();
            foreach (var secret in Secrets)
            {
                text = text.Replace(secret, "[hidden]", StringComparison.Ordinal);
            }

            previewBox.Text = text;
        }
        catch (FormatException exception)
        {
            previewBox.Text = exception.Message;
        }
    }
}

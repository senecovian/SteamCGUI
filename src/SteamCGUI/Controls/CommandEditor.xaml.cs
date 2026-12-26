using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SteamCGUI.Models;

namespace SteamCGUI.Controls;

public partial class CommandEditor : UserControl
{
    private IReadOnlyList<CommandArgument> _arguments = [];

    public CommandEditor()
    {
        InitializeComponent();
        descriptionText.Visibility = Visibility.Collapsed;
        previewBox.Visibility = Visibility.Collapsed;
    }

    public CommandDefinition? Command { get; private set; }

    public IEnumerable<string> Secrets => _arguments
        .Where(argument => argument.Type == ParameterType.Secret && argument.Value.Length > 0)
        .Select(argument => argument.Value);

    public void SetCommand(CommandDefinition command, IReadOnlyDictionary<string, string>? values = null)
    {
        Command = command;
        _arguments = [.. command.Parameters.Select(parameter => CreateArgument(parameter, values))];
        nameText.Text = command.Name;
        descriptionText.Text = command.Description;
        descriptionText.Visibility = command.Description.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        previewBox.Visibility = Visibility.Visible;
        fields.ItemsSource = _arguments;
        UpdatePreview();
    }

    public string Build() => Command is null
        ? throw new FormatException("Choose a command first.")
        : Command.Build(_arguments.ToDictionary(argument => argument.Name, argument => argument.Value));

    private CommandArgument CreateArgument(CommandParameter parameter, IReadOnlyDictionary<string, string>? values)
    {
        var argument = new CommandArgument(parameter, values?.GetValueOrDefault(parameter.Name) is { Length: > 0 } value ? value : parameter.Default ?? "");
        argument.ValueChanged += UpdatePreview;
        return argument;
    }

    private static CommandArgument ArgumentOf(object sender) => (CommandArgument)((FrameworkElement)sender).DataContext;

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var argument = ArgumentOf(sender);
        var owner = Window.GetWindow(this);
        if (argument.Type == ParameterType.Folder)
        {
            var folder = new OpenFolderDialog();
            if (folder.ShowDialog(owner) == true)
            {
                argument.Value = folder.FolderName;
            }

            return;
        }

        FileDialog dialog = argument.Type == ParameterType.Save ? new SaveFileDialog() : new OpenFileDialog();
        dialog.Filter = "All files (*.*)|*.*";
        if (dialog.ShowDialog(owner) == true)
        {
            argument.Value = dialog.FileName;
        }
    }

    private void PasswordBox_Loaded(object sender, RoutedEventArgs e) => ((PasswordBox)sender).Password = ArgumentOf(sender).Value;

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is CommandArgument argument)
        {
            argument.Value = ((PasswordBox)sender).Password;
        }
    }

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

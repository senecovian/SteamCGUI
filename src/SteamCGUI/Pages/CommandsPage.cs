using SteamCGUI.Models;

namespace SteamCGUI.Pages;

public partial class CommandsPage : PageControl
{
    public CommandsPage()
    {
        InitializeComponent();
    }

    protected override void OnAttached()
    {
        Services.Catalog.Changed += FillTree;
        FillTree();
    }

    private void FillTree()
    {
        var search = searchBox.Text.Trim();
        var selected = editor.Command?.Name;
        commandTree.BeginUpdate();
        commandTree.Nodes.Clear();
        var matches = Services.Catalog.Commands.Where(command => command.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
            || command.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        foreach (var group in matches.GroupBy(command => command.Category))
        {
            var parent = commandTree.Nodes.Add(group.Key);
            foreach (var command in group.OrderBy(command => command.Name))
            {
                var node = parent.Nodes.Add(command.Name);
                node.Tag = command;
                if (command.Name == selected)
                {
                    commandTree.SelectedNode = node;
                }
            }

            if (search.Length > 0)
            {
                parent.Expand();
            }
        }

        commandTree.EndUpdate();
    }

    private void SearchBox_TextChanged(object? sender, EventArgs e) => FillTree();

    private void CommandTree_AfterSelect(object? sender, TreeViewEventArgs e)
    {
        if (e.Node?.Tag is CommandDefinition command && !ReferenceEquals(command, editor.Command))
        {
            editor.SetCommand(command);
        }
    }

    private async void RefreshButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        refreshButton.Enabled = false;
        try
        {
            await Services.Catalog.RefreshAsync(Services.Session);
        }
        finally
        {
            refreshButton.Enabled = true;
        }
    });

    private async void RunButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        var text = editor.Build();
        foreach (var secret in editor.Secrets)
        {
            Services.Session.AddSecret(secret);
        }

        outputBox.Clear();
        var result = await RunAsync(editor.Command!, text);
        outputBox.Text = string.Join(Environment.NewLine, result.Lines);
        result.ThrowIfFailed();
    });

    private async void ScriptButton_Click(object? sender, EventArgs e) => await GuardAsync(() =>
    {
        Services.AddScriptLine(editor.Build());
        return Task.CompletedTask;
    });

    private async void CopyButton_Click(object? sender, EventArgs e) => await GuardAsync(() =>
    {
        Clipboard.SetText(editor.Build());
        return Task.CompletedTask;
    });
}

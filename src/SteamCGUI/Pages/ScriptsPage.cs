using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class ScriptsPage : PageControl
{
    private const string ServerTemplate = "@ShutdownOnFailedCommand 1\n@NoPromptForPassword 1\nforce_install_dir \"C:/servers/my_server\"\nlogin anonymous\napp_update 90 -validate\nquit\n";
    private const string WorkshopTemplate = "login anonymous\nworkshop_download_item 4000 104691717 validate\nquit\n";
    private const string BuildTemplate = "login account_name\nrun_app_build \"C:/build/app_build_480.vdf\"\nquit\n";
    private string? _path;
    private bool _modified;

    public ScriptsPage()
    {
        InitializeComponent();
    }

    protected override void OnAttached() => Services.ScriptLineAdded += command => Insert(command + "\n");

    public bool ConfirmDiscard() => !_modified || editorBox.TextLength == 0 || Dialogs.Confirm(this, "Discard the unsaved script changes?", "Discard");

    private IReadOnlyList<string> Commands() => [.. editorBox.Lines.Select(line => line.Trim())
        .Where(line => line.Length > 0 && !line.StartsWith("//", StringComparison.Ordinal) && !line.StartsWith('#'))];

    private void Insert(string text)
    {
        if (editorBox.TextLength > 0 && !editorBox.Text.EndsWith('\n'))
        {
            editorBox.AppendText(Environment.NewLine);
        }

        editorBox.AppendText(text.ReplaceLineEndings());
    }

    private void SetFile(string? path)
    {
        _path = path;
        _modified = false;
        fileLabel.Text = path is null ? "Unsaved script" : Path.GetFileName(path);
    }

    private void EditorBox_TextChanged(object? sender, EventArgs e) => _modified = true;

    private void NewButton_Click(object? sender, EventArgs e)
    {
        if (ConfirmDiscard())
        {
            editorBox.Clear();
            SetFile(null);
        }
    }

    private async void OpenButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        if (ConfirmDiscard() && openDialog.ShowDialog(this) == DialogResult.OK)
        {
            editorBox.Text = (await File.ReadAllTextAsync(openDialog.FileName)).ReplaceLineEndings();
            SetFile(openDialog.FileName);
        }
    });

    private async void SaveButton_Click(object? sender, EventArgs e) => await GuardAsync(() => SaveAsync(_path));

    private async void SaveAsButton_Click(object? sender, EventArgs e) => await GuardAsync(() => SaveAsync(null));

    private async Task SaveAsync(string? path)
    {
        if (path is null)
        {
            if (saveDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            path = saveDialog.FileName;
        }

        await File.WriteAllTextAsync(path, editorBox.Text);
        SetFile(path);
    }

    private async void RunButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        if (Commands().Count == 0)
        {
            throw new FormatException("The script is empty.");
        }

        var script = Path.Combine(AppPaths.Data, $"script_{Guid.NewGuid():N}.txt");
        await File.WriteAllLinesAsync(script, Commands());
        try
        {
            (await RunAsync("runscript", script)).ThrowIfFailed();
        }
        finally
        {
            File.Delete(script);
        }
    });

    private void ServerItem_Click(object? sender, EventArgs e) => Insert(ServerTemplate);

    private void WorkshopItem_Click(object? sender, EventArgs e) => Insert(WorkshopTemplate);

    private void BuildItem_Click(object? sender, EventArgs e) => Insert(BuildTemplate);

    private string CommandLine() => $"\"{Services.Settings.EffectiveSteamCmdPath}\" {CommandText.ToCommandLine(Commands())}";

    private void CopyButton_Click(object? sender, EventArgs e) => Clipboard.SetText(CommandLine());

    private async void BatchButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        if (batchDialog.ShowDialog(this) == DialogResult.OK)
        {
            await File.WriteAllTextAsync(batchDialog.FileName, $"@echo off\r\n{CommandLine().Replace("%", "%%")}\r\n");
        }
    });
}

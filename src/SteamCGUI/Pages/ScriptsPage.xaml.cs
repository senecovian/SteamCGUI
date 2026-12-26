using System.Windows;
using System.Windows.Controls;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class ScriptsPage : PageView
{
    private const string ScriptFilter = "SteamCMD scripts (*.txt)|*.txt";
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

    public bool ConfirmDiscard() => !_modified || editorBox.Text.Length == 0 || Dialogs.Confirm(this, "Discard the unsaved script changes?", "Discard");

    private IReadOnlyList<string> Commands() => [.. editorBox.Text.ReplaceLineEndings("\n").Split('\n').Select(line => line.Trim())
        .Where(line => line.Length > 0 && !line.StartsWith("//", StringComparison.Ordinal) && !line.StartsWith('#'))];

    private void Insert(string text)
    {
        if (editorBox.Text.Length > 0 && !editorBox.Text.EndsWith('\n'))
        {
            editorBox.AppendText(Environment.NewLine);
        }

        editorBox.AppendText(text.ReplaceLineEndings());
    }

    private void SetFile(string? path)
    {
        _path = path;
        _modified = false;
        fileText.Text = path is null ? "Unsaved script" : Path.GetFileName(path);
    }

    private void EditorBox_TextChanged(object sender, TextChangedEventArgs e) => _modified = true;

    private void NewButton_Click(object sender, RoutedEventArgs e)
    {
        if (ConfirmDiscard())
        {
            editorBox.Clear();
            SetFile(null);
        }
    }

    private async void OpenButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        if (ConfirmDiscard() && ChooseFile(ScriptFilter + AllFilesFilter) is { } file)
        {
            editorBox.Text = (await File.ReadAllTextAsync(file)).ReplaceLineEndings();
            SetFile(file);
        }
    });

    private async void SaveButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(() => SaveAsync(_path));

    private async void SaveAsButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(() => SaveAsync(null));

    private async Task SaveAsync(string? path)
    {
        path ??= ChooseSaveFile(ScriptFilter, "txt");
        if (path is null)
        {
            return;
        }

        await File.WriteAllTextAsync(path, editorBox.Text);
        SetFile(path);
    }

    private async void RunButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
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

    private void ServerItem_Click(object sender, RoutedEventArgs e) => Insert(ServerTemplate);

    private void WorkshopItem_Click(object sender, RoutedEventArgs e) => Insert(WorkshopTemplate);

    private void BuildItem_Click(object sender, RoutedEventArgs e) => Insert(BuildTemplate);

    private string CommandLine() => $"\"{Services.Settings.EffectiveSteamCmdPath}\" {CommandText.ToCommandLine(Commands())}";

    private async void CopyButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(() =>
    {
        Clipboard.SetText(CommandLine());
        return Task.CompletedTask;
    });

    private async void BatchButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        if (ChooseSaveFile("Batch files (*.bat)|*.bat", "bat") is { } file)
        {
            await File.WriteAllTextAsync(file, $"@echo off\r\n{CommandLine().Replace("%", "%%")}\r\n");
        }
    });
}

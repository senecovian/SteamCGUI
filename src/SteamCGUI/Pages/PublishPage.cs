using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class PublishPage : PageControl
{
    private const string RootName = "workshopitem";

    public PublishPage()
    {
        InitializeComponent();
        visibilityBox.SelectedIndex = 2;
    }

    private void NewButton_Click(object? sender, EventArgs e)
    {
        foreach (var box in layout.Controls.OfType<TextBox>())
        {
            box.Clear();
        }

        visibilityBox.SelectedIndex = 2;
    }

    private async void OpenButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        if (openDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var root = KeyValues.Parse(await File.ReadAllTextAsync(openDialog.FileName), true)[RootName]
            ?? throw new InvalidDataException("This file does not describe a Workshop item.");
        appBox.Text = root.Get("appid");
        fileBox.Text = root.Get("publishedfileid") is "0" ? "" : root.Get("publishedfileid");
        contentBox.Text = root.Get("contentfolder");
        previewBox.Text = root.Get("previewfile");
        titleBox.Text = root.Get("title");
        descriptionBox.Text = root.Get("description").ReplaceLineEndings();
        noteBox.Text = root.Get("changenote").ReplaceLineEndings();
        visibilityBox.SelectedIndex = int.TryParse(root.Get("visibility"), out var visibility) && visibility is >= 0 and <= 3 ? visibility : 2;
    });

    private async void SaveButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        if (saveDialog.ShowDialog(this) == DialogResult.OK)
        {
            await File.WriteAllTextAsync(saveDialog.FileName, CreateDefinition());
        }
    });

    private async void PublishButton_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
    {
        var definition = CreateDefinition();
        var isNew = fileBox.Text.Trim().Length == 0;
        if (isNew && !Directory.Exists(contentBox.Text.Trim()))
        {
            throw new DirectoryNotFoundException("Choose an existing content folder.");
        }

        var question = isNew
            ? $"Publish \"{titleBox.Text}\" as a new Workshop item ({visibilityBox.Text})?"
            : $"Upload changes to Workshop item {fileBox.Text.Trim()} ({visibilityBox.Text})?";
        if (!Dialogs.Confirm(this, question, "Publish"))
        {
            return;
        }

        Directory.CreateDirectory(AppPaths.Builds);
        var path = Path.Combine(AppPaths.Builds, $"workshop_{appBox.Text.Trim()}_{DateTime.Now:yyyyMMddHHmmss}.vdf");
        await File.WriteAllTextAsync(path, definition);
        await Services.Session.EnsureLoggedInAsync(Services.Settings.AccountName);
        (await RunAsync("workshop_build_item", path)).ThrowIfFailed();
        var published = KeyValues.Parse(await File.ReadAllTextAsync(path), true)[RootName]?.Get("publishedfileid");
        if (!string.IsNullOrEmpty(published) && published != "0")
        {
            fileBox.Text = published;
        }

        Dialogs.ShowInformation(this, "SteamCMD finished publishing the item.");
    });

    private string CreateDefinition()
    {
        var root = new KeyValues(RootName).Add("appid", Dialogs.ParseAppId(appBox.Text).ToString());
        var file = fileBox.Text.Trim();
        if (file.Length > 0 && !ulong.TryParse(file, out _))
        {
            throw new FormatException("The published file ID must be a number.");
        }

        root.Add("publishedfileid", file.Length == 0 ? "0" : file);
        AddOptional(root, "contentfolder", contentBox.Text.Trim().Replace('\\', '/'));
        AddOptional(root, "previewfile", previewBox.Text.Trim().Replace('\\', '/'));
        root.Add("visibility", visibilityBox.SelectedIndex.ToString());
        AddOptional(root, "title", titleBox.Text.Trim());
        AddOptional(root, "description", descriptionBox.Text);
        AddOptional(root, "changenote", noteBox.Text);
        return root.ToString();
    }

    private static void AddOptional(KeyValues root, string name, string value)
    {
        if (value.Length > 0)
        {
            root.Add(name, value);
        }
    }

    private void ContentButton_Click(object? sender, EventArgs e) => Browse(folderDialog, contentBox);

    private void PreviewButton_Click(object? sender, EventArgs e)
    {
        if (imageDialog.ShowDialog(this) == DialogResult.OK)
        {
            previewBox.Text = imageDialog.FileName;
        }
    }

    private async void CommandItem_Click(object? sender, EventArgs e) => await GuardAsync(async () =>
        (await OpenCommandAsync(CommandName(sender), new Dictionary<string, string> { ["App ID"] = appBox.Text.Trim() }))?.ThrowIfFailed());
}

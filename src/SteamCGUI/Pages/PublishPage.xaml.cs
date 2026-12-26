using System.Windows;
using System.Windows.Controls;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class PublishPage : PageView
{
    private const string RootName = "workshopitem";

    public PublishPage()
    {
        InitializeComponent();
    }

    private void NewButton_Click(object sender, RoutedEventArgs e)
    {
        TextBox[] boxes = [appBox, fileBox, titleBox, contentBox, previewBox, descriptionBox, noteBox];
        foreach (var box in boxes)
        {
            box.Clear();
        }

        visibilityBox.SelectedIndex = 2;
    }

    private async void OpenButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        if (ChooseFile(VdfFilter + AllFilesFilter) is not { } file)
        {
            return;
        }

        var root = KeyValues.Parse(await File.ReadAllTextAsync(file), true)[RootName]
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

    private async void SaveButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        if (ChooseSaveFile(VdfFilter, "vdf") is { } file)
        {
            await File.WriteAllTextAsync(file, CreateDefinition());
        }
    });

    private async void PublishButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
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

    private void ContentButton_Click(object sender, RoutedEventArgs e) => Browse(contentBox);

    private void PreviewButton_Click(object sender, RoutedEventArgs e)
    {
        if (ChooseFile("Images (*.png;*.jpg;*.jpeg;*.gif)|*.png;*.jpg;*.jpeg;*.gif") is { } image)
        {
            previewBox.Text = image;
        }
    }

    private async void CommandItem_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
        (await OpenCommandAsync(CommandName(sender), new Dictionary<string, string> { ["App ID"] = appBox.Text.Trim() }))?.ThrowIfFailed());
}

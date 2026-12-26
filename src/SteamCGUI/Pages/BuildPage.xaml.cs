using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using SteamCGUI.Models;
using SteamCGUI.Services;

namespace SteamCGUI.Pages;

public partial class BuildPage : PageView
{
    private readonly ObservableCollection<DepotMapping> _depots = [];

    public BuildPage()
    {
        InitializeComponent();
        depotsGrid.ItemsSource = _depots;
    }

    private void NewButton_Click(object sender, RoutedEventArgs e)
    {
        TextBox[] boxes = [appBox, descriptionBox, contentBox, outputBox, branchBox, localBox];
        foreach (var box in boxes)
        {
            box.Clear();
        }

        ClearDepots();
    }

    private void ClearDepots()
    {
        depotsGrid.CancelEdit();
        depotsGrid.CancelEdit();
        _depots.Clear();
    }

    private async void OpenButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        if (ChooseFile(VdfFilter + AllFilesFilter) is not { } file)
        {
            return;
        }

        var folder = Path.GetDirectoryName(file)!;
        var root = KeyValues.Parse(await File.ReadAllTextAsync(file), false)["AppBuild"]
            ?? throw new InvalidDataException("This file does not describe an app build.");
        if (root["Depots"]?.Children.Any(depot => depot.Value is not null) == true)
        {
            throw new InvalidDataException("This build uses separate depot files. Run it with Build tools, Run existing build file.");
        }

        appBox.Text = root.Get("AppID");
        descriptionBox.Text = root.Get("Desc");
        contentBox.Text = Resolve(folder, root.Get("ContentRoot"));
        outputBox.Text = Resolve(folder, root.Get("BuildOutput"));
        branchBox.Text = root.Get("SetLive");
        localBox.Text = root.Get("Local");
        ClearDepots();
        foreach (var depot in root["Depots"]?.Children ?? [])
        {
            var exclusions = string.Join(';', depot.Children.Where(child => IsNamed(child, "FileExclusion")).Select(child => child.Value));
            foreach (var mapping in depot.Children.Where(child => IsNamed(child, "FileMapping")))
            {
                _depots.Add(new DepotMapping
                {
                    DepotId = depot.Name,
                    LocalPath = mapping.Get("LocalPath"),
                    DepotPath = mapping.Get("DepotPath"),
                    Recursive = mapping.Get("Recursive") == "1",
                    Exclusions = exclusions
                });
            }
        }
    });

    private static bool IsNamed(KeyValues node, string name) => node.Name.Equals(name, StringComparison.OrdinalIgnoreCase);

    private static string Resolve(string folder, string path) => path.Length == 0 ? "" : Path.GetFullPath(Path.Combine(folder, path));

    private async void SaveButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
    {
        if (ChooseSaveFile(VdfFilter, "vdf") is { } file)
        {
            await File.WriteAllTextAsync(file, CreateDefinition(false));
        }
    });

    private async void PreviewButton_Click(object sender, RoutedEventArgs e) => await BuildAsync(true);

    private async void BuildButton_Click(object sender, RoutedEventArgs e) => await BuildAsync(false);

    private async Task BuildAsync(bool preview) => await GuardAsync(async () =>
    {
        var definition = CreateDefinition(preview);
        var branch = branchBox.Text.Trim();
        if (!preview && !Dialogs.Confirm(this, branch.Length == 0
            ? $"Upload a new build of app {appBox.Text.Trim()}?"
            : $"Upload a new build of app {appBox.Text.Trim()} and set it live on {branch}?", "Upload"))
        {
            return;
        }

        Directory.CreateDirectory(AppPaths.Builds);
        var path = Path.Combine(AppPaths.Builds, $"app_{appBox.Text.Trim()}_{DateTime.Now:yyyyMMddHHmmss}.vdf");
        await File.WriteAllTextAsync(path, definition);
        await Services.Session.EnsureLoggedInAsync(Services.Settings.AccountName);
        var command = Services.Catalog["run_app_build"];
        var text = command.Build(new Dictionary<string, string> { ["Preview only"] = preview.ToString(), ["App build file"] = path });
        (await RunAsync(command, text)).ThrowIfFailed();
        Dialogs.ShowInformation(this, preview ? "The preview build finished." : "SteamCMD finished uploading the build.");
    });

    private string CreateDefinition(bool preview)
    {
        depotsGrid.CommitEdit(DataGridEditingUnit.Row, true);
        if (contentBox.Text.Trim().Length == 0)
        {
            throw new FormatException("Choose the content root.");
        }

        var output = outputBox.Text.Trim().Length > 0 ? outputBox.Text.Trim() : Path.Combine(AppPaths.Builds, "output");
        var root = new KeyValues("AppBuild")
            .Add("AppID", Dialogs.ParseAppId(appBox.Text).ToString())
            .Add("Desc", descriptionBox.Text.Trim().Replace('"', '\''))
            .Add("Preview", preview ? "1" : "0")
            .Add("ContentRoot", contentBox.Text.Trim().Replace('\\', '/'))
            .Add("BuildOutput", output.Replace('\\', '/'));
        if (branchBox.Text.Trim().Length > 0)
        {
            root.Add("SetLive", branchBox.Text.Trim());
        }

        if (localBox.Text.Trim().Length > 0)
        {
            root.Add("Local", localBox.Text.Trim().Replace('\\', '/'));
        }

        var depots = new KeyValues("Depots");
        foreach (var group in _depots.Where(depot => !string.IsNullOrWhiteSpace(depot.DepotId)).GroupBy(depot => depot.DepotId.Trim()))
        {
            if (!uint.TryParse(group.Key, out _))
            {
                throw new FormatException($"{group.Key} is not a depot ID.");
            }

            var depot = new KeyValues(group.Key);
            foreach (var mapping in group)
            {
                depot.Children.Add(new KeyValues("FileMapping")
                    .Add("LocalPath", (mapping.LocalPath ?? "*").Replace('\\', '/'))
                    .Add("DepotPath", (mapping.DepotPath ?? ".").Replace('\\', '/'))
                    .Add("Recursive", mapping.Recursive ? "1" : "0"));
            }

            foreach (var exclusion in group.SelectMany(mapping => (mapping.Exclusions ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)).Distinct())
            {
                depot.Add("FileExclusion", exclusion.Replace('\\', '/'));
            }

            depots.Children.Add(depot);
        }

        if (depots.Children.Count == 0)
        {
            throw new FormatException("Add at least one depot.");
        }

        root.Children.Add(depots);
        return root.ToString();
    }

    private void ContentButton_Click(object sender, RoutedEventArgs e) => Browse(contentBox);

    private void OutputButton_Click(object sender, RoutedEventArgs e) => Browse(outputBox);

    private async void CommandItem_Click(object sender, RoutedEventArgs e) => await GuardAsync(async () =>
        (await OpenCommandAsync(CommandName(sender), new Dictionary<string, string> { ["App ID"] = appBox.Text.Trim() }))?.ThrowIfFailed());
}

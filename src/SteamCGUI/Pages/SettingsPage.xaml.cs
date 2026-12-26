using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using SteamCGUI.Controls;
using SteamCGUI.Models;
using SteamCGUI.Services;
using SteamCGUI.Windows;

namespace SteamCGUI.Pages;

public partial class SettingsPage : PageView
{
    private readonly IReadOnlyList<PageChoice> _pages = [.. NavigationItem.Pages.Select(page => new PageChoice(page))];
    private bool _loading;

    public SettingsPage()
    {
        InitializeComponent();
        pagesList.ItemsSource = _pages;
        attemptsBox.ItemsSource = Enumerable.Range(1, 10);
        versionText.Text = $"SteamCGUI {App.ProductVersion}, by senecovian";
        licenseBox.Text = JsonFile.ReadResourceText("LICENSE").ReplaceLineEndings();
        content.AddHandler(TextBoxBase.TextChangedEvent, new TextChangedEventHandler(Content_Changed));
        content.AddHandler(Selector.SelectionChangedEvent, new SelectionChangedEventHandler(Content_Changed));
        content.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(Content_Click));
    }

    public event Action? Saved;

    public event Action? UpdateRequested;

    protected override void OnAttached() => LoadSettings();

    public void ChooseSteamCmd()
    {
        if (ChooseFile("SteamCMD (steamcmd.exe)|steamcmd.exe") is { } file)
        {
            steamBox.Text = file;
        }
    }

    private void LoadSettings()
    {
        _loading = true;
        var settings = Services.Settings;
        themeBox.SelectedValue = settings.Theme;
        foreach (var page in _pages)
        {
            page.IsShown = !settings.HiddenPages.Contains(page.Page.Key);
            page.NotifyChanged();
        }

        FillStartPages(settings.StartPage);
        Hint.SetText(steamBox, settings.EffectiveSteamCmdPath);
        steamBox.Text = settings.SteamCmdPath;
        downloadBox.Text = settings.DownloadFolder;
        attemptsBox.SelectedItem = Math.Clamp(settings.DownloadAttempts, 1, 10);
        consoleBox.IsChecked = settings.ShowConsoleAtStart;
        workshopConsoleBox.IsChecked = settings.HideConsoleOnWorkshopPages;
        startBox.IsChecked = settings.StartSessionAutomatically;
        validateBox.IsChecked = settings.ValidateWorkshopDownloads;
        titlesBox.IsChecked = settings.UseTitlesForFolders;
        updatesBox.IsChecked = settings.CheckForUpdates;
        autoUpdateBox.IsChecked = settings.InstallUpdatesAutomatically;
        _loading = false;
        SetModified(false);
    }

    private void FillStartPages(string? selected)
    {
        NavigationItem[] shown = [.. _pages.Where(page => page.IsShown).Select(page => page.Page)];
        startPageBox.ItemsSource = shown;
        startPageBox.SelectedItem = Array.Find(shown, page => page.Key == selected) ?? shown.FirstOrDefault();
    }

    private void SetModified(bool modified)
    {
        saveButton.IsEnabled = modified;
        discardButton.IsEnabled = modified;
    }

    private void Content_Changed(object sender, RoutedEventArgs e)
    {
        if (!_loading && !ReferenceEquals(e.OriginalSource, licenseBox))
        {
            SetModified(true);
        }
    }

    private void Content_Click(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is not CheckBox box)
        {
            return;
        }

        if (box.DataContext is PageChoice)
        {
            FillStartPages((startPageBox.SelectedItem as NavigationItem)?.Key);
        }

        SetModified(true);
    }

    private bool TrySave()
    {
        if (startPageBox.SelectedItem is not NavigationItem startPage)
        {
            Dialogs.ShowError(this, "Keep at least one page in the menu.");
            return false;
        }

        var settings = Services.Settings;
        var program = steamBox.Text.Trim();
        if (program.Length > 0 && !File.Exists(program))
        {
            Dialogs.ShowError(this, "The chosen SteamCMD program does not exist.");
            return false;
        }

        settings.Theme = themeBox.SelectedValue as string ?? "System";
        settings.StartPage = startPage.Key;
        settings.HiddenPages = [.. _pages.Where(page => !page.IsShown).Select(page => page.Page.Key)];
        settings.SteamCmdPath = program;
        settings.DownloadFolder = downloadBox.Text.Trim();
        settings.DownloadAttempts = attemptsBox.SelectedItem as int? ?? 3;
        settings.ShowConsoleAtStart = consoleBox.IsChecked == true;
        settings.HideConsoleOnWorkshopPages = workshopConsoleBox.IsChecked == true;
        settings.StartSessionAutomatically = startBox.IsChecked == true;
        settings.ValidateWorkshopDownloads = validateBox.IsChecked == true;
        settings.UseTitlesForFolders = titlesBox.IsChecked == true;
        settings.CheckForUpdates = updatesBox.IsChecked == true;
        settings.InstallUpdatesAutomatically = autoUpdateBox.IsChecked == true;
        Services.SaveSettings();
        LoadSettings();
        Saved?.Invoke();
        return true;
    }

    private async void SaveButton_Click(object sender, RoutedEventArgs e) => await GuardAsync(() =>
    {
        TrySave();
        return Task.CompletedTask;
    });

    private void DiscardButton_Click(object sender, RoutedEventArgs e) => LoadSettings();

    private void SteamButton_Click(object sender, RoutedEventArgs e) => ChooseSteamCmd();

    private void DownloadButton_Click(object sender, RoutedEventArgs e) => Browse(downloadBox);

    private void SetupButton_Click(object sender, RoutedEventArgs e)
    {
        if (TrySave())
        {
            Dialogs.ShowDialog(new SetupWindow(Services), this);
        }
    }

    private void UpdateButton_Click(object sender, RoutedEventArgs e) => UpdateRequested?.Invoke();

    private void DataButton_Click(object sender, RoutedEventArgs e) => Dialogs.Open(AppPaths.Data);

    private void LogsButton_Click(object sender, RoutedEventArgs e)
    {
        var folder = Path.Combine(Path.GetDirectoryName(Services.Settings.EffectiveSteamCmdPath)!, "logs");
        if (Directory.Exists(folder))
        {
            Dialogs.Open(folder);
        }
        else
        {
            Dialogs.ShowInformation(this, "SteamCMD has not written any logs yet.");
        }
    }
}

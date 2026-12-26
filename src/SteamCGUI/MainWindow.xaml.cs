using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Shapes;
using System.Windows.Threading;
using SteamCGUI.Models;
using SteamCGUI.Pages;
using SteamCGUI.Services;
using SteamCGUI.Session;
using SteamCGUI.Windows;

namespace SteamCGUI;

public partial class MainWindow : Window
{
    private readonly AppServices _services;
    private readonly Dictionary<NavigationItem, PageView> _pages;
    private readonly ICollectionView _navigation;
    private NavigationItem _current;
    private PromptWindow? _prompt;
    private GridLength _consoleHeight = new(220);
    private string _lastCommand = "";
    private bool _consoleShown;
    private bool _workshopConsoleShown;
    private bool _navigating;
    private bool _startPending;
    private bool _closing;
    private bool _restarting;

    public MainWindow(AppSettings settings)
    {
        InitializeComponent();
        _services = new AppServices(settings, new DispatcherSynchronizationContext(Dispatcher));
        PageView[] views = [accountPage, appsPage, appInfoPage, workshopPage, downloadsPage, publishPage, buildPage, commandsPage, variablesPage, scriptsPage];
        _pages = NavigationItem.Pages.Zip(views).ToDictionary(pair => pair.First, pair => pair.Second);
        _pages.Add(NavigationItem.Settings, settingsPage);
        _consoleShown = settings.ShowConsoleAtStart;
        foreach (var page in _pages.Values)
        {
            page.Attach(_services);
        }

        _current = FindStartPage();
        _navigation = ((CollectionViewSource)Resources["NavigationPages"]).View;
        _navigation.Filter = item => item is NavigationItem page && (page == _current || IsShown(page));
        footerList.ItemsSource = new[] { NavigationItem.Settings };
        consoleView.Attach(_services);
        updateBar.Attach(_services);
        updateBar.RestartRequested += Restart;
        settingsPage.UpdateRequested += async () => await Dialogs.GuardAsync(this, updateBar.CheckAsync);
        workshopPage.QueueRequested += () => Navigate("downloads");
        downloadsPage.PageRequested += async address =>
        {
            Navigate("workshop");
            await workshopPage.OpenAsync(address);
        };
        downloadsPage.BrowserRequested += () => Navigate("workshop");
        settingsPage.Saved += SettingsPage_Saved;
        _services.ScriptLineAdded += _ => Navigate("scripts");
        consoleView.LineShown += ShowActivity;
        _services.Session.StateChanged += UpdateSession;
        _services.Session.ProgressChanged += UpdateProgress;
        _services.Session.InputRequested += RequestInput;
        ShowPage(_current);
        UpdateSession();
    }

    public void CloseForShutdown()
    {
        if (!_closing)
        {
            _closing = true;
            SaveAndDispose();
        }
    }

    private async void Window_ContentRendered(object? sender, EventArgs e) => await Dialogs.GuardAsync(this, async () =>
    {
        _pages[_current].OnActivated();
        _ = updateBar.StartAsync();
        if (!File.Exists(_services.Settings.EffectiveSteamCmdPath) && !SetUpSteamCmd())
        {
            return;
        }

        await StartAutomaticallyAsync();
    });

    private async Task StartAutomaticallyAsync()
    {
        if (_services.Settings.StartSessionAutomatically)
        {
            await _services.Session.StartAsync();
        }

        if (_services.Settings.SignInAutomatically)
        {
            await _services.Session.EnsureLoggedInAsync(_services.Settings.AccountName);
        }
    }

    private bool SetUpSteamCmd()
    {
        var welcome = new WelcomeWindow();
        if (!Dialogs.ShowDialog(welcome, this))
        {
            return false;
        }

        if (welcome.DownloadChosen)
        {
            return Dialogs.ShowDialog(new SetupWindow(_services), this);
        }

        _startPending = true;
        Navigate(NavigationItem.Settings);
        settingsPage.ChooseSteamCmd();
        return false;
    }

    private void Navigation_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_navigating && ((ListBox)sender).SelectedItem is NavigationItem item && item != _current)
        {
            Navigate(item);
        }
    }

    private void Navigate(string key) => Navigate(NavigationItem.Pages.First(page => page.Key == key));

    private void Navigate(NavigationItem target)
    {
        ShowPage(target);
        _pages[target].OnActivated();
    }

    private void ShowPage(NavigationItem target)
    {
        _navigating = true;
        var previous = _current;
        _current = target;
        if (!IsShown(previous) || !IsShown(target))
        {
            _navigation.Refresh();
        }

        navigationList.SelectedItem = target == NavigationItem.Settings ? null : target;
        footerList.SelectedItem = target == NavigationItem.Settings ? target : null;
        titleText.Text = target.Title;
        foreach (var (item, page) in _pages)
        {
            page.Visibility = item == target ? Visibility.Visible : Visibility.Collapsed;
        }

        _navigating = false;
        UpdateLayoutRows();
    }

    private bool IsShown(NavigationItem item) => !_services.Settings.HiddenPages.Contains(item.Key);

    private NavigationItem FindStartPage() =>
        NavigationItem.Pages.FirstOrDefault(page => page.Key == _services.Settings.StartPage && IsShown(page))
        ?? NavigationItem.Pages.FirstOrDefault(IsShown)
        ?? NavigationItem.Pages[0];

    private async void SettingsPage_Saved()
    {
        ((App)Application.Current).ApplyTheme(_services.Settings.Theme);
        _navigating = true;
        _navigation.Refresh();
        navigationList.SelectedItem = null;
        _navigating = false;
        UpdateLayoutRows();
        if (_startPending && File.Exists(_services.Settings.EffectiveSteamCmdPath))
        {
            _startPending = false;
            await Dialogs.GuardAsync(this, StartAutomaticallyAsync);
        }
    }

    private void UpdateSession()
    {
        var session = _services.Session;
        stateText.Text = session.State switch
        {
            SessionState.Stopped => "SteamCMD is stopped",
            SessionState.Starting => "Starting SteamCMD",
            SessionState.WaitingForInput => "Waiting for your input",
            SessionState.Busy => $"Running {_lastCommand = session.CurrentCommand.Split(' ')[0]}",
            SessionState.Ready when _lastCommand.Length > 0 => $"Ready. Last command: {_lastCommand}",
            var state => state.ToString()
        };
        accountText.Text = session.Account switch
        {
            null => "Not signed in",
            "anonymous" => "Signed in anonymously",
            var account => $"Signed in as {account}"
        };
        accountDot.SetResourceReference(Shape.FillProperty, session.Account is null ? "SystemFillColorNeutralBrush" : "SystemFillColorSuccessBrush");
        startButton.Visibility = session.IsRunning ? Visibility.Collapsed : Visibility.Visible;
        stopButton.Visibility = session.IsRunning ? Visibility.Visible : Visibility.Collapsed;
        cancelButton.Visibility = session.State is SessionState.Busy or SessionState.WaitingForInput ? Visibility.Visible : Visibility.Collapsed;
        var busy = session.State is SessionState.Starting or SessionState.Busy;
        progressBar.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        progressBar.IsIndeterminate = busy;
        if (!busy)
        {
            progressText.Text = "";
        }

        if (session.State != SessionState.WaitingForInput)
        {
            _prompt?.Close();
        }
    }

    private void ShowActivity(string line)
    {
        if (progressBar.IsIndeterminate && progressBar.Visibility == Visibility.Visible)
        {
            progressText.Text = line;
        }
    }

    private void UpdateProgress(SessionProgress progress)
    {
        progressText.Text = progress.Text;
        progressBar.IsIndeterminate = progress.Percent is null;
        progressBar.Value = Math.Clamp(progress.Percent ?? 0, 0, 100);
    }

    private void RequestInput(PromptKind kind)
    {
        if (_prompt is not null || _closing)
        {
            return;
        }

        var prompt = new PromptWindow(kind);
        _prompt = prompt;
        var accepted = Dialogs.ShowDialog(prompt, this);
        _prompt = null;
        if (_services.Session.State == SessionState.WaitingForInput)
        {
            _services.Session.SubmitInput(accepted ? prompt.Input : "");
        }
    }

    private async void StartButton_Click(object sender, RoutedEventArgs e) => await Dialogs.GuardAsync(this, () => _services.Session.StartAsync());

    private async void StopButton_Click(object sender, RoutedEventArgs e) => await Dialogs.GuardAsync(this, async () =>
    {
        _services.Downloads.Cancel();
        await _services.Session.StopAsync();
    });

    private async void CancelButton_Click(object sender, RoutedEventArgs e) => await Dialogs.GuardAsync(this, async () =>
    {
        _services.Downloads.StopAfterCurrent();
        await _services.Session.CancelAsync();
    });

    private void ConsoleButton_Click(object sender, RoutedEventArgs e)
    {
        if (HidesConsole(_current))
        {
            _workshopConsoleShown = !_workshopConsoleShown;
        }
        else
        {
            _consoleShown = !_consoleShown;
        }

        UpdateLayoutRows();
    }

    private bool HidesConsole(NavigationItem page) => _services.Settings.HideConsoleOnWorkshopPages && page.Group == "Workshop";

    private void UpdateLayoutRows()
    {
        if (consoleSplitter.IsVisible)
        {
            _consoleHeight = consoleRow.Height;
        }

        var hides = HidesConsole(_current);
        _workshopConsoleShown &= hides;
        var shown = hides ? _workshopConsoleShown : _consoleShown;
        _services.IsConsoleVisible = shown;
        var compact = shown && _pages[_current].IsCompact;
        var stretch = new GridLength(1, GridUnitType.Star);
        pageRow.Height = compact ? GridLength.Auto : stretch;
        pageRow.MinHeight = compact ? 0 : 240;
        consoleRow.Height = !shown ? new GridLength(0) : compact ? stretch : _consoleHeight;
        consoleRow.MinHeight = shown ? 130 : 0;
        consoleView.Margin = new Thickness(0, compact ? 12 : 0, 0, 0);
        consoleView.Visibility = shown ? Visibility.Visible : Visibility.Collapsed;
        consoleSplitter.Visibility = shown && !compact ? Visibility.Visible : Visibility.Collapsed;
        consoleButton.Content = shown ? "Hide console" : "Show console";
    }

    private async void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (_closing)
        {
            return;
        }

        e.Cancel = true;
        var session = _services.Session;
        if (!scriptsPage.ConfirmDiscard()
            || session.State == SessionState.Busy && !Dialogs.Confirm(this, "SteamCMD is still working. Stop it and close?", "Close"))
        {
            _restarting = false;
            return;
        }

        _closing = true;
        root.IsEnabled = false;
        _services.Downloads.Cancel();
        updateBar.Cancel();
        try
        {
            await session.StopAsync();
        }
        catch (TimeoutException)
        {
        }

        SaveAndDispose();
        if (_restarting)
        {
            ((App)Application.Current).RestartProgram = _services.Updates.Program;
        }

        _ = Dispatcher.BeginInvoke(Close);
    }

    private void Restart()
    {
        _restarting = true;
        Close();
    }

    private void SaveAndDispose()
    {
        _services.Downloads.SaveQueue();
        _services.SaveSettings();
        _services.Dispose();
    }
}

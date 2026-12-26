using System.Collections.Concurrent;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SteamCGUI.Services;

namespace SteamCGUI.Controls;

public partial class ConsoleView : UserControl
{
    private const int MaximumLength = 600_000;
    private const int MaximumHistory = 50;
    private const int MaximumSuggestions = 8;
    private readonly ConcurrentQueue<string> _lines = new();
    private readonly DispatcherTimer _timer = new(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(100) };
    private AppServices? _services;
    private int _historyIndex = -1;
    private bool _follow = true;
    private bool _replacing;

    public ConsoleView()
    {
        InitializeComponent();
        _timer.Tick += Timer_Tick;
    }

    public event Action<string>? LineShown;

    public void Attach(AppServices services)
    {
        _services = services;
        services.Session.LineReceived += _lines.Enqueue;
        _timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (_lines.IsEmpty)
        {
            return;
        }

        var text = new StringBuilder();
        var latest = "";
        while (text.Length < MaximumLength / 4 && _lines.TryDequeue(out var line))
        {
            text.AppendLine(line);
            latest = string.IsNullOrWhiteSpace(line) ? latest : line.Trim();
        }

        if (logBox.Text.Length + text.Length > MaximumLength)
        {
            var current = logBox.Text;
            logBox.Text = current[^Math.Min(current.Length, MaximumLength / 2)..];
        }

        logBox.AppendText(text.ToString());
        if (latest.Length > 0)
        {
            LineShown?.Invoke(latest);
        }
    }

    private void LogBox_ScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (e.ExtentHeightChange == 0 && e.ViewportHeightChange == 0)
        {
            _follow = e.VerticalOffset + e.ViewportHeight >= e.ExtentHeight - 4;
        }
        else if (_follow)
        {
            logBox.ScrollToEnd();
        }
    }

    private void InputBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_replacing || _services is not { } services)
        {
            return;
        }

        _historyIndex = -1;
        var text = inputBox.Text;
        string[] matches = text.Length == 0 || text.Contains(' ') ? [] :
        [
            .. services.Catalog.Commands.Select(command => command.Name)
                .Concat(services.Catalog.Variables.Select(variable => variable.Name))
                .Where(name => name.StartsWith(text, StringComparison.OrdinalIgnoreCase) && name.Length > text.Length)
                .Order(StringComparer.OrdinalIgnoreCase)
                .Take(MaximumSuggestions)
        ];
        suggestionList.ItemsSource = matches;
        suggestions.IsOpen = matches.Length > 0 && inputBox.IsKeyboardFocused;
    }

    private void InputBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        e.Handled = true;
        switch (e.Key)
        {
            case Key.Enter when suggestions.IsOpen && suggestionList.SelectedItem is not null:
            case Key.Tab when suggestions.IsOpen:
                AcceptSuggestion();
                break;
            case Key.Enter:
                Send();
                break;
            case Key.Escape when suggestions.IsOpen:
                suggestions.IsOpen = false;
                break;
            case Key.Up or Key.Down when suggestions.IsOpen:
                var count = suggestionList.Items.Count;
                suggestionList.SelectedIndex = e.Key == Key.Down
                    ? (suggestionList.SelectedIndex + 1) % count
                    : (Math.Max(suggestionList.SelectedIndex, 0) + count - 1) % count;
                break;
            case Key.Up:
                ShowHistory(_historyIndex + 1);
                break;
            case Key.Down:
                ShowHistory(_historyIndex - 1);
                break;
            default:
                e.Handled = false;
                break;
        }
    }

    private void InputBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (!suggestionList.IsMouseOver)
        {
            suggestions.IsOpen = false;
        }
    }

    private void SuggestionList_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (suggestionList.SelectedItem is not null)
        {
            AcceptSuggestion();
        }
    }

    private void AcceptSuggestion()
    {
        SetInput($"{suggestionList.SelectedItem ?? suggestionList.Items[0]} ");
        inputBox.Focus();
    }

    private void ShowHistory(int index)
    {
        var history = _services?.Settings.CommandHistory ?? [];
        if (index >= history.Count)
        {
            return;
        }

        SetInput(index < 0 ? "" : history[index]);
        _historyIndex = Math.Max(index, -1);
    }

    private void SetInput(string text)
    {
        _replacing = true;
        inputBox.Text = text;
        inputBox.CaretIndex = text.Length;
        _replacing = false;
        suggestions.IsOpen = false;
    }

    private void SendButton_Click(object sender, RoutedEventArgs e) => Send();

    private void ClearButton_Click(object sender, RoutedEventArgs e) => logBox.Clear();

    private async void Send()
    {
        var command = inputBox.Text.Trim();
        if (_services is not { } services || command.Length == 0)
        {
            return;
        }

        SetInput("");
        _historyIndex = -1;
        if (!Dialogs.IsSensitive(command))
        {
            var history = services.Settings.CommandHistory;
            history.Remove(command);
            history.Insert(0, command);
            if (history.Count > MaximumHistory)
            {
                history.RemoveRange(MaximumHistory, history.Count - MaximumHistory);
            }
        }

        await Dialogs.GuardAsync(this, async () => await services.Session.ExecuteAsync(command));
    }
}

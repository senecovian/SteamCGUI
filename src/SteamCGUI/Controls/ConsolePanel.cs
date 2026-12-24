using System.Collections.Concurrent;
using System.Text;
using SteamCGUI.Services;

namespace SteamCGUI.Controls;

public partial class ConsolePanel : UserControl
{
    private const int MaximumLength = 2_000_000;
    private const int MaximumHistory = 50;
    private readonly ConcurrentQueue<string> _lines = new();
    private AppServices? _services;

    public ConsolePanel()
    {
        InitializeComponent();
    }

    public void Attach(AppServices services)
    {
        _services = services;
        services.Session.LineReceived += _lines.Enqueue;
        services.Catalog.Changed += UpdateSuggestions;
        inputBox.Items.AddRange([.. services.Settings.CommandHistory]);
        UpdateSuggestions();
        flushTimer.Start();
    }

    private void UpdateSuggestions()
    {
        var suggestions = new AutoCompleteStringCollection();
        suggestions.AddRange([.. _services!.Catalog.Commands.Select(command => command.Name), .. _services.Catalog.Variables.Select(variable => variable.Name)]);
        inputBox.AutoCompleteCustomSource = suggestions;
    }

    private void FlushTimer_Tick(object? sender, EventArgs e)
    {
        if (_lines.IsEmpty)
        {
            return;
        }

        var text = new StringBuilder();
        while (text.Length < MaximumLength / 4 && _lines.TryDequeue(out var line))
        {
            text.AppendLine(line);
        }

        if (logBox.TextLength + text.Length > MaximumLength)
        {
            logBox.Text = logBox.Text[^Math.Min(logBox.TextLength, MaximumLength / 2)..];
        }

        logBox.AppendText(text.ToString());
    }

    private void InputBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            e.Handled = true;
            Send();
        }
    }

    private void SendButton_Click(object? sender, EventArgs e) => Send();

    private void ClearButton_Click(object? sender, EventArgs e) => logBox.Clear();

    private async void Send()
    {
        var command = inputBox.Text.Trim();
        if (_services is not { } services || command.Length == 0)
        {
            return;
        }

        inputBox.Text = "";
        if (!Dialogs.IsSensitive(command))
        {
            Remember(services, command);
        }

        await Dialogs.GuardAsync(this, async () => await services.Session.ExecuteAsync(command));
    }

    private void Remember(AppServices services, string command)
    {
        var history = services.Settings.CommandHistory;
        history.Remove(command);
        history.Insert(0, command);
        if (history.Count > MaximumHistory)
        {
            history.RemoveRange(MaximumHistory, history.Count - MaximumHistory);
        }

        inputBox.Items.Clear();
        inputBox.Items.AddRange([.. history]);
    }
}

using System.Text;

namespace SteamCGUI.Terminal;

public sealed class TerminalScreen(int columns, int rows)
{
    private enum State
    {
        Text,
        Escape,
        Control,
        Command,
        CommandEscape,
        Skip
    }

    private sealed class Row(int columns)
    {
        internal readonly char[] Cells = CreateCells(columns);
        internal bool Wrapped;

        internal string Text => new string(Cells).TrimEnd();

        private static char[] CreateCells(int columns)
        {
            var cells = new char[columns];
            Array.Fill(cells, ' ');
            return cells;
        }
    }

    private readonly List<Row> _rows = [.. Enumerable.Range(0, rows).Select(_ => new Row(columns))];
    private readonly StringBuilder _parameters = new();
    private readonly StringBuilder _joined = new();
    private State _state;
    private int _column;
    private int _row;
    private int _completed;
    private bool _pendingWrap;

    public event Action<string>? LineCompleted;

    public string CurrentLine
    {
        get
        {
            var start = _row;
            while (start > 0 && _rows[start - 1].Wrapped)
            {
                start--;
            }

            return string.Concat(_rows.GetRange(start, _row - start + 1).Select((row, index) =>
                index + start < _row ? new string(row.Cells) : row.Text));
        }
    }

    public void Write(string text)
    {
        foreach (var character in text)
        {
            Process(character);
        }

        CompleteTo(_row);
    }

    public void Flush() => CompleteTo(_row + 1);

    private void Process(char character)
    {
        switch (_state)
        {
            case State.Text:
                ProcessText(character);
                break;
            case State.Escape:
                _parameters.Clear();
                _state = character switch
                {
                    '[' => State.Control,
                    ']' or 'P' or '_' or '^' => State.Command,
                    '(' or ')' or '#' or '%' => State.Skip,
                    _ => State.Text
                };
                break;
            case State.Control:
                if (character is >= '@' and <= '~')
                {
                    _state = State.Text;
                    Execute(character);
                }
                else
                {
                    _parameters.Append(character);
                }

                break;
            case State.Command:
                _state = character switch
                {
                    '\a' => State.Text,
                    '\u001b' => State.CommandEscape,
                    _ => State.Command
                };
                break;
            default:
                _state = State.Text;
                break;
        }
    }

    private void ProcessText(char character)
    {
        switch (character)
        {
            case '\u001b':
                _state = State.Escape;
                break;
            case '\r':
                _column = 0;
                _pendingWrap = false;
                break;
            case '\n':
                _pendingWrap = false;
                LineFeed();
                break;
            case '\b':
                _column = Math.Max(0, _column - 1);
                _pendingWrap = false;
                break;
            case '\t':
                _column = Math.Min(columns - 1, (_column / 8 + 1) * 8);
                break;
            default:
                if (!char.IsControl(character))
                {
                    Put(character);
                }

                break;
        }
    }

    private void Put(char character)
    {
        if (_pendingWrap)
        {
            _rows[_row].Wrapped = true;
            _pendingWrap = false;
            _column = 0;
            LineFeed();
        }

        _rows[_row].Cells[_column] = character;
        if (_column == columns - 1)
        {
            _pendingWrap = true;
        }
        else
        {
            _column++;
        }
    }

    private void LineFeed()
    {
        if (_row < rows - 1)
        {
            _row++;
            return;
        }

        CompleteTo(1);
        _rows.RemoveAt(0);
        _rows.Add(new Row(columns));
        _completed = Math.Max(0, _completed - 1);
    }

    private void Execute(char command)
    {
        var text = _parameters.ToString();
        if (text.StartsWith('?') || text.StartsWith('>') || text.EndsWith(' '))
        {
            return;
        }

        var values = text.Split(';').Select(part => int.TryParse(part, out var value) ? value : 0).ToArray();
        var first = values[0];
        var amount = Math.Max(1, first);
        switch (command)
        {
            case 'H' or 'f':
                Move(amount - 1, values.Length > 1 ? Math.Max(1, values[1]) - 1 : 0);
                break;
            case 'A':
                Move(_row - amount, _column);
                break;
            case 'B':
                Move(_row + amount, _column);
                break;
            case 'C':
                Move(_row, _column + amount);
                break;
            case 'D':
                Move(_row, _column - amount);
                break;
            case 'G':
                Move(_row, amount - 1);
                break;
            case 'd':
                Move(amount - 1, _column);
                break;
            case 'X':
                Erase(_row, _column, _column + amount);
                break;
            case 'K':
                Erase(_row, first == 0 ? _column : 0, first == 1 ? _column + 1 : columns);
                break;
            case 'J':
                EraseDisplay(first);
                break;
        }
    }

    private void Move(int row, int column)
    {
        _row = Math.Clamp(row, 0, rows - 1);
        _column = Math.Clamp(column, 0, columns - 1);
        _pendingWrap = false;
    }

    private void Erase(int row, int from, int to)
    {
        var target = _rows[row];
        Array.Fill(target.Cells, ' ', from, Math.Clamp(to, from, columns) - from);
        if (to >= columns)
        {
            target.Wrapped = false;
        }
    }

    private void EraseDisplay(int mode)
    {
        if (mode is 2 or 3)
        {
            CompleteTo(_row);
            for (var row = 0; row < rows; row++)
            {
                Erase(row, 0, columns);
            }

            _completed = 0;
            return;
        }

        if (mode == 0)
        {
            Erase(_row, _column, columns);
            for (var row = _row + 1; row < rows; row++)
            {
                Erase(row, 0, columns);
            }
        }
    }

    private void CompleteTo(int limit)
    {
        limit = Math.Min(limit, rows);
        while (_completed < limit)
        {
            var row = _rows[_completed++];
            if (row.Wrapped)
            {
                _joined.Append(row.Cells);
                continue;
            }

            _joined.Append(row.Text);
            var line = _joined.ToString();
            _joined.Clear();
            LineCompleted?.Invoke(line);
        }
    }
}

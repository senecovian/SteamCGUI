using System.Text;

namespace SteamCGUI.Services;

public sealed class KeyValues(string name, string? value = null)
{
    public string Name { get; } = name;

    public string? Value { get; } = value;

    public List<KeyValues> Children { get; } = [];

    public string Display => Value is null ? Name : $"{Name}: {Value}";

    public KeyValues? this[string child] => Children.Find(item => item.Name.Equals(child, StringComparison.OrdinalIgnoreCase));

    public string Get(string child) => this[child]?.Value ?? "";

    public KeyValues? Find(params ReadOnlySpan<string> path)
    {
        var node = this;
        foreach (var part in path)
        {
            node = node?[part];
        }

        return node;
    }

    public KeyValues Add(string child, string childValue)
    {
        Children.Add(new KeyValues(child, childValue));
        return this;
    }

    public static KeyValues Parse(string text, bool escapes)
    {
        var position = 0;
        var root = new KeyValues("");
        ReadChildren(root, text, ref position, escapes);
        return root;
    }

    public override string ToString()
    {
        var output = new StringBuilder();
        Write(output, 0);
        return output.ToString();
    }

    private void Write(StringBuilder output, int depth)
    {
        output.Append('\t', depth).Append(Quote(Name));
        if (Value is not null)
        {
            output.Append(' ').Append(Quote(Value)).AppendLine();
            return;
        }

        output.AppendLine().Append('\t', depth).AppendLine("{");
        foreach (var child in Children)
        {
            child.Write(output, depth + 1);
        }

        output.Append('\t', depth).AppendLine("}");
    }

    private static string Quote(string text) => $"\"{text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r\n", "\n")}\"";

    private static void ReadChildren(KeyValues parent, string text, ref int position, bool escapes)
    {
        while (ReadToken(text, ref position, escapes, out var quoted) is { } name)
        {
            if (!quoted && name == "}")
            {
                return;
            }

            if (!quoted && name == "{")
            {
                continue;
            }

            var value = ReadToken(text, ref position, escapes, out var valueQuoted);
            if (!valueQuoted && value == "{")
            {
                var child = new KeyValues(name);
                parent.Children.Add(child);
                ReadChildren(child, text, ref position, escapes);
            }
            else if (value is not null && (valueQuoted || value != "}"))
            {
                parent.Children.Add(new KeyValues(name, value));
            }
            else
            {
                return;
            }
        }
    }

    private static string? ReadToken(string text, ref int position, bool escapes, out bool quoted)
    {
        quoted = false;
        while (position < text.Length)
        {
            if (char.IsWhiteSpace(text[position]))
            {
                position++;
            }
            else if (text.AsSpan(position).StartsWith("//"))
            {
                var end = text.IndexOf('\n', position);
                position = end < 0 ? text.Length : end;
            }
            else
            {
                break;
            }
        }

        if (position >= text.Length)
        {
            return null;
        }

        if (text[position] is '{' or '}')
        {
            return text[position++].ToString();
        }

        var token = new StringBuilder();
        if (text[position] != '"')
        {
            while (position < text.Length && !char.IsWhiteSpace(text[position]) && text[position] is not ('{' or '}' or '"'))
            {
                token.Append(text[position++]);
            }

            return token.ToString();
        }

        quoted = true;
        position++;
        while (position < text.Length && text[position] != '"')
        {
            if (escapes && text[position] == '\\' && position + 1 < text.Length)
            {
                position++;
                token.Append(text[position] switch
                {
                    'n' => '\n',
                    't' => '\t',
                    var other => other
                });
            }
            else
            {
                token.Append(text[position]);
            }

            position++;
        }

        position++;
        return token.ToString();
    }
}

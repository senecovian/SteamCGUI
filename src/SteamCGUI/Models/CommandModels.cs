using System.Text;
using System.Text.Json.Serialization;

namespace SteamCGUI.Models;

[JsonConverter(typeof(JsonStringEnumConverter<ParameterType>))]
public enum ParameterType
{
    Text,
    Number,
    File,
    Save,
    Folder,
    Choice,
    Secret,
    Switch,
    Raw
}

public sealed record CommandParameter
{
    public required string Name { get; init; }
    public ParameterType Type { get; init; }
    public bool Optional { get; init; }
    public IReadOnlyList<string> Choices { get; init; } = [];
    public string? Default { get; init; }
    public string? Flag { get; init; }
}

public sealed record CommandDefinition
{
    public required string Name { get; init; }
    public required string Category { get; init; }
    public string Description { get; init; } = "";
    public bool Confirm { get; init; }
    public IReadOnlyList<CommandParameter> Parameters { get; init; } = [];

    public override string ToString() => Name;

    public string Build(IReadOnlyDictionary<string, string> values)
    {
        var command = new StringBuilder(Name);
        string? skipped = null;
        foreach (var parameter in Parameters)
        {
            var value = values.GetValueOrDefault(parameter.Name)?.Trim() ?? "";
            if (parameter.Type == ParameterType.Switch)
            {
                if (value == bool.TrueString)
                {
                    command.Append(' ').Append(parameter.Flag);
                }

                continue;
            }

            if (value.Length == 0)
            {
                if (!parameter.Optional)
                {
                    throw new FormatException($"{parameter.Name} is required.");
                }

                if (parameter.Flag is null)
                {
                    skipped ??= parameter.Name;
                }

                continue;
            }

            if (parameter.Flag is null && skipped is not null)
            {
                throw new FormatException($"{skipped} is required when {parameter.Name} is set.");
            }

            if (parameter.Type == ParameterType.Number && !long.TryParse(value, out _) && !ulong.TryParse(value, out _))
            {
                throw new FormatException($"{parameter.Name} must be a whole number.");
            }

            if (parameter.Flag is not null)
            {
                command.Append(' ').Append(parameter.Flag);
            }

            command.Append(' ').Append(parameter.Type switch
            {
                ParameterType.Raw => CommandText.SingleLine(value),
                ParameterType.Folder => CommandText.QuotePath(value),
                _ => CommandText.Quote(value)
            });
        }

        return command.ToString();
    }
}

public static class CommandText
{
    public static string SingleLine(string value) => value.Any(char.IsControl)
        ? throw new FormatException("Values cannot contain line breaks or control characters.")
        : value;

    public static string Quote(string value)
    {
        SingleLine(value);
        if (value.Contains('"'))
        {
            throw new FormatException("Values cannot contain quotation marks.");
        }

        return value.Length == 0 || value.Any(char.IsWhiteSpace) ? $"\"{value}\"" : value;
    }

    public static string QuotePath(string value)
    {
        var trimmed = value.TrimEnd('\\', '/');
        return $"\"{Quote(trimmed.EndsWith(':') ? trimmed + "/" : trimmed).Trim('"')}\"";
    }

    public static List<string> Split(string command)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        var started = false;
        foreach (var character in command)
        {
            if (character == '"')
            {
                quoted = !quoted;
                started = true;
            }
            else if (char.IsWhiteSpace(character) && !quoted)
            {
                if (started)
                {
                    result.Add(current.ToString());
                    current.Clear();
                    started = false;
                }
            }
            else
            {
                current.Append(character);
                started = true;
            }
        }

        if (started)
        {
            result.Add(current.ToString());
        }

        return result;
    }

    public static string ToCommandLine(IEnumerable<string> commands) => string.Join(' ', commands.Select(command =>
        command.Any(char.IsWhiteSpace) ? $"\"+{command.Replace("\"", "\\\"")}\"" : $"+{command}"));
}

public sealed class SteamVariable : ObservableModel
{
    public string Name { get; set; } = "";
    public string Value { get; set; } = "";
    public string Description { get; set; } = "";
    public string DefaultValue { get; set; } = "";
    public bool ApplyAtStartup { get; set; }
}

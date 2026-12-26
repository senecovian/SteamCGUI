namespace SteamCGUI.Models;

public sealed class CommandArgument(CommandParameter parameter, string value) : ObservableModel
{
    private string _value = value;

    public event Action? ValueChanged;

    public string Name => parameter.Name;

    public ParameterType Type => parameter.Type;

    public string Label => parameter.Optional || parameter.Type == ParameterType.Switch ? $"{parameter.Name} (optional)" : parameter.Name;

    public string? Hint => parameter.Flag;

    public IReadOnlyList<string> Choices { get; } = ["", .. parameter.Choices];

    public string Value
    {
        get => _value;
        set
        {
            _value = value ?? "";
            NotifyChanged();
            ValueChanged?.Invoke();
        }
    }

    public bool IsOn
    {
        get => Value == bool.TrueString;
        set => Value = value.ToString();
    }
}

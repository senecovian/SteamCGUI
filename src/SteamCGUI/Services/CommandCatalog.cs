using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using SteamCGUI.Models;
using SteamCGUI.Session;

namespace SteamCGUI.Services;

public sealed partial class CommandCatalog
{
    private static readonly string[] DiscoveryTerms = ["a", "e", "i", "o", "u", "_", "s"];
    private readonly Dictionary<string, CommandDefinition> _commands;

    public CommandCatalog()
    {
        _commands = JsonFile.ReadResource<List<CommandDefinition>>("commands.json")
            .ToDictionary(command => command.Name, StringComparer.OrdinalIgnoreCase);
        Variables = new ObservableCollection<SteamVariable>(JsonFile.ReadResource<List<SteamVariable>>("variables.json"));
        foreach (var variable in Variables)
        {
            variable.DefaultValue = variable.Value;
        }
    }

    public event Action? Changed;

    public IEnumerable<CommandDefinition> Commands => _commands.Values;

    public ObservableCollection<SteamVariable> Variables { get; }

    public CommandDefinition this[string name] => _commands[name];

    public CommandDefinition? Find(string name) => _commands.GetValueOrDefault(name);

    public async Task RefreshAsync(SteamSession session, CancellationToken cancellationToken = default)
    {
        var variables = Variables.ToDictionary(variable => variable.Name, StringComparer.OrdinalIgnoreCase);
        foreach (var term in DiscoveryTerms)
        {
            var result = await session.ExecuteAsync($"find {term}", cancellationToken);
            var inCommands = false;
            foreach (var line in result.Lines)
            {
                if (line.StartsWith("ConVars:", StringComparison.Ordinal))
                {
                    inCommands = false;
                    continue;
                }

                if (line.StartsWith("Commands:", StringComparison.Ordinal))
                {
                    inCommands = true;
                    continue;
                }

                if (!inCommands && VariablePattern().Match(line) is { Success: true } variable)
                {
                    var name = variable.Groups[1].Value;
                    if (!variables.TryGetValue(name, out var entry))
                    {
                        entry = new SteamVariable { Name = name, DefaultValue = variable.Groups[2].Value };
                        variables.Add(name, entry);
                    }

                    entry.Value = variable.Groups[2].Value;
                    entry.Description = variable.Groups[3].Value.Trim();
                }
                else if (inCommands && CommandPattern().Match(line) is { Success: true } command)
                {
                    _commands.TryAdd(command.Groups[1].Value, new CommandDefinition
                    {
                        Name = command.Groups[1].Value,
                        Category = "New in this SteamCMD version",
                        Description = command.Groups[2].Value.Trim(),
                        Parameters = [new CommandParameter { Name = "Arguments", Type = ParameterType.Raw, Optional = true }]
                    });
                }
            }
        }

        Variables.Replace(variables.Values.OrderBy(variable => variable.Name, StringComparer.OrdinalIgnoreCase));
        Changed?.Invoke();
    }

    [GeneratedRegex(@"^\s*(\S+) = ""(.*?)""\s*:\s?(.*)$")]
    private static partial Regex VariablePattern();

    [GeneratedRegex(@"^\s*([A-Za-z_@]\w*) : ?(.*)$")]
    private static partial Regex CommandPattern();
}

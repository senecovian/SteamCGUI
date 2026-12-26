using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace SteamCGUI.Services;

public static partial class ReleaseNotes
{
    public static FlowDocument Create(string markdown)
    {
        var document = new FlowDocument { PagePadding = new Thickness(0), FontFamily = new FontFamily("Segoe UI Variable, Segoe UI"), FontSize = 14, TextAlignment = TextAlignment.Left };
        foreach (var line in markdown.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            document.Blocks.Add(CreateBlock(line));
        }

        return document;
    }

    private static Paragraph CreateBlock(string line)
    {
        if (line.StartsWith('#'))
        {
            var level = line.Length - line.TrimStart('#').Length;
            return new Paragraph(new Run(Clean(line[level..])))
            {
                FontSize = level < 3 ? 18 : 15,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 12, 0, 6)
            };
        }

        return line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal)
            ? new Paragraph(new Run("\u2022  " + Clean(line[2..]))) { Margin = new Thickness(14, 0, 0, 4), TextIndent = -14 }
            : new Paragraph(new Run(Clean(line))) { Margin = new Thickness(0, 0, 0, 8) };
    }

    private static string Clean(string text) => Marks().Replace(Links().Replace(text, "$1"), "").Trim();

    [GeneratedRegex(@"!?\[([^\]]*)\]\([^)]*\)")]
    private static partial Regex Links();

    [GeneratedRegex(@"\*\*|`")]
    private static partial Regex Marks();
}

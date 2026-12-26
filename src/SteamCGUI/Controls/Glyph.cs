using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SteamCGUI.Controls;

[MarkupExtensionReturnType(typeof(TextBlock))]
public sealed class Glyph(string code) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var icon = new TextBlock { Text = char.ConvertFromUtf32(int.Parse(code, NumberStyles.HexNumber, CultureInfo.InvariantCulture)) };
        icon.SetResourceReference(FrameworkElement.StyleProperty, "GlyphText");
        return icon;
    }
}

using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace AtomUI.Desktop.Controls.Themes;

internal static class SegmentedThemeBindings
{
    public static readonly IMultiValueConverter Background =
        new FuncMultiValueConverter<object?, IBrush?>(static values => values switch
        {
            [IBrush brush] => brush,
            [Color color] => new ImmutableSolidColorBrush(color),
            [string text] when Color.TryParse(text, out var color) => new ImmutableSolidColorBrush(color),
            _ => null
        });

    public static readonly IMultiValueConverter BoxShadows =
        new FuncMultiValueConverter<object?, BoxShadows>(static values => values switch
        {
            [BoxShadows shadows] => shadows,
            [string text] => ParseShadows(text),
            _ => default
        });

    private static BoxShadows ParseShadows(string text)
    {
        try
        {
            return Avalonia.Media.BoxShadows.Parse(text);
        }
        catch (Exception ex) when (ex is FormatException or OverflowException or ArgumentException)
        {
            return default;
        }
    }
}

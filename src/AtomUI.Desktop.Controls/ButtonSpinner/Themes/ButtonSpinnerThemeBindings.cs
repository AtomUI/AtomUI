using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data.Converters;

namespace AtomUI.Desktop.Controls.Themes;

internal static class ButtonSpinnerThemeBindings
{
    public static readonly IValueConverter HandleWidth =
        new FuncValueConverter<double?, double>(static width => width ?? double.NaN);

    public static readonly IMultiValueConverter AutomationName =
        new FuncMultiValueConverter<object?, string?>(static values =>
            values[0] is string name && !string.IsNullOrWhiteSpace(name) ? name : values[1] as string);
}

// Scoped to the four affix presenters. Avalonia tries the caller's matching template first.
internal sealed class ButtonSpinnerIconTemplate : IDataTemplate
{
    public bool Match(object? data) => data is IIconTemplate or PathIcon;

    public Control? Build(object? data) => data is IIconTemplate template ? template.Build() : data as PathIcon;
}

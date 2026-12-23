using Avalonia.Data.Converters;

namespace AtomUI.Desktop.Controls.Themes;

internal static class FormItemThemeBindings
{
    // Hidden labels retain their last bounds. Only a label sharing the input row
    // needs to reserve height above the help and validation messages.
    public static readonly IMultiValueConverter ContentMinHeight =
        new FuncMultiValueConverter<object?, double>(static values =>
            values is [true, FormItemLayout.Horizontal, double height] ? height : 0);
}

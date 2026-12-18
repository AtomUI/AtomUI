using AtomUI.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace AtomUI.Desktop.Controls.Themes;

internal static class NumericUpDownThemeBindings
{
    public static readonly IMultiValueConverter ResolveClearIcon =
        new FuncMultiValueConverter<object?, PathIcon>(static values =>
            values[0] as PathIcon ?? (values[1] as IIconTemplate)?.Build() ?? new CloseCircleFilled());
}

using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Media;
using Avalonia.Data;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Themes;

internal class ListBoxTheme : ControlTheme
{
    public static BindingBase SelectedIndicatorBrush { get; } =
        SurfaceForegroundBinding.ForSelection(ListBoxTokenKind.ItemSelectedIndicatorColor, ListBox.ItemSelectedBgProperty, ColorContrast.Indicator);
}

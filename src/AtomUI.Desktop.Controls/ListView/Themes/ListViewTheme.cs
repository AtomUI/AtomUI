using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Media;
using Avalonia.Data;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Themes;

internal class ListViewTheme : ControlTheme
{
    public static BindingBase SelectedForeground { get; } =
        SurfaceForegroundBinding.ForSelection(ListViewTokenKind.ItemSelectedColor, ListView.ItemSelectedBgProperty, ColorContrast.Text);

    public static BindingBase SelectedIndicatorBrush { get; } =
        SurfaceForegroundBinding.ForSelection(ListViewTokenKind.ItemSelectedIndicatorColor, ListView.ItemSelectedBgProperty, ColorContrast.Indicator);
}

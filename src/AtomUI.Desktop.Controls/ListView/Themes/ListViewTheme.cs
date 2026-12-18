using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Media;
using Avalonia.Data;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Themes;

internal class ListViewTheme : ControlTheme
{
    public static BindingBase SelectedForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(ListViewTokenKey.ItemSelectedColor, ListView.ItemSelectedBgProperty,
            ListView.ItemSelectedBgColorProperty, SurfaceUsage.LabelOnFill);

    public static BindingBase SelectedIndicatorBrush { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(ListViewTokenKey.ItemSelectedIndicatorColor, ListView.ItemSelectedBgProperty,
            ListView.ItemSelectedBgColorProperty, SurfaceUsage.IndicatorOnFill);

    public static BindingBase HoverForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(ListViewTokenKey.ItemHoverColor, ListView.ItemHoverBgProperty,
            ListView.ItemHoverBgColorProperty, SurfaceUsage.LabelOnFill);
}

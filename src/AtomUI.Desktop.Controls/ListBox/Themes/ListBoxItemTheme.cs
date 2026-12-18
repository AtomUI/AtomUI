using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Media;
using Avalonia.Data;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Themes;

internal class ListBoxItemTheme : ControlTheme
{
    public static BindingBase SelectedForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(ListBoxTokenKey.ItemSelectedColor, ListBoxItem.ItemSelectedBgProperty,
            ListBoxItem.ThemeItemSelectedBgProperty, SurfaceUsage.LabelOnFill);

    public static BindingBase HoverForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(ListBoxTokenKey.ItemHoverColor, ListBoxItem.ItemHoverBgProperty,
            ListBoxItem.ThemeItemHoverBgProperty, SurfaceUsage.LabelOnFill);
}

using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Media;
using Avalonia.Controls;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes;

internal class TransferListViewTheme : ResourceDictionary
{
    public static BindingBase SelectedForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(TransferListViewTokenKey.ItemSelectedColor, ListView.ItemSelectedBgProperty,
            ListView.ItemSelectedBgColorProperty, SurfaceUsage.LabelOnFill);

    public static BindingBase HoverForeground { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(TransferListViewTokenKey.ItemHoverColor, ListView.ItemHoverBgProperty,
            ListView.ItemHoverBgColorProperty, SurfaceUsage.LabelOnFill);
}

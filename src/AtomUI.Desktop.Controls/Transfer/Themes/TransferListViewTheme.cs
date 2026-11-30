using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Media;
using Avalonia.Controls;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes;

internal class TransferListViewTheme : ResourceDictionary
{
    public static BindingBase SelectedForeground { get; } =
        SurfaceForegroundBinding.ForSelection(TransferListViewTokenKind.ItemSelectedColor, ListView.ItemSelectedBgProperty, ColorContrast.Text);
}

using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Media;
using Avalonia.Data;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Themes;

internal class ListBoxItemTheme : ControlTheme
{
    public static BindingBase SelectedForeground { get; } =
        SurfaceForegroundBinding.ForSelection(ListBoxTokenKind.ItemSelectedColor, ListBoxItem.ItemSelectedBgProperty, ColorContrast.Text);
}

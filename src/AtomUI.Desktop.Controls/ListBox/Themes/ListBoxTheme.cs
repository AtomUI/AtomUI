using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Media;
using Avalonia.Data;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Themes;

internal class ListBoxTheme : ControlTheme
{
    public static BindingBase SelectedIndicatorBrush { get; } =
        ContrastAwareForegroundBinding.OnInstanceFill(ListBoxTokenKind.ItemSelectedIndicatorColor, ListBox.ItemSelectedBgProperty,
            ListBox.ThemeItemSelectedBgProperty, SurfaceUsage.IndicatorOnFill);
}

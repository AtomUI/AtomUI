using Avalonia;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Themes;

internal class ListViewItemTheme : ControlTheme
{
    #region 公共属性定义

    /// <summary>
    /// Exposes the row's padding source to compiled AXAML as an Avalonia property. The XAML
    /// compiler resolves public fields, so the alias lives on the internal theme.
    /// </summary>
    public static readonly DirectProperty<ListViewItem, Thickness> ItemPaddingProperty = ListViewItem.ItemPaddingProperty;

    #endregion
}

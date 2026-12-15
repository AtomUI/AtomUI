using Avalonia;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

internal sealed class DescriptionDefaultItem : DescriptionCell
{
    #region 内部属性定义

    internal static readonly DirectProperty<DescriptionDefaultItem, Orientation> LayoutProperty =
        AvaloniaProperty.RegisterDirect<DescriptionDefaultItem, Orientation>(nameof(Layout),
            o => o.Layout,
            (o, v) => o.Layout = v);

    private Orientation _layout;

    internal Orientation Layout
    {
        get => _layout;
        set => SetAndRaise(LayoutProperty, ref _layout, value);
    }

    #endregion
}

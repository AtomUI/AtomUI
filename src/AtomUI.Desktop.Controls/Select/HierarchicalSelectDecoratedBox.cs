using Avalonia;

namespace AtomUI.Desktop.Controls;

internal sealed class HierarchicalSelectDecoratedBox : AddOnDecoratedBox
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsMultipleProperty =
        AvaloniaProperty.Register<HierarchicalSelectDecoratedBox, bool>(
            nameof(IsMultiple));

    public static readonly DirectProperty<HierarchicalSelectDecoratedBox, bool> IsSelectionEmptyProperty =
        AvaloniaProperty.RegisterDirect<HierarchicalSelectDecoratedBox, bool>(
            nameof(IsSelectionEmpty),
            o => o.IsSelectionEmpty,
            (o, v) => o.IsSelectionEmpty = v);

    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AvaloniaProperty.Register<HierarchicalSelectDecoratedBox, bool>(nameof(IsDropDownOpen));

    public bool IsMultiple
    {
        get => GetValue(IsMultipleProperty);
        set => SetValue(IsMultipleProperty, value);
    }

    private bool _isSelectionEmpty = true;

    public bool IsSelectionEmpty
    {
        get => _isSelectionEmpty;
        set => SetAndRaise(IsSelectionEmptyProperty, ref _isSelectionEmpty, value);
    }

    public bool IsDropDownOpen
    {
        get => GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    #endregion
}

using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

// The trigger alone reserves space. The second child is arranged outside that slot, using the
// menu size from this layout pass even when a change of direction also changes its orientation.
internal sealed class FloatButtonMenuPanel : Panel
{
    #region 公共属性定义

    public static readonly StyledProperty<FloatButtonGroupMenuPlacement> MenuPlacementProperty =
        FloatButtonGroup.MenuPlacementProperty.AddOwner<FloatButtonMenuPanel>();

    public FloatButtonGroupMenuPlacement MenuPlacement
    {
        get => GetValue(MenuPlacementProperty);
        set => SetValue(MenuPlacementProperty, value);
    }

    #endregion

    static FloatButtonMenuPanel()
    {
        AffectsArrange<FloatButtonMenuPanel>(MenuPlacementProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        Children[0].Measure(Size.Infinity);
        Children[1].Measure(Size.Infinity);
        return Children[0].DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var trigger = Children[0];
        var menu = Children[1];
        trigger.Arrange(new Rect(trigger.DesiredSize));
        var origin = MenuPlacement switch
        {
            FloatButtonGroupMenuPlacement.Top => new Point(0, -menu.DesiredSize.Height),
            FloatButtonGroupMenuPlacement.Bottom => new Point(0, trigger.Bounds.Bottom),
            FloatButtonGroupMenuPlacement.Left => new Point(-menu.DesiredSize.Width, 0),
            _ => new Point(trigger.Bounds.Right, 0)
        };
        menu.Arrange(new Rect(origin, menu.DesiredSize));
        return finalSize;
    }
}

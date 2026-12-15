using AtomUI.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Rendering;

namespace AtomUI.Desktop.Controls;

internal class TabScrollContentPresenter : LayeredScrollContentPresenter, ICustomHitTest
{
    #region 内部属性定义

    internal static readonly DirectProperty<TabScrollContentPresenter, Dock> TabStripPlacementProperty =
        AvaloniaProperty.RegisterDirect<TabScrollContentPresenter, Dock>(nameof(TabStripPlacement),
            o => o.TabStripPlacement,
            (o, v) => o.TabStripPlacement = v);

    private Dock _tabStripPlacement = Dock.Top;

    internal Dock TabStripPlacement
    {
        get => _tabStripPlacement;
        set => SetAndRaise(TabStripPlacementProperty, ref _tabStripPlacement, value);
    }

    #endregion

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        var delta = e.Delta;
        if (TabStripPlacement is Dock.Top or Dock.Bottom)
        {
            // Native horizontal input follows the flow direction. A vertical wheel
            // advances the logical offset the same way in both directions.
            var x = delta.X != 0 ? delta.X : FlowDirection == FlowDirection.RightToLeft ? -delta.Y : delta.Y;
            delta = new Vector(x, 0);
        }
        else
        {
            delta = new Vector(0, delta.Y != 0 ? delta.Y : delta.X);
        }

        if (delta == e.Delta && e.KeyModifiers != KeyModifiers.Shift)
        {
            base.OnPointerWheelChanged(e);
            return;
        }

        // Only the presenter consumes the remapped delta. Keep the original routed
        // event and its modifiers intact for ancestors at a scroll boundary.
        var mapped = new PointerWheelEventArgs(e.Source, e.Pointer, this, e.GetPosition(this),
            e.Timestamp, e.Properties, e.KeyModifiers & ~KeyModifiers.Shift, delta);
        base.OnPointerWheelChanged(mapped);
        e.Handled = mapped.Handled;
    }

    public bool HitTest(Point point) => true;
}

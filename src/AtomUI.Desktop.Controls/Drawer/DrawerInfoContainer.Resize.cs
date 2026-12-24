using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

internal partial class DrawerInfoContainer
{
    private Control? _resizeHandle;
    private IPointer? _resizePointer;
    private Point _resizeOrigin;
    private Dimension _originalSize;
    private double _startExtent;

    private Drawer? ResizeOwner => TemplatedParent is DrawerContainer
    {
        IsClosing: false, ActiveChild: null,
        Owner: { IsResizable: true, IsOpen: true, IsEffectivelyEnabled: true, IsOnActiveBranch: true } owner
    } ? owner : null;

    private void TryStartResize(PointerPressedEventArgs e)
    {
        if (_resizePointer != null || _resizeHandle == null || !ReferenceEquals(e.Source, _resizeHandle) ||
            ResizeOwner is not { } owner)
        {
            return;
        }
        _originalSize = owner.DialogSize;
        _startExtent = owner.EffectiveDialogSize;
        _resizeOrigin = e.GetPosition(TopLevel.GetTopLevel(this));
        _resizePointer = e.Pointer;
        e.PreventGestureRecognition();
        e.Pointer.Capture(this);
    }

    private double GetSizeDelta(Vector delta) => Placement switch
    {
        DrawerPlacement.Left => delta.X,
        DrawerPlacement.Right => -delta.X,
        DrawerPlacement.Top => delta.Y,
        DrawerPlacement.Bottom => -delta.Y,
        _ => 0
    };

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (ReferenceEquals(e.Pointer, _resizePointer) && ResizeOwner is { } owner)
        {
            var delta = e.GetPosition(TopLevel.GetTopLevel(this)) - _resizeOrigin;
            ApplyResize(owner, _startExtent + GetSizeDelta(delta));
            e.Handled = true;
        }
    }

    private static bool ApplyResize(Drawer owner, double value)
    {
        var size = owner.ConstrainDialogSize(value);
        if (size == owner.EffectiveDialogSize)
        {
            return false;
        }
        owner.SetCurrentValue(Drawer.DialogSizeProperty, new Dimension(size));
        return true;
    }

    private void FinishResize(IPointer pointer)
    {
        if (!ReferenceEquals(pointer, _resizePointer))
        {
            return;
        }
        _resizePointer = null;
        pointer.Capture(null);
        if (ResizeOwner is not { } owner)
        {
            return;
        }
        if (owner.EffectiveDialogSize == _startExtent)
        {
            // A round trip must keep a percentage or an unclamped size responsive to future host changes.
            owner.SetCurrentValue(Drawer.DialogSizeProperty, _originalSize);
        }
        else
        {
            owner.NotifyResizeCompleted();
        }
    }

    internal void CancelResize()
    {
        if (_resizePointer is not { } pointer)
        {
            return;
        }
        _resizePointer = null;
        if (ReferenceEquals(pointer.Captured, this))
        {
            pointer.Capture(null);
        }
        if (TemplatedParent is DrawerContainer { Owner: { } owner })
        {
            owner.SetCurrentValue(Drawer.DialogSizeProperty, _originalSize);
        }
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (ReferenceEquals(e.Pointer, _resizePointer))
        {
            CancelResize();
        }
        base.OnPointerCaptureLost(e);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelResize();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || _resizeHandle == null || !ReferenceEquals(e.Source, _resizeHandle) ||
            e.KeyModifiers != KeyModifiers.None || ResizeOwner is not { } owner)
        {
            return;
        }
        var change = GetSizeDelta(e.Key switch
        {
            Key.Left => new Vector(-8, 0),
            Key.Right => new Vector(8, 0),
            Key.Up => new Vector(0, -8),
            Key.Down => new Vector(0, 8),
            _ => default
        });
        if (change != 0 && _resizePointer == null)
        {
            e.Handled = true;
            if (ApplyResize(owner, owner.EffectiveDialogSize + change))
            {
                owner.NotifyResizeCompleted();
            }
        }
    }
}

using AtomUI.Controls;
using AtomUI.Media;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal sealed class ResizeHandle : TemplatedControl
{
    #region 内部属性定义

    internal static readonly StyledProperty<double> LineWidthProperty =
        AvaloniaProperty.Register<ResizeHandle, double>(nameof(LineWidth));

    internal double LineWidth
    {
        get => GetValue(LineWidthProperty);
        set => SetValue(LineWidthProperty, value);
    }

    #endregion

    private IPointer? _pointer;
    private Point _startPoint;
    private bool _dragging;
    private IPen? _indicatorPen;

    static ResizeHandle()
    {
        AffectsRender<ResizeHandle>(ForegroundProperty, LineWidthProperty);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        EndDrag();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsVisibleProperty && !IsVisible)
        {
            EndDrag();
        }
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var size = Math.Min(Bounds.Width, Bounds.Height);
        if (size <= 0 || LineWidth <= 0)
        {
            return;
        }

        PenUtils.TryModifyOrCreate(ref _indicatorPen, Foreground, LineWidth);
        if (_indicatorPen is null)
        {
            return;
        }

        // Keep the strokes clear of the curved border and inside the hit area at both ends.
        var unit = size / 16;
        var right = Bounds.Width - 5 * unit;
        var bottom = Bounds.Height - 5 * unit;
        foreach (var length in (ReadOnlySpan<double>)[9 * unit, 5 * unit])
        {
            context.DrawLine(_indicatorPen, new Point(right, bottom - length), new Point(right - length, bottom));
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (_pointer is not null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed ||
            TemplatedParent is not TextArea { IsResizable: true })
        {
            return;
        }

        _startPoint = e.GetPosition(TopLevel.GetTopLevel(this));
        _pointer = e.Pointer;
        _pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (e.Pointer != _pointer || !e.Properties.IsLeftButtonPressed || TemplatedParent is not TextArea owner)
        {
            return;
        }

        var delta = e.GetPosition(TopLevel.GetTopLevel(this)) - _startPoint;
        if (!_dragging)
        {
            if (Math.Abs(delta.Y) <= Constants.DragThreshold)
            {
                return;
            }

            owner.NotifyAboutToResize();
            _dragging = true;
        }
        owner.NotifyResizing(delta);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (e.Pointer == _pointer)
        {
            EndDrag();
            e.Handled = true;
        }
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (e.Pointer == _pointer)
        {
            EndDrag();
        }
    }

    private void EndDrag()
    {
        var pointer = _pointer;
        _pointer = null;
        if (_dragging)
        {
            _dragging = false;
            (TemplatedParent as TextArea)?.NotifyResizeCompleted();
        }
        if (pointer?.Captured == this)
        {
            pointer.Capture(null);
        }
    }
}

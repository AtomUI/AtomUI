using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// A scroll bar that ignores physical resize rounding in automatic visibility mode and keeps the owning
/// viewer's scroll bars visible during a thumb drag.
/// </summary>
[PseudoClasses(StdPseudoClass.Vertical, StdPseudoClass.Horizontal)]
public abstract class AbstractScrollBar : ScrollBar, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractScrollBar>();

    /// <summary>
    /// Animates changes to the thumb's color and thickness. The viewer supplies this value to its scroll bars.
    /// A standalone scroll bar uses the theme's <c>EnableMotion</c> token by default.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    private TopLevel? _scaleRoot;
    private IPointer? _thumbPointer;
    private IDisposable? _dragVisibility;

    static AbstractScrollBar()
    {
        MaximumProperty.OverrideMetadata<AbstractScrollBar>(
            new StyledPropertyMetadata<double>(coerce: CoerceMaximum));

        PointerPressedEvent.AddClassHandler<AbstractScrollBar>(
            (x, e) => x.HandleThumbPointerPressed(e), RoutingStrategies.Tunnel);
        Thumb.DragStartedEvent.AddClassHandler<AbstractScrollBar>(
            (x, e) => x.NotifyThumbDragStarted(e), RoutingStrategies.Bubble);
        Thumb.DragCompletedEvent.AddClassHandler<AbstractScrollBar>(
            (x, e) => x.NotifyThumbDragCompleted(e), RoutingStrategies.Bubble);
    }

    /// <summary>
    /// Rechecks a range supplied before the scroll bar had a layout scale.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateScaleRoot();
        CoerceValue(MaximumProperty);
    }

    /// <summary>
    /// Releases the drag and scale subscriptions even when a template change has removed the templated parent.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelThumbDrag();
        DetachScaleRoot();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        CancelThumbDrag();
        base.OnTemplateChanged(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VisibilityProperty)
        {
            UpdateScaleRoot();
            CoerceValue(MaximumProperty);
        }
        else if (change.Property == IsExpandedProperty)
        {
            OnIsExpandedChanged(change.GetOldValue<bool>(), change.GetNewValue<bool>());
        }
    }

    /// <summary>
    /// Called after the native <see cref="ScrollBar.IsExpanded" /> state changes. An auto-hide policy change
    /// that leaves the state unchanged does not trigger this callback.
    /// </summary>
    /// <remarks>
    /// The native scroll bar owns both delays. Overrides may omit the base call. The notification describes
    /// a state change and can precede the end of a theme transition.
    /// </remarks>
    protected virtual void OnIsExpandedChanged(bool oldValue, bool newValue)
    {
    }

    /// <summary>
    /// Keeps the viewer's bars visible until this drag ends, even when the pointer leaves the viewer.
    /// </summary>
    protected virtual void NotifyThumbDragStarted(VectorEventArgs e)
    {
        if (TemplatedParent is AbstractScrollViewer viewer)
        {
            // Each bar owns its contribution. A template can clear TemplatedParent before the thumb loses capture.
            _dragVisibility ??= viewer.SetValue(
                AbstractScrollViewer.IsScrollBarDraggingProperty, true, BindingPriority.Template);
        }
    }

    /// <summary>
    /// Releases only this bar's contribution to drag visibility.
    /// </summary>
    protected virtual void NotifyThumbDragCompleted(VectorEventArgs e)
    {
        _thumbPointer = null;
        ReleaseDragVisibility();
    }

    private void HandleThumbPointerPressed(PointerPressedEventArgs e)
    {
        // DragStarted carries only a vector. Remember the pointer before the thumb handles the press.
        if (e.Source is Visual source &&
            source.FindAncestorOfType<Thumb>(includeSelf: true) is { } thumb &&
            this.IsVisualAncestorOf(thumb))
        {
            _thumbPointer = e.Pointer;
        }
    }

    private void CancelThumbDrag()
    {
        var pointer = _thumbPointer;
        _thumbPointer = null;
        if (pointer?.Captured is Visual captured && this.IsVisualAncestorOf(captured))
        {
            // Let the old thumb bubble DragCompleted before its template is disconnected. The native
            // ScrollBar needs that event to end its drag and start the normal collapse delay.
            pointer.Capture(null);
        }

        ReleaseDragVisibility();
    }

    private void ReleaseDragVisibility()
    {
        _dragVisibility?.Dispose();
        _dragVisibility = null;
    }

    private void UpdateScaleRoot()
    {
        var root = Visibility == ScrollBarVisibility.Auto ? TopLevel.GetTopLevel(this) : null;
        if (_scaleRoot == root)
        {
            return;
        }

        DetachScaleRoot();
        _scaleRoot = root;
        if (_scaleRoot is not null)
        {
            _scaleRoot.ScalingChanged += HandleScalingChanged;
        }
    }

    private void DetachScaleRoot()
    {
        if (_scaleRoot is not null)
        {
            _scaleRoot.ScalingChanged -= HandleScalingChanged;
            _scaleRoot = null;
        }
    }

    private void HandleScalingChanged(object? sender, EventArgs e)
    {
        CoerceValue(MaximumProperty);
    }

    private static double CoerceMaximum(AvaloniaObject sender, double value)
    {
        var bar = (AbstractScrollBar)sender;
        if (!double.IsFinite(value))
        {
            return bar.Maximum;
        }

        var minimum = bar.Minimum;
        if (value <= minimum)
        {
            return minimum;
        }

        // A logical unit can be a whole item. Only physical Auto ranges can be resize rounding noise.
        if (bar.Visibility != ScrollBarVisibility.Auto ||
            bar.TemplatedParent is ScrollViewer { Presenter.Child: ILogicalScrollable { IsLogicalScrollEnabled: true } })
        {
            return value;
        }

        var scale = LayoutHelper.GetLayoutScale(bar);
        return (value - minimum) * scale <= 1 + LayoutHelper.LayoutEpsilon ? minimum : value;
    }
}

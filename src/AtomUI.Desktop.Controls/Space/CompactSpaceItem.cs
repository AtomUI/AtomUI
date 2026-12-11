using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal sealed class CompactSpaceItem : Decorator, ICompactSpaceAware
{
    #region 内部属性定义

    internal static readonly StyledProperty<SpaceItemPosition?> CompactSpaceItemPositionProperty =
        CompactSpaceAwareControlProperty.CompactSpaceItemPositionProperty.AddOwner<CompactSpaceItem>();
    internal static readonly StyledProperty<Orientation> CompactSpaceOrientationProperty =
        CompactSpaceAwareControlProperty.CompactSpaceOrientationProperty.AddOwner<CompactSpaceItem>();
    internal static readonly StyledProperty<bool> IsUsedInCompactSpaceProperty =
        CompactSpaceAwareControlProperty.IsUsedInCompactSpaceProperty.AddOwner<CompactSpaceItem>();

    internal SpaceItemPosition? CompactSpaceItemPosition => GetValue(CompactSpaceItemPositionProperty);
    internal Orientation CompactSpaceOrientation => GetValue(CompactSpaceOrientationProperty);
    internal bool IsUsedInCompactSpace => GetValue(IsUsedInCompactSpaceProperty);

    #endregion

    private IDisposable? _sizeBinding;
    private IDisposable? _horizontalStretch;
    private IDisposable? _verticalStretch;
    private int _index = -1;
    private CompactSpaceSize _size;

    static CompactSpaceItem()
    {
        ClipToBoundsProperty.OverrideDefaultValue<CompactSpaceItem>(false);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (Child is { } target)
        {
            target.Classes.CollectionChanged += HandleChildClassesChanged;
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (Child is { } target)
        {
            target.Classes.CollectionChanged -= HandleChildClassesChanged;
        }
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        if (_index <= 0 || CompactSpaceItemPosition is not { } position ||
            CompactSpace.HasPositionFlag(position, SpaceItemPosition.First) || Child is not ICompactSpaceAware aware)
        {
            if (RenderTransform is not null)
            {
                RenderTransform = null;
            }
            return size;
        }

        var thickness = BorderUtils.BuildRenderScaleAwareThickness(Child, aware.GetBorderThickness());
        var offset = -thickness * _index;
        var x = CompactSpaceOrientation == Orientation.Horizontal ? offset : 0;
        var y = CompactSpaceOrientation == Orientation.Vertical ? offset : 0;
        if (RenderTransform is TranslateTransform transform)
        {
            if (transform.X != x || transform.Y != y)
            {
                transform.X = x;
                transform.Y = y;
            }
        }
        else
        {
            RenderTransform = new TranslateTransform(x, y);
        }
        return size;
    }

    #region 内部协作 API

    internal void AttachChild(CompactSpace owner, Control child)
    {
        Child = child;
        // The group creates this wrapper for runtime content outside its ControlTemplate.
        // These projections end when the child leaves its slot; local child settings retain priority.
        _horizontalStretch = child.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Stretch, BindingPriority.Template);
        _verticalStretch = child.SetValue(VerticalAlignmentProperty, VerticalAlignment.Stretch, BindingPriority.Template);
        if (child is ICustomizableSizeTypeAware)
        {
            _sizeBinding = child.Bind(CompactSpace.SizeTypeProperty, owner.GetObservable(CompactSpace.SizeTypeProperty), BindingPriority.Template);
        }
    }

    internal void Configure(int index, SpaceItemPosition position, Orientation orientation, CompactSpaceSize size)
    {
        if (Child is not ICompactSpaceAware aware)
        {
            return;
        }
        var axisChanged = _index < 0 || orientation != CompactSpaceOrientation;
        if (axisChanged || _size != size)
        {
            _size = size;
            Width = orientation == Orientation.Horizontal && size.IsAbsolute ? size.Value : double.NaN;
            Height = orientation == Orientation.Vertical && size.IsAbsolute ? size.Value : double.NaN;
            HorizontalAlignment = orientation == Orientation.Horizontal && size.IsAbsolute ? HorizontalAlignment.Left : HorizontalAlignment.Stretch;
            VerticalAlignment = orientation == Orientation.Vertical && size.IsAbsolute ? VerticalAlignment.Top : VerticalAlignment.Stretch;
        }
        if (axisChanged)
        {
            SetCurrentValue(CompactSpaceOrientationProperty, orientation);
            aware.NotifyOrientationChange(orientation);
        }
        SetPosition(position);
        if (_index != index || axisChanged)
        {
            _index = index;
            InvalidateMeasure();
        }
    }

    internal void ReleaseChild()
    {
        if (Child is not { } child)
        {
            return;
        }
        child.Classes.CollectionChanged -= HandleChildClassesChanged;
        _sizeBinding?.Dispose();
        _horizontalStretch?.Dispose();
        _verticalStretch?.Dispose();
        _sizeBinding = _horizontalStretch = _verticalStretch = null;
        SetPosition(null);
        Child = null;
    }

    #endregion

    #region 实现 ICompactSpaceAware 接口

    void ICompactSpaceAware.NotifyPositionChange(SpaceItemPosition? position) => SetPosition(position);

    void ICompactSpaceAware.NotifyOrientationChange(Orientation orientation)
    {
        if (orientation != CompactSpaceOrientation)
        {
            SetCurrentValue(CompactSpaceOrientationProperty, orientation);
            (Child as ICompactSpaceAware)?.NotifyOrientationChange(orientation);
            InvalidateMeasure();
        }
    }

    bool ICompactSpaceAware.IsAlwaysActiveZIndex() => Child is ICompactSpaceAware aware && aware.IsAlwaysActiveZIndex();

    bool ICompactSpaceAware.IgnoreZIndexChange() => Child is ICompactSpaceAware aware && aware.IgnoreZIndexChange();

    double ICompactSpaceAware.GetBorderThickness() => Child is ICompactSpaceAware aware ? aware.GetBorderThickness() : 0;

    #endregion

    private void SetPosition(SpaceItemPosition? position)
    {
        if (CompactSpaceItemPosition != position)
        {
            SetCurrentValue(IsUsedInCompactSpaceProperty, position is not null);
            SetCurrentValue(CompactSpaceItemPositionProperty, position);
            (Child as ICompactSpaceAware)?.NotifyPositionChange(position);
            InvalidateMeasure();
        }
    }

    private void HandleChildClassesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (Child?.Classes.Contains(StdPseudoClass.FocusWithIn) == true)
        {
            ZIndex = CompactSpace.ACTIVE_ZINDEX;
        }
    }
}

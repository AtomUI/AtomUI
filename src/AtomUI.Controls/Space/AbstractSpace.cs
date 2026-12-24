using System.Collections.Specialized;
using System.ComponentModel;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Shared layout host of the Space controls: lays its children out along one main axis, optionally wraps
/// them into lines, aligns them inside a line and distributes the remaining main-axis space of each line.
/// </summary>
public abstract class AbstractSpace : Control,
                                      IChildIndexProvider,
                                      INavigableContainer
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ItemSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<AbstractSpace, double>(nameof(ItemSpacing));

    /// <summary>
    /// Identifies the <see cref="LineSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> LineSpacingProperty =
        AvaloniaProperty.Register<AbstractSpace, double>(nameof(LineSpacing));

    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<AbstractSpace, Orientation>(nameof(Orientation), defaultValue: Orientation.Horizontal);

    /// <summary>
    /// Identifies the <see cref="ItemsAlignment" /> property.
    /// </summary>
    public static readonly StyledProperty<SpaceItemsAlignment> ItemsAlignmentProperty =
        AvaloniaProperty.Register<AbstractSpace, SpaceItemsAlignment>(nameof(ItemsAlignment), defaultValue: SpaceItemsAlignment.Start);

    /// <summary>
    /// Identifies the <see cref="ItemWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ItemWidthProperty =
        AvaloniaProperty.Register<AbstractSpace, double>(nameof(ItemWidth), double.NaN);

    /// <summary>
    /// Identifies the <see cref="ItemHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<AbstractSpace, double>(nameof(ItemHeight), double.NaN);

    /// <summary>
    /// Identifies the <see cref="IsWrap" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsWrapProperty =
        AvaloniaProperty.Register<AbstractSpace, bool>(nameof(IsWrap), true);

    /// <summary>
    /// Identifies the <see cref="Justify" /> property.
    /// </summary>
    public static readonly StyledProperty<SpaceJustify> JustifyProperty =
        AvaloniaProperty.Register<AbstractSpace, SpaceJustify>(nameof(Justify), SpaceJustify.Start);

    /// <summary>
    /// Gap between two adjacent items of the same line, not added around invisible children. Extra gaps from
    /// <see cref="Justify" /> come on top of it. The default is 0.
    /// </summary>
    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// Gap between two adjacent lines. It applies only when <see cref="IsWrap" /> is <c>true</c> and the content
    /// needs more than one line; nothing is added before the first line or after the last one.
    /// The default is 0.
    /// </summary>
    public double LineSpacing
    {
        get => GetValue(LineSpacingProperty);
        set => SetValue(LineSpacingProperty, value);
    }

    /// <summary>
    /// Axis along which the items are placed one after another. Lines wrap perpendicular to it: into rows for
    /// <c>Horizontal</c>, into columns for <c>Vertical</c>. The default is <c>Horizontal</c>.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Placement of the items across their line when they differ in cross-axis size: at the start of the line,
    /// centered in it, at its end, or stretched to fill it. The default is <see cref="SpaceItemsAlignment.Start" />.
    /// </summary>
    public SpaceItemsAlignment ItemsAlignment
    {
        get => GetValue(ItemsAlignmentProperty);
        set => SetValue(ItemsAlignmentProperty, value);
    }

    /// <summary>
    /// Fixed width of every item, whatever the orientation. Each child is measured with this width and is
    /// arranged in a slot of this width. <see cref="double.NaN" /> lets each child keep the width it asked for.
    /// The default is <see cref="double.NaN" />.
    /// </summary>
    public double ItemWidth
    {
        get => GetValue(ItemWidthProperty);
        set => SetValue(ItemWidthProperty, value);
    }

    /// <summary>
    /// Fixed height of every item, whatever the orientation. Each child is measured with this height and is
    /// arranged in a slot of this height. <see cref="double.NaN" /> lets each child keep the height it asked
    /// for. The default is <see cref="double.NaN" />.
    /// </summary>
    public double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    /// <summary>
    /// Whether items that do not fit into the main-axis length start a new line. When <c>false</c> all items stay
    /// on one line and the exceeding part overflows.
    /// </summary>
    public bool IsWrap
    {
        get => GetValue(IsWrapProperty);
        set => SetValue(IsWrapProperty, value);
    }

    /// <summary>
    /// How the remaining main-axis space of every line is distributed.
    /// </summary>
    public SpaceJustify Justify
    {
        get => GetValue(JustifyProperty);
        set => SetValue(JustifyProperty, value);
    }

    /// <summary>
    /// The items in layout and navigation order. Collection changes update the child trees, including
    /// range moves and clearing the list. Invisible children take no space.
    /// </summary>
    [Content]
    public AvaloniaList<Control> Children { get; } = new();

    /// <summary>
    /// Whether the items are only visual children of this control. When <c>true</c>, a change of
    /// <see cref="Children" /> is mirrored to the visual children only and the logical children are left alone,
    /// so that another control can own the items logically. The default is <c>false</c>.
    /// </summary>
    public bool IsItemsHost { get; internal set; }

    #endregion

    private EventHandler<ChildIndexChangedEventArgs>? _childIndexChanged;
    private Dictionary<Control, IDisposable>? _separatorClips;

    static AbstractSpace()
    {
        AffectsMeasure<AbstractSpace>(ItemSpacingProperty,
            LineSpacingProperty,
            OrientationProperty,
            ItemWidthProperty,
            ItemHeightProperty,
            IsWrapProperty);
        AffectsArrange<AbstractSpace>(ItemsAlignmentProperty, JustifyProperty);
    }

    protected AbstractSpace()
    {
        Children.CollectionChanged += (sender, change) =>
        {
            try
            {
                HandleChildrenChanged(sender, change);
            }
            finally
            {
                // AvaloniaList has already committed the change when a projection reports an error.
                InvalidateMeasure();
                _childIndexChanged?.Invoke(this, ChildIndexChangedEventArgs.ChildIndexesReset);
            }
        };
    }

    /// <summary>
    /// Mirrors changes of the business children into the layout trees. Derived controls can project
    /// additional visuals. The collection listener publishes the index change after projection completes.
    /// </summary>
    protected virtual void HandleChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                for (var i = 0; i < e.NewItems!.Count; i++)
                {
                    InsertLayoutChild(e.NewStartingIndex + i, (Control)e.NewItems[i]!);
                }
                break;
            case NotifyCollectionChangedAction.Move:
                MoveLayoutRange(e.OldStartingIndex, e.OldItems!.Count, e.NewStartingIndex);
                break;
            case NotifyCollectionChangedAction.Remove:
                RemoveLayoutRange(e.OldStartingIndex, e.OldItems!.Count);
                break;
            case NotifyCollectionChangedAction.Replace:
                for (var i = 0; i < e.NewItems!.Count; i++)
                {
                    ReplaceLayoutChild(e.NewStartingIndex + i, (Control)e.NewItems[i]!);
                }
                break;
            case NotifyCollectionChangedAction.Reset:
                RemoveLayoutRange(0, VisualChildren.Count);
                for (var i = 0; i < Children.Count; i++)
                {
                    InsertLayoutChild(i, Children[i]);
                }
                break;
        }
    }

    private protected void InsertLayoutChild(int index, Control child)
    {
        if (!IsItemsHost)
        {
            LogicalChildren.Insert(index, child);
        }
        VisualChildren.Insert(index, child);
    }

    private protected void ReplaceLayoutChild(int index, Control child)
    {
        RestoreSeparatorClip((Control)VisualChildren[index]);
        if (!IsItemsHost)
        {
            LogicalChildren[index] = child;
        }
        VisualChildren[index] = child;
    }

    private protected void RemoveLayoutRange(int index, int count)
    {
        if (_separatorClips is { Count: > 0 })
        {
            for (var i = index; i < index + count; i++)
            {
                RestoreSeparatorClip((Control)VisualChildren[i]);
            }
        }
        if (!IsItemsHost)
        {
            LogicalChildren.RemoveRange(index, count);
        }
        VisualChildren.RemoveRange(index, count);
    }

    private protected void MoveLayoutRange(int from, int count, int to)
    {
        if (!IsItemsHost)
        {
            LogicalChildren.MoveRange(from, count, to);
        }
        VisualChildren.MoveRange(from, count, to);
    }

    /// <summary>
    /// Whether the layout tree alternates between business items and separators, starting and ending
    /// with an item. Each separator participates only if the following item fits on the current line.
    /// </summary>
    private protected virtual bool HasSeparators => false;

    /// <summary>
    /// Space reserved around the lines (for example padding and border of the owner); measured size includes it and
    /// children are arranged inside it.
    /// </summary>
    private protected virtual Thickness GetLayoutInset()
    {
        return default;
    }

    /// <summary>
    /// Measures the children line by line and returns the size of the resulting lines. Invisible children are
    /// skipped.
    /// </summary>
    /// <param name="constraint">
    /// The available size. The layout inset returned by <see cref="GetLayoutInset" /> is deducted from it
    /// before the lines are broken.
    /// </param>
    /// <returns>
    /// The size of all lines, inflated by the layout inset. It is the natural size of the content and is not
    /// expanded to the available size; it exceeds <paramref name="constraint" /> when <see cref="IsWrap" /> is
    /// <c>false</c> and the items do not fit, or when a single item is longer than a line.
    /// </returns>
    protected override Size MeasureOverride(Size constraint) => LayoutLines(constraint, arrange: false);

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        LayoutLines(finalSize, arrange: true);
        return finalSize;
    }

    #region 实现 IChildIndexProvider 接口

    event EventHandler<ChildIndexChangedEventArgs>? IChildIndexProvider.ChildIndexChanged
    {
        add
        {
            if (_childIndexChanged is null)
            {
                Children.PropertyChanged += HandleChildrenPropertyChanged;
            }
            _childIndexChanged += value;
        }

        remove
        {
            _childIndexChanged -= value;
            if (_childIndexChanged is null)
            {
                Children.PropertyChanged -= HandleChildrenPropertyChanged;
            }
        }
    }

    int IChildIndexProvider.GetChildIndex(ILogical child)
    {
        return child is Control control ? Children.IndexOf(control) : -1;
    }

    bool IChildIndexProvider.TryGetTotalCount(out int count)
    {
        count = Children.Count;
        return true;
    }

    #endregion

    #region 实现 INavigableContainer 接口

    IInputElement? INavigableContainer.GetControl(NavigationDirection direction, IInputElement? from, bool wrap) =>
        GetNavigationTarget(Children, Children.Count, Orientation, direction, from, wrap);

    #endregion

    #region 内部协作 API

    internal static Control? GetNavigationTarget(AvaloniaList<Control> children, int count, Orientation orientation,
                                                NavigationDirection direction, IInputElement? from, bool wrap)
    {
        if (count == 0)
        {
            return null;
        }
        var horizontal = orientation == Orientation.Horizontal;
        var current = from is Control child ? children.IndexOf(child) : -1;
        switch (direction)
        {
            case NavigationDirection.First:
                return children[0];
            case NavigationDirection.Last:
                return children[count - 1];
            case NavigationDirection.Next:
            case NavigationDirection.Right when horizontal:
            case NavigationDirection.Down when !horizontal:
                return current + 1 < count ? children[current + 1] : wrap ? children[0] : null;
            case NavigationDirection.Previous:
            case NavigationDirection.Left when horizontal:
            case NavigationDirection.Up when !horizontal:
                return current > 0 ? children[current - 1] : wrap ? children[count - 1] : null;
            default:
                return null;
        }
    }

    #endregion

    private Size LayoutLines(Size availableSize, bool arrange)
    {
        var horizontal = Orientation == Orientation.Horizontal;
        var inset = GetLayoutInset();
        var inner = availableSize.Deflate(inset);
        var limit = horizontal ? inner.Width : inner.Height;
        var width = ItemWidth;
        var height = ItemHeight;
        var fixedWidth = !double.IsNaN(width);
        var fixedHeight = !double.IsNaN(height);
        var constraint = new Size(fixedWidth ? width : inner.Width, fixedHeight ? height : inner.Height);
        var gap = ItemSpacing;
        var lineGap = LineSpacing;
        var wrap = IsWrap;
        var justify = Justify;
        var alignment = ItemsAlignment;
        var children = VisualChildren;
        var stride = HasSeparators ? 2 : 1;
        var start = 0;
        var count = 0;
        double lineU = 0, lineV = 0, maxU = 0, offsetV = 0;

        for (var i = 0; i < children.Count; i += stride)
        {
            var child = (Control)children[i];
            var separator = stride == 2 && i > 0 ? (Control)children[i - 1] : null;
            if (!arrange)
            {
                separator?.Measure(constraint);
                child.Measure(constraint);
            }
            if (!child.IsVisible)
            {
                if (arrange && separator is not null)
                {
                    OmitSeparator(separator);
                }
                continue;
            }

            // A gap belongs to the following visible item. Break before the whole pair and drop
            // the gap at the line boundary, keeping both measure and arrange on the same rule.
            var slot = GetSlot(child);
            var split = separator is { IsVisible: true } ? GetSlot(separator) : default;
            var between = separator is { IsVisible: true } ? split.U + 2 * gap : gap;
            if (wrap && count > 0 && MathUtils.GreaterThan(lineU + between + slot.U, limit))
            {
                FinishLine(i - stride + 1);
                offsetV += lineV + lineGap;
                count = 0;
                lineU = lineV = 0;
            }
            if (count == 0)
            {
                start = i;
                if (arrange && separator is not null)
                {
                    OmitSeparator(separator);
                }
            }
            else
            {
                lineU += between;
                if (separator is { IsVisible: true })
                {
                    lineV = Math.Max(lineV, split.V);
                    count++;
                }
            }
            lineU += slot.U;
            lineV = Math.Max(lineV, slot.V);
            count++;
        }
        if (count > 0)
        {
            FinishLine(children.Count);
            offsetV += lineV;
        }
        return (horizontal ? new Size(maxU, offsetV) : new Size(offsetV, maxU)).Inflate(inset);

        (double U, double V) GetSlot(Control child)
        {
            var w = fixedWidth ? width : child.DesiredSize.Width;
            var h = fixedHeight ? height : child.DesiredSize.Height;
            return horizontal ? (w, h) : (h, w);
        }

        void FinishLine(int end)
        {
            maxU = Math.Max(maxU, lineU);
            if (!arrange)
            {
                return;
            }

            var remaining = Math.Max(0, limit - lineU);
            var (u, extraGap) = justify switch
            {
                SpaceJustify.End => (remaining, 0d),
                SpaceJustify.Center => (remaining / 2, 0d),
                SpaceJustify.Between when count > 1 => (0d, remaining / (count - 1)),
                SpaceJustify.Around => (remaining / (2 * count), remaining / count),
                SpaceJustify.Evenly => (remaining / (count + 1), remaining / (count + 1)),
                _ => (0d, 0d)
            };
            for (var i = start; i < end; i++)
            {
                var child = (Control)children[i];
                if (!child.IsVisible)
                {
                    continue;
                }
                if (stride == 2 && (i & 1) != 0)
                {
                    if (!children[i + 1].IsVisible)
                    {
                        continue;
                    }
                    RestoreSeparatorClip(child);
                }
                var slot = GetSlot(child);
                var v = offsetV + (alignment switch
                {
                    SpaceItemsAlignment.Start or SpaceItemsAlignment.Stretch => 0,
                    SpaceItemsAlignment.Center => (lineV - slot.V) / 2,
                    SpaceItemsAlignment.End => lineV - slot.V,
                    _ => throw new ArgumentOutOfRangeException(nameof(ItemsAlignment))
                });
                var extent = alignment == SpaceItemsAlignment.Stretch ? lineV : slot.V;
                child.Arrange(horizontal
                    ? new Rect(inset.Left + u, inset.Top + v, slot.U, extent)
                    : new Rect(inset.Left + v, inset.Top + u, extent, slot.U));
                u += slot.U + gap + extraGap;
            }
        }
    }

    private void OmitSeparator(Control separator)
    {
        // IsVisible=false discards DesiredSize. Keep the separator measurable for the next line
        // break and clip even a fixed-size template root that cannot shrink to an empty slot.
        if (separator.IsVisible)
        {
            _separatorClips ??= new(ReferenceEqualityComparer.Instance);
            if (!_separatorClips.ContainsKey(separator))
            {
                _separatorClips.Add(separator,
                    separator.SetValue(ClipProperty, new RectangleGeometry(), BindingPriority.Animation)!);
            }
            separator.Arrange(default);
        }
    }

    private void RestoreSeparatorClip(Control child)
    {
        if (_separatorClips is not null && _separatorClips.Remove(child, out var clip))
        {
            clip.Dispose();
        }
    }

    private void HandleChildrenPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Children.Count) || e.PropertyName is null)
        {
            _childIndexChanged?.Invoke(this, ChildIndexChangedEventArgs.TotalCountChanged);
        }
    }
}

using System.Collections.Specialized;
using System.ComponentModel;
using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Metadata;
using CompactSpaceSize = Avalonia.Controls.GridLength;
using CompactSpaceUnitType = Avalonia.Controls.GridUnitType;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Position of an item in a <see cref="CompactSpace" />. The control passes it to
/// <see cref="ICompactSpaceAware.NotifyPositionChange" /> so that the item can drop the corners that touch a
/// neighbour. An item of a group with several items receives <see cref="First" />, <see cref="Middle" /> or
/// <see cref="Last" />, and a <see cref="CompactSpaceFiller" /> is not counted. The only item of a group
/// receives <see cref="First" /> and <see cref="Last" /> together and keeps all of its corners.
/// AtomUI.Desktop.Controls.ColorPicker keeps the value in a styled property of the color picker.
/// </summary>
[Flags]
internal enum SpaceItemPosition
{
    First  = 0x01,
    Middle = 0x02,
    Last   = 0x04,
}

/// <summary>
/// Lays its <see cref="Children" /> out as one joined row or column without gaps between the items. Each item
/// is told whether it is the first, a middle or the last item and what the orientation is, so that it can
/// drop the corners that touch a neighbour. The length an item takes comes from the
/// <c>CompactSpace.ItemSize</c> attached property.
/// </summary>
public class CompactSpace : TemplatedControl,
                            ICustomizableSizeTypeAware,
                            IChildIndexProvider,
                            INavigableContainer
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<CompactSpace, Orientation>(nameof(Orientation), defaultValue: Orientation.Horizontal);
    
    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<CompactSpace>();
    
    /// <summary>
    /// The attached property for the width of an item in a horizontal <see cref="CompactSpace" /> and for its
    /// height in a vertical one. Set it on an item of <see cref="Children" />. A pixel size fixes the length, a
    /// star size such as <c>2*</c> gives a weighted share of the remaining length, and
    /// <see cref="CompactSpaceSize.Auto" /> sizes the item to its content, which is also the default. The value
    /// is read from the items of <see cref="Children" /> only and is not inherited.
    /// </summary>
    public static readonly AttachedProperty<CompactSpaceSize> ItemSizeProperty =
        AvaloniaProperty.RegisterAttached<CompactSpace, Control, CompactSpaceSize>(
            "ItemSize",
            defaultValue: CompactSpaceSize.Auto);
    
    /// <summary>
    /// Direction in which the items are lined up: <c>Horizontal</c> puts them in one row, <c>Vertical</c> in one
    /// column. The default is <c>Horizontal</c>.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Size preset projected at template priority onto size-aware children for the lifetime of their
    /// slots. A local size on a child takes precedence.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }
    
    /// <summary>
    /// The items in layout order. Hidden items take no space and do not join adjacent borders. It is the XAML content property. Regular items implement
    /// <c>ICompactSpaceAware</c> to receive their position and orientation.
    /// Use at most one <see cref="CompactSpaceFiller" /> and put it last.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Thrown when an item is neither a filler nor a compact-aware control.
    /// </exception>
    /// <exception cref="InvalidSpaceFillerUsageException">
    /// Thrown when the layout is realized with more than one filler or with a filler before the last slot.
    /// </exception>
    [Content]
    public AvaloniaList<Control> Children { get; } = new();
    
    #endregion

    #region 内部协作 API

    internal static bool HasPositionFlag(SpaceItemPosition position, SpaceItemPosition flag)
    {
        return (position & flag) == flag;
    }

    internal static bool IsPartialPosition(SpaceItemPosition position)
    {
        return !HasPositionFlag(position, SpaceItemPosition.First) ||
               !HasPositionFlag(position, SpaceItemPosition.Last);
    }

    internal static CornerRadius CalculateEffectiveCornerRadius(CornerRadius cornerRadius,
                                                                bool isUsedInCompactSpace,
                                                                SpaceItemPosition? compactSpaceItemPosition,
                                                                Orientation compactSpaceOrientation)
    {
        var topLeft     = cornerRadius.TopLeft;
        var topRight    = cornerRadius.TopRight;
        var bottomRight = cornerRadius.BottomRight;
        var bottomLeft  = cornerRadius.BottomLeft;
        if (isUsedInCompactSpace &&
            compactSpaceItemPosition.HasValue)
        {
            var position  = compactSpaceItemPosition.Value;
            var isFirst   = HasPositionFlag(position, SpaceItemPosition.First);
            var isMiddle  = HasPositionFlag(position, SpaceItemPosition.Middle);
            var isLast    = HasPositionFlag(position, SpaceItemPosition.Last);
            var isPartial = !isFirst || !isLast;
            if (isPartial && isFirst)
            {
                if (compactSpaceOrientation == Orientation.Horizontal)
                {
                    topRight    = 0;
                    bottomRight = 0;
                }
                else
                {
                    bottomLeft  = 0;
                    bottomRight = 0;
                }
            }
            else if (isPartial && isMiddle)
            {
                topRight    = 0;
                topLeft     = 0;
                bottomLeft  = 0;
                bottomRight = 0;
            }
            else if (isPartial && isLast)
            {
                if (compactSpaceOrientation == Orientation.Horizontal)
                {
                    topLeft    = 0;
                    bottomLeft = 0;
                }
                else
                {
                    topLeft  = 0;
                    topRight = 0;
                }
            }
        }
        return new CornerRadius(topLeft, topRight, bottomRight, bottomLeft);
    }

    #endregion

    private EventHandler<ChildIndexChangedEventArgs>? _childIndexChanged;
    private Grid? _contentLayout;

    static CompactSpace()
    {
        TemplatedParentProperty.Changed.AddClassHandler<CompactSpace>((space, args) => space.HandleTemplatedParentChanged());
    }
    
    public CompactSpace()
    {
        Children.Validate = EnsureCompactSpaceItem;
        Children.CollectionChanged += HandleChildrenChanged;
    }
    
    /// <summary>
    /// Sets the <see cref="ItemSizeProperty" /> attached value of an element.
    /// </summary>
    /// <param name="element">
    /// The element to set the size on.
    /// </param>
    /// <param name="size">
    /// The size: sized to the content, a fixed number of pixels, or a weighted share of the remaining length.
    /// </param>
    public static void SetItemSize(Control element, CompactSpaceSize size)
    {
        element.SetValue(ItemSizeProperty, size);
    }

    /// <summary>
    /// Reads the <see cref="ItemSizeProperty" /> attached value of an element.
    /// </summary>
    /// <param name="element">
    /// The element to read from.
    /// </param>
    /// <returns>
    /// The size set on the element, or <see cref="CompactSpaceSize.Auto" /> when none is set.
    /// </returns>
    public static CompactSpaceSize GetItemSize(Control element)
    {
        return element.GetValue(ItemSizeProperty);
    }
    
    /// <summary>
    /// Updates the realized slots in collection order. Fillers occupy their own slot and regular
    /// children keep their wrapper when moved.
    /// </summary>
    protected virtual void HandleChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_contentLayout is { } grid)
        {
            var slots = grid.Children;
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    for (var i = 0; i < e.NewItems!.Count; i++)
                    {
                        slots.Insert(e.NewStartingIndex + i, CreateSlot((Control)e.NewItems[i]!));
                    }
                    break;
                case NotifyCollectionChangedAction.Move:
                    slots.MoveRange(e.OldStartingIndex, e.OldItems!.Count, e.NewStartingIndex);
                    break;
                case NotifyCollectionChangedAction.Remove:
                    for (var i = 0; i < e.OldItems!.Count; i++)
                    {
                        ReleaseSlot(slots[e.OldStartingIndex + i]);
                    }
                    slots.RemoveRange(e.OldStartingIndex, e.OldItems.Count);
                    break;
                case NotifyCollectionChangedAction.Replace:
                    for (var i = 0; i < e.NewItems!.Count; i++)
                    {
                        var index = e.NewStartingIndex + i;
                        ReleaseSlot(slots[index]);
                        slots[index] = CreateSlot((Control)e.NewItems[i]!);
                    }
                    break;
                case NotifyCollectionChangedAction.Reset:
                    ClearSlots(grid);
                    foreach (var child in Children)
                    {
                        slots.Add(CreateSlot(child));
                    }
                    break;
            }
            var firstChanged = e.Action switch
            {
                NotifyCollectionChangedAction.Remove => e.OldStartingIndex,
                NotifyCollectionChangedAction.Move => Math.Min(e.OldStartingIndex, e.NewStartingIndex),
                NotifyCollectionChangedAction.Reset => 0,
                _ => e.NewStartingIndex
            };
            ConfigureSizeDefinitions(grid, firstChanged);
        }
        _childIndexChanged?.Invoke(this, ChildIndexChangedEventArgs.ChildIndexesReset);
        InvalidateMeasure();
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (_contentLayout is { } previous)
        {
            _contentLayout = null;
            ClearSlots(previous);
        }
        base.OnTemplateChanged(change);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        AttachContentLayout(e.NameScope.Get<Grid>("PART_ContentLayout"));
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        if (_contentLayout is null && Template is not null)
        {
            // Restoring the same template before layout lets Avalonia reuse its visual tree without
            // raising TemplateApplied. Reconnect that live part after its previous slots were retired.
            var grid = this.GetTemplateDescendants().OfType<Grid>().FirstOrDefault(part => part.Name == "PART_ContentLayout");
            if (grid is not null)
            {
                AttachContentLayout(grid);
            }
        }
        return base.MeasureOverride(availableSize);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OrientationProperty && _contentLayout is { } grid)
        {
            if (Orientation == Orientation.Horizontal)
            {
                grid.RowDefinitions.Clear();
            }
            else
            {
                grid.ColumnDefinitions.Clear();
            }
            ConfigureSizeDefinitions(grid);
        }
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

    IInputElement? INavigableContainer.GetControl(NavigationDirection direction, IInputElement? from, bool wrap)
    {
        var count = Children.Count;
        if (count > 0 && Children[count - 1] is CompactSpaceFiller)
        {
            count--;
        }
        return AbstractSpace.GetNavigationTarget(Children, count, Orientation, direction, from, wrap);
    }

    #endregion

    private static void EnsureCompactSpaceItem(Control item)
    {
        if (item is not (ICompactSpaceAware or CompactSpaceFiller))
        {
            throw new ArgumentException($"CompactSpace requires a {nameof(CompactSpaceFiller)} or a child implementing {nameof(ICompactSpaceAware)}.", nameof(item));
        }
    }

    private Control CreateSlot(Control target)
    {
        target.SetTemplatedParent(TemplatedParent);
        target.PropertyChanged += HandleChildPropertyChanged;
        if (target is CompactSpaceFiller)
        {
            return target;
        }

        var slot = new CompactSpaceItem();
        slot.AttachChild(this, target);
        slot.UpdateZIndex();
        return slot;
    }

    private void ReleaseSlot(Control slot)
    {
        if (slot is CompactSpaceItem { Child: { } target } wrapper)
        {
            target.PropertyChanged -= HandleChildPropertyChanged;
            target.SetTemplatedParent(null);
            wrapper.ReleaseChild();
        }
        else
        {
            slot.PropertyChanged -= HandleChildPropertyChanged;
            slot.ClearValue(Grid.RowProperty);
            slot.ClearValue(Grid.ColumnProperty);
            slot.SetTemplatedParent(null);
        }
    }

    private void HandleChildPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is not Control target || _contentLayout is not { } grid)
        {
            return;
        }
        if (target is Button && e.Property == Button.EffectiveBorderThicknessProperty)
        {
            // The overlap belongs to the wrapper. A stroke change can leave the button's desired size unchanged.
            (target.Parent as CompactSpaceItem)?.InvalidateMeasure();
            return;
        }
        if (e.Property == IsKeyboardFocusWithinProperty || e.Property == IsPointerOverProperty ||
            (target is Button && e.Property == Button.EffectiveVariantProperty))
        {
            (target.Parent as CompactSpaceItem)?.UpdateZIndex();
            return;
        }
        if (e.Property != ItemSizeProperty && e.Property != IsVisibleProperty)
        {
            return;
        }

        var slot = target is CompactSpaceFiller ? target : target.Parent as CompactSpaceItem;
        if (slot is null || !ReferenceEquals(slot.Parent, grid))
        {
            return;
        }
        var index = Orientation == Orientation.Horizontal ? Grid.GetColumn(slot) : Grid.GetRow(slot);
        if (e.Property == IsVisibleProperty)
        {
            ConfigureSizeDefinitions(grid, index);
        }
        else if (target.IsVisible)
        {
            SetDefinition(grid, index, GetItemSize(target));
        }
    }

    private void AttachContentLayout(Grid grid)
    {
        _contentLayout = grid;
        foreach (var child in Children)
        {
            grid.Children.Add(CreateSlot(child));
        }
        ConfigureSizeDefinitions(grid);
    }

    private void ClearSlots(Grid grid)
    {
        foreach (var slot in grid.Children)
        {
            ReleaseSlot(slot);
        }
        grid.Children.Clear();
        if (Orientation == Orientation.Horizontal)
        {
            grid.ColumnDefinitions.Clear();
        }
        else
        {
            grid.RowDefinitions.Clear();
        }
    }

    private void ConfigureSizeDefinitions(Grid grid, int firstChanged = 0)
    {
        var slots = grid.Children;
        var count = slots.Count;
        var horizontal = Orientation == Orientation.Horizontal;
        if (horizontal && grid.ColumnDefinitions.Count > count)
        {
            grid.ColumnDefinitions.RemoveRange(count, grid.ColumnDefinitions.Count - count);
        }
        else if (!horizontal && grid.RowDefinitions.Count > count)
        {
            grid.RowDefinitions.RemoveRange(count, grid.RowDefinitions.Count - count);
        }

        // A change can also turn the preceding visible item into or out of the last item.
        var start = firstChanged;
        while (start > 0)
        {
            start--;
            if (Children[start].IsVisible)
            {
                break;
            }
        }
        var last = count - 1;
        while (last >= 0 && (slots[last] is CompactSpaceFiller || !Children[last].IsVisible))
        {
            last--;
        }

        var visibleIndex = start > 0 && slots[start] is CompactSpaceItem preceding ? preceding.VisibleIndex : 0;
        for (var i = start; i < count; i++)
        {
            var slot = slots[i];
            if (slot is CompactSpaceFiller && i != count - 1)
            {
                throw new InvalidSpaceFillerUsageException("Use at most one CompactSpaceFiller, as the last child.");
            }
            var row = horizontal ? 0 : i;
            var column = horizontal ? i : 0;
            if (Grid.GetRow(slot) != row)
            {
                Grid.SetRow(slot, row);
            }
            if (Grid.GetColumn(slot) != column)
            {
                Grid.SetColumn(slot, column);
            }

            var child = Children[i];
            var size = child.IsVisible ? GetItemSize(child) : new CompactSpaceSize(0, CompactSpaceUnitType.Pixel);
            SetDefinition(grid, i, size);
            if (slot is CompactSpaceItem wrapper)
            {
                if (wrapper.IsVisible != child.IsVisible)
                {
                    wrapper.IsVisible = child.IsVisible;
                }
                if (!child.IsVisible)
                {
                    wrapper.Configure(visibleIndex, null, Orientation);
                    continue;
                }
                var position = (visibleIndex == 0, i == last) switch
                {
                    (true, true) => SpaceItemPosition.First | SpaceItemPosition.Last,
                    (true, false) => SpaceItemPosition.First,
                    (false, true) => SpaceItemPosition.Last,
                    _ => SpaceItemPosition.Middle
                };
                wrapper.Configure(visibleIndex++, position, Orientation);
            }
        }
    }

    private void SetDefinition(Grid grid, int index, CompactSpaceSize length)
    {
        if (Orientation == Orientation.Horizontal)
        {
            if (index == grid.ColumnDefinitions.Count)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition(length));
            }
            else if (grid.ColumnDefinitions[index].Width != length)
            {
                grid.ColumnDefinitions[index].Width = length;
            }
        }
        else if (index == grid.RowDefinitions.Count)
        {
            grid.RowDefinitions.Add(new RowDefinition(length));
        }
        else
        {
            grid.RowDefinitions[index].Height = length;
        }
    }

    private void HandleChildrenPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Children.Count) || e.PropertyName is null)
        {
            _childIndexChanged?.Invoke(this, ChildIndexChangedEventArgs.TotalCountChanged);
        }
    }
    
    private void HandleTemplatedParentChanged()
    {
        if (_contentLayout is { } grid)
        {
            foreach (var slot in grid.Children)
            {
                var child = slot is CompactSpaceItem wrapper ? wrapper.Child : slot;
                child?.SetTemplatedParent(TemplatedParent);
            }
        }
    }
}

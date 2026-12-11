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
    /// The items this control lays out, in layout order. It is the XAML content property. Regular items implement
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

    internal const int ACTIVE_ZINDEX = 1000;
    internal const int NORMAL_ZINDEX = 0;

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
            ConfigureSizeDefinitions(grid);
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
        target.PropertyChanged += CompactSpaceItemChildPropertyChanged;
        if (target is CompactSpaceFiller)
        {
            return target;
        }

        var slot = new CompactSpaceItem();
        slot.AttachChild(this, target);
        var aware = (ICompactSpaceAware)target;
        if (!aware.IgnoreZIndexChange())
        {
            target.GotFocus += HandleGotFocus;
            target.PointerEntered += HandlePointerEntered;
            target.PointerExited += HandlePointerExited;
        }
        if (aware.IsAlwaysActiveZIndex())
        {
            slot.ZIndex = ACTIVE_ZINDEX;
        }
        return slot;
    }

    private void ReleaseSlot(Control slot)
    {
        if (slot is CompactSpaceItem { Child: { } target } wrapper)
        {
            target.GotFocus -= HandleGotFocus;
            target.PointerEntered -= HandlePointerEntered;
            target.PointerExited -= HandlePointerExited;
            target.PropertyChanged -= CompactSpaceItemChildPropertyChanged;
            target.SetTemplatedParent(null);
            wrapper.ReleaseChild();
        }
        else
        {
            slot.PropertyChanged -= CompactSpaceItemChildPropertyChanged;
            slot.ClearValue(Grid.RowProperty);
            slot.ClearValue(Grid.ColumnProperty);
            slot.SetTemplatedParent(null);
        }
    }

    private void CompactSpaceItemChildPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != ItemSizeProperty || sender is not Control target || _contentLayout is not { } grid)
        {
            return;
        }
        Control slot = FindCompactSpaceItem(target) is { } wrapper ? wrapper : target;
        var index = grid.Children.IndexOf(slot);
        if (index >= 0)
        {
            ConfigureSlot(grid, slot, index, RealItemCount(grid));
        }
    }

    #region 孩子的 ZIndex 处理方法

    private void HandleGotFocus(object? sender, FocusChangedEventArgs e)
    {
        if (sender is Control currentControl && _contentLayout != null)
        {
            foreach (var child in _contentLayout.Children)
            {
                if (child is CompactSpaceItem compactSpaceItem && compactSpaceItem.Child is ICompactSpaceAware compactSpaceAware)
                {
                    if (compactSpaceItem.Child == currentControl)
                    {
                        compactSpaceItem.ZIndex = ACTIVE_ZINDEX;
                    }
                    else if (!compactSpaceAware.IsAlwaysActiveZIndex())
                    {
                        compactSpaceItem.ZIndex = NORMAL_ZINDEX;
                    }
                }
            }
        }
    }

    private void HandlePointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is Control currentControl && _contentLayout != null)
        {
            foreach (var child in _contentLayout.Children)
            {
                if (child is CompactSpaceItem compactSpaceItem && compactSpaceItem.Child is ICompactSpaceAware compactSpaceAware)
                {
                    if (compactSpaceItem.Child == currentControl)
                    {
                        compactSpaceItem.ZIndex = ACTIVE_ZINDEX;
                    }
                    else if (!IsEffectiveFocused(compactSpaceItem) && !compactSpaceAware.IsAlwaysActiveZIndex())
                    {
                        compactSpaceItem.ZIndex = NORMAL_ZINDEX;
                    }
                }
            }
        }
    }

    private void HandlePointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is not Control target)
        {
            return;
        }

        var compactSpaceItem = FindCompactSpaceItem(target);
        if (compactSpaceItem?.Child is ICompactSpaceAware compactSpaceAware)
        {
            if (!IsEffectiveFocused(compactSpaceItem) && !compactSpaceAware.IsAlwaysActiveZIndex())
            {
                compactSpaceItem.ZIndex = NORMAL_ZINDEX;
            }
        }
    }

    private bool IsEffectiveFocused(CompactSpaceItem control)
    {
        if (control.Child == null)
        {
            return false;
        }
        var target = control.Child;
        return target.Classes.Contains(StdPseudoClass.FocusWithIn) || target.IsFocused;
    }

    private CompactSpaceItem? FindCompactSpaceItem(Control target)
    {
        return target.Parent is CompactSpaceItem wrapper && ReferenceEquals(wrapper.Parent, _contentLayout)
            ? wrapper : null;
    }

    #endregion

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

    private static int RealItemCount(Grid grid)
    {
        var count = grid.Children.Count;
        return count > 0 && grid.Children[count - 1] is CompactSpaceFiller ? count - 1 : count;
    }

    private void ConfigureSizeDefinitions(Grid grid)
    {
        var slots = grid.Children;
        var count = slots.Count;
        var itemCount = RealItemCount(grid);
        var horizontal = Orientation == Orientation.Horizontal;
        if (horizontal && grid.ColumnDefinitions.Count > count)
        {
            grid.ColumnDefinitions.RemoveRange(count, grid.ColumnDefinitions.Count - count);
        }
        else if (!horizontal && grid.RowDefinitions.Count > count)
        {
            grid.RowDefinitions.RemoveRange(count, grid.RowDefinitions.Count - count);
        }
        for (var i = 0; i < count; i++)
        {
            var slot = slots[i];
            if (slot is CompactSpaceFiller && i != count - 1)
            {
                throw new InvalidSpaceFillerUsageException("Use at most one CompactSpaceFiller, as the last child.");
            }
            ConfigureSlot(grid, slot, i, itemCount);
        }
    }

    private void ConfigureSlot(Grid grid, Control slot, int index, int itemCount)
    {
        var horizontal = Orientation == Orientation.Horizontal;
        var row = horizontal ? 0 : index;
        var column = horizontal ? index : 0;
        if (Grid.GetRow(slot) != row)
        {
            Grid.SetRow(slot, row);
        }
        if (Grid.GetColumn(slot) != column)
        {
            Grid.SetColumn(slot, column);
        }

        var size = GetItemSize(slot is CompactSpaceItem { Child: { } child } ? child : slot);
        SetDefinition(grid, index, size);
        if (slot is CompactSpaceItem wrapper)
        {
            var position = itemCount == 1 ? SpaceItemPosition.First | SpaceItemPosition.Last :
                index == 0 ? SpaceItemPosition.First : index == itemCount - 1 ? SpaceItemPosition.Last : SpaceItemPosition.Middle;
            wrapper.Configure(index, position, Orientation, size);
        }
    }

    private void SetDefinition(Grid grid, int index, CompactSpaceSize size)
    {
        var length = size.IsAuto ? GridLength.Auto : new GridLength(size.Value, size.IsStar ? GridUnitType.Star : GridUnitType.Pixel);
        if (Orientation == Orientation.Horizontal)
        {
            if (index == grid.ColumnDefinitions.Count)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition(length));
            }
            else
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

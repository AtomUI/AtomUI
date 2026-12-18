using System.Collections;
using System.Collections.Specialized;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Displays label and content pairs in a grid whose column count follows the media breakpoint, below an optional
/// bar with a title and an extra area.
/// Displays local <see cref="DescriptionItem" /> entries or an external sequence of entries and data objects.
/// Use <see cref="LabelBinding" /> and <see cref="ContentBinding" /> to map data objects to cells.
/// </summary>
public partial class Descriptions : TemplatedControl, ISizeTypeAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsBordered" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsBorderedProperty =
        AvaloniaProperty.Register<Descriptions, bool>(nameof(IsBordered));

    /// <summary>
    /// Identifies the <see cref="IsShowColon" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowColonProperty =
        AvaloniaProperty.Register<Descriptions, bool>(nameof(IsShowColon), true);

    /// <summary>
    /// Identifies the <see cref="ColumnInfo" /> property.
    /// </summary>
    public static readonly StyledProperty<ResponsiveInt?> ColumnInfoProperty =
        AvaloniaProperty.Register<Descriptions, ResponsiveInt?>(nameof(ColumnInfo));

    /// <summary>
    /// Identifies the <see cref="Extra" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ExtraProperty =
        AvaloniaProperty.Register<Descriptions, object?>(nameof(Extra));

    /// <summary>
    /// Identifies the <see cref="ExtraTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ExtraTemplateProperty =
        AvaloniaProperty.Register<Descriptions, IDataTemplate?>(nameof(ExtraTemplate));

    /// <summary>
    /// Identifies the <see cref="Layout" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> LayoutProperty =
        AvaloniaProperty.Register<Descriptions, Orientation>(nameof(Layout));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<SizeType> SizeTypeProperty =
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<Descriptions>();

    /// <summary>
    /// Identifies the <see cref="Header" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<Descriptions, object?>(nameof(Header));

    /// <summary>
    /// Identifies the <see cref="HeaderTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTemplateProperty =
        AvaloniaProperty.Register<Descriptions, IDataTemplate?>(nameof(HeaderTemplate));

    /// <summary>
    /// Identifies the <see cref="ItemsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<Descriptions, IEnumerable?>(nameof(ItemsSource));

    /// <summary>
    /// Identifies the <see cref="LabelBinding" /> property.
    /// </summary>
    public static readonly StyledProperty<BindingBase?> LabelBindingProperty =
        AvaloniaProperty.Register<Descriptions, BindingBase?>(nameof(LabelBinding));

    /// <summary>
    /// Identifies the <see cref="ContentBinding" /> property.
    /// </summary>
    public static readonly StyledProperty<BindingBase?> ContentBindingProperty =
        AvaloniaProperty.Register<Descriptions, BindingBase?>(nameof(ContentBinding));

    /// <summary>
    /// Gets or sets whether the items are drawn as bordered cells inside a bordered item area.
    /// </summary>
    /// <remarks>
    /// In the horizontal layout each item becomes a label cell followed by a content cell, as in a table, and
    /// <see cref="ColumnInfo" /> still counts items per row. In the vertical layout each item becomes a box with a
    /// divider between its label and its content. Without borders, a gap that depends on <see cref="SizeType" />
    /// separates the item rows.
    /// </remarks>
    public bool IsBordered
    {
        get => GetValue(IsBorderedProperty);
        set => SetValue(IsBorderedProperty, value);
    }

    /// <summary>
    /// Gets or sets whether a colon is shown after the label of each item. The default is <see langword="true" />.
    /// </summary>
    /// <remarks>
    /// Bordered layouts do not display colons.
    /// </remarks>
    public bool IsShowColon
    {
        get => GetValue(IsShowColonProperty);
        set => SetValue(IsShowColonProperty, value);
    }

    /// <summary>
    /// Gets or sets how many items a row holds, as one number or as a number per media breakpoint.
    /// </summary>
    /// <remarks>
    /// The breakpoint is taken from the closest surrounding element that provides one; without any, <c>xxl</c> is used.
    /// A breakpoint takes the value of the nearest configured breakpoint at or below it, and otherwise the default:
    /// 1 on <c>xs</c>, 2 on <c>sm</c>, 4 on <c>xxxl</c> and 3 on the others. <see langword="null" />, the default,
    /// uses these values for every breakpoint. Values below one count as one.
    /// </remarks>
    public ResponsiveInt? ColumnInfo
    {
        get => GetValue(ColumnInfoProperty);
        set => SetValue(ColumnInfoProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown at the right end of the bar above the items, next to the <see cref="Header" />.
    /// </summary>
    /// <remarks>
    /// That bar is shown only while this property or <see cref="Header" /> is not <see langword="null" />.
    /// </remarks>
    [DependsOn(nameof(ExtraTemplate))]
    public object? Extra
    {
        get => GetValue(ExtraProperty);
        set => SetValue(ExtraProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that presents <see cref="Extra" />.
    /// </summary>
    /// <remarks>
    /// When it is <see langword="null" />, the data templates of the control are used, and content without a matching
    /// template is shown as text.
    /// </remarks>
    public IDataTemplate? ExtraTemplate
    {
        get => GetValue(ExtraTemplateProperty);
        set => SetValue(ExtraTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets whether each item places its label to the left of its content or above it.
    /// </summary>
    /// <remarks>
    /// With <see cref="IsBordered" /> set, the horizontal layout turns the items into table cells instead. A change
    /// rebuilds the visuals of the items once the control is attached to the visual tree.
    /// </remarks>
    public Orientation Layout
    {
        get => GetValue(LayoutProperty);
        set => SetValue(LayoutProperty, value);
    }

    /// <summary>
    /// Gets or sets the size that this control passes to the visual of every item.
    /// The default is <c>SizeType.Large</c>.
    /// </summary>
    /// <remarks>
    /// The size selects the padding of bordered items and cells, and the gap between the rows of items without a
    /// border.
    /// </remarks>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the title shown at the left of the bar above the items.
    /// </summary>
    /// <remarks>
    /// That bar is shown only while this property or <see cref="Extra" /> is not <see langword="null" />.
    /// </remarks>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that presents <see cref="Header" />.
    /// </summary>
    /// <remarks>
    /// When it is <see langword="null" />, the data templates of the control are used, and content without a matching
    /// template is shown as text.
    /// </remarks>
    public IDataTemplate? HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the entries to display in place of the local <see cref="Items" /> collection.
    /// </summary>
    /// <remarks>
    /// A non-null source takes precedence even when empty. Clearing it restores the local entries.
    /// Sources implementing <see cref="INotifyCollectionChanged" /> update the view as they change.
    /// Other sources are read when the view is populated. Replace the source to refresh its entries.
    /// </remarks>
    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the string label binding evaluated on each data object in <see cref="ItemsSource" />.
    /// Required for entries other than <see cref="DescriptionItem" />, which always provide their own label.
    /// </summary>
    [AssignBinding]
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public BindingBase? LabelBinding
    {
        get => GetValue(LabelBindingProperty);
        set => SetValue(LabelBindingProperty, value);
    }

    /// <summary>
    /// Gets or sets the content binding evaluated on each data object in <see cref="ItemsSource" />.
    /// Required for entries other than <see cref="DescriptionItem" />, which always provide their own content.
    /// </summary>
    [AssignBinding]
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public BindingBase? ContentBinding
    {
        get => GetValue(ContentBindingProperty);
        set => SetValue(ContentBindingProperty, value);
    }

    /// <summary>
    /// Gets or sets the local XAML content collection. Assigning <see langword="null" /> creates an empty collection.
    /// </summary>
    /// <remarks>
    /// Changes to this collection are displayed only while <see cref="ItemsSource" /> is null.
    /// The last entry and any entry with <see cref="DescriptionItem.IsFilled" /> set fill the rest of their row.
    /// </remarks>
    [Content]
    public DescriptionItems Items
    {
        get => _items;
        set
        {
            if (ReferenceEquals(_items, value))
            {
                return;
            }

            _items = value ?? new DescriptionItems();
            if (ItemsSource is null)
            {
                ResetItems();
            }
        }
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<Descriptions, bool> IsHeaderLayoutVisibleProperty =
        AvaloniaProperty.RegisterDirect<Descriptions, bool>(nameof(IsHeaderLayoutVisible),
            o => o.IsHeaderLayoutVisible,
            (o, v) => o.IsHeaderLayoutVisible = v);

    private bool _isHeaderLayoutVisible;

    internal bool IsHeaderLayoutVisible
    {
        get => _isHeaderLayoutVisible;
        set => SetAndRaise(IsHeaderLayoutVisibleProperty, ref _isHeaderLayoutVisible, value);
    }

    #endregion

    private DescriptionItems _items = new();
    private Grid? _gridLayout;
    private IMediaBreakAwareControl? _mediaOwner;
    private INotifyCollectionChanged? _observedSource;
    private List<DescriptionItem>? _projectedEntries;
    private Dictionary<object, ProjectedDescriptionItem>? _projections;
    private IReadOnlyList<DescriptionItem> _entries = Array.Empty<DescriptionItem>();
    private readonly Dictionary<DescriptionItem, DescriptionItemAttachment> _itemAttachments = new(ReferenceEqualityComparer.Instance);

    static Descriptions()
    {
        SizeTypeProperty.OverrideDefaultValue<Descriptions>(SizeType.Large);
    }

    /// <summary>
    /// Follows the nearest media host and populates an already applied template from the current source.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _mediaOwner = MediaQueryHost.FindOwner(this);
        if (_mediaOwner is not null)
        {
            _mediaOwner.MediaBreakPointChanged += HandleMediaBreakChanged;
        }

        ResetItems();
    }

    /// <summary>
    /// Releases generated content, source subscriptions and the media host before leaving the visual tree.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_mediaOwner is not null)
        {
            _mediaOwner.MediaBreakPointChanged -= HandleMediaBreakChanged;
            _mediaOwner = null;
        }

        ReleaseItems();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (_gridLayout is not null)
        {
            ReleaseItems();
            _gridLayout = null;
        }
        base.OnTemplateChanged(change);
    }

    /// <summary>
    /// Populates the new grid when attached.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _gridLayout = e.NameScope.Find<Grid>("PART_GridLayout");
        PopulateItems();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        // Restoring the same template before layout can reuse its tree without raising TemplateApplied.
        if (_gridLayout is null && Template is not null)
        {
            _gridLayout = this.GetTemplateDescendants().OfType<Grid>().FirstOrDefault(grid => grid.Name == "PART_GridLayout");
            PopulateItems();
        }
        return base.MeasureOverride(availableSize);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == HeaderProperty || change.Property == ExtraProperty)
        {
            IsHeaderLayoutVisible = Header is not null || Extra is not null;
        }
        else if (change.Property == ItemsSourceProperty ||
                 (ItemsSource is not null && (change.Property == LabelBindingProperty || change.Property == ContentBindingProperty)))
        {
            ResetItems();
        }
        else if (_gridLayout is not null && this.IsAttachedToVisualTree())
        {
            if (change.Property == LayoutProperty ||
                (change.Property == IsBorderedProperty && Layout == Orientation.Horizontal))
            {
                ClearCells();
                InsertCells(0, _entries.Count);
                LayoutCells();
            }
            else if (change.Property == ColumnInfoProperty)
            {
                LayoutCells();
            }
        }
    }

    /// <summary>
    /// Updates the cells and resource hosts when the active collection changes while the grid is attached.
    /// </summary>
    /// <remarks>
    /// Overrides must call the base implementation to keep entries and generated cells in the same order.
    /// </remarks>
    protected virtual void HandleCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_gridLayout is null || !ReferenceEquals(sender, _observedSource))
        {
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Reset ||
            (e.NewItems is not null && e.NewStartingIndex < 0) ||
            (e.OldItems is not null && e.OldStartingIndex < 0))
        {
            ResetItems();
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Move)
        {
            var stride = CellsPerEntry;
            var count = e.OldItems!.Count;
            var target = e.NewStartingIndex;
            // AvaloniaList.MoveRange reports the last destination slot for a forward move.
            if (target > e.OldStartingIndex && _observedSource is IAvaloniaReadOnlyList<object>)
            {
                target -= count - 1;
            }
            if (_projectedEntries is { } entries)
            {
                var moved = entries.GetRange(e.OldStartingIndex, count);
                entries.RemoveRange(e.OldStartingIndex, count);
                entries.InsertRange(target, moved);
            }
            var cellTarget = target * stride + (target > e.OldStartingIndex ? count * stride - 1 : 0);
            _gridLayout.Children.MoveRange(e.OldStartingIndex * stride, count * stride, cellTarget);
        }
        else
        {
            if (e.OldItems is { } removed)
            {
                RemoveCells(e.OldStartingIndex, removed.Count);
                for (var i = 0; i < removed.Count; i++)
                {
                    var item = _projectedEntries is { } entries
                        ? entries[e.OldStartingIndex + i]
                        : (DescriptionItem)removed[i]!;
                    DetachItem(item);
                }
                _projectedEntries?.RemoveRange(e.OldStartingIndex, removed.Count);
            }

            if (e.NewItems is { } added)
            {
                for (var i = 0; i < added.Count; i++)
                {
                    var index = e.NewStartingIndex + i;
                    var item = GetEntry(added[i], index);
                    _projectedEntries?.Insert(index, item);
                    AttachItem(item);
                }
                InsertCells(e.NewStartingIndex, added.Count);
            }
        }

        LayoutCells();
    }

    private void ResetItems()
    {
        ReleaseItems();
        PopulateItems();
    }

    private void PopulateItems()
    {
        if (_gridLayout is null || !this.IsAttachedToVisualTree())
        {
            return;
        }

        var source = ItemsSource ?? Items;
        try
        {
            if (source is IReadOnlyList<DescriptionItem> native && source is INotifyCollectionChanged)
            {
                _entries = native;
                for (var i = 0; i < native.Count; i++)
                {
                    AttachItem(native[i]);
                }
            }
            else
            {
                _projectedEntries = new List<DescriptionItem>();
                _entries = _projectedEntries;
                foreach (var value in source)
                {
                    var item = GetEntry(value, _projectedEntries.Count);
                    _projectedEntries.Add(item);
                    AttachItem(item);
                }
            }
            _observedSource = source as INotifyCollectionChanged;
            if (_observedSource is not null)
            {
                _observedSource.CollectionChanged += HandleCollectionChanged;
            }
            InsertCells(0, _entries.Count);
            LayoutCells();
        }
        catch
        {
            ReleaseItems();
            throw;
        }
    }

    private DescriptionItem GetEntry(object? value, int index)
    {
        if (value is DescriptionItem native)
        {
            return native;
        }
        if (value is null)
        {
            throw new InvalidOperationException($"Descriptions.ItemsSource[{index}] is null. Supply an item or a data object.");
        }
        if (LabelBinding is not { } label || ContentBinding is not { } content)
        {
            var missing = LabelBinding is null
                ? ContentBinding is null ? "LabelBinding and ContentBinding" : nameof(LabelBinding)
                : nameof(ContentBinding);
            throw new InvalidOperationException($"Descriptions.ItemsSource[{index}] requires {missing}.");
        }
        _projections ??= new Dictionary<object, ProjectedDescriptionItem>(ReferenceEqualityComparer.Instance);
        if (!_projections.TryGetValue(value, out var entry))
        {
            entry = new ProjectedDescriptionItem(value, label, content);
            _projections.Add(value, entry);
        }
        return entry;
    }

    private void ReleaseItems()
    {
        if (_observedSource is not null)
        {
            _observedSource.CollectionChanged -= HandleCollectionChanged;
            _observedSource = null;
        }

        ClearCells();
        foreach (var (item, attachment) in _itemAttachments)
        {
            item.PropertyChanged -= HandleDescriptionItemPropertyChanged;
            attachment.Dispose();
        }
        _itemAttachments.Clear();
        if (_projections is not null)
        {
            foreach (var entry in _projections.Values)
            {
                entry.Dispose();
            }
            _projections = null;
        }
        _projectedEntries = null;
        _entries = Array.Empty<DescriptionItem>();
    }

    private void AttachItem(DescriptionItem item)
    {
        if (_itemAttachments.TryGetValue(item, out var attachment))
        {
            attachment.ReferenceCount++;
            return;
        }

        _itemAttachments.Add(item, new DescriptionItemAttachment(item.AttachResourceHost(this)));
        item.PropertyChanged += HandleDescriptionItemPropertyChanged;
    }

    private void DetachItem(DescriptionItem item)
    {
        var attachment = _itemAttachments[item];
        if (--attachment.ReferenceCount == 0)
        {
            item.PropertyChanged -= HandleDescriptionItemPropertyChanged;
            _itemAttachments.Remove(item);
            attachment.Dispose();
            if (item is ProjectedDescriptionItem entry)
            {
                _projections!.Remove(entry.Source);
                entry.Dispose();
            }
        }
    }

    private void HandleDescriptionItemPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is not DescriptionItem item || _gridLayout is null)
        {
            return;
        }

        if (e.Property == DescriptionItem.SpanProperty || e.Property == DescriptionItem.IsFilledProperty)
        {
            LayoutCells();
        }
        else if (e.Property == DescriptionItem.LabelProperty || e.Property == DescriptionItem.ContentProperty)
        {
            var stride = CellsPerEntry;
            for (var i = 0; i < _entries.Count; i++)
            {
                if (!ReferenceEquals(_entries[i], item))
                {
                    continue;
                }

                var index = i * stride;
                if (e.Property == DescriptionItem.ContentProperty)
                {
                    ((DescriptionCell)_gridLayout.Children[index + stride - 1]).Content = item.Content;
                }
                else if (_gridLayout.Children[index] is DescriptionDefaultItem cell)
                {
                    cell.Header = item.Label;
                }
                else
                {
                    ((DescriptionBorderedItemLabel)_gridLayout.Children[index]).Content = item.Label;
                }
            }
        }
    }

    private void HandleMediaBreakChanged(object? sender, MediaBreakPointChangedEventArgs args)
    {
        LayoutCells();
    }

    private int CellsPerEntry => Layout == Orientation.Horizontal && IsBordered ? 2 : 1;

    private void InsertCells(int start, int count)
    {
        var children = _gridLayout!.Children;
        var stride   = CellsPerEntry;
        var index    = start * stride;
        for (var i = start; i < start + count; i++)
        {
            var item = _entries[i];
            if (stride == 2)
            {
                children.Insert(index++, new DescriptionBorderedItemLabel { Content = item.Label });
                children.Insert(index++, new DescriptionBorderedItemContent { Content = item.Content });
            }
            else
            {
                children.Insert(index++, new DescriptionDefaultItem
                {
                    Layout  = Layout,
                    Header  = item.Label,
                    Content = item.Content
                });
            }
        }
    }

    private void RemoveCells(int start, int count)
    {
        var children = _gridLayout!.Children;
        var stride   = CellsPerEntry;
        var first    = start * stride;
        var length   = count * stride;
        for (var i = first; i < first + length; i++)
        {
            ReleaseViewContent(children[i]);
        }
        children.RemoveRange(first, length);
    }

    private void ClearCells()
    {
        if (_gridLayout is not { } grid)
        {
            return;
        }

        foreach (var child in grid.Children)
        {
            ReleaseViewContent(child);
        }
        grid.Children.Clear();
    }

    private static void ReleaseViewContent(Control child)
    {
        if (child is not ContentControl { Content: Control content } cell)
        {
            return;
        }

        var presenter = content.GetVisualParent() as ContentPresenter;
        cell.Content = null;

        // A detached presenter leaves its previous child parented until the next template pass.
        if (presenter is not null && ReferenceEquals(presenter.Child, content) && cell.IsVisualAncestorOf(presenter))
        {
            presenter.SetCurrentValue(ContentPresenter.ContentProperty, null);
            presenter.UpdateChild();
        }
    }

    private void LayoutCells()
    {
        if (_gridLayout is not { } grid)
        {
            return;
        }

        var breakpoint = _mediaOwner?.MediaBreakPoint ?? MediaBreakPoint.ExtraExtraLarge;
        var fallback   = GetDefaultColumnsForMediaBreak(breakpoint);
        var columns    = Math.Max(1, ColumnInfo?.Resolve(breakpoint, fallback) ?? fallback);
        var stride     = CellsPerEntry;
        var row        = 0;
        var column     = 0;
        for (var i = 0; i < _entries.Count; i++)
        {
            var item      = _entries[i];
            var remaining = columns - column;
            var span      = item.IsFilled || i == _entries.Count - 1
                ? remaining
                : Math.Clamp(item.Span.Resolve(breakpoint, 1), 1, remaining);

            // A horizontal bordered label takes the first physical column of its logical span.
            var index          = i * stride;
            var physicalColumn = column * stride;
            if (stride == 2)
            {
                PlaceCell(grid.Children[index++], row, physicalColumn++, 1);
            }

            var content = (DescriptionCell)grid.Children[index];
            PlaceCell(content, row, physicalColumn, (column + span) * stride - physicalColumn);
            column += span;
            content.IsLastColumn = column == columns;
            if (column == columns)
            {
                column = 0;
                row++;
            }
        }

        for (var i = 0; i < grid.Children.Count; i++)
        {
            var cell = (DescriptionCell)grid.Children[i];
            cell.IsLastRow = Grid.GetRow(cell) == row - 1;
        }

        ResizeGrid(grid, columns * stride, row);
    }

    private static void PlaceCell(Control cell, int row, int column, int span)
    {
        if (Grid.GetRow(cell) != row)
        {
            Grid.SetRow(cell, row);
        }
        if (Grid.GetColumn(cell) != column)
        {
            Grid.SetColumn(cell, column);
        }
        if (Grid.GetColumnSpan(cell) != span)
        {
            Grid.SetColumnSpan(cell, span);
        }
    }

    private static void ResizeGrid(Grid grid, int columns, int rows)
    {
        var widths  = grid.ColumnDefinitions;
        var heights = grid.RowDefinitions;
        while (widths.Count < columns)
        {
            widths.Add(new ColumnDefinition(GridLength.Star));
        }
        while (widths.Count > columns)
        {
            widths.RemoveAt(widths.Count - 1);
        }
        while (heights.Count < rows)
        {
            heights.Add(new RowDefinition(GridLength.Auto));
        }
        while (heights.Count > rows)
        {
            heights.RemoveAt(heights.Count - 1);
        }
    }

    private static int GetDefaultColumnsForMediaBreak(MediaBreakPoint breakPoint)
    {
        return breakPoint switch
        {
            MediaBreakPoint.ExtraSmall => 1,
            MediaBreakPoint.Small => 2,
            MediaBreakPoint.ExtraExtraExtraLarge => 4,
            _ => 3
        };
    }

    private sealed class DescriptionItemAttachment : IDisposable
    {
        private readonly IDisposable _resourceHostAttachment;

        public int ReferenceCount { get; set; } = 1;

        public DescriptionItemAttachment(IDisposable resourceHostAttachment)
        {
            _resourceHostAttachment = resourceHostAttachment;
        }

        public void Dispose()
        {
            _resourceHostAttachment.Dispose();
        }
    }
}

using System.Collections.Specialized;
using AtomUI.Controls.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

public partial class ListView
{
    /// <summary>
    /// Identifies the <see cref="IsGroupHeaderSticky" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsGroupHeaderStickyProperty =
        AvaloniaProperty.Register<ListView, bool>(nameof(IsGroupHeaderSticky));

    /// <summary>
    /// Gets or sets whether the current group heading stays visible at the top of the viewport.
    /// </summary>
    public bool IsGroupHeaderSticky
    {
        get => GetValue(IsGroupHeaderStickyProperty);
        set => SetValue(IsGroupHeaderStickyProperty, value);
    }

    private ScrollViewer? _groupScroll;
    private Border? _stickyHost;
    private List<int>? _headingIndexes;
    private (Vector Offset, Size Extent, Size Viewport, double Height)? _stickyLayout;

    /// <summary>
    /// Brings the first visible group with the specified key to the top of the current page,
    /// subject to the scroll range. Returns false when the key or the viewport is unavailable.
    /// </summary>
    public bool ScrollToGroup(object key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return ScrollToGroupCore(key, null, out _);
    }

    private bool ScrollToGroupCore(object key, ListGroupPath? path, out GroupHeaderItem? header)
    {
        header = null;
        if (!IsGroupEnabled || _groupScroll is not { } scroll || !this.IsAttachedToVisualTree())
        {
            return false;
        }

        foreach (var index in GetHeadingIndexes())
        {
            if (ItemsView[index] is GroupListItemData data &&
                (path is null ? Equals(data.GroupKey, key) : path.Equals(data.Path)))
            {
                ScrollIntoView(index);
                scroll.UpdateLayout();
                header = ContainerFromIndex(index) as GroupHeaderItem;
                if (header?.TranslatePoint(default, scroll) is not { } position)
                {
                    return false;
                }
                scroll.Offset = scroll.Offset.WithY(scroll.Offset.Y + position.Y);
                return true;
            }
        }
        return false;
    }

    private protected List<int> GetHeadingIndexes()
    {
        if (_headingIndexes is not null)
        {
            return _headingIndexes;
        }

        List<int> indexes = [];
        for (var i = 0; i < ItemsView.Count; i++)
        {
            if (ItemsView[i] is GroupListItemData { IsGroupItem: true })
            {
                indexes.Add(i);
            }
        }
        if (IsGroupHeaderSticky)
        {
            _headingIndexes = indexes;
        }
        return indexes;
    }

    private void ConfigureStickyHeader(bool detach = false)
    {
        LayoutUpdated -= HandleStickyLayout;
        ItemsView.CollectionChanged -= HandleGroupRowsChanged;
        _stickyLayout = null;
        _headingIndexes = null;
        ClearStickyHeader();
        if (!detach && IsGroupHeaderSticky && IsGroupEnabled && this.IsAttachedToVisualTree() && _stickyHost is not null)
        {
            ItemsView.CollectionChanged += HandleGroupRowsChanged;
            LayoutUpdated += HandleStickyLayout;
            InvalidateArrange();
        }
    }

    private void HandleGroupRowsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _stickyLayout = null;
        _headingIndexes = null;
        ClearStickyHeader();
    }

    private void ClearStickyHeader()
    {
        if (_stickyHost is { Child: GroupHeaderItem header } host)
        {
            host.IsVisible = false;
            header.Content = null;
            header.DataContext = null;
        }
    }

    internal void NotifyStickyRowBoundsChanged()
    {
        _stickyLayout = null;
    }

    private void HandleStickyLayout(object? sender, EventArgs e)
    {
        if (_groupScroll is not { } scroll ||
            _stickyHost is not { Child: GroupHeaderItem header, RenderTransform: TranslateTransform shift } host)
        {
            return;
        }

        // LayoutUpdated also runs for changes elsewhere in the window. Row movement and recycling
        // invalidate this snapshot even when the total extent and viewport stay the same.
        var layout = (scroll.Offset, scroll.Extent, scroll.Viewport, host.Bounds.Height);
        if (_stickyLayout == layout)
        {
            return;
        }
        _stickyLayout = layout;

        var first = int.MaxValue;
        var next = double.PositiveInfinity;
        foreach (var row in GetRealizedContainers())
        {
            if (row.TranslatePoint(default, scroll) is not { } position || position.Y + row.Bounds.Height <= 0)
            {
                continue;
            }
            if (position.Y < 0 || (position.Y == 0 && row is not GroupHeaderItem))
            {
                first = IndexFromContainer(row);
            }
            else if (row is GroupHeaderItem)
            {
                next = Math.Min(next, position.Y);
            }
        }

        if (first < 0 || first >= ItemsView.Count)
        {
            ClearStickyHeader();
            return;
        }

        var headings = GetHeadingIndexes();
        var slot = headings.BinarySearch(first);
        if (slot < 0)
        {
            slot = ~slot - 1;
        }
        if (slot < 0 || ItemsView[headings[slot]] is not GroupListItemData item)
        {
            ClearStickyHeader();
            return;
        }

        // A recycled row has no stable template source. Resolve the copy from the visible projection.
        if (!ReferenceEquals(header.Content, item))
        {
            header.DataContext = item;
            header.Content = item;
            PrepareGroupHeader(header, item);
        }
        host.IsVisible = true;
        shift.Y = Math.Min(0, next - host.Bounds.Height);
    }

    private void RevealFocusedRow(Control row)
    {
        if (IsGroupHeaderSticky && _stickyHost is { IsVisible: true } host &&
            _groupScroll is { } scroll && row is not GroupHeaderItem &&
            row.TranslatePoint(default, scroll) is { } position && position.Y < host.Bounds.Height)
        {
            scroll.Offset = scroll.Offset.WithY(Math.Max(0, scroll.Offset.Y + position.Y - host.Bounds.Height));
        }
    }
}

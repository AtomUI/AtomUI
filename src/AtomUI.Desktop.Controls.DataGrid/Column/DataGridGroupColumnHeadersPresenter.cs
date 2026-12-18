using System.Collections.Specialized;
using System.Diagnostics;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The panel that lays out the header row of a <see cref="DataGrid" /> with grouped columns: the header of
/// each group above the header cells of the columns and groups it contains.
/// </summary>
public class DataGridGroupColumnHeadersPresenter : Panel, IChildIndexProvider
{
    private EventHandler<ChildIndexChangedEventArgs>? _childIndexChanged;
    private Control? _dragIndicator;
    private Control? _dropLocationIndicator;
    private RectangleGeometry? _dragIndicatorClipGeometry;
    private RectangleGeometry? _dropLocationIndicatorClipGeometry;

    internal DataGrid? OwningGrid { get; set; }

    event EventHandler<ChildIndexChangedEventArgs>? IChildIndexProvider.ChildIndexChanged
    {
        add => _childIndexChanged += value;
        remove => _childIndexChanged -= value;
    }

    /// <summary>
    /// Tracks which column is currently being dragged.
    /// </summary>
    internal DataGridColumn? DragColumn { get; set; }

    /// <summary>
    /// The current drag indicator control.  This value is null if no column is being dragged.
    /// </summary>
    internal Control? DragIndicator
    {
        get => _dragIndicator;
        set
        {
            if (value != _dragIndicator)
            {
                if (_dragIndicator != null)
                {
                    ClearColumnReorderingClip(_dragIndicator);
                    if (Children.Contains(_dragIndicator))
                    {
                        Children.Remove(_dragIndicator);
                    }
                }

                _dragIndicator = value;
                if (_dragIndicator != null)
                {
                    Children.Add(_dragIndicator);
                }
            }
        }
    }

    /// <summary>
    /// The distance, in pixels, that the DragIndicator should be positioned away from the corresponding DragColumn.
    /// </summary>
    internal Double DragIndicatorOffset { get; set; }

    internal double DropLocationIndicatorOffset { get; set; }

    /// <summary>
    /// The drop location indicator control.  This value is null if no column is being dragged.
    /// </summary>
    internal Control? DropLocationIndicator
    {
        get => _dropLocationIndicator;
        set
        {
            if (value != _dropLocationIndicator)
            {
                if (_dropLocationIndicator != null)
                {
                    ClearColumnReorderingClip(_dropLocationIndicator);
                    if (Children.Contains(_dropLocationIndicator))
                    {
                        Children.Remove(_dropLocationIndicator);
                    }
                }

                _dropLocationIndicator = value;
                if (_dropLocationIndicator != null)
                {
                    Children.Add(_dropLocationIndicator);
                }
            }
        }
    }

    int IChildIndexProvider.GetChildIndex(ILogical child)
    {
        return child is DataGridHeaderViewItem headerViewItem
            ? GetHeaderViewItemIndex(headerViewItem)
            : -1;
    }

    bool IChildIndexProvider.TryGetTotalCount(out int count)
    {
        count = 0;
        foreach (var child in Children)
        {
            if (child is DataGridHeaderViewItem)
            {
                count++;
            }
        }

        return true;
    }

    private int GetHeaderViewItemIndex(DataGridHeaderViewItem headerViewItem)
    {
        var index = 0;
        foreach (var child in Children)
        {
            if (child is not DataGridHeaderViewItem currentHeaderViewItem)
            {
                continue;
            }

            if (ReferenceEquals(currentHeaderViewItem, headerViewItem))
            {
                return index;
            }

            index++;
        }

        return -1;
    }

    /// <summary>
    /// Calls the base implementation, then invalidates the cached child indexes so that the headers are
    /// reported again through <see cref="IChildIndexProvider" />.
    /// </summary>
    protected override void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        base.ChildrenChanged(sender, e);

        InvalidateChildIndex();
    }

    internal void InvalidateChildIndex()
    {
        _childIndexChanged?.Invoke(this, ChildIndexChangedEventArgs.ChildIndexesReset);
    }

    private double _columnHeight;

    /// <summary>
    /// Measures the group headers and the header cells of the displayed columns. When the data source is
    /// empty, the star columns are resolved against the available width first.
    /// </summary>
    /// <param name="availableSize">
    /// The size that the parent can give to this panel.
    /// </param>
    /// <returns>
    /// The width of the visible columns and the total height of the headers, or <see langword="default" />
    /// when the column headers are hidden.
    /// </returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (OwningGrid == null)
        {
            return base.MeasureOverride(availableSize);
        }

        if (!OwningGrid.IsColumnHeadersVisible)
        {
            return default;
        }

        if (OwningGrid.IsEmptyDataSource)
        {
            OwningGrid.ResolveStarColumnWidths(availableSize.Width);
        }

        _columnHeight = OwningGrid.ColumnHeaderHeight;
        bool          autoSizeHeight;
        if (double.IsNaN(_columnHeight))
        {
            // No explicit height values were set so we can autosize
            _columnHeight  = 0;
            autoSizeHeight = true;
        }
        else
        {
            autoSizeHeight = false;
        }

        double totalDisplayWidth = 0;
        var    columns           = OwningGrid.ColumnsInternal;
        columns.EnsureVisibleEdgedColumnsWidth();

        DataGridColumn? lastVisibleColumn = columns.LastVisibleColumn;
        int displayedColumnCount = columns.GetDisplayedColumnCount();
        for (int displayIndex = 0; displayIndex < displayedColumnCount; displayIndex++)
        {
            DataGridColumn column = columns.GetDisplayedColumnAtDisplayIndex(displayIndex);
            if (!column.IsVisible)
            {
                continue;
            }

            // Measure each column header
            bool                    autoGrowWidth  = column.Width.IsAuto || column.Width.IsSizeToHeader;
            DataGridHeaderViewItem? headerViewItem = null;
            if (column is IDataGridColumnGroupItemInternal groupItem)
            {
                headerViewItem = groupItem.GroupHeaderViewItem;
            }

            Debug.Assert(headerViewItem != null);
            DataGridColumnHeader columnHeader = column.HeaderCell;
            if (column != lastVisibleColumn)
            {
                columnHeader.UpdateSeparatorVisibility(lastVisibleColumn);
            }

            // If we're not using star sizing or the current column can't be resized,
            // then just set the display width according to the column's desired width
            if (!OwningGrid.UsesStarSizing || (!column.ActualCanUserResize && !column.Width.IsStar))
            {
                // In the edge-case where we're given infinite width and we have star columns, the 
                // star columns grow to their predefined limit of 10,000 (or their MaxWidth)
                double newDisplayWidth = column.Width.IsStar
                    ? Math.Min(column.ActualMaxWidth, DataGrid.MaximumStarColumnWidth)
                    : Math.Max(column.ActualMinWidth, Math.Min(column.ActualMaxWidth, column.Width.DesiredValue));
                column.SetWidthDisplayValue(newDisplayWidth);
            }

            // If we're auto-growing the column based on the header content, we want to measure it at its maximum value
            if (autoGrowWidth)
            {
                headerViewItem.Measure(new Size(column.ActualMaxWidth, double.PositiveInfinity));
                OwningGrid.AutoSizeColumn(column, headerViewItem.DesiredSize.Width);
                column.ComputeLayoutRoundedWidth(totalDisplayWidth);
            }
            else if (!OwningGrid.UsesStarSizing)
            {
                column.ComputeLayoutRoundedWidth(totalDisplayWidth);
                headerViewItem.Measure(new Size(column.LayoutRoundedWidth, double.PositiveInfinity));
            }

            // We need to track the largest height in order to auto-size
            if (autoSizeHeight)
            {
                _columnHeight = Math.Max(_columnHeight, headerViewItem.DesiredSize.Height);
            }

            totalDisplayWidth += column.ActualWidth;
        }

        // If we're using star sizing (and we're not waiting for an auto-column to finish growing)
        // then we will resize all the columns to fit the available space.
        if (OwningGrid.UsesStarSizing && !OwningGrid.AutoSizingColumns)
        {
            // Since we didn't know the final widths of the columns until we resized,
            // we waited until now to measure each header
            double leftEdge = 0;
            for (int displayIndex = 0; displayIndex < displayedColumnCount; displayIndex++)
            {
                DataGridColumn column = columns.GetDisplayedColumnAtDisplayIndex(displayIndex);
                if (!column.IsVisible)
                {
                    continue;
                }

                column.ComputeLayoutRoundedWidth(leftEdge);
                column.HeaderCell.Measure(new Size(column.LayoutRoundedWidth, double.PositiveInfinity));
                if (autoSizeHeight)
                {
                    _columnHeight = Math.Max(_columnHeight, column.HeaderCell.DesiredSize.Height);
                }

                leftEdge += column.ActualWidth;
            }
        }

        // Add the filler column if it's not represented.  We won't know whether we need it or not until Arrange
        DataGridFillerColumn? fillerColumn = OwningGrid.ColumnsInternal.FillerColumn;
        Debug.Assert(fillerColumn != null);
        if (!fillerColumn.IsRepresented)
        {
            Debug.Assert(!Children.Contains(fillerColumn.HeaderCell));
            fillerColumn.HeaderCell.IsSeparatorsVisible = false;
            Children.Insert(OwningGrid.ColumnsInternal.Count, fillerColumn.HeaderCell);
            fillerColumn.IsRepresented = true;
            // Optimize for the case where we don't need the filler cell 
            fillerColumn.HeaderCell.IsVisible = false;
        }

        fillerColumn.HeaderCell.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        if (DragIndicator != null)
        {
            DragIndicator.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        }

        if (DropLocationIndicator != null)
        {
            DropLocationIndicator.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        }

        columns.EnsureVisibleEdgedColumnsWidth();
        
        double totalHeight = 0.0;
        // Compute the height recursively for the column groups.
        var columnGroups = OwningGrid.ColumnGroups;
        for (var i = 0; i < columnGroups.Count; i++)
        {
            IDataGridColumnGroupItem item = columnGroups[i];
            totalHeight = Math.Max(totalHeight, MeasureGroupRecursive(item).Height);
        }
        
        return new Size(columns.VisibleEdgedColumnsWidth, totalHeight);
    }

    private Size MeasureGroupRecursive(IDataGridColumnGroupItem item)
    {
        if (item is not IDataGridColumnGroupItemInternal { GroupHeaderViewItem: { } header } groupItem)
        {
            return default;
        }
        if (item is DataGridColumn leaf)
        {
            header.SetCurrentValue(IsVisibleProperty, leaf.IsVisible);
            return leaf.IsVisible ? new Size(leaf.ActualWidth, _columnHeight) : default;
        }

        var height = 0.0;
        var width = 0.0;
        foreach (var child in groupItem.GroupChildren)
        {
            var size = MeasureGroupRecursive(child);
            height = Math.Max(height, size.Height);
            width += size.Width;
        }

        // The visible portion may shrink during scrolling. A minimum width here would let the
        // group header extend over the next group even when arranged to the correct span.
        header.Measure(new Size(width, double.PositiveInfinity));
        return new Size(width, height + header.DesiredSize.Height);
    }

    private readonly List<double> _leafOffsets = new();
    private readonly Dictionary<IDataGridColumnGroupItem, GroupHeaderSpan> _groupSpans = new();

    // A group has one header even when an explicit freeze splits its children across the viewport.
    // Use its widest contiguous visible span so the label never covers another group's columns.
    private struct GroupHeaderSpan
    {
        private double _runLeft;
        private double _runRight;
        public double Left { get; private set; }
        public double Width { get; private set; }

        public void Include(double left, double right)
        {
            if (!MathUtils.AreClose(left, _runRight))
            {
                _runLeft = left;
            }
            _runRight = right;
            if (right - _runLeft > Width)
            {
                Left = _runLeft;
                Width = right - _runLeft;
            }
        }
    }


    // A frozen leaf can move past an entire sibling group. Compute its position in the same
    // display order as the cells, independently of the traversal of the group hierarchy.
    private double ComputeLeafOffsets(DataGrid grid)
    {
        var columns = grid.ColumnsInternal;
        _leafOffsets.Clear();
        _groupSpans.Clear();
        _frozenLeftEdge = columns.GetVisibleLeftFrozenEdgedColumnsWidth();
        _rightFrozenStart = DesiredSize.Width - columns.GetVisibleRightFrozenEdgedColumnsWidth();
        var left = 0.0;
        var right = _rightFrozenStart;
        var scrolling = -grid.HorizontalOffset;
        for (var index = 0; index < columns.GetDisplayedColumnCount(); index++)
        {
            var column = columns.GetDisplayedColumnAtDisplayIndex(index);
            if (!column.IsVisible)
            {
                _leafOffsets.Add(0);
                continue;
            }

            double offset;
            if (column.IsLeftFrozenInLayout)
            {
                offset = left;
                left += column.ActualWidth;
            }
            else if (column.IsRightFrozenInLayout)
            {
                offset = right;
                right += column.ActualWidth;
            }
            else
            {
                offset = scrolling;
            }
            _leafOffsets.Add(offset);
            var start = column.IsFrozen ? offset : Math.Max(offset, _frozenLeftEdge);
            var end = offset + column.ActualWidth;
            if (!column.IsFrozen)
            {
                end = Math.Min(end, _rightFrozenStart);
            }
            if (end > start)
            {
                var parent = ((IDataGridColumnGroupItem)column).GroupParent;
                while (parent != null)
                {
                    _groupSpans.TryGetValue(parent, out var span);
                    span.Include(start, end);
                    _groupSpans[parent] = span;
                    parent = parent.GroupParent;
                }
            }
            scrolling += column.ActualWidth;
        }
        return scrolling;
    }

    private void ArrangeLeafItem(DataGridColumn column, DataGridHeaderViewItem header, double y, double height)
    {
        var left = _leafOffsets[column.DisplayIndexWithFiller];
        header.Arrange(new Rect(left, y, column.LayoutRoundedWidth, height));
        header.IsFrozen = column.IsFrozen;
        if (column.IsFrozen)
        {
            header.ClearClipGeometry();
        }
        else
        {
            EnsureColumnHeaderClip(header, column.ActualWidth, height, _frozenLeftEdge, _rightFrozenStart, left);
        }
        if (DragColumn == column && DragIndicator != null)
        {
            _dragIndicatorLeftEdge = left + DragIndicatorOffset;
        }
    }

    private double _leafHeight = 0.0;
    private double _dragIndicatorLeftEdge;
    private double _frozenLeftEdge;
    private double _rightFrozenStart;

    /// <summary>
    /// Arranges the group headers and the header cells of the displayed columns in the header row. While
    /// columns are still being auto-sized, it only completes the auto-sizing and skips the arrangement.
    /// </summary>
    /// <param name="finalSize">
    /// The size that the parent gives to this panel.
    /// </param>
    /// <returns>
    /// The <paramref name="finalSize" /> that was given to this panel.
    /// </returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (OwningGrid == null)
        {
            return base.ArrangeOverride(finalSize);
        }
    
        if (OwningGrid.AutoSizingColumns)
        {
            // When we initially load an auto-column, we have to wait for all the rows to be measured
            // before we know its final desired size.  We need to trigger a new round of measures now
            // that the final sizes have been calculated.
            double availableCellsWidth = OwningGrid.IsEmptyDataSource ? finalSize.Width : OwningGrid.CellsWidth;
            OwningGrid.CompleteAutoSizing(availableCellsWidth);
            return base.ArrangeOverride(finalSize);
        }
        
        _leafHeight = OwningGrid.ColumnHeaderHeight;
        bool   autoSizeHeight;
        if (double.IsNaN(_leafHeight))
        {
            // No explicit height values were set so we can autosize
            _leafHeight    = 0;
            autoSizeHeight = true;
        }
        else
        {
            autoSizeHeight = false;
        }
  
        var columns              = OwningGrid.ColumnsInternal;
        int displayedColumnCount = columns.GetDisplayedColumnCount();
        for (int displayIndex = 0; displayIndex < displayedColumnCount; displayIndex++)
        {
            DataGridColumn column = columns.GetDisplayedColumnAtDisplayIndex(displayIndex);
            if (!column.IsVisible)
            {
                continue;
            }

            DataGridHeaderViewItem? headerViewItem = null;
            if (column is IDataGridColumnGroupItemInternal groupItem)
            {
                headerViewItem = groupItem.GroupHeaderViewItem;
            }

            Debug.Assert(headerViewItem != null);
            
            // We need to track the largest height in order to auto-size
            if (autoSizeHeight)
            {
                _leafHeight = Math.Max(_leafHeight, headerViewItem.DesiredSize.Height);
            }
        }

        // If we're using star sizing (and we're not waiting for an auto-column to finish growing)
        // then we will resize all the columns to fit the available space.
        if (OwningGrid.UsesStarSizing && !OwningGrid.AutoSizingColumns)
        {
            // Since we didn't know the final widths of the columns until we resized,
            // we waited until now to measure each header
            for (int displayIndex = 0; displayIndex < displayedColumnCount; displayIndex++)
            {
                DataGridColumn column = columns.GetDisplayedColumnAtDisplayIndex(displayIndex);
                if (!column.IsVisible)
                {
                    continue;
                }

                if (autoSizeHeight)
                {
                    _leafHeight = Math.Max(_leafHeight, column.HeaderCell.DesiredSize.Height);
                }
            }
        }
        
        _dragIndicatorLeftEdge = 0;
        var fillerLeft = ComputeLeafOffsets(OwningGrid);
        var fillerColumn = columns.FillerColumn;
        Debug.Assert(fillerColumn != null);

        foreach (var item in OwningGrid.ColumnGroups)
        {
            ArrangeGroupRecursive(item, 0, finalSize.Height);
        }

        _groupSpans.Clear();
        var arrangeLeafY = finalSize.Height - _leafHeight;
        if (DragColumn != null)
        {
            if (DragIndicator != null)
            {
                EnsureColumnReorderingClip(DragIndicator, _leafHeight, _frozenLeftEdge, _dragIndicatorLeftEdge);
        
                var height = DragIndicator.Bounds.Height;
                if (height <= 0)
                {
                    height = DragIndicator.DesiredSize.Height;
                }
                
                DragIndicator.Arrange(new Rect(_dragIndicatorLeftEdge, arrangeLeafY, DragIndicator.Bounds.Width, height));
            }
        
            if (DropLocationIndicator != null)
            {
                EnsureColumnReorderingClip(DropLocationIndicator, _leafHeight, _frozenLeftEdge, DropLocationIndicatorOffset);
        
                DropLocationIndicator.Arrange(new Rect(DropLocationIndicatorOffset, arrangeLeafY,
                    DropLocationIndicator.Bounds.Width, DropLocationIndicator.Bounds.Height));
            }
        }
        
        OwningGrid.HandleFillerColumnWidthNeeded(finalSize.Width);
 
        if (fillerColumn.FillerWidth > 0)
        {
            fillerColumn.HeaderCell.IsVisible = true;
            fillerColumn.HeaderCell.Arrange(new Rect(fillerLeft, arrangeLeafY, fillerColumn.FillerWidth, _leafHeight));
        }
        else
        {
            fillerColumn.HeaderCell.IsVisible = false;
        }
        
        // This needs to be updated after the filler column is configured
        DataGridColumn? lastVisibleColumn = OwningGrid.ColumnsInternal.LastVisibleColumn;
        if (lastVisibleColumn != null)
        {
            lastVisibleColumn.HeaderCell.UpdateSeparatorVisibility(lastVisibleColumn);
        }
    
        OwningGrid.InvalidateFrozenColumnShadow();
        return finalSize;
    }

    private void ArrangeGroupRecursive(IDataGridColumnGroupItem item, double y, double height)
    {
        if (item is not IDataGridColumnGroupItemInternal { GroupHeaderViewItem: { } header } groupItem)
        {
            return;
        }
        if (item is DataGridColumn column)
        {
            if (column.IsVisible)
            {
                ArrangeLeafItem(column, header, y, height);
            }
            return;
        }

        var selfHeight = header.DesiredSize.Height;
        foreach (var child in groupItem.GroupChildren)
        {
            ArrangeGroupRecursive(child, y + selfHeight, height - selfHeight);
        }
        _groupSpans.TryGetValue(item, out var span);
        header.Arrange(new Rect(span.Left, y, span.Width, selfHeight));
    }

    private static void EnsureColumnHeaderClip(DataGridHeaderViewItem headerViewItem, double width, double height,
                                               double frozenLeftEdge, double rightFrozenStart, double columnHeaderLeftEdge)
    {
        // Clip the header only if it's scrolled under left or right frozen columns.  Unfortunately, we need to clip
        // in this case because headers could be transparent
        var clipLeft  = Math.Max(0, frozenLeftEdge - columnHeaderLeftEdge);
        var clipRight = Math.Max(0, columnHeaderLeftEdge + width - rightFrozenStart);
        if (MathUtils.GreaterThan(clipLeft, 0) || MathUtils.GreaterThan(clipRight, 0))
        {
            var xClip = Math.Min(width, clipLeft);
            headerViewItem.UpdateClipGeometry(new Rect(xClip, 0, Math.Max(0, width - xClip - clipRight), height));
        }
        else
        {
            headerViewItem.ClearClipGeometry();
        }
    }

    /// <summary>
    /// Clips the DragIndicator and DropLocationIndicator controls according to current ColumnHeaderPresenter constraints.
    /// </summary>
    /// <param name="control">
    /// The DragIndicator or DropLocationIndicator
    /// </param>
    /// <param name="height">
    /// The available height
    /// </param>
    /// <param name="frozenColumnsWidth">
    /// The width of the frozen column region
    /// </param>
    /// <param name="controlLeftEdge">
    /// The left edge of the control to clip
    /// </param>
    private void EnsureColumnReorderingClip(Control control, double height, double frozenColumnsWidth,
                                            double controlLeftEdge)
    {
        Debug.Assert(OwningGrid != null);
        Debug.Assert(DragColumn != null);
        double leftEdge  = 0;
        double rightEdge = OwningGrid.CellsWidth;
        double width     = control.Bounds.Width;
        if (DragColumn.IsFrozen)
        {
            // If we're dragging a frozen column, we want to clip the corresponding DragIndicator control when it goes
            // into the scrolling columns region, but not the DropLocationIndicator.
            if (control == DragIndicator)
            {
                rightEdge = Math.Min(rightEdge, frozenColumnsWidth);
            }
        }
        else
        {
            // If we're dragging a scrolling column, we want to clip both the DragIndicator and the DropLocationIndicator
            // controls when they go into the left or right frozen column range.
            if (OwningGrid.LeftFrozenColumnCountInLayout > 0)
            {
                leftEdge = frozenColumnsWidth;
            }
            rightEdge = Math.Min(rightEdge, _rightFrozenStart);
        }

        Rect? clipRect = null;
        if (leftEdge > controlLeftEdge)
        {
            double xClip = Math.Min(width, leftEdge - controlLeftEdge);
            clipRect = new Rect(xClip, 0, width - xClip, height);
        }

        if (controlLeftEdge + width >= rightEdge)
        {
            var currentRect = clipRect ?? default;
            clipRect = new Rect(
                currentRect.X,
                currentRect.Y,
                Math.Max(0, rightEdge - controlLeftEdge - currentRect.X),
                height);
        }

        if (ReferenceEquals(control, DragIndicator))
        {
            UpdateColumnReorderingClip(control, ref _dragIndicatorClipGeometry, clipRect);
        }
        else
        {
            UpdateColumnReorderingClip(control, ref _dropLocationIndicatorClipGeometry, clipRect);
        }
    }

    private static void UpdateColumnReorderingClip(Control control, ref RectangleGeometry? clipGeometry, Rect? clipRect)
    {
        if (clipRect.HasValue)
        {
            if (clipGeometry is null)
            {
                clipGeometry = new RectangleGeometry
                {
                    Rect = clipRect.Value
                };
            }
            else if (!clipGeometry.Rect.Equals(clipRect.Value))
            {
                clipGeometry.Rect = clipRect.Value;
                control.InvalidateVisual();
            }

            if (!ReferenceEquals(control.Clip, clipGeometry))
            {
                control.Clip = clipGeometry;
            }
        }
        else
        {
            ClearColumnReorderingClip(control);
        }
    }

    private static void ClearColumnReorderingClip(Control control)
    {
        if (control.Clip is not null)
        {
            control.Clip = null;
        }
    }
}

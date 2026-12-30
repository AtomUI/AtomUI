// (c) Copyright Microsoft Corporation.
// This source is subject to the Microsoft Public License (Ms-PL).
// Please see http://go.microsoft.com/fwlink/?LinkID=131993 for details.
// All other rights reserved.

using System.Diagnostics;
using AtomUI.Controls;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Used within the template of a <see cref="T:AtomUI.Desktop.Controls.DataGrid" /> to specify the
/// location in the control's visual tree where the rows are to be added.
/// </summary>
public sealed class DataGridRowsPresenter : Panel, IChildIndexProvider
{
    #region 内部属性定义
    
    internal int? DraggedRowIndex { get; set; }
    
    internal Double DragRowOffset { get; set; }
    
    internal DataGrid? OwningGrid { get; set; }
    internal double ArrangedContentBottom { get; private set; }
    private EventHandler<ChildIndexChangedEventArgs>? _childIndexChanged;

    #endregion
    
    private DataGridRow? _dragIndicator;
    private RectangleGeometry? _clipGeometry;

    static DataGridRowsPresenter()
    {
        InputElement.ScrollGestureEvent.AddClassHandler<DataGridRowsPresenter>((x, e) => x.OnScrollGesture(e));
    }

    event EventHandler<ChildIndexChangedEventArgs>? IChildIndexProvider.ChildIndexChanged
    {
        add => _childIndexChanged += value;
        remove => _childIndexChanged -= value;
    }

    int IChildIndexProvider.GetChildIndex(ILogical child)
    {
        if (child is not DataGridRow row)
        {
            throw new InvalidOperationException("Group headers are not data children.");
        }
        return row.Index;
    }

    bool IChildIndexProvider.TryGetTotalCount(out int count)
    {
        if (OwningGrid is null)
        {
            count = 0;
            return false;
        }

        if (OwningGrid.IsRangePresentationActive)
        {
            count = OwningGrid.RangeWindowDataCount;
            return true;
        }

        return OwningGrid.RangeDataAccess.TryGetCount(false, true, out count);
    }

    internal void InvalidateChildIndex(DataGridRow row)
    {
        _childIndexChanged?.Invoke(this, new ChildIndexChangedEventArgs(row, row.Index));
    }

    #region 内部协作 API

    internal void RenderRowSeparators(DrawingContext context, Visual layer)
    {
        if (OwningGrid is not { } grid || this.GetPresentationSource() is not { } source)
        {
            return;
        }

        var scale = source.RenderScaling;
        var thickness = BorderUtils.BuildRenderScaleAwareThickness(grid.BorderThickness.Left, scale);
        if (thickness <= 0)
        {
            return;
        }

        var display = grid.DisplayData;
        for (var index = 0; index < display.NumDisplayedScrollingElements; index++)
        {
            if (display.GetScrollingElementAtDisplayIndex(index) is not DataGridRow { IsEffectivelyVisible: true } row ||
                row.SeparatorProjectionGrid is null || row.TranslatePoint(default, layer) is not { } origin)
            {
                continue;
            }

            if (index == 0 && grid.GetSlotLeadingSpacing(row.Slot) is > 0 and var leading &&
                grid.ShouldDisplayRowBottomGridLine(row.Slot - 1))
            {
                // The first slot can be clipped in its leading gap. Its preceding row then has no container.
                DrawRowSeparator(context, row, origin, origin.Y - (leading + thickness) / 2, thickness,
                    scale, leadingBoundary: true);
            }

            var nextSlot = grid.GetNextVisibleSlot(row.Slot);
            var gap = nextSlot < grid.SlotCount ? grid.GetSlotLeadingSpacing(nextSlot) : 0;
            var y = origin.Y + row.Bounds.Height + (gap > 0 ? (gap - thickness) / 2 : -thickness);
            DrawRowSeparator(context, row, origin, y, thickness, scale, leadingBoundary: false);
        }
    }

    #endregion

    private static void DrawRowSeparator(DrawingContext context, DataGridRow row, Point origin, double y,
        double thickness, double scale, bool leadingBoundary)
    {
        var header = row.HeaderCell;
        var headerWidth = header is { IsEffectivelyVisible: true } ? header.Bounds.Width : 0;
        var bodyWidth = Math.Min(row.Bounds.Width - headerWidth, row.BottomGridLineClipWidth);
        y = Math.Round(y * scale) / scale;

        DrawSeparatorSegment(context, header?.HorizontalSeparator as DataGridRowSeparator,
            new Rect(origin.X, y, headerWidth, thickness), leadingBoundary);
        DrawSeparatorSegment(context, row.ViewportSeparator,
            new Rect(origin.X + headerWidth, y, Math.Max(0, bodyWidth), thickness), leadingBoundary);
    }

    private static void DrawSeparatorSegment(DrawingContext context, DataGridRowSeparator? separator,
        Rect bounds, bool leadingBoundary)
    {
        if (separator is not { Fill: { } fill, Opacity: > 0 } || bounds.Width <= 0 ||
            (!leadingBoundary && !separator.IsEffectivelyVisible))
        {
            return;
        }

        using var opacity = context.PushOpacity(separator.Opacity);
        context.FillRectangle(fill, bounds);
    }

    /// <summary>
    /// Arranges the content of the <see cref="T:AtomUI.Desktop.Controls.DataGridRowsPresenter" />.
    /// </summary>
    /// <param name="finalSize">
    /// The final area within the parent that this element should use to arrange itself and its children.
    /// </param>
    /// <returns>
    /// The actual size used by the <see cref="T:AtomUI.Desktop.Controls.DataGridRowsPresenter" />.
    /// </returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (finalSize.Height == 0 || OwningGrid == null)
        {
            return base.ArrangeOverride(finalSize);
        }
        Debug.Assert(OwningGrid.ColumnsInternal.FillerColumn is not null);

        OwningGrid.HandleFillerColumnWidthNeeded(finalSize.Width);

        double rowDesiredWidth = OwningGrid.RowHeadersDesiredWidth + OwningGrid.ColumnsInternal.VisibleEdgedColumnsWidth + OwningGrid.ColumnsInternal.FillerColumn.FillerWidth;
        double topEdge = -OwningGrid.NegVerticalOffset;

        var displayData           = OwningGrid.DisplayData;
        int displayedElementCount = displayData.NumDisplayedScrollingElements;
        for (int i = 0; i < displayedElementCount; i++)
        {
            topEdge = ArrangeElement(
                displayData.GetScrollingElementAtDisplayIndex(i),
                rowDesiredWidth,
                topEdge);
        }
        ArrangedContentBottom = topEdge;

        if (_dragIndicator != null)
        {
            topEdge = ArrangeElement(_dragIndicator, rowDesiredWidth, topEdge);
        }

        double finalHeight = Math.Max(topEdge + OwningGrid.NegVerticalOffset, finalSize.Height);

        // Clip the RowsPresenter so rows cannot overlap other elements in certain styling scenarios
        UpdateClipGeometry(new Rect(0, 0, finalSize.Width, finalHeight));
        OwningGrid.NotifyRowsArrangedForRowReorder();
        OwningGrid.InvalidateRowSeparators();
        OwningGrid.InvalidateFrozenColumnShadow();

        return new Size(finalSize.Width, finalHeight);
    }

    private double ArrangeElement(Control element, double rowDesiredWidth, double topEdge)
    {
        Debug.Assert(OwningGrid != null);

        double elementHeight = OwningGrid.GetDisplayedElementHeight(element);
        if (element is DataGridRow row)
        {
            Debug.Assert(row.Index != -1); // A displayed row should always have its index

            // Visibility for all filler cells needs to be set in one place. Setting it individually in
            // each CellsPresenter causes an NxN layout cycle (see DevDiv Bugs 211557).
            row.EnsureFillerVisibility();
            if (_dragIndicator == row)
            {
                row.Arrange(new Rect(0, DragRowOffset, rowDesiredWidth, elementHeight));
            }
            else
            {
                var spacing = OwningGrid.GetSlotLeadingSpacing(row.Slot);
                row.Arrange(new Rect(0, topEdge + spacing, rowDesiredWidth, Math.Max(0, elementHeight - spacing)));
            }
        }
        else if (element is DataGridRowGroupHeader groupHeader)
        {
            double leftEdge = OwningGrid.IsRowGroupHeadersFrozen ? 0 : -OwningGrid.HorizontalOffset;
            groupHeader.Arrange(new Rect(leftEdge, topEdge, rowDesiredWidth - leftEdge, elementHeight));
        }

        return topEdge + elementHeight;
    }

    private void UpdateClipGeometry(Rect clipRect)
    {
        if (_clipGeometry is null)
        {
            _clipGeometry = new RectangleGeometry
            {
                Rect = clipRect
            };
        }
        else if (!_clipGeometry.Rect.Equals(clipRect))
        {
            _clipGeometry.Rect = clipRect;
            InvalidateVisual();
        }

        if (!ReferenceEquals(Clip, _clipGeometry))
        {
            Clip = _clipGeometry;
        }
    }

    /// <summary>
    /// Measures the children of a <see cref="T:AtomUI.Desktop.Controls.DataGridRowsPresenter" /> to
    /// prepare for arranging them during the <see cref="ArrangeOverride" /> pass.
    /// </summary>
    /// <param name="availableSize">
    /// The available size that this element can give to child elements. Indicates an upper limit that child elements should not exceed.
    /// </param>
    /// <returns>
    /// The size that the <see cref="T:AtomUI.Desktop.Controls.DataGridRowsPresenter" /> determines it needs during layout, based on its calculations of child object allocated sizes.
    /// </returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (double.IsInfinity(availableSize.Height))
        {
            if (this.GetOwningTopLevel() is { } topLevel)
            {
                double maxHeight = topLevel.IsArrangeValid ?
                    topLevel.Bounds.Height :
                    LayoutHelper.ApplyLayoutConstraints(topLevel, availableSize).Height;

                availableSize = availableSize.WithHeight(maxHeight);
            }
        }

        if (availableSize.Height == 0 || OwningGrid == null)
        {
            return base.MeasureOverride(availableSize);
        }

        // If the Width of our RowsPresenter changed then we need to invalidate our rows
        bool invalidateRows = (!OwningGrid.RowsPresenterAvailableSize.HasValue || !MathUtils.AreClose(availableSize.Width, OwningGrid.RowsPresenterAvailableSize.Value.Width))
                              && !double.IsInfinity(availableSize.Width);

        // The DataGrid uses the RowsPresenter available size in order to autogrow
        // and calculate the scrollbars
        OwningGrid.RowsPresenterAvailableSize = availableSize;

        OwningGrid.OnRowsMeasure();

        double totalHeight     = -OwningGrid.NegVerticalOffset;
        double totalCellsWidth = OwningGrid.ColumnsInternal.VisibleEdgedColumnsWidth;

        double headerWidth = 0;
        
        var displayData           = OwningGrid.DisplayData;
        int displayedElementCount = displayData.NumDisplayedScrollingElements;
        for (int i = 0; i < displayedElementCount; i++)
        {
            MeasureElement(
                displayData.GetScrollingElementAtDisplayIndex(i),
                invalidateRows,
                ref headerWidth,
                ref totalHeight);
        }

        if (_dragIndicator != null)
        {
            MeasureElement(_dragIndicator, invalidateRows, ref headerWidth, ref totalHeight);
        }

        OwningGrid.RowHeadersDesiredWidth = headerWidth;
        // Could be positive infinity depending on the DataGrid's bounds
        OwningGrid.AvailableSlotElementRoom = availableSize.Height - totalHeight;

        totalHeight = Math.Max(0, totalHeight);

        return new Size(totalCellsWidth + headerWidth, totalHeight);
    }

    private void MeasureElement(Control element, bool invalidateRows, ref double headerWidth, ref double totalHeight)
    {
        Debug.Assert(OwningGrid != null);

        if (element is DataGridRow row && invalidateRows)
        {
            row.InvalidateMeasure();
        }

        element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        if (element is DataGridRow { HeaderCell: not null } dataRow)
        {
            headerWidth = Math.Max(headerWidth, dataRow.HeaderCell.DesiredSize.Width);
        }
        else if (element is DataGridRowGroupHeader { HeaderCell: not null } groupHeader)
        {
            headerWidth = Math.Max(headerWidth, groupHeader.HeaderCell.DesiredSize.Width);
        }

        if (element != _dragIndicator)
        {
            totalHeight += OwningGrid.GetDisplayedElementHeight(element);
        }
    }

    private void OnScrollGesture(ScrollGestureEventArgs e)
    {
        e.Handled = e.Handled || (OwningGrid?.UpdateScroll(-e.Delta) ?? false);
    }

    /// <summary>
    /// Forwards the move to the owning grid's row reorder handling when this presenter holds the capture of a
    /// row drag, and ignores any other move. A row drag captures this presenter rather than the row's handle,
    /// so the drag survives the source row being scrolled out of the viewport and recycled.
    /// The base implementation is called first.
    /// </summary>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        // Ordinary hover moves bubble through here; only a drag holding this presenter's capture is forwarded.
        if (!ReferenceEquals(e.Pointer.Captured, this))
        {
            return;
        }
        OwningGrid?.HandleRowReorderPointerMoved(
            e.Pointer,
            e.GetPosition(this),
            e.GetCurrentPoint(this).Properties.IsLeftButtonPressed);
    }

    /// <summary>
    /// Forwards a release of the left button to the owning grid's row reorder handling when this presenter holds
    /// the pointer capture. The base implementation is called first; other releases go no further.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (e.InitialPressMouseButton == MouseButton.Left &&
            ReferenceEquals(e.Pointer.Captured, this))
        {
            OwningGrid?.HandleRowReorderPointerReleased(e.Pointer);
        }
    }

    /// <summary>
    /// Forwards the lost pointer capture to the owning grid's row reorder handling, then calls the base
    /// implementation.
    /// </summary>
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        OwningGrid?.HandleRowReorderPointerCaptureLost(e.Pointer);
        base.OnPointerCaptureLost(e);
    }

    internal void NotifyAboutToDragging(object? data, int sourceIndex)
    {
        Debug.Assert(OwningGrid != null);
        Debug.Assert(DraggedRowIndex == sourceIndex);
        _dragIndicator            = OwningGrid.GetGeneratedGhostRow(data);
        _dragIndicator.Index      = sourceIndex;
        _dragIndicator.IsDragging = true;
        LogicalChildren.Add(_dragIndicator);
        VisualChildren.Add(_dragIndicator);
    }

    internal void NotifyDropped()
    {
        if (_dragIndicator != null)
        {
            LogicalChildren.Remove(_dragIndicator);
            VisualChildren.Remove(_dragIndicator);
            _dragIndicator.ReleaseOwningGridBindings();
        }

        _dragIndicator = null;
    }
}

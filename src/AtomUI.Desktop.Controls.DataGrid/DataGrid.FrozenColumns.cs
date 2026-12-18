using AtomUI.Desktop.Controls.Utils;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

public partial class DataGrid
{
    // Collection indices identify cells. Keep the user's display order separately so an explicit
    // freeze can temporarily move a column without losing edits to the order of the other columns.
    private readonly List<DataGridColumn> _columnDisplayOrder = new();
    private bool _columnOrderInvalidated;

    internal int LeftFrozenColumnCountInLayout { get; private set; }
    internal int RightFrozenColumnCountInLayout { get; private set; }

    internal void NotifyFrozenPositionChanged()
    {
        if (InDisplayIndexAdjustments || _columnDisplayOrder.Count != ColumnsItemsInternal.Count)
        {
            _columnOrderInvalidated = true;
            return;
        }

        ProcessFrozenColumnCount();
        EnsureHorizontalLayout();
    }

    internal void MoveColumn(DataGridColumn column, int displayIndex)
    {
        if (InDisplayIndexAdjustments)
        {
            throw DataGridError.DataGrid.CannotChangeColumnCollectionWhileAdjustingDisplayIndexes();
        }

        var target = ColumnsInternal.GetDisplayedColumnAtDisplayIndex(displayIndex);
        if (column.FrozenPosition != target.FrozenPosition || target == ColumnsInternal.RowGroupSpacerColumn)
        {
            throw new InvalidOperationException("Set FrozenPosition before moving a column into a different frozen group.");
        }

        var next = _columnDisplayOrder.IndexOf(target);
        _columnDisplayOrder.Remove(column);
        _columnDisplayOrder.Insert(next, column);
        UpdateColumnDisplayOrder(movedColumn: column);
        UpdateHorizontalOffset(0);
        UpdateDisplayedColumns();
        EnsureHorizontalLayout();
        RefreshPopupPinnedOpenFilterTarget();
    }

    private void InsertColumnInDisplayOrder(DataGridColumn column)
    {
        var index = column.DisplayIndexWithFiller;
        if (index < 0 || index > _columnDisplayOrder.Count)
        {
            index = column.Index;
        }

        if (column == ColumnsInternal.RowGroupSpacerColumn)
        {
            index = 0;
        }
        else if (ColumnsInternal.RowGroupSpacerColumn?.IsRepresented == true)
        {
            index = Math.Max(index, 1);
        }
        _columnDisplayOrder.Insert(index, column);
        UpdateColumnDisplayOrder(addedColumn: column);
    }

    private void ClearFrozenColumns()
    {
        foreach (var column in _columnDisplayOrder)
        {
            column.IsLeftFrozen = false;
            column.IsRightFrozen = false;
        }
        _columnDisplayOrder.Clear();
        LeftFrozenColumnCountInLayout = 0;
        RightFrozenColumnCountInLayout = 0;
        ColumnsInternal.FirstRightFrozenDisplayIndex = 0;
    }

    private void UpdateColumnDisplayOrder(DataGridColumn? addedColumn = null, DataGridColumn? movedColumn = null)
    {
        if (InDisplayIndexAdjustments)
        {
            _columnOrderInvalidated = true;
            return;
        }

        try
        {
            InDisplayIndexAdjustments = true;
            do
            {
                _columnOrderInvalidated = false;
                ProjectFrozenColumns(addedColumn);
                if (_templatedApplied && IsGroupHeaderMode)
                {
                    SetupColumnGroupFrozenState();
                }
                if (movedColumn != null)
                {
                    movedColumn.DisplayIndexHasChanged = false;
                    HandleColumnDisplayIndexChanged(movedColumn);
                }
                FlushDisplayIndexChanged(raiseEvent: true);
                movedColumn = null;
                addedColumn = null;
            } while (_columnOrderInvalidated);
        }
        finally
        {
            InDisplayIndexAdjustments = false;
            FlushDisplayIndexChanged(raiseEvent: false);
        }
    }

    private void ProjectFrozenColumns(DataGridColumn? addedColumn)
    {
        var rtl = FlowDirection == FlowDirection.RightToLeft;
        var leading = rtl ? DataGridFrozenPosition.Right : DataGridFrozenPosition.Left;
        var trailing = rtl ? DataGridFrozenPosition.Left : DataGridFrozenPosition.Right;
        var map = ColumnsInternal.DisplayIndexMap;
        map.Clear();

        var visible = 0;
        var explicitLeading = 0;
        var explicitTrailing = 0;
        var spacer = ColumnsInternal.RowGroupSpacerColumn;
        foreach (var column in _columnDisplayOrder)
        {
            if (column == spacer)
            {
                map.Add(column.Index);
                continue;
            }
            if (column.IsVisible)
            {
                visible++;
            }
            if (column.FrozenPosition == leading)
            {
                map.Add(column.Index);
                if (column.IsVisible)
                {
                    explicitLeading++;
                }
            }
        }
        foreach (var column in _columnDisplayOrder)
        {
            if (column != spacer && column.FrozenPosition == DataGridFrozenPosition.None)
            {
                map.Add(column.Index);
            }
        }
        foreach (var column in _columnDisplayOrder)
        {
            if (column.FrozenPosition == trailing)
            {
                map.Add(column.Index);
                if (column.IsVisible)
                {
                    explicitTrailing++;
                }
            }
        }

        // Reserve both explicit groups first. If the remaining places are scarce, the layout's
        // leading edge takes priority, as it does for the row group spacer.
        var leadingCount = Math.Max(explicitLeading, rtl ? RightFrozenColumnCount : LeftFrozenColumnCount);
        var trailingCount = Math.Max(explicitTrailing, rtl ? LeftFrozenColumnCount : RightFrozenColumnCount);
        LeftFrozenColumnCountInLayout = Math.Min(leadingCount, visible - explicitTrailing);
        RightFrozenColumnCountInLayout = Math.Min(trailingCount, visible - LeftFrozenColumnCountInLayout);

        var ordinal = 0;
        ColumnsInternal.FirstRightFrozenDisplayIndex = map.Count;
        for (var index = 0; index < map.Count; index++)
        {
            var column = ColumnsItemsInternal[map[index]];
            if (column.DisplayIndexWithFiller != index)
            {
                column.DisplayIndexWithFiller = index;
                column.DisplayIndexHasChanged = column != addedColumn && column != spacer;
            }

            var isLeading = false;
            var isTrailing = false;
            if (column == spacer)
            {
                isLeading = IsRowGroupHeadersFrozen || LeftFrozenColumnCountInLayout > 0;
            }
            else if (column.IsVisible)
            {
                isLeading = ordinal < LeftFrozenColumnCountInLayout;
                isTrailing = ordinal >= visible - RightFrozenColumnCountInLayout;
                if (isTrailing && ColumnsInternal.FirstRightFrozenDisplayIndex == map.Count)
                {
                    ColumnsInternal.FirstRightFrozenDisplayIndex = index;
                }
                ordinal++;
            }

            column.IsLeftFrozen = rtl ? isTrailing : isLeading;
            column.IsRightFrozen = rtl ? isLeading : isTrailing;
        }
    }
}

using System.Collections;
using System.Collections.Immutable;

namespace AtomUI.Desktop.Controls;

public partial class DataGrid
{
    internal long QueryRevision { get; private set; }

    /// <summary>
    /// Loads the rows of the current query again from the source, anchored to the first fully displayed row so
    /// that the view stays where it is. Does nothing while range presentation is not attached or no source is set.
    /// </summary>
    public void Reload() => BeginRangeLoad(
        isInvalidation: false,
        CaptureFirstCompleteRangeAnchor());

    /// <summary>
    /// Sets the sort of one field in the current query, or removes it, and reports the change as a sort gesture.
    /// Nothing happens when the resulting query equals the current one. Otherwise an open edit is committed first
    /// and the change is dropped when that commit fails, then the new query is loaded from the first page.
    /// </summary>
    /// <param name="field">
    /// The field to sort by.
    /// </param>
    /// <param name="direction">
    /// The sort direction, which must be one that the field allows, or <see langword="null" /> to remove the
    /// sort of the field.
    /// </param>
    /// <param name="mode">
    /// <see cref="DataGridSortUpdateMode.Replace" /> makes the field the only sort.
    /// <see cref="DataGridSortUpdateMode.AppendOrReplace" /> replaces the sort of the field, or appends it.
    /// </param>
    /// <exception cref="DataGridSourceContractException">
    /// <c>ItemsSource</c> is set and its schema does not contain <paramref name="field" />.
    /// </exception>
    public void SetSort(
        DataGridFieldId field,
        DataGridSortDirection? direction,
        DataGridSortUpdateMode mode = DataGridSortUpdateMode.Replace)
    {
        var allowedDirections = DataGridSortDirections.All;
        if (ItemsSource is not null)
        {
            if (!ItemsSource.Schema.TryGetField(field, out var schemaField))
            {
                throw new DataGridSourceContractException(
                    $"Source schema does not contain field '{field}'.");
            }
            allowedDirections = schemaField.SortDirections;
        }
        var updated = DataGridSortPolicy.Apply(
            Query, field, direction, mode, allowedDirections);
        SetQuery(updated, DataGridQueryChangeReason.SortGesture);
    }

    /// <summary>
    /// Removes all sorts from the current query and reports the change as a sort gesture.
    /// The side effects are those of <see cref="SetSort" />.
    /// </summary>
    public void ClearSorts() => SetQuery(
        Query.WithSorts(ImmutableArray<DataGridSort>.Empty),
        DataGridQueryChangeReason.SortGesture);

    internal void ApplySortGesture(
        DataGridFieldId field,
        bool append,
        DataGridSortDirections allowedDirections)
    {
        if (allowedDirections == DataGridSortDirections.None)
        {
            return;
        }
        SetQuery(
            DataGridSortPolicy.ApplyGesture(Query, field, append, allowedDirections),
            DataGridQueryChangeReason.SortGesture);
    }

    /// <summary>
    /// Sets one field's filter without changing the other filters, sorting or grouping.
    /// A null argument selects null. Pass no values to clear the filter.
    /// </summary>
    public void SetFilter(DataGridFieldId field, params object?[]? values) => SetFilter(field, (IEnumerable?)values);

    /// <summary>
    /// Filters the field with the given case-sensitive name. A null argument selects null.
    /// </summary>
    public void SetFilter(string fieldName, params object?[]? values) => SetFilter(new DataGridFieldId(fieldName), values);

    /// <summary>
    /// Filters the named field by a collection of values. A string is one value. An empty collection clears it.
    /// </summary>
    public void SetFilter(string fieldName, IEnumerable? values) => SetFilter(new DataGridFieldId(fieldName), values);

    /// <summary>
    /// Clears just the filter for the given case-sensitive field name.
    /// </summary>
    public void ClearFilter(string fieldName) => ClearFilter(new DataGridFieldId(fieldName));

    /// <summary>
    /// Applies the field's first declared operator or its local column evaluator. A string is one value.
    /// Other enumerables supply the values. This operation is independent of header permissions.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// There is no data source to resolve the operator, or the source cannot filter the field.
    /// </exception>
    public void SetFilter(DataGridFieldId field, IEnumerable? values)
    {
        var next = WithFieldFilter(ItemsSource, Query, field, GetFilterValues(values));
        SetQuery(next, DataGridQueryChangeReason.FilterGesture);
    }

    /// <summary>
    /// Removes the filter on one field, preserving the other fields and the current sort and groups.
    /// </summary>
    public void ClearFilter(DataGridFieldId field) => SetFilter(field, Array.Empty<object?>());

    internal static IReadOnlyList<object?> GetFilterValues(IEnumerable? values)
    {
        return values switch
        {
            null => [null],
            string text => [text],
            IReadOnlyList<object?> list => list,
            _ => values.Cast<object?>().ToArray()
        };
    }

    private DataGridQuery WithFieldFilter(
        IDataGridSource? source,
        DataGridQuery query,
        DataGridFieldId field,
        IReadOnlyList<object?> values)
    {
        if (!field.IsValid)
        {
            throw new ArgumentException("The field id must be valid.", nameof(field));
        }
        var oldIndex = FindFilter(query.Filters, field);
        if (values.Count == 0)
        {
            return oldIndex < 0 ? query : query.WithFilters(RemoveFilterAt(query.Filters, oldIndex));
        }

        if (source is null)
        {
            throw new InvalidOperationException("Set ItemsSource before filtering by field.");
        }
        if (!source.Schema.TryGetField(field, out var schemaField))
        {
            throw new DataGridSourceContractException($"Source schema does not contain field '{field}'.");
        }
        var op = source is IDataGridLocalSource && FindFilterEvaluator(field) != null
            ? DataGridLocalFilterPlan.Operator
            : !schemaField.FilterOperators.IsEmpty
                ? schemaField.FilterOperators[0]
                : throw new DataGridSourceContractException($"Field '{field}' has no filter operator.");
        if (values.Count < op.MinimumValueCount || values.Count > op.MaximumValueCount)
        {
            throw new DataGridSourceContractException(
                $"Filter '{op.Id}' expects between {op.MinimumValueCount} and {op.MaximumValueCount} values.");
        }

        var scalars = ImmutableArray.CreateBuilder<DataGridScalar>(values.Count);
        for (var i = 0; i < values.Count; i++)
        {
            if (!DataGridScalar.TryFromValue(values[i], out var scalar))
            {
                throw new DataGridSourceContractException(
                    $"Filter value type '{values[i]?.GetType()}' cannot be represented by DataGridScalar.");
            }
            scalars.Add(scalar);
        }
        var filter = new DataGridFilter(field, op.Id, scalars.MoveToImmutable());
        return query.WithFilters(oldIndex < 0
            ? query.Filters.Add(filter)
            : query.Filters.SetItem(oldIndex, filter));
    }

    internal DataGridFilterEvaluator? FindFilterEvaluator(DataGridFieldId field, DataGridColumn? except = null)
    {
        DataGridFilterEvaluator? result = null;
        foreach (var column in ColumnsItemsInternal)
        {
            if (column != except && column.FieldId == field && column.FilterEvaluator is { } evaluator)
            {
                EnsureSameEvaluator(field, result, evaluator);
                result = evaluator;
            }
        }
        return result;
    }

    private static void EnsureSameEvaluator(
        DataGridFieldId field, DataGridFilterEvaluator? current, DataGridFilterEvaluator proposed)
    {
        if (current != null && current != proposed)
        {
            throw new DataGridSourceContractException(
                $"Columns for local field '{field}' must share the same FilterEvaluator.");
        }
    }

    internal void ValidateFilterEvaluator(
        DataGridFieldId? field, DataGridFilterEvaluator? evaluator, DataGridColumn? except = null)
    {
        if (ItemsSource is IDataGridLocalSource && field is { } id && evaluator != null)
        {
            EnsureSameEvaluator(id, FindFilterEvaluator(id, except), evaluator);
        }
    }

    internal void UpdateFieldFilter(DataGridFieldId? fieldId, bool preserveQuery)
    {
        if (ItemsSource is not IDataGridLocalSource || fieldId is not { } field)
        {
            return;
        }

        var evaluator = FindFilterEvaluator(field);
        DataGridColumn? pending = null;
        foreach (var peer in ColumnsItemsInternal)
        {
            if (peer.FieldId != field)
            {
                continue;
            }
            if (peer.HasHeaderCell)
            {
                peer.HeaderCell.IsUserFilteringEnabled = peer.EffectiveCanUserFilter;
            }
            if (peer.PendingFilterValues is { Count: > 0 })
            {
                pending ??= peer;
            }
        }

        if (IsPopupPinnedOpen)
        {
            RefreshPopupPinnedOpenFilterTarget();
        }

        var active = GetColumnFilter(field);
        if (active is null)
        {
            pending?.ApplySelectedValues();
            return;
        }
        if (active.Value.Operator == DataGridLocalFilterPlan.Operator.Id)
        {
            if (evaluator != null)
            {
                _localFilterPlan = CreateLocalFilterPlan(ItemsSource, Query);
                Reload();
            }
            else if (!preserveQuery)
            {
                ClearFilter(field);
            }
        }
        else if (evaluator != null && !preserveQuery)
        {
            var replacement = new DataGridFilter(field, DataGridLocalFilterPlan.Operator.Id, active.Value.Values);
            SetQuery(Query.WithFilters(Query.Filters.SetItem(FindFilter(Query.Filters, field), replacement)),
                DataGridQueryChangeReason.FilterGesture);
        }
    }

    /// <summary>
    /// Collapses the group with the given key. An open edit is committed first, and the change is dropped when
    /// that commit fails.
    /// </summary>
    /// <param name="key">
    /// The <see cref="DataGridGroupKey" /> of the group to collapse.
    /// </param>
    public void CollapseGroup(DataGridGroupKey key) =>
        SetGroupExpansion(GroupExpansion.Collapse(key), key);

    /// <summary>
    /// Expands the group with the given key. An open edit is committed first, and the change is dropped when
    /// that commit fails.
    /// </summary>
    /// <param name="key">
    /// The <see cref="DataGridGroupKey" /> of the group to expand.
    /// </param>
    public void ExpandGroup(DataGridGroupKey key) =>
        SetGroupExpansion(GroupExpansion.Expand(key), key);

    private void SetQuery(DataGridQuery? value, DataGridQueryChangeReason reason)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (Query == value)
        {
            return;
        }
        var groupsChanged = !DataGridQueryValidation.SequenceEqual(Query.Groups, value.Groups);
        var nextExpansion = groupsChanged
            ? DataGridGroupExpansion.AllExpanded
            : GroupExpansion;
        var nextPageRequest = PageRequest is { } pageRequest && pageRequest.DataStartIndex != 0
            ? new DataGridPageRequest(0, pageRequest.DataCount)
            : PageRequest;
        var localFilters = ValidateRangeSourceScope(ItemsSource, value, nextPageRequest, nextExpansion);
        if (EditingRow is not null && !CommitEdit())
        {
            return;
        }

        _pendingRangeNavigation = null;
        _rangeBringIntoViewIntent = checked(_rangeBringIntoViewIntent + 1);
        CancelRowReorder();

        var oldQuery = Query;
        var revision = checked(QueryRevision + 1);
        QueryRevision = revision;
        _rangeDesiredOffset = 0;
        if (PageRequest != nextPageRequest)
        {
            SetPageRequestValue(nextPageRequest);
        }
        if (GroupExpansion != nextExpansion)
        {
            SetAndRaise(GroupExpansionProperty, ref _groupExpansion, nextExpansion);
        }
        _localFilterPlan = localFilters;
        SetAndRaise(QueryProperty, ref _query, value);
        ProjectQueryToColumns(oldQuery, value);
        QueryChanged?.Invoke(
            this,
            new DataGridQueryChangedEventArgs(oldQuery, value, revision, reason));

        if (QueryRevision != revision || Query != value)
        {
            return;
        }
        BeginRangeLoad(isInvalidation: false);
    }

    private void SetGroupExpansion(DataGridGroupExpansion? value) =>
        SetGroupExpansion(value, null);

    private void SetGroupExpansion(
        DataGridGroupExpansion? value,
        DataGridGroupKey? actedGroupKey)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (GroupExpansion == value)
        {
            return;
        }
        ValidateRangeSourceScope(ItemsSource, Query, PageRequest, value);
        if (EditingRow is not null && !CommitEdit())
        {
            return;
        }
        _pendingRangeNavigation = null;
        _rangeBringIntoViewIntent = checked(_rangeBringIntoViewIntent + 1);
        CancelRowReorder();
        var anchor = actedGroupKey is { } key
            ? CaptureRangeGroupAnchor(key)
            : CaptureFirstCompleteRangeAnchor();
        SetAndRaise(GroupExpansionProperty, ref _groupExpansion, value);
        BeginRangeLoad(isInvalidation: false, anchor);
    }

    private void SetPageRequest(DataGridPageRequest? value)
    {
        if (PageRequest == value)
        {
            return;
        }
        ValidateRangeSourceScope(ItemsSource, Query, value, GroupExpansion);
        if (EditingRow is not null && !CommitEdit())
        {
            return;
        }

        _pendingRangeNavigation = null;
        _rangeBringIntoViewIntent = checked(_rangeBringIntoViewIntent + 1);
        _rangeDesiredOffset = 0;
        CancelRowReorder();
        SetPageRequestValue(value);
        BeginRangeLoad(isInvalidation: false);
        SyncRangePaginationState();
    }

    private void SetPageRequestValue(DataGridPageRequest? value)
    {
        SetAndRaise(PageRequestProperty, ref _pageRequest, value);
        var pageSize = value?.DataCount ?? 0;
        if (PageSize != pageSize)
        {
            SetCurrentValue(PageSizeProperty, pageSize);
        }
        ConfigurePaginationVisibility();
    }

    private void ProjectQueryToColumns(DataGridQuery oldQuery, DataGridQuery newQuery)
    {
        var sortsChanged = oldQuery.Sorts != newQuery.Sorts;
        var filtersChanged = oldQuery.Filters != newQuery.Filters;
        foreach (var column in ColumnsItemsInternal)
        {
            if (sortsChanged)
            {
                var state = GetColumnSortState(newQuery, column.FieldId);
                var wasSorted = column.SortState.Direction.HasValue;
                column.SetSortState(state);
                if (wasSorted != state.Direction.HasValue)
                {
                    UpdateRealizedColumnState(column);
                }
            }

            if (filtersChanged)
            {
                var filter = GetColumnFilter(newQuery, column.FieldId);
                if (filter != GetColumnFilter(oldQuery, column.FieldId))
                {
                    column.ProjectFilterValues(filter);
                    if (column.HasHeaderCell)
                    {
                        column.HeaderCell.NotifySelectedFilterValuesChanged();
                    }
                }
            }
        }
    }

    internal DataGridFilter? GetColumnFilter(DataGridFieldId? field) => GetColumnFilter(Query, field);

    private static DataGridFilter? GetColumnFilter(
        DataGridQuery query,
        DataGridFieldId? field)
    {
        if (field is not { IsValid: true } validField)
        {
            return null;
        }
        var index = FindFilter(query.Filters, validField);
        return index < 0 ? null : query.Filters[index];
    }

    private static int FindFilter(
        ImmutableArray<DataGridFilter> filters,
        DataGridFieldId field)
    {
        for (var index = 0; index < filters.Length; index++)
        {
            if (filters[index].Field == field)
            {
                return index;
            }
        }
        return -1;
    }

    private static ImmutableArray<DataGridFilter> RemoveFilterAt(
        ImmutableArray<DataGridFilter> filters,
        int removeIndex)
    {
        var builder = ImmutableArray.CreateBuilder<DataGridFilter>(filters.Length - 1);
        for (var index = 0; index < filters.Length; index++)
        {
            if (index != removeIndex)
            {
                builder.Add(filters[index]);
            }
        }
        return builder.MoveToImmutable();
    }

    internal void ProjectQueryToColumnsForColumn(DataGridColumn column)
    {
        var state = GetColumnSortState(Query, column.FieldId);
        column.SetSortState(state);
        UpdateRealizedColumnState(column);
    }

    private static DataGridColumnSortState GetColumnSortState(
        DataGridQuery query,
        DataGridFieldId? field)
    {
        if (field is not { IsValid: true } validField)
        {
            return DataGridColumnSortState.None;
        }
        for (var priority = 0; priority < query.Sorts.Length; priority++)
        {
            var sort = query.Sorts[priority];
            if (sort.Field == validField)
            {
                return new DataGridColumnSortState(sort.Direction, priority);
            }
        }
        return DataGridColumnSortState.None;
    }

    private void RollBackRangeIntent(DataGridPresentationSnapshot fallback)
    {
        var queryChanged = Query != fallback.Query;
        if (!queryChanged &&
            PageRequest == fallback.PageRequest &&
            GroupExpansion == fallback.GroupExpansion)
        {
            return;
        }
        SetPageRequestValue(fallback.PageRequest);
        SetAndRaise(GroupExpansionProperty, ref _groupExpansion, fallback.GroupExpansion);
        _localFilterPlan = fallback.LocalFilters;
        if (queryChanged)
        {
            var oldQuery = Query;
            var revision = checked(QueryRevision + 1);
            QueryRevision = revision;
            SetAndRaise(QueryProperty, ref _query, fallback.Query);
            ProjectQueryToColumns(oldQuery, fallback.Query);
            QueryChanged?.Invoke(
                this,
                new DataGridQueryChangedEventArgs(
                    oldQuery,
                    fallback.Query,
                    revision,
                    DataGridQueryChangeReason.LoadRollback));
        }
        SyncRangePaginationState();
    }
}

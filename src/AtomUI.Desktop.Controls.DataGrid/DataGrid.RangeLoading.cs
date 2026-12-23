using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

public partial class DataGrid
{
    private const int RangeCacheCapacity = 16;
    private DataGridRangeCoordinator? _rangeCoordinator;
    private DataGridGeneration? _rangeGeneration;
    private DataGridLocalFilterPlan? _localFilterPlan;
    private bool _isRangeAttached;
    private bool _rangeSourceEventsWired;

    private void SetItemsSource(IDataGridSource? value)
    {
        if (ReferenceEquals(_source, value))
        {
            return;
        }
        var initialQuery = Query;
        if (value is IDataGridLocalSource)
        {
            // Check all configured predicates before replacing the current source, including inactive filters.
            Dictionary<DataGridFieldId, DataGridFilterEvaluator>? evaluators = null;
            foreach (var column in ColumnsItemsInternal)
            {
                if (column.FilterEvaluator is { } evaluator && column.FieldId is { } id)
                {
                    evaluators ??= new();
                    if (!evaluators.TryAdd(id, evaluator))
                    {
                        EnsureSameEvaluator(id, evaluators[id], evaluator);
                    }
                }
            }
        }
        if (value != null)
        {
            foreach (var column in ColumnsItemsInternal)
            {
                if (column is { FieldId: { } field, PendingFilterValues: { Count: > 0 } values } &&
                    GetColumnFilter(initialQuery, field) is null && !column.IsAwaitingFilterEvaluator(value, field))
                {
                    initialQuery = WithFieldFilter(value, initialQuery, field, GetFilterValues(values));
                }
            }
        }
        var localFilters = ValidateRangeSourceScope(value, initialQuery, PageRequest, GroupExpansion);
        if (EditingRow is not null && !CommitEdit())
        {
            return;
        }

        CancelRowReorder();
        UnwireRangeSource(_source);
        _rangeGeneration = null;
        _rangeCoordinator?.CancelAndClear();
        ResetPageDetails();
        _rangeDetailsVisibility.Clear();
        UpdatePageDetailsState();
        _rangeMeasuredDetailsHeights.Clear();
        _rangeDetailsSlotHints.Clear();
        _pendingRangeNavigation = null;
        _rangeBringIntoViewIntent = checked(_rangeBringIntoViewIntent + 1);
        ClearRangePresentation(clearRows: true);
        _localFilterPlan = localFilters;
        SetAndRaise(ItemsSourceProperty, ref _source, value);
        if (IsColumnAutoGenerationEnabled)
        {
            AutoGenerateColumnsPrivate();
        }
        RefreshColumnSortCapabilities();
        SetSelectionState(DataGridSelectionState.Empty);
        SetAndRaise(CurrentRowKeyProperty, ref _currentRowKey, null);
        _rangeSelectionAnchorDataIndex = -1;
        ResetAppliedRangeState();

        if (_isRangeAttached && value != null)
        {
            WireRangeSource(value);
        }

        // Apply all selections supplied before ItemsSource as one query and one initial load.
        if (initialQuery != Query)
        {
            SetQuery(initialQuery, DataGridQueryChangeReason.FilterGesture);
            return;
        }
        if (!_isRangeAttached || value is null)
        {
            return;
        }
        try
        {
            BeginRangeLoad(isInvalidation: false);
        }
        catch (Exception exception)
        {
            SetRangeError(exception);
        }
    }

    private void AttachRangeSource()
    {
        if (_isRangeAttached)
        {
            return;
        }
        _isRangeAttached = true;
        _rangeCoordinator = new DataGridRangeCoordinator(RangeCacheCapacity);
        if (ItemsSource is null)
        {
            return;
        }
        try
        {
            WireRangeSource(ItemsSource);
            BeginRangeLoad(isInvalidation: false);
        }
        catch (Exception exception)
        {
            SetRangeError(exception);
        }
    }

    private void DetachRangeSource()
    {
        if (!_isRangeAttached)
        {
            return;
        }
        _isRangeAttached = false;
        _pendingRangeNavigation = null;
        _rangeBringIntoViewIntent = checked(_rangeBringIntoViewIntent + 1);
        UnwireRangeSource(ItemsSource);
        ClearRangePresentation(clearRows: true);
        _rangeGeneration = null;
        var coordinator = _rangeCoordinator;
        _rangeCoordinator = null;
        coordinator?.Dispose();
        SetDataLoadState(DataGridLoadState.Idle);
    }

    private void WireRangeSource(IDataGridSource source)
    {
        if (_rangeSourceEventsWired)
        {
            return;
        }
        source.Invalidated += HandleRangeSourceInvalidated;
        _rangeSourceEventsWired = true;
    }

    private void UnwireRangeSource(IDataGridSource? source)
    {
        if (!_rangeSourceEventsWired || source is null)
        {
            return;
        }
        source.Invalidated -= HandleRangeSourceInvalidated;
        _rangeSourceEventsWired = false;
    }

    private void HandleRangeSourceInvalidated(object? sender, EventArgs args)
    {
        if (sender is not IDataGridSource source)
        {
            return;
        }
        var moveRequest = _rangeMoveContext.Value;
        if (Dispatcher.UIThread.CheckAccess())
        {
            ApplyRangeSourceInvalidation(source, moveRequest);
            return;
        }
        var ownerReference = new WeakReference<DataGrid>(this);
        Dispatcher.UIThread.Post(() => ApplyRangeSourceInvalidation(ownerReference, source, moveRequest));
    }

    private static void ApplyRangeSourceInvalidation(
        WeakReference<DataGrid> ownerReference,
        IDataGridSource source,
        DataGridMoveRequest? moveRequest)
    {
        if (ownerReference.TryGetTarget(out var owner))
        {
            owner.ApplyRangeSourceInvalidation(source, moveRequest);
        }
    }

    private void ApplyRangeSourceInvalidation(IDataGridSource source, DataGridMoveRequest? moveRequest)
    {
        if (!_isRangeAttached || !ReferenceEquals(ItemsSource, source))
        {
            return;
        }
        CancelRowReorder();
        // After an invalidation the slot numbers change, so a navigation intent recorded against the old
        // slots no longer points at its original target.
        _pendingRangeNavigation = null;
        if (EditingRow is not null)
        {
            CancelEdit(DataGridEditingUnit.Row, raiseEvents: false);
            ResetEditingRow();
        }
        SetAndRaise(IsDataStaleProperty, ref _isDataStale, _rangeCoordinator?.AppliedSnapshot is not null);
        BeginRangeLoad(
            isInvalidation: true,
            CaptureRangeMutationAnchor(moveRequest));
    }

    private void BeginRangeLoad(
        bool isInvalidation,
        DataGridViewportAnchor? viewportAnchor = null)
    {
        if (!_isRangeAttached || ItemsSource is null || _rangeCoordinator is null)
        {
            return;
        }
        // A pending viewport request belongs to the previous generation of data. Interpreting it against the
        // slots of the new generation would place the new result at the old position.
        _pendingRangeViewport = null;
        var fallback = _rangeCoordinator.AppliedSnapshot;
        var generation = _rangeCoordinator.BeginGeneration(
            ItemsSource,
            Query,
            PageRequest,
            GroupExpansion,
            fallback,
            viewportAnchor,
            _localFilterPlan);
        _rangeGeneration = generation;
        SetAndRaise(LoadErrorProperty, ref _loadError, null);
        var viewport = viewportAnchor.HasValue && fallback is not null
            ? fallback.CommittedViewport
            : new DataGridDesiredViewport(
                0,
                GetInitialRangeVisibleCount(),
                0);
        var pendingTransition = _rangeCoordinator.EnsureViewportAsync(generation, viewport);
        if (pendingTransition.IsCompletedSuccessfully)
        {
            ApplyRangeTransition(
                generation,
                pendingTransition.Result,
                isInvalidation);
            return;
        }
        SetDataLoadState(fallback is null
            ? DataGridLoadState.Loading
            : DataGridLoadState.Refreshing);
        _ = ObserveRangeLoadAsync(
            new WeakReference<DataGrid>(this),
            generation,
            pendingTransition,
            isInvalidation);
    }

    private static async Task ObserveRangeLoadAsync(
        WeakReference<DataGrid> ownerReference,
        DataGridGeneration generation,
        ValueTask<DataGridPresentationTransition> pendingTransition,
        bool isInvalidation)
    {
        var transition = await pendingTransition.ConfigureAwait(false);
        if (Dispatcher.UIThread.CheckAccess())
        {
            ApplyRangeTransition(
                ownerReference,
                generation,
                transition,
                isInvalidation);
            return;
        }
        await Dispatcher.UIThread.InvokeAsync(
            () => ApplyRangeTransition(
                ownerReference,
                generation,
                transition,
                isInvalidation));
    }

    private static void ApplyRangeTransition(
        WeakReference<DataGrid> ownerReference,
        DataGridGeneration generation,
        DataGridPresentationTransition transition,
        bool isInvalidation)
    {
        if (ownerReference.TryGetTarget(out var owner))
        {
            owner.ApplyRangeTransition(generation, transition, isInvalidation);
        }
    }

    private void ApplyRangeTransition(
        DataGridGeneration generation,
        DataGridPresentationTransition transition,
        bool isInvalidation)
    {
        if (!_isRangeAttached ||
            !ReferenceEquals(_rangeGeneration, generation) ||
            !ReferenceEquals(ItemsSource, generation.Source))
        {
            return;
        }

        switch (transition.Kind)
        {
            case DataGridPresentationTransitionKind.Committed:
                AdoptRestartedRangeGeneration(generation);
                try
                {
                    ApplyRangeSnapshot(transition.Snapshot!, isInvalidation);
                }
                catch (Exception exception)
                {
                    SetRangeError(exception);
                }
                break;
            case DataGridPresentationTransitionKind.RolledBack:
                // After a rollback the old snapshot stays on display, so the scroll request falls back to
                // the position currently displayed.
                AbandonPendingRangeScroll();
                if (transition.Snapshot is { } fallback)
                {
                    RollBackRangeIntent(fallback);
                    ApplyRangeSnapshotMetadata(fallback);
                }
                SetAndRaise(LoadErrorProperty, ref _loadError, transition.Error);
                SetAndRaise(IsDataStaleProperty, ref _isDataStale, isInvalidation);
                SetDataLoadState(DataGridLoadState.Error);
                break;
            case DataGridPresentationTransitionKind.Redirected:
                ApplyRedirectedPageRequest(transition.RedirectedPageRequest!.Value, isInvalidation);
                break;
            case DataGridPresentationTransitionKind.Failed:
                SetRangeError(transition.Error!);
                break;
            case DataGridPresentationTransitionKind.Superseded:
                break;
            default:
                throw new InvalidOperationException(
                    $"Unknown presentation transition '{transition.Kind}'.");
        }
    }

    // When the coordinator restarts the same query as a new generation after the snapshot expired and
    // completes the commit, the grid adopts that new generation.
    private void AdoptRestartedRangeGeneration(DataGridGeneration committedGeneration)
    {
        if (_rangeCoordinator?.ActiveGeneration is { } active &&
            !ReferenceEquals(active, committedGeneration) &&
            ReferenceEquals(active.Source, committedGeneration.Source) &&
            active.QueryRevision == committedGeneration.QueryRevision &&
            active.SnapshotExpiryRestarts > committedGeneration.SnapshotExpiryRestarts)
        {
            _rangeGeneration = active;
        }
    }

    private void ApplyRangeSnapshot(
        DataGridPresentationSnapshot snapshot,
        bool isInvalidation)
    {
        var previousSnapshot = _rangePresentationIndex?.Snapshot;
        var committingGeneration = _rangeGeneration;
        if (previousSnapshot?.DataGeneration != snapshot.DataGeneration)
        {
            ResetPageDetails();
        }
        CommitRangePresentation(snapshot, committingGeneration?.ViewportAnchor);
        UpdatePageDetailsState();
        if (ReferenceEquals(_rangeGeneration, committingGeneration) && committingGeneration is not null)
        {
            // An anchor belongs to the atomic generation transition only. Reapplying it to
            // later viewport commits would fight explicit scrolling and cause cumulative drift.
            committingGeneration.ViewportAnchor = null;
        }
        TransitionSelectionForCommittedSnapshot(
            previousSnapshot,
            snapshot,
            isInvalidation);
        ReprojectCurrentCellForCommittedSnapshot(
            previousSnapshot,
            snapshot,
            isInvalidation);
        ApplyRangeSnapshotMetadata(snapshot);
        ApplyPendingRangeNavigation();
        SetAndRaise(LoadErrorProperty, ref _loadError, null);
        SetAndRaise(IsDataStaleProperty, ref _isDataStale, false);
        SetDataLoadState(DataGridLoadState.Ready);
        if (_rangeCoordinator is { } coordinator && _rangeGeneration is { } generation)
        {
            _ = ObserveRangePrefetchAsync(
                coordinator,
                generation,
                snapshot.CommittedViewport);
        }
    }

    private static async Task ObserveRangePrefetchAsync(
        DataGridRangeCoordinator coordinator,
        DataGridGeneration generation,
        DataGridDesiredViewport viewport)
    {
        try
        {
            await coordinator.PrefetchAsync(
                generation,
                viewport,
                generation.CancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception)
        {
            coordinator.RecordPrefetchFailure(generation, viewport, exception);
        }
    }

    private void ApplyRangeSnapshotMetadata(DataGridPresentationSnapshot snapshot)
    {
        SetAndRaise(AppliedQueryProperty, ref _appliedQuery, snapshot.Query);
        SetAndRaise(
            AppliedPageRequestProperty,
            ref _appliedPageRequest,
            snapshot.PageRequest);
        SetAndRaise(TotalItemCountProperty, ref _totalItemCount, snapshot.TotalDataCount);
        SetAndRaise(TotalEntryCountProperty, ref _totalEntryCount, snapshot.TotalEntryCount);
        SyncRangePaginationState();
    }

    private void ResetAppliedRangeState()
    {
        ClearRangePresentation(clearRows: true);
        SetAndRaise(AppliedQueryProperty, ref _appliedQuery, DataGridQuery.Empty);
        SetAndRaise(AppliedPageRequestProperty, ref _appliedPageRequest, null);
        SetAndRaise(LoadErrorProperty, ref _loadError, null);
        SetAndRaise(TotalItemCountProperty, ref _totalItemCount, 0);
        SetAndRaise(TotalEntryCountProperty, ref _totalEntryCount, 0);
        SetAndRaise(IsDataStaleProperty, ref _isDataStale, false);
        SetDataLoadState(DataGridLoadState.Idle);
    }

    private void SetRangeError(Exception exception)
    {
        AbandonPendingRangeScroll();
        SetAndRaise(LoadErrorProperty, ref _loadError, exception);
        SetDataLoadState(DataGridLoadState.Error);
    }

    private void SetDataLoadState(DataGridLoadState value)
    {
        SetAndRaise(LoadStateProperty, ref _dataLoadState, value);
        UpdateEffectiveIsOperating();
    }

    private void UpdateEffectiveIsOperating()
    {
        var value = IsOperating ||
                    LoadState == DataGridLoadState.Loading;
        SetAndRaise(
            EffectiveIsOperatingProperty,
            ref _effectiveIsOperating,
            value);
    }

    private void RefreshColumnSortCapabilities()
    {
        foreach (var column in ColumnsItemsInternal)
        {
            column.RefreshSortProjection();
        }
    }

    private DataGridLocalFilterPlan? CreateLocalFilterPlan(IDataGridSource source, DataGridQuery query)
    {
        if (source is not IDataGridLocalSource || query.Filters.IsEmpty)
        {
            return null;
        }

        DataGridLocalFilterPlan? plan = null;
        foreach (var filter in query.Filters)
        {
            if (filter.Operator != DataGridLocalFilterPlan.Operator.Id)
            {
                continue;
            }

            plan ??= new DataGridLocalFilterPlan();
            if (FindFilterEvaluator(filter.Field) is { } evaluator)
            {
                plan.Add(filter.Field, evaluator, DataGridColumn.GetFilterObjects(filter, source.Schema));
            }
            else if (ReferenceEquals(source, ItemsSource) && GetColumnFilter(filter.Field) == filter &&
                     _localFilterPlan?.TryGet(filter.Field, out var previous) == true)
            {
                // Removing a visual column leaves its active condition in the query.
                plan.Retain(filter.Field, previous);
            }
            else
            {
                throw new DataGridSourceContractException($"Field '{filter.Field}' requires a local filter evaluator.");
            }
        }
        return plan;
    }

    private DataGridLocalFilterPlan? ValidateRangeSourceScope(
        IDataGridSource? source,
        DataGridQuery query,
        DataGridPageRequest? pageRequest,
        DataGridGroupExpansion expansion)
    {
        if (source is null)
        {
            return null;
        }
        var request = new DataGridFetchRequest(
            query,
            pageRequest,
            expansion,
            new DataGridRange(0, source.Schema.PreferredRangeSize),
            null,
            0,
            0)
        {
            LocalFilters = CreateLocalFilterPlan(source, query)
        };
        DataGridSourceContractValidator.ValidateRequest(request, source.Schema);
        return request.LocalFilters;
    }

    private void ApplyRedirectedPageRequest(
        DataGridPageRequest pageRequest,
        bool isInvalidation)
    {
        if (PageRequest == pageRequest)
        {
            return;
        }
        SetPageRequestValue(pageRequest);
        _rangeDesiredOffset = 0;
        SyncRangePaginationState();
        BeginRangeLoad(isInvalidation);
    }
}

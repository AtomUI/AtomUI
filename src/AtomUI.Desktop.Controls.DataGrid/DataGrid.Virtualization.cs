using Avalonia.Controls;
using Avalonia.Threading;
using AtomUI.Utils;

namespace AtomUI.Desktop.Controls;

public partial class DataGrid
{
    private DataGridPresentationIndex? _rangePresentationIndex;
    private SparseHeightDeltaIndex? _rangeHeightIndex;
    private IDisposable? _rangeVisualPins;
    private double _rangeDesiredOffset;
    private DataGridDesiredViewport? _pendingRangeViewport;
    private bool _rangeViewportDispatchPending;
    private bool _committingRangePresentation;
    private int _rangeViewportCommitCount;
    private (int Slot, DataGridScrollAlignment Alignment, double Offset)? _pendingRowAlignment;
    private int _rangeMeasurementScrollDirection;
    private double _rangeMeasurementScrollTarget;

    internal bool IsRangePresentationActive =>
        ItemsSource is not null && _rangePresentationIndex is not null;

    internal int RangeWindowDataCount =>
        _rangePresentationIndex?.ChildCount ?? 0;

    internal int RangeCachePinCount => _rangeCoordinator?.CachePinCount ?? 0;

    internal int RangeCacheCount => _rangeCoordinator?.CacheCount ?? 0;

    internal int RangeActiveRequestCount => _rangeCoordinator?.ActiveRequestCount ?? 0;

    internal int RangeInFlightBlockCount => _rangeCoordinator?.InFlightBlockCount ?? 0;

    internal int RangeStaleCommitCount => _rangeCoordinator?.StaleCommitCount ?? 0;

    internal int RangeMeasuredHeightCount => _rangeHeightIndex?.MeasuredCount ?? 0;

    internal int RangeViewportCommitCount => _rangeViewportCommitCount;

    internal bool HasPendingRangeViewport =>
        _pendingRangeViewport.HasValue || _rangeViewportDispatchPending;

    internal void RequestRangeViewport(
        int firstVisibleSlot,
        int visibleCount,
        int scrollDirection)
    {
        if (firstVisibleSlot < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(firstVisibleSlot));
        }
        if (visibleCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(visibleCount));
        }
        if (scrollDirection is < -1 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(scrollDirection));
        }
        if (!_isRangeAttached ||
            _rangeCoordinator is null ||
            _rangeGeneration is null ||
            _rangePresentationIndex is null)
        {
            return;
        }
        if (EditingRow is not null && !CommitEdit())
        {
            return;
        }

        var totalEntryCount = _rangePresentationIndex.SlotCount;
        if (totalEntryCount == 0)
        {
            return;
        }
        var legalFirstSlot = Math.Min(firstVisibleSlot, totalEntryCount - 1);
        var legalVisibleCount = Math.Min(visibleCount, totalEntryCount - legalFirstSlot);
        _pendingRowAlignment = null;
        _rangeDesiredOffset = GetRangeOffset(legalFirstSlot);
        _rangeMeasurementScrollDirection = scrollDirection;
        _rangeMeasurementScrollTarget = _rangeDesiredOffset;
        QueueRangeViewport(new DataGridDesiredViewport(
            legalFirstSlot,
            legalVisibleCount,
            scrollDirection));
    }

    private bool QueueRangeScrollOffset(double requestedOffset, int scrollDirection)
    {
        if (_rangeHeightIndex is null || SlotCount == 0)
        {
            return false;
        }

        var legalOffset = Math.Clamp(requestedOffset, 0, RangeMaximumOffset);
        if (MathUtils.AreClose(legalOffset, _rangeDesiredOffset))
        {
            return false;
        }

        RequestRangeScrollOffset(legalOffset, scrollDirection);
        return true;
    }

    private void RequestRangeScrollOffset(double legalOffset, int scrollDirection)
    {
        _pendingRowAlignment = null;
        _rangeDesiredOffset = legalOffset;
        _rangeMeasurementScrollDirection = scrollDirection;
        _rangeMeasurementScrollTarget = legalOffset;
        var firstVisibleSlot = _rangeHeightIndex!.FindSlotAtOffset(legalOffset, SlotCount);
        var visibleCount = Math.Max(
            GetInitialRangeVisibleCount(),
            _rangePresentationIndex!.Snapshot.CommittedViewport.VisibleCount);
        visibleCount = Math.Min(visibleCount, SlotCount - firstVisibleSlot);
        QueueRangeViewport(new DataGridDesiredViewport(
            firstVisibleSlot,
            visibleCount,
            scrollDirection));
    }

    private double RangeMaximumOffset => Math.Max(0, GetRangeExtent() - CellsEstimatedHeight);

    // A taller viewport or a smaller total content height lowers the scroll maximum. RangeBase clamps the
    // scroll bar Value to the new maximum on its own, but the offset does not follow. The maximum is computed
    // in the scroll bar layout, so the offset is reconciled here; otherwise blank space as high as the drop
    // of the maximum remains after the last row. Only the part beyond the maximum is clamped, so a scroll
    // intent within the range is kept.
    private void ClampRangeOffsetToMaximum()
    {
        if (!IsRangePresentationActive || SlotCount == 0)
        {
            return;
        }

        if (MathUtils.GreaterThan(Math.Max(_verticalOffset, _rangeDesiredOffset), RangeMaximumOffset))
        {
            ReconcileCommittedRangeOffset(RangeMaximumOffset);
        }
    }

    // The single place where the vertical position lands: it applies the target offset to the committed viewport,
    // so that the displayed rows, _verticalOffset, _rangeDesiredOffset and the scroll bar share one truth.
    // - Target after the first displayed row: NegVerticalOffset, which is relative to the first displayed row,
    // is kept and the measure pass normalizes it forward.
    // - Target before the first displayed row but still inside the committed window: the displayed rows are
    // rebuilt from the slot that contains the target.
    // - Target before the committed window: the window start is displayed first, then a viewport that contains
    // the target is requested with the target.
    private void ReconcileCommittedRangeOffset(double offset)
    {
        var committedFirst = _rangePresentationIndex!.Snapshot.CommittedViewport.FirstVisibleIndex;
        var maximumOffset = RangeMaximumOffset;
        var target = Math.Clamp(offset, 0, maximumOffset);
        var windowStart = GetRangeOffset(committedFirst);
        if (MathUtils.LessThan(target, windowStart))
        {
            ApplyRangeVerticalOffset(Math.Min(windowStart, maximumOffset), committedFirst);
            RequestRangeScrollOffset(target, -1);
            return;
        }

        _rangeDesiredOffset = target;
        var displayedFirst = DisplayData.FirstScrollingSlot;
        if (displayedFirst > committedFirst &&
            MathUtils.LessThan(target, GetRangeOffset(displayedFirst)))
        {
            var firstSlot = Math.Max(committedFirst, _rangeHeightIndex!.FindSlotAtOffset(target, SlotCount));
            NegVerticalOffset = Math.Max(0, target - GetRangeOffset(firstSlot));
            SetVerticalOffset(target);
            // Displayed rows can only extend upwards through adjacent slots. When the new first row is not adjacent
            // to the rows on display, all of them are recycled first and the rows are rebuilt from the new first row.
            if (displayedFirst - firstSlot > 1)
            {
                ResetDisplayedRows();
            }
            UpdateDisplayedRows(firstSlot, CellsEstimatedHeight);
            return;
        }

        ApplyRangeVerticalOffset(target, displayedFirst >= committedFirst ? displayedFirst : committedFirst);
    }

    // A scroll intent (direction and target offset) belongs only to the scroll that raised it and to the height
    // space of that moment. After a full rebuild of the heights, a failed or rolled back load, or a new generation
    // of data, the old target is meaningless, and keeping it would push the offset into an unloaded area.
    private void ClearRangeScrollIntent()
    {
        _pendingRowAlignment = null;
        _rangeMeasurementScrollDirection = 0;
        _rangeMeasurementScrollTarget = 0;
    }

    // Abandons an unfinished scroll request: the desired offset falls back to the position currently
    // displayed, and the pending viewport request and the scroll intent are cleared with it.
    private void AbandonPendingRangeScroll()
    {
        _rangeDesiredOffset = _verticalOffset;
        _pendingRangeViewport = null;
        ClearRangeScrollIntent();
    }

    private void QueueRangeViewport(DataGridDesiredViewport viewport)
    {
        _pendingRangeViewport = viewport;
        if (_rangeViewportDispatchPending)
        {
            return;
        }

        _rangeViewportDispatchPending = true;
        var ownerReference = new WeakReference<DataGrid>(this);
        Dispatcher.UIThread.Post(
            () => ProcessPendingRangeViewport(ownerReference),
            DispatcherPriority.Input);
    }

    private static void ProcessPendingRangeViewport(WeakReference<DataGrid> ownerReference)
    {
        if (ownerReference.TryGetTarget(out var owner))
        {
            owner.ProcessPendingRangeViewport();
        }
    }

    private void ProcessPendingRangeViewport()
    {
        _rangeViewportDispatchPending = false;
        var viewport = _pendingRangeViewport;
        _pendingRangeViewport = null;
        if (!viewport.HasValue ||
            !_isRangeAttached ||
            _rangeCoordinator is null ||
            _rangeGeneration is null)
        {
            return;
        }

        var committed = _rangePresentationIndex?.Snapshot.CommittedViewport;
        if (committed.HasValue &&
            committed.Value.FirstVisibleIndex == viewport.Value.FirstVisibleIndex &&
            committed.Value.VisibleCount == viewport.Value.VisibleCount)
        {
            ApplyRangeOffsetWithinCommittedViewport();
            return;
        }

        BeginViewportRangeLoad(viewport.Value);
    }

    private double ResolveAlignedRangeOffset(double fallback)
    {
        // The first estimate can miss by several row borders. Resolve once against the measured window.
        var alignment = _pendingRowAlignment;
        _pendingRowAlignment = null;
        return alignment is { } request && request.Slot < SlotCount
            ? GetAlignedRowOffset(request.Slot, request.Alignment, request.Offset)
            : fallback;
    }

    private void ApplyRangeOffsetWithinCommittedViewport()
    {
        _pendingRowAlignment = null;
        ReconcileCommittedRangeOffset(_rangeDesiredOffset);
        ComputeScrollBarsLayout();
        InvalidateRowsMeasure(invalidateIndividualElements: false);
        InvalidateRowsArrange();
    }

    internal int GetInitialRangeVisibleCount()
    {
        var viewportHeight = RowsPresenterAvailableSize?.Height;
        if (!viewportHeight.HasValue ||
            !double.IsFinite(viewportHeight.Value) ||
            viewportHeight.Value <= 0)
        {
            viewportHeight = Bounds.Height;
        }
        if (!viewportHeight.HasValue ||
            !double.IsFinite(viewportHeight.Value) ||
            viewportHeight.Value <= 0)
        {
            viewportHeight = Height;
        }
        if (!viewportHeight.HasValue ||
            !double.IsFinite(viewportHeight.Value) ||
            viewportHeight.Value <= 0)
        {
            return 1;
        }
        var estimate = SparseHeightDeltaIndex.SafeAdd(GetRangeDefaultHeight(), RowSpacing);
        var visible = Math.Ceiling(viewportHeight.Value / estimate) + 1;
        return Math.Clamp((int)Math.Min(visible, int.MaxValue), 1, ItemsSource!.Schema.MaximumRangeSize);
    }

    internal DataGridSourceEntry GetCommittedRangeEntry(int slot)
    {
        if (_rangePresentationIndex is null)
        {
            throw new InvalidOperationException("No range presentation is committed.");
        }
        return _rangePresentationIndex.GetEntry(slot);
    }

    internal bool TryGetCommittedRangeEntry(int slot, out DataGridSourceEntry entry)
    {
        if (_rangePresentationIndex is not null)
        {
            return _rangePresentationIndex.TryGetEntry(slot, out entry);
        }
        entry = default;
        return false;
    }

    internal int GetCommittedRangeRowIndex(int slot)
    {
        var entry = GetCommittedRangeEntry(slot);
        if (entry.Kind != DataGridSourceEntryKind.Data)
        {
            return -1;
        }
        return entry.WindowDataIndex;
    }

    internal int GetCommittedRangeSlot(int windowDataIndex)
    {
        if (_rangePresentationIndex is null)
        {
            return -1;
        }
        return _rangePresentationIndex.FindSlotByWindowDataIndex(windowDataIndex) ?? -1;
    }

    internal int FindCommittedRangeSlot(object item) =>
        _rangePresentationIndex?.FindSlot(item) ?? -1;

    internal double GetRangeOffset(int slot)
    {
        if (_rangeHeightIndex is { } index)
        {
            return index.GetOffset(slot);
        }
        var height = GetRangeDefaultHeight();
        return RowSpacing == 0
            ? SparseHeightDeltaIndex.SafeMultiply(slot, height)
            : SparseHeightDeltaIndex.GetEstimatedOffset(slot, height, SparseHeightDeltaIndex.SafeAdd(height, RowSpacing));
    }

    internal double GetRangeExtent() => GetRangeOffset(SlotCount);

    internal double GetRangeHeight(int slot) =>
        _rangeHeightIndex?.GetHeight(slot) ??
        SparseHeightDeltaIndex.SafeAdd(GetRangeDefaultHeight(), GetSlotLeadingSpacing(slot));

    internal double GetSlotLeadingSpacing(int slot) =>
        RowSpacing == 0 || slot <= 0 ? 0 : _rangeHeightIndex?.GetLeadingSpacing(slot) ?? RowSpacing;

    private static bool StartsRangeGroup(
        DataGridPresentationIndex? presentation,
        SparseHeightDeltaIndex heightIndex,
        int slot)
    {
        if (slot <= 0 || presentation is null || presentation.Snapshot.Query.Groups.IsEmpty)
        {
            return false;
        }
        // A block boundary may hide the predecessor. Keep the last known boundary until it is loaded again.
        return presentation.TryGetEntry(slot - 1, out var predecessor)
            ? predecessor.Kind == DataGridSourceEntryKind.GroupHeader
            : heightIndex.StartsGroup(slot);
    }

    internal void RecordRangeMeasuredHeight(int slot, double height, DataGridHeightClass heightClass)
    {
        // A zero height can be reported transiently while a recycled element is
        // detached or before its first completed arrange. It is not a meaningful
        // row-height sample and SparseHeightDeltaIndex deliberately rejects it.
        if (_rangeHeightIndex is { } heightIndex && double.IsFinite(height) && height > 0)
        {
            var isData = heightClass.Kind == DataGridSourceEntryKind.Data;
            var startsGroup = RowSpacing > 0 && isData &&
                              StartsRangeGroup(_rangePresentationIndex, heightIndex, slot);
            var leadingSpacing = slot > 0 && isData && !startsGroup ? RowSpacing : 0;
            var spacingChanged = RowSpacing > 0 && heightIndex.GetLeadingSpacing(slot) != leadingSpacing;
            if (MathUtils.AreClose(heightIndex.GetContentHeight(slot), height) && !spacingChanged)
            {
                return;
            }

            DataGridViewportAnchor? anchor = null;
            if (!_committingRangePresentation &&
                _rangePresentationIndex is not null &&
                SlotCount > 0)
            {
                var candidate =
                    _rangePresentationIndex.CaptureFirstCompleteAnchor(_verticalOffset);
                // Measurements above the anchor and a gap directly before it can move its content.
                // Re-anchoring on any other measurement can promote the next row due to rounding.
                if (slot < candidate.FallbackSlot || (slot == candidate.FallbackSlot && spacingChanged))
                {
                    anchor = candidate;
                }
            }
            heightIndex.SetMeasuredHeight(slot, height, heightClass, startsGroup);
            if (anchor.HasValue && _rangePresentationIndex is not null)
            {
                var maximumOffset = RangeMaximumOffset;
                ReconcileCommittedRangeOffset(PreserveRangeScrollDirection(Math.Clamp(
                    _rangePresentationIndex.RestoreAnchor(anchor.Value),
                    0,
                    maximumOffset), maximumOffset));
            }
        }
    }

    private double PreserveRangeScrollDirection(double offset, double maximumOffset)
    {
        var directionalOffset = _rangeMeasurementScrollDirection switch
        {
            > 0 => Math.Max(offset, _rangeMeasurementScrollTarget),
            < 0 => Math.Min(offset, _rangeMeasurementScrollTarget),
            _ => offset
        };
        return Math.Clamp(directionalOffset, 0, maximumOffset);
    }

    private void BeginViewportRangeLoad(DataGridDesiredViewport viewport)
    {
        if (_rangeCoordinator is null || _rangeGeneration is null)
        {
            return;
        }
        SetAndRaise(LoadErrorProperty, ref _loadError, null);
        var pendingTransition = _rangeCoordinator.EnsureViewportAsync(_rangeGeneration, viewport);
        if (pendingTransition.IsCompletedSuccessfully)
        {
            ApplyRangeTransition(
                _rangeGeneration,
                pendingTransition.Result,
                isInvalidation: false);
            return;
        }
        SetDataLoadState(DataGridLoadState.Refreshing);
        _ = ObserveRangeLoadAsync(
            new WeakReference<DataGrid>(this),
            _rangeGeneration,
            pendingTransition,
            isInvalidation: false);
    }

    private void CommitRangePresentation(
        DataGridPresentationSnapshot snapshot,
        DataGridViewportAnchor? viewportAnchor = null)
    {
        var coordinator = _rangeCoordinator ??
                          throw new InvalidOperationException("The range coordinator is detached.");
        var isNewDataGeneration =
            _rangePresentationIndex?.Snapshot.DataGeneration != snapshot.DataGeneration;
        var defaultHeight = GetRangeDefaultHeight(
            snapshot,
            useDefaultRowHeightEstimate: isNewDataGeneration);
        var heightIndex = _rangeHeightIndex;
        if (heightIndex is null || isNewDataGeneration)
        {
            heightIndex = new SparseHeightDeltaIndex(defaultHeight, RowSpacing);
            if (isNewDataGeneration)
            {
                // The scroll intent and the desired offset belong to the height space of the replaced generation.
                // Whether a full commit or the reuse of an overlapping viewport follows, the intent is dropped first
                // and the desired offset is converted to the new height space by its position relative to the
                // committed first row (after a restart from an expired snapshot the viewport is still loaded by slot,
                // and without the conversion it would land on unloaded slots).
                ClearRangeScrollIntent();
                if (!viewportAnchor.HasValue && _rangeHeightIndex is { } previousHeights)
                {
                    var committedFirst = snapshot.CommittedViewport.FirstVisibleIndex;
                    var withinFirstRow = _rangeDesiredOffset - previousHeights.GetOffset(committedFirst);
                    _rangeDesiredOffset = heightIndex.GetOffset(committedFirst) +
                                          Math.Clamp(withinFirstRow, 0, heightIndex.GetHeight(committedFirst));
                }
            }
        }
        else
        {
            heightIndex.RebaseDefaultHeight(defaultHeight);
            var previousIndex = _rangePresentationIndex!;
            foreach (var previousBlock in previousIndex.Snapshot.Blocks)
            {
                if (!snapshot.Blocks.Any(nextBlock =>
                        nextBlock.Range.StartIndex == previousBlock.Range.StartIndex))
                {
                    var preservedDetailsHeights = new List<(int Slot, double Height, bool StartsGroup)>();
                    for (var offset = 0; offset < previousBlock.Entries.Length; offset++)
                    {
                        var entry = previousBlock.Entries[offset];
                        if (entry.Kind == DataGridSourceEntryKind.Data &&
                            _rangeDetailsVisibility.TryGetValue(entry.RowKey, out var isVisible) &&
                            isVisible)
                        {
                            var slot = checked(previousBlock.Range.StartIndex + offset);
                            preservedDetailsHeights.Add((
                                slot, heightIndex.GetContentHeight(slot), heightIndex.StartsGroup(slot)));
                        }
                    }
                    heightIndex.RemoveRange(
                        previousBlock.Range.StartIndex,
                        previousBlock.Entries.Length,
                        absorbIntoEstimator: true);
                    foreach (var preserved in preservedDetailsHeights)
                    {
                        heightIndex.SetMeasuredHeight(
                            preserved.Slot,
                            preserved.Height,
                            DataGridHeightClass.Data,
                            preserved.StartsGroup);
                    }
                }
            }
        }

        var nextIndex = new DataGridPresentationIndex(snapshot, heightIndex);
        SeedRangeDetailsHeights(nextIndex, heightIndex, preserveViewportAnchor: false);
        if (viewportAnchor.HasValue)
        {
            _rangeDesiredOffset = nextIndex.RestoreAnchor(viewportAnchor.Value);
        }
        var nextPins = coordinator.AcquireSnapshotPins(
            snapshot,
            DataGridRangeBlockPinReason.Realized);
        if (CanReuseCommittedRangeViewport(nextIndex, snapshot))
        {
            CommitOverlappingRangeViewport(nextIndex, snapshot, heightIndex, nextPins, viewportAnchor);
            return;
        }

        var staged = new List<(int Slot, Control Element)>(snapshot.CommittedViewport.VisibleCount);
        try
        {
            if (_rowsPresenter is not null &&
                ((RowsPresenterAvailableSize is { Height: > 0 } presenterSize &&
                  double.IsFinite(presenterSize.Height)) ||
                 (double.IsNaN(Height) && Bounds.Height <= 0)))
            {
                var endExclusive = checked(
                    snapshot.CommittedViewport.FirstVisibleIndex +
                    snapshot.CommittedViewport.VisibleCount);
                for (var slot = snapshot.CommittedViewport.FirstVisibleIndex;
                     slot < endExclusive;
                     slot++)
                {
                    staged.Add((slot, CreateRangeElement(nextIndex.GetEntry(slot), slot)));
                }
            }
        }
        catch
        {
            ReleaseStagedRangeElements(staged);
            nextPins.Dispose();
            throw;
        }

        if (isNewDataGeneration)
        {
            ResetRowHeightEstimateForDataGeneration();
        }
        var previousPins = _rangeVisualPins;
        UnloadElements(recycle: true);
        _rangePresentationIndex = nextIndex;
        _rangeHeightIndex = heightIndex;
        _rangeVisualPins = nextPins;
        SlotCount = nextIndex.SlotCount;
        VisibleSlotCount = nextIndex.SlotCount;
        IsEmptyDataSource = nextIndex.SlotCount == 0;
        DisplayData.PendingVerticalScrollHeight = 0;
        NegVerticalOffset = 0;
        AvailableSlotElementRoom = CellsEstimatedHeight;

        if (SlotCount == 0)
        {
            SetVerticalOffset(0);
        }
        else
        {
            ReconcileCommittedRangeOffset(viewportAnchor.HasValue
                ? nextIndex.RestoreAnchor(viewportAnchor.Value)
                : _rangeDesiredOffset);
            _committingRangePresentation = true;
            try
            {
                foreach (var element in staged)
                {
                    InsertDisplayedElement(
                        element.Slot,
                        element.Element,
                        wasNewlyAdded: false,
                        updateSlotInformation: true);
                }
            }
            finally
            {
                _committingRangePresentation = false;
            }
            // Measured row heights and the rebuild of the estimates while elements are inserted can change what the
            // offset means, so the offset is applied once more against the final heights.
            ReconcileCommittedRangeOffset(viewportAnchor.HasValue
                ? nextIndex.RestoreAnchor(viewportAnchor.Value)
                : ResolveAlignedRangeOffset(_rangeDesiredOffset));
            DisplayData.NumTotallyDisplayedScrollingElements =
                CalculateTotallyVisibleRangeElementCount(staged);
        }

        previousPins?.Dispose();
        DisplayData.FullyRecycleElements();
        _rangeViewportCommitCount = checked(_rangeViewportCommitCount + 1);
        ComputeScrollBarsLayout();
        InvalidateRowsMeasure(invalidateIndividualElements: false);
        InvalidateRowsArrange();
    }

    private bool CanReuseCommittedRangeViewport(
        DataGridPresentationIndex nextIndex,
        DataGridPresentationSnapshot nextSnapshot)
    {
        if (_rangePresentationIndex is not { } previousIndex ||
            previousIndex.Snapshot.DataGeneration != nextSnapshot.DataGeneration ||
            DisplayData.FirstScrollingSlot < 0 ||
            DisplayData.LastScrollingSlot < DisplayData.FirstScrollingSlot ||
            nextSnapshot.CommittedViewport.VisibleCount <= 0)
        {
            return false;
        }

        var nextFirst = nextSnapshot.CommittedViewport.FirstVisibleIndex;
        var nextLast = checked(nextFirst + nextSnapshot.CommittedViewport.VisibleCount - 1);
        var overlapFirst = Math.Max(DisplayData.FirstScrollingSlot, nextFirst);
        var overlapLast = Math.Min(DisplayData.LastScrollingSlot, nextLast);
        if (overlapFirst > overlapLast)
        {
            return false;
        }

        for (var slot = overlapFirst; slot <= overlapLast; slot++)
        {
            if (!previousIndex.TryGetEntry(slot, out var previousEntry) ||
                !nextIndex.TryGetEntry(slot, out var nextEntry) ||
                !CanReuseRangeElement(previousEntry, nextEntry))
            {
                return false;
            }
        }
        return true;
    }

    private static bool CanReuseRangeElement(
        DataGridSourceEntry previousEntry,
        DataGridSourceEntry nextEntry)
    {
        if (previousEntry.Kind != nextEntry.Kind)
        {
            return false;
        }
        return previousEntry.Kind switch
        {
            DataGridSourceEntryKind.Data =>
                previousEntry.RowKey == nextEntry.RowKey &&
                ReferenceEquals(previousEntry.Item, nextEntry.Item),
            DataGridSourceEntryKind.GroupHeader =>
                previousEntry.Group?.Key == nextEntry.Group?.Key,
            _ => false
        };
    }

    private void CommitOverlappingRangeViewport(
        DataGridPresentationIndex nextIndex,
        DataGridPresentationSnapshot snapshot,
        SparseHeightDeltaIndex heightIndex,
        IDisposable nextPins,
        DataGridViewportAnchor? viewportAnchor)
    {
        var nextFirst = snapshot.CommittedViewport.FirstVisibleIndex;
        var nextLast = checked(nextFirst + snapshot.CommittedViewport.VisibleCount - 1);
        // No measured re-anchoring takes place during a commit. Rows inserted above the displayed content push the
        // content down once their measured heights are known, so the content anchor is captured before the insertion
        // and its displacement is added to the target offset afterwards, which keeps the target on the same content.
        var contentAnchor = viewportAnchor.HasValue || DisplayData.FirstScrollingSlot < 0
            ? null
            : CaptureFirstCompleteRangeAnchor();
        var offsetBeforeInsertion = _verticalOffset;
        RemoveNonDisplayedRows(nextFirst, nextLast);

        var previousPins = _rangeVisualPins;
        _rangePresentationIndex = nextIndex;
        _rangeHeightIndex = heightIndex;
        _rangeVisualPins = nextPins;
        SlotCount = nextIndex.SlotCount;
        VisibleSlotCount = nextIndex.SlotCount;
        IsEmptyDataSource = nextIndex.SlotCount == 0;
        DisplayData.PendingVerticalScrollHeight = 0;
        AvailableSlotElementRoom = CellsEstimatedHeight;

        _committingRangePresentation = true;
        try
        {
            while (DisplayData.FirstScrollingSlot > nextFirst)
            {
                InsertDisplayedElement(
                    GetPreviousVisibleSlot(DisplayData.FirstScrollingSlot),
                    updateSlotInformation: true);
            }
            while (DisplayData.LastScrollingSlot < nextLast)
            {
                InsertDisplayedElement(
                    GetNextVisibleSlot(DisplayData.LastScrollingSlot),
                    updateSlotInformation: true);
            }
            AvailableSlotElementRoom = CellsEstimatedHeight;
            foreach (var element in DisplayData.GetScrollingElements())
            {
                AvailableSlotElementRoom -= GetDisplayedElementHeight(element);
            }
        }
        finally
        {
            _committingRangePresentation = false;
        }

        var targetOffset = viewportAnchor.HasValue
            ? nextIndex.RestoreAnchor(viewportAnchor.Value)
            : _rangeDesiredOffset;
        if (contentAnchor.HasValue)
        {
            targetOffset += nextIndex.RestoreAnchor(contentAnchor.Value) - offsetBeforeInsertion;
        }
        ReconcileCommittedRangeOffset(viewportAnchor.HasValue ? targetOffset : ResolveAlignedRangeOffset(targetOffset));

        DisplayData.NumTotallyDisplayedScrollingElements =
            CalculateTotallyVisibleRangeElementCount(
                DisplayData.GetScrollingElements()
                    .Select(element => (GetRangeElementSlot(element), element))
                    .ToList());
        previousPins?.Dispose();
        DisplayData.FullyRecycleElements();
        _rangeViewportCommitCount = checked(_rangeViewportCommitCount + 1);
        ComputeScrollBarsLayout();
        InvalidateRowsMeasure(invalidateIndividualElements: false);
        InvalidateRowsArrange();
    }

    private static int GetRangeElementSlot(Control element) => element switch
    {
        DataGridRow row => row.Slot,
        DataGridRowGroupHeader groupHeader => groupHeader.DisplaySlot,
        _ => -1
    };

    private Control CreateRangeElement(DataGridSourceEntry entry, int slot)
    {
        if (entry.Kind == DataGridSourceEntryKind.GroupHeader)
        {
            return GenerateRangeRowGroupHeader(entry.Group!, slot);
        }

        var row = DisplayData.GetUsedRow() ?? new DataGridRow();
        row.OwningGrid = this;
        row.RowKey = entry.RowKey;
        row.DataIndex = entry.DataIndex;
        row.IsRangeBacked = true;
        row.Index = entry.WindowDataIndex;
        row.Slot = slot;
        row.DataContext = entry.Item;
        row.BindOwningGridProperties(this);
        CompleteCellsCollection(row);
        NotifyLoadingRow(new DataGridRowEventArgs(row));
        row.ApplyState();
        return row;
    }

    private DataGridRowGroupHeader GenerateRangeRowGroupHeader(
        DataGridGroupEntry group,
        int slot)
    {
        EnsureRangeGroupMetrics(group.Level + 1);
        var header = DisplayData.GetUsedGroupHeader() ?? new DataGridRowGroupHeader();
        header.OwningGrid = this;
        header.SourceGroup = group;
        header.SourceSlot = slot;
        header.DataContext = group;
        header.Level = group.Level;
        header.PropertyName = group.Field.Value;
        if (RowGroupTheme is { } rowGroupTheme)
        {
            header.SetValue(ThemeProperty, rowGroupTheme, Avalonia.Data.BindingPriority.Template);
        }
        header.UpdateTitleElements();
        NotifyLoadingRowGroup(new DataGridRowGroupHeaderEventArgs(header));
        return header;
    }

    private void EnsureRangeGroupMetrics(int levelCount)
    {
        if (_rowGroupHeightsByLevel.Length >= levelCount)
        {
            return;
        }
        var heights = new double[levelCount];
        var indents = new double[levelCount];
        Array.Fill(heights, DefaultRowHeight);
        for (var level = 0; level < levelCount; level++)
        {
            indents[level] = DefaultRowGroupSublevelIndent * (level + 1);
        }
        Array.Copy(_rowGroupHeightsByLevel, heights, _rowGroupHeightsByLevel.Length);
        Array.Copy(RowGroupSublevelIndents, indents, RowGroupSublevelIndents.Length);
        _rowGroupHeightsByLevel = heights;
        RowGroupSublevelIndents = indents;
    }

    private int CalculateTotallyVisibleRangeElementCount(
        List<(int Slot, Control Element)> elements)
    {
        var available = CellsEstimatedHeight + NegVerticalOffset;
        var used = 0d;
        var count = 0;
        foreach (var element in elements)
        {
            used += GetDisplayedElementHeight(element.Element);
            if (used <= available)
            {
                count++;
            }
        }
        return count;
    }

    private static void ReleaseStagedRangeElements(List<(int Slot, Control Element)> elements)
    {
        foreach (var element in elements)
        {
            if (element.Element is DataGridRow row && row.OwningGrid is not null)
            {
                row.DetachFromDataGrid(recycle: false);
            }
            else if (element.Element is DataGridRowGroupHeader groupHeader)
            {
                groupHeader.DetachFromDataGrid();
            }
        }
    }

    private void ClearRangePresentation(bool clearRows)
    {
        if (_rangePresentationIndex is null && _rangeVisualPins is null)
        {
            return;
        }
        if (clearRows)
        {
            // Generated columns can be replaced before the next range arrives. Their old cell
            // coordinates become invalid with the slots, but the current row key survives a reattach.
            SetCurrentCellCore(-1, -1, commitEdit: false, endRowEdit: false, updateRangeCurrentKey: false);
            UnloadElements(recycle: false);
        }
        _rangeVisualPins?.Dispose();
        _rangeVisualPins = null;
        _rangePresentationIndex = null;
        _rangeHeightIndex = null;
        _rangeDesiredOffset = 0;
        ClearRangeScrollIntent();
        _pendingRangeViewport = null;
        SlotCount = 0;
        VisibleSlotCount = 0;
        IsEmptyDataSource = true;
        NegVerticalOffset = 0;
        SetVerticalOffset(0);
    }

    private void RestoreRangePresentationAfterTemplate()
    {
        if (IsRangePresentationActive &&
            _rowsPresenter is not null &&
            (DisplayData.NumDisplayedScrollingElements > 0 ||
             (double.IsNaN(Height) && Bounds.Height <= 0)))
        {
            CommitRangePresentation(_rangePresentationIndex!.Snapshot);
        }
    }

    private DataGridViewportAnchor? CaptureFirstCompleteRangeAnchor()
    {
        if (_rangePresentationIndex is null || SlotCount == 0)
        {
            return null;
        }
        return _rangePresentationIndex.CaptureFirstCompleteAnchor(_verticalOffset);
    }

    private DataGridViewportAnchor? CaptureRangeGroupAnchor(DataGridGroupKey key)
    {
        if (_rangePresentationIndex is null ||
            _rangePresentationIndex.FindSlot(key) is not { } slot)
        {
            return CaptureFirstCompleteRangeAnchor();
        }
        return _rangePresentationIndex.CaptureAnchorAtSlot(slot, _verticalOffset);
    }

    private void RebaseRangeHeightIndex(bool discardMeasuredDataHeights)
    {
        if (_rangeHeightIndex is null || _rangePresentationIndex is null)
        {
            return;
        }
        // Inserting elements during a commit also triggers a rebuild. The displayed rows are incomplete at that
        // moment, so no anchor is captured from them; the desired offset is only converted to the new height space
        // by its relative position inside its slot, and the offset is applied when the commit ends.
        var committing = _committingRangePresentation;
        var anchor = committing ? null : CaptureFirstCompleteRangeAnchor();
        var desiredSlot = SlotCount > 0 ? _rangeHeightIndex.FindSlotAtOffset(_rangeDesiredOffset, SlotCount) : 0;
        var desiredWithinSlot = _rangeDesiredOffset - _rangeHeightIndex.GetOffset(desiredSlot);
        if (discardMeasuredDataHeights)
        {
            _rangeHeightIndex.RemoveHeightClass(DataGridHeightClass.Data);
        }
        _rangeHeightIndex.RebaseGeometry(
            GetRangeDefaultHeight(_rangePresentationIndex.Snapshot), RowSpacing);
        // After a full rebuild the height space has changed, so an old scroll target can no longer take part
        // in the anchor restoration.
        ClearRangeScrollIntent();
        if (committing)
        {
            _rangeDesiredOffset = _rangeHeightIndex.GetOffset(desiredSlot) +
                                  Math.Clamp(desiredWithinSlot, 0, _rangeHeightIndex.GetHeight(desiredSlot));
            return;
        }
        if (!anchor.HasValue)
        {
            return;
        }
        ReconcileCommittedRangeOffset(_rangePresentationIndex.RestoreAnchor(anchor.Value));
    }

    private void SeedRangeDetailsHeights(
        DataGridPresentationIndex presentation,
        SparseHeightDeltaIndex heightIndex,
        bool preserveViewportAnchor)
    {
        if (_pageDetailsDefault.HasValue || RowDetailsVisibilityMode == DataGridRowDetailsVisibilityMode.Visible ||
            !double.IsFinite(RowDetailsHeightEstimate) ||
            RowDetailsHeightEstimate <= 0)
        {
            return;
        }

        var snapshot = presentation.Snapshot;
        var anchor = preserveViewportAnchor ? CaptureFirstCompleteRangeAnchor() : null;
        var baseHeight = GetRangeBaseRowHeight();
        var changed = false;
        foreach (var block in snapshot.Blocks)
        {
            for (var offset = 0; offset < block.Entries.Length; offset++)
            {
                var entry = block.Entries[offset];
                if (entry.Kind != DataGridSourceEntryKind.Data ||
                    !_rangeDetailsVisibility.TryGetValue(entry.RowKey, out var isVisible) ||
                    !isVisible)
                {
                    continue;
                }

                _rangeDetailsSlotHints[entry.RowKey] = (
                    snapshot.DataGeneration,
                    checked(block.Range.StartIndex + offset));
            }
        }

        foreach (var state in _rangeDetailsVisibility)
        {
            if (!state.Value ||
                !_rangeDetailsSlotHints.TryGetValue(state.Key, out var hint) ||
                (hint.DataGeneration != snapshot.DataGeneration &&
                 (hint.DataGeneration != 0 ||
                  !snapshot.Query.Groups.IsEmpty ||
                  snapshot.PageRequest is not null)) ||
                hint.Slot < 0 ||
                hint.Slot >= snapshot.TotalEntryCount)
            {
                continue;
            }

            var detailsHeight = _rangeMeasuredDetailsHeights.TryGetValue(
                state.Key,
                out var measuredDetailsHeight)
                ? measuredDetailsHeight
                : RowDetailsHeightEstimate;
            var targetHeight = SparseHeightDeltaIndex.SafeAdd(baseHeight, detailsHeight);
            if (heightIndex.TryGetMeasuredHeight(hint.Slot, out var currentHeight) &&
                MathUtils.GreaterThanOrClose(currentHeight, targetHeight))
            {
                continue;
            }
            heightIndex.SetMeasuredHeight(
                hint.Slot,
                targetHeight,
                DataGridHeightClass.Data,
                StartsRangeGroup(presentation, heightIndex, hint.Slot));
            changed = true;
        }

        if (!changed || !anchor.HasValue || _rangePresentationIndex is null)
        {
            return;
        }
        // After the details heights are written in bulk the height space has changed, so an old scroll target
        // can no longer take part in the anchor restoration.
        ClearRangeScrollIntent();
        ReconcileCommittedRangeOffset(_rangePresentationIndex.RestoreAnchor(anchor.Value));
    }

    private void ApplyRangeVerticalOffset(double offset, int firstVisibleSlot)
    {
        NegVerticalOffset = Math.Max(0, offset - GetRangeOffset(firstVisibleSlot));
        SetVerticalOffset(offset);
    }

    private double GetRangeBaseRowHeight()
    {
        if (!double.IsNaN(RowHeight) && double.IsFinite(RowHeight) && RowHeight > 0)
        {
            return RowHeight;
        }
        return double.IsFinite(RowHeightEstimate) && RowHeightEstimate > 0
            ? RowHeightEstimate
            : DefaultRowHeight;
    }

    private double GetRangeDefaultHeight(
        DataGridPresentationSnapshot? snapshot = null,
        bool useDefaultRowHeightEstimate = false)
    {
        var baseHeight = useDefaultRowHeightEstimate && double.IsNaN(RowHeight)
            ? DefaultRowHeight
            : GetRangeBaseRowHeight();
        if ((_pageDetailsDefault != true && RowDetailsVisibilityMode != DataGridRowDetailsVisibilityMode.Visible) ||
            !double.IsFinite(RowDetailsHeightEstimate) ||
            RowDetailsHeightEstimate <= 0)
        {
            return baseHeight;
        }

        snapshot ??= _rangePresentationIndex?.Snapshot;
        if (snapshot is null)
        {
            return Query.Groups.IsEmpty
                ? SparseHeightDeltaIndex.SafeAdd(baseHeight, RowDetailsHeightEstimate)
                : baseHeight;
        }
        if (snapshot.TotalEntryCount == 0 || snapshot.WindowDataCount == 0)
        {
            return baseHeight;
        }
        var totalDetailsHeight = SparseHeightDeltaIndex.SafeMultiply(
            snapshot.WindowDataCount,
            RowDetailsHeightEstimate);
        return SparseHeightDeltaIndex.SafeAdd(
            baseHeight,
            totalDetailsHeight / snapshot.TotalEntryCount);
    }
}

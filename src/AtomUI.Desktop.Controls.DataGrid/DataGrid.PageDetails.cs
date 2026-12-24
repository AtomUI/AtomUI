using Avalonia;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

public partial class DataGrid
{
    /// <summary>
    /// Identifies the <see cref="IsPageDetailsExpanded" /> property.
    /// </summary>
    public static readonly DirectProperty<DataGrid, bool?> IsPageDetailsExpandedProperty =
        AvaloniaProperty.RegisterDirect<DataGrid, bool?>(nameof(IsPageDetailsExpanded), grid => grid.IsPageDetailsExpanded);

    private bool? _isPageDetailsExpanded = false;
    private bool? _pageDetailsDefault;
    private readonly HashSet<DataGridRowKey> _pageDetailsExceptions = [];

    /// <summary>
    /// Whether the current page has all details expanded in manual mode. Null indicates a mixed selection.
    /// </summary>
    public bool? IsPageDetailsExpanded => _isPageDetailsExpanded;

    /// <summary>
    /// Raised when the aggregate expansion state of the current page changes.
    /// </summary>
    public event EventHandler? PageDetailsChanged;

    /// <summary>
    /// Expands or collapses the details of data rows on the current page in manual mode. The template must
    /// match the row. Group headers and other pages are unaffected. Offscreen details are created on demand.
    /// </summary>
    public void SetPageDetailsExpanded(bool expanded)
    {
        if (RowDetailsVisibilityMode != DataGridRowDetailsVisibilityMode.Collapsed ||
            RowDetailsTemplate == null || _rangePresentationIndex?.Snapshot.WindowDataCount is not > 0 ||
            (_pageDetailsDefault == expanded && _pageDetailsExceptions.Count == 0))
        {
            return;
        }

        // A page can be much larger than the cached range. Store its default and only the exceptions by key.
        if (!_pageDetailsDefault.HasValue)
        {
            RetirePageOverrides();
        }
        _pageDetailsDefault = expanded;
        _pageDetailsExceptions.Clear();
        RebaseRangeHeightIndex(discardMeasuredDataHeights: true);
        foreach (var row in DisplayData.GetScrollingRows().OfType<DataGridRow>().ToArray())
        {
            if (row.OwningGrid != this || row.Index < 0)
            {
                continue;
            }
            var visible = GetRowDetailsVisibility(row.Index);
            if (row.IsDetailsVisible != visible)
            {
                row.SetDetailsVisibilityInternal(visible, raiseNotification: true, animate: false);
            }
        }
        InvalidateRowsMeasure(invalidateIndividualElements: false);
        InvalidateMeasure();
        UpdatePageDetailsState();
    }

    private void RetirePageOverrides()
    {
        if (_rangePresentationIndex is not { } presentation || _rangeDetailsVisibility.Count == 0)
        {
            return;
        }

        // A page command supersedes manual choices on that page, including rows already evicted from its cache.
        // Keep the manual choices for other pages intact.
        var generation = presentation.Snapshot.DataGeneration;
        foreach (var key in _rangeDetailsVisibility.Keys.ToArray())
        {
            if (presentation.FindSlot(key) is not null ||
                (_rangeDetailsSlotHints.TryGetValue(key, out var hint) && hint.DataGeneration == generation))
            {
                _rangeDetailsVisibility.Remove(key);
                _rangeDetailsSlotHints.Remove(key);
                _rangeMeasuredDetailsHeights.Remove(key);
            }
        }
    }

    private void ResetPageDetails()
    {
        _pageDetailsDefault = null;
        _pageDetailsExceptions.Clear();
    }

    private bool IsPageDetailVisible(DataGridRowKey key, object? item)
    {
        return _pageDetailsDefault is { } expanded && expanded != _pageDetailsExceptions.Contains(key) &&
               RowDetailsTemplate?.Match(item) == true;
    }

    private void UpdatePageDetailsState()
    {
        bool? state = false;
        if (RowDetailsVisibilityMode == DataGridRowDetailsVisibilityMode.Collapsed &&
            _rangePresentationIndex?.Snapshot is { WindowDataCount: > 0 } snapshot &&
            RowDetailsTemplate is { } template &&
            (_pageDetailsDefault.HasValue || _rangeDetailsVisibility.Count > 0))
        {
            state = ComputePageDetailsState(snapshot, template);
        }
        if (SetAndRaise(IsPageDetailsExpandedProperty, ref _isPageDetailsExpanded, state))
        {
            PageDetailsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private bool? ComputePageDetailsState(DataGridPresentationSnapshot snapshot, IDataTemplate template)
    {
        var expanded = _pageDetailsDefault == true;
        var changes = _pageDetailsExceptions.Count;
        if (_pageDetailsDefault == false && changes == 0)
        {
            return false;
        }

        // Uncached rows keep the page default. Known template misses count on neither side.
        var eligible = snapshot.WindowDataCount;
        bool? firstVisible = null;
        foreach (var block in snapshot.Blocks)
        {
            foreach (var entry in block.Entries)
            {
                if (entry.Kind != DataGridSourceEntryKind.Data)
                {
                    continue;
                }
                var exception = _pageDetailsExceptions.Contains(entry.RowKey);
                if (!template.Match(entry.Item))
                {
                    eligible--;
                    if (exception)
                    {
                        changes--;
                    }
                    continue;
                }

                if (expanded && changes == 0)
                {
                    return true;
                }
                if (!_pageDetailsDefault.HasValue && _rangeDetailsVisibility.GetValueOrDefault(entry.RowKey))
                {
                    exception = true;
                    changes++;
                }

                var visible = expanded != exception;
                if (firstVisible.HasValue && firstVisible.Value != visible)
                {
                    return null;
                }
                firstVisible = visible;
            }
        }
        var open = expanded ? eligible - changes : changes;
        return open <= 0 ? false : open == eligible ? true : null;
    }
}

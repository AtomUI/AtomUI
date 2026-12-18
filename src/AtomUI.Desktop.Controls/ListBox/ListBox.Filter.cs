using System.Collections.Specialized;
using AtomUI.Controls.Data;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

public partial class ListBox
{
    private enum FilterPass { Idle, Evaluating, Restart }

    private List<bool>? _matches;
    private FilterPass _filterPass;
    private int _lastPresentedIndex = -1;
    private string? _highlightQuery;

    private void UpdateFilter(NotifyCollectionChangedEventArgs? change = null, FilterPosition? changedItem = null)
    {
        if (_filterPass != FilterPass.Idle)
        {
            _filterPass = FilterPass.Restart;
            if (change is not null)
            {
                StopLiveFiltering();
            }
            return;
        }

        var publishedCount = _filterResultCount;
        var publishedActive = _isFiltering;
        try
        {
            do
            {
                _filterPass = FilterPass.Evaluating;
                if (!this.IsAttachedToVisualTree() || Filter is not { } filter || FilterValue is not { } query)
                {
                    StopLiveFiltering();
                    _matches = null;
                    PublishFilter(false, 0, change, ref publishedActive, ref publishedCount);
                    continue;
                }

                UpdateLiveFiltering(change);
                var selector = FilterValueSelector;
                bool Matches(object? item)
                {
                    if (item is null)
                    {
                        return false;
                    }
                    var content = item is ListBoxItem row ? row.Content : item;
                    var value = selector is not null ? selector(content)
                        : content is IListItemData data ? data.Content?.ToString() : content;
                    return filter.Filter(value, query);
                }

                var count = FilterResultCount;
                if (_matches is not null && changedItem is not null)
                {
                    var match = Matches(changedItem.Item);
                    for (var slot = changedItem; slot is not null && _filterPass == FilterPass.Evaluating; slot = slot.Next)
                    {
                        if (_matches[slot.Index] != match)
                        {
                            _matches[slot.Index] = match;
                            count += match ? 1 : -1;
                        }
                    }
                }
                else if (_matches is null || change is null || !TryUpdateMatches(change, Matches, ref count))
                {
                    change = null;
                    var matches = new List<bool>(ItemCount);
                    count = 0;
                    for (var i = 0; i < ItemCount && _filterPass == FilterPass.Evaluating; i++)
                    {
                        var match = Matches(Items[i]);
                        matches.Add(match);
                        if (match)
                        {
                            count++;
                        }
                    }
                    if (_filterPass == FilterPass.Evaluating)
                    {
                        _matches = matches;
                    }
                }
                if (_filterPass == FilterPass.Evaluating)
                {
                    PublishFilter(true, count, change, ref publishedActive, ref publishedCount);
                }
                // A selector or observer can change the query or source synchronously. The next pass
                // needs all slots of the new source, regardless of the original collection notification.
                change = null;
                changedItem = null;
            }
            while (_filterPass == FilterPass.Restart);
        }
        catch
        {
            // The source can already have changed, even for a same-size replacement. The next
            // notification must rebuild every slot before it can apply another incremental edit.
            _matches = null;
            throw;
        }
        finally
        {
            _filterPass = FilterPass.Idle;
        }
    }

    private bool TryUpdateMatches(NotifyCollectionChangedEventArgs change, Func<object?, bool> matches, ref int count)
    {
        var results = _matches!;
        var removed = change.OldItems?.Count ?? 0;
        var added = change.NewItems?.Count ?? 0;
        var oldIndex = change.OldStartingIndex;
        var newIndex = change.NewStartingIndex;
        if (change.Action == NotifyCollectionChangedAction.Reset ||
            results.Count - removed + added != ItemCount ||
            (removed > 0 && (oldIndex < 0 || oldIndex > results.Count - removed)) ||
            (added > 0 && (newIndex < 0 || newIndex > results.Count - removed)))
        {
            return false;
        }

        if (change.Action == NotifyCollectionChangedAction.Move)
        {
            var moved = results.GetRange(oldIndex, removed);
            results.RemoveRange(oldIndex, removed);
            results.InsertRange(newIndex, moved);
            return true;
        }

        // Evaluate user callbacks before changing the committed slot map. Reentrant changes restart with
        // a full pass; a failing selector cannot leave half a replacement in the cache.
        var inserted = added == 0 ? Array.Empty<bool>() : new bool[added];
        for (var i = 0; i < added; i++)
        {
            inserted[i] = matches(change.NewItems![i]);
            if (_filterPass == FilterPass.Restart)
            {
                return true;
            }
            if (inserted[i])
            {
                count++;
            }
        }
        for (var i = 0; i < removed; i++)
        {
            if (results[oldIndex + i])
            {
                count--;
            }
        }
        if (removed > 0)
        {
            results.RemoveRange(oldIndex, removed);
        }
        if (added > 0)
        {
            results.InsertRange(newIndex, inserted);
        }
        return true;
    }

    private void PublishFilter(bool active, int count, NotifyCollectionChangedEventArgs? change,
                               ref bool publishedActive, ref int publishedCount)
    {
        _filterResultCount = count;
        _isFiltering = active;
        _highlightQuery = active ? FilterValue?.ToString() : null;
        RefreshRowPresentation(change);
        if (_filterPass != FilterPass.Restart && change is null)
        {
            OnFilterRefreshed();
        }

        if (_filterPass != FilterPass.Restart && publishedActive != active)
        {
            var previous = publishedActive;
            publishedActive = active;
            RaisePropertyChanged(IsFilteringProperty, previous, active);
        }
        if (_filterPass != FilterPass.Restart && publishedCount != count)
        {
            var previous = publishedCount;
            publishedCount = count;
            RaisePropertyChanged(FilterResultCountProperty, previous, count);
        }
    }

    /// <summary>
    /// Runs after the refreshed filter projection has been published.
    /// </summary>
    private protected virtual void OnFilterRefreshed()
    {
    }

    private void RefreshRowPresentation(NotifyCollectionChangedEventArgs? change = null)
    {
        _lastPresentedIndex = IsUnmatchedItemHidden && _matches is not null
            ? _matches.LastIndexOf(true)
            : ItemCount - 1;
        ConfigureEmptyIndicator();
        foreach (var child in GetRealizedContainers())
        {
            if (child is ListBoxItem row)
            {
                // The virtualizing panel changes indices after CollectionChanged. Rows that
                // move keep their match until ContainerIndexChangedOverride supplies the new slot.
                var index = IndexFromContainer(row);
                if (change is null || change.Action == NotifyCollectionChangedAction.Reset)
                {
                    ApplyRowPresentation(row, index);
                }
                else
                {
                    row.IsSplitLineVisible = IsBorderless || index != _lastPresentedIndex;
                }
                if (_filterPass == FilterPass.Restart)
                {
                    break;
                }
            }
        }
    }

    private void ApplyRowPresentation(ListBoxItem row, int index)
    {
        var active = _matches is not null && (uint)index < (uint)_matches.Count;
        var matched = active && _matches![index];
        row.IsSplitLineVisible = IsBorderless || index != _lastPresentedIndex;
        row.SetFilterState(matched ? _highlightQuery : null, active && !matched && IsUnmatchedItemHidden);
    }

    private bool IsItemHiddenByFilter(int index) =>
        IsUnmatchedItemHidden && _matches is not null && (uint)index < (uint)_matches.Count && !_matches[index];
}

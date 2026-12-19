using System.Collections;
using System.Collections.Specialized;
using AtomUI.Controls;
using Avalonia;

namespace AtomUI.Desktop.Controls;

public partial class Select
{
    private void HandleOptionsSourcePropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        var source = change.GetNewValue<IEnumerable<ISelectOption>?>();
        var revision = _selectionRevision;
        var mode = Mode;
        ++_sourceReplacementDepth;
        try
        {
            // SetItemsSource publishes the removal and addition separately. Reconcile the new source once
            // it is installed; ordinary edits made later, including in a Form callback, remain incremental.
            if (!Options.IsReadOnly)
            {
                Options.Clear();
            }
            if (!ReferenceEquals(OptionsSource, source))
            {
                return;
            }
            Options.SetItemsSource(source);
        }
        finally
        {
            --_sourceReplacementDepth;
        }
        if (!ReferenceEquals(OptionsSource, source))
        {
            return;
        }

        ++_candidateUpdateDepth;
        try
        {
            RebuildEffectiveOptions();
            RemoveShadowedDynamicOptions();
        }
        finally
        {
            --_candidateUpdateDepth;
        }

        if (revision == _selectionRevision && mode == Mode && ReferenceEquals(OptionsSource, source))
        {
            RemapSelection();
        }
        if (ReferenceEquals(OptionsSource, source))
        {
            SyncSelectionToCandidateList();
            if (!IsCommittingOptions(source))
            {
                RefreshQuery();
            }
        }
    }

    private void RemapSelection()
    {
        if (Mode == SelectMode.Single)
        {
            SelectedOption = FindReplacement(SelectedOption) ?? FindDefaultOptions().FirstOrDefault();
            return;
        }

        var next = new List<ISelectOption>();
        if (SelectedOptions is { Count: > 0 } selected)
        {
            // Reserve surviving instances first. Each remaining source entry can replace one old selection,
            // including when several distinct options share the same key.
            var retained = new HashSet<ISelectOption>(selected, ReferenceEqualityComparer.Instance);
            retained.IntersectWith(Options.OfType<ISelectOption>());
            var replacements = new Dictionary<(EntityKey? Key, string? Content), Queue<ISelectOption>>();
            foreach (var option in selected)
            {
                if (!retained.Contains(option) && BuildOptionIdentity(option) is { } key)
                {
                    replacements.TryAdd(key, new Queue<ISelectOption>());
                }
            }
            if (replacements.Count > 0)
            {
                foreach (var option in Options.OfType<ISelectOption>())
                {
                    if (!retained.Contains(option) && BuildOptionIdentity(option) is { } key &&
                        replacements.TryGetValue(key, out var matches))
                    {
                        matches.Enqueue(option);
                    }
                }
            }
            foreach (var option in selected)
            {
                if (retained.Contains(option))
                {
                    next.Add(option);
                }
                else if (BuildOptionIdentity(option) is { } key && replacements.TryGetValue(key, out var matches) &&
                         matches.TryDequeue(out var replacement))
                {
                    next.Add(replacement);
                }
                else if (Mode == SelectMode.Tags && option.IsDynamicAdded)
                {
                    next.Add(option);
                }
            }
        }
        if (next.Count == 0)
        {
            next.AddRange(FindDefaultOptions());
        }
        if (next.Count == 0 && SelectedOptions is { Count: > 0 })
        {
            SelectedOptions = null;
        }
        else
        {
            SetSelectedOptionsIfChanged(next);
        }
    }

    private ISelectOption? FindReplacement(ISelectOption? option)
    {
        if (option is null)
        {
            return null;
        }
        var identity = BuildOptionIdentity(option);
        ISelectOption? match = null;
        foreach (var item in Options)
        {
            if (ReferenceEquals(item, option))
            {
                return option;
            }
            if (identity is not null && match is null && item is ISelectOption candidate && BuildOptionIdentity(candidate) == identity)
            {
                match = candidate;
            }
        }
        return match;
    }

    private static (EntityKey? Key, string? Content)? BuildOptionIdentity(ISelectOption option)
    {
        // An explicit key, even an empty one, must not match an unkeyed option with the same text.
        if (option.ItemKey is { } key)
        {
            return (key, null);
        }
        return option.Content?.ToString() is { } content ? (null, content) : null;
    }

    private IEnumerable<ISelectOption> FindDefaultOptions()
    {
        if (DefaultValues is null)
        {
            yield break;
        }
        foreach (var value in DefaultValues)
        {
            foreach (var option in Options.OfType<ISelectOption>())
            {
                if (OptionEqualByValue(value, option))
                {
                    yield return option;
                }
            }
            if (Mode == SelectMode.Single)
            {
                yield break;
            }
        }
    }

    private void ConfigureDefaultValues()
    {
        if (Mode == SelectMode.Single && SelectedOption is null)
        {
            SelectedOption = FindDefaultOptions().FirstOrDefault();
        }
        else if (Mode != SelectMode.Single && SelectedOptions is not { Count: > 0 })
        {
            SetSelectedOptionsIfChanged(FindDefaultOptions().ToList());
        }
    }

    private void HandleOptionsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs change)
    {
        if (_sourceReplacementDepth != 0)
        {
            return;
        }

        var userCount = _effectiveOptions.Count - _runtimeDynamicOptions.Count;
        var oldItems = change.Action switch
        {
            NotifyCollectionChangedAction.Reset => _effectiveOptions.Take(userCount).ToArray(),
            NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace => change.OldItems?.OfType<ISelectOption>().ToArray(),
            _ => null
        };

        ++_candidateUpdateDepth;
        try
        {
            ApplyOptionsChange(change, userCount);
            RemoveShadowedDynamicOptions();
        }
        finally
        {
            --_candidateUpdateDepth;
        }

        var revision = _selectionRevision;
        HashSet<ISelectOption>? departed = null;
        if (oldItems is { Length: > 0 } && (SelectedOption is not null || SelectedOptions is { Count: > 0 }))
        {
            departed = new HashSet<ISelectOption>(oldItems, ReferenceEqualityComparer.Instance);
            departed.ExceptWith(Options.OfType<ISelectOption>());
        }
        if (Mode == SelectMode.Single && SelectedOption is { } single && departed?.Contains(single) == true)
        {
            SelectedOption = null;
        }
        else if (Mode != SelectMode.Single && SelectedOptions is { Count: > 0 } selected &&
                 (departed is { Count: > 0 } || (Mode == SelectMode.Tags && selected.Any(option => option.IsDynamicAdded))))
        {
            var next = new List<ISelectOption>(selected.Count);
            foreach (var option in selected)
            {
                if (Mode == SelectMode.Tags && option.IsDynamicAdded)
                {
                    next.Add(FindReplacement(option) ?? option);
                }
                else if (departed?.Contains(option) != true)
                {
                    next.Add(option);
                }
            }
            SetSelectedOptionsIfChanged(next);
        }

        // Existing entry selections follow source indices across inserts and moves. Only new entries that
        // were already selected by the caller (or a reset that discarded entry identities) need projection.
        if (revision == _selectionRevision &&
            (change.Action == NotifyCollectionChangedAction.Reset || IncludesSelectedOption(change.NewItems)))
        {
            SyncSelectionToCandidateList();
        }
        _candidateList?.ClearActiveCandidateIfUnavailable();
    }

    private bool IncludesSelectedOption(IList? items)
    {
        if (items is null)
        {
            return false;
        }
        if (Mode == SelectMode.Single)
        {
            return SelectedOption is not null && items.Cast<object?>().Contains(SelectedOption, ReferenceEqualityComparer.Instance);
        }
        return SelectedOptions is { Count: > 0 } selected &&
               items.OfType<ISelectOption>().Intersect(selected, ReferenceEqualityComparer.Instance).Any();
    }

    private void ApplyOptionsChange(NotifyCollectionChangedEventArgs change, int userCount)
    {
        var oldCount = change.OldItems?.Count ?? 0;
        var newCount = change.NewItems?.Count ?? 0;
        var start = change.Action == NotifyCollectionChangedAction.Remove ? change.OldStartingIndex : change.NewStartingIndex;
        if (start < 0 || change.Action == NotifyCollectionChangedAction.Reset)
        {
            RebuildEffectiveOptions();
            return;
        }
        var rawCountBefore = Options.Count - newCount + oldCount;
        var removed = change.OldItems?.OfType<ISelectOption>().Count() ?? 0;
        int Prefix(int index) => rawCountBefore == userCount ? index : Options.Cast<object?>().Take(index).OfType<ISelectOption>().Count();

        if (change.Action == NotifyCollectionChangedAction.Move)
        {
            // Locate the moved range in the resulting list. Range publishers can report their forward
            // destination as the insertion slot before removal or as the final starting index.
            if (oldCount > 1 && !MatchesRange(start, change.NewItems!))
            {
                start -= oldCount - 1;
            }
            if (change.OldStartingIndex < 0 || !MatchesRange(start, change.NewItems!))
            {
                RebuildEffectiveOptions();
                return;
            }
            var from = change.OldStartingIndex <= start ? Prefix(change.OldStartingIndex) : Prefix(change.OldStartingIndex + oldCount) - removed;
            var to = Prefix(start);
            for (var i = 0; i < removed && from != to; i++)
            {
                var offset = from < to ? removed - i - 1 : i;
                _effectiveOptions.Move(from + offset, to + offset);
            }
            return;
        }

        // Appending to a mixed inline Options list must not scan the existing prefix either.
        var index = start + newCount == Options.Count ? userCount - removed : Prefix(start);
        var added = change.NewItems?.OfType<ISelectOption>().ToArray() ?? [];
        var shared = Math.Min(removed, added.Length);
        for (var i = 0; i < shared; i++)
        {
            if (!ReferenceEquals(_effectiveOptions[index + i], added[i]))
            {
                _effectiveOptions[index + i] = added[i];
            }
        }
        if (removed > shared)
        {
            _effectiveOptions.RemoveRange(index + shared, removed - shared);
        }
        if (added.Length > shared)
        {
            _effectiveOptions.InsertRange(index + shared, shared == 0 ? added : added.Skip(shared));
        }
    }

    private bool MatchesRange(int start, IList items)
    {
        if (start < 0 || start + items.Count > Options.Count)
        {
            return false;
        }
        for (var i = 0; i < items.Count; i++)
        {
            if (!ReferenceEquals(Options[start + i], items[i]))
            {
                return false;
            }
        }
        return true;
    }

    private void RebuildEffectiveOptions()
    {
        _candidateList?.ClearActiveCandidate();
        _effectiveOptions.Clear();
        _effectiveOptions.AddRange(Options.OfType<ISelectOption>());
        _effectiveOptions.AddRange(_runtimeDynamicOptions);
    }

    private void CleanRuntimeDynamicOptions()
    {
        if (_runtimeDynamicOptions.Count == 0)
        {
            return;
        }
        if (Mode != SelectMode.Tags)
        {
            ClearRuntimeDynamicOptions();
            return;
        }
        var selected = new HashSet<ISelectOption>(SelectedOptions ?? [], ReferenceEqualityComparer.Instance);
        for (var i = _runtimeDynamicOptions.Count - 1; i >= 0; i--)
        {
            if (!selected.Contains(_runtimeDynamicOptions[i]))
            {
                RemoveRuntimeDynamicOptionAt(i);
            }
        }
    }

    private void AddRuntimeDynamicOption(ISelectOption option)
    {
        if (FindReplacement(option) is not null || _runtimeDynamicOptions.Contains(option, ReferenceEqualityComparer.Instance))
        {
            return;
        }
        _runtimeDynamicOptions.Add(option);
        _effectiveOptions.Add(option);
    }

    private void RemoveRuntimeDynamicOption(ISelectOption option)
    {
        for (var i = 0; i < _runtimeDynamicOptions.Count; i++)
        {
            if (ReferenceEquals(_runtimeDynamicOptions[i], option))
            {
                RemoveRuntimeDynamicOptionAt(i);
                return;
            }
        }
    }

    private void RemoveRuntimeDynamicOptionAt(int index)
    {
        var effectiveIndex = _effectiveOptions.Count - _runtimeDynamicOptions.Count + index;
        if (ReferenceEquals(_runtimeDynamicOptions[index], _addNewOption))
        {
            _addNewOption = null;
        }
        _runtimeDynamicOptions.RemoveAt(index);
        _effectiveOptions.RemoveAt(effectiveIndex);
    }

    private void ClearRuntimeDynamicOptions()
    {
        var count = _runtimeDynamicOptions.Count;
        if (count > 0)
        {
            _runtimeDynamicOptions.Clear();
            _addNewOption = null;
            _effectiveOptions.RemoveRange(_effectiveOptions.Count - count, count);
        }
    }

    private void RemoveShadowedDynamicOptions()
    {
        for (var i = _runtimeDynamicOptions.Count - 1; i >= 0; i--)
        {
            if (FindReplacement(_runtimeDynamicOptions[i]) is not null)
            {
                RemoveRuntimeDynamicOptionAt(i);
            }
        }
    }
}

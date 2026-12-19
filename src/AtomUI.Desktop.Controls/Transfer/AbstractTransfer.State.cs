using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using Avalonia;

namespace AtomUI.Desktop.Controls;

public abstract partial class AbstractTransfer
{
    private enum UpdateKind { None, Selection, Panels }

    private readonly HashSet<EntityKey> _eligibleKeys = [];
    private readonly HashSet<EntityKey> _visibleSourceKeys = [];
    private readonly HashSet<EntityKey> _visibleTargetKeys = [];
    private HashSet<EntityKey> _targetKeySet = [];
    private EntityKey[] _sourceSelection = [];
    private EntityKey[] _targetSelection = [];
    private INotifyCollectionChanged? _observedSource;
    private UpdateKind _pendingUpdate;
    private int _updateDepth;

    private void ObserveItemsSource()
    {
        var source = _isVisualTreeAttached ? ItemsSource as INotifyCollectionChanged : null;
        if (ReferenceEquals(source, _observedSource))
        {
            return;
        }
        ReleaseItemsSource();
        _observedSource = source;
        if (source is not null)
        {
            source.CollectionChanged += SourceCollectionChanged;
        }
    }

    private void ReleaseItemsSource()
    {
        if (_observedSource is not null)
        {
            _observedSource.CollectionChanged -= SourceCollectionChanged;
            _observedSource = null;
        }
    }

    private void SourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (ReferenceEquals(sender, _observedSource))
        {
            RefreshPanels();
        }
    }

    /// <summary>
    /// Rebuilds both panels after the source hierarchy changes.
    /// </summary>
    private protected void RefreshPanels() => RequestUpdate(UpdateKind.Panels);

    private void RequestUpdate(UpdateKind kind)
    {
        if (kind > _pendingUpdate)
        {
            _pendingUpdate = kind;
        }
        if (_updateDepth == 0)
        {
            Update(null);
        }
    }

    private void Update(Action? edit)
    {
        var previousSource = _sourceSelection;
        var previousTarget = _targetSelection;
        _updateDepth++;
        try
        {
            edit?.Invoke();
        }
        finally
        {
            try
            {
                if (_updateDepth == 1)
                {
                    ApplyPendingUpdates();
                }
            }
            finally
            {
                _updateDepth--;
            }
        }
        if (_updateDepth == 0 &&
            (!TransferKeys.Equivalent(previousSource, _sourceSelection) ||
             !TransferKeys.Equivalent(previousTarget, _targetSelection)))
        {
            SelectionChanged?.Invoke(this, TransferSelectionChangedEventArgs.FromSnapshot(_sourceSelection, _targetSelection));
        }
    }

    private void ApplyPendingUpdates()
    {
        while (_pendingUpdate != UpdateKind.None)
        {
            var update = _pendingUpdate;
            _pendingUpdate = UpdateKind.None;
            if (update == UpdateKind.Panels)
            {
                _eligibleKeys.Clear();
                _visibleSourceKeys.Clear();
                _visibleTargetKeys.Clear();
                _targetKeySet = TargetKeys?.ToHashSet() ?? [];
                RebuildPanels(_targetKeySet);
                if (_sourceSelection.Any(key => !_eligibleKeys.Contains(key)) ||
                    _targetSelection.Any(key => !_eligibleKeys.Contains(key)))
                {
                    var retired = _sourceSelection.Concat(_targetSelection).Where(key => !_eligibleKeys.Contains(key)).ToHashSet();
                    WriteKeys(SelectedKeysProperty, (SelectedKeys ?? []).Where(key => !retired.Contains(key)).ToArray());
                }
            }
            ApplySelection();
        }
    }

    /// <summary>
    /// Projects source items into the two panels and records the keys available for selection.
    /// A tree transfer traverses the hierarchy here in tree order.
    /// </summary>
    /// <param name="targetKeys">
    /// Keys assigned to the target side for this update.
    /// </param>
    private protected virtual void RebuildPanels(ISet<EntityKey> targetKeys)
    {
        List<IItemKey> source = [];
        List<IItemKey> target = [];
        if (ItemsSource is not null)
        {
            foreach (var item in ItemsSource)
            {
                var onTarget = item.ItemKey is { } key && targetKeys.Contains(key);
                var visible = MatchesFilter(item, onTarget ? TargetFilterValue : SourceFilterValue);
                TrackKey(item.ItemKey, item is not IListItemData { IsEnabled: false }, onTarget, visible);
                if (visible)
                {
                    (onTarget ? target : source).Add(item);
                }
            }
        }
        SetPanelItems(SourceViewSourceProperty, source);
        SetPanelItems(TargetViewSourceProperty, target);
    }

    /// <summary>
    /// Tests an item against its panel query using the configured selector and filter.
    /// </summary>
    private protected bool MatchesFilter(IItemKey item, string? query)
    {
        if (!IsFilterEnabled || string.IsNullOrEmpty(query))
        {
            return true;
        }
        var value = FilterValueSelector is { } selector ? selector(item) : item switch
        {
            IListItemData row => row.Content,
            ITreeItemNode node => node.Header,
            _ => item
        };
        return Filter?.Filter(value, query) == true;
    }

    /// <summary>
    /// Records eligibility independently of visibility so filtering cannot discard checked keys.
    /// </summary>
    private protected void TrackKey(EntityKey? key, bool enabled, bool target, bool visible)
    {
        if (!enabled || key is not { } id)
        {
            return;
        }
        _eligibleKeys.Add(id);
        if (visible)
        {
            (target ? _visibleTargetKeys : _visibleSourceKeys).Add(id);
        }
    }

    /// <summary>
    /// Replaces a panel projection when the order or identity of its items changes.
    /// </summary>
    private protected void SetPanelItems(StyledProperty<IEnumerable<IItemKey>?> property, List<IItemKey> items)
    {
        var current = GetValue(property);
        var next = ItemsSource is null ? null : items;
        if (ReferenceEquals(current, next) ||
            (current is not null && next is not null && current.SequenceEqual(next, ReferenceEqualityComparer.Instance)))
        {
            return;
        }
        SetValue(property, next);
    }

    private void ApplySelection()
    {
        var selected = SelectedKeys ?? [];
        var valid = selected.Where(_eligibleKeys.Contains).Distinct().ToArray();
        _sourceSelection = valid.Where(key => !_targetKeySet.Contains(key)).ToArray();
        _targetSelection = valid.Where(_targetKeySet.Contains).ToArray();
        ApplyPanelSelection(_sourceView, _sourceViewDecorator, _sourceSelection, _visibleSourceKeys);
        ApplyPanelSelection(_targetView, _targetViewDecorator, _targetSelection, _visibleTargetKeys);
    }

    private static void ApplyPanelSelection(ITransferView? view, TransferItemDecorator? decorator,
                                           EntityKey[] selected, HashSet<EntityKey> visible)
    {
        var visibleSelection = selected.Where(visible.Contains).ToArray();
        // The tree keeps the original nodes while filtering. Its checked nodes include hidden selections.
        var viewSelection = view is ITransferTreeView ? selected : visibleSelection;
        if (view is not null && !TransferKeys.Equivalent(view.SelectedKeys, viewSelection))
        {
            // A custom tree can write to its IList. Keep the published selection snapshot private to the owner.
            view.SelectedKeys = viewSelection.Length == 0 ? null :
                view is ITransferTreeView ? selected.ToArray() : visibleSelection;
        }
        decorator?.SetSelectionCounts(selected.Length, visibleSelection.Length, visible.Count);
    }

    private void HandleTransferViewSelectedKeysChanged(object? sender, EventArgs args)
    {
        if (_updateDepth != 0 || sender is not ITransferView view ||
            (!ReferenceEquals(view, _sourceView) && !ReferenceEquals(view, _targetView)))
        {
            return;
        }
        var visible = ReferenceEquals(view, _sourceView) ? _visibleSourceKeys : _visibleTargetKeys;
        var keys = (SelectedKeys ?? []).Where(key => !visible.Contains(key))
            .Concat((view.SelectedKeys ?? []).Where(visible.Contains)).Distinct().ToArray();
        Update(() =>
        {
            RequestUpdate(UpdateKind.Selection);
            WriteKeys(SelectedKeysProperty, keys);
        });
    }

    private void MoveKeys(TransferDirection direction, IReadOnlyCollection<EntityKey> keys)
    {
        if (keys.Count == 0)
        {
            return;
        }
        var moved = keys.Where(_eligibleKeys.Contains).ToHashSet();
        var toTarget = direction == TransferDirection.ToTarget;
        moved.RemoveWhere(key => _targetKeySet.Contains(key) == toTarget);
        if (moved.Count == 0)
        {
            return;
        }
        var targets = TargetKeys ?? [];
        var nextTargets = toTarget ? targets.Concat(keys.Where(moved.Contains)).Distinct().ToArray()
                                   : targets.Where(key => !moved.Contains(key)).ToArray();
        var nextSelected = (SelectedKeys ?? []).Where(key => !moved.Contains(key)).ToArray();
        Update(() =>
        {
            _sourceView?.NotifyAboutToTransfer(direction);
            _targetView?.NotifyAboutToTransfer(direction);
            RequestUpdate(UpdateKind.Panels);
            WriteKeys(TargetKeysProperty, nextTargets);
            WriteKeys(SelectedKeysProperty, nextSelected);
            ApplyPendingUpdates();
            _sourceView?.NotifyTransferCompleted(direction);
            _targetView?.NotifyTransferCompleted(direction);
        });
    }

    private void WriteKeys(StyledProperty<IList<EntityKey>?> property, EntityKey[] keys)
    {
        var current = GetValue(property);
        if (TransferKeys.Equivalent(current, keys))
        {
            return;
        }
        if (current is null || current.IsReadOnly || current is System.Collections.IList { IsFixedSize: true })
        {
            SetCurrentValue(property, keys.Length == 0 ? null : keys.ToList());
            return;
        }
        var wanted = keys.ToHashSet();
        for (var i = current.Count - 1; i >= 0; i--)
        {
            if (!wanted.Remove(current[i]))
            {
                current.RemoveAt(i);
            }
        }
        foreach (var key in keys)
        {
            if (wanted.Remove(key))
            {
                current.Add(key);
            }
        }
    }

    private void AttachDecorator(TransferItemDecorator? decorator)
    {
        if (decorator is not null)
        {
            decorator.ViewChanged += HandleViewChanged;
            HandleViewChanged(decorator, EventArgs.Empty);
        }
    }

    private void ReleaseDecorator(TransferItemDecorator? decorator)
    {
        if (decorator is not null)
        {
            decorator.ReleasePresenter();
            HandleViewChanged(decorator, EventArgs.Empty);
            decorator.ViewChanged -= HandleViewChanged;
        }
    }

    private void HandleViewChanged(object? sender, EventArgs args)
    {
        if (sender is not TransferItemDecorator decorator)
        {
            return;
        }
        ref var slot = ref (ReferenceEquals(decorator, _sourceViewDecorator) ? ref _sourceView : ref _targetView);
        var next = decorator.View;
        if (ReferenceEquals(slot, next))
        {
            return;
        }
        if (slot is not null)
        {
            slot.SelectedKeyChanged -= HandleTransferViewSelectedKeysChanged;
            if (slot is IRemovableTransferView previous && ReferenceEquals(decorator, _targetViewDecorator))
            {
                previous.ItemsRemoved -= HandleItemRemoved;
            }
        }
        slot = next;
        if (next is not null)
        {
            next.SelectedKeyChanged += HandleTransferViewSelectedKeysChanged;
            if (next is IRemovableTransferView target && ReferenceEquals(decorator, _targetViewDecorator))
            {
                target.ItemsRemoved += HandleItemRemoved;
            }
            RequestUpdate(UpdateKind.Selection);
        }
    }

    private void HandleItemRemoved(object? sender, TransferItemsRemovedEventArgs args)
    {
        if (ReferenceEquals(sender, _targetView) && args.Items is not null)
        {
            MoveKeys(TransferDirection.ToSource, args.Items.Select(item => item.ItemKey)
                .OfType<EntityKey>().ToArray());
        }
    }
}

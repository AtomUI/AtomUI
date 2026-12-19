using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Utilities;

namespace AtomUI.Desktop.Controls;

internal class TreeSelectTreeView : TreeView
{
    
    internal static readonly DirectProperty<TreeSelectTreeView, bool> IsMaxSelectReachedProperty =
        AvaloniaProperty.RegisterDirect<TreeSelectTreeView, bool>(nameof(IsMaxSelectReached),
            o => o.IsMaxSelectReached,
            (o, v) => o.IsMaxSelectReached = v);
    
    private bool _isMaxSelectReached;

    internal bool IsMaxSelectReached
    {
        get => _isMaxSelectReached;
        set => SetAndRaise(IsMaxSelectReachedProperty, ref _isMaxSelectReached, value);
    }
    
    private readonly TreeSelectBranchViews _branchViews;
    private readonly ConditionalWeakTable<ITreeItemNode, object> _expandedByDefault = new();
    private TargetWeakEventSubscriber<TreeSelectTreeView, NotifyCollectionChangedEventArgs>? _pathsSubscriber;

    internal TreeSelectTreeView(TreeSelectBranchViews branchViews)
    {
        _branchViews = branchViews;
        SelectedItems = new TreeSelectNodeCollection();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ItemsSourceProperty)
        {
            _expandedByDefault.Clear();
        }

        base.OnPropertyChanged(change);
        if (change.Property == DefaultExpandedPathsProperty)
        {
            if (change.OldValue is INotifyCollectionChanged previous && _pathsSubscriber != null)
            {
                WeakEvents.CollectionChanged.Unsubscribe(previous, _pathsSubscriber);
            }
            if (change.NewValue is INotifyCollectionChanged current)
            {
                _pathsSubscriber ??= new(this, static (tree, _, _, _) => tree.HandleExpandedPathsChanged());
                WeakEvents.CollectionChanged.Subscribe(current, _pathsSubscriber);
            }
            HandleExpandedPathsChanged();
        }
        else if (change.Property == IsDefaultExpandAllProperty)
        {
            ResetDefaultExpansion();
        }
    }

    private void HandleExpandedPathsChanged()
    {
        if (!IsDefaultExpandAll)
        {
            ResetDefaultExpansion();
        }
    }

    private void ResetDefaultExpansion()
    {
        _expandedByDefault.Clear();
        if (IsLoaded)
        {
            ReplayDefaultExpansion(onLoad: false);
        }
    }

    // Reopening a popup loads the same tree again. Apply defaults once per node, including rows created
    // later by a branch load, without undoing a user's collapse or keeping a removed node alive.
    internal override void ApplyInitialExpansion(TreeViewItem item)
    {
        if (MatchesDefaultExpansion(item) && ResolveTreeItemNode(item) is { } node &&
            _expandedByDefault.TryAdd(node, node) && !item.IsExpanded)
        {
            item.SetCurrentValue(TreeViewItem.IsExpandedProperty, true);
        }
    }

    private protected override void ReplayDefaultExpansion(bool onLoad)
    {
        if (!IsDefaultExpandAll && DefaultExpandedPaths is not { Count: > 0 })
        {
            return;
        }

        foreach (var row in GetRealizedTreeContainers().OfType<TreeViewItem>().ToArray())
        {
            ApplyInitialExpansion(row);
        }
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new TreeViewSelectTreeViewItem(_branchViews);
    }

    protected override bool NeedsContainerOverride(
        object? item,
        int index,
        out object? recycleKey)
    {
        return NeedsContainer<TreeViewSelectTreeViewItem>(item, out recycleKey);
    }

    protected override void NotifyTreeItemClicked(TreeViewItem viewItem)
    {
        if (ToggleType == ItemToggleType.CheckBox)
        {
            if (viewItem.IsChecked == true)
            {
                viewItem.SetCurrentValue(TreeViewItem.IsCheckedProperty, false);
            }
            else
            {
                viewItem.SetCurrentValue(TreeViewItem.IsCheckedProperty, true);
            }
        }
    }
    
    protected override void PrepareTreeViewItem(TreeViewItem treeViewItem, object? item, int index)
    {
        base.PrepareTreeViewItem(treeViewItem, item, index);
        treeViewItem.BindContainerProperty(TreeViewSelectTreeViewItem.IsMaxSelectReachedProperty, this[!IsMaxSelectReachedProperty]);
    }
}
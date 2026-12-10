using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

public partial class TreeView
{
    internal static readonly DirectProperty<TreeView, bool> IsFilterModeProperty =
        AvaloniaProperty.RegisterDirect<TreeView, bool>(nameof(IsFilterMode),
            o => o.IsFilterMode,
            (o, v) => o.IsFilterMode = v);
    
    private bool _isFilterMode;

    internal bool IsFilterMode
    {
        get => _isFilterMode;
        set => SetAndRaise(IsFilterModeProperty, ref _isFilterMode, value);
    }

    internal ISet<TreeViewItem> SelectedItemsClosure = new HashSet<TreeViewItem>();

    private enum FilterPassState
    {
        Idle,
        Applying,
        Requested
    }

    private FilterPassState _filterPassState;

    private static void ConfigureFilter()
    {
        SelectingItemsControl.SelectionChangedEvent.AddClassHandler<TreeView>((treeView, args) => treeView.HandleSelectionChanged());
    }

    private void HandleSelectionChanged()
    {
        if (IsFilterMode)
        {
            SelectedItemsClosure.Clear();
            var isMultiple = (SelectionMode & SelectionMode.Multiple) == SelectionMode.Multiple;
            if (!isMultiple)
            {
                if (SelectedItem != null && TreeContainerFromItem(SelectedItem) is TreeViewItem item)
                {
                    SelectedItemsClosure.UnionWith(CalculateSelectItemClosure(item));
                }
            }
            else
            {
                foreach (var entry in SelectedItems)
                {
                    if (entry != null && TreeContainerFromItem(entry) is TreeViewItem item)
                    {
                        SelectedItemsClosure.UnionWith(CalculateSelectItemClosure(item));
                    }
                }
            }
        }
    }

    private ISet<TreeViewItem> CalculateSelectItemClosure(TreeViewItem treeViewItem)
    {
        var closure = new HashSet<TreeViewItem>(CountTreeViewItemPathDepth(treeViewItem));
        StyledElement? current = treeViewItem;
        while (current != null && current is TreeViewItem currentTreeViewItem)
        {
            closure.Add(currentTreeViewItem);
            current = current.Parent;
        }

        return closure;
    }

    private static int CountTreeViewItemPathDepth(TreeViewItem treeViewItem)
    {
        var count = 0;
        StyledElement? current = treeViewItem;
        while (current != null && current is TreeViewItem)
        {
            count++;
            current = current.Parent;
        }

        return count;
    }
    
    /// <summary>
    /// Applies the filter (<c>Filter</c>) with the current <c>FilterValue</c> to the nodes and updates
    /// <see cref="FilterResultCount" /> after the traversal. The previous expansion is restored unless
    /// <see cref="FilterStrategy" /> includes <see cref="TreeFilterStrategy.ExpandPath" />. The call
    /// clears the filter instead when no filter or no filter value is set, when the value is blank, or when the
    /// control is not loaded yet.
    /// </summary>
    public void FilterTreeNode()
    {
        if (_filterPassState != FilterPassState.Idle)
        {
            _filterPassState = FilterPassState.Requested;
            return;
        }

        // Property observers can change the query while rows or the count are being published.
        // Finish the current traversal before applying the latest query to the same containers.
        try
        {
            do
            {
                _filterPassState = FilterPassState.Applying;
                ApplyFilter();
            }
            while (_filterPassState == FilterPassState.Requested);
        }
        finally
        {
            _filterPassState = FilterPassState.Idle;
        }
    }

    private void ApplyFilter()
    {
        var value = FilterValue;
        if (Filter is not { } filter || value is null || !IsLoaded)
        {
            ClearFilter();
            return;
        }
        using var motion = BeginTurnOffMotion();
        if (value is string text && string.IsNullOrWhiteSpace(text))
        {
            ClearFilter();
            return;
        }

        var strategy = FilterStrategy;
        var selector = FilterValueSelector ?? DefaultTreeFilterValueSelector;
        var highlight = (strategy & (TreeFilterStrategy.HighlightedMatch | TreeFilterStrategy.HighlightedWhole)) != 0
            ? value.ToString()
            : null;
        IsFilterMode = true;
        HashSet<TreeViewItem>? expanded = null;
        if ((strategy & TreeFilterStrategy.ExpandPath) == 0)
        {
            expanded = new HashSet<TreeViewItem>();
            for (var i = 0; i < ItemCount; i++)
            {
                if (GetFilterRootItem(i) is { } item)
                {
                    CollectExpandedItems(item, expanded);
                }
            }
        }

        ExpandAll(false);
        if (expanded is not null)
        {
            RestoreItemExpandedStates(expanded);
        }

        int FilterItem(TreeViewItem item)
        {
            var descendantMatches = 0;
            for (var i = 0; i < item.ItemCount; i++)
            {
                if (GetFilterChildItem(item, i) is { } child)
                {
                    descendantMatches += FilterItem(child);
                }
            }

            item.CreateFilterContextBackup();
            item.IsFilterMode = true;
            var matches = filter.Filter(selector(item), value);
            item.IsFilterMatch = matches;
            item.FilterHighlightWords = matches ? highlight : null;
            var subtreeMatches = descendantMatches + (matches ? 1 : 0);
            if ((strategy & TreeFilterStrategy.HideUnMatched) != 0)
            {
                item.SetCurrentValue(IsVisibleProperty, subtreeMatches > 0);
            }
            if ((strategy & TreeFilterStrategy.ExpandPath) != 0 && (descendantMatches > 0 || !matches))
            {
                item.SetCurrentValue(TreeViewItem.IsExpandedProperty, descendantMatches > 0);
            }
            return subtreeMatches;
        }

        var count = 0;
        for (var i = 0; i < ItemCount; i++)
        {
            if (GetFilterRootItem(i) is { } item)
            {
                count += FilterItem(item);
            }
        }
        if (_filterPassState == FilterPassState.Applying)
        {
            FilterResultCount = count;
        }
    }

    private TreeViewItem? GetFilterRootItem(int index)
    {
        return ContainerFromIndex(index) as TreeViewItem ??
               Items[index] as TreeViewItem;
    }

    private static TreeViewItem? GetFilterChildItem(TreeViewItem treeViewItem, int index)
    {
        return treeViewItem.ContainerFromIndex(index) as TreeViewItem ??
               treeViewItem.Items[index] as TreeViewItem;
    }

    private void ClearFilter()
    {
        if (!IsFilterMode)
        {
            return;
        }

        for (var i = 0; i < ItemCount; i++)
        {
            if (GetFilterRootItem(i) is TreeViewItem treeViewItem)
            {
                ClearItemFilterMode(treeViewItem);
            }
        }

        IsFilterMode      = false;
        FilterResultCount = 0;
        SelectedItemsClosure.Clear();
    }
    
    private void ClearItemFilterMode(TreeViewItem treeViewItem)
    {
        for (var i = 0; i < treeViewItem.ItemCount; i++)
        {
            if (GetFilterChildItem(treeViewItem, i) is TreeViewItem childTreeItem)
            {
                ClearItemFilterMode(childTreeItem);
            }
        }
        treeViewItem.ClearFilterMode();
    }

    private void CollectExpandedItems(TreeViewItem treeViewItem, HashSet<TreeViewItem> expandedItems)
    {
        for (var i = 0; i < treeViewItem.ItemCount; i++)
        {
            if (GetFilterChildItem(treeViewItem, i) is TreeViewItem childTreeItem)
            {
                CollectExpandedItems(childTreeItem, expandedItems);
            }
        }

        if (treeViewItem.IsExpanded)
        {
            expandedItems.Add(treeViewItem);
        }
    }

    private void RestoreItemExpandedStates(ISet<TreeViewItem> originExpandedItems)
    {
        
        var originMotionEnabled = IsMotionEnabled;
        try
        {
            IsExpandAllProcess = true;
            SetCurrentValue(IsMotionEnabledProperty, false);

            for (int i = 0; i < ItemCount; i++)
            {
                if (GetFilterRootItem(i) is TreeViewItem item)
                {
                    RestoreItemExpandedState(item, originExpandedItems);
                }
            }
        }
        finally
        {
            IsExpandAllProcess = false;
            SetCurrentValue(IsMotionEnabledProperty, originMotionEnabled);
        }
    }

    private void RestoreItemExpandedState(TreeViewItem treeViewItem, in ISet<TreeViewItem> expandedItems)
    {
        for (var i = 0; i < treeViewItem.ItemCount; i++)
        {
            if (GetFilterChildItem(treeViewItem, i) is TreeViewItem childTreeItem)
            {
                RestoreItemExpandedState(childTreeItem, expandedItems);
            }
        }

        if (expandedItems.Contains(treeViewItem))
        {
            treeViewItem.SetCurrentValue(TreeViewItem.IsExpandedProperty, true);
        }
        else
        {
            treeViewItem.SetCurrentValue(TreeViewItem.IsExpandedProperty, false);
        }
    }

    private IDisposable BeginTurnOffMotion()
    {
        var originMotionEnabled = IsMotionEnabled;
        var disposable = new MotionScopeDisposable(this, originMotionEnabled);
        SetCurrentValue(IsMotionEnabledProperty, false);
        return disposable;
    }

    private class MotionScopeDisposable : IDisposable
    {
        private readonly TreeView _treeView;
        private bool _originMotionEnabled;
        public MotionScopeDisposable(TreeView treeView, bool originMotionEnabled)
        {
            _treeView            = treeView;
            _originMotionEnabled = originMotionEnabled;
        }
        public void Dispose()
        {
            _treeView.SetCurrentValue(TreeView.IsMotionEnabledProperty, _originMotionEnabled);
        }
    }
}

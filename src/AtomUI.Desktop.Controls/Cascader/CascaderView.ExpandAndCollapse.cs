using System.Diagnostics;
using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

public partial class CascaderView
{
    internal const int ROOT_LEVEL = 1;
    
    private static void SetupExpandAndCollapse()
    {
        CascaderViewItem.ExpandedEvent.AddClassHandler<CascaderView>((view, args) => view.HandleCascaderItemExpanded(args));
        CascaderViewItem.CollapsedEvent.AddClassHandler<CascaderView>((view, args) => view.HandleCascaderItemCollapsed(args));
        CascaderViewItem.ClearDescendantExpandedEvent.AddClassHandler<CascaderView>((view, args) => view.HandleClearCascaderDescendantExpanded(args));
    }

    private void HandleCascaderItemExpanded(RoutedEventArgs args)
    {
        if (args.Source is CascaderViewItem item)
        {
            if (_ignoreExpandAndCollapseLevel == 0)
            {
                Dispatcher.InvokeAsync(async () =>
                {
                    await ExpandItemAsync(item);
                });
            }
        }
    }
    
    private void HandleCascaderItemCollapsed(RoutedEventArgs args)
    {
        if (args.Source is CascaderViewItem item)
        {
            if (_ignoreExpandAndCollapseLevel == 0)
            {
                CollapseItem(item);
            }
        }
    }
    
    private async Task ExpandItemAsync(CascaderViewItem cascaderViewItem)
    {
        if (_itemsPanel == null || _ignoreExpandAndCollapseLevel > 0 || cascaderViewItem.AttachedOption == null)
        {
            return;
        }

        await ExpandItemAsync(cascaderViewItem.AttachedOption);
    }
    
    private async Task<CascaderViewItem?> ExpandItemAsync(ICascaderOption cascaderViewOption)
    {
        if (_itemsPanel == null || _ignoreExpandAndCollapseLevel > 0)
        {
            return null;
        }
        try
        {
            ++_ignoreExpandAndCollapseLevel;
            if (!IsOptionInSource(cascaderViewOption))
            {
                return null;
            }
            var pathNodes = BuildOptionPath(cascaderViewOption);
            CascaderViewLevelList? currentLevelList    = null;
            CascaderViewItem?      currentCascaderItem = null;
            for (var i = 0; i < pathNodes.Length; i++)
            {
                currentLevelList = GetLevelList(i);
                if (currentLevelList == null)
                {
                    return currentCascaderItem;
                }
                
                var currentNode = pathNodes[i];
                currentCascaderItem = TryGetRealizedCascaderViewItem(currentLevelList, currentNode);
                CollapseSiblingOptionsAtLevel(currentLevelList, currentNode);

                if (currentCascaderItem != null)
                {
                    if (!IsReallyExpanded(currentCascaderItem))
                    {
                        await DoExpandItemAsync(currentCascaderItem);
                        if (!currentCascaderItem.IsExpanded || currentCascaderItem.IsLoading ||
                            !ReferenceEquals(currentCascaderItem.AttachedOption, currentNode) ||
                            !IsOptionInSource(currentNode))
                        {
                            return null;
                        }
                    }
                    else
                    {
                        currentNode.IsExpanded = true;
                    }
                }
                else
                {
                    ExpandOptionWithoutContainer(currentNode);
                }
            }
            if (!cascaderViewOption.HasChildren())
            {
                RemoveLevelListsFrom(pathNodes.Length);
            }
            if (currentCascaderItem != null)
            {
                ItemExpanded?.Invoke(this, new CascaderItemExpandedEventArgs(currentCascaderItem));
            }
            return currentCascaderItem;
        }
        finally
        {
            --_ignoreExpandAndCollapseLevel;
        }
    }

    private bool IsReallyExpanded(CascaderViewItem cascaderViewItem)
    {
        if (_itemsPanel == null)
        {
            return false;
        }
        var level = cascaderViewItem.Level;
        if (level < ROOT_LEVEL || level > _itemsPanel.Children.Count - 1)
        {
            return false;
        }

        var levelList = _itemsPanel.Children[level] as CascaderViewLevelList;
        if (levelList == null)
        {
            return false;
        }

        if (levelList.ParentCascaderViewItem == cascaderViewItem)
        {
            return true;
        }

        if (levelList.ParentCascaderViewItem == null &&
            cascaderViewItem.AttachedOption is { } attachedOption &&
            ReferenceEquals(levelList.ItemsSource, attachedOption.Children))
        {
            levelList.ParentCascaderViewItem = cascaderViewItem;
            return true;
        }

        return false;
    }
    
    // Expects every ancestor of the item to be expanded already: the child level list is appended to the items panel
    // and must land at the level index of the item. Callers expand the path from the root, one option at a time.
    private async Task DoExpandItemAsync(CascaderViewItem cascaderViewItem)
    {
        Debug.Assert(_itemsPanel != null);
        var attachedOption = cascaderViewItem.AttachedOption;
        Debug.Assert(attachedOption != null);
        // Mark the path open before awaiting data; another branch can collapse it while loading.
        cascaderViewItem.SetCurrentValue(CascaderViewItem.IsExpandedProperty, true);
        if (!attachedOption.HasChildren() && !HasLoadedEmpty(attachedOption) && !attachedOption.IsLeaf)
        {
            if (DataLoader != null)
            {
                try
                {
                    --_ignoreExpandAndCollapseLevel;
                    await LoadItemDataAsync(cascaderViewItem);
                }
                finally
                {
                    ++_ignoreExpandAndCollapseLevel;
                }
                
                if (!cascaderViewItem.IsExpanded || cascaderViewItem.IsLoading || !IsLoaded ||
                    !ReferenceEquals(cascaderViewItem.AttachedOption, attachedOption) || !IsOptionInSource(attachedOption))
                {
                    return;
                }
            }
        }

        if (attachedOption.HasChildren())
        {
            EnsureChildLevelList(attachedOption, cascaderViewItem);
        }
        attachedOption.IsExpanded = true;
        cascaderViewItem.SetCurrentValue(CascaderViewItem.IsExpandedProperty, true);
    }

    private static ICascaderOption[] BuildOptionPath(ICascaderOption cascaderViewOption)
    {
        var pathCount = CountPathDepth(cascaderViewOption);
        var pathNodes = new ICascaderOption[pathCount];
        var current = cascaderViewOption;
        for (var i = pathCount - 1; current != null; i--)
        {
            pathNodes[i] = current;
            current      = current.ParentNode as ICascaderOption;
        }

        return pathNodes;
    }

    private CascaderViewLevelList? GetLevelList(int index)
    {
        if (_itemsPanel == null || index < 0 || index >= _itemsPanel.Children.Count)
        {
            return null;
        }

        return _itemsPanel.Children[index] as CascaderViewLevelList;
    }

    private CascaderViewLevelList? GetLevelListForOption(ICascaderOption option)
    {
        return GetLevelList(CountPathDepth(option) - 1);
    }

    private CascaderViewItem? TryGetRealizedCascaderViewItem(
        CascaderViewLevelList levelList,
        ICascaderOption option)
    {
        ExecuteLayoutPass();
        var cascaderViewItem = levelList.ContainerFromItem(option) as CascaderViewItem;
        if (cascaderViewItem != null)
        {
            return cascaderViewItem;
        }

        var indexOf = levelList.Items.IndexOf(option);
        if (indexOf >= 0 &&
            levelList.Presenter?.Panel is AtomUI.Controls.Primitives.VirtualizingStackPanel virtualizingStackPanel)
        {
            virtualizingStackPanel.ScrollItemIntoView(indexOf);
            ExecuteLayoutPass();
            cascaderViewItem = levelList.ContainerFromItem(option) as CascaderViewItem;
        }

        return cascaderViewItem;
    }

    private void ExecuteLayoutPass()
    {
        var topLevel = this.GetOwningTopLevel();
        topLevel?.UpdateLayout();
    }

    private void CollapseSiblingOptionsAtLevel(CascaderViewLevelList levelList, ICascaderOption currentNode)
    {
        for (var i = 0; i < levelList.ItemCount; i++)
        {
            if (levelList.Items[i] is not ICascaderOption option ||
                ReferenceEquals(option, currentNode))
            {
                continue;
            }

            option.IsExpanded = false;
            if (levelList.ContainerFromItem(option) is CascaderViewItem item)
            {
                item.SetCurrentValue(CascaderViewItem.IsExpandedProperty, false);
            }
        }
    }

    private void ExpandOptionWithoutContainer(ICascaderOption option)
    {
        option.IsExpanded = true;
        if (option.HasChildren())
        {
            EnsureChildLevelList(option, null);
        }
    }

    private void EnsureChildLevelList(ICascaderOption option, CascaderViewItem? parentItem)
    {
        if (_itemsPanel == null || !option.HasChildren())
        {
            return;
        }

        var childLevelIndex = CountPathDepth(option);
        if (_itemsPanel.Children.Count > childLevelIndex &&
            _itemsPanel.Children[childLevelIndex] is CascaderViewLevelList existingLevelList &&
            ReferenceEquals(existingLevelList.ItemsSource, option.Children))
        {
            existingLevelList.ParentCascaderViewItem = parentItem;
            return;
        }

        RemoveLevelListsFrom(childLevelIndex);
        var childLevelList = new CascaderViewLevelList
        {
            OwnerView              = this,
            ItemsSource            = option.Children,
            ParentCascaderViewItem = parentItem
        };
        // Child levels are created at runtime outside the root list's template. Release these
        // owner bindings when the level leaves the panel.
        childLevelList[!CascaderViewLevelList.ItemTemplateProperty]        = this[!OptionTemplateProperty];
        childLevelList[!CascaderViewLevelList.IsAllowSelectParentProperty] = this[!IsAllowSelectParentProperty];
        childLevelList[!CascaderViewLevelList.ExpandTriggerProperty]       = this[!ExpandTriggerProperty];
        childLevelList.Classes.Add(CascaderSemanticParts.PopupListClass);

        _itemsPanel.Children.Add(childLevelList);
    }

    private void RemoveLevelListsFrom(int startIndex)
    {
        if (_itemsPanel == null)
        {
            return;
        }

        ClearExpandedStateForLevel(startIndex + 1);
        var count = _itemsPanel.Children.Count;
        while (count > startIndex)
        {
            --count;
            if (_itemsPanel.Children[count] is CascaderViewLevelList levelList)
            {
                levelList.ItemsSource = null;
                levelList.ParentCascaderViewItem = null;
                levelList.OwnerView = null;
                levelList.ClearValue(CascaderViewLevelList.ItemTemplateProperty);
                levelList.ClearValue(CascaderViewLevelList.ExpandTriggerProperty);
                levelList.ClearValue(CascaderViewLevelList.IsAllowSelectParentProperty);
            }

            _itemsPanel.Children.RemoveAt(count);
        }
    }
    
    private void CollapseItem(CascaderViewItem cascaderViewItem)
    {
        Debug.Assert(cascaderViewItem.Level >= ROOT_LEVEL);
        try
        {
            ++_ignoreExpandAndCollapseLevel;
            if (cascaderViewItem.AttachedOption == null || cascaderViewItem.IsLeaf)
            {
                return;
            }
            DoCollapseItem(cascaderViewItem.AttachedOption);
        }
        finally
        {
            --_ignoreExpandAndCollapseLevel;
        }
    }

    private void DoCollapseItem(ICascaderOption cascaderViewOption)
    {
        if (_itemsPanel == null)
        {
            return;
        }
        var level = CountPathDepth(cascaderViewOption);

        if (!cascaderViewOption.IsLeaf)
        {
            RemoveLevelListsFrom(level);
        }

        cascaderViewOption.IsExpanded = false;
        if (GetCascaderViewItem(cascaderViewOption) is { } item)
        {
            item.SetCurrentValue(CascaderViewItem.IsExpandedProperty, false);
            ItemCollapsed?.Invoke(this, new CascaderItemCollapsedEventArgs(item));
        }
    }

    /// <summary>
    /// Collapses every expanded option: clears the expanded state of all options and removes every level list except
    /// the root list.
    /// </summary>
    /// <remarks>
    /// Does nothing when the items panel is not created yet, or while another expand or collapse operation of this
    /// view is in progress. <see cref="ItemCollapsed" /> is not raised for the collapsed options.
    /// </remarks>
    public void CollapseAll()
    {
        if (_itemsPanel == null || _ignoreExpandAndCollapseLevel > 0)
        {
            return;
        }
    
        try
        {
            ++_ignoreExpandAndCollapseLevel;
            ClearExpandedStateForLevel();
            RemoveLevelListsFrom(1);
            InvalidateMeasure();
        }
        finally
        {
            --_ignoreExpandAndCollapseLevel;
        }
    }
    
    private void ClearExpandedStateForLevel(int level = 1)
    {
        if (_itemsPanel == null)
        {
            return;
        }
        var stop = Math.Max(0, level - 1);
        for (var i = _itemsPanel.Children.Count - 1; i >= stop; i--)
        {
            if (_itemsPanel.Children[i] is CascaderViewLevelList levelList)
            {
                foreach (var item in levelList.Items)
                {
                    if (item is ICascaderOption option)
                    {
                        option.IsExpanded = false;
                        if (levelList.ContainerFromItem(item) is CascaderViewItem cascaderViewItem)
                        {
                            cascaderViewItem.SetCurrentValue(CascaderViewItem.IsExpandedProperty, false);
                        }
                    }
                }
            }
        }
    }
    
    private void HandleClearCascaderDescendantExpanded(RoutedEventArgs args)
    {
        if (args.Source is CascaderViewItem item)
        {
            var option = item.AttachedOption;
            if (_itemsPanel == null || _ignoreExpandAndCollapseLevel > 0 || !item.IsExpanded || option == null)
            {
                return;
            }
    
            try
            {
                ++_ignoreExpandAndCollapseLevel;
                var level = CountPathDepth(option);
                ClearExpandedStateForLevel(level + 1);
                item.IsSelected = false;
                RemoveLevelListsFrom(level + 1);
                args.Handled = true;
                InvalidateMeasure();
            }
            finally
            {
                --_ignoreExpandAndCollapseLevel;
            }
        }
    }

}

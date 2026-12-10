using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;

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

    internal TreeSelectTreeView(TreeSelectBranchViews branchViews)
    {
        _branchViews = branchViews;
        SelectedItems = new TreeSelectNodeCollection();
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
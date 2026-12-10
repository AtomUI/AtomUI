using System.Collections;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal class TreeViewSelectTreeViewItem : TreeViewItem
{
    internal static readonly DirectProperty<TreeViewSelectTreeViewItem, bool> IsMaxSelectReachedProperty =
        AvaloniaProperty.RegisterDirect<TreeViewSelectTreeViewItem, bool>(nameof(IsMaxSelectReached),
            o => o.IsMaxSelectReached,
            (o, v) => o.IsMaxSelectReached = v);
    
    private bool _isMaxSelectReached;

    internal bool IsMaxSelectReached
    {
        get => _isMaxSelectReached;
        set => SetAndRaise(IsMaxSelectReachedProperty, ref _isMaxSelectReached, value);
    }
    
    private readonly TreeSelectBranchViews _branchViews;
    private TreeSelectNodeCollection? _childView;

    static TreeViewSelectTreeViewItem()
    {
        ItemsSourceProperty.OverrideMetadata<TreeViewSelectTreeViewItem>(new StyledPropertyMetadata<IEnumerable?>(
            coerce: static (owner, source) => ((TreeViewSelectTreeViewItem)owner).GetChildView(source)));
    }

    // A hierarchical data template may replace a row's children independently of the root source.
    private IEnumerable? GetChildView(IEnumerable? nodes)
    {
        if (!ReferenceEquals(_childView?.Nodes, nodes))
        {
            _childView = nodes is null ? null : _branchViews.Get(nodes);
        }
        return _childView;
    }

    internal TreeViewSelectTreeViewItem(TreeSelectBranchViews branchViews)
    {
        _branchViews = branchViews;
        // The containers are created at runtime, so the class marker is injected in the constructor. That covers every
        // nesting level and container recycling.
        Classes.Add(TreeSelectSemanticParts.PopupListItemClass);
    }

    /// <summary>
    /// Keeps the owning selection intact while Avalonia replaces or clears the child's items view, including
    /// when the container is recycled for another node.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ItemsSourceProperty && _branchViews is not null)
        {
            _branchViews.BeginRowSourceChange();
            try
            {
                base.OnPropertyChanged(change);
            }
            finally
            {
                _branchViews.EndRowSourceChange(change.GetOldValue<IEnumerable?>());
            }
            return;
        }

        base.OnPropertyChanged(change);
    }

    protected override void PrepareTreeViewItem(TreeViewItem treeViewItem, object? item, int index)
    {
        base.PrepareTreeViewItem(treeViewItem, item, index);
        treeViewItem.BindContainerProperty(TreeViewSelectTreeViewItem.IsMaxSelectReachedProperty, this[!TreeViewSelectTreeViewItem.IsMaxSelectReachedProperty]);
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
}
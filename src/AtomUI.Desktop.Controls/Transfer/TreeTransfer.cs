using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A transfer whose items are tree nodes. The source panel is the <see cref="SourceView" /> tree view; the target
/// panel lists the nodes whose keys are in <see cref="AbstractTransfer.TargetKeys" /> and pass the target filter.
/// </summary>
public partial class TreeTransfer : AbstractTransfer
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="SourceView" /> property.
    /// </summary>
    public static readonly StyledProperty<ITransferTreeView?> SourceViewProperty =
        AvaloniaProperty.Register<TreeTransfer, ITransferTreeView?>(nameof(SourceView));
    
    /// <summary>
    /// The tree view that lists the source items. The default is <see langword="null" />; when the value is still
    /// <see langword="null" /> after the control template is applied, a new <see cref="TransferTreeView" /> is created
    /// for it. Keys in <see cref="AbstractTransfer.TargetKeys" /> are masked on the source side.
    /// </summary>
    public ITransferTreeView? SourceView
    {
        get => GetValue(SourceViewProperty);
        set => SetValue(SourceViewProperty, value);
    }
    #endregion

    /// <summary>
    /// Calls the base implementation and creates a new
    /// <see cref="TransferTreeView" /> when <see cref="SourceView" /> is still <see langword="null" />.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (SourceView == null)
        {
            SetCurrentValue(SourceViewProperty, new TransferTreeView());
        }
    }

    private readonly HashSet<INotifyCollectionChanged> _childCollections = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<BindableTreeItemNode> _observedNodes = new(ReferenceEqualityComparer.Instance);
    private Dictionary<ITreeItemNode, ListItemData> _targetRows = new(ReferenceEqualityComparer.Instance);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SourceViewProperty)
        {
            if (change.OldValue is ITransferTreeView retired)
            {
                retired.SetSearchResult(null);
                retired.SetMaskedItems(null);
            }
            RefreshPanels();
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        UpdateObservers([], []);
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    private protected override void RebuildPanels(ISet<EntityKey> targetKeys)
    {
        var childCollections = new HashSet<INotifyCollectionChanged>(ReferenceEqualityComparer.Instance);
        var nodes = new HashSet<BindableTreeItemNode>(ReferenceEqualityComparer.Instance);
        var rows = new Dictionary<ITreeItemNode, ListItemData>(ReferenceEqualityComparer.Instance);
        List<IItemKey> roots = [];
        List<IItemKey> target = [];
        var paths = IsFilterEnabled && !string.IsNullOrEmpty(SourceFilterValue)
            ? new Dictionary<ITreeItemNode, bool>(ReferenceEqualityComparer.Instance) : null;

        bool Visit(ITreeItemNode node)
        {
            var children = node.Children;
            if (children is INotifyCollectionChanged collection)
            {
                childCollections.Add(collection);
            }
            if (node is BindableTreeItemNode bindable)
            {
                nodes.Add(bindable);
            }

            var onTarget = node.ItemKey is { } key && targetKeys.Contains(key);
            if (onTarget)
            {
                if (!_targetRows.TryGetValue(node, out var row) || !ReferenceEquals(row.Content, node.Header) ||
                    row.ItemKey != node.ItemKey || row.IsEnabled != node.IsEnabled)
                {
                    row = new ListItemData { ItemKey = node.ItemKey, Content = node.Header, IsEnabled = node.IsEnabled };
                }
                rows[node] = row;
                var visible = MatchesFilter(row, TargetFilterValue);
                TrackKey(node.ItemKey, node.IsEnabled, true, visible);
                if (visible)
                {
                    target.Add(row);
                }
            }
            var hasMatchingChild = false;
            foreach (var child in children)
            {
                hasMatchingChild |= Visit(child);
            }
            var show = paths is null || hasMatchingChild || MatchesFilter(node, SourceFilterValue);
            if (show && paths is not null)
            {
                paths[node] = hasMatchingChild;
            }
            if (!onTarget)
            {
                TrackKey(node.ItemKey, node.IsEnabled && node.IsIndicatorEnabled, false, show);
            }
            return show;
        }

        if (ItemsSource is not null)
        {
            foreach (var item in ItemsSource)
            {
                roots.Add(item);
                Visit((ITreeItemNode)item);
            }
        }
        _targetRows = rows;
        if (this.IsAttachedToVisualTree())
        {
            UpdateObservers(childCollections, nodes);
        }
        SetPanelItems(SourceViewSourceProperty, roots);
        SetPanelItems(TargetViewSourceProperty, target);
        SourceView?.SetMaskedItems(TargetKeys);
        SourceView?.SetSearchResult(paths);
    }

    private void UpdateObservers(HashSet<INotifyCollectionChanged> collections, HashSet<BindableTreeItemNode> nodes)
    {
        foreach (var old in _childCollections.Where(old => !collections.Contains(old)).ToArray())
        {
            old.CollectionChanged -= ChildrenChanged;
            _childCollections.Remove(old);
        }
        foreach (var current in collections)
        {
            if (_childCollections.Add(current))
            {
                current.CollectionChanged += ChildrenChanged;
            }
        }
        foreach (var old in _observedNodes.Where(old => !nodes.Contains(old)).ToArray())
        {
            old.PropertyChanged -= NodeChanged;
            _observedNodes.Remove(old);
        }
        foreach (var current in nodes)
        {
            if (_observedNodes.Add(current))
            {
                current.PropertyChanged += NodeChanged;
            }
        }
    }

    private void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs args) => RefreshPanels();

    private void NodeChanged(object? sender, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.Property == BindableTreeItemNode.ChildrenProperty || args.Property == BindableTreeItemNode.HeaderProperty ||
            args.Property == BindableTreeItemNode.ItemKeyProperty || args.Property == BindableTreeItemNode.IsEnabledProperty ||
            args.Property == BindableTreeItemNode.IsIndicatorEnabledProperty)
        {
            RefreshPanels();
        }
    }
}

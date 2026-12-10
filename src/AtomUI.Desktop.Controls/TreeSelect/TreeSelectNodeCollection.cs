using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using ItemCollection = AtomUI.Collections.ItemCollection;

namespace AtomUI.Desktop.Controls;

// Avalonia locates a row with Items.IndexOf and toggles it with SelectedItems.Contains/Remove.
// Both sides must compare data references, including the child lists supplied by hierarchical templates.
internal sealed class TreeSelectNodeCollection : ItemCollection, IList
{
    internal IEnumerable? Nodes { get; }
    internal bool IsRemovingItems { get; private set; }
    /// <summary>
    /// Reports a removal, replacement or reset after the candidate tree has processed the collection notification.
    /// </summary>
    internal event NotifyCollectionChangedEventHandler? RemovalCompleted;

    public TreeSelectNodeCollection()
    {
    }

    public TreeSelectNodeCollection(IEnumerable nodes)
    {
        Nodes = nodes;
        SetItemsSource(nodes);
    }

    internal override void OnSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (RemovalCompleted is null || e.Action is not (NotifyCollectionChangedAction.Remove or
                NotifyCollectionChangedAction.Replace or NotifyCollectionChangedAction.Reset))
        {
            base.OnSourceCollectionChanged(sender, e);
            return;
        }

        // The popup can clear or update individual rows during one collection edit. Publish the surviving
        // selection after all its collection listeners have processed the edit.
        var previous = IsRemovingItems;
        IsRemovingItems = true;
        try
        {
            base.OnSourceCollectionChanged(sender, e);
        }
        finally
        {
            IsRemovingItems = previous;
        }
        RemovalCompleted?.Invoke(this, e);
    }

    int IList.IndexOf(object? value) => TreeView.IndexOfReference(Source, value);

    bool IList.Contains(object? value) => TreeView.IndexOfReference(Source, value) >= 0;

    void IList.Remove(object? value)
    {
        if (IsReadOnly)
        {
            throw new InvalidOperationException("The items source is read-only.");
        }

        var index = TreeView.IndexOfReference(Source, value);
        if (index >= 0)
        {
            RemoveAt(index);
        }
    }
}

// The host and a realized row observe the same branch dispatch. Weak keys let branches disappear
// independently of the lifetime of the select or a recycled container.
internal sealed class TreeSelectBranchViews
{
    private readonly ConditionalWeakTable<IEnumerable, TreeSelectNodeCollection> _views = new();

    private int _rowSourceChangeDepth;
    private Action<IEnumerable?>? _reconcileSelection;

    internal void BeginRowSourceChange() => _rowSourceChangeDepth++;

    // Replacing an ItemsSource may only recycle a row. Read the owner's data after the outermost
    // change, when the temporary removal of the old containers is complete.
    internal bool DeferRowSelection(Action<IEnumerable?> reconcile)
    {
        if (_rowSourceChangeDepth == 0)
        {
            return false;
        }
        _reconcileSelection = reconcile;
        return true;
    }

    internal void EndRowSourceChange(IEnumerable? oldChildren)
    {
        if (--_rowSourceChangeDepth == 0 && _reconcileSelection is { } reconcile)
        {
            _reconcileSelection = null;
            reconcile(oldChildren ?? Array.Empty<object>());
        }
    }

    internal TreeSelectNodeCollection Get(IEnumerable children) =>
        children is INotifyCollectionChanged
            ? _views.GetValue(children, static source => new TreeSelectNodeCollection(source))
            : new TreeSelectNodeCollection(children);
}

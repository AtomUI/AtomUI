using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace AtomUI.Controls.Data;

/// <summary>
/// Ordered view rules. Edits are validated before mutation, including changes made through IList.
/// Holding the rule collection does not extend the owning view's lifetime.
/// </summary>
/// <typeparam name="T">
/// The rule for one level of a view operation.
/// </typeparam>
public abstract class ListDescriptionCollection<T> : ObservableCollection<T>
{
    private WeakReference<ListCollectionView>? _owner;

    internal void Attach(ListCollectionView? view)
    {
        _owner = view is null ? null : new(view);
    }

    private void VerifyChange()
    {
        if (_owner?.TryGetTarget(out var view) == true)
        {
            view.VerifyConfigurationChange();
        }
    }

    /// <inheritdoc />
    protected override void InsertItem(int index, T item)
    {
        VerifyChange();
        ArgumentNullException.ThrowIfNull(item);
        base.InsertItem(index, item);
    }

    /// <inheritdoc />
    protected override void SetItem(int index, T item)
    {
        VerifyChange();
        ArgumentNullException.ThrowIfNull(item);
        base.SetItem(index, item);
    }

    /// <inheritdoc />
    protected override void RemoveItem(int index)
    {
        VerifyChange();
        base.RemoveItem(index);
    }

    /// <inheritdoc />
    protected override void MoveItem(int oldIndex, int newIndex)
    {
        VerifyChange();
        base.MoveItem(oldIndex, newIndex);
    }

    /// <inheritdoc />
    protected override void ClearItems()
    {
        VerifyChange();
        if (Count != 0)
        {
            base.ClearItems();
        }
    }

    /// <inheritdoc />
    protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
    {
        if (_owner?.TryGetTarget(out var view) == true)
        {
            view.DescriptionsChanged(this);
        }
        base.OnCollectionChanged(e);
    }

    /// <summary>
    /// Appends a sequence of rules within one view refresh.
    /// </summary>
    /// <param name="items">
    /// Rules in evaluation order.
    /// </param>
    public void AddRange(IEnumerable<T> items)
    {
        VerifyChange();
        using var refresh = _owner?.TryGetTarget(out var view) == true ? view.DeferRefresh() : null;
        foreach (var item in items)
        {
            Add(item);
        }
    }
}

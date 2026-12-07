using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.ExceptionServices;

namespace AtomUI.Desktop.Controls;

internal sealed class NavEntryCollection : IList<INavEntry>,
                                                IList,
                                                INotifyCollectionChanged,
                                                INotifyPropertyChanged
{
    private readonly List<INavEntry> _entries = [];
    private readonly object _owner;
    private readonly Action<INavEntry> _validate;
    private readonly Action<INavEntry> _attach;
    private readonly Action<INavEntry> _detach;
    private readonly NavEntryOwnershipCoordinator _ownershipCoordinator;
    private bool _isReplacing;

    public NavEntryCollection(object owner,
                                  Action<INavEntry> validate,
                                  Action<INavEntry> attach,
                                  Action<INavEntry> detach)
    {
        _owner    = owner;
        _validate = validate;
        _attach   = attach;
        _detach   = detach;
        _ownershipCoordinator = new NavEntryOwnershipCoordinator(owner, () => _entries);
    }

    public event NotifyCollectionChangedEventHandler? CollectionChanged;
    public event PropertyChangedEventHandler? PropertyChanged;

    public int Count => _entries.Count;
    public bool IsReadOnly => false;

    bool IList.IsFixedSize => false;
    bool IList.IsReadOnly => false;
    bool ICollection.IsSynchronized => false;
    object ICollection.SyncRoot => ((ICollection)_entries).SyncRoot;

    public INavEntry this[int index]
    {
        get => _entries[index];
        set
        {
            EnsureCanMutate();
            var oldEntry = _entries[index];
            if (ReferenceEquals(oldEntry, value))
            {
                return;
            }

            // Parent callbacks and collection observers must see one committed replacement.
            // Reentrant writes to this collection would publish changes against an unfinished
            // Replace; writes to other owners still use the normal structural ownership checks.
            _isReplacing = true;
            try
            {
                Validate(value, index);
                var prospectiveEntries = _entries.ToList();
                prospectiveEntries[index] = value;
                _ownershipCoordinator.Validate(prospectiveEntries);
                _entries[index] = value;
                _ownershipCoordinator.Synchronize();

                List<Exception>? callbackExceptions = null;
                CompleteStep(() => _detach(oldEntry));
                CompleteStep(() => _attach(value));
                CompleteStep(RaiseIndexerChanged);
                CompleteStep(() => CollectionChanged?.Invoke(this,
                    new NotifyCollectionChangedEventArgs(
                        NotifyCollectionChangedAction.Replace,
                        value,
                        oldEntry,
                        index)));

                if (callbackExceptions is { Count: 1 })
                {
                    ExceptionDispatchInfo.Capture(callbackExceptions[0]).Throw();
                }
                else if (callbackExceptions is not null)
                {
                    throw new AggregateException(callbackExceptions);
                }

                void CompleteStep(Action callback)
                {
                    try
                    {
                        callback();
                    }
                    catch (Exception exception)
                    {
                        // The collection is committed. Finish parent projection and notification
                        // before propagating every callback failure to the caller.
                        (callbackExceptions ??= []).Add(exception);
                    }
                }
            }
            finally
            {
                _isReplacing = false;
            }
        }
    }

    object? IList.this[int index]
    {
        get => this[index];
        set => this[index] = NavEntryValidation.Validate(value, _owner, index);
    }

    public void Add(INavEntry item)
    {
        Insert(_entries.Count, item);
    }

    int IList.Add(object? value)
    {
        Add(NavEntryValidation.Validate(value, _owner, Count));
        return Count - 1;
    }

    public void AddRange(IEnumerable<INavEntry> entries)
    {
        EnsureCanMutate();
        ArgumentNullException.ThrowIfNull(entries);

        var additions = entries.ToArray();
        for (var index = 0; index < additions.Length; index++)
        {
            Validate(additions[index], _entries.Count + index);
        }

        var insertionIndex = _entries.Count;
        var isIncrementalAppend = _ownershipCoordinator.TryValidateAppend(additions, insertionIndex);
        if (!isIncrementalAppend)
        {
            var prospectiveEntries = _entries.Concat(additions).ToArray();
            _ownershipCoordinator.Validate(prospectiveEntries);
        }

        if (additions.Length == 0)
        {
            return;
        }

        _entries.AddRange(additions);
        SynchronizeOwnership(isIncrementalAppend, additions, insertionIndex);
        foreach (var entry in additions)
        {
            _attach(entry);
        }

        RaiseCountAndIndexerChanged();
        CollectionChanged?.Invoke(this,
            new NotifyCollectionChangedEventArgs(
                NotifyCollectionChangedAction.Add,
                additions,
                insertionIndex));
    }

    public void Clear()
    {
        EnsureCanMutate();
        if (_entries.Count == 0)
        {
            return;
        }

        var oldEntries = _entries.ToArray();
        _entries.Clear();
        foreach (var entry in oldEntries)
        {
            _detach(entry);
        }
        _ownershipCoordinator.Synchronize();

        RaiseCountAndIndexerChanged();
        CollectionChanged?.Invoke(this,
            new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }

    public bool Contains(INavEntry item)
    {
        return _entries.Contains(item);
    }

    bool IList.Contains(object? value)
    {
        return value is INavEntry entry && Contains(entry);
    }

    public void CopyTo(INavEntry[] array, int arrayIndex)
    {
        _entries.CopyTo(array, arrayIndex);
    }

    void ICollection.CopyTo(Array array, int index)
    {
        ((ICollection)_entries).CopyTo(array, index);
    }

    public IEnumerator<INavEntry> GetEnumerator()
    {
        return _entries.GetEnumerator();
    }

    public int IndexOf(INavEntry item)
    {
        return _entries.IndexOf(item);
    }

    int IList.IndexOf(object? value)
    {
        return value is INavEntry entry ? IndexOf(entry) : -1;
    }

    public void Insert(int index, INavEntry item)
    {
        EnsureCanMutate();
        Validate(item, index);
        var insertedEntries     = new[] { item };
        var isIncrementalAppend = _ownershipCoordinator.TryValidateAppend(insertedEntries, index);
        if (!isIncrementalAppend)
        {
            var prospectiveEntries = _entries.ToList();
            prospectiveEntries.Insert(index, item);
            _ownershipCoordinator.Validate(prospectiveEntries);
        }

        _entries.Insert(index, item);
        SynchronizeOwnership(isIncrementalAppend, insertedEntries, index);
        _attach(item);
        RaiseCountAndIndexerChanged();
        CollectionChanged?.Invoke(this,
            new NotifyCollectionChangedEventArgs(
                NotifyCollectionChangedAction.Add,
                item,
                index));
    }

    void IList.Insert(int index, object? value)
    {
        Insert(index, NavEntryValidation.Validate(value, _owner, index));
    }

    public bool Remove(INavEntry item)
    {
        EnsureCanMutate();
        var index = _entries.IndexOf(item);
        if (index < 0)
        {
            return false;
        }

        RemoveAt(index);
        return true;
    }

    void IList.Remove(object? value)
    {
        if (value is INavEntry entry)
        {
            Remove(entry);
        }
    }

    public void RemoveAt(int index)
    {
        EnsureCanMutate();
        var oldEntry = _entries[index];
        _entries.RemoveAt(index);
        _detach(oldEntry);
        _ownershipCoordinator.Synchronize();
        RaiseCountAndIndexerChanged();
        CollectionChanged?.Invoke(this,
            new NotifyCollectionChangedEventArgs(
                NotifyCollectionChangedAction.Remove,
                oldEntry,
                index));
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void EnsureCanMutate()
    {
        if (_isReplacing)
        {
            throw new InvalidOperationException(
                "Cannot modify a navigation entry collection while its replacement is being applied or notified.");
        }
    }

    private void Validate(INavEntry? entry, int index)
    {
        var validatedEntry = NavEntryValidation.Validate(entry, _owner, index);
        _validate(validatedEntry);
        NavEntryOwnership.EnsureCanAttach(validatedEntry, _owner);
    }

    private void SynchronizeOwnership(bool isIncrementalAppend, IList insertedEntries, int index)
    {
        // An append validated incrementally before the write is applied the same way; anything else
        // reconciles the whole scope.
        if (!isIncrementalAppend || !_ownershipCoordinator.TrySynchronizeAppend(insertedEntries, index))
        {
            _ownershipCoordinator.Synchronize();
        }
    }

    private void RaiseCountAndIndexerChanged()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
        RaiseIndexerChanged();
    }

    private void RaiseIndexerChanged()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
    }
}

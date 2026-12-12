using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia.Collections;

namespace AtomUI.Controls.Data;

internal sealed partial class ListCollectionView
{
    private Type? ItemType(ListCollectionEntryStore store)
    {
        if (_descriptor is not null)
        {
            return _descriptor.DataType;
        }

        var itemType = GetDeclaredItemType(SourceCollection);
        return itemType is not null && itemType != typeof(object)
            ? itemType
            : store.Entries.FirstOrDefault(entry => entry.Item is not null)?.Item?.GetType();
    }

    private static Type? GetDeclaredItemType(IEnumerable source)
    {
        var sourceType = source.GetType();
        if (sourceType.IsSZArray)
        {
            return sourceType.GetElementType();
        }

        // A closed list's element type is part of its type signature and survives trimming.
        for (Type? type = sourceType; type is not null; type = type.BaseType)
        {
            if (!type.IsConstructedGenericType)
            {
                continue;
            }

            var definition = type.GetGenericTypeDefinition();
            if (definition == typeof(List<>) || definition == typeof(Collection<>) ||
                definition == typeof(ReadOnlyCollection<>) || definition == typeof(AvaloniaList<>))
            {
                return type.GetGenericArguments()[0];
            }
        }

        // A covariant cast alone would also match every base type of the row. The bound method
        // retains the declared IEnumerator<T> and reading its signature never replays the source.
        if (source is IEnumerable<object?> items)
        {
            Func<IEnumerator<object?>> getEnumerator = items.GetEnumerator;
            var result = getEnumerator.Method.ReturnType;
            if (result.IsConstructedGenericType && result.GetGenericTypeDefinition() == typeof(IEnumerator<>))
            {
                return result.GetGenericArguments()[0];
            }
        }

        return DataMemberAccessorRegistry.FindCollectionItemType(source);
    }

    private Func<object>? GetFactory()
    {
        if (_descriptor is not null)
        {
            return _descriptor.NewItemFactory;
        }
        return ItemType(_store) is { } type && DataMemberAccessorRegistry.TryGet(type, out var descriptor)
            ? descriptor.NewItemFactory : null;
    }

    [UnconditionalSuppressMessage("Trimming", "IL2075",
        Justification = "Dynamic runtimes may use a default constructor. NativeAOT requires a generated or explicit factory.")]
    private ConstructorInfo? FindConstructor()
    {
        return RuntimeFeature.IsDynamicCodeSupported ? ItemType(_store)?.GetConstructor(Type.EmptyTypes) : null;
    }

    private IList EditableSource(bool resize = true)
    {
        VerifyReadable();
        VerifyWrite();
        if (SourceCollection is not IList source || source.IsReadOnly || (resize && source.IsFixedSize))
        {
            throw new NotSupportedException("The source does not support this edit.");
        }
        if (_sourceInvalid || _pendingStore is not null)
        {
            throw new InvalidOperationException("Refresh the source before editing its entries.");
        }
        return source;
    }

    public object AddNew()
    {
        if (IsAddingNew)
        {
            CommitNew();
        }
        var source = EditableSource();
        var item = GetFactory()?.Invoke() ?? FindConstructor()?.Invoke(null)
            ?? throw new InvalidOperationException("A factory or public default constructor is required to add a record.");
        int index;
        _sourceEdit = null;
        _writingSource = true;
        try
        {
            index = source.Add(item);
            if (_sourceEdit is { Action: NotifyCollectionChangedAction.Add, NewStartingIndex: >= 0 } actual)
            {
                index = actual.NewStartingIndex;
            }
        }
        catch
        {
            _sourceInvalid = true;
            throw;
        }
        finally
        {
            _sourceEdit = null;
            _writingSource = false;
        }

        if (_sourceInvalid || index < 0 || index > SourceCount || source.Count != SourceCount + 1)
        {
            _sourceInvalid = true;
            throw new InvalidOperationException("The source did not insert a single draft at the reported position.");
        }
        var next = _store.Fork();
        var change = next.Add(index, new[] { item });
        _pendingStore = next;
        _pendingChange = change;
        _draft = change.NewEntries[0];
        _editChanged = true;
        try
        {
            (item as IEditableObject)?.BeginEdit();
        }
        catch
        {
            _draft = null;
            _pendingChange = null;
            _pendingStore = null;
            _editChanged = false;
            _writingSource = true;
            try
            {
                source.RemoveAt(index);
            }
            catch
            {
                _sourceInvalid = true;
                throw;
            }
            finally
            {
                _sourceEdit = null;
                _writingSource = false;
            }
            throw;
        }
        Invalidate();
        return item;
    }

    public void CancelNew()
    {
        VerifyReadable();
        VerifyWrite();
        if (_draft is not { } draft)
        {
            return;
        }
        var source = EditableSource();
        if (!_store.TryGetSourceIndex(draft.Id, out var index))
        {
            throw new InvalidOperationException("The draft no longer belongs to this source.");
        }
        _writingSource = true;
        try
        {
            source.RemoveAt(index);
        }
        catch
        {
            _sourceInvalid = true;
            throw;
        }
        finally
        {
            _sourceEdit = null;
            _writingSource = false;
        }
        _draft = null;
        _editChanged = true;
        try
        {
            (draft.Item as IEditableObject)?.CancelEdit();
        }
        finally
        {
            QueueChange(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, draft.Item, index));
        }
    }

    public void CommitNew()
    {
        VerifyReadable();
        VerifyWrite();
        if (_draft is null)
        {
            return;
        }
        (_draft.Item as IEditableObject)?.EndEdit();
        _draft = null;
        _editChanged = true;
        Invalidate();
    }

    public void Remove(object? item)
    {
        var index = IndexOf(item);
        if (index >= 0)
        {
            RemoveAt(index);
        }
    }

    public void RemoveAt(int index)
    {
        VerifyConfigurationChange();
        var source = EditableSource();
        var slot = SourceIndexAt(index);
        var item = source[slot];
        source.RemoveAt(slot);
        RecordSilentEdit(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, slot));
    }

    private int SourceIndexAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
        if (_projection.EntryAt(index) is not { } entry || !_store.TryGetSourceIndex(entry.Id, out var slot))
        {
            throw new InvalidOperationException("A group header has no editable source position.");
        }
        return slot;
    }

    private void RecordSilentEdit(NotifyCollectionChangedEventArgs args)
    {
        if (SourceCollection is not INotifyCollectionChanged)
        {
            ProcessCollectionChanged(args);
        }
    }

    object? IList.this[int index]
    {
        get => GetItemAt(index);
        set
        {
            VerifyConfigurationChange();
            var source = EditableSource(resize: false);
            var slot = SourceIndexAt(index);
            var old = source[slot];
            source[slot] = value;
            RecordSilentEdit(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, value, old, slot));
        }
    }

    int IList.Add(object? value)
    {
        VerifyConfigurationChange();
        var source = EditableSource();
        var index = source.Add(value);
        RecordSilentEdit(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, value, index));
        return _store.TryGetEntry(index, out var entry) && TryGetViewIndex(entry!.Id, out var visible) ? visible : -1;
    }

    void IList.Insert(int index, object? value)
    {
        VerifyConfigurationChange();
        var source = EditableSource();
        var slot = index == Count ? source.Count : SourceIndexAt(index);
        source.Insert(slot, value);
        RecordSilentEdit(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, value, slot));
    }

    void IList.Clear()
    {
        VerifyConfigurationChange();
        EditableSource().Clear();
        RecordSilentEdit(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }

    bool IList.IsReadOnly => SourceCollection is not IList { IsReadOnly: false };
    bool IList.IsFixedSize => SourceCollection is not IList { IsFixedSize: false };
    bool ICollection.IsSynchronized => false;
    object ICollection.SyncRoot => this;
}

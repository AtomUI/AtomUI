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
    private Type SortItemType(ListCollectionEntryStore store)
    {
        if (DeclaredItemType() is { } declared && (declared != typeof(object) || _descriptor is not null))
        {
            return declared;
        }

        // A non-generic collection may contain sibling types. Find a type valid for every stored
        // occurrence without enumerating the source again. An empty view has no values to compare.
        Type? common = null;
        foreach (var entry in store.Entries)
        {
            if (entry.Item is not { } item)
            {
                continue;
            }
            var type = item.GetType();
            common ??= type;
            while (!common.IsAssignableFrom(type))
            {
                common = common.BaseType ?? typeof(object);
            }
            if (common == typeof(object))
            {
                break;
            }
        }
        return common ?? typeof(object);
    }

    private Type? DeclaredItemType()
    {
        if (_descriptor is not null)
        {
            return _descriptor.DataType;
        }

        var source = SourceCollection;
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

        // A covariant IEnumerable<object> method group can resolve to whichever generic interface
        // was declared first. Only accept an unambiguous collection match from registered descriptors.
        return DataMemberAccessorRegistry.FindCollectionItemType(source);
    }

    private Func<object>? GetFactory()
    {
        if (_descriptor?.NewItemFactory is { } factory)
        {
            return factory;
        }
        return DeclaredItemType() is { } type && DataMemberAccessorRegistry.TryGet(type, out var descriptor)
            ? descriptor.NewItemFactory : null;
    }

    [UnconditionalSuppressMessage("Trimming", "IL2075",
        Justification = "Dynamic runtimes may use a default constructor. NativeAOT requires a generated or explicit factory.")]
    private ConstructorInfo? FindConstructor()
    {
        if (!RuntimeFeature.IsDynamicCodeSupported)
        {
            return null;
        }
        var type = DeclaredItemType();
        return type is null || type.IsAbstract || type == typeof(object) && _descriptor is null
            ? null
            : type.GetConstructor(Type.EmptyTypes);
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
        var factory = GetFactory();
        var item = factory is null ? FindConstructor()?.Invoke(null) : factory();
        if (item is null)
        {
            throw new InvalidOperationException("A factory or public default constructor must supply a non-null record.");
        }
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

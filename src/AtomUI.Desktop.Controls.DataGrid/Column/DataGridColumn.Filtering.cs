using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Avalonia.Utilities;

namespace AtomUI.Desktop.Controls;

public abstract partial class DataGridColumn
{
    // Only values supplied before a field and source are available may initialize a query.
    // Values projected by a previous owner must never be replayed when the column is reinserted.
    internal IList? PendingFilterValues { get; private set; }

    private INotifyCollectionChanged? _subscribedFilterItems;
    private TargetWeakEventSubscriber<DataGridColumn, NotifyCollectionChangedEventArgs>? _filterItemsSubscriber;
    private INotifyCollectionChanged? _selectedValuesSource;
    private TargetWeakEventSubscriber<DataGridColumn, NotifyCollectionChangedEventArgs>? _selectedValuesSubscriber;

    private void ObserveSelectedValues(IList? values)
    {
        var source = values as INotifyCollectionChanged;
        if (ReferenceEquals(source, _selectedValuesSource))
        {
            return;
        }
        if (_selectedValuesSource is not null)
        {
            WeakEvents.CollectionChanged.Unsubscribe(_selectedValuesSource, _selectedValuesSubscriber!);
        }
        _selectedValuesSource = source;
        if (source is not null)
        {
            _selectedValuesSubscriber ??= new(this, static (column, _, _, _) => column.ApplySelectedValues());
            WeakEvents.CollectionChanged.Subscribe(source, _selectedValuesSubscriber);
        }
    }

    private void ConnectSelectedFilterValues()
    {
        ObserveSelectedValues(SelectedFilterValues);
        if (OwningGrid is not { } grid || FieldId is not { } field)
        {
            return;
        }
        var filter = grid.GetColumnFilter(field);
        if (filter.HasValue || PendingFilterValues is null)
        {
            ProjectFilterValues(filter);
        }
        else
        {
            ApplySelectedValues();
        }
    }

    // Compiled bindings can publish the selection before the evaluator. A local field with no
    // declared operators becomes filterable when the evaluator arrives.
    internal bool IsAwaitingFilterEvaluator(IDataGridSource source, DataGridFieldId field) =>
        source is IDataGridLocalSource && OwningGrid?.FindFilterEvaluator(field) is null &&
        source.Schema.TryGetField(field, out var schemaField) && schemaField.FilterOperators.IsEmpty;

    internal void ApplySelectedValues()
    {
        var selected = SelectedFilterValues;
        if (OwningGrid is not { ItemsSource: { } source } grid || FieldId is not { } field ||
            selected is { Count: > 0 } && IsAwaitingFilterEvaluator(source, field))
        {
            PendingFilterValues = selected;
            return;
        }
        PendingFilterValues = null;
        if (MatchesFilter(selected, grid.GetColumnFilter(field)))
        {
            return;
        }

        try
        {
            grid.SetFilter(field, selected ?? Array.Empty<object>());
        }
        finally
        {
            // The edit may have refused to commit, or a query handler may have replaced this intent.
            ProjectFilterValues(grid.GetColumnFilter(field));
        }
    }

    private static bool MatchesFilter(IList? values, DataGridFilter? filter)
    {
        var count = values?.Count ?? 0;
        if (count != (filter?.Values.Length ?? 0))
        {
            return false;
        }
        for (var i = 0; i < count; i++)
        {
            if (!DataGridScalar.TryFromValue(values![i], out var value) || value != filter!.Value.Values[i])
            {
                return false;
            }
        }
        return true;
    }

    internal void ProjectFilterValues(DataGridFilter? filter)
    {
        PendingFilterValues = null;
        if (MatchesFilter(SelectedFilterValues, filter))
        {
            return;
        }

        WriteFilterValues(filter.HasValue
            ? GetFilterObjects(filter.Value, OwningGrid?.ItemsSource?.Schema)
            : Array.Empty<object?>());
    }

    private void WriteFilterValues(IReadOnlyList<object?> values)
    {
        var selected = SelectedFilterValues;
        if (selected is null || selected.IsReadOnly || selected.IsFixedSize)
        {
            SetCurrentValue(SelectedFilterValuesProperty, new ObservableCollection<object?>(values));
            return;
        }

        // Only user changes should submit a query. Detach this observer while preserving the
        // caller's collection instance and its notifications to the rest of the view model.
        ObserveSelectedValues(null);
        try
        {
            for (var i = 0; i < values.Count; i++)
            {
                if (i >= selected.Count)
                {
                    selected.Add(values[i]);
                }
                else if (!Equals(selected[i], values[i]))
                {
                    selected[i] = values[i];
                }
            }
            while (selected.Count > values.Count)
            {
                selected.RemoveAt(selected.Count - 1);
            }
        }
        finally
        {
            if (OwningGrid is not null)
            {
                ObserveSelectedValues(SelectedFilterValues);
            }
        }
    }

    internal static object?[] GetFilterObjects(DataGridFilter filter, DataGridSourceSchema? schema)
    {
        Type? fieldType = null;
        if (schema?.TryGetField(filter.Field, out var field) == true)
        {
            fieldType = Nullable.GetUnderlyingType(field.ValueType) ?? field.ValueType;
        }
        var values = new object?[filter.Values.Length];
        for (var i = 0; i < values.Length; i++)
        {
            var scalar = filter.Values[i];
            var value = scalar.ToValue();
            // Scalar storage widens integral and floating point values. A typed list expects the
            // original CLR width even when an external query supplied the values.
            if (value is long && (fieldType == typeof(int) || fieldType == typeof(short) || fieldType == typeof(sbyte)) ||
                value is ulong && (fieldType == typeof(uint) || fieldType == typeof(ushort) || fieldType == typeof(byte)) ||
                value is double && fieldType == typeof(float))
            {
                value = Convert.ChangeType(value, fieldType!, System.Globalization.CultureInfo.InvariantCulture);
            }
            values[i] = value;
        }
        return values;
    }

    internal bool HasFilterItems
    {
        get
        {
            if (Filters is not { } items)
            {
                return false;
            }

            foreach (var item in items)
            {
                if (item is not null)
                {
                    return true;
                }
            }
            return false;
        }
    }

    internal IEnumerable<DataGridFilterItem> GetEffectiveFilterItems()
    {
        if (Filters is not { } items)
        {
            yield break;
        }

        foreach (var item in items)
        {
            if (item is not null)
            {
                yield return item as DataGridFilterItem ?? new DataGridFilterItem
                {
                    Text  = item.ToString() ?? string.Empty,
                    Value = item
                };
            }
        }
    }

    // A shared option list can outlive the entire grid. Only the column observes it, including
    // when the header has no template or the filter popup has never been opened.
    private void ObserveFilterItems(IEnumerable? items)
    {
        var source = items as INotifyCollectionChanged;
        if (ReferenceEquals(source, _subscribedFilterItems))
        {
            return;
        }

        if (_subscribedFilterItems is not null)
        {
            WeakEvents.CollectionChanged.Unsubscribe(_subscribedFilterItems, _filterItemsSubscriber!);
        }
        _subscribedFilterItems = source;
        if (source is not null)
        {
            _filterItemsSubscriber ??= new(this, static (column, _, _, _) => column.NotifyFilterItemsChanged());
            WeakEvents.CollectionChanged.Subscribe(source, _filterItemsSubscriber);
        }
    }

    private void NotifyFilterItemsChanged()
    {
        if (HasHeaderCell)
        {
            HeaderCell.NotifyFilterItemsChanged();
        }
        OwningGrid?.RefreshPopupPinnedOpenFilterTarget();
    }
}

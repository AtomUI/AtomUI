// (c) Copyright Microsoft Corporation.
// This source is subject to the Microsoft Public License (Ms-PL).
// Please see http://go.microsoft.com/fwlink/?LinkID=131993 for details.
// All other rights reserved.

using Avalonia;

namespace AtomUI.Desktop.Controls;

internal partial class DataGridColumnHeader
{
    #region 内部属性定义

    internal static readonly DirectProperty<DataGridColumnHeader, bool> IsUserFilteringEnabledProperty =
        AvaloniaProperty.RegisterDirect<DataGridColumnHeader, bool>(
            nameof(IsUserFilteringEnabled),
            o => o.IsUserFilteringEnabled,
            (o, v) => o.IsUserFilteringEnabled = v);

    private bool _canUserFilter = false;

    internal bool IsUserFilteringEnabled
    {
        get => _canUserFilter;
        set => SetAndRaise(IsUserFilteringEnabledProperty, ref _canUserFilter, value);
    }

    #endregion

    private DataGridFilterIndicator? _filterIndicator;

    #region 内部协作 API

    internal void CloseFilterPopupForLifecycle()
    {
        _filterIndicator?.ClosePopupForLifecycle();
    }

    internal void NotifyFilterConfigurationChanged()
    {
        if (_filterIndicator is null || OwningColumn is null)
        {
            return;
        }

        _filterIndicator.FilterPresenterMode = OwningColumn.FilterPresenterMode;
        _filterIndicator.IsMultipleSelectionEnabled =
            OwningColumn.FilterSelectionMode == DataGridFilterSelectionMode.Multiple;
    }

    #endregion

    private void HandleFilterRequest(IReadOnlyList<object> values)
    {
        if (OwningGrid is not { } grid || OwningColumn is not { } column)
        {
            return;
        }

        void Apply()
        {
            if (OwningColumn != column || column.OwningGrid != grid)
            {
                return;
            }
            if (!grid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true) || !column.EffectiveCanUserFilter)
            {
                NotifySelectedFilterValuesChanged();
                return;
            }

            var args = new DataGridColumnFilterEventArgs(column, values);
            grid.OnFiltering(args);
            if (args.Handled)
            {
                NotifySelectedFilterValuesChanged();
            }
            else if (OwningColumn == column && column.OwningGrid == grid && column.EffectiveCanUserFilter &&
                     column.FieldId is { } field)
            {
                grid.SetFilter(field, args.FilterValues);
            }
        }

        if (!grid.WaitForLostFocus(Apply))
        {
            Apply();
        }
    }
}

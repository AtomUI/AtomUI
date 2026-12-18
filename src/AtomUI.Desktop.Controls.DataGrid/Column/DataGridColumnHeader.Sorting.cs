// (c) Copyright Microsoft Corporation.
// This source is subject to the Microsoft Public License (Ms-PL).
// Please see http://go.microsoft.com/fwlink/?LinkID=131993 for details.
// All other rights reserved.

using System.ComponentModel;
using AtomUI.Desktop.Controls.Utils;
using Avalonia;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

internal enum DataGridSortTooltipType
{
    Cancel,
    Ascending,
    Descending,
}

internal partial class DataGridColumnHeader
{
    #region 公共属性定义

    public static readonly StyledProperty<DataGridSortTooltipType> SortTooltipTypeProperty =
        AvaloniaProperty.Register<DataGridColumnHeader, DataGridSortTooltipType>(nameof(SortTooltipType));

    public DataGridSortDirections SupportedSortDirections
    {
        get => GetValue(SupportedSortDirectionsProperty);
        set => SetValue(SupportedSortDirectionsProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<DataGridColumnHeader, bool> IsUserSortingEnabledProperty =
        AvaloniaProperty.RegisterDirect<DataGridColumnHeader, bool>(
            nameof(IsUserSortingEnabled),
            o => o.IsUserSortingEnabled,
            (o, v) => o.IsUserSortingEnabled = v);

    internal static readonly DirectProperty<DataGridColumnHeader, ListSortDirection?> CurrentSortingStateProperty =
        AvaloniaProperty.RegisterDirect<DataGridColumnHeader, ListSortDirection?>(
            nameof(CurrentSortingState),
            o => o.CurrentSortingState,
            (o, v) => o.CurrentSortingState = v);

    internal static readonly StyledProperty<DataGridSortDirections> SupportedSortDirectionsProperty =
        DataGridColumn.SupportedSortDirectionsProperty.AddOwner<DataGridColumnHeader>();

    internal static readonly DirectProperty<DataGridColumnHeader, bool> IsSorterTooltipVisibleProperty =
        AvaloniaProperty.RegisterDirect<DataGridColumnHeader, bool>(
            nameof(IsSorterTooltipVisible),
            o => o.IsSorterTooltipVisible,
            (o, v) => o.IsSorterTooltipVisible = v);

    private bool _canUserSort = false;

    internal bool IsUserSortingEnabled
    {
        get => _canUserSort;
        set => SetAndRaise(IsUserSortingEnabledProperty, ref _canUserSort, value);
    }

    private ListSortDirection? _currentSortingState;

    internal ListSortDirection? CurrentSortingState
    {
        get => _currentSortingState;
        set => SetAndRaise(CurrentSortingStateProperty, ref _currentSortingState, value);
    }

    private bool _isSorterTooltipVisible;

    internal bool IsSorterTooltipVisible
    {
        get => _isSorterTooltipVisible;
        set => SetAndRaise(IsSorterTooltipVisibleProperty, ref _isSorterTooltipVisible, value);
    }

    internal DataGridSortTooltipType SortTooltipType
    {
        get => GetValue(SortTooltipTypeProperty);
        set => SetValue(SortTooltipTypeProperty, value);
    }

    #endregion

    private void NotifyPropertyChangedForSorting(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsSorterTooltipVisibleProperty ||
            change.Property == CurrentSortingStateProperty ||
            change.Property == SupportedSortDirectionsProperty)
        {
            ConfigureIsSorterTooltipVisible();
        }
    }

    private void ConfigureIsSorterTooltipVisible()
    {
        if (!IsSorterTooltipVisible || SupportedSortDirections == DataGridSortDirections.None)
        {
            return;
        }

        var next = DataGridSortPolicy.NextDirection(OwningColumn?.SortState.Direction, SupportedSortDirections);
        SortTooltipType = next switch
        {
            DataGridSortDirection.Ascending  => DataGridSortTooltipType.Ascending,
            DataGridSortDirection.Descending => DataGridSortTooltipType.Descending,
            _                                => DataGridSortTooltipType.Cancel
        };
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        HandlePointerEntered(e);
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        HandlePointerExited(e);
    }

    #region 内部协作 API

    internal void InvokeProcessSort(KeyModifiers keyModifiers)
    {
        if (OwningGrid is not { } grid || OwningColumn is not { } column ||
            grid.WaitForLostFocus(() => InvokeProcessSort(keyModifiers)) ||
            !grid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true) ||
            column.OwningGrid != grid || !column.EffectiveCanUserSort ||
            column.FieldId is not { } field)
        {
            return;
        }

        var args = new DataGridColumnEventArgs(column);
        grid.OnSorting(args);
        if (args.Handled || column.OwningGrid != grid || column.FieldId != field || !column.EffectiveCanUserSort)
        {
            return;
        }

        KeyboardHelper.GetMetaKeyState(this, keyModifiers, out _, out var shift);
        grid.ApplySortGesture(field, shift, column.EffectiveSupportedSortDirections);
    }

    #endregion
}

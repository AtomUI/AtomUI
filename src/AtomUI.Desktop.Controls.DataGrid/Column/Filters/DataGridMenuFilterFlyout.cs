using System.Reactive.Disposables;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

internal class DataGridMenuFilterFlyout : MenuFlyout
{
    public event EventHandler<DataGridFilterValuesSelectedEventArgs>? FilterValuesSelected;
    internal Func<bool>? ShouldFilterOnPassiveClose { get; set; }
    internal bool IsActiveShutdown;
    private CompositeDisposable? _presenterBindings;

    protected override Control CreatePresenter()
    {
        // The popup creates its presenter outside a ControlTheme. Keep the live item source
        // across reopens and release the old presenter before attaching the replacement.
        _presenterBindings?.Dispose();
        _presenterBindings = new CompositeDisposable(9);
        Presenter = new DataGridMenuFilterFlyoutPresenter { MenuFlyout = this };
        BindMenuPresenter(Presenter, _presenterBindings);
        return Presenter;
    }

    protected override void OnOpened()
    {
        base.OnOpened();
        IsActiveShutdown = false;
    }

    protected override void OnClosed()
    {
        base.OnClosed();
        if (!IsActiveShutdown && ShouldFilterOnPassiveClose?.Invoke() != true)
        {
            return;
        }

        var selectedItems = Popup.Child is DataGridMenuFilterFlyoutPresenter presenter
            ? presenter.GetFilterValues()
            : DataGridFilterValuesSelectedEventArgs.EmptyValues;
        var commitKind = IsActiveShutdown
            ? DataGridFilterValuesCommitKind.Confirmed
            : DataGridFilterValuesCommitKind.PassiveClose;
        NotifyFilterValuesSelected(new DataGridFilterValuesSelectedEventArgs(commitKind, selectedItems));
    }

    internal void NotifyFilterValuesSelected(DataGridFilterValuesSelectedEventArgs e)
    {
        FilterValuesSelected?.Invoke(this, e);
    }
}

internal class DataGridFilterMenuItem : MenuItem
{
    public object? FilterValue { get; set; }
    public DataGridMenuFilterFlyoutPresenter? OwningPresenter { get; set; }

    static DataGridFilterMenuItem()
    {
        StaysOpenOnClickProperty.OverrideDefaultValue<DataGridFilterMenuItem>(false);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != IsCheckedProperty)
        {
            return;
        }

        if (ToggleType == MenuItemToggleType.Radio)
        {
            if (!IsChecked)
            {
                return;
            }

            if (OwningPresenter != null)
            {
                ClearCheckStateRecursive(OwningPresenter);
                OwningPresenter.NotifyFilterSelectionChanged();
            }
            return;
        }

        OwningPresenter?.NotifyFilterSelectionChanged();
    }

    private void ClearCheckStateRecursive(SelectingItemsControl itemsControl)
    {
        for (var i = 0; i < itemsControl.ItemCount; i++)
        {
            var item = DataGridMenuFilterFlyoutPresenter.GetFilterItem(itemsControl, i);
            if (item is MenuItem filterMenuItem)
            {
                ClearCheckStateRecursive(filterMenuItem);
            }
        }

        if (itemsControl is MenuItem menuItem && menuItem != this)
        {
            menuItem.IsChecked = false;
        }
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is DataGridFilterMenuItem menuItem)
        {
            menuItem.OwningPresenter = OwningPresenter;
        }
    }
}

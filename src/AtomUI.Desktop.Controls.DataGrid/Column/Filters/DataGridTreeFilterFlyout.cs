using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

internal class DataGridTreeFilterFlyout : TreeViewFlyout
{
    #region 公共属性定义

    public ItemToggleType ToggleType
    {
        get => GetValue(ToggleTypeProperty);
        set => SetValue(ToggleTypeProperty, value);
    }

    #endregion

    #region 公共事件定义

    public event EventHandler<DataGridFilterValuesSelectedEventArgs>? FilterValuesSelected;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<ItemToggleType> ToggleTypeProperty =
        TreeView.ToggleTypeProperty.AddOwner<DataGridTreeFilterFlyout>();

    internal Func<bool>? ShouldFilterOnPassiveClose { get; set; }

    #endregion

    #region 运行时字段

    internal bool IsActiveShutdown = false;

    #endregion

    #region 内部协作 API

    // The filter has Dropdown semantics regardless of its tree content.
    internal override AbstractMotion GetDefaultOpenMotion() => PopupMotionDefaults.DropdownOpen;
    internal override MotionSlot OpenMotionSlot => MotionSlot.DropdownOpen;

    internal override AbstractMotion GetDefaultCloseMotion() => PopupMotionDefaults.DropdownClose;
    internal override MotionSlot CloseMotionSlot => MotionSlot.DropdownClose;

    #endregion

    #region 控件 API

    private CompositeDisposable? _presenterBindings;

    protected override Control CreatePresenter()
    {
        // The popup creates its presenter outside a ControlTheme. Keep the live item source
        // across reopens and release the old presenter before attaching the replacement.
        _presenterBindings?.Dispose();
        _presenterBindings = new CompositeDisposable(9);
        var presenter = new DataGridTreeFilterFlyoutPresenter
        {
            IsDefaultExpandAll = true,
            TreeViewFlyout     = this
        };
        Presenter = presenter;
        BindItemsPresenter(presenter, Items, ItemTemplateProperty, _presenterBindings);
        _presenterBindings.Add(presenter.Bind(DataGridTreeFilterFlyoutPresenter.ToggleTypeProperty,
            this[!ToggleTypeProperty]));
        return presenter;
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

        var selectedItems = Popup.Child is DataGridTreeFilterFlyoutPresenter presenter
            ? presenter.GetFilterValues()
            : DataGridFilterValuesSelectedEventArgs.EmptyValues;
        var commitKind = IsActiveShutdown
            ? DataGridFilterValuesCommitKind.Confirmed
            : DataGridFilterValuesCommitKind.PassiveClose;
        NotifyFilterValuesSelected(new DataGridFilterValuesSelectedEventArgs(commitKind, selectedItems));
    }

    #endregion

    #region 内部协作 API

    internal void NotifyFilterValuesSelected(DataGridFilterValuesSelectedEventArgs e)
    {
        FilterValuesSelected?.Invoke(this, e);
    }

    #endregion
}

internal class DataGridFilterTreeViewItem : TreeViewItem
{
    public object? FilterValue { get; set; }
    public DataGridTreeFilterFlyoutPresenter? OwningPresenter { get; set; }

    protected override void OnHeaderDoubleTapped(TappedEventArgs e)
    {
        if (ItemCount > 0)
        {
            e.Handled = true;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != IsCheckedProperty)
        {
            return;
        }

        if (ToggleType == ItemToggleType.Radio && IsChecked != true)
        {
            return;
        }

        OwningPresenter?.NotifyFilterSelectionChanged();
    }
}

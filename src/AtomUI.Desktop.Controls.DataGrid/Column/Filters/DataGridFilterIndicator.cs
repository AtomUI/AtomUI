using System.Diagnostics;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using FlyoutControl = AtomUI.Desktop.Controls.Flyout;

namespace AtomUI.Desktop.Controls;

internal class DataGridFilterIndicator : IconButton
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsFilterActivatedProperty =
        AvaloniaProperty.Register<DataGridFilterIndicator, bool>(nameof(IsFilterActivated));

    public static readonly DirectProperty<DataGridFilterIndicator, DataGridFilterPresenterMode> FilterPresenterModeProperty =
        AvaloniaProperty.RegisterDirect<DataGridFilterIndicator, DataGridFilterPresenterMode>(
            nameof(FilterPresenterMode),
            o => o.FilterPresenterMode,
            (o, v) => o.FilterPresenterMode = v);

    public static readonly StyledProperty<bool> IsMultipleSelectionEnabledProperty =
        AvaloniaProperty.Register<DataGridFilterIndicator, bool>(nameof(IsMultipleSelectionEnabled));

    public bool IsFilterActivated
    {
        get => GetValue(IsFilterActivatedProperty);
        set => SetValue(IsFilterActivatedProperty, value);
    }

    private DataGridFilterPresenterMode _filterPresenterMode;

    public DataGridFilterPresenterMode FilterPresenterMode
    {
        get => _filterPresenterMode;
        set => SetAndRaise(FilterPresenterModeProperty, ref _filterPresenterMode, value);
    }

    public bool IsMultipleSelectionEnabled
    {
        get => GetValue(IsMultipleSelectionEnabledProperty);
        set => SetValue(IsMultipleSelectionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<DataGridFilterIndicator, string?> SelectedAllTextProperty =
        AvaloniaProperty.RegisterDirect<DataGridFilterIndicator, string?>(
            nameof(SelectedAllText),
            o => o.SelectedAllText,
            (o, v) => o.SelectedAllText = v);

    internal static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        FlyoutControl.IsPopupPinnedOpenProperty.AddOwner<DataGridFilterIndicator>();

    private string? _selectedAllText;

    internal string? SelectedAllText
    {
        get => _selectedAllText;
        set => SetAndRaise(SelectedAllTextProperty, ref _selectedAllText, value);
    }

    internal bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal event Action<IReadOnlyList<object>>? FilterRequest;

    #endregion

    private DataGridColumn? _owningColumn;
    private static int s_indicatorSeed = 0;
    private string? _treeRadioCheckGroupName;
    private bool _isFlyoutContentMaterialized;
    private IDisposable? _popupPinnedOpenRelay;
    // The binding that connects the flyout to the grid's motion switch subscribes to the grid's property
    // changes. It lives as long as the flyout and is disposed in ClearFlyout.
    private IDisposable? _flyoutMotionBinding;
    private int _pinnedOpenGeneration;

    internal DataGridColumn? OwningColumn
    {
        get => _owningColumn;
        set
        {
            if (ReferenceEquals(_owningColumn, value))
            {
                return;
            }

            ClearFlyout();
            _owningColumn = value;
            if (_owningColumn != null)
            {
                FilterPresenterMode      = _owningColumn.FilterPresenterMode;
                IsMultipleSelectionEnabled = _owningColumn.FilterSelectionMode == DataGridFilterSelectionMode.Multiple;
            }
            RefreshFilterFlyoutState();
        }
    }

    private readonly FlyoutStateHelper _flyoutStateHelper;

    public DataGridFilterIndicator()
    {
        _flyoutStateHelper = new FlyoutStateHelper
        {
            AnchorTarget = this,
            TriggerType  = FlyoutTriggerType.Click
        };
        _flyoutStateHelper.FlyoutAboutToShow += HandleFlyoutAboutToShow;
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (Icon is null)
        {
            SetValue(IconProperty, new FilterFilled(), BindingPriority.Template);
        }
        base.OnApplyTemplate(e);
        RefreshFilterFlyoutState();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs changed)
    {
        base.OnPropertyChanged(changed);
        if (changed.Property == FilterPresenterModeProperty)
        {
            RecreateFlyoutShell();
        }
        else if (changed.Property == IsMultipleSelectionEnabledProperty)
        {
            var rematerialize = _isFlyoutContentMaterialized;
            ConfigureTreeFlyoutToggleType();
            ClearFlyoutContent();
            if (rematerialize)
            {
                MaterializeFlyoutContent();
            }
        }
        else if (changed.Property == IsPopupPinnedOpenProperty)
        {
            if (changed.GetNewValue<bool>())
            {
                RefreshFilterFlyoutState();
            }
            else
            {
                ++_pinnedOpenGeneration;
            }
        }
    }

    #region 内部协作 API

    internal void RefreshFilterFlyoutState()
    {
        UpdateFilterActivatedState();
        if (this.IsAttachedToVisualTree() && ShouldProvideFlyout())
        {
            EnsureFlyoutShell();
            if (IsPopupPinnedOpen)
            {
                QueuePinnedOpen();
            }
        }
        else
        {
            ClearFlyout();
        }
    }

    internal void RefreshFilterItems()
    {
        ClearFlyoutContent();
        RefreshFilterFlyoutState();
        if (Flyout?.IsOpen == true)
        {
            MaterializeFlyoutContent();
        }
    }

    internal void RefreshSelectedFilterValues()
    {
        UpdateFilterActivatedState();
        if (_isFlyoutContentMaterialized)
        {
            ClearFlyoutContent();
            if (Flyout?.IsOpen == true)
            {
                MaterializeFlyoutContent();
            }
        }
    }

    internal void ClosePopupForLifecycle()
    {
        ++_pinnedOpenGeneration;
        if (Flyout is FlyoutControl flyout)
        {
            flyout.CloseForLifecycle();
        }
    }

    #endregion

    private bool ShouldProvideFlyout()
    {
        return OwningColumn is { EffectiveCanUserFilter: true, HasFilterItems: true };
    }

    private void RecreateFlyoutShell()
    {
        var rematerialize = _isFlyoutContentMaterialized;
        ClearFlyout();
        RefreshFilterFlyoutState();
        if (rematerialize)
        {
            MaterializeFlyoutContent();
        }
    }

    private void EnsureFlyoutShell()
    {
        Debug.Assert(OwningColumn is not null);
        Debug.Assert(OwningColumn.OwningGrid is not null);

        if (OwningColumn?.OwningGrid is not { } owningGrid)
        {
            return;
        }

        // The menu and tree are runtime flyouts outside the header template. ClearFlyout releases
        // their motion and pinned-open bindings on mode changes, owner replacement and detach.
        if (FilterPresenterMode == DataGridFilterPresenterMode.Menu && Flyout is not DataGridMenuFilterFlyout)
        {
            ClearFlyout();
            var menuFlyout = new DataGridMenuFilterFlyout
            {
                IsArrowVisible             = false,
                Placement                 = PlacementMode.BottomEdgeAlignedRight,
                PopupHostMode = PopupHostMode.Overlay
            };
            _flyoutMotionBinding = menuFlyout.Bind(
                MotionAwareControlProperty.IsMotionEnabledProperty,
                owningGrid[!MotionAwareControlProperty.IsMotionEnabledProperty]);

            Flyout                          =  menuFlyout;
            _flyoutStateHelper.Flyout       =  menuFlyout;
            _popupPinnedOpenRelay = BindUtils.RelayBind(
                this,
                IsPopupPinnedOpenProperty,
                menuFlyout,
                FlyoutControl.IsPopupPinnedOpenProperty);
            menuFlyout.FilterValuesSelected += HandleFilterValuesSelected;
        }
        else if (FilterPresenterMode == DataGridFilterPresenterMode.Tree && Flyout is not DataGridTreeFilterFlyout)
        {
            ClearFlyout();
            var treeFlyout = new DataGridTreeFilterFlyout
            {
                IsArrowVisible             = false,
                Placement                 = PlacementMode.BottomEdgeAlignedRight,
                PopupHostMode = PopupHostMode.Overlay
            };
            _flyoutMotionBinding = treeFlyout.Bind(
                MotionAwareControlProperty.IsMotionEnabledProperty,
                owningGrid[!MotionAwareControlProperty.IsMotionEnabledProperty]);
            ConfigureTreeFlyoutToggleType(treeFlyout);

            Flyout                    = treeFlyout;
            _flyoutStateHelper.Flyout = treeFlyout;
            _popupPinnedOpenRelay = BindUtils.RelayBind(
                this,
                IsPopupPinnedOpenProperty,
                treeFlyout,
                FlyoutControl.IsPopupPinnedOpenProperty);
            treeFlyout.FilterValuesSelected += HandleFilterValuesSelected;
        }

        ConfigureFlyoutPassiveCloseFilter();
    }

    private bool ShouldFilterOnPassiveClose()
    {
        return OwningColumn?.FilterApplyMode == DataGridFilterApplyMode.Close;
    }

    private void ConfigureFlyoutPassiveCloseFilter()
    {
        if (Flyout is DataGridMenuFilterFlyout menuFlyout)
        {
            menuFlyout.ShouldFilterOnPassiveClose = ShouldFilterOnPassiveClose;
        }
        else if (Flyout is DataGridTreeFilterFlyout treeFlyout)
        {
            treeFlyout.ShouldFilterOnPassiveClose = ShouldFilterOnPassiveClose;
        }
    }

    private void HandleFlyoutAboutToShow(object? sender, EventArgs args)
    {
        MaterializeFlyoutContent();
    }

    private void MaterializeFlyoutContent()
    {
        if (_isFlyoutContentMaterialized || OwningColumn is null || Flyout is null)
        {
            return;
        }

        var filter = ActiveFilter;
        if (Flyout is DataGridMenuFilterFlyout menuFlyout)
        {
            PopulateMenuItems(menuFlyout.Items, OwningColumn.GetEffectiveFilterItems(), filter);
            _isFlyoutContentMaterialized = true;
        }
        else if (Flyout is DataGridTreeFilterFlyout treeFlyout)
        {
            if (IsMultipleSelectionEnabled)
            {
                // TreeView applies its initial expansion only once. Replacing items in an open
                // popup creates a new root which must also expose its candidate leaves.
                var selectAllTreeItem = new DataGridFilterTreeViewItem { IsExpanded = true };
                selectAllTreeItem[!DataGridFilterTreeViewItem.HeaderProperty] = this[!SelectedAllTextProperty];
                PopulateTreeItems(selectAllTreeItem.Items, OwningColumn.GetEffectiveFilterItems(), filter);
                treeFlyout.Items.Add(selectAllTreeItem);
            }
            else
            {
                PopulateTreeItems(treeFlyout.Items, OwningColumn.GetEffectiveFilterItems(), filter);
            }
            _isFlyoutContentMaterialized = true;
        }
    }

    private string TreeRadioCheckGroupName =>
        _treeRadioCheckGroupName ??= $"tree-{nameof(DataGridFilterIndicator)}-{s_indicatorSeed++}";

    private void PopulateMenuItems(ItemCollection targetItems, IEnumerable<DataGridFilterItem> filterItems, DataGridFilter? filter)
    {
        foreach (var item in filterItems)
        {
            var menuItem = new DataGridFilterMenuItem()
            {
                Header           = item.Text,
                FilterValue      = item.Value,
                IsChecked        = IsSelected(filter, item.Value),
                StaysOpenOnClick = true,
                ToggleType       = IsMultipleSelectionEnabled
                    ? MenuItemToggleType.CheckBox
                    : MenuItemToggleType.Radio
            };
            targetItems.Add(menuItem);
            if (item.HasChildren)
            {
                PopulateMenuItems(menuItem.Items, item.Children, filter);
            }
        }
    }

    private void PopulateTreeItems(ItemCollection targetItems, IEnumerable<DataGridFilterItem> filterItems, DataGridFilter? filter)
    {
        foreach (var item in filterItems)
        {
            var treeItem = new DataGridFilterTreeViewItem
            {
                Header      = item.Text,
                FilterValue = item.Value,
                GroupName   = TreeRadioCheckGroupName,
                IsExpanded  = item.HasChildren,
                IsChecked   = IsSelected(filter, item.Value)
            };
  
            targetItems.Add(treeItem);
            if (item.HasChildren)
            {
                PopulateTreeItems(treeItem.Items, item.Children, filter);
            }
        }
    }

    private void HandleFilterValuesSelected(object? sender, DataGridFilterValuesSelectedEventArgs args)
    {
        Debug.Assert(OwningColumn != null);
        if (ShouldApplyFilterValues(args))
        {
            FilterRequest?.Invoke(args.Values);
        }
    }

    private bool ShouldApplyFilterValues(DataGridFilterValuesSelectedEventArgs args)
    {
        return args.IsConfirmed ||
               (args.IsPassiveClose && OwningColumn?.FilterApplyMode == DataGridFilterApplyMode.Close) ||
               (args.IsSelectionChanged && OwningColumn?.FilterApplyMode == DataGridFilterApplyMode.SelectionChanged);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ++_pinnedOpenGeneration;
        base.OnDetachedFromVisualTree(e);
        _flyoutStateHelper.NotifyDetachedFromVisualTree();
        ClearFlyout();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _flyoutStateHelper.NotifyAttachedToVisualTree();
        RefreshFilterFlyoutState();
    }

    protected override void OnClick()
    {
        if (IsEffectivelyEnabled)
        {
            var e = new RoutedEventArgs(ClickEvent);
            RaiseEvent(e);
            var (command, parameter) = (Command, CommandParameter);
            if (!e.Handled && command is not null && command.CanExecute(parameter))
            {
                command.Execute(parameter);
                e.Handled = true;
            }
        }
    }

    private void UpdateFilterActivatedState()
    {
        IsFilterActivated = ActiveFilter.HasValue;
    }

    private DataGridFilter? ActiveFilter => OwningColumn?.OwningGrid?.GetColumnFilter(OwningColumn.FieldId);

    private static bool IsSelected(DataGridFilter? filter, object? value)
    {
        return filter is { } condition && DataGridScalar.TryFromValue(value, out var scalar) &&
               condition.Values.Contains(scalar);
    }

    private void ConfigureTreeFlyoutToggleType()
    {
        if (Flyout is DataGridTreeFilterFlyout treeFlyout)
        {
            ConfigureTreeFlyoutToggleType(treeFlyout);
        }
    }

    private void ConfigureTreeFlyoutToggleType(DataGridTreeFilterFlyout treeFlyout)
    {
        treeFlyout.ToggleType = IsMultipleSelectionEnabled
            ? ItemToggleType.CheckBox
            : ItemToggleType.Radio;
    }

    private void ClearFlyoutContent()
    {
        if (Flyout is DataGridMenuFilterFlyout menuFlyout)
        {
            menuFlyout.Items.Clear();
        }
        else if (Flyout is DataGridTreeFilterFlyout treeFlyout)
        {
            treeFlyout.Items.Clear();
        }
        _isFlyoutContentMaterialized = false;
    }

    private void ClearFlyout()
    {
        ++_pinnedOpenGeneration;
        _popupPinnedOpenRelay?.Dispose();
        _popupPinnedOpenRelay = null;
        _flyoutMotionBinding?.Dispose();
        _flyoutMotionBinding = null;
        if (Flyout is FlyoutControl releasedFlyout)
        {
            releasedFlyout.SetCurrentValue(FlyoutControl.IsPopupPinnedOpenProperty, false);
        }

        if (Flyout is DataGridMenuFilterFlyout menuFlyout)
        {
            menuFlyout.FilterValuesSelected -= HandleFilterValuesSelected;
            menuFlyout.ShouldFilterOnPassiveClose = null;
            menuFlyout.CloseForLifecycle();
            menuFlyout.Items.Clear();
        }
        else if (Flyout is DataGridTreeFilterFlyout treeFlyout)
        {
            treeFlyout.FilterValuesSelected -= HandleFilterValuesSelected;
            treeFlyout.ShouldFilterOnPassiveClose = null;
            treeFlyout.CloseForLifecycle();
            treeFlyout.Items.Clear();
        }

        Flyout                    = null;
        _flyoutStateHelper.Flyout = null;
        _isFlyoutContentMaterialized = false;
    }

    private void QueuePinnedOpen()
    {
        var generation = ++_pinnedOpenGeneration;
        var flyout     = Flyout as FlyoutControl;
        Dispatcher.UIThread.Post(() =>
        {
            if (generation == _pinnedOpenGeneration &&
                IsPopupPinnedOpen &&
                this.IsAttachedToVisualTree() &&
                IsEffectivelyEnabled &&
                IsEffectivelyVisible &&
                OwningColumn?.OwningGrid is not null &&
                TopLevel.GetTopLevel(this) is not null &&
                ReferenceEquals(flyout, Flyout) &&
                flyout is { IsOpen: false })
            {
                _flyoutStateHelper.ShowFlyout(immediately: true);
            }
        }, DispatcherPriority.Loaded);
    }
}

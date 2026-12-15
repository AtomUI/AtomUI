using System.Diagnostics;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

internal class CascaderViewLevelList : SelectingItemsControl
{
    #region 公共属性定义

    public static readonly DirectProperty<CascaderViewLevelList, int> LevelProperty =
        AvaloniaProperty.RegisterDirect<CascaderViewLevelList, int>(nameof(Level), 
            o => o.Level);
    
    public static readonly StyledProperty<CascaderViewExpandTrigger> ExpandTriggerProperty =
        CascaderView.ExpandTriggerProperty.AddOwner<CascaderViewLevelList>();
    
    public static readonly StyledProperty<bool> IsAllowSelectParentProperty =
        CascaderView.IsAllowSelectParentProperty.AddOwner<CascaderViewLevelList>();
    
    private int _level;
    public int Level
    {
        get => _level;
        internal set => SetAndRaise(LevelProperty, ref _level, value);
    }
    
    public CascaderViewExpandTrigger ExpandTrigger
    {
        get => GetValue(ExpandTriggerProperty);
        set => SetValue(ExpandTriggerProperty, value);
    }
    
    public bool IsAllowSelectParent
    {
        get => GetValue(IsAllowSelectParentProperty);
        set => SetValue(IsAllowSelectParentProperty, value);
    }

    #endregion
    
    internal CascaderView? OwnerView { get; set; }
    internal CascaderViewItem? ParentCascaderViewItem { get; set; }

    
    static CascaderViewLevelList()
    {
        AutoScrollToSelectedItemProperty.OverrideDefaultValue<CascaderViewLevelList>(false);
        RequestBringIntoViewEvent.AddClassHandler<CascaderViewLevelList>((view, e) => e.Handled = true);
        CascaderViewItem.DoubleTappedEvent.AddClassHandler<CascaderViewLevelList>((view, args) => view.HandleCascaderItemDoubleClicked(args));
    }
    
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        var cascaderViewItem = new CascaderViewItem();
        cascaderViewItem.Classes.Add(CascaderSemanticParts.PopupListItemClass);
        return cascaderViewItem;
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<CascaderViewItem>(item, out recycleKey);
    }
    
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        Debug.Assert(OwnerView != null);
        if (container is CascaderViewItem row && item is ICascaderOption option)
        {
            row.OwnerView = OwnerView;
            // Recycled rows can change identity at the same index. Read state from the current option.
            ListVirtualizingContextAwareUtils.ExecuteWithinContextClosure(row,
                target => target.PrepareCascaderOptionData(option, OwnerView));
            OwnerView.UpdateKeyboardCandidateContainer(row);

            // Preparation precedes attachment to the ancestor theme. These local relays
            // must already be active when a recycled row first measures its header.
            row.LevelBindings?.Dispose();
            var bindings = new CompositeDisposable(7);
            row.LevelBindings = bindings;
            if (ItemTemplate is not null)
            {
                bindings.Add(BindUtils.RelayBind(this, ItemTemplateProperty,
                    row, CascaderViewItem.HeaderTemplateProperty));
            }
            bindings.Add(BindUtils.RelayBind(OwnerView, CascaderView.LoadingIconProperty,
                row, CascaderViewItem.LoadingIconProperty));
            bindings.Add(BindUtils.RelayBind(OwnerView, CascaderView.ExpandIconProperty,
                row, CascaderViewItem.ExpandIconProperty));
            bindings.Add(BindUtils.RelayBind(OwnerView, CascaderView.IsMotionEnabledProperty,
                row, CascaderViewItem.IsMotionEnabledProperty));
            bindings.Add(BindUtils.RelayBind(OwnerView, CascaderView.EffectiveToggleTypeProperty,
                row, CascaderViewItem.ToggleTypeProperty));
            bindings.Add(BindUtils.RelayBind(OwnerView, CascaderView.HasItemAsyncDataLoaderProperty,
                row, CascaderViewItem.HasItemAsyncDataLoaderProperty));
            bindings.Add(BindUtils.RelayBind(OwnerView, CascaderView.IsMaxSelectReachedProperty,
                row, CascaderViewItem.IsMaxSelectReachedProperty));
        }
    }
    
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        OwnerView?.Focus(NavigationMethod.Pointer);

        if (e.Source is Visual source)
        {
            var point = e.GetCurrentPoint(source);
            HandlePointerPressed(source, point);
        }
    }

    protected override void ClearContainerForItemOverride(Control element)
    {
        if (element is CascaderViewItem row)
        {
            ListVirtualizingContextAwareUtils.ExecuteWithinContextClosure(row, ClearRow);
            row.LevelBindings?.Dispose();
            row.LevelBindings = null;
            CascaderView.RetireGeneratedRow(row);
        }
        base.ClearContainerForItemOverride(element);
    }

    private static void ClearRow(CascaderViewItem item)
    {
        item.OwnerView = null;
        item.ClearValue(CascaderViewItem.IsLoadingProperty);
        item.ClearPreparedCascaderOptionData();
        item.ClearValue(CascaderViewItem.HeaderProperty);
        item.ClearValue(CascaderViewItem.ValueProperty);
        item.ItemKey = null;
        item.ClearValue(CascaderViewItem.IconProperty);
        item.ClearValue(CascaderViewItem.IsEnabledProperty);
        item.ClearValue(CascaderViewItem.IsCheckedProperty);
        item.ClearValue(CascaderViewItem.IsExpandedProperty);
        item.ClearValue(CascaderViewItem.IsCheckBoxEnabledProperty);
        item.ClearValue(CascaderViewItem.IsCandidateSelectedProperty);
    }

    private void HandlePointerPressed(Visual source, PointerPoint point)
    {
        if ((point.Properties.IsLeftButtonPressed || point.Properties.IsRightButtonPressed) &&
            GetContainerFromEventSource(source) is CascaderViewItem item)
        {
            item.RaiseClick();
            ActivateItem(item);
        }
    }

    private void HandleCascaderItemDoubleClicked(TappedEventArgs e)
    {
        if (IsAllowSelectParent && e.Source is Visual source &&
            GetContainerFromEventSource(source) is CascaderViewItem item)
        {
            ActivateItem(item);
        }
    }

    private void ActivateItem(CascaderViewItem item)
    {
        if (item.AttachedOption is not { } option || !item.IsEffectivelyEnabled || item.IsLoading)
        {
            return;
        }
        if (ExpandTrigger == CascaderViewExpandTrigger.Click && !item.IsLeaf)
        {
            if (item.IsExpanded)
            {
                item.NotifyClearDescendantExpanded();
            }
            item.SetCurrentValue(CascaderViewItem.IsExpandedProperty, true);
        }
        var index = IndexFromContainer(item);
        if ((!item.IsLeaf && !IsAllowSelectParent) || index < 0)
        {
            return;
        }
        if (OwnerView?.IsCheckable == true && item.IsSelected)
        {
            Selection.Deselect(index);
        }
        else
        {
            Selection.Select(index);
            OwnerView?.SelectOptionFromInteraction(option);
        }
    }
}

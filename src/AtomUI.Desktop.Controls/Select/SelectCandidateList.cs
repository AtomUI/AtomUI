using System.Collections;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Desktop.Controls.Themes;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

internal class SelectCandidateList : ListView, ICandidateList
{
    #region 公共属性定义

    public static readonly DirectProperty<SelectCandidateList, object?> CandidateSelectedItemProperty =
        AvaloniaProperty.RegisterDirect<SelectCandidateList, object?>(
            nameof(CandidateSelectedItem),
            o => o.CandidateSelectedItem,
            (o, v) => o.CandidateSelectedItem = v,
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    public static readonly DirectProperty<SelectCandidateList, int> CandidateSelectedIndexProperty =
        AvaloniaProperty.RegisterDirect<SelectCandidateList, int>(
            nameof(CandidateSelectedIndex),
            o => o.CandidateSelectedIndex,
            (o, v) => o.CandidateSelectedIndex = v,
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    public static readonly DirectProperty<SelectCandidateList, bool> IsHideSelectedOptionsProperty =
        AvaloniaProperty.RegisterDirect<SelectCandidateList, bool>(
            nameof(IsHideSelectedOptions),
            o => o.IsHideSelectedOptions,
            (o, v) => o.IsHideSelectedOptions = v);

    public static readonly StyledProperty<int> MaxCountProperty =
        Select.MaxCountProperty.AddOwner<SelectCandidateList>();

    public static readonly DirectProperty<SelectCandidateList, bool> HasAnyVisibleItemProperty =
        AvaloniaProperty.RegisterDirect<SelectCandidateList, bool>(
            nameof(HasAnyVisibleItem),
            o => o.HasAnyVisibleItem,
            (o, v) => o.HasAnyVisibleItem = v);

    private object? _candidateSelectedItem;

    public object? CandidateSelectedItem
    {
        get => _candidateSelectedItem;
        set
        {
            if (value is null)
            {
                ClearActiveCandidate();
            }
            else if (!TrySetCandidateItemSelected(value))
            {
                ClearActiveCandidate();
            }
        }
    }

    private int _candidateSelectedIndex = -1;

    public int CandidateSelectedIndex
    {
        get => _candidateSelectedIndex;
        set
        {
            if (value < 0)
            {
                ClearActiveCandidate();
            }
            else if (!TrySetCandidateItemSelected(value))
            {
                ClearActiveCandidate();
            }
        }
    }

    private bool _isHideSelectedOptions;

    public bool IsHideSelectedOptions
    {
        get => _isHideSelectedOptions;
        set => SetAndRaise(IsHideSelectedOptionsProperty, ref _isHideSelectedOptions, value);
    }

    public int MaxCount
    {
        get => GetValue(MaxCountProperty);
        set => SetValue(MaxCountProperty, value);
    }

    private bool _hasAnyVisibleItem = true;

    public bool HasAnyVisibleItem
    {
        get => _hasAnyVisibleItem;
        set => SetAndRaise(HasAnyVisibleItemProperty, ref _hasAnyVisibleItem, value);
    }

    #endregion

    #region 公共事件定义

    public static readonly RoutedEvent<RoutedEventArgs> CommitEvent =
        RoutedEvent.Register<SelectCandidateList, RoutedEventArgs>(nameof(Commit),
            RoutingStrategies.Bubble);

    public static readonly RoutedEvent<RoutedEventArgs> CancelEvent =
        RoutedEvent.Register<SelectCandidateList, RoutedEventArgs>(nameof(Cancel),
            RoutingStrategies.Bubble);

    public event EventHandler<RoutedEventArgs>? Commit
    {
        add => AddHandler(CommitEvent, value);
        remove => RemoveHandler(CommitEvent, value);
    }

    public event EventHandler<RoutedEventArgs>? Cancel
    {
        add => AddHandler(CancelEvent, value);
        remove => RemoveHandler(CancelEvent, value);
    }

    #endregion

    private static readonly FuncTemplate<Panel?> DefaultPanel = new(() => new CandidateVirtualizingStackPanel());

    private ScrollViewer? _scrollViewer;

    private event EventHandler<SelectionChangedEventArgs>? CandidateSelectionChanged;

    static SelectCandidateList()
    {
        SelectedItemProperty.Changed.AddClassHandler<SelectCandidateList>((list, args) => list.HandleSelectItemChanged(args));
        SelectionChangedEvent.AddClassHandler<SelectCandidateList>((list, args) => list.HandleSelectionChanged(args));
        ItemsPanelProperty.OverrideDefaultValue<SelectCandidateList>(DefaultPanel);
    }

    protected override void NotifyFilterContextChanged()
    {
        ClearActiveCandidate();
        ConfigureHasAnyVisibleItem();
        if (TemplatedParent is Select { IsDropDownOpen: true, IsDefaultActiveFirstOption: true })
        {
            ActivateFirstOption();
        }
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        var listItem = new SelectCandidateListItem();
        listItem.Classes.Add(SelectSemanticParts.PopupListItemClass);
        return listItem;
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<SelectCandidateListItem>(item, out recycleKey);
    }

    protected override void PrepareListViewItem(ListViewItem listItem, object? item, int index)
    {
        base.PrepareListViewItem(listItem, item, index);
        listItem.SetCurrentValue(SelectCandidateListItem.IsHideSelectedOptionsProperty, IsHideSelectedOptions);
        listItem.SetCurrentValue(
            SelectCandidateListItem.IsCandidateSelectedProperty,
            IsCandidateForViewIndex(index, item));
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        // The base restores the option state after PrepareListViewItem, including for recycled rows.
        if (item is ISelectOption option && IsAtLimit && TryGetSourceIndexFromViewIndex(index, out var sourceIndex))
        {
            SetContainerEnabledIfChanged(container, option.IsEnabled && Selection.IsSelected(sourceIndex));
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _scrollViewer = e.NameScope.Find<ScrollViewer>(ListViewThemeConstants.ScrollViewerPart);
    }

    public void HandleKeyDown(KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter:
                if (IsSingleMode())
                {
                    HandleSingleModeCommit();
                }
                else
                {
                    HandleMultiModeCommit();
                }

                e.Handled = true;
                break;

            case Key.Up:
                SelectPreviousCandidateItem();
                e.Handled = true;
                break;

            case Key.Down:
                SelectNextCandidateItem();

                e.Handled = true;
                break;

            case Key.Escape:
                HandleCancel();
                e.Handled = true;
                break;

            default:
                break;
        }
    }

    protected virtual void NotifyCommit()
    {
        if (CandidateSelectedIndex >= 0)
        {
            SelectedIndex = CandidateSelectedIndex;
        }

        RaiseEvent(new RoutedEventArgs(CommitEvent)
        {
            Source = this,
        });
    }

    protected virtual void NotifyCancel()
    {
        RaiseEvent(new RoutedEventArgs(CancelEvent)
        {
            Source = this,
        });
    }

    protected virtual void SelectPreviousCandidateItem()
    {
        var sourceIndex = FindNextEnabledIndex(
            _candidateSelectedIndex != -1 ? _candidateSelectedIndex : SelectedIndex,
            -1);
        if (sourceIndex == -1)
        {
            ClearActiveCandidate();
            return;
        }

        TrySetCandidateItemSelected(sourceIndex);
    }

    protected virtual void SelectNextCandidateItem()
    {
        var sourceIndex = FindNextEnabledIndex(
            _candidateSelectedIndex != -1 ? _candidateSelectedIndex : SelectedIndex,
            1);
        if (sourceIndex == -1)
        {
            ClearActiveCandidate();
            return;
        }

        TrySetCandidateItemSelected(sourceIndex);
    }

    protected internal override void NotifyItemClicked(ListViewItem item)
    {
        if (IsSingleMode() && !item.IsGroupItem)
        {
            NotifyCommit();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty)
        {
            ClearActiveCandidate();
        }

        if (change.Property == MaxCountProperty || change.Property == SelectionModeProperty ||
            change.Property == IsHideSelectedOptionsProperty ||
            (change.Property == SelectedItemsProperty && MaxCount != int.MaxValue && TemplatedParent is not Select))
        {
            UpdateRealizedOptions();
            ClearActiveCandidateIfUnavailable();
        }

        if (change.Property == SelectedItemsProperty || change.Property == TotalItemCountProperty ||
            change.Property == IsHideSelectedOptionsProperty || change.Property == ItemsSourceProperty)
        {
            ConfigureHasAnyVisibleItem();
        }
        if (change.Property == HasAnyVisibleItemProperty || change.Property == IsHideSelectedOptionsProperty)
        {
            ConfigureEmptyIndicator();
        }
    }

    public bool TrySetCandidateItemSelected(object item)
    {
        if (item is IGroupListItemData groupListItemData && groupListItemData.IsGroupItem)
        {
            return false;
        }

        foreach (var sourceIndex in EnumerateCurrentViewSourceIndexes())
        {
            if (TryGetSourceItem(sourceIndex, out var sourceItem) && ReferenceEquals(sourceItem, item))
            {
                return TrySetCandidateItemSelected(sourceIndex);
            }
        }

        return false;
    }

    public bool TrySetCandidateItemSelected(int index)
    {
        if (!TryGetViewIndexFromSourceIndex(index, out var localIndex) ||
            localIndex < 0 || localIndex >= ItemCount ||
            !TryGetSourceItem(index, out var candidateItem))
        {
            return false;
        }

        var candidateContainer = ContainerFromIndex(localIndex) as SelectCandidateListItem;
        if (!IsCandidateAvailable(index, candidateItem, candidateContainer))
        {
            return false;
        }

        var changed = SetActiveCandidate(index, candidateItem!, candidateContainer);
        if (changed && ItemsPanelRoot is CandidateVirtualizingStackPanel virtualizingStackPanel)
        {
            var realizedContainer = virtualizingStackPanel.ScrollCandidateItemIntoView(localIndex);
            if (realizedContainer is SelectCandidateListItem listItem)
            {
                SetCandidateProjectionIfChanged(listItem, true);
            }
        }

        return true;
    }

    protected internal override bool UpdateSelectionFromPointerEvent(Control source, PointerEventArgs e)
    {
        if (!IsSelectable)
        {
            return false;
        }

        if (GetContainerFromEventSource(source) is SelectCandidateListItem listItem &&
            TrySetCandidateFromContainer(listItem, out var sourceIndex))
        {
            if (IsSingleMode())
            {
                SelectedIndex = sourceIndex;
            }
            else
            {
                ToggleVisibleItemSelection();
            }
        }
        return true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (e.Pointer.Type == PointerType.Mouse &&
            GetContainerFromEventSource(e.Source) is SelectCandidateListItem listItem)
        {
            TrySetCandidateFromContainer(listItem, out _);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        ClearActiveCandidate();
    }

    protected override void ConfigureEmptyIndicator()
    {
        if (!IsHideSelectedOptions)
        {
            SetCurrentValue(IsEffectiveEmptyVisibleProperty, IsShowEmptyIndicator && IsEmptyDataSource);
        }
        else
        {
            SetCurrentValue(IsEffectiveEmptyVisibleProperty, IsShowEmptyIndicator && (IsEmptyDataSource || !HasAnyVisibleItem));
        }
        SetCurrentValue(IsDefaultEmptyIndicatorVisibleProperty,
            IsEffectiveEmptyVisible && EmptyIndicator is null && EmptyIndicatorTemplate is null);
    }

    #region 虚拟化上下文管理

    protected override void NotifyClearContainerForVirtualizingContext(ListViewItem item)
    {
        base.NotifyClearContainerForVirtualizingContext(item);
        if (item is SelectCandidateListItem listItem)
        {
            listItem.ClearValue(SelectCandidateListItem.IsCandidateSelectedProperty);
            listItem.IsHideSelectedOptions = false;
        }
    }

    #endregion

    #region 内部协作 API

    internal void UpdateSelectionLimit()
    {
        if (MaxCount != int.MaxValue)
        {
            UpdateRealizedOptions();
            ClearActiveCandidateIfUnavailable();
        }
    }

    internal void ActivateFirstOption()
    {
        var first = FindNextEnabledIndex(-1, 1);
        if (first >= 0)
        {
            TrySetCandidateItemSelected(first);
        }
        else
        {
            ClearActiveCandidate();
        }
    }

    internal void ClearActiveCandidateIfUnavailable()
    {
        if (CandidateSelectedIndex < 0 ||
            !TryGetViewIndexFromSourceIndex(CandidateSelectedIndex, out var viewIndex) ||
            !TryGetSourceItem(CandidateSelectedIndex, out var candidateItem) ||
            !ReferenceEquals(candidateItem, CandidateSelectedItem) ||
            !IsCandidateAvailable(CandidateSelectedIndex, candidateItem, ContainerFromIndex(viewIndex) as SelectCandidateListItem))
        {
            if (CandidateSelectedIndex >= 0 || CandidateSelectedItem is not null)
            {
                ClearActiveCandidate();
            }
        }
    }

    internal void ClearActiveCandidate()
    {
        if (CandidateSelectedIndex == -1 && CandidateSelectedItem is null)
        {
            return;
        }

        ClearCandidateProjection(CandidateSelectedIndex, CandidateSelectedItem);
        SetAndRaise(CandidateSelectedIndexProperty, ref _candidateSelectedIndex, -1);
        SetAndRaise(CandidateSelectedItemProperty, ref _candidateSelectedItem, null);
    }

    internal void NotifyCandidateContainerAvailabilityChanged(SelectCandidateListItem listItem)
    {
        if (!listItem.IsCandidateSelected)
        {
            return;
        }

        var sourceIndex = SelectionIndexFromContainer(listItem);
        if (sourceIndex < 0 || !TryGetViewIndexFromSourceIndex(sourceIndex, out _) ||
            !TryGetSourceItem(sourceIndex, out var candidateItem) ||
            !IsCandidateAvailable(sourceIndex, candidateItem, listItem))
        {
            ClearActiveCandidate();
        }
    }

    #endregion

    #region 实现 ICandidateList 接口

    event EventHandler<SelectionChangedEventArgs>? ICandidateList.SelectionChanged
    {
        add => CandidateSelectionChanged += value;
        remove => CandidateSelectionChanged -= value;
    }

    object? ICandidateList.SelectedItem
    {
        get => SelectedItem;
        set => SetCandidateSelection(value, null);
    }

    IList? ICandidateList.SelectedItems
    {
        get => SelectedItems.ToList();
        set => SetCandidateSelection(null, value);
    }

    #endregion

    private void SetCandidateSelection(object? item, IList? items)
    {
        using var batch = BeginSelectionBatchUpdate();
        Selection.Clear();
        if (items is { Count: > 0 })
        {
            var remaining = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
            foreach (var selected in items)
            {
                if (selected is not null)
                {
                    remaining[selected] = remaining.GetValueOrDefault(selected) + 1;
                }
            }
            foreach (var sourceIndex in EnumerateSourceIndexes())
            {
                if (!TryGetSourceItem(sourceIndex, out var sourceItem))
                {
                    continue;
                }

                if (sourceItem is not null && remaining.TryGetValue(sourceItem, out var count))
                {
                    Selection.Select(sourceIndex);
                    if (count == 1)
                    {
                        remaining.Remove(sourceItem);
                        if (remaining.Count == 0)
                        {
                            break;
                        }
                    }
                    else
                    {
                        remaining[sourceItem] = count - 1;
                    }
                }
            }
        }
        else if (item is not null)
        {
            foreach (var sourceIndex in EnumerateSourceIndexes())
            {
                if (TryGetSourceItem(sourceIndex, out var sourceItem) && ReferenceEquals(sourceItem, item))
                {
                    Selection.Select(sourceIndex);
                    break;
                }
            }
        }
    }

    private void HandleSelectionChanged(ListViewSelectionChangedEventArgs args)
    {
        CandidateSelectionChanged?.Invoke(
            this,
            new SelectionChangedEventArgs(
                Avalonia.Controls.Primitives.SelectingItemsControl.SelectionChangedEvent,
                args.DeselectedItems.ToArray(),
                args.SelectedItems.ToArray()));
    }

    private void ResetScrollViewer()
    {
        if (_scrollViewer != null)
        {
            _scrollViewer.Offset = new Vector(0, 0);
        }
    }

    private void HandleSingleModeCommit()
    {
        NotifyCommit();
        ClearState();
    }

    private void HandleMultiModeCommit()
    {
        if (CandidateSelectedItem != null)
        {
            ToggleVisibleItemSelection();
        }
    }

    private void HandleCancel()
    {
        NotifyCancel();
        if (IsSingleMode())
        {
            ClearState();
        }
    }

    private void HandleSelectItemChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.NewValue == null)
        {
            ResetScrollViewer();
        }
    }

    private void ClearState()
    {
        Selection.Clear();
    }

    private int FindNextEnabledIndex(int startSourceIndex, int delta)
    {
        var count = ItemCount;
        var viewIndex = startSourceIndex >= 0 && TryGetViewIndexFromSourceIndex(startSourceIndex, out var current)
            ? current
            : delta > 0 ? -1 : count;
        for (var step = 0; step < count; step++)
        {
            viewIndex = (viewIndex + delta + count) % count;
            if (TryGetSourceIndexFromViewIndex(viewIndex, out var sourceIndex) &&
                TryGetSourceItem(sourceIndex, out var candidateItem) &&
                IsCandidateAvailable(sourceIndex, candidateItem, ContainerFromIndex(viewIndex) as SelectCandidateListItem))
            {
                return sourceIndex;
            }
        }
        return -1;
    }

    private bool IsSingleMode()
    {
        return (SelectionMode & SelectionMode.Multiple) != SelectionMode.Multiple;
    }

    // An externally selected disabled or filtered option still counts towards the limit, even when
    // the list selection model cannot represent it.
    private bool IsAtLimit => !IsSingleMode() && MaxCount != int.MaxValue &&
                              (TemplatedParent is Select select ? select.SelectedOptions?.Count ?? 0 : SelectedItems.Count) >= MaxCount;

    private void UpdateRealizedOptions()
    {
        var atLimit = IsAtLimit;
        foreach (var container in GetRealizedContainers())
        {
            if (container is SelectCandidateListItem row && row.Content is ISelectOption option)
            {
                row.IsHideSelectedOptions = IsHideSelectedOptions;
                var enabled = option.IsEnabled &&
                              (!atLimit || (TryGetSourceIndexFromContainer(row, out var index) && Selection.IsSelected(index)));
                SetContainerEnabledIfChanged(row, enabled);
            }
        }
    }

    private static void SetContainerEnabledIfChanged(Control? container, bool isEnabled)
    {
        if (container is not null && container.IsEnabled != isEnabled)
        {
            container.SetCurrentValue(IsEnabledProperty, isEnabled);
        }
    }

    private void ConfigureHasAnyVisibleItem()
    {
        if (!IsHideSelectedOptions)
        {
            return;
        }

        foreach (var sourceIndex in EnumerateCurrentViewSourceIndexes())
        {
            if (!Selection.IsSelected(sourceIndex))
            {
                HasAnyVisibleItem = true;
                return;
            }
        }

        HasAnyVisibleItem = false;
    }

    private bool TrySetCandidateFromContainer(SelectCandidateListItem listItem, out int sourceIndex)
    {
        sourceIndex = SelectionIndexFromContainer(listItem);
        if (sourceIndex < 0 || !TryGetViewIndexFromSourceIndex(sourceIndex, out _) ||
            !TryGetSourceItem(sourceIndex, out var candidateItem) ||
            !IsCandidateAvailable(sourceIndex, candidateItem, listItem))
        {
            return false;
        }

        SetActiveCandidate(sourceIndex, candidateItem!, listItem);
        return true;
    }

    private bool SetActiveCandidate(int sourceIndex, object candidateItem, SelectCandidateListItem? candidateContainer)
    {
        var isUnchanged = CandidateSelectedIndex == sourceIndex &&
                          ReferenceEquals(CandidateSelectedItem, candidateItem);
        if (isUnchanged)
        {
            if (candidateContainer is not null)
            {
                SetCandidateProjectionIfChanged(candidateContainer, true);
            }
            return false;
        }

        ClearCandidateProjection(CandidateSelectedIndex, CandidateSelectedItem);
        SetAndRaise(CandidateSelectedItemProperty, ref _candidateSelectedItem, candidateItem);
        SetAndRaise(CandidateSelectedIndexProperty, ref _candidateSelectedIndex, sourceIndex);

        if (candidateContainer is not null)
        {
            SetCandidateProjectionIfChanged(candidateContainer, true);
        }

        return true;
    }

    private void ClearCandidateProjection(int sourceIndex, object? candidateItem)
    {
        if (sourceIndex >= 0 && TryGetViewIndexFromSourceIndex(sourceIndex, out var viewIndex) &&
            ContainerFromIndex(viewIndex) is SelectCandidateListItem listItem)
        {
            SetCandidateProjectionIfChanged(listItem, false);
            return;
        }

        if (candidateItem is not null && ContainerFromItem(candidateItem) is SelectCandidateListItem itemContainer)
        {
            SetCandidateProjectionIfChanged(itemContainer, false);
        }
    }

    private bool IsCandidateForViewIndex(int viewIndex, object? item)
    {
        return CandidateSelectedIndex >= 0 &&
               TryGetSourceIndexFromViewIndex(viewIndex, out var sourceIndex) &&
               sourceIndex == CandidateSelectedIndex &&
               ReferenceEquals(item, CandidateSelectedItem);
    }

    private bool IsCandidateAvailable(
        int sourceIndex,
        object? candidateItem,
        SelectCandidateListItem? candidateContainer)
    {
        if (candidateItem is IGroupListItemData groupListItemData && groupListItemData.IsGroupItem)
        {
            return false;
        }

        if (candidateItem is not IListItemData itemData || !itemData.IsEnabled)
        {
            return false;
        }

        if (IsHideSelectedOptions && Selection.IsSelected(sourceIndex))
        {
            return false;
        }

        if (IsAtLimit && !Selection.IsSelected(sourceIndex))
        {
            return false;
        }

        return candidateContainer is null ||
               candidateContainer.IsEnabled && candidateContainer.IsVisible && !candidateContainer.IsGroupItem;
    }

    private static void SetCandidateProjectionIfChanged(SelectCandidateListItem listItem, bool isSelected)
    {
        if (listItem.IsCandidateSelected != isSelected)
        {
            listItem.SetCurrentValue(SelectCandidateListItem.IsCandidateSelectedProperty, isSelected);
        }
    }

    private void ToggleVisibleItemSelection()
    {
        var sourceIndex = CandidateSelectedIndex;
        if (sourceIndex < 0)
        {
            return;
        }

        if (Selection.IsSelected(sourceIndex))
        {
            Selection.Deselect(sourceIndex);
        }
        else
        {
            Selection.Select(sourceIndex);
        }
    }
}

using System.Collections;
using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls.Primitives;
using AtomUI.Desktop.Controls.Themes;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

internal class SelectCandidateList : ListView, ICandidateList
{
    #region 公共属性定义

    public static readonly DirectProperty<SelectCandidateList, object?> ActiveItemProperty =
        AvaloniaProperty.RegisterDirect<SelectCandidateList, object?>(
            nameof(ActiveItem),
            o => o.ActiveItem,
            (o, v) => o.ActiveItem = v,
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    public static readonly DirectProperty<SelectCandidateList, int> ActiveIndexProperty =
        AvaloniaProperty.RegisterDirect<SelectCandidateList, int>(
            nameof(ActiveIndex),
            o => o.ActiveIndex,
            (o, v) => o.ActiveIndex = v,
            unsetValue: -1,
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

    private object? _activeItem;

    public object? ActiveItem
    {
        get => _activeItem;
        set
        {
            if (value is null)
            {
                ClearActiveCandidate();
            }
            else if (!TrySetActiveItem(value))
            {
                ClearActiveCandidate();
            }
        }
    }

    private int _activeIndex = -1;

    public int ActiveIndex
    {
        get => _activeIndex;
        set
        {
            if (value < 0)
            {
                ClearActiveCandidate();
            }
            else if (!TrySetActiveIndex(value))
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

    public static readonly RoutedEvent<CandidateEventArgs> CommittedEvent =
        RoutedEvent.Register<SelectCandidateList, CandidateEventArgs>(nameof(Committed),
            RoutingStrategies.Bubble);

    public static readonly RoutedEvent<CandidateEventArgs> CanceledEvent =
        RoutedEvent.Register<SelectCandidateList, CandidateEventArgs>(nameof(Canceled),
            RoutingStrategies.Bubble);

    public event EventHandler<CandidateEventArgs>? Committed
    {
        add => AddHandler(CommittedEvent, value);
        remove => RemoveHandler(CommittedEvent, value);
    }

    public event EventHandler<CandidateEventArgs>? Canceled
    {
        add => AddHandler(CanceledEvent, value);
        remove => RemoveHandler(CanceledEvent, value);
    }

    #endregion

    private ScrollViewer? _scrollViewer;
    private List<int>? _excludedOptionIndexes;

    private event EventHandler<SelectionChangedEventArgs>? CandidateSelectionChanged;

    static SelectCandidateList()
    {
        SelectedItemProperty.Changed.AddClassHandler<SelectCandidateList>((list, args) => list.HandleSelectItemChanged(args));
        SelectionChangedEvent.AddClassHandler<SelectCandidateList>((list, args) => list.HandleSelectionChanged(args));
    }

    public SelectCandidateList()
    {
        Items.CollectionChanged += HandleOptionRowsChanged;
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

    protected override void OnItemPrepared(ListViewItem container, object? item, int viewIndex)
    {
        if (container is SelectCandidateListItem row)
        {
            UpdateOptionPosition(row, viewIndex);
        }
        container.SetCurrentValue(SelectCandidateListItem.IsHideSelectedOptionsProperty, IsHideSelectedOptions);
        container.SetCurrentValue(SelectCandidateListItem.IsActiveCandidateProperty, IsCandidateForViewIndex(viewIndex, item));
        if (item is ISelectOption option && IsAtLimit && TryGetSourceIndex(container, out var sourceIndex))
        {
            SetContainerEnabledIfChanged(container, option.IsEnabled && Selection.IsSelected(sourceIndex));
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _scrollViewer = e.NameScope.Find<ScrollViewer>(ListViewThemeConstants.ScrollViewerPart);
    }

    public void ProcessKeyDown(KeyEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }
        switch (e.Key)
        {
            case Key.Enter:
                if (IsSingleMode())
                {
                    CommitCandidate();
                }
                else
                {
                    HandleMultiModeCommit();
                }

                e.Handled = true;
                break;

            case Key.Up:
                MoveToPreviousCandidate();
                e.Handled = true;
                break;

            case Key.Down:
                MoveToNextCandidate();

                e.Handled = true;
                break;

            case Key.Escape:
                CancelCandidate();
                e.Handled = true;
                break;

            default:
                break;
        }
    }

    private void CommitCandidate()
    {
        ClearActiveCandidateIfUnavailable();
        var index = ActiveIndex;
        var item = ActiveItem;
        if (index < 0 || item is null)
        {
            return;
        }

        var source = ItemsSource;
        SelectedIndex = index;
        ClearActiveCandidateIfUnavailable();
        if (ReferenceEquals(source, ItemsSource) && SelectedIndex == index &&
            ActiveIndex == index && ReferenceEquals(ActiveItem, item))
        {
            OnCommitted(new CandidateEventArgs(CommittedEvent, item, index));
            FinishInteraction(source, index, item);
        }
    }

    private void CancelCandidate()
    {
        var source = ItemsSource;
        var index = ActiveIndex;
        var item = ActiveItem;
        OnCanceled(new CandidateEventArgs(CanceledEvent, item, index));
        FinishInteraction(source, index, item);
    }

    private void FinishInteraction(object? source, int index, object? item)
    {
        if (ReferenceEquals(source, ItemsSource) && ActiveIndex == index && ReferenceEquals(ActiveItem, item))
        {
            ClearActiveCandidate();
        }
    }

    protected virtual void OnCommitted(CandidateEventArgs e) => RaiseEvent(e);

    protected virtual void OnCanceled(CandidateEventArgs e) => RaiseEvent(e);

    protected virtual void MoveToPreviousCandidate()
    {
        var sourceIndex = FindNextEnabledIndex(
            _activeIndex != -1 ? _activeIndex : SelectedIndex,
            -1);
        if (sourceIndex == -1)
        {
            ClearActiveCandidate();
            return;
        }

        TrySetActiveIndex(sourceIndex);
    }

    protected virtual void MoveToNextCandidate()
    {
        var sourceIndex = FindNextEnabledIndex(
            _activeIndex != -1 ? _activeIndex : SelectedIndex,
            1);
        if (sourceIndex == -1)
        {
            ClearActiveCandidate();
            return;
        }

        TrySetActiveIndex(sourceIndex);
    }

    protected internal override void NotifyItemClicked(ListViewItem item)
    {
        if (IsSingleMode() && !item.IsGroupItem)
        {
            CommitCandidate();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsGroupEnabledProperty || change.Property == IsHideSelectedOptionsProperty ||
            (change.Property == SelectedIndexesProperty && IsHideSelectedOptions))
        {
            RefreshOptionPositions();
        }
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

    public bool TrySetActiveItem(object item)
    {
        if (item is null or IGroupListItemData { IsGroupItem: true })
        {
            return false;
        }
        if (ReferenceEquals(item, ActiveItem) && TrySetActiveIndex(ActiveIndex))
        {
            return true;
        }

        var equalIndex = -1;
        foreach (var sourceIndex in EnumerateCurrentViewSourceIndexes())
        {
            if (!TryGetSourceItem(sourceIndex, out var sourceItem))
            {
                continue;
            }
            if (ReferenceEquals(sourceItem, item))
            {
                return TrySetActiveIndex(sourceIndex);
            }
            if (equalIndex < 0 && Equals(sourceItem, item))
            {
                equalIndex = sourceIndex;
            }
        }
        return equalIndex >= 0 && TrySetActiveIndex(equalIndex);
    }

    public bool TrySetActiveIndex(int index)
    {
        if (!TryGetViewIndex(index, out var localIndex) ||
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

        if (SetActiveCandidate(index, candidateItem!, candidateContainer) &&
            ActiveIndex == index && ReferenceEquals(ActiveItem, candidateItem))
        {
            ScrollIntoView(localIndex);
        }

        return true;
    }

    protected internal override bool UpdateSelectionFromPointerEvent(Control source, PointerEventArgs e)
    {
        if (SelectionAccess != SelectionAccess.Full)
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

    private void HandleOptionRowsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RefreshOptionPositions();
    }

    private void RefreshOptionPositions()
    {
        _excludedOptionIndexes = null;
        foreach (var container in GetRealizedContainers())
        {
            if (container is SelectCandidateListItem row)
            {
                UpdateOptionPosition(row, IndexFromContainer(row));
            }
        }
    }

    private List<int> GetExcludedOptionIndexes()
    {
        // Headings and hidden selections occupy view indexes, but are not options in the accessible set.
        var indexes = IsGroupEnabled ? new List<int>(GetHeadingIndexes()) : [];
        if (IsHideSelectedOptions && SelectedIndexes.Count > 0)
        {
            foreach (var sourceIndex in SelectedIndexes)
            {
                if (TryGetViewIndex(sourceIndex, out var viewIndex))
                {
                    indexes.Add(viewIndex);
                }
            }
            indexes.Sort();
        }
        return indexes;
    }

    private void UpdateOptionPosition(SelectCandidateListItem row, int viewIndex)
    {
        var count = Items.Count;
        var position = viewIndex + 1;
        if (IsGroupEnabled || IsHideSelectedOptions)
        {
            var excluded = _excludedOptionIndexes ??= GetExcludedOptionIndexes();
            var slot = excluded.BinarySearch(viewIndex);
            position = slot >= 0 ? -1 : position - ~slot;
            count -= excluded.Count;
        }
        row.OptionPosition = position > 0 && position <= count ? position : -1;
        row.OptionCount = row.OptionPosition > 0 ? count : -1;
    }

    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        if (container is SelectCandidateListItem row)
        {
            UpdateOptionPosition(row, newIndex);
        }
    }

    protected override void OnItemClearing(ListViewItem container)
    {
        if (container is SelectCandidateListItem listItem)
        {
            listItem.OptionPosition = -1;
            listItem.OptionCount = -1;
            listItem.ClearValue(SelectCandidateListItem.IsActiveCandidateProperty);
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

    internal IReadOnlyList<ISelectOption> GetCandidateSnapshot()
    {
        var options = new List<ISelectOption>(ItemCount);
        for (var index = 0; index < ItemCount; index++)
        {
            if (TryGetSourceIndex(index, out var sourceIndex) &&
                TryGetSourceItem(sourceIndex, out var item) && item is ISelectOption option)
            {
                options.Add(option);
            }
        }
        return options.AsReadOnly();
    }

    internal void ActivateFirstOption()
    {
        var first = FindNextEnabledIndex(-1, 1);
        if (first >= 0)
        {
            TrySetActiveIndex(first);
        }
        else
        {
            ClearActiveCandidate();
        }
    }

    internal void ClearActiveCandidateIfUnavailable()
    {
        if (ActiveIndex < 0 ||
            !TryGetViewIndex(ActiveIndex, out var viewIndex) ||
            !TryGetSourceItem(ActiveIndex, out var candidateItem) ||
            !ReferenceEquals(candidateItem, ActiveItem) ||
            !IsCandidateAvailable(ActiveIndex, candidateItem, ContainerFromIndex(viewIndex) as SelectCandidateListItem))
        {
            if (ActiveIndex >= 0 || ActiveItem is not null)
            {
                ClearActiveCandidate();
            }
        }
    }

    internal void ClearActiveCandidate()
    {
        if (ActiveIndex == -1 && ActiveItem is null)
        {
            return;
        }

        SetActiveCandidate(-1, null, null);
    }

    internal void NotifyCandidateContainerAvailabilityChanged(SelectCandidateListItem listItem)
    {
        if (!listItem.IsActiveCandidate)
        {
            return;
        }

        if (!TryGetSourceIndex(listItem, out var sourceIndex) ||
            !TryGetViewIndex(sourceIndex, out _) ||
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

    private void HandleMultiModeCommit()
    {
        ClearActiveCandidateIfUnavailable();
        ToggleVisibleItemSelection();
    }

    private void HandleSelectItemChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.NewValue == null)
        {
            ResetScrollViewer();
        }
    }

    private int FindNextEnabledIndex(int startSourceIndex, int delta)
    {
        var count = ItemCount;
        var viewIndex = startSourceIndex >= 0 && TryGetViewIndex(startSourceIndex, out var current)
            ? current
            : delta > 0 ? -1 : count;
        for (var step = 0; step < count; step++)
        {
            viewIndex = (viewIndex + delta + count) % count;
            if (TryGetSourceIndex(viewIndex, out var sourceIndex) &&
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
                              (!atLimit || (TryGetSourceIndex(row, out var index) && Selection.IsSelected(index)));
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
        if (!TryGetSourceIndex(listItem, out sourceIndex) ||
            !TryGetViewIndex(sourceIndex, out _) ||
            !TryGetSourceItem(sourceIndex, out var candidateItem) ||
            !IsCandidateAvailable(sourceIndex, candidateItem, listItem))
        {
            return false;
        }

        SetActiveCandidate(sourceIndex, candidateItem!, listItem);
        return true;
    }

    private bool SetActiveCandidate(int sourceIndex, object? candidateItem, SelectCandidateListItem? candidateContainer)
    {
        var isUnchanged = ActiveIndex == sourceIndex &&
                          ReferenceEquals(ActiveItem, candidateItem);
        if (isUnchanged)
        {
            if (candidateContainer is not null)
            {
                SetCandidateProjectionIfChanged(candidateContainer, true);
            }
            return false;
        }

        var oldIndex = _activeIndex;
        var oldItem = _activeItem;
        _activeIndex = sourceIndex;
        _activeItem = candidateItem;
        ClearCandidateProjection(oldIndex, oldItem);
        if (candidateContainer is not null && IsCurrentCandidate())
        {
            SetCandidateProjectionIfChanged(candidateContainer, true);
        }
        if (!ReferenceEquals(oldItem, candidateItem) && IsCurrentCandidate())
        {
            RaisePropertyChanged(ActiveItemProperty, oldItem, candidateItem);
        }
        if (oldIndex != sourceIndex && IsCurrentCandidate())
        {
            RaisePropertyChanged(ActiveIndexProperty, oldIndex, sourceIndex);
        }

        bool IsCurrentCandidate() =>
            ActiveIndex == sourceIndex && ReferenceEquals(ActiveItem, candidateItem);

        return true;
    }

    private void ClearCandidateProjection(int sourceIndex, object? candidateItem)
    {
        if (sourceIndex >= 0 && TryGetViewIndex(sourceIndex, out var viewIndex) &&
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
        return ActiveIndex >= 0 &&
               TryGetSourceIndex(viewIndex, out var sourceIndex) &&
               sourceIndex == ActiveIndex &&
               ReferenceEquals(item, ActiveItem);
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
        if (listItem.IsActiveCandidate != isSelected)
        {
            listItem.SetCurrentValue(SelectCandidateListItem.IsActiveCandidateProperty, isSelected);
        }
    }

    private void ToggleVisibleItemSelection()
    {
        var sourceIndex = ActiveIndex;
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

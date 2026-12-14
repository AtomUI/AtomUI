using System.Collections.Specialized;
using AtomUI.Controls.Data;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// The list of candidates that a host control such as AutoComplete or Mentions shows in its popup, based on
/// <see cref="ListBox" />. Next to the selection it keeps an active candidate
/// (<see cref="CandidateSelectedItem" />): the highlighted item that Enter commits or toggles and that the
/// arrow keys and the mouse move. The list uses the hosting control's theme resources.
/// </summary>
[TokenOwnerTransparent]
public class CandidateList : ListBox, ICandidateList
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsCandidateItemNavigationEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCandidateItemNavigationEnabledProperty =
        AvaloniaProperty.Register<CandidateList, bool>(nameof(IsCandidateItemNavigationEnabled), true);

    /// <summary>
    /// Identifies the <see cref="CandidateSelectedItem" /> property.
    /// </summary>
    public static readonly DirectProperty<CandidateList, object?> CandidateSelectedItemProperty =
        AvaloniaProperty.RegisterDirect<CandidateList, object?>(
            nameof(CandidateSelectedItem),
            o => o.CandidateSelectedItem,
            (o, v) => o.CandidateSelectedItem = v,
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="CandidateSelectedIndex" /> property.
    /// </summary>
    public static readonly DirectProperty<CandidateList, int> CandidateSelectedIndexProperty =
        AvaloniaProperty.RegisterDirect<CandidateList, int>(
            nameof(CandidateSelectedIndex),
            o => o.CandidateSelectedIndex,
            (o, v) => o.CandidateSelectedIndex = v,
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="MaxCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxCountProperty =
        AvaloniaProperty.Register<CandidateList, int>(nameof(MaxCount), int.MaxValue);

    /// <summary>
    /// Enables Up and Down navigation by default. When disabled the host retains those keys.
    /// </summary>
    public bool IsCandidateItemNavigationEnabled
    {
        get => GetValue(IsCandidateItemNavigationEnabledProperty);
        set => SetValue(IsCandidateItemNavigationEnabledProperty, value);
    }

    private object? _candidateSelectedItem;

    /// <summary>
    /// Gets or sets the active candidate, the highlighted item that a commit acts on, or <see langword="null" />
    /// when no candidate is active. Setting an item that is not available as a candidate (not in the list,
    /// disabled, or blocked by <see cref="MaxCount" />) clears the active candidate instead.
    /// </summary>
    public object? CandidateSelectedItem
    {
        get => _candidateSelectedItem;
        set
        {
            if (value is null || !TrySetCandidateItemSelected(value))
            {
                ClearActiveCandidate();
            }
        }
    }

    private int _candidateSelectedIndex = -1;

    /// <summary>
    /// Gets or sets the index of the active candidate (<see cref="CandidateSelectedItem" />) in <c>Items</c>, or -1
    /// when no candidate is active. Setting a negative index, or an index whose item is not available as a
    /// candidate, clears the active candidate.
    /// </summary>
    public int CandidateSelectedIndex
    {
        get => _candidateSelectedIndex;
        set
        {
            if (!TrySetCandidateItemSelected(value))
            {
                ClearActiveCandidate();
            }
        }
    }

    /// <summary>
    /// Gets or sets the selection limit in multiple selection mode. The default is <c>int.MaxValue</c>.
    /// At the limit only selected rows remain available, so the user can deselect them.
    /// </summary>
    public int MaxCount
    {
        get => GetValue(MaxCountProperty);
        set => SetValue(MaxCountProperty, value);
    }
    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="Commit" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> CommitEvent =
        RoutedEvent.Register<CandidateList, RoutedEventArgs>(
            nameof(Commit),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="Cancel" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> CancelEvent =
        RoutedEvent.Register<CandidateList, RoutedEventArgs>(
            nameof(Cancel),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Raised once for a valid single-selection click or Enter. The selected item is available to the handler.
    /// The list clears the completed choice on return unless the handler has changed the selection or candidate.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Commit
    {
        add => AddHandler(CommitEvent, value);
        remove => RemoveHandler(CommitEvent, value);
    }

    /// <summary>
    /// Raised before Escape clears the active candidate and any temporary single selection.
    /// A multiple selection is preserved.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Cancel
    {
        add => AddHandler(CancelEvent, value);
        remove => RemoveHandler(CancelEvent, value);
    }
    #endregion

    #region 内部属性定义

    // Candidate text colors from the host's Token, passed to every prepared item (as ItemSelectedBg).
    internal static readonly StyledProperty<IBrush?> ItemColorProperty =
        AvaloniaProperty.Register<CandidateList, IBrush?>(nameof(ItemColor));

    internal static readonly StyledProperty<IBrush?> ItemSelectedColorProperty =
        AvaloniaProperty.Register<CandidateList, IBrush?>(nameof(ItemSelectedColor));

    // The key of the token ItemSelectedColor comes from, set by the host theme beside it: an explicitly set token keeps
    // the selected text on a selected fill the application supplies.
    internal static readonly StyledProperty<object?> ItemSelectedColorTokenKeyProperty =
        AvaloniaProperty.Register<CandidateList, object?>(nameof(ItemSelectedColorTokenKey));

    // The key of the token ItemColor comes from, for the highlighted candidate on a hover fill the application supplies.
    internal static readonly StyledProperty<object?> ItemColorTokenKeyProperty =
        AvaloniaProperty.Register<CandidateList, object?>(nameof(ItemColorTokenKey));

    // Candidate row margin and corners from the host's Token (a design language insets rounded rows with a gap).
    internal static readonly StyledProperty<Thickness> ItemMarginProperty =
        AvaloniaProperty.Register<CandidateList, Thickness>(nameof(ItemMargin));

    internal static readonly StyledProperty<CornerRadius> ItemCornerRadiusProperty =
        AvaloniaProperty.Register<CandidateList, CornerRadius>(nameof(ItemCornerRadius));

    // The middle-size row height from the host's Token (its option height).
    internal static readonly StyledProperty<double> ItemMinHeightProperty =
        AvaloniaProperty.Register<CandidateList, double>(nameof(ItemMinHeight));

    internal IBrush? ItemColor
    {
        get => GetValue(ItemColorProperty);
        set => SetValue(ItemColorProperty, value);
    }

    internal IBrush? ItemSelectedColor
    {
        get => GetValue(ItemSelectedColorProperty);
        set => SetValue(ItemSelectedColorProperty, value);
    }

    internal object? ItemSelectedColorTokenKey
    {
        get => GetValue(ItemSelectedColorTokenKeyProperty);
        set => SetValue(ItemSelectedColorTokenKeyProperty, value);
    }

    internal object? ItemColorTokenKey
    {
        get => GetValue(ItemColorTokenKeyProperty);
        set => SetValue(ItemColorTokenKeyProperty, value);
    }

    internal Thickness ItemMargin
    {
        get => GetValue(ItemMarginProperty);
        set => SetValue(ItemMarginProperty, value);
    }

    internal CornerRadius ItemCornerRadius
    {
        get => GetValue(ItemCornerRadiusProperty);
        set => SetValue(ItemCornerRadiusProperty, value);
    }

    internal double ItemMinHeight
    {
        get => GetValue(ItemMinHeightProperty);
        set => SetValue(ItemMinHeightProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal const string PopupListItemClass = "semantic-popup-list-item";

    internal void InvalidateCandidate(CandidateListItem row)
    {
        if (IndexFromContainer(row) == CandidateSelectedIndex)
        {
            ClearActiveCandidate();
        }
    }

    /// <summary>
    /// Resolves whether a candidate item is enabled, for hosts whose item type is not <see cref="IListItemData" />
    /// (Mentions uses <see cref="IMentionOption.IsEnabled" />). The host can veto both activation and
    /// container input in addition to the restrictions imposed by the base list.
    /// </summary>
    internal Func<object?, bool>? ItemEnabledResolver
    {
        get => _itemEnabledResolver;
        set
        {
            if (ReferenceEquals(_itemEnabledResolver, value))
            {
                return;
            }

            _itemEnabledResolver = value;
            RefreshAvailability();
        }
    }

    #endregion

    private Func<object?, bool>? _itemEnabledResolver;

    static CandidateList()
    {
        SelectionChangedEvent.AddClassHandler<CandidateList>((list, args) =>
        {
            if (ReferenceEquals(args.Source, list) && !list.IsSingleMode() && list.MaxCount != int.MaxValue)
            {
                list.RefreshAvailability();
            }
        });
    }

    /// <summary>
    /// Tracks the active source slot across indexed collection changes.
    /// </summary>
    public CandidateList()
    {
        Items.CollectionChanged += HandleCandidateItemsChanged;
    }

    /// <summary>
    /// Activates the first reference match, falling back to value equality. A missing or unavailable item
    /// returns <see langword="false" /> without changing the current candidate.
    /// </summary>
    public bool TrySetCandidateItemSelected(object item)
    {
        for (var i = 0; i < ItemCount; i++)
        {
            if (ReferenceEquals(Items[i], item))
            {
                return TrySetCandidateItemSelected(i);
            }
        }
        return TrySetCandidateItemSelected(Items.IndexOf(item));
    }

    /// <summary>
    /// Activates and reveals an available source slot. An invalid or unavailable index returns
    /// <see langword="false" /> without changing the current candidate.
    /// </summary>
    public bool TrySetCandidateItemSelected(int index)
    {
        if (!IsUserSelectableIndex(index))
        {
            return false;
        }

        var item = Items[index];
        if (SetActiveCandidate(index, item) && IsCurrentCandidate(index, item))
        {
            ScrollIntoView(index);
        }
        return true;
    }

    /// <inheritdoc />
    public void HandleKeyDown(KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter when IsSingleMode():
                CommitCandidate();
                break;
            case Key.Enter:
                ToggleCandidate();
                break;
            case Key.Up when IsCandidateItemNavigationEnabled:
                SelectPreviousCandidateItem();
                break;
            case Key.Down when IsCandidateItemNavigationEnabled:
                SelectNextCandidateItem();
                break;
            case Key.Escape:
                CancelCandidate();
                break;
            default:
                return;
        }
        e.Handled = true;
    }

    /// <summary>
    /// Moves backward through available rows with wraparound. Call the base method to retain this navigation.
    /// </summary>
    protected virtual void SelectPreviousCandidateItem() => MoveCandidate(-1);

    /// <summary>
    /// Moves forward through available rows with wraparound. Call the base method to retain this navigation.
    /// </summary>
    protected virtual void SelectNextCandidateItem() => MoveCandidate(1);

    /// <summary>
    /// Raises the commit event once the candidate is selected. Call the base method to notify the host.
    /// </summary>
    protected virtual void NotifyCommit() => RaiseEvent(new RoutedEventArgs(CommitEvent, this));

    /// <summary>
    /// Raises the cancellation event before cleanup. Call the base method to notify the host.
    /// </summary>
    protected virtual void NotifyCancel() => RaiseEvent(new RoutedEventArgs(CancelEvent, this));

    /// <inheritdoc />
    protected override void NotifyListBoxItemClicked(ListBoxItem item)
    {
        if (IsSingleMode() && item is CandidateListItem row && TryActivateRow(row))
        {
            CommitCandidate();
        }
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (e.Pointer.Type == PointerType.Mouse &&
            GetContainerFromEventSource(e.Source) is CandidateListItem row)
        {
            TryActivateRow(row);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MaxCountProperty || change.Property == SelectionModeProperty ||
            (change.Property == SelectedItemsProperty && !IsSingleMode() && MaxCount != int.MaxValue))
        {
            RefreshAvailability();
        }
        else if (change.Property == IsSelectableProperty || change.Property == FilterValueSelectorProperty ||
                 change.Property == IsUnmatchedItemHiddenProperty || change.Property == IsEnabledProperty)
        {
            ClearActiveCandidateIfUnavailable();
        }
        else if (change.Property == ItemsSourceProperty || change.Property == FilterValueProperty ||
                 change.Property == FilterProperty)
        {
            ClearActiveCandidate();
        }
        else if (change.Property == SelectedItemProperty && change.NewValue is null && Scroll is { } viewer)
        {
            viewer.Offset = default;
        }
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        var row = item as CandidateListItem ?? new CandidateListItem();
        row.Classes.Set(PopupListItemClass, true);
        return row;
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        NeedsContainer<CandidateListItem>(item, out recycleKey);
        return true;
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        ClearActiveCandidate();
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is CandidateListItem row)
        {
            ApplyCandidateAvailability(row, item, index);
            SetHighlight(row, index == CandidateSelectedIndex);
        }
    }

    /// <inheritdoc />
    private protected override bool IsUserSelectableIndex(int index)
    {
        // ListBox already checks IListItemData, the filter and the effective state of a realized row.
        return IsSelectable && IsEffectivelyEnabled && base.IsUserSelectableIndex(index) &&
               Items[index] is { } item && ItemEnabledResolver?.Invoke(item) != false && IsWithinLimit(index);
    }

    private bool IsSingleMode() => (SelectionMode & SelectionMode.Multiple) == 0;

    private bool IsWithinLimit(int index) =>
        IsSingleMode() || MaxCount == int.MaxValue || Selection.Count < MaxCount || Selection.IsSelected(index);

    private void ApplyCandidateAvailability(CandidateListItem row, object? item, int index)
    {
        var enabled = item is not null and not IListItemData { IsEnabled: false } &&
                      ItemEnabledResolver?.Invoke(item) != false && IsWithinLimit(index);
        row.SetBlockedByList(!enabled);
    }

    private void RefreshAvailability()
    {
        foreach (var child in GetRealizedContainers())
        {
            if (child is CandidateListItem row)
            {
                var index = IndexFromContainer(row);
                if ((uint)index < (uint)ItemCount)
                {
                    ApplyCandidateAvailability(row, Items[index], index);
                }
            }
        }
        ClearActiveCandidateIfUnavailable();
    }

    private void ClearActiveCandidateIfUnavailable()
    {
        if (CandidateSelectedIndex >= 0 && !IsUserSelectableIndex(CandidateSelectedIndex))
        {
            ClearActiveCandidate();
        }
    }

    private void MoveCandidate(int direction)
    {
        if (!IsSelectable || !IsEffectivelyEnabled)
        {
            ClearActiveCandidate();
            return;
        }

        var count = ItemCount;
        var index = CandidateSelectedIndex >= 0 ? CandidateSelectedIndex : SelectedIndex;
        if (index < 0 && direction < 0)
        {
            index = count;
        }
        for (var visited = 0; visited < count; visited++)
        {
            index = (index + direction + count) % count;
            if (TrySetCandidateItemSelected(index))
            {
                return;
            }
        }
        ClearActiveCandidate();
    }

    private bool TryActivateRow(CandidateListItem row)
    {
        var index = IndexFromContainer(row);
        if (!IsUserSelectableIndex(index))
        {
            return false;
        }
        var item = Items[index];
        SetActiveCandidate(index, item);
        return IsCurrentCandidate(index, item);
    }

    private void CommitCandidate()
    {
        var index = CandidateSelectedIndex;
        var item = CandidateSelectedItem;
        if (!IsUserSelectableIndex(index))
        {
            ClearActiveCandidate();
            return;
        }

        var source = ItemsSource;
        SetCurrentValue(SelectedIndexProperty, index);
        if (!ReferenceEquals(source, ItemsSource) || SelectedIndex != index || !IsCurrentCandidate(index, item))
        {
            return;
        }

        NotifyCommit();
        FinishInteraction(source, index, item, index);
    }

    private void CancelCandidate()
    {
        var source = ItemsSource;
        var index = CandidateSelectedIndex;
        var item = CandidateSelectedItem;
        var selected = SelectedIndex;
        NotifyCancel();
        FinishInteraction(source, index, item, selected);
    }

    private void FinishInteraction(object? source, int index, object? item, int selected)
    {
        // Both the routed event and the candidate change can start a new interaction synchronously.
        if (!ReferenceEquals(source, ItemsSource) || !IsCurrentCandidate(index, item) || SelectedIndex != selected)
        {
            return;
        }

        ClearActiveCandidate();
        if (IsSingleMode() && ReferenceEquals(source, ItemsSource) && CandidateSelectedIndex < 0 && SelectedIndex == selected)
        {
            Selection.Clear();
        }
    }

    private void ToggleCandidate()
    {
        var index = CandidateSelectedIndex;
        if (!IsUserSelectableIndex(index))
        {
            ClearActiveCandidate();
        }
        else if (Selection.IsSelected(index))
        {
            Selection.Deselect(index);
        }
        else
        {
            Selection.Select(index);
        }
    }

    private bool IsCurrentCandidate(int index, object? item) =>
        CandidateSelectedIndex == index && ReferenceEquals(CandidateSelectedItem, item);

    private void ClearActiveCandidate() => SetActiveCandidate(-1, null);

    private bool SetActiveCandidate(int index, object? item)
    {
        if (IsCurrentCandidate(index, item))
        {
            return false;
        }

        var oldItem = _candidateSelectedItem;
        var oldIndex = _candidateSelectedIndex;
        _candidateSelectedItem = item;
        _candidateSelectedIndex = index;
        if (oldIndex >= 0 && ContainerFromIndex(oldIndex) is CandidateListItem previous)
        {
            SetHighlight(previous, false);
        }
        if (index >= 0 && IsCurrentCandidate(index, item) && ContainerFromIndex(index) is CandidateListItem current)
        {
            SetHighlight(current, true);
        }
        // Observers of either property can replace the source or activate a different slot synchronously.
        if (!ReferenceEquals(oldItem, item) && IsCurrentCandidate(index, item))
        {
            RaisePropertyChanged(CandidateSelectedItemProperty, oldItem, item);
        }
        if (oldIndex != index && IsCurrentCandidate(index, item))
        {
            RaisePropertyChanged(CandidateSelectedIndexProperty, oldIndex, index);
        }
        return true;
    }

    private static void SetHighlight(CandidateListItem row, bool active)
    {
        if (row.IsCandidateSelected != active)
        {
            row.SetCurrentValue(CandidateListItem.IsCandidateSelectedProperty, active);
        }
    }

    private void HandleCandidateItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        var index = CandidateSelectedIndex;
        if (index < 0)
        {
            return;
        }
        var removed = e.OldItems?.Count ?? 0;
        var added = e.NewItems?.Count ?? 0;
        var wasRemoved = removed > 0 && index >= e.OldStartingIndex && index < e.OldStartingIndex + removed;
        if (e.Action == NotifyCollectionChangedAction.Reset || (wasRemoved && e.Action != NotifyCollectionChangedAction.Move))
        {
            ClearActiveCandidate();
            return;
        }
        if (wasRemoved)
        {
            index = e.NewStartingIndex + index - e.OldStartingIndex;
        }
        else
        {
            if (removed > 0 && index >= e.OldStartingIndex + removed)
            {
                index -= removed;
            }
            if (added > 0 && index >= e.NewStartingIndex)
            {
                index += added;
            }
        }
        if ((uint)index >= (uint)ItemCount)
        {
            ClearActiveCandidate();
            return;
        }
        // Containers still have their old indexes during this notification. A surviving row carries its
        // highlight with it, and preparation projects the new slot when the panel re-creates that row.
        SetAndRaise(CandidateSelectedIndexProperty, ref _candidateSelectedIndex, index);
    }
}

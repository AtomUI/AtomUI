using System.Diagnostics;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Controls.Utils;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

public partial class ListView
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsAutoScrollToSelectedItem" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAutoScrollToSelectedItemProperty =
        AvaloniaProperty.Register<ListView, bool>(nameof(IsAutoScrollToSelectedItem), true);

    /// <summary>
    /// Identifies the <see cref="Selection" /> property.
    /// </summary>
    public static readonly DirectProperty<ListView, IListViewSelection> SelectionProperty =
        AvaloniaProperty.RegisterDirect<ListView, IListViewSelection>(nameof(Selection), o => o.Selection);

    /// <summary>
    /// Identifies the <see cref="SelectedIndex" /> property.
    /// </summary>
    public static readonly DirectProperty<ListView, int> SelectedIndexProperty =
        AvaloniaProperty.RegisterDirect<ListView, int>(
            nameof(SelectedIndex), o => o.SelectedIndex, (o, value) => o.SelectedIndex = value,
            unsetValue: -1, defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Identifies the <see cref="SelectedIndexes" /> property.
    /// </summary>
    public static readonly DirectProperty<ListView, IReadOnlyList<int>> SelectedIndexesProperty =
        AvaloniaProperty.RegisterDirect<ListView, IReadOnlyList<int>>(nameof(SelectedIndexes), o => o.SelectedIndexes);

    /// <summary>
    /// Identifies the <see cref="SelectedItem" /> property.
    /// </summary>
    public static readonly DirectProperty<ListView, object?> SelectedItemProperty =
        AvaloniaProperty.RegisterDirect<ListView, object?>(nameof(SelectedItem), o => o.SelectedItem);

    /// <summary>
    /// Identifies the <see cref="SelectedItems" /> property.
    /// </summary>
    public static readonly DirectProperty<ListView, IReadOnlyList<object?>> SelectedItemsProperty =
        AvaloniaProperty.RegisterDirect<ListView, IReadOnlyList<object?>>(nameof(SelectedItems), o => o.SelectedItems);

    /// <summary>
    /// Identifies the <see cref="SelectedValue" /> property.
    /// </summary>
    public static readonly DirectProperty<ListView, object?> SelectedValueProperty =
        AvaloniaProperty.RegisterDirect<ListView, object?>(nameof(SelectedValue), o => o.SelectedValue);

    /// <summary>
    /// Identifies the <see cref="SelectedValueBinding" /> property.
    /// </summary>
    public static readonly StyledProperty<BindingBase?> SelectedValueBindingProperty =
        AvaloniaProperty.Register<ListView, BindingBase?>(nameof(SelectedValueBinding));

    /// <summary>
    /// Identifies the <see cref="ItemKeySelector" /> property.
    /// </summary>
    public static readonly StyledProperty<ListItemKeySelector?> ItemKeySelectorProperty =
        AvaloniaProperty.Register<ListView, ListItemKeySelector?>(nameof(ItemKeySelector));

    /// <summary>
    /// Identifies the <see cref="SelectionMode" /> property.
    /// </summary>
    public static readonly StyledProperty<SelectionMode> SelectionModeProperty =
        AvaloniaProperty.Register<ListView, SelectionMode>(nameof(SelectionMode));

    /// <summary>
    /// Identifies the IsSelected attached property, which records on an item container whether its item is selected.
    /// </summary>
    /// <remarks>
    /// The value belongs to the single container that carries it and does not propagate.
    /// The list writes it on each item container from its selection model and keeps a binding on the container intact.
    /// A container that raises the IsSelectedChanged routed event makes the list apply its current value to the
    /// selection model.
    /// </remarks>
    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.RegisterAttached<ListView, Control, bool>("IsSelected", defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Identifies the <see cref="IsTextSearchEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTextSearchEnabledProperty =
        AvaloniaProperty.Register<ListView, bool>(nameof(IsTextSearchEnabled), false);

    /// <summary>
    /// Identifies the <see cref="IsWrapSelection" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsWrapSelectionProperty =
        AvaloniaProperty.Register<ListView, bool>(nameof(IsWrapSelection), false);

    /// <summary>
    /// Scrolls the selection anchor into view when the list is attached to a visual tree or its template is applied.
    /// The scroll runs at most once per template application, and only when the anchor item is in the current view.
    /// The default is <see langword="true" />.
    /// </summary>
    /// <remarks>
    /// Setting the property to <see langword="true" /> later starts the same scroll attempt.
    /// </remarks>
    public bool IsAutoScrollToSelectedItem
    {
        get => GetValue(IsAutoScrollToSelectedItemProperty);
        set => SetValue(IsAutoScrollToSelectedItemProperty, value);
    }

    private readonly ListViewSelectionModel _selection = new();

    /// <summary>
    /// The selection model of the list, through which the selection is queried and changed.
    /// A change made through it updates <see cref="SelectedIndex" />, <see cref="SelectedIndexes" />,
    /// <see cref="SelectedItem" />, <see cref="SelectedItems" /> and <see cref="SelectedValue" />, and raises
    /// <see cref="SelectionChanged" /> when the selected items change.
    /// </summary>
    public IListViewSelection Selection => _selection;

    /// <summary>
    /// The source index of the active item, or -1 when there is no active item.
    /// Setting a non-negative index selects that item through the selection model; setting a negative index clears the
    /// selection.
    /// </summary>
    public int SelectedIndex
    {
        get => Selection.SelectedIndex;
        set
        {
            if (value < 0)
            {
                Selection.Clear();
            }
            else
            {
                Selection.Select(value);
            }
        }
    }

    /// <summary>
    /// The source indexes of the selected items.
    /// </summary>
    public IReadOnlyList<int> SelectedIndexes => Selection.SelectedIndexes;
    /// <summary>
    /// The active item, or <see langword="null" /> when there is no active item.
    /// </summary>
    public object? SelectedItem => Selection.SelectedItem;
    /// <summary>
    /// The selected items, in the order of <see cref="SelectedIndexes" />.
    /// </summary>
    public IReadOnlyList<object?> SelectedItems => Selection.SelectedItems;

    private object? _selectedValue;

    /// <summary>
    /// The value of the active item evaluated with <see cref="SelectedValueBinding" />, or the active item itself
    /// when no binding is set.
    /// <see langword="null" /> when there is no active item.
    /// </summary>
    /// <remarks>
    /// Updated after every selection change, before <see cref="SelectionChanged" /> is raised.
    /// </remarks>
    public object? SelectedValue => _selectedValue;

    /// <summary>
    /// The binding that is evaluated on the active item to produce <see cref="SelectedValue" />.
    /// The default, <see langword="null" />, makes <see cref="SelectedValue" /> the active item itself.
    /// </summary>
    /// <remarks>
    /// Changing the binding evaluates <see cref="SelectedValue" /> again from the current active item.
    /// </remarks>
    public BindingBase? SelectedValueBinding
    {
        get => GetValue(SelectedValueBindingProperty);
        set => SetValue(SelectedValueBindingProperty, value);
    }

    /// <summary>
    /// A delegate that returns the key which identifies a source item.
    /// The default is <see langword="null" />, which sets no selector.
    /// </summary>
    /// <remarks>
    /// Reset and source replacement restore selected entries with unique, nonempty keys. Without a selector
    /// the list uses the item key supplied by <see cref="IListItemData" />.
    /// </remarks>
    public ListItemKeySelector? ItemKeySelector
    {
        get => GetValue(ItemKeySelectorProperty);
        set => SetValue(ItemKeySelectorProperty, value);
    }

    /// <summary>
    /// The selection behavior, as a combination of <see cref="Avalonia.Controls.SelectionMode" /> flags.
    /// The default is single selection. Leaving multiple selection keeps the active item or, if it was
    /// deselected, the first selected item in source order.
    /// <c>SelectionMode.Multiple</c> lets a range selection extend the selection from the anchor and lets a toggle
    /// add or remove a single item.
    /// <c>SelectionMode.Toggle</c> makes a user gesture toggle the item without the toggle modifier.
    /// <c>SelectionMode.AlwaysSelected</c> fills an empty selection with the first enabled item in logical order
    /// while selection is enabled.
    /// </summary>
    public SelectionMode SelectionMode
    {
        get => GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    /// <summary>
    /// Selects the first enabled visible match for a case-insensitive prefix typed on the list or a row.
    /// A pause of one second starts a new prefix. The search uses TextSearch.TextBinding, then DisplayMemberBinding,
    /// then the item content.
    /// The default is <see langword="false" />.
    /// </summary>
    public bool IsTextSearchEnabled
    {
        get => GetValue(IsTextSearchEnabledProperty);
        set => SetValue(IsTextSearchEnabledProperty, value);
    }

    /// <summary>
    /// Makes keyboard navigation of the selection move from the last item to the first one and from the first item
    /// to the last one, instead of stopping at the ends.
    /// The default is <see langword="false" />.
    /// </summary>
    public bool IsWrapSelection
    {
        get => GetValue(IsWrapSelectionProperty);
        set => SetValue(IsWrapSelectionProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the IsSelectedChanged routed event: a bubbling notification that the IsSelected attached
    /// property of an item container changed.
    /// </summary>
    /// <remarks>
    /// The list handles the event with a class handler. For a direct child container that has a source index, the
    /// current IsSelected value is applied to the selection model, and the event is marked handled unless the list
    /// itself is the source.
    /// </remarks>
    public static readonly RoutedEvent<RoutedEventArgs> IsSelectedChangedEvent =
        SelectingItemsControl.IsSelectedChangedEvent;

    /// <summary>
    /// Identifies the <see cref="SelectionChanged" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<ListViewSelectionChangedEventArgs> SelectionChangedEvent =
        RoutedEvent.Register<ListView, ListViewSelectionChangedEventArgs>(nameof(SelectionChanged), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised after the selected items change.
    /// </summary>
    /// <remarks>
    /// The list raises it once the selection model, <see cref="SelectedValue" /> and the item containers are
    /// updated, and only for a change that alters the selected items. The event bubbles.
    /// </remarks>
    public event EventHandler<ListViewSelectionChangedEventArgs>? SelectionChanged
    {
        add => AddHandler(SelectionChangedEvent, value);
        remove => RemoveHandler(SelectionChangedEvent, value);
    }

    #endregion

    private IListCollectionEntryView? _entryView;
    private DispatcherOperation? _initialScroll;
    private bool _refreshSelectedValueOnCommit;
    private BindingEvaluator<object?>? _selectedValueBindingEvaluator;
    private string _textSearchTerm = string.Empty;
    private long _lastTextInput;

    /// <summary>
    /// Returns whether the container is marked as selected.
    /// </summary>
    public static bool GetIsSelected(Control control) => control.GetValue(IsSelectedProperty);
    /// <summary>
    /// Marks the container as selected or not selected.
    /// </summary>
    /// <remarks>
    /// Only the value on the container changes. The list applies it to its selection model when the container raises
    /// the IsSelectedChanged routed event.
    /// </remarks>
    public static void SetIsSelected(Control control, bool value) => control.SetValue(IsSelectedProperty, value);

    /// <summary>
    /// Calls the base implementation, then scrolls the selection anchor into view when
    /// <see cref="IsAutoScrollToSelectedItem" /> is set.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        RequestInitialScroll();
    }

    /// <summary>
    /// Applies the selection bookkeeping of this part to a property change and ignores every other property.
    /// </summary>
    /// <remarks>
    /// <see cref="IsAutoScrollToSelectedItem" /> starts the scroll to the selection anchor and
    /// <see cref="IsWrapSelection" /> is applied to keyboard navigation.
    /// <see cref="SelectionMode" /> is passed to the selection model, and a changed
    /// <see cref="SelectedValueBinding" /> evaluates <see cref="SelectedValue" /> again.
    /// Call it from the <c>OnPropertyChanged</c> override.
    /// </remarks>
    protected void HandlePropertyChangedForSelecting(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsAutoScrollToSelectedItemProperty)
        {
            RequestInitialScroll();
        }
        else if (change.Property == SelectionModeProperty || change.Property == IsSelectableProperty)
        {
            _selection.SetMode(IsSelectable ? SelectionMode : null);
            _textSearchTerm = string.Empty;
        }
        else if (change.Property == IsTextSearchEnabledProperty || change.Property == ItemsSourceProperty ||
                 change.Property == IsKeyboardFocusWithinProperty && !IsKeyboardFocusWithin ||
                 change.Property == TextSearch.TextBindingProperty || change.Property == DisplayMemberBindingProperty)
        {
            _textSearchTerm = string.Empty;
        }
        else if (change.Property == IsWrapSelectionProperty)
        {
            this.SetWrapFocus(IsWrapSelection);
        }
        else if (change.Property == SelectedValueBindingProperty)
        {
            UpdateSelectedValueFromItem();
        }
    }

    /// <summary>
    /// Returns the item container that is, or visually contains, <paramref name="eventSource" />, or
    /// <see langword="null" /> when the source lies outside the item containers.
    /// </summary>
    /// <remarks>
    /// The visual tree is walked upwards; only a direct child of this list with a valid item index counts.
    /// </remarks>
    protected Control? GetContainerFromEventSource(object? eventSource)
    {
        for (var current = eventSource as Visual; current is not null; current = current.GetVisualParent())
        {
            if (current is Control control && control.Parent == this && IndexFromContainer(control) >= 0)
            {
                return control;
            }
        }

        return null;
    }

    /// <summary>
    /// Calls the base implementation, then updates the container for its view index <paramref name="index" />:
    /// the entry it displays, its split-line visibility and its selected state.
    /// </summary>
    /// <remarks>
    /// Only <see cref="ListViewItem" /> containers are affected. The container that displays the selection anchor
    /// becomes the tab-once active element.
    /// </remarks>
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        PrepareContainerState(container, index);
        if (container is ListViewItem { EntryId: { } id } && _selection.IsAnchor(id))
        {
            KeyboardNavigation.SetTabOnceActiveElement(this, container);
        }
    }

    /// <summary>
    /// Calls the base implementation, then repeats the per-container update of
    /// <see cref="ContainerForItemPreparedOverride" /> for the new view index <paramref name="newIndex" />.
    /// </summary>
    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        PrepareContainerState(container, newIndex);
    }

    private void PrepareContainerState(Control container, int index)
    {
        if (container is ListViewItem row)
        {
            TryGetPresentationNode(index, out var node);
            row.EntryId = node?.Entry?.Id;
            row.IsGroupItem = node?.IsGroupHeader ?? row is GroupHeaderItem;
            row.IsSplitLineVisible = ShouldShowSplitLine(index == ItemCount - 1);
            ApplyContainerSelection(row);
        }
    }

    /// <summary>
    /// Resolves the source index of the item that the container displays.
    /// </summary>
    /// <returns>
    /// <see langword="true" /> when <paramref name="container" /> is a <see cref="ListViewItem" /> that displays an
    /// item with a source index, with <paramref name="sourceIndex" /> set to that index. <see langword="false" /> for a
    /// group header, for any other container or when no collection view is attached, with <paramref name="sourceIndex"
    /// /> set to -1.
    /// </returns>
    protected bool TryGetSourceIndexFromContainer(Control container, out int sourceIndex)
    {
        if (container is ListViewItem listItem && listItem.EntryId is not null &&
            _entryView?.TryGetSourceIndex(listItem.EntryId.Value, out sourceIndex) == true)
        {
            return true;
        }

        sourceIndex = -1;
        return false;
    }

    /// <summary>
    /// Resolves the source item at a source index.
    /// </summary>
    /// <returns>
    /// <see langword="true" /> when the collection view has a source entry at <paramref name="sourceIndex" />, with
    /// <paramref name="item" /> set to that item.
    /// <see langword="false" /> otherwise, with <paramref name="item" /> set to <see langword="null" />.
    /// </returns>
    protected bool TryGetSourceItem(int sourceIndex, out object? item)
    {
        if (_entryView?.TryGetSourceEntry(sourceIndex, out var entry) == true)
        {
            item = entry!.Item;
            return true;
        }

        item = null;
        return false;
    }

    /// <summary>
    /// Resolves the source index of the item at a view index of the current view.
    /// </summary>
    /// <returns>
    /// <see langword="true" /> when the current view has an item at <paramref name="viewIndex" /> that has a
    /// source index, with <paramref name="sourceIndex" /> set to that index.
    /// <see langword="false" /> for a group header, for an index outside the view or when no collection view is
    /// attached, with <paramref name="sourceIndex" /> set to -1.
    /// </returns>
    protected bool TryGetSourceIndexFromViewIndex(int viewIndex, out int sourceIndex)
    {
        if (TryGetPresentationNode(viewIndex, out var node) && node!.Entry is not null)
        {
            sourceIndex = _entryView!.TryGetSourceIndex(node.Entry.Id, out var result) ? result : -1;
            return sourceIndex >= 0;
        }

        sourceIndex = -1;
        return false;
    }

    /// <summary>
    /// Resolves the view index in the current view of the item at a source index.
    /// </summary>
    /// <returns>
    /// <see langword="true" /> when the item is in the current view, with <paramref name="viewIndex" /> set to
    /// its view index.
    /// <see langword="false" /> when the item is not in the current view or no collection view is attached,
    /// with <paramref name="viewIndex" /> set to -1.
    /// </returns>
    protected bool TryGetViewIndexFromSourceIndex(int sourceIndex, out int viewIndex)
    {
        if (_entryView?.TryGetSourceEntry(sourceIndex, out var entry) == true)
        {
            var found = _groupPresentation is { } presentation && _collectionView is ListCollectionView view
                ? presentation.TryGetVisibleIndex(view, entry!.Id, out viewIndex)
                : _entryView.TryGetViewIndex(entry!.Id, out viewIndex);
            if (found)
            {
                return true;
            }
        }

        viewIndex = -1;
        return false;
    }

    /// <summary>
    /// Enumerates the source indexes of the items in the current view, in view order.
    /// Group headers are skipped, and the result is empty when no collection view is attached.
    /// </summary>
    protected IEnumerable<int> EnumerateCurrentViewSourceIndexes()
    {
        if (_entryView is null)
        {
            yield break;
        }

        for (var index = 0; TryGetPresentationNode(index, out var node); index++)
        {
            if (node!.Entry is not null && _entryView.TryGetSourceIndex(node.Entry.Id, out var sourceIndex))
            {
                yield return sourceIndex;
            }
        }
    }

    /// <summary>
    /// Enumerates the source indexes of every item of the source collection, including items that the current view
    /// does not show. The result is empty when no collection view is attached.
    /// </summary>
    protected IEnumerable<int> EnumerateSourceIndexes()
    {
        if (_entryView is null)
        {
            yield break;
        }

        for (var index = 0; index < _entryView.SourceEntryCount; index++)
        {
            yield return index;
        }
    }

    /// <summary>
    /// Returns a scope that combines the selection changes made before it is disposed into one change notification.
    /// </summary>
    protected IDisposable BeginSelectionBatchUpdate() => _selection.BeginSelectionBatchUpdate();

    /// <summary>
    /// Applies <c>UpdateSelection</c> to the item of the container that is, or visually contains,
    /// <paramref name="eventSource" />, passing the other arguments on unchanged.
    /// </summary>
    /// <returns>
    /// <see langword="true" /> when the source lies in an item container that has a source index.
    /// <see langword="false" /> for a group header, for any other element or when no collection view is attached.
    /// </returns>
    protected bool UpdateSelectionFromEventSource(object? eventSource, bool select = true, bool rangeModifier = false,
        bool toggleModifier = false, bool rightButton = false, bool fromFocus = false)
    {
        var container = GetContainerFromEventSource(eventSource);
        if (container is not ListViewItem listItem || listItem.IsGroupItem || !TryGetSourceIndexFromContainer(container, out var index))
        {
            return false;
        }

        UpdateSelection(index, select, rangeModifier, toggleModifier, rightButton, fromFocus);
        return true;
    }

    /// <summary>
    /// Applies an input-driven selection to the item at the source index <paramref name="index" />. The rules
    /// are checked in this order and the first match is applied:
    /// <paramref name="select" /> set to <see langword="false" /> deselects the item;
    /// a right click selects an item that is not selected yet and keeps the other selected items;
    /// with <paramref name="rangeModifier" />, <c>SelectionMode.Multiple</c> and an anchor, the range from the anchor to
    /// the item is selected;
    /// a toggle adds or removes the item;
    /// otherwise the item becomes the only selected item.
    /// </summary>
    /// <param name="index">
    /// A negative index or an index without a source item changes nothing.
    /// </param>
    /// <param name="select">
    /// The other arguments are ignored when it is <see langword="false" />.
    /// </param>
    /// <param name="rangeModifier">
    /// Selects the range from the selection anchor to the item.
    /// </param>
    /// <param name="toggleModifier">
    /// Toggles the item even when <c>SelectionMode.Toggle</c> is not set.
    /// </param>
    /// <param name="rightButton">
    /// The selection comes from a right click.
    /// </param>
    /// <param name="fromFocus">
    /// The selection comes from moving the focus, which never toggles.
    /// </param>
    /// <remarks>
    /// The item toggles when <paramref name="toggleModifier" /> or <c>SelectionMode.Toggle</c> is set and
    /// <paramref name="fromFocus" /> is not.
    /// A range replaces the selection unless it toggles too.
    /// A toggle that selects an item makes it the only selected item when <c>SelectionMode.Multiple</c> is not set.
    /// </remarks>
    protected void UpdateSelection(int index, bool select = true, bool rangeModifier = false, bool toggleModifier = false,
        bool rightButton = false, bool fromFocus = false)
    {
        if (index < 0 || _entryView?.TryGetSourceEntry(index, out var entry) != true || entry is null)
        {
            return;
        }

        var toggle = toggleModifier || SelectionMode.HasAllFlags(SelectionMode.Toggle);
        if (!select)
        {
            _selection.Deselect(index);
        }
        else if (rightButton)
        {
            if (!_selection.ContainsEntry(entry.Id))
            {
                _selection.Select(index);
            }
        }
        else if (rangeModifier && SelectionMode.HasAllFlags(SelectionMode.Multiple) && _selection.AnchorIndex >= 0)
        {
            _selection.SelectRangeToEntry(entry.Id, toggle);
        }
        else if (toggle && !fromFocus)
        {
            if (_selection.ContainsEntry(entry.Id))
            {
                _selection.Deselect(index);
            }
            else
            {
                _selection.Select(index);
            }
        }
        else
        {
            _selection.SelectOnly(entry);
        }
    }

    private void ContainerSelectionChanged(RoutedEventArgs e)
    {
        if (e.Source is not ListViewItem row || !ReferenceEquals(row.Parent, this))
        {
            return;
        }

        e.Handled = true;
        if (row.EntryId is not { } id)
        {
            ApplyContainerSelection(row);
            return;
        }
        if (row.IsSelected == _selection.ContainsEntry(id) || !TryGetSourceIndexFromContainer(row, out var index))
        {
            return;
        }

        if (row.IsSelected)
        {
            _selection.Select(index);
        }
        else
        {
            _selection.Deselect(index);
        }

        // A disabled row or an AlwaysSelected fallback can reject the requested state without
        // changing the snapshot. Only reconcile the same occurrence after user handlers have run.
        if (row.EntryId == id)
        {
            ApplyContainerSelection(row);
        }
    }

    private void ApplyContainerSelection(ListViewItem row)
    {
        var selected = row.EntryId is { } id && _selection.ContainsEntry(id);
        if (row.IsSelected != selected)
        {
            row.SetCurrentValue(IsSelectedProperty, selected);
        }
    }

    private void UpdateContainerSelection()
    {
        if (Presenter?.Panel is { } panel)
        {
            foreach (var child in panel.Children)
            {
                if (child is ListViewItem row)
                {
                    ApplyContainerSelection(row);
                }
            }
        }
    }

    private void HandleSelectionChange(ListViewSelectionChange change)
    {
        var previous = change.OldState;
        var current = change.NewState;
        UpdateContainerSelection();
        UpdateSelectedValueFromItem();
        if (previous.SelectedIndex != current.SelectedIndex)
        {
            RaisePropertyChanged(SelectedIndexProperty, previous.SelectedIndex, current.SelectedIndex);
        }
        if (!previous.SelectedIndexes.SequenceEqual(current.SelectedIndexes))
        {
            RaisePropertyChanged(SelectedIndexesProperty, previous.SelectedIndexes, current.SelectedIndexes);
        }
        if (!ReferenceEquals(previous.SelectedItem, current.SelectedItem))
        {
            RaisePropertyChanged(SelectedItemProperty, previous.SelectedItem, current.SelectedItem);
        }
        if (!previous.SelectedItems.SequenceEqual(current.SelectedItems, ReferenceEqualityComparer.Instance))
        {
            RaisePropertyChanged(SelectedItemsProperty, previous.SelectedItems, current.SelectedItems);
        }
        if (change.HasBusinessSelectionChange)
        {
            RaiseEvent(new ListViewSelectionChangedEventArgs(SelectionChangedEvent, change.DeselectedIndexes,
                change.DeselectedItems, change.SelectedIndexes, change.SelectedItems));
        }
    }

    private void UpdateSelectedValueFromItem(bool refreshBinding = false)
    {
        refreshBinding |= _refreshSelectedValueOnCommit;
        _refreshSelectedValueOnCommit = false;
        var item = SelectedItem;
        object? value = item;
        if (item is not null && SelectedValueBinding is { } binding)
        {
            _selectedValueBindingEvaluator ??= BindingEvaluator<object?>.TryCreate(binding);
            _selectedValueBindingEvaluator.UpdateBinding(binding);
            if (refreshBinding || !ReferenceEquals(_selectedValueBindingEvaluator.DataContext, item))
            {
                // Equal records can occupy distinct source slots and produce different bound values.
                _selectedValueBindingEvaluator.ClearDataContext();
            }
            value = _selectedValueBindingEvaluator.Evaluate(item);
        }
        else if (_selectedValueBindingEvaluator is not null)
        {
            _selectedValueBindingEvaluator.Dispose();
            _selectedValueBindingEvaluator = null;
        }

        var old = _selectedValue;
        _selectedValue = value;
        if (SelectedValueBinding is null ? !ReferenceEquals(old, value) : !Equals(old, value))
        {
            RaisePropertyChanged(SelectedValueProperty, old, value);
        }
    }

    private void RequestInitialScroll()
    {
        if (_initialScroll is null && IsAutoScrollToSelectedItem && Presenter is not null &&
            _selection.AnchorIndex >= 0 && this.IsAttachedToVisualTree())
        {
            // The presenter needs its first layout. Resolve the anchor against the current projection
            // when that layout is available, since the page, source or selection may already have changed.
            _initialScroll = Dispatcher.InvokeAsync(ScrollToCurrentAnchor, DispatcherPriority.Loaded);
        }
    }

    private void ScrollToCurrentAnchor()
    {
        if (IsAutoScrollToSelectedItem && this.IsAttachedToVisualTree() &&
            TryGetViewIndexFromSourceIndex(_selection.AnchorIndex, out var index))
        {
            ScrollIntoView(index);
        }
        else
        {
            _initialScroll = null;
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_initialScroll?.Abort() == true)
        {
            _initialScroll = null;
        }
        _textSearchTerm = string.Empty;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnTextInput(TextInputEventArgs e)
    {
        base.OnTextInput(e);
        if (e.Handled || !IsTextSearchEnabled || !IsSelectable || string.IsNullOrEmpty(e.Text) ||
            !(ReferenceEquals(e.Source, this) || e.Source is ListViewItem row && ReferenceEquals(row.Parent, this)))
        {
            return;
        }

        var now = Stopwatch.GetTimestamp();
        _textSearchTerm = Stopwatch.GetElapsedTime(_lastTextInput, now) >= TimeSpan.FromSeconds(1)
            ? e.Text : _textSearchTerm + e.Text;
        _lastTextInput = now;
        e.Handled = true;
        var index = GetIndexFromTextSearch(_textSearchTerm);
        if (index >= 0)
        {
            SelectedIndex = index;
        }
    }

    private int GetIndexFromTextSearch(string term)
    {
        using var evaluator = BindingEvaluator<object?>.TryCreate(TextSearch.GetTextBinding(this) ?? DisplayMemberBinding);
        foreach (var index in EnumerateCurrentViewSourceIndexes())
        {
            if (!TryGetSourceItem(index, out var item) || item is not IListItemData { IsEnabled: true } data)
            {
                continue;
            }

            // Equal records may display different values. Evaluate each occurrence independently.
            evaluator?.ClearDataContext();
            var value = evaluator is null ? data.Content : evaluator.Evaluate(item);
            if (value?.ToString()?.StartsWith(term, StringComparison.CurrentCultureIgnoreCase) == true)
            {
                return index;
            }
        }
        return -1;
    }
}

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class for a group of checkable tags. It builds one tag for every entry of <see cref="Options" /> in the
/// <c>PART_CheckableTagItems</c> template part and keeps the checked values in <see cref="CheckedItem" /> or in
/// <see cref="CheckedItems" />, depending on <see cref="IsMultiple" />.
/// </summary>
/// <remarks>
/// The template supplies an <see cref="ItemsControl" /> named <c>PART_CheckableTagItems</c>.
/// The desktop group accepts an ordinary items control as well as its optimized default host. The group
/// reports <see cref="CheckedItems" /> in multiple mode and <see cref="CheckedItem" /> otherwise as its form
/// value, and clearing the form value sets that property to <see langword="null" />.
/// </remarks>
[TemplatePart("PART_CheckableTagItems", typeof(ItemsControl))]
public abstract class AbstractCheckableTagGroup : TemplatedControl,
                                                  IMotionAwareControl,
                                                  IFormItemAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Options" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable?> OptionsProperty =
        AvaloniaProperty.Register<AbstractCheckableTagGroup, IEnumerable?>(nameof(Options));

    /// <summary>
    /// Identifies the <see cref="IsMultiple" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMultipleProperty =
        AvaloniaProperty.Register<AbstractCheckableTagGroup, bool>(nameof(IsMultiple));

    /// <summary>
    /// Identifies the <see cref="CheckedItem" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> CheckedItemProperty =
        AvaloniaProperty.Register<AbstractCheckableTagGroup, object?>(
            nameof(CheckedItem),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="CheckedItems" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractCheckableTagGroup, IList?> CheckedItemsProperty =
        AvaloniaProperty.RegisterDirect<AbstractCheckableTagGroup, IList?>(
            nameof(CheckedItems),
            group => group.CheckedItems,
            (group, value) => group.CheckedItems = value,
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the read-only <see cref="EffectiveCheckedItems" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractCheckableTagGroup, IReadOnlyList<object>> EffectiveCheckedItemsProperty =
        AvaloniaProperty.RegisterDirect<AbstractCheckableTagGroup, IReadOnlyList<object>>(
            nameof(EffectiveCheckedItems), static group => group.EffectiveCheckedItems);

    /// <summary>
    /// Identifies the <see cref="DefaultCheckedItem" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> DefaultCheckedItemProperty =
        AvaloniaProperty.Register<AbstractCheckableTagGroup, object?>(nameof(DefaultCheckedItem));

    /// <summary>
    /// Identifies the <see cref="DefaultCheckedItems" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable?> DefaultCheckedItemsProperty =
        AvaloniaProperty.Register<AbstractCheckableTagGroup, IEnumerable?>(nameof(DefaultCheckedItems));

    /// <summary>
    /// Identifies the <see cref="ItemTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        ItemsControl.ItemTemplateProperty.AddOwner<AbstractCheckableTagGroup>();

    /// <summary>
    /// Identifies the <see cref="ItemSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<AbstractCheckableTagGroup, double>(nameof(ItemSpacing));

    /// <summary>
    /// Identifies the <see cref="LineSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> LineSpacingProperty =
        AvaloniaProperty.Register<AbstractCheckableTagGroup, double>(nameof(LineSpacing));

    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        StackPanel.OrientationProperty.AddOwner<AbstractCheckableTagGroup>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractCheckableTagGroup>();

    /// <summary>
    /// The entries shown as tags, set on the group. One tag is created for each entry. <see langword="null" />
    /// leaves the group without tags.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Thrown while the tags are rebuilt when an entry or its value is <see langword="null" />, or when a value occurs
    /// more than once.
    /// </exception>
    /// <remarks>
    /// An entry that implements <c>ICheckableTagOption</c> is identified by its <c>Value</c> and displays its
    /// <c>Content</c>; any other entry is used as both. Values are compared with <c>Equals</c>. The tags are rebuilt
    /// when the group is initialized or attached, when this property changes, and when a collection that implements
    /// <c>INotifyCollectionChanged</c> raises a change while the group is attached.
    /// </remarks>
    public IEnumerable? Options
    {
        get => GetValue(OptionsProperty);
        set => SetValue(OptionsProperty, value);
    }

    /// <summary>
    /// Selects whether more than one tag can be checked. When <see langword="true" />, any number of tags can be
    /// checked and their values are kept in <see cref="CheckedItems" />; when <see langword="false" />, the default,
    /// one tag can be checked and its value is kept in <see cref="CheckedItem" />.
    /// </summary>
    /// <remarks>
    /// A tag click updates only the property of the active mode. After the selection is initialized, a change of the
    /// mode converts the selection: to multiple mode the checked item becomes the only checked value; to single mode
    /// only the first checked value is kept. <see cref="CheckedChanged" /> is raised once for the difference.
    /// </remarks>
    public bool IsMultiple
    {
        get => GetValue(IsMultipleProperty);
        set => SetValue(IsMultipleProperty, value);
    }

    /// <summary>
    /// The value of the checked tag while <see cref="IsMultiple" /> is <see langword="false" />.
    /// <see langword="null" />, the default, means that no tag is checked.
    /// </summary>
    /// <remarks>
    /// A tag whose value equals this value is shown as checked; a value that matches no tag is kept, but shown and
    /// reported as <see langword="null" />. Clicking a tag sets its value and clicking the checked tag again sets
    /// <see langword="null" />; clearing the value leaves no tag checked. While <see cref="IsMultiple" /> is
    /// <see langword="true" /> the tags ignore this property and a tag click does not change it. Bindings default to
    /// <see cref="BindingMode.TwoWay" />, so a click also updates the bound source.
    /// </remarks>
    public object? CheckedItem
    {
        get => GetValue(CheckedItemProperty);
        set => SetValue(CheckedItemProperty, value);
    }

    /// <summary>
    /// An ordered, read-only snapshot of the values present in the current options and checked in
    /// the active mode. Unmatched requests stay in the input properties and can match later.
    /// </summary>
    public IReadOnlyList<object> EffectiveCheckedItems => _selection?.Values ?? ReadOnlyCollection<object>.Empty;

    private IList? _checkedItems;

    /// <summary>
    /// The values of the checked tags while <see cref="IsMultiple" /> is <see langword="true" />.
    /// <see langword="null" />, the default, or an empty list means that no tag is checked.
    /// </summary>
    /// <remarks>
    /// A tag whose value equals a value in the list is shown as checked; other entries are kept but not shown or
    /// reported. A tag click assigns a new list that holds the checked values with the clicked value added or
    /// removed, so the list object is replaced rather than changed. A list that implements
    /// <c>INotifyCollectionChanged</c> updates the tags and raises <see cref="CheckedChanged" /> for effective changes
    /// while the group is attached to a visual tree. While <see cref="IsMultiple" /> is <see langword="false" /> the
    /// tags ignore this property and a tag click does not change it. Bindings default to
    /// <see cref="BindingMode.TwoWay" />, so a click also updates the bound source.
    /// </remarks>
    public IList? CheckedItems
    {
        get => _checkedItems;
        set => SetCheckedItems(value);
    }

    /// <summary>
    /// The value assigned to <see cref="CheckedItem" /> when the selection is initialized in single mode, that is
    /// while <see cref="IsMultiple" /> is <see langword="false" /> and <see cref="CheckedItem" /> has not been set.
    /// </summary>
    /// <remarks>
    /// It is applied once, as soon as the group is initialized and has at least one tag, without replacing a
    /// binding on <see cref="CheckedItem" />. It is ignored in multiple mode, after <see cref="CheckedItem" /> has
    /// been set, and after the selection has been initialized.
    /// </remarks>
    public object? DefaultCheckedItem
    {
        get => GetValue(DefaultCheckedItemProperty);
        set => SetValue(DefaultCheckedItemProperty, value);
    }

    /// <summary>
    /// The values assigned to <see cref="CheckedItems" /> when the selection is initialized in multiple mode, that
    /// is while <see cref="IsMultiple" /> is <see langword="true" /> and <see cref="CheckedItems" /> has not been
    /// assigned.
    /// </summary>
    /// <remarks>
    /// A copy without <see langword="null" /> entries and duplicates is assigned once the group is initialized and
    /// has at least one tag; a binding on <see cref="CheckedItems" /> stays in place. Changing this property after
    /// that has no effect. It is ignored in single mode.
    /// </remarks>
    public IEnumerable? DefaultCheckedItems
    {
        get => GetValue(DefaultCheckedItemsProperty);
        set => SetValue(DefaultCheckedItemsProperty, value);
    }

    /// <summary>
    /// The template that presents each tag. It is set on the group and handed to the items control that hosts the
    /// tags.
    /// </summary>
    /// <remarks>
    /// When a template is set it is applied to the original entry of <see cref="Options" />; when it is
    /// <see langword="null" />, the tag shows the entry's content without a template. An item template declared
    /// inline in XAML infers its data type from <see cref="Options" />.
    /// </remarks>
    [InheritDataTypeFromItems(nameof(Options))]
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// The gap between two adjacent tags along the layout direction, in device-independent pixels. The theme hands
    /// the value to the panel that arranges the tags. <see cref="LineSpacing" /> sets the gap between the wrapped
    /// rows or columns.
    /// </summary>
    /// <remarks>
    /// When the value is not set or is cleared, the theme uses the tag group's <c>SpacingXS</c> token.
    /// </remarks>
    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// The gap between the rows the tags wrap onto, or between the columns when <see cref="Orientation" /> is
    /// vertical, in device-independent pixels. The theme hands the value to the panel that arranges the tags.
    /// </summary>
    /// <remarks>
    /// When the value is not set or is cleared, the theme uses the tag group's <c>SpacingXS</c> token.
    /// </remarks>
    public double LineSpacing
    {
        get => GetValue(LineSpacingProperty);
        set => SetValue(LineSpacingProperty, value);
    }

    /// <summary>
    /// The direction in which the tags are arranged before they wrap. <c>Horizontal</c>, the default, places them
    /// from left to right and wraps onto a new row; <c>Vertical</c> places them from top to bottom and wraps onto a
    /// new column. The theme hands the value to the panel that arranges the tags.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Enables the color transitions of the tag background and foreground when <see langword="true" />. The value
    /// is passed on to every tag.
    /// </summary>
    /// <remarks>
    /// When the value is not set or is cleared, the theme uses the tag group's <c>EnableMotion</c> token.
    /// </remarks>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="CheckedChanged" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<CheckableTagGroupCheckedChangedEventArgs> CheckedChangedEvent =
        RoutedEvent.Register<AbstractCheckableTagGroup, CheckableTagGroupCheckedChangedEventArgs>(
            nameof(CheckedChanged),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Raised after the checked values changed and the tags show the new state. The event bubbles up the visual
    /// tree and cannot be canceled.
    /// </summary>
    /// <remarks>
    /// It is raised when a tag is clicked, when <see cref="CheckedItem" /> or <see cref="CheckedItems" /> changes
    /// from code or a binding, when the <see cref="CheckedItems" /> collection changes, and when
    /// <see cref="IsMultiple" /> converts the selection, even if no value was added or removed. It is not raised
    /// while the selection is initialized from <see cref="DefaultCheckedItem" /> or
    /// <see cref="DefaultCheckedItems" />, nor when <see cref="Options" /> changes. The event data tells the mode and
    /// carries the full change in effective values, including every value discarded when switching to single
    /// mode. Afterwards <c>IFormItemAware.ValueChanged</c> is raised.
    /// </remarks>
    public event EventHandler<CheckableTagGroupCheckedChangedEventArgs>? CheckedChanged
    {
        add => AddHandler(CheckedChangedEvent, value);
        remove => RemoveHandler(CheckedChangedEvent, value);
    }

    #endregion

    private AvaloniaList<CheckableTagOptionItem> _optionItems = new();
    private Dictionary<object, CheckableTagOptionItem> _optionIndex = new();
    private ICheckableTagItemsHost? _itemsControl;
    private INotifyCollectionChanged? _optionsCollectionChangedSource;
    private INotifyCollectionChanged? _checkedItemsCollectionChangedSource;
    private EventHandler? _formValueChanged;
    private bool _hasExplicitCheckedItems;
    private SelectionSnapshot? _selection;

    // A missing snapshot means defaults are still pending. The mode belongs to the snapshot so conversion
    // can publish exactly once even when the destination property already contains the converted value.
    private sealed record SelectionSnapshot(bool IsMultiple, ReadOnlyCollection<object> Values);

    static AbstractCheckableTagGroup()
    {
        OrientationProperty.OverrideDefaultValue<AbstractCheckableTagGroup>(Orientation.Horizontal);
    }

    /// <summary>
    /// Applies the initial selection once options are available.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        // Avalonia publishes INotifyPropertyChanged after two-way target bindings have written to their source.
        // A CheckedChanged listener can then choose another value without the outer write replaying a stale value.
        ((INotifyPropertyChanged)this).PropertyChanged += HandleSelectionPropertyChanged;
        RefreshOptionsSelection();
    }

    /// <summary>
    /// Supplies the current options to the new items host and disconnects the previous template.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _itemsControl?.SetOptions(null);
        base.OnApplyTemplate(e);
        var host = e.NameScope.Find<ItemsControl>("PART_CheckableTagItems");
        _itemsControl = host is null ? null : CreateItemsHost(host);
        _itemsControl?.SetOptions(_optionItems);
    }

    internal virtual ICheckableTagItemsHost? CreateItemsHost(ItemsControl host) => host as ICheckableTagItemsHost;

    /// <summary>
    /// Observes the current collections and catches up with edits made while detached.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ConfigureOptionsCollectionChangedSource();
        ConfigureCheckedItemsCollectionChangedSource();
        RebuildOptionItems();
    }

    /// <summary>
    /// Releases both external collection subscriptions.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseOptionsCollectionChangedSource();
        ReleaseCheckedItemsCollectionChangedSource();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Observes replacement of either collection, including changes made before initialization.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TemplateProperty && _itemsControl is not null)
        {
            _itemsControl.SetOptions(null);
            _itemsControl = null;
        }
        else if (change.Property == OptionsProperty)
        {
            ConfigureOptionsCollectionChangedSource();
            RebuildOptionItems();
        }
        else if (change.Property == CheckedItemsProperty)
        {
            ConfigureCheckedItemsCollectionChangedSource();
        }
    }

    #region 实现 FormItem 接口

    event EventHandler IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value)
    {
        if (IsMultiple)
        {
            SetCurrentValue(CheckedItemsProperty, value as IList);
        }
        else
        {
            SetCurrentValue(CheckedItemProperty, value);
        }
    }

    object? IFormItemAware.GetFormValue()
    {
        return IsMultiple ? CheckedItems : CheckedItem;
    }

    void IFormItemAware.ClearFormValue()
    {
        if (IsMultiple)
        {
            SetCurrentValue(CheckedItemsProperty, null);
        }
        else
        {
            SetCurrentValue(CheckedItemProperty, null);
        }
    }

    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status)
    {
    }

    #endregion

    #region 内部协作 API

    internal void ChangeItemChecked(CheckableTagOptionItem item, bool isChecked)
    {
        if (_selection is not { } selection || item.IsChecked == isChecked || !this.IsAttachedToVisualTree())
        {
            return;
        }
        if (!IsMultiple)
        {
            SetCurrentValue(CheckedItemProperty, isChecked ? item.Value : null);
            return;
        }

        var values = new AvaloniaList<object?>(selection.Values);
        if (isChecked)
        {
            values.Add(item.Value);
        }
        else
        {
            values.Remove(item.Value);
        }
        SetCurrentValue(CheckedItemsProperty, values);
    }

    #endregion

    private void SetCheckedItems(IList? value)
    {
        // Explicit null also wins over a pending default.
        _hasExplicitCheckedItems = true;
        SetAndRaise(CheckedItemsProperty, ref _checkedItems, value);
    }

    private void HandleSelectionPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(IsMultiple))
        {
            ConvertSelection();
        }
        else if (args.PropertyName == (IsMultiple ? nameof(CheckedItems) : nameof(CheckedItem)))
        {
            CommitSelection();
        }
    }

    private void ConvertSelection()
    {
        if (_selection is not { } previous)
        {
            return;
        }

        if (IsMultiple)
        {
            SetCurrentValue(CheckedItemsProperty, new AvaloniaList<object?>(previous.Values));
        }
        else
        {
            SetCurrentValue(CheckedItemProperty, previous.Values.FirstOrDefault());
        }
        // An equal value does not raise a property notification, but the mode still changed.
        if (ReferenceEquals(_selection, previous))
        {
            CommitSelection();
        }
    }

    private void RefreshOptionsSelection()
    {
        if (!IsInitialized)
        {
            return;
        }
        if (_selection is null)
        {
            if (_optionItems.Count == 0)
            {
                return;
            }
            if (IsMultiple)
            {
                if (!_hasExplicitCheckedItems && DefaultCheckedItems is { } values)
                {
                    SetCurrentValue(CheckedItemsProperty, CopyDistinctValues(values));
                }
            }
            else if (!IsSet(CheckedItemProperty) && DefaultCheckedItem is not null)
            {
                SetCurrentValue(CheckedItemProperty, DefaultCheckedItem);
            }
        }

        // Options can disappear temporarily. Refresh the projection without rewriting the caller's values.
        ProjectSelection(ReadSelection());
    }

    private SelectionSnapshot ReadSelection()
    {
        var values = new List<object>();
        if (IsMultiple)
        {
            if (CheckedItems is not null)
            {
                var seen = new HashSet<object>();
                foreach (var value in CheckedItems)
                {
                    if (value is not null && _optionIndex.TryGetValue(value, out var item) && seen.Add(item.Value))
                    {
                        values.Add(item.Value);
                    }
                }
            }
        }
        else if (CheckedItem is not null && _optionIndex.TryGetValue(CheckedItem, out var item))
        {
            values.Add(item.Value);
        }
        return new SelectionSnapshot(IsMultiple, values.AsReadOnly());
    }

    private void ProjectSelection(SelectionSnapshot selection)
    {
        var oldValues = EffectiveCheckedItems;
        if (_selection is { } previous)
        {
            foreach (var value in previous.Values)
            {
                if (_optionIndex.TryGetValue(value!, out var item))
                {
                    item.IsChecked = false;
                }
            }
        }
        _selection = selection;
        foreach (var value in selection.Values)
        {
            _optionIndex[value!].IsChecked = true;
        }
        _itemsControl?.ApplyCheckedStates();
        if (ReferenceEquals(_selection, selection) && !oldValues.SequenceEqual(selection.Values))
        {
            RaisePropertyChanged(EffectiveCheckedItemsProperty, oldValues, selection.Values);
        }
    }

    private void CommitSelection()
    {
        if (_selection is not { } previous)
        {
            return;
        }
        var current = ReadSelection();
        if (previous.IsMultiple == current.IsMultiple && previous.Values.SequenceEqual(current.Values))
        {
            return;
        }
        ProjectSelection(current);
        RaiseEvent(new CheckableTagGroupCheckedChangedEventArgs(
            CheckedChangedEvent,
            current.IsMultiple,
            current.IsMultiple != previous.IsMultiple,
            previous.Values,
            current.Values));
        _formValueChanged?.Invoke(this, EventArgs.Empty);
    }

    private static CheckableTagOptionItem CreateOption(object? source)
    {
        var option = source as ICheckableTagOption;
        var value = option is null ? source : option.Value;
        if (source is null || value is null)
        {
            throw new ArgumentException("CheckableTagGroup option values cannot be null.", nameof(Options));
        }
        return new CheckableTagOptionItem(source, value, option is null ? source : option.Content);
    }

    private static ArgumentException DuplicateOption(object value)
    {
        return new ArgumentException($"CheckableTagGroup option values must be unique. Duplicate value: {value}.",
            nameof(Options));
    }

    private void RebuildOptionItems()
    {
        var items = new AvaloniaList<CheckableTagOptionItem>();
        var index = new Dictionary<object, CheckableTagOptionItem>();
        if (Options is not null)
        {
            foreach (var source in Options)
            {
                var item = CreateOption(source);
                if (!index.TryAdd(item.Value, item))
                {
                    throw DuplicateOption(item.Value);
                }
                items.Add(item);
            }
        }
        _optionItems = items;
        _optionIndex = index;
        _itemsControl?.SetOptions(items);
        RefreshOptionsSelection();
    }

    private void ApplyOptionsChange(NotifyCollectionChangedEventArgs change)
    {
        var oldIndex = change.OldStartingIndex;
        var newIndex = change.NewStartingIndex;
        // Notifications follow the mutation. Undoing a rejected duplicate can report the same index and
        // value as the original item, so only apply a delta when the projected count also matches the source.
        var expectedCount = _optionItems.Count + (change.NewItems?.Count ?? 0) - (change.OldItems?.Count ?? 0);
        if (Options is not ICollection source || source.Count != expectedCount ||
            (change.OldItems is { Count: 1 } old &&
             (oldIndex < 0 || oldIndex >= _optionItems.Count || !Equals(_optionItems[oldIndex].Source, old[0]))))
        {
            RebuildOptionItems();
            return;
        }

        switch (change.Action)
        {
            case NotifyCollectionChangedAction.Add when change.NewItems?.Count == 1 &&
                                                         newIndex >= 0 && newIndex <= _optionItems.Count:
            {
                var item = CreateOption(change.NewItems[0]);
                if (!_optionIndex.TryAdd(item.Value, item))
                {
                    throw DuplicateOption(item.Value);
                }
                _optionItems.Insert(newIndex, item);
                break;
            }
            case NotifyCollectionChangedAction.Remove when change.OldItems?.Count == 1 && oldIndex >= 0:
                _optionIndex.Remove(_optionItems[oldIndex].Value);
                _optionItems.RemoveAt(oldIndex);
                break;
            case NotifyCollectionChangedAction.Replace when change.NewItems?.Count == 1 &&
                                                            change.OldItems?.Count == 1 && oldIndex >= 0 && oldIndex == newIndex:
            {
                var item = CreateOption(change.NewItems[0]);
                var previous = _optionItems[oldIndex];
                if (!Equals(item.Value, previous.Value) && _optionIndex.ContainsKey(item.Value))
                {
                    throw DuplicateOption(item.Value);
                }
                _optionIndex.Remove(previous.Value);
                _optionIndex.Add(item.Value, item);
                _optionItems[oldIndex] = item;
                break;
            }
            case NotifyCollectionChangedAction.Move when change.OldItems?.Count == 1 && oldIndex >= 0 && newIndex >= 0:
                _optionItems.Move(oldIndex, newIndex);
                return;
            default:
                RebuildOptionItems();
                return;
        }
        RefreshOptionsSelection();
    }

    private void ConfigureOptionsCollectionChangedSource()
    {
        if (!this.IsAttachedToVisualTree())
        {
            ReleaseOptionsCollectionChangedSource();
            return;
        }
        if (ReferenceEquals(_optionsCollectionChangedSource, Options))
        {
            return;
        }

        ReleaseOptionsCollectionChangedSource();
        _optionsCollectionChangedSource = Options as INotifyCollectionChanged;
        if (_optionsCollectionChangedSource != null)
        {
            _optionsCollectionChangedSource.CollectionChanged += HandleOptionsCollectionChanged;
        }
    }

    private void ReleaseOptionsCollectionChangedSource()
    {
        if (_optionsCollectionChangedSource != null)
        {
            _optionsCollectionChangedSource.CollectionChanged -= HandleOptionsCollectionChanged;
            _optionsCollectionChangedSource = null;
        }
    }

    private void HandleOptionsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (ReferenceEquals(sender, _optionsCollectionChangedSource))
        {
            ApplyOptionsChange(args);
        }
    }

    private void ConfigureCheckedItemsCollectionChangedSource()
    {
        if (!this.IsAttachedToVisualTree())
        {
            ReleaseCheckedItemsCollectionChangedSource();
            return;
        }
        if (ReferenceEquals(_checkedItemsCollectionChangedSource, CheckedItems))
        {
            return;
        }

        ReleaseCheckedItemsCollectionChangedSource();
        _checkedItemsCollectionChangedSource = CheckedItems as INotifyCollectionChanged;
        if (_checkedItemsCollectionChangedSource != null)
        {
            _checkedItemsCollectionChangedSource.CollectionChanged += HandleCheckedItemsCollectionChanged;
        }
    }

    private void ReleaseCheckedItemsCollectionChangedSource()
    {
        if (_checkedItemsCollectionChangedSource != null)
        {
            _checkedItemsCollectionChangedSource.CollectionChanged -= HandleCheckedItemsCollectionChanged;
            _checkedItemsCollectionChangedSource = null;
        }
    }

    private void HandleCheckedItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (!ReferenceEquals(sender, _checkedItemsCollectionChangedSource))
        {
            return;
        }

        if (IsMultiple)
        {
            CommitSelection();
        }
    }

    private static AvaloniaList<object?> CopyDistinctValues(IEnumerable source)
    {
        var values = new AvaloniaList<object?>();
        var seenValues = new HashSet<object>();
        foreach (var value in source)
        {
            if (value != null && seenValues.Add(value))
            {
                values.Add(value);
            }
        }
        return values;
    }
}

using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of the radio button group. It shows one radio button per item and keeps at most one of them
/// checked by matching the radio buttons with <see cref="CheckedItem" />.
/// </summary>
/// <remarks>
/// A derived class supplies the radio button containers through <c>CreateContainerForItemOverride</c>.
/// <see cref="PrepareContainerForItemOverride" /> throws an <see cref="ArgumentOutOfRangeException" /> for any
/// other container type.
/// </remarks>
public abstract class AbstractRadioButtonGroup : ItemsControl,
                                                 IMotionAwareControl,
                                                 IFormItemAware
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="CheckedItem" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> CheckedItemProperty = 
        AvaloniaProperty.Register<AbstractRadioButtonGroup, object?>(
            nameof(CheckedItem),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);
    
    /// <summary>
    /// Identifies the read-only <see cref="EffectiveCheckedItem" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractRadioButtonGroup, object?> EffectiveCheckedItemProperty =
        AvaloniaProperty.RegisterDirect<AbstractRadioButtonGroup, object?>(
            nameof(EffectiveCheckedItem), group => group.EffectiveCheckedItem);

    /// <summary>
    /// Identifies the <see cref="ItemSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ItemSpacingProperty = 
        AvaloniaProperty.Register<AbstractRadioButtonGroup, double>(nameof(ItemSpacing));
    
    /// <summary>
    /// Identifies the <see cref="LineSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> LineSpacingProperty = 
        AvaloniaProperty.Register<AbstractRadioButtonGroup, double>(nameof(LineSpacing));
    
    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty = 
        StackPanel.OrientationProperty.AddOwner<AbstractRadioButtonGroup>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractRadioButtonGroup>();
    
    /// <summary>
    /// Gets or sets the selected data item or, for a radio button supplied as an item, the button itself.
    /// The default is <see langword="null" />, which clears the selection.
    /// </summary>
    /// <remarks>
    /// The property binds two-way by default and is kept in step with the radio buttons: a radio button that becomes
    /// checked is written here with <c>SetCurrentValue</c>, so a binding on the property stays in place, and a change
    /// here checks the matching radio button. Only an unset property accepts an initially checked item.
    /// Removing the selected item clears the selection. A value supplied before its item arrives is retained.
    /// </remarks>
    public object? CheckedItem
    {
        get => GetValue(CheckedItemProperty);
        set => SetValue(CheckedItemProperty, value);
    }
    
    /// <summary>
    /// The actual item at the checked position, or <see langword="null" /> while no item matches.
    /// A radio button supplied as an item is returned as is. Equal items at distinct positions can
    /// have different identities, even when the value of <see cref="CheckedItem" /> stays the same.
    /// </summary>
    public object? EffectiveCheckedItem => _effectiveCheckedItem;

    /// <summary>
    /// Gets or sets the gap between radio buttons on the same line, in device-independent pixels.
    /// </summary>
    /// <remarks>
    /// The theme reads this value in its wrap panel, so it takes effect only while that <c>ItemsPanel</c> is used.
    /// The theme sets it from the group's <c>SpacingXS</c> token; <c>0</c> places the radio buttons edge to edge.
    /// </remarks>
    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the gap between lines of radio buttons, in device-independent pixels, when the items wrap.
    /// </summary>
    /// <remarks>
    /// The theme reads this value in its wrap panel, so it takes effect only while that <c>ItemsPanel</c> is used.
    /// The theme sets it from the group's <c>SpacingXS</c> token; <c>0</c> places the lines edge to edge.
    /// </remarks>
    public double LineSpacing
    {
        get => GetValue(LineSpacingProperty);
        set => SetValue(LineSpacingProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the direction in which the radio buttons are laid out; the default is horizontal.
    /// The items wrap when the group runs out of space in that direction.
    /// </summary>
    /// <remarks>
    /// The theme reads this value in its wrap panel, so it takes effect only while that <c>ItemsPanel</c> is used.
    /// </remarks>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Gets or sets the default motion setting for radio buttons in this group. A local setting on a button
    /// takes precedence. The theme supplies the default from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    
    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when <see cref="EffectiveCheckedItem" /> changes, after synchronizing realized buttons
    /// and synchronous two-way bindings. A handler can select another item. Its notification follows
    /// the current notification for every subscriber.
    /// </summary>
    public event EventHandler<RadioButtonGroupCheckedChangedEventArgs>? CheckedChanged;

    #endregion
    
    // Track the realized position separately so a removal can still uncheck the old container after
    // the item has left ItemsView. A value supplied before its item arrives has no position yet.
    private int _checkedIndex = -1;
    private object? _effectiveCheckedItem;
    private bool _choiceInitialized;
    private bool _replacingSource;
    private bool _clearingContainer;
    private bool _publishing;
    private Queue<SelectionChange>? _pendingChanges;

    private readonly record struct SelectionChange(object? Previous, object? Current, bool FormValueChanged);

    private EventHandler? _formValueChanged;

    static AbstractRadioButtonGroup()
    {
        OrientationProperty.OverrideDefaultValue<AbstractRadioButtonGroup>(Orientation.Horizontal);
        AbstractRadioButton.IsCheckedChangedEvent.AddClassHandler<AbstractRadioButtonGroup>(
            static (group, args) => group.HandleRadioButtonCheckedChanged(args), handledEventsToo: true);
    }

    /// <summary>
    /// Tracks changes to the group's own items view, including replacements of its source.
    /// </summary>
    protected AbstractRadioButtonGroup()
    {
        ItemsView.CollectionChanged += HandleItemsChanged;
        // This notification follows the target's synchronous binding write. Explicit and delayed
        // bindings keep their own update policy.
        ((INotifyPropertyChanged)this).PropertyChanged += HandleSelectionPropertyChanged;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ItemsSourceProperty)
        {
            var hadSelection = _checkedIndex >= 0;
            _replacingSource = true;
            try
            {
                // The old containers still belong to the previous source. Match from the beginning
                // of the new view without publishing the intermediate empty state.
                SetCheckedIndex(-1);
                base.OnPropertyChanged(change);
            }
            finally
            {
                _replacingSource = false;
            }

            if (hadSelection && _checkedIndex < 0)
            {
                SetCurrentValue(CheckedItemProperty, null);
            }
            else
            {
                CommitSelection(false);
            }
            return;
        }

        base.OnPropertyChanged(change);
        if (change.Property == CheckedItemProperty)
        {
            _choiceInitialized = true;
            SetCheckedIndex(FindCheckedIndex(change.NewValue));
        }
    }

    /// <summary>
    /// Decides whether an item needs a radio button container. An item that is an
    /// <see cref="AbstractRadioButton" /> is used as its own container; every other item gets one.
    /// </summary>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<AbstractRadioButton>(item, out recycleKey);
    }
    
    /// <summary>
    /// Applies option content when the caller has supplied no item template or display binding.
    /// An explicit template receives the original item.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The container is not an <see cref="AbstractRadioButton" />.
    /// </exception>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        if (container is not AbstractRadioButton radioButton)
        {
            throw new ArgumentOutOfRangeException(nameof(container), "Expected a radio button container.");
        }

        base.PrepareContainerForItemOverride(container, item, index);
        if (item is null)
        {
            // An empty slot must not activate Avalonia's radio group and uncheck the current item.
            radioButton.SetCurrentValue(IsEnabledProperty, false);
        }
        else if (item is IRadioButtonOption option && !ReferenceEquals(item, container))
        {
            if (ItemTemplate is null && DisplayMemberBinding is null)
            {
                radioButton.SetCurrentValue(AbstractRadioButton.ContentProperty, option.Content);
            }
            radioButton.SetCurrentValue(IsEnabledProperty, option.IsEnabled);
        }
        PrepareRadioButton(radioButton, item, index);
    }

    /// <inheritdoc />
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        var radioButton = (AbstractRadioButton)container;
        _choiceInitialized = _choiceInitialized || IsSet(CheckedItemProperty);
        if (!_choiceInitialized && item is not null &&
            (radioButton.IsChecked == true || item is IRadioButtonOption { IsChecked: true }))
        {
            // Preserve the exact position when several options compare equal.
            _checkedIndex = index;
            SetCurrentValue(CheckedItemProperty, item);
            SetChecked(radioButton, index == _checkedIndex);
        }
        else
        {
            SetChecked(radioButton, index == _checkedIndex);
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        _clearingContainer = true;
        try
        {
            container.PropertyChanged -= HandleButtonStateApplied;
            base.ClearContainerForItemOverride(container);
            container.ClearValue(AbstractRadioButton.IsCheckedProperty);
            container.ClearValue(IsEnabledProperty);
            container.ClearValue(DataContextProperty);
        }
        finally
        {
            _clearingContainer = false;
        }
    }

    /// <summary>
    /// Called at the end of <see cref="PrepareContainerForItemOverride" /> for every radio button container.
    /// The default implementation does nothing; override it to apply per-item state to the radio button.
    /// </summary>
    /// <param name="radioButton">
    /// The container that is being prepared.
    /// </param>
    /// <param name="item">
    /// The item that the container presents.
    /// </param>
    /// <param name="index">
    /// The index of the item.
    /// </param>
    protected virtual void PrepareRadioButton(AbstractRadioButton radioButton, object? item, int index)
    {
    }
    
    #region 实现 FormItem 接口
    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue(value);

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    /// <summary>
    /// Called when the <c>FormItem</c> that hosts the group sets or resets its value.
    /// The default implementation assigns <paramref name="value" /> to <see cref="CheckedItem" /> while keeping an
    /// existing binding on it.
    /// </summary>
    /// <param name="value">
    /// The data item or radio button to check.
    /// </param>
    protected virtual void NotifySetFormValue(object? value)
    {
        _choiceInitialized = true;
        SetCurrentValue(CheckedItemProperty, value);
    }

    /// <summary>
    /// Called when the <c>FormItem</c> that hosts the group reads its value.
    /// </summary>
    /// <returns>
    /// The value of <see cref="CheckedItem" />.
    /// </returns>
    protected virtual object? NotifyGetFormValue()
    {
        return CheckedItem;
    }

    /// <summary>
    /// Called when the <c>FormItem</c> that hosts the group resets and has no initial value.
    /// The default implementation sets <see cref="CheckedItem" /> to <see langword="null" /> while keeping an
    /// existing binding on it.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        _choiceInitialized = true;
        SetCurrentValue(CheckedItemProperty, null);
    }
    
    /// <summary>
    /// Called when the validation status of the <c>FormItem</c> that hosts the group changes, for example after a
    /// validation run. The default implementation does nothing.
    /// </summary>
    /// <param name="status">
    /// The status that the form item now shows.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
    }
    #endregion

    private int FindCheckedIndex(object? item)
    {
        if (item is null)
        {
            return -1;
        }

        // Equal values can occur at several positions. Keep the actual button selected by the user.
        if (_checkedIndex >= 0 && _checkedIndex < ItemsView.Count && Equals(ItemsView[_checkedIndex], item))
        {
            return _checkedIndex;
        }
        return ItemsView.IndexOf(item);
    }

    private void HandleItemsChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (CheckedItem is not { } item)
        {
            return;
        }

        // The presenter still has its old containers. Shift only the position, and let each new
        // container read the resulting state when it is prepared.
        // Replacing ItemsSource reports a remove and an add against the same new view. Neither
        // delta can be applied to an index already resolved in that view.
        if (_replacingSource || _checkedIndex < 0)
        {
            _checkedIndex = ItemsView.IndexOf(item);
        }
        else
        {
            var index = GetNewIndex(args);
            if (index < 0 || index >= ItemsView.Count || !Equals(ItemsView[index], item))
            {
                SetCurrentValue(CheckedItemProperty, null);
                return;
            }
            _checkedIndex = index;
        }

        if (!_replacingSource)
        {
            CommitSelection(false);
        }
    }

    private int GetNewIndex(NotifyCollectionChangedEventArgs args)
    {
        if (args.Action == NotifyCollectionChangedAction.Reset ||
            (args.OldItems != null && args.OldStartingIndex < 0) ||
            (args.NewItems != null && args.NewStartingIndex < 0))
        {
            return ItemsView.IndexOf(CheckedItem);
        }

        var index = _checkedIndex;
        if (args.OldItems is { } removed && args.OldStartingIndex <= index)
        {
            var offset = index - args.OldStartingIndex;
            if (offset < removed.Count)
            {
                return args.Action == NotifyCollectionChangedAction.Remove ? -1 : args.NewStartingIndex + offset;
            }
            index -= removed.Count;
        }
        if (args.NewItems is { } added && args.NewStartingIndex <= index)
        {
            index += added.Count;
        }
        return index;
    }

    private void HandleRadioButtonCheckedChanged(RoutedEventArgs args)
    {
        if (_clearingContainer || args.Source is not AbstractRadioButton radioButton || radioButton.Parent != this)
        {
            return;
        }

        var current = _checkedIndex >= 0 ? ContainerFromIndex(_checkedIndex) : null;
        if (radioButton.IsChecked != true)
        {
            if (radioButton == current)
            {
                SetCurrentValue(CheckedItemProperty, null);
            }
            return;
        }

        if (radioButton != current)
        {
            var index = IndexFromContainer(radioButton);
            if (index < 0 || index >= ItemsView.Count)
            {
                return;
            }
            if (ItemsView[index] is null)
            {
                SetChecked(radioButton, false);
                return;
            }

            // IsCheckedChanged bubbles before Avalonia has finished unchecking the other buttons.
            // Track this position first, then commit at the end of the same property change.
            SetCheckedIndex(index);
            radioButton.PropertyChanged += HandleButtonStateApplied;
        }
        args.Handled = true;
    }

    private void HandleButtonStateApplied(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property != AbstractRadioButton.IsCheckedProperty || sender is not AbstractRadioButton button)
        {
            return;
        }

        button.PropertyChanged -= HandleButtonStateApplied;
        if (button.IsChecked != true || _checkedIndex < 0 || _checkedIndex >= ItemsView.Count ||
            ContainerFromIndex(_checkedIndex) != button)
        {
            return;
        }

        var item = ItemsView[_checkedIndex];
        if (Equals(CheckedItem, item))
        {
            CommitSelection(false);
        }
        else
        {
            SetCurrentValue(CheckedItemProperty, item);
        }
    }

    private void HandleSelectionPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(CheckedItem))
        {
            CommitSelection(true);
        }
    }

    private void CommitSelection(bool formValueChanged)
    {
        var current = _checkedIndex >= 0 && _checkedIndex < ItemsView.Count ? ItemsView[_checkedIndex] : null;
        var previous = _effectiveCheckedItem;
        // Reading a value-type list may box the same value afresh each time.
        if (previous is ValueType && Equals(previous, current))
        {
            current = previous;
        }
        if (ReferenceEquals(previous, current) && !formValueChanged)
        {
            return;
        }

        var change = new SelectionChange(previous, current, formValueChanged);
        var nested = _publishing;
        if (nested)
        {
            (_pendingChanges ??= new()).Enqueue(change);
        }
        _publishing = true;
        try
        {
            if (!ReferenceEquals(previous, current))
            {
                _effectiveCheckedItem = current;
                RaisePropertyChanged(EffectiveCheckedItemProperty, previous, current);
            }
            if (!nested)
            {
                do
                {
                    if (!ReferenceEquals(change.Previous, change.Current))
                    {
                        CheckedChanged?.Invoke(this,
                            new RadioButtonGroupCheckedChangedEventArgs(change.Previous, change.Current));
                    }
                    if (change.FormValueChanged)
                    {
                        _formValueChanged?.Invoke(this, EventArgs.Empty);
                    }
                } while (_pendingChanges?.TryDequeue(out change) == true);
            }
        }
        finally
        {
            if (!nested)
            {
                _publishing = false;
                _pendingChanges?.Clear();
            }
        }
    }

    private void SetCheckedIndex(int index)
    {
        if (index == _checkedIndex)
        {
            return;
        }

        var previous = _checkedIndex;
        _checkedIndex = index;
        if (previous >= 0 && ContainerFromIndex(previous) is AbstractRadioButton oldButton)
        {
            SetChecked(oldButton, false);
        }
        if (index >= 0 && index == _checkedIndex && ContainerFromIndex(index) is AbstractRadioButton newButton)
        {
            SetChecked(newButton, true);
        }
    }

    private static void SetChecked(AbstractRadioButton radioButton, bool value)
    {
        if (radioButton.IsChecked != value)
        {
            radioButton.SetCurrentValue(AbstractRadioButton.IsCheckedProperty, value);
        }
    }
}

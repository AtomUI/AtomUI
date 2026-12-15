using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Presents items as check boxes and reports their selection through <see cref="CheckedItems" />.
/// A child check box serves as its own container. For a data item, the group uses the item template
/// or displays the content of an <see cref="ICheckBoxOption" /> by default.
/// </summary>
public abstract class AbstractCheckBoxGroup : ItemsControl, IMotionAwareControl, IFormItemAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ItemSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<AbstractCheckBoxGroup, double>(nameof(ItemSpacing));

    /// <summary>
    /// Identifies the <see cref="LineSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> LineSpacingProperty =
        AvaloniaProperty.Register<AbstractCheckBoxGroup, double>(nameof(LineSpacing));

    /// <summary>
    /// Identifies the <see cref="AbstractCheckBoxGroup.Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        StackPanel.OrientationProperty.AddOwner<AbstractCheckBoxGroup>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractCheckBoxGroup>();

    /// <summary>
    /// Identifies the <see cref="CheckedItems" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractCheckBoxGroup, IList?> CheckedItemsProperty =
        AvaloniaProperty.RegisterDirect<AbstractCheckBoxGroup, IList?>(
            nameof(CheckedItems),
            o => o.CheckedItems,
            (o, v) => o.CheckedItems = v,
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Gap between adjacent check boxes on the same line, in the direction chosen by
    /// <see cref="AbstractCheckBoxGroup.Orientation" />. When the value is not set, the theme supplies it from the
    /// <c>SpacingXS</c> token.
    /// </summary>
    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// Gap between the lines that arise when a line of check boxes has no more space and wraps. When the value is
    /// not set, the theme supplies it from the <c>SpacingXS</c> token.
    /// </summary>
    public double LineSpacing
    {
        get => GetValue(LineSpacingProperty);
        set => SetValue(LineSpacingProperty, value);
    }

    /// <summary>
    /// Direction in which the check boxes are laid out: <c>Horizontal</c> (the default) lays them out in rows,
    /// <c>Vertical</c> in columns.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> lets the check boxes animate their state changes. The value is passed to every check
    /// box of the group. When the value is not set, the theme supplies it from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    private IList? _checkedItems;

    /// <summary>
    /// The selected items. Binds two-way by default. Until a value is supplied, checked options and
    /// checked child controls provide the initial selection. Assigning null or an empty list clears it.
    /// Equal items share a check state. Only true counts as checked.
    /// </summary>
    /// <remarks>
    /// Changes to an observable list are tracked while attached and reconciled on reattachment.
    /// A user toggle publishes a new list without mutating the supplied collection.
    /// </remarks>
    public IList? CheckedItems
    {
        get => _checkedItems;
        set => SetCheckedItems(value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="CheckedChanged" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<CheckBoxGroupCheckedChangedEventArgs> CheckedChangedEvent =
        RoutedEvent.Register<AbstractCheckBoxGroup, CheckBoxGroupCheckedChangedEventArgs>(
            nameof(CheckedChanged),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Raised after the set of checked items changed, whether by assigning <see cref="CheckedItems" />, by a change
    /// of the assigned collection or by the user toggling a check box. It is raised only when items were added or
    /// removed, after <see cref="CheckedItems" /> holds the new set.
    /// </summary>
    public event EventHandler<CheckBoxGroupCheckedChangedEventArgs>? CheckedChanged
    {
        add => AddHandler(CheckedChangedEvent, value);
        remove => RemoveHandler(CheckedChangedEvent, value);
    }
    #endregion

    #region 内部协作 API

    // Logical children may change before the first presenter exists. An explicit check box is
    // its own item, whereas generated containers must still belong to the current presenter.
    internal void HandleCheckBoxChanged(AbstractCheckBox box)
    {
        var item = ItemFromContainer(box) ?? (ItemsView.Contains(box) ? box : null);
        if (item is null || _selection.Contains(item) == (box.IsChecked == true))
        {
            return;
        }

        var next = new AvaloniaList<object>(_selection);
        if (box.IsChecked == true)
        {
            next.Add(item);
        }
        else
        {
            next.Remove(item);
        }
        SetCurrentValue(CheckedItemsProperty, next);
    }

    #endregion

    private EventHandler? _formValueChanged;
    private INotifyCollectionChanged? _observedItems;
    private HashSet<object> _selection = new();
    private bool _usesItemDefaults = true;

    static AbstractCheckBoxGroup()
    {
        OrientationProperty.OverrideDefaultValue<AbstractCheckBoxGroup>(Orientation.Horizontal);
    }

    /// <summary>
    /// Tracks the group's items independently of the lifetime of its presenter.
    /// </summary>
    protected AbstractCheckBoxGroup()
    {
        ItemsView.CollectionChanged += HandleItemsChanged;
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<AbstractCheckBox>(item, out recycleKey);
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        var box = (AbstractCheckBox)container;
        if (item is ICheckBoxOption option && !ReferenceEquals(item, box))
        {
            if (ItemTemplate is null && DisplayMemberBinding is null)
            {
                box.SetCurrentValue(ContentControl.ContentProperty, option.Content);
            }
            if (!option.IsEnabled)
            {
                box.SetCurrentValue(IsEnabledProperty, false);
            }
        }
        SetChecked(box, item is not null && _selection.Contains(item));
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        base.ClearContainerForItemOverride(container);
        container.ClearValue(AbstractCheckBox.IsCheckedProperty);
        container.ClearValue(IsEnabledProperty);
        container.ClearValue(DataContextProperty);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Observe(CheckedItems as INotifyCollectionChanged);
        if (_observedItems is not null)
        {
            CommitSelection();
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Observe(null);
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CheckedItemsProperty)
        {
            Observe(this.IsAttachedToVisualTree() ? CheckedItems as INotifyCollectionChanged : null);
            CommitSelection();
        }
        else if (change.Property == IsMotionEnabledProperty)
        {
            foreach (var child in LogicalChildren)
            {
                if (child is AbstractCheckBox box)
                {
                    box.UpdateGroupMotion();
                }
            }
        }
    }

    #region 实现 FormItem 接口
    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue((IList?)value);

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    /// <summary>
    /// Applies the form selection while preserving the binding.
    /// </summary>
    protected virtual void NotifySetFormValue(IList? value)
    {
        SetCurrentValue(CheckedItemsProperty, value);
    }

    /// <summary>
    /// Returns the selection even when the group has no realized containers.
    /// </summary>
    protected virtual IList? NotifyGetFormValue()
    {
        return CheckedItems;
    }

    /// <summary>
    /// Clears the selection without reapplying item defaults.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        SetCurrentValue(CheckedItemsProperty, null);
    }

    /// <summary>
    /// Called when the form system reports a new validation status. The default ignores the status.
    /// </summary>
    /// <param name="status">
    /// The validation status reported by the form system.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
    }

    #endregion

    private void HandleItemsChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (args.Action == NotifyCollectionChangedAction.Move)
        {
            return;
        }

        // During a source replacement ItemsView already exposes the new source at the removal notification.
        // Retain values that still exist, including those with another equal occurrence.
        AvaloniaList<object>? next = null;
        if (args.Action != NotifyCollectionChangedAction.Add && _selection.Count > 0)
        {
            var available = new HashSet<object>();
            foreach (var item in ItemsView)
            {
                if (item is not null)
                {
                    available.Add(item);
                }
            }
            if (!_selection.IsSubsetOf(available))
            {
                next = new AvaloniaList<object>(_selection.Where(available.Contains));
            }
        }

        if (_usesItemDefaults && args.NewItems is { } added)
        {
            foreach (var item in added)
            {
                if (item is AbstractCheckBox { IsChecked: true } or ICheckBoxOption { IsChecked: true } &&
                    !_selection.Contains(item))
                {
                    next ??= new AvaloniaList<object>(_selection);
                    next.Add(item);
                }
            }
        }

        if (next is not null)
        {
            SetAndRaise(CheckedItemsProperty, ref _checkedItems, next);
        }
    }

    private void SetCheckedItems(IList? value)
    {
        _usesItemDefaults = false;
        SetAndRaise(CheckedItemsProperty, ref _checkedItems, value);
    }

    private void Observe(INotifyCollectionChanged? source)
    {
        if (ReferenceEquals(_observedItems, source))
        {
            return;
        }
        if (_observedItems is not null)
        {
            _observedItems.CollectionChanged -= HandleSelectionChanged;
        }
        _observedItems = source;
        if (source is not null)
        {
            source.CollectionChanged += HandleSelectionChanged;
        }
    }

    private void HandleSelectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (ReferenceEquals(sender, _observedItems))
        {
            _usesItemDefaults = false;
            CommitSelection();
        }
    }

    private void CommitSelection()
    {
        var previous = _selection;
        var current  = new HashSet<object>(CheckedItems?.Count ?? 0);
        if (CheckedItems is { } items)
        {
            foreach (var item in items)
            {
                if (item is not null)
                {
                    current.Add(item);
                }
            }
        }
        if (previous.SetEquals(current))
        {
            return;
        }

        // Publish before setting IsChecked. The resulting routed events then describe the committed
        // selection, and a new selection made by a callback supersedes this one.
        _selection = current;
        // While importing defaults the presenter still has the old positions. The new containers
        // read their value in PrepareContainerForItemOverride once their positions are valid.
        if (!_usesItemDefaults)
        {
            ProjectChanges(previous, current);
            if (!ReferenceEquals(current, _selection))
            {
                return;
            }
        }

        var removed = Difference(previous, current);
        var added   = Difference(current, previous);
        RaiseEvent(new CheckBoxGroupCheckedChangedEventArgs(CheckedChangedEvent, removed, added));
        if (ReferenceEquals(_selection, current))
        {
            _formValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void ProjectChanges(HashSet<object> previous, HashSet<object> current)
    {
        for (var index = 0; index < ItemsView.Count; ++index)
        {
            if (ItemsView[index] is not { } item)
            {
                continue;
            }
            var selected = current.Contains(item);
            if (selected != previous.Contains(item) &&
                (item as AbstractCheckBox ?? ContainerFromIndex(index) as AbstractCheckBox) is { } box)
            {
                SetChecked(box, selected);
                if (!ReferenceEquals(current, _selection))
                {
                    return;
                }
            }
        }
    }

    private static IList Difference(HashSet<object> source, HashSet<object> target)
    {
        List<object>? difference = null;
        foreach (var item in source)
        {
            if (!target.Contains(item))
            {
                (difference ??= new List<object>()).Add(item);
            }
        }
        return difference ?? (IList)Array.Empty<object>();
    }

    private static void SetChecked(AbstractCheckBox box, bool selected)
    {
        if ((box.IsChecked == true) != selected)
        {
            box.SetCurrentValue(AbstractCheckBox.IsCheckedProperty, selected);
        }
    }
}

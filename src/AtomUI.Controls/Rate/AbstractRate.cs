using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Displays a rating as a row of stars and accepts pointer and keyboard input. The template supplies an
/// <see cref="ItemsControl" /> named <c>PART_RateItems</c>.
/// </summary>
[TemplatePart("PART_RateItems", typeof(ItemsControl))]
public abstract class AbstractRate : TemplatedControl,
                                     IMotionAwareControl,
                                     ISizeTypeAware,
                                     IFormItemAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsAllowClear" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAllowClearProperty =
        AvaloniaProperty.Register<AbstractRate, bool>(nameof(IsAllowClear), true);

    /// <summary>
    /// Identifies the <see cref="IsAllowHalf" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAllowHalfProperty =
        AvaloniaProperty.Register<AbstractRate, bool>(nameof(IsAllowHalf));

    /// <summary>
    /// Identifies the <see cref="Character" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> CharacterProperty =
        AvaloniaProperty.Register<AbstractRate, object?>(nameof(Character));

    /// <summary>
    /// Identifies the <see cref="StarColor" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> StarColorProperty =
        AvaloniaProperty.Register<AbstractRate, IBrush?>(nameof(StarColor));

    /// <summary>
    /// Identifies the <see cref="StarBgColor" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> StarBgColorProperty =
        AvaloniaProperty.Register<AbstractRate, IBrush?>(nameof(StarBgColor));

    /// <summary>
    /// Identifies the <see cref="Count" /> property.
    /// </summary>
    public static readonly StyledProperty<int> CountProperty =
        AvaloniaProperty.Register<AbstractRate, int>(nameof(Count), 5, coerce: static (_, count) => Math.Max(0, count));

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> ValueProperty =
        AvaloniaProperty.Register<AbstractRate, double?>(
            nameof(Value),
            coerce: static (owner, value) => value is { } stars ? ((AbstractRate)owner).NormalizeValue(stars) : null,
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="DefaultValue" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> DefaultValueProperty =
        AvaloniaProperty.Register<AbstractRate, double?>(nameof(DefaultValue));

    /// <summary>
    /// Identifies the read-only <see cref="DisplayValue" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractRate, double?> DisplayValueProperty =
        AvaloniaProperty.RegisterDirect<AbstractRate, double?>(nameof(DisplayValue), owner => owner.DisplayValue);

    /// <summary>
    /// Identifies the <see cref="IsKeyboardEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsKeyboardEnabledProperty =
        AvaloniaProperty.Register<AbstractRate, bool>(nameof(IsKeyboardEnabled), true);

    /// <summary>
    /// Identifies the <see cref="IsReadOnly" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<AbstractRate, bool>(nameof(IsReadOnly));

    /// <summary>
    /// Identifies the <see cref="IsHoverPreviewEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsHoverPreviewEnabledProperty =
        AvaloniaProperty.Register<AbstractRate, bool>(nameof(IsHoverPreviewEnabled), true);

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<SizeType> SizeTypeProperty =
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractRate>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractRate>();

    /// <summary>
    /// Clears the rating to null when the user clicks the selected rating again. Defaults to true.
    /// </summary>
    public bool IsAllowClear
    {
        get => GetValue(IsAllowClearProperty);
        set => SetValue(IsAllowClearProperty, value);
    }

    /// <summary>
    /// Allows half-star steps. The leading half of a star selects half a point. Changing the step also
    /// reevaluates the current rating.
    /// </summary>
    public bool IsAllowHalf
    {
        get => GetValue(IsAllowHalfProperty);
        set => SetValue(IsAllowHalfProperty, value);
    }

    /// <summary>
    /// Glyph of each star. An <see cref="Icon" /> supplies its shape, a character or a string supplies the
    /// first text element, and null restores the default star. Both colors come from the rate.
    /// </summary>
    public object? Character
    {
        get => GetValue(CharacterProperty);
        set => SetValue(CharacterProperty, value);
    }

    /// <summary>
    /// Brush of the selected portion of each star and the keyboard outline. Clear it to follow the theme.
    /// </summary>
    public IBrush? StarColor
    {
        get => GetValue(StarColorProperty);
        set => SetValue(StarColorProperty, value);
    }

    /// <summary>
    /// Brush of the unselected stars and the unselected half of a star. Clear it to follow the theme.
    /// </summary>
    public IBrush? StarBgColor
    {
        get => GetValue(StarBgColorProperty);
        set => SetValue(StarBgColorProperty, value);
    }

    /// <summary>
    /// Number of stars and upper limit of the rating. Defaults to five. Negative counts become zero.
    /// </summary>
    public int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    /// <summary>
    /// Committed rating in stars, or null when unrated. Values are limited to the range from zero to <see cref="Count" /> and rounded to the
    /// nearest permitted step, with ties rounded up. NaN maps to zero. The default binding is two-way and
    /// reports data validation errors.
    /// </summary>
    public double? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Initial rating when <see cref="Value" /> has neither a value nor a binding at initialization. Defaults to null.
    /// Changing it later does not change the current rating.
    /// </summary>
    public double? DefaultValue
    {
        get => GetValue(DefaultValueProperty);
        set => SetValue(DefaultValueProperty, value);
    }

    private double? _displayValue;

    /// <summary>
    /// Gets the preview in stars while hovering, otherwise the committed rating. Null means unrated.
    /// </summary>
    public double? DisplayValue => _displayValue;

    /// <summary>
    /// Allows the focused control to respond to the Left and Right keys outside a pointer preview.
    /// </summary>
    public bool IsKeyboardEnabled
    {
        get => GetValue(IsKeyboardEnabledProperty);
        set => SetValue(IsKeyboardEnabledProperty, value);
    }

    /// <summary>
    /// Blocks rating changes from pointer and keyboard input; <see cref="Value" /> can still be set by code or a
    /// binding. While it is <see langword="true" />, the stars show no hover preview and presses are not tracked.
    /// Changing this property cancels the pointer gesture in progress and returns the stars to <see cref="Value" />.
    /// </summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>
    /// Previews the rating under the pointer without writing <see cref="Value" />. Turning this off ends
    /// the preview and leaves clicking enabled.
    /// </summary>
    public bool IsHoverPreviewEnabled
    {
        get => GetValue(IsHoverPreviewEnabledProperty);
        set => SetValue(IsHoverPreviewEnabledProperty, value);
    }

    /// <summary>
    /// Size of every star: <see cref="SizeType.Small" />, <see cref="SizeType.Middle" /> or
    /// <see cref="SizeType.Large" />. Set it on the rate; it applies to every star.
    /// </summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Animates changes in star scale. Clearing the setting restores the theme preference.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised after <see cref="Value" /> changed, with the previous and the new rating.
    /// </summary>
    public event EventHandler<RateValueChangedEventArgs>? ValueChanged;

    /// <summary>
    /// Raised when the preview starts, changes or ends, even when the displayed number of stars stays the same.
    /// The old or new preview is null when the pointer enters or leaves the rating, respectively.
    /// </summary>
    public event EventHandler<RateValueChangedEventArgs>? HoverValueChanged;

    #endregion

    #region 内部协作 API

    private protected ItemsControl? RateItems { get; private set; }

    /// <summary>
    /// Called after the stars of the current template have been synchronized with the count.
    /// </summary>
    private protected virtual void OnRateItemsChanged()
    {
    }

    #endregion

    private double? _preview;
    private IPointer? _pressedPointer;
    private int _pressedIndex;
    private int _focusIndex = -1;
    private event EventHandler? _formValueChanged;

    /// <summary>
    /// Gets whether this class handles pointer input. A derived control with its own gesture handling
    /// can override this to return false.
    /// </summary>
    protected virtual bool HandlesPointerRating => true;

    /// <summary>
    /// Applies the initial rating when the caller has supplied no value.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (DefaultValue is { } initial && !IsSet(ValueProperty) &&
            BindingOperations.GetBindingExpressionBase(this, ValueProperty) is null)
        {
            SetCurrentValue(ValueProperty, initial);
        }
    }

    /// <summary>
    /// Releases the old gesture and builds the stars of the new template from the current rating.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseItems();
        base.OnApplyTemplate(e);
        RateItems = e.NameScope.Find<ItemsControl>("PART_RateItems");
        if (RateItems is { } items)
        {
            items.PropertyChanged += OnItemsPropertyChanged;
            UpdateItems();
        }
    }

    /// <summary>
    /// Cancels input before the control leaves its presentation source.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelInteraction();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Updates the stars before notifying value observers and ends gestures whose input conditions changed.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
        {
            var previousPreview = _preview;
            _preview = null;
            PublishRatingChange(change.GetOldValue<double?>(), change.GetNewValue<double?>(), previousPreview);
        }
        else if (change.Property == CountProperty || change.Property == IsAllowHalfProperty)
        {
            CancelInteraction();
            if (change.Property == CountProperty)
            {
                UpdateItems();
            }
            CoerceValue(ValueProperty);
        }
        else if (change.Property == IsReadOnlyProperty || change.Property == FlowDirectionProperty ||
                 change.Property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled ||
                 change.Property == IsVisibleProperty && !IsVisible)
        {
            CancelInteraction();
        }
        else if (change.Property == IsHoverPreviewEnabledProperty)
        {
            SetPreview(null);
        }
        else if (change.Property == IsKeyboardEnabledProperty && !IsKeyboardEnabled)
        {
            SetFocusIndex(-1);
        }
    }

    /// <summary>
    /// Reports errors of the rating binding through Avalonia data validation.
    /// </summary>
    protected override void UpdateDataValidation(AvaloniaProperty property, BindingValueType state, Exception? error)
    {
        base.UpdateDataValidation(property, state, error);
        if (property == ValueProperty)
        {
            DataValidationErrors.SetError(this, error);
        }
    }

    /// <summary>
    /// Returns the rating at a control-relative position, or null outside a visible star.
    /// </summary>
    protected double? GetPointerValue(Point position)
    {
        if (!new Rect(Bounds.Size).Contains(position) ||
            this.GetPresentationSource()?.RootVisual is not IInputElement root ||
            this.TranslatePoint(position, (Visual)root) is not { } point)
        {
            return null;
        }

        // The event source stays captured during a press. A fresh hit also accounts for an overlay
        // that appeared after the press and for clipping by an ancestor.
        return GetStarValue(root.InputHitTest(point) as Visual, position);
    }

    /// <summary>
    /// Commits a pointer rating, applying the clear-on-repeat rule and preserving a binding on the rating.
    /// </summary>
    protected void CommitPointerValue(double value)
    {
        if (IsReadOnly || !IsEffectivelyEnabled)
        {
            return;
        }

        var rating = NormalizeValue(value);
        SetCurrentValue(ValueProperty, IsAllowClear && rating == Value ? null : rating);
        SetPreview(null);
    }

    /// <summary>
    /// Previews the star under the pointer without changing the rating.
    /// </summary>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (!HandlesPointerRating || !IsHoverPreviewEnabled || IsReadOnly || !IsEffectivelyEnabled)
        {
            return;
        }

        var point = e.GetPosition(this);
        SetPreview(e.Pointer.Captured is null
            ? GetStarValue(e.Source as Visual, point)
            : GetPointerValue(point));
    }

    /// <summary>
    /// Restores the committed rating when the pointer leaves the control.
    /// </summary>
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        SetPreview(null);
    }

    /// <summary>
    /// Starts a gesture on a star. The input device captures the pressed visual until release.
    /// </summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!HandlesPointerRating || IsReadOnly || !IsEffectivelyEnabled || _pressedPointer is not null ||
            !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed ||
            GetPointerValue(e.GetPosition(this)) is not { } rating)
        {
            return;
        }

        SetFocusIndex(-1);
        _pressedPointer = e.Pointer;
        _pressedIndex = (int)Math.Ceiling(rating) - 1;
    }

    /// <summary>
    /// Commits the half or whole rating under the release only if the same pointer pressed the same star.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (e.Pointer != _pressedPointer || e.InitialPressMouseButton != MouseButton.Left)
        {
            return;
        }

        _pressedPointer = null;
        if (GetPointerValue(e.GetPosition(this)) is { } rating && (int)Math.Ceiling(rating) - 1 == _pressedIndex)
        {
            CommitPointerValue(rating);
        }
        else
        {
            SetPreview(null);
        }
    }

    /// <summary>
    /// Cancels a press if another gesture takes the pointer.
    /// </summary>
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (e.Pointer == _pressedPointer)
        {
            _pressedPointer = null;
            SetPreview(null);
        }
    }

    /// <summary>
    /// Marks the current star on keyboard focus.
    /// </summary>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional &&
            IsKeyboardEnabled && !IsReadOnly)
        {
            SetFocusIndex(CurrentIndex);
        }
    }

    /// <summary>
    /// Removes the keyboard mark on focus loss.
    /// </summary>
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        SetFocusIndex(-1);
    }

    /// <summary>
    /// Steps the rating in the visual direction of the arrow key.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || e.Key is not (Key.Left or Key.Right) || !IsEffectivelyEnabled ||
            IsReadOnly || !IsKeyboardEnabled || _preview.HasValue || Count == 0)
        {
            return;
        }

        var increase = (e.Key == Key.Right) != (FlowDirection == FlowDirection.RightToLeft);
        var step = IsAllowHalf ? .5 : 1;
        SetCurrentValue(ValueProperty, Math.Clamp(Value.GetValueOrDefault() + (increase ? step : -step), 0, Count));
        SetFocusIndex(CurrentIndex);
        e.Handled = true;
    }

    #region 实现 IFormItemAware 接口

    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue((double?)value);
    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    /// <summary>
    /// Applies a form rating, treating null as a cleared field.
    /// </summary>
    protected virtual void NotifySetFormValue(double? value)
    {
        SetCurrentValue(ValueProperty, value);
        SetPreview(null);
    }

    /// <summary>
    /// Returns the committed rating to the form.
    /// </summary>
    protected virtual double? NotifyGetFormValue() => Value;

    /// <summary>
    /// Clears the field without removing its binding.
    /// </summary>
    protected virtual void NotifyClearFormValue() => NotifySetFormValue(null);

    /// <summary>
    /// Receives the validation status from the form. The default theme leaves feedback to the form item.
    /// </summary>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
    }

    #endregion

    private int CurrentIndex => Count == 0 ? -1 : Math.Max(0, (int)Math.Ceiling(Value.GetValueOrDefault()) - 1);

    private double NormalizeValue(double value)
    {
        var bounded = double.IsNaN(value) ? 0 : Math.Clamp(value, 0, Count);
        var ticks = IsAllowHalf ? 2 : 1;
        return Math.Round(bounded * ticks, MidpointRounding.AwayFromZero) / ticks;
    }

    private void OnItemsPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        // A null template skips OnApplyTemplate. The parent change marks the actual removal of the old tree.
        if (change.Property == TemplatedParentProperty && change.NewValue is null)
        {
            ReleaseItems();
        }
    }

    private void ReleaseItems()
    {
        if (RateItems is { } items)
        {
            items.PropertyChanged -= OnItemsPropertyChanged;
            RateItems = null;
        }
        CancelInteraction();
    }

    private void UpdateItems()
    {
        if (RateItems is not { } host)
        {
            return;
        }

        var items = host.Items;
        while (items.Count > Count)
        {
            items.RemoveAt(items.Count - 1);
        }
        while (items.Count < Count)
        {
            items.Add(new RateItem());
        }
        UpdateSelection();
        OnRateItemsChanged();
    }

    private void UpdateSelection()
    {
        if (RateItems is not { } host)
        {
            return;
        }

        var rating = DisplayValue.GetValueOrDefault();
        for (var index = 0; index < host.Items.Count; index++)
        {
            if (host.Items[index] is RateItem item)
            {
                var state = rating >= index + 1 ? RateItemSelectedState.FullSelected :
                    rating > index ? RateItemSelectedState.HalfSelected : RateItemSelectedState.None;
                if (item.SelectedState != state)
                {
                    item.SelectedState = state;
                }
            }
        }
    }

    private double? GetStarValue(Visual? hit, Point position)
    {
        if (RateItems is not { } items || hit?.FindAncestorOfType<RateItem>(includeSelf: true) is not { } item ||
            item.Parent != items || this.TranslatePoint(position, item) is not { } local ||
            !new Rect(item.Bounds.Size).Contains(local))
        {
            return null;
        }

        var index = items.IndexFromContainer(item);
        return index < 0 ? null : index + (IsAllowHalf && MathUtils.LessThanOrClose(local.X, item.Bounds.Width / 2) ? .5 : 1);
    }

    private void SetPreview(double? value)
    {
        if (_preview == value)
        {
            return;
        }

        var previous = _preview;
        _preview = value;
        UpdateDisplayValue();
        HoverValueChanged?.Invoke(this, new RateValueChangedEventArgs(previous, value));
    }

    private void UpdateDisplayValue()
    {
        if (SetAndRaise(DisplayValueProperty, ref _displayValue, _preview ?? Value))
        {
            UpdateSelection();
        }
    }

    private bool _publishingRating;
    private Queue<RateValueChangedEventArgs>? _pendingRatings;

    private void PublishRatingChange(double? oldValue, double? newValue, double? previousPreview)
    {
        // A listener can synchronously correct the rating. Finish delivering each snapshot before the next one.
        var change = new RateValueChangedEventArgs(oldValue, newValue);
        if (_publishingRating)
        {
            (_pendingRatings ??= new Queue<RateValueChangedEventArgs>()).Enqueue(change);
            UpdateDisplayValue();
            return;
        }

        _publishingRating = true;
        try
        {
            UpdateDisplayValue();
            ValueChanged?.Invoke(this, change);
            while (_pendingRatings is not null && _pendingRatings.TryDequeue(out var correction))
            {
                ValueChanged?.Invoke(this, correction);
            }
            if (_focusIndex >= 0)
            {
                SetFocusIndex(CurrentIndex);
            }
        }
        finally
        {
            _publishingRating = false;
            _pendingRatings?.Clear();
        }

        _formValueChanged?.Invoke(this, EventArgs.Empty);
        if (previousPreview.HasValue && !_preview.HasValue)
        {
            HoverValueChanged?.Invoke(this, new RateValueChangedEventArgs(previousPreview, null));
        }
    }

    private void SetFocusIndex(int index)
    {
        if (_focusIndex == index)
        {
            return;
        }

        if (_focusIndex >= 0 && RateItems?.ContainerFromIndex(_focusIndex) is RateItem oldItem)
        {
            oldItem.IsKeyboardCurrent = false;
        }
        _focusIndex = index;
        if (index >= 0 && RateItems?.ContainerFromIndex(index) is RateItem newItem)
        {
            newItem.IsKeyboardCurrent = true;
        }
    }

    private void CancelInteraction()
    {
        _pressedPointer = null;
        SetFocusIndex(-1);
        SetPreview(null);
    }
}

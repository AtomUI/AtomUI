using AtomUI.Animations;
using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of the segmented control. It presents mutually exclusive options as a row or column of items,
/// keeps a single item selected and drives a <see cref="SegmentedThumb" /> template part behind the selected one.
/// An item is an <see cref="AbstractSegmentedItem" /> or plain data; a derived class creates the containers for
/// data items in <c>CreateContainerForItemOverride</c>, and every container must derive from
/// <see cref="AbstractSegmentedItem" />.
/// </summary>
[TemplatePart("PART_SelectedThumb", typeof(SegmentedThumb))]
public abstract class AbstractSegmented : SelectingItemsControl,
                                          IMotionAwareControl,
                                          ICustomizableSizeTypeAware,
                                          IFormItemAware,
                                          ITransitionInitializationOwner
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="AbstractSegmented.SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractSegmented>();

    /// <summary>
    /// Identifies the <see cref="AbstractSegmented.Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        StackPanel.OrientationProperty.AddOwner<AbstractSegmented>();

    /// <summary>
    /// Identifies the <see cref="Shape" /> property.
    /// </summary>
    public static readonly StyledProperty<SegmentedShape> ShapeProperty =
        AvaloniaProperty.Register<AbstractSegmented, SegmentedShape>(nameof(Shape));

    /// <summary>
    /// Identifies the <see cref="IsExpanding" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsExpandingProperty =
        AvaloniaProperty.Register<AbstractSegmented, bool>(nameof(IsExpanding));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractSegmented>();

    /// <summary>
    /// Identifies the <see cref="SelectedThumbCornerRadius" /> property.
    /// </summary>
    public static readonly StyledProperty<CornerRadius> SelectedThumbCornerRadiusProperty =
        AvaloniaProperty.Register<AbstractSegmented, CornerRadius>(nameof(SelectedThumbCornerRadius));

    /// <summary>
    /// Identifies the <see cref="SelectedThumbBorderBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> SelectedThumbBorderBrushProperty =
        AvaloniaProperty.Register<AbstractSegmented, IBrush?>(nameof(SelectedThumbBorderBrush));

    /// <summary>
    /// Identifies the <see cref="SelectedThumbBorderThickness" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> SelectedThumbBorderThicknessProperty =
        AvaloniaProperty.Register<AbstractSegmented, Thickness>(nameof(SelectedThumbBorderThickness));

    /// <summary>
    /// Identifies the <see cref="IndicatorMotionMode" /> property.
    /// </summary>
    public static readonly StyledProperty<IndicatorMotionMode> IndicatorMotionModeProperty =
        AvaloniaProperty.Register<AbstractSegmented, IndicatorMotionMode>(nameof(IndicatorMotionMode), IndicatorMotionMode.Slide);

    /// <summary>
    /// Identifies the <see cref="SelectedThumbBackground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> SelectedThumbBackgroundProperty =
        AvaloniaProperty.Register<AbstractSegmented, IBrush?>(nameof(SelectedThumbBackground));

    /// <summary>
    /// Identifies the <see cref="SelectedThumbBoxShadows" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows> SelectedThumbBoxShadowsProperty =
        AvaloniaProperty.Register<AbstractSegmented, BoxShadows>(nameof(SelectedThumbBoxShadows));

    /// <summary>
    /// Identifies the <see cref="EffectiveSelectedThumbCornerRadius" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractSegmented, CornerRadius> EffectiveSelectedThumbCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<AbstractSegmented, CornerRadius>(
            nameof(EffectiveSelectedThumbCornerRadius),
            o => o.EffectiveSelectedThumbCornerRadius);

    /// <summary>
    /// Identifies the <see cref="EffectiveCornerRadius" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractSegmented, CornerRadius> EffectiveCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<AbstractSegmented, CornerRadius>(
            nameof(EffectiveCornerRadius),
            o => o.EffectiveCornerRadius);

    /// <summary>
    /// Size preset of the control and of every item, <see cref="CustomizableSizeType.Middle" /> by default. It
    /// sets the corner radius of the track and of the thumb and, on each item, the minimum height, the font size,
    /// the padding and the icon size. <see cref="CustomizableSizeType.Custom" /> has no preset of its own and
    /// uses the values of <see cref="CustomizableSizeType.Middle" />, except that the thumb follows the corner
    /// radius that is set on the selected item.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Direction in which the items are lined up, <see cref="Avalonia.Layout.Orientation.Horizontal" /> by default.
    /// In a vertical layout every item spans the width of the control.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Outline of the track, the thumb and the items. <see cref="SegmentedShape.Round" /> replaces the corner
    /// radii of the <see cref="AbstractSegmented.SizeType" /> preset with a radius larger than half of any height,
    /// which turns the track, the thumb and the items into capsules.
    /// </summary>
    public SegmentedShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    /// <summary>
    /// Whether the control takes all of the available width instead of the width of its content; the default is
    /// <see langword="false" />. The theme stretches the control horizontally, and in a horizontal layout the
    /// visible items get equal widths. In a vertical layout the value only changes the width of the control.
    /// While the available width is infinite the control keeps the width of its content, and a horizontal layout
    /// divides that width equally.
    /// </summary>
    public bool IsExpanding
    {
        get => GetValue(IsExpandingProperty);
        set => SetValue(IsExpandingProperty, value);
    }
    
    /// <summary>
    /// Whether the thumb glides to the newly selected item and the item colors fade when their state changes.
    /// The theme sets it from the shared <c>EnableMotion</c> token, and every item follows the value set on the
    /// control. With <see langword="false" /> both change at once.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// The corner radius of the thumb behind the selected item, in DIPs. The theme sets it for each preset of
    /// <see cref="AbstractSegmented.SizeType" /> and to a capsule radius for <see cref="SegmentedShape.Round" />.
    /// With <see cref="CustomizableSizeType.Custom" /> the corner radius that is set on the selected item takes
    /// precedence for the default shape. The item theme also uses this value for the hover and pressed
    /// surfaces unless the option overrides it. The thumb radius is limited to half the shorter side.
    /// </summary>
    public CornerRadius SelectedThumbCornerRadius
    {
        get => GetValue(SelectedThumbCornerRadiusProperty);
        set => SetValue(SelectedThumbCornerRadiusProperty, value);
    }

    /// <summary>
    /// Border brush drawn around the selected item thumb.
    /// </summary>
    public IBrush? SelectedThumbBorderBrush
    {
        get => GetValue(SelectedThumbBorderBrushProperty);
        set => SetValue(SelectedThumbBorderBrushProperty, value);
    }

    /// <summary>
    /// Border thickness drawn around the selected item thumb.
    /// </summary>
    public Thickness SelectedThumbBorderThickness
    {
        get => GetValue(SelectedThumbBorderThicknessProperty);
        set => SetValue(SelectedThumbBorderThicknessProperty, value);
    }

    /// <summary>
    /// How the selection indicator moves between options. The default is <see cref="IndicatorMotionMode.Slide" />.
    /// This does not enable motion when <see cref="IsMotionEnabled" /> is false.
    /// </summary>
    public IndicatorMotionMode IndicatorMotionMode
    {
        get => GetValue(IndicatorMotionModeProperty);
        set => SetValue(IndicatorMotionModeProperty, value);
    }

    /// <summary>
    /// Fill of the selection indicator. The theme uses ItemSelectedBg. Set this to <see langword="null" />
    /// for no fill, or clear the value to follow the theme again.
    /// </summary>
    public IBrush? SelectedThumbBackground
    {
        get => GetValue(SelectedThumbBackgroundProperty);
        set => SetValue(SelectedThumbBackgroundProperty, value);
    }

    /// <summary>
    /// Shadows behind the selection indicator. The theme uses BoxShadowsTertiary. An empty collection
    /// removes the shadows until the value is cleared.
    /// </summary>
    public BoxShadows SelectedThumbBoxShadows
    {
        get => GetValue(SelectedThumbBoxShadowsProperty);
        set => SetValue(SelectedThumbBoxShadowsProperty, value);
    }

    private CornerRadius _effectiveSelectedThumbCornerRadius;

    /// <summary>
    /// Effective corner radius of the selection thumb, taking the selected item's explicit corner radius in
    /// <see cref="CustomizableSizeType.Custom" /> mode with the default shape. Other modes use
    /// <see cref="SelectedThumbCornerRadius" />. The radius is limited to half the shorter side.
    /// </summary>
    public CornerRadius EffectiveSelectedThumbCornerRadius => _effectiveSelectedThumbCornerRadius;

    private CornerRadius _effectiveCornerRadius;

    /// <summary>
    /// Effective corner radius of the outer track frame, clamped to half of the shorter arranged side so capsule
    /// shapes render symmetrically.
    /// </summary>
    public CornerRadius EffectiveCornerRadius => _effectiveCornerRadius;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<Rect> SelectedThumbBoundsProperty =
        AvaloniaProperty.Register<AbstractSegmented, Rect>(nameof(SelectedThumbBounds));

    internal static readonly DirectProperty<AbstractSegmented, bool> IsThumbMotionActiveProperty =
        AvaloniaProperty.RegisterDirect<AbstractSegmented, bool>(nameof(IsThumbMotionActive), o => o.IsThumbMotionActive);

    internal Rect SelectedThumbBounds
    {
        get => GetValue(SelectedThumbBoundsProperty);
        set => SetValue(SelectedThumbBoundsProperty, value);
    }

    private bool _isThumbMotionActive;

    internal bool IsThumbMotionActive
    {
        get => _isThumbMotionActive;
        private set => SetAndRaise(IsThumbMotionActiveProperty, ref _isThumbMotionActive, value);
    }

    #endregion

    #region 内部协作 API

    internal void NotifySelectedItemCornerRadiusChanged()
    {
        SyncSelectedThumbVisual();
    }

    #endregion

    private EventHandler? _formValueChanged;
    private SegmentedThumb? _selectedThumb;
    // Initial selection ends with the first populated set of containers. Emptying the selection or
    // replacing the template after that point must never select the first item again.
    private bool _initialSelectionPending = true;
    private Point _motionOrigin;
    private readonly TransitionInitializationSession _transitionInitialization;

    static AbstractSegmented()
    {
        OrientationProperty.OverrideDefaultValue<AbstractSegmented>(Orientation.Horizontal);
        AffectsMeasure<AbstractSegmented>(OrientationProperty, IsExpandingProperty, SizeTypeProperty);
        AutoScrollToSelectedItemProperty.OverrideDefaultValue<AbstractSegmented>(false);
    }

    /// <summary>
    /// Initializes a single-selection control that permits clearing the selection.
    /// </summary>
    protected AbstractSegmented()
    {
        _transitionInitialization = new TransitionInitializationSession(this);
        SelectionMode = SelectionMode.Single;
    }
    
    /// <summary>
    /// Moves the thumb behind the selected item once the control is loaded. Overrides must call the base member,
    /// otherwise the thumb is not positioned after loading.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        UpdateThumbLayout();
    }

    /// <summary>
    /// Resets the transition initialization when the template changes, so that the state written for the new
    /// template parts is not animated. Overrides must call the base member.
    /// </summary>
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _selectedThumb = null;
        _transitionInitialization?.Reset();
        IsThumbMotionActive = false;
        base.OnTemplateChanged(e);
    }

    /// <summary>
    /// Connects the thumb to the current template. Selection is independent of template lifetime.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _selectedThumb = e.NameScope.Find<SegmentedThumb>("PART_SelectedThumb");
        UpdateEffectiveCornerRadius(Bounds.Size);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _transitionInitialization.Reset();
        IsThumbMotionActive = false;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SelectedIndexProperty)
        {
            if (SelectedIndex >= 0)
            {
                _initialSelectionPending = false;
            }
            MoveThumbToSelection();
        }
        else if (change.Property == SelectedItemProperty)
        {
            NotifyFormValueChanged(change.NewValue);
        }
        else if (change.Property == CornerRadiusProperty)
        {
            UpdateEffectiveCornerRadius(Bounds.Size);
        }
        else if (change.Property == SelectedThumbBoundsProperty ||
                 change.Property == SelectedThumbCornerRadiusProperty ||
                 change.Property == ShapeProperty ||
                 change.Property == IndicatorMotionModeProperty ||
                 change.Property == SizeTypeProperty ||
                 change.Property == TransitionsProperty)
        {
            SyncSelectedThumbVisual();
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        UpdateEffectiveCornerRadius(finalSize);
        var result = base.ArrangeOverride(finalSize);
        UpdateThumbLayout();
        return result;
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<AbstractSegmentedItem>(item, out recycleKey);
    }

    /// <summary>
    /// Lets the base class prepare the content and template, then calls <see cref="PrepareSegmentedItem" />.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is not AbstractSegmentedItem segmentedItem)
        {
            throw new ArgumentOutOfRangeException(nameof(container), "Expected an AbstractSegmentedItem container.");
        }

        PrepareSegmentedItem(segmentedItem, item, index);
    }

    /// <summary>
    /// Resolves initial selection after item styles and bindings have been applied. An owner selection
    /// takes precedence over an inline preselection. Only a group without selection input defaults to index zero.
    /// </summary>
    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        if (container.IsSet(IsSelectedProperty) && (SelectedIndex >= 0 || HasSelectionBinding()))
        {
            container.SetCurrentValue(IsSelectedProperty, SelectedIndex == index);
        }
        base.ContainerForItemPreparedOverride(container, item, index);

        if (_initialSelectionPending && index == ItemCount - 1)
        {
            _initialSelectionPending = false;
            if (SelectedIndex < 0 && !HasSelectionBinding())
            {
                SetCurrentValue(SelectedIndexProperty, 0);
            }
        }
    }

    /// <summary>
    /// Allows derived controls to configure an item after content preparation and before container selection.
    /// </summary>
    protected virtual void PrepareSegmentedItem(AbstractSegmentedItem segmentedItem, object? item, int index)
    {
    }

    /// <summary>
    /// Commits primary input on release inside an enabled option, including touch and pen input.
    /// </summary>
    protected override bool ShouldTriggerSelection(Visual selectable, PointerEventArgs eventArgs)
    {
        if (eventArgs is not PointerReleasedEventArgs { Properties.PointerUpdateKind: PointerUpdateKind.LeftButtonReleased } ||
            selectable is not AbstractSegmentedItem { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } ||
            TopLevel.GetTopLevel(selectable) is not { } root)
        {
            return false;
        }

        // Capture can deliver a release outside a rounded option or an ancestor's clip.
        var hit = root.InputHitTest(eventArgs.GetPosition(root)) as Visual;
        return hit is not null && (hit == selectable || selectable.IsVisualAncestorOf(hit));
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new SegmentedAutomationPeer(this);

    /// <summary>
    /// Moves to the adjacent item and wraps at the ends. The Left and Right keys follow the physical order of
    /// a horizontal row. Up and Down follow item order. The key is marked as handled when the selection moves.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        var isMirroredRow = Orientation == Orientation.Horizontal && FlowDirection == FlowDirection.RightToLeft;
        var direction = e.Key switch
        {
            Key.Left  => isMirroredRow ? NavigationDirection.Next : NavigationDirection.Previous,
            Key.Right => isMirroredRow ? NavigationDirection.Previous : NavigationDirection.Next,
            Key.Up    => NavigationDirection.Previous,
            Key.Down  => NavigationDirection.Next,
            _         => (NavigationDirection?)null
        };

        if (!e.Handled && direction is { } value)
        {
            e.Handled = MoveSelection(value, wrap: true);
        }

        base.OnKeyDown(e);
    }

    #region 实现 IFormItemAware 接口
    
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
    /// Raises the <see cref="IFormItemAware.ValueChanged" /> event once
    /// <see cref="SelectingItemsControl.SelectedItem" /> has changed, so that the hosting form item notices the
    /// change. The event carries no data; <paramref name="value" /> is passed for derived overrides. Overrides
    /// must call the base member.
    /// </summary>
    protected virtual void NotifyFormValueChanged(object? value)
    {
        _formValueChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Assigns <paramref name="value" /> to <see cref="SelectingItemsControl.SelectedItem" /> when a form sets
    /// the value of its item. Overrides must call the base member, otherwise the form cannot select an item.
    /// </summary>
    protected virtual void NotifySetFormValue(object? value)
    {
        SetCurrentValue(SelectedItemProperty, value);
    }

    /// <summary>
    /// Returns <see cref="SelectingItemsControl.SelectedItem" />, or <see langword="null" /> while nothing is
    /// selected, when a form reads the value of its item. Overrides must call the base member to keep the form
    /// value equal to the selected item.
    /// </summary>
    protected virtual object? NotifyGetFormValue()
    {
        return SelectedItem;
    }

    /// <summary>
    /// Clears the selection by setting <see cref="SelectingItemsControl.SelectedItem" /> to
    /// <see langword="null" /> when a form resets its item; the thumb disappears with the selection. Overrides
    /// must call the base member.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        _initialSelectionPending = false;
        SetCurrentValue(SelectedItemProperty, null);
    }

    /// <summary>
    /// Receives the validation status of the hosting form item through
    /// <see cref="IFormItemAware.NotifyValidateStatus" />. The base member does nothing, because the control
    /// shows no validation state of its own; a derived class can override it to show the status.
    /// </summary>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
    }
    #endregion

    #region 实现 ITransitionInitializationOwner 接口

    TransitionInitializationSession ITransitionInitializationOwner.TransitionInitialization => _transitionInitialization;

    #endregion

    private bool HasSelectionBinding()
    {
        return BindingOperations.GetBindingExpressionBase(this, SelectedIndexProperty) is not null ||
               BindingOperations.GetBindingExpressionBase(this, SelectedItemProperty) is not null ||
               BindingOperations.GetBindingExpressionBase(this, SelectedValueProperty) is not null;
    }

    private void UpdateEffectiveCornerRadius(Size size)
    {
        var effective = size.Width > 0 && size.Height > 0
            ? CornerRadiusUtils.ClampToSize(CornerRadius, size.Width, size.Height)
            : CornerRadius;
        SetAndRaise(EffectiveCornerRadiusProperty, ref _effectiveCornerRadius, effective);
    }

    private void MoveThumbToSelection()
    {
        if (_selectedThumb is null || !this.IsAttachedToVisualTree())
        {
            return;
        }

        var target = GetThumbTarget();
        if (!_selectedThumb.IsThumbVisible || target == default || !_transitionInitialization.IsReady ||
            !IsMotionEnabled || IndicatorMotionMode == IndicatorMotionMode.None)
        {
            SnapThumb(target);
            return;
        }

        _motionOrigin = SelectedThumbBounds.Position;
        SelectedThumbBounds = target;
        SyncSelectedThumbVisual();
    }

    private void UpdateThumbLayout()
    {
        if (_selectedThumb is null)
        {
            return;
        }

        var target = GetThumbTarget();
        // Repeated layout at the same destination must preserve the current interpolation.
        if (GetBaseValue(SelectedThumbBoundsProperty).GetValueOrDefault() != target)
        {
            SnapThumb(target);
        }
        else
        {
            SyncSelectedThumbVisual();
        }
        _transitionInitialization.CompleteInitialization();
    }

    private Rect GetThumbTarget()
    {
        if (_selectedThumb is null || SelectedIndex < 0 ||
            ContainerFromIndex(SelectedIndex) is not AbstractSegmentedItem
                { IsVisible: true, IsArrangeValid: true, Bounds: { Width: > 0, Height: > 0 } } item ||
            item.TranslatePoint(default, _selectedThumb) is not { } offset ||
            !double.IsFinite(offset.X) || !double.IsFinite(offset.Y))
        {
            return default;
        }

        return ConstrainThumb(new Rect(offset, item.Bounds.Size));
    }

    private void SnapThumb(Rect target)
    {
        using var suppression = _transitionInitialization.IsReady && Transitions is not null
            ? new TransitionSuppressionScope(this)
            : null;
        SelectedThumbBounds = target;
        SyncSelectedThumbVisual();
    }

    private void SyncSelectedThumbVisual()
    {
        if (_selectedThumb is null)
        {
            return;
        }

        var current = SelectedThumbBounds;
        var target = GetBaseValue(SelectedThumbBoundsProperty).GetValueOrDefault();
        IsThumbMotionActive = current != target && target != default;
        var bounds = IsThumbMotionActive && IndicatorMotionMode == IndicatorMotionMode.Stretch
            ? ConstrainThumb(StretchThumb(current, target.Position))
            : current;

        var rawRadius = SizeType == CustomizableSizeType.Custom && Shape != SegmentedShape.Round &&
                        SelectedIndex >= 0 && ContainerFromIndex(SelectedIndex) is AbstractSegmentedItem item &&
                        item.IsSet(CornerRadiusProperty)
            ? item.CornerRadius
            : SelectedThumbCornerRadius;
        var radius = bounds.Width > 0 && bounds.Height > 0
            ? CornerRadiusUtils.ClampToSize(rawRadius, bounds.Width, bounds.Height)
            : rawRadius;
        SetAndRaise(EffectiveSelectedThumbCornerRadiusProperty, ref _effectiveSelectedThumbCornerRadius, radius);
        _selectedThumb.SetCurrentValue(SegmentedThumb.ThumbBoundsProperty, bounds);
        _selectedThumb.SetCurrentValue(SegmentedThumb.IsThumbVisibleProperty, bounds.Width > 0 && bounds.Height > 0);
    }

    private Rect ConstrainThumb(Rect thumb)
    {
        var padding = Padding;
        var inset = new Thickness(Math.Max(0, padding.Left), Math.Max(0, padding.Top),
            Math.Max(0, padding.Right), Math.Max(0, padding.Bottom));
        return thumb.Intersect(new Rect(_selectedThumb!.Bounds.Size).Deflate(inset));
    }

    private Rect StretchThumb(Rect current, Point destination)
    {
        var horizontal = Orientation == Orientation.Horizontal;
        var distance = horizontal ? destination.X - _motionOrigin.X : destination.Y - _motionOrigin.Y;
        if (MathUtils.IsZero(distance))
        {
            return current;
        }

        var travelled = horizontal ? current.X - _motionOrigin.X : current.Y - _motionOrigin.Y;
        var fraction = Math.Clamp(travelled / distance, 0, 1);
        var length = horizontal ? current.Width : current.Height;
        var extension = Math.Min(length * 0.35, Math.Abs(distance) * 0.3) * 4 * fraction * (1 - fraction);
        var near = distance < 0 ? extension * 0.75 : extension * 0.25;
        return horizontal
            ? new Rect(current.X - near, current.Y, current.Width + extension, current.Height)
            : new Rect(current.X, current.Y - near, current.Width, current.Height + extension);
    }

    private sealed class SegmentedAutomationPeer(AbstractSegmented owner) : SelectingItemsControlAutomationPeer(owner)
    {
    }
}

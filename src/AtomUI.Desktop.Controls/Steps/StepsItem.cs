using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Mixins;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// One step of a <see cref="Steps" /> control: the container that the control creates for each of its items.
/// It adds the layout state that the owner assigns to the header, sub-header, icon and status of
/// <see cref="AbstractStepsItem" />, and forwards a click or an Enter or Space key press on an invocable step
/// to the owner as a request to make the step current.
/// </summary>
// A Token-owner transparent part: a StepsItem is an item of Steps only and has no Own Tokens, so its theme reads the Steps
// TokenResource and its Token-declared transitions (and those of its indicator) resolve to the Steps through the
// inherited owner. Controls[Steps] therefore reaches the item titles, tails, icons and motion.
[TokenOwnerTransparent]
[PseudoClasses(
    StepsItemPseudoClass.Omitted,
    StepsItemPseudoClass.Ellipsis,
    StepsItemPseudoClass.ItemHeaderForegroundOverride,
    StepsItemPseudoClass.ItemSubHeaderForegroundOverride,
    StepsItemPseudoClass.ItemRailBackgroundOverride)]
public class StepsItem : AbstractStepsItem
{
    #region 内部属性定义

    internal static readonly StyledProperty<StepsType> TypeProperty =
        Steps.TypeProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<StepsPanelVariant> PanelVariantProperty =
        Steps.PanelVariantProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<Orientation> OrientationProperty =
        Steps.OrientationProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<Orientation> TitlePlacementProperty =
        Steps.TitlePlacementProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<SizeType> SizeTypeProperty =
        Steps.SizeTypeProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<bool> IsItemClickableProperty =
        Steps.IsItemClickableProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        Steps.IsMotionEnabledProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<double?> PercentProperty =
        Steps.PercentProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<IBrush?> ItemHeaderForegroundProperty =
        Steps.ItemHeaderForegroundProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<IBrush?> ItemSubHeaderForegroundProperty =
        Steps.ItemSubHeaderForegroundProperty.AddOwner<StepsItem>();

    internal static readonly StyledProperty<IBrush?> ItemRailBackgroundProperty =
        Steps.ItemRailBackgroundProperty.AddOwner<StepsItem>();

    internal static readonly DirectProperty<StepsItem, StepsStatus> ConnectorStatusProperty =
        AvaloniaProperty.RegisterDirect<StepsItem, StepsStatus>(
            nameof(ConnectorStatus),
            item => item.ConnectorStatus,
            (item, value) => item.ConnectorStatus = value);

    internal static readonly DirectProperty<StepsItem, bool> CanInvokeProperty =
        AvaloniaProperty.RegisterDirect<StepsItem, bool>(
            nameof(CanInvoke),
            item => item.CanInvoke,
            (item, value) => item.CanInvoke = value);

    internal static readonly DirectProperty<StepsItem, bool> IsProgressVisibleProperty =
        AvaloniaProperty.RegisterDirect<StepsItem, bool>(
            nameof(IsProgressVisible),
            item => item.IsProgressVisible,
            (item, value) => item.IsProgressVisible = value);

    internal static readonly DirectProperty<StepsItem, bool> IsProgressFrameReservedProperty =
        AvaloniaProperty.RegisterDirect<StepsItem, bool>(
            nameof(IsProgressFrameReserved),
            item => item.IsProgressFrameReserved,
            (item, value) => item.IsProgressFrameReserved = value);

    internal StepsType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    internal StepsPanelVariant PanelVariant
    {
        get => GetValue(PanelVariantProperty);
        set => SetValue(PanelVariantProperty, value);
    }

    internal Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    internal Orientation TitlePlacement
    {
        get => GetValue(TitlePlacementProperty);
        set => SetValue(TitlePlacementProperty, value);
    }

    internal SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    internal bool IsItemClickable
    {
        get => GetValue(IsItemClickableProperty);
        set => SetValue(IsItemClickableProperty, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal double? Percent
    {
        get => GetValue(PercentProperty);
        set => SetValue(PercentProperty, value);
    }

    internal IBrush? ItemHeaderForeground
    {
        get => GetValue(ItemHeaderForegroundProperty);
        set => SetValue(ItemHeaderForegroundProperty, value);
    }

    internal IBrush? ItemSubHeaderForeground
    {
        get => GetValue(ItemSubHeaderForegroundProperty);
        set => SetValue(ItemSubHeaderForegroundProperty, value);
    }

    internal IBrush? ItemRailBackground
    {
        get => GetValue(ItemRailBackgroundProperty);
        set => SetValue(ItemRailBackgroundProperty, value);
    }

    internal double MeasuredConnectorWidth =>
        VisualChildren is [StepsItemLayoutPanel layout] ? layout.MeasuredConnectorWidth : 0;

    private StepsStatus _connectorStatus = StepsStatus.Wait;

    internal StepsStatus ConnectorStatus
    {
        get => _connectorStatus;
        private set => SetAndRaise(ConnectorStatusProperty, ref _connectorStatus, value);
    }

    private bool _canInvoke;

    internal bool CanInvoke
    {
        get => _canInvoke;
        private set => SetAndRaise(CanInvokeProperty, ref _canInvoke, value);
    }

    private bool _isProgressVisible;

    internal bool IsProgressVisible
    {
        get => _isProgressVisible;
        private set => SetAndRaise(IsProgressVisibleProperty, ref _isProgressVisible, value);
    }

    private bool _isProgressFrameReserved;

    internal bool IsProgressFrameReserved
    {
        get => _isProgressFrameReserved;
        private set => SetAndRaise(IsProgressFrameReservedProperty, ref _isProgressFrameReserved, value);
    }

    #endregion

    #region 内部协作 API

    private bool _isCollapsed;

    internal void ApplyCollapsedState(bool collapsed, bool ellipsis)
    {
        _isCollapsed = collapsed;
        PseudoClasses.Set(StepsItemPseudoClass.Omitted, collapsed && !ellipsis);
        PseudoClasses.Set(StepsItemPseudoClass.Ellipsis, ellipsis);
        UpdateCanInvoke();
    }

    internal void ApplyDesktopConnectorStatus(StepsStatus status)
    {
        ConnectorStatus = status;
        UpdateCanInvoke();
    }

    #endregion

    private StepsItemIndicator? _indicator;

    static StepsItem()
    {
        PressedMixin.Attach<StepsItem>();
        FocusableProperty.OverrideDefaultValue<StepsItem>(false);
        AffectsMeasure<StepsItem>(
            TypeProperty,
            PanelVariantProperty,
            OrientationProperty,
            TitlePlacementProperty,
            SizeTypeProperty);
    }

    /// <summary>
    /// Resets the state that depends on the owner: the connector status becomes
    /// <see cref="StepsStatus.Wait" />, the step is no longer invocable, the circular progress of the
    /// indicator is not visible and its frame is not reserved. The base method is empty.
    /// </summary>
    private protected override void OnOwnerDetached()
    {
        ApplyCollapsedState(false, false);
        ConnectorStatus = StepsStatus.Wait;
        CanInvoke = false;
        IsProgressVisible = false;
        IsProgressFrameReserved = false;
    }

    /// <summary>
    /// Calls the base member and then looks up the indicator of the new template; the indicator of the previous
    /// template is dropped before the next activation can target it.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _indicator = null;
        base.OnApplyTemplate(e);
        _indicator = e.NameScope.Find<StepsItemIndicator>("PART_Indicator");
    }

    /// <summary>
    /// Calls the base member, which notifies the owner of a change of <see cref="Status" />, and then updates the
    /// state that depends on the changed property: whether the step can be invoked, the circular progress state
    /// of the indicator and the pseudo-classes of the item brush overrides.
    /// An override must call the base member; otherwise the owner is not notified.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsItemClickableProperty || change.Property == IsEffectivelyEnabledProperty)
        {
            UpdateCanInvoke();
        }

        if (change.Property == PercentProperty ||
            change.Property == TypeProperty ||
            change.Property == IconProperty ||
            change.Property == IsCurrentProperty ||
            change.Property == EffectiveStatusProperty)
        {
            UpdateProgressState();
        }

        if (change.Property == ItemHeaderForegroundProperty)
        {
            PseudoClasses.Set(
                StepsItemPseudoClass.ItemHeaderForegroundOverride,
                ItemHeaderForeground is not null);
        }
        else if (change.Property == ItemSubHeaderForegroundProperty)
        {
            PseudoClasses.Set(
                StepsItemPseudoClass.ItemSubHeaderForegroundOverride,
                ItemSubHeaderForeground is not null);
        }
        else if (change.Property == ItemRailBackgroundProperty)
        {
            PseudoClasses.Set(
                StepsItemPseudoClass.ItemRailBackgroundOverride,
                ItemRailBackground is not null);
        }
    }

    /// <summary>
    /// Captures a left press on an interactive step so that release outside can cancel the request.
    /// </summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (CanInvoke && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            e.Pointer.Capture(this);
            e.PreventGestureRecognition();
            e.Handled = true;
        }
    }

    /// <summary>
    /// Calls the base member, then ends a press that captured the pointer: it releases the capture and marks the
    /// release handled. When the press started with the left button, the pointer is still inside the step and
    /// the step can still be invoked, it asks the owner to make this step current. A release of a pointer that
    /// the step did not capture is ignored.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (!ReferenceEquals(e.Pointer.Captured, this))
        {
            return;
        }

        var invoke = e.InitialPressMouseButton == MouseButton.Left &&
                     new Rect(Bounds.Size).Contains(e.GetPosition(this));
        e.Pointer.Capture(null);
        e.Handled = true;

        if (invoke)
        {
            InvokeFromPointer(e);
        }
    }

    /// <summary>
    /// Marks Enter and Space as handled before the base member is called when the step can be invoked. The request
    /// to change the current step is made in <see cref="OnKeyUp" />, not here.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (CanInvoke && e.Key is Key.Enter or Key.Space)
        {
            e.Handled = true;
        }

        base.OnKeyDown(e);
    }

    /// <summary>
    /// Asks the owner to make this step current when Enter or Space is released and the step can be invoked, and
    /// marks the key as handled before the base member is called.
    /// </summary>
    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (CanInvoke && Owner is Steps owner && e.Key is Key.Enter or Key.Space)
        {
            owner.RequestCurrentChange(this);
            _indicator?.PlayInteractionEffect(InteractionEffectInputSource.Keyboard, null);
            e.Handled = true;
        }

        base.OnKeyUp(e);
    }

    private void UpdateCanInvoke()
    {
        CanInvoke = !_isCollapsed && Owner is Steps && IsItemClickable && IsEffectivelyEnabled;
    }

    private void InvokeFromPointer(PointerReleasedEventArgs args)
    {
        if (!CanInvoke || Owner is not Steps owner)
        {
            return;
        }

        owner.RequestCurrentChange(this);
        if (_indicator is { } indicator)
        {
            indicator.PlayInteractionEffect(InteractionEffectInputSource.Pointer, args.GetPosition(indicator));
        }
    }

    private void UpdateProgressState()
    {
        IsProgressFrameReserved = Percent.HasValue && Type is StepsType.Default or StepsType.Navigation;
        IsProgressVisible = IsProgressFrameReserved &&
                            IsCurrent &&
                            EffectiveStatus == StepsStatus.Process &&
                            Icon is null;
    }
}

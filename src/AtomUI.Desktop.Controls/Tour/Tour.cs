using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using ItemCollection = AtomUI.Collections.ItemCollection;

/// <summary>
/// The visual style of a <see cref="Tour" />. Set it for the whole tour with <see cref="Tour.StyleType" /> or
/// for one step with <see cref="ITourStepOption.StyleType" />.
/// </summary>
public enum TourStyleType
{
    /// <summary>
    /// The standard look: the step card uses the elevated background color of the theme.
    /// </summary>
    Default,
    /// <summary>
    /// The emphasized look: the step card uses the primary color as its background and light text, and the
    /// indicator and the buttons of the card follow that color.
    /// </summary>
    Primary,
}

/// <summary>
/// A guided tour that leads through a list of steps. Each step points at a target control: a mask dims the
/// surrounding area, leaves the target uncovered and shows a card next to it. The steps are the content of
/// the control or come from <see cref="StepsSource" />, and <see cref="IsOpen" /> controls whether the tour
/// is shown.
/// </summary>
public partial class Tour : TemplatedControl, IMotionAwareControl, ISemanticPartCrossRootProvider
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="StepsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable<ITourStepOption>?> StepsSourceProperty =
        AvaloniaProperty.Register<Tour, IEnumerable<ITourStepOption>?>(nameof(StepsSource));

    /// <summary>
    /// Identifies the <see cref="ItemTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<Tour, IDataTemplate?>(nameof(ItemTemplate));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Tour>();

    /// <summary>
    /// Identifies the <see cref="IsArrowVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsArrowVisibleProperty =
        AvaloniaProperty.Register<Tour, bool>(nameof(IsArrowVisible), true);

    /// <summary>
    /// Identifies the <see cref="IsPointAtCenter" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPointAtCenterProperty =
        AvaloniaProperty.Register<Tour, bool>(nameof(IsPointAtCenter), false);

    /// <summary>
    /// Identifies the <see cref="CloseIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<IIconTemplate?> CloseIconProperty =
        AvaloniaProperty.Register<Tour, IIconTemplate?>(nameof(CloseIcon));

    /// <summary>
    /// Identifies the <see cref="IsTargetInteractionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTargetInteractionEnabledProperty =
        AvaloniaProperty.Register<Tour, bool>(nameof(IsTargetInteractionEnabled), true);

    /// <summary>
    /// Identifies the <see cref="GapOffsetX" /> property.
    /// </summary>
    public static readonly StyledProperty<double> GapOffsetXProperty =
        AvaloniaProperty.Register<Tour, double>(nameof(GapOffsetX), 6, validate: IsValidGap);

    /// <summary>
    /// Identifies the <see cref="GapOffsetY" /> property.
    /// </summary>
    public static readonly StyledProperty<double> GapOffsetYProperty =
        AvaloniaProperty.Register<Tour, double>(nameof(GapOffsetY), 6, validate: IsValidGap);

    /// <summary>
    /// Identifies the <see cref="GapRadius" /> property.
    /// </summary>
    public static readonly StyledProperty<double> GapRadiusProperty =
        AvaloniaProperty.Register<Tour, double>(nameof(GapRadius), 2, validate: IsValidGap);

    /// <summary>
    /// Identifies the <see cref="Placement" /> property.
    /// </summary>
    public static readonly StyledProperty<TourPlacementMode> PlacementProperty =
        AvaloniaProperty.Register<Tour, TourPlacementMode>(nameof(Placement));

    /// <summary>
    /// Identifies the <see cref="IsMaskVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMaskVisibleProperty =
        AvaloniaProperty.Register<Tour, bool>(nameof(IsMaskVisible), true);

    /// <summary>
    /// Identifies the <see cref="MaskColor" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> MaskColorProperty =
        AvaloniaProperty.Register<Tour, IBrush?>(nameof(MaskColor));

    /// <summary>
    /// Identifies the <see cref="StyleType" /> property.
    /// </summary>
    public static readonly StyledProperty<TourStyleType> StyleTypeProperty =
        AvaloniaProperty.Register<Tour, TourStyleType>(nameof(StyleType));

    /// <summary>
    /// Identifies the <see cref="IsScrollIntoViewEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsScrollIntoViewEnabledProperty =
        AvaloniaProperty.Register<Tour, bool>(nameof(IsScrollIntoViewEnabled), true);

    /// <summary>
    /// Identifies the <see cref="IsOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<Tour, bool>(
            nameof(IsOpen),
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Identifies the <see cref="CurrentIndex" /> property.
    /// </summary>
    public static readonly StyledProperty<int> CurrentIndexProperty =
        AvaloniaProperty.Register<Tour, int>(nameof(CurrentIndex), 0,
            defaultBindingMode: BindingMode.TwoWay,
            coerce: static (sender, index) => ((Tour)sender).NormalizeIndex(index));

    /// <summary>
    /// Identifies the <see cref="StepCount" /> property.
    /// </summary>
    public static readonly DirectProperty<Tour, int> StepCountProperty =
        AvaloniaProperty.RegisterDirect<Tour, int>(nameof(StepCount), o => o.StepCount);

    /// <summary>
    /// Identifies the <see cref="Indicator" /> property.
    /// </summary>
    public static readonly StyledProperty<TourIndicator?> IndicatorProperty =
        AvaloniaProperty.Register<Tour, TourIndicator?>(nameof(Indicator));

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Popup.IsPopupPinnedOpenProperty.AddOwner<Tour>();

    /// <summary>
    /// Data for the tour. Replacing an existing source closes the tour and resets its index.
    /// A list that implements INotifyCollectionChanged supports live edits. Clearing the source restores direct steps.
    /// </summary>
    public IEnumerable<ITourStepOption>? StepsSource
    {
        get => GetValue(StepsSourceProperty);
        set => SetValue(StepsSourceProperty, value);
    }

    /// <summary>
    /// Template for the description area of data steps. It receives the original item. With no template,
    /// the step uses its description and description template. A declared TourStep keeps its own content.
    /// </summary>
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// Whether changes are animated, such as the mask cutout moving to the target of the next step. The value is
    /// passed on to the step cards and the indicator. The theme sets it from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Whether the popup shows an arrow that points at the target of the current step. A step overrides it with
    /// <see cref="ITourStepOption.IsArrowVisible" />; a step that has no target shows no arrow.
    /// </summary>
    public bool IsArrowVisible
    {
        get => GetValue(IsArrowVisibleProperty);
        set => SetValue(IsArrowVisibleProperty, value);
    }

    /// <summary>
    /// Whether an edge-aligned arrow points at the target center. Defaults to false.
    /// A non-null step setting takes precedence.
    /// </summary>
    public bool IsPointAtCenter
    {
        get => GetValue(IsPointAtCenterProperty);
        set => SetValue(IsPointAtCenterProperty, value);
    }

    /// <summary>
    /// The icon of the close button in the step card. The theme sets the <c>CloseOutlined</c> icon.
    /// </summary>
    public IIconTemplate? CloseIcon
    {
        get => GetValue(CloseIconProperty);
        set => SetValue(CloseIconProperty, value);
    }

    /// <summary>
    /// Whether pointer input can reach the target through the mask opening. The default is true.
    /// A tour without a mask leaves the underlying page interactive.
    /// </summary>
    public bool IsTargetInteractionEnabled
    {
        get => GetValue(IsTargetInteractionEnabledProperty);
        set => SetValue(IsTargetInteractionEnabledProperty, value);
    }

    /// <summary>
    /// The horizontal distance between the target of the current step and the edge of the mask cutout around it,
    /// in device-independent units. For a step placed to the left or right of its target it also sets the gap
    /// between the popup and the target.
    /// </summary>
    public double GapOffsetX
    {
        get => GetValue(GapOffsetXProperty);
        set => SetValue(GapOffsetXProperty, value);
    }

    /// <summary>
    /// The vertical distance between the target of the current step and the edge of the mask cutout around it, in
    /// device-independent units. For a step placed above or below its target it also sets the gap between the
    /// popup and the target.
    /// </summary>
    public double GapOffsetY
    {
        get => GetValue(GapOffsetYProperty);
        set => SetValue(GapOffsetYProperty, value);
    }

    /// <summary>
    /// The corner radius of the mask cutout around the target of the current step, in device-independent units.
    /// </summary>
    public double GapRadius
    {
        get => GetValue(GapRadiusProperty);
        set => SetValue(GapRadiusProperty, value);
    }

    /// <summary>
    /// Where the popup is placed relative to the target of a step. It is the default for every step; a step
    /// overrides it with <see cref="ITourStepOption.Placement" />. A step that has no target is placed with
    /// <see cref="TourPlacementMode.Center" />. The theme sets <see cref="TourPlacementMode.Bottom" />.
    /// </summary>
    public TourPlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>
    /// Whether the mask covers the area around the target of the current step. A step overrides it with
    /// <see cref="ITourStepOption.IsMaskVisible" />. Without the mask the popup is still shown.
    /// </summary>
    public bool IsMaskVisible
    {
        get => GetValue(IsMaskVisibleProperty);
        set => SetValue(IsMaskVisibleProperty, value);
    }

    /// <summary>
    /// The brush that paints the mask. A step overrides it with <see cref="ITourStepOption.MaskColor" />. The
    /// theme sets the <c>ColorBgMask</c> token; a <see langword="null" /> value leaves the mask layer without a
    /// brush.
    /// </summary>
    public IBrush? MaskColor
    {
        get => GetValue(MaskColorProperty);
        set => SetValue(MaskColorProperty, value);
    }

    /// <summary>
    /// The visual style of the tour. A step overrides it with <see cref="ITourStepOption.StyleType" />.
    /// </summary>
    public TourStyleType StyleType
    {
        get => GetValue(StyleTypeProperty);
        set => SetValue(StyleTypeProperty, value);
    }

    /// <summary>
    /// Whether opening or changing steps brings the target into view. Defaults to true.
    /// A non-null step setting takes precedence.
    /// </summary>
    public bool IsScrollIntoViewEnabled
    {
        get => GetValue(IsScrollIntoViewEnabledProperty);
        set => SetValue(IsScrollIntoViewEnabledProperty, value);
    }

    /// <summary>
    /// Requests an open tour at the current index. The request can precede loading or adding the first step.
    /// Closing resets the index. A pinned tour ignores ordinary close requests. Binds two-way by default.
    /// </summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>
    /// Zero-based step to show. The index is clamped to the available steps and reads as -1 for an empty tour.
    /// The default binding mode is two-way. Closing a tour returns to its first step.
    /// </summary>
    public int CurrentIndex
    {
        get => GetValue(CurrentIndexProperty);
        set => SetValue(CurrentIndexProperty, value);
    }

    private int _stepCount;
    /// <summary>
    /// The number of steps in <see cref="Steps" />. It is read-only and is passed on to the
    /// <see cref="Indicator" />.
    /// </summary>
    public int StepCount
    {
        get => _stepCount;
        private set => SetAndRaise(StepCountProperty, ref _stepCount, value);
    }

    /// <summary>
    /// The control that shows the position of the current step. When no indicator is set when the control is
    /// initialized, a <c>DefaultTourIndicator</c> is created. The tour keeps the step count, the active index,
    /// the style and the motion switch of the indicator in sync with its own state.
    /// </summary>
    public TourIndicator? Indicator
    {
        get => GetValue(IndicatorProperty);
        set => SetValue(IndicatorProperty, value);
    }

    /// <summary>
    /// Keeps the tour open so that its popup can be inspected, as Gallery semantic previews do. While it is
    /// <see langword="true" />, the tour opens when the control is loaded or when the property becomes
    /// <see langword="true" />, and neither setting <see cref="IsOpen" /> to <see langword="false" />,
    /// <see cref="HideTour" /> nor the close button closes it. Detaching the control from the visual tree still
    /// closes the tour.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    /// <summary>
    /// The steps of the tour, set as the content of the control or in code. Put <c>TourStep</c> instances here
    /// or any object that implements <see cref="ITourStepOption" />. Assigning <see cref="StepsSource" />
    /// replaces the content of this collection.
    /// </summary>
    [Content]
    public IList Steps => _steps;

    /// <summary>
    /// Controls that the step card shows in its footer in front of the built-in navigation buttons. Each item
    /// must be a <see cref="Control" />. An item that implements <see cref="ITourAction" /> receives this tour
    /// through its <c>NotifyAttached</c> method before it is shown.
    /// </summary>
    public Avalonia.Collections.AvaloniaList<Control> CustomActions { get; } = new();

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised after navigation to a different index in an open tour, including programmatic navigation.
    /// Opening and resetting on close do not raise this event.
    /// </summary>
    public event EventHandler? StepChanged;

    /// <summary>
    /// Raised once when the user accepts the final step, before the tour closes.
    /// </summary>
    public event EventHandler? Finished;

    /// <summary>
    /// Raised after a displayed tour has closed and its index has been reset.
    /// </summary>
    public event EventHandler? Closed;

    /// <inheritdoc />
    public event EventHandler? CrossRootsChanged;

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> PopupMarginToAnchorProperty =
        AvaloniaProperty.Register<Tour, double>(nameof(PopupMarginToAnchor));

    internal static readonly StyledProperty<ArrowPosition> ArrowPositionProperty =
        ArrowDecoratedBox.ArrowPositionProperty.AddOwner<Tour>();

    internal static readonly DirectProperty<Tour, TourStyleType> CurrentStyleTypeProperty =
        AvaloniaProperty.RegisterDirect<Tour, TourStyleType>(nameof(CurrentStyleType), o => o.CurrentStyleType);

    internal static readonly DirectProperty<Tour, bool> CurrentArrowVisibleProperty =
        AvaloniaProperty.RegisterDirect<Tour, bool>(nameof(CurrentArrowVisible), o => o.CurrentArrowVisible);

    internal static readonly DirectProperty<Tour, bool> IsPinActiveProperty =
        AvaloniaProperty.RegisterDirect<Tour, bool>(nameof(IsPinActive), o => o.IsPinActive);

    internal double PopupMarginToAnchor
    {
        get => GetValue(PopupMarginToAnchorProperty);
        set => SetValue(PopupMarginToAnchorProperty, value);
    }

    internal ArrowPosition ArrowPosition
    {
        get => GetValue(ArrowPositionProperty);
        set => SetValue(ArrowPositionProperty, value);
    }

    private TourStyleType _currentStyleType;

    internal TourStyleType CurrentStyleType
    {
        get => _currentStyleType;
        private set => SetAndRaise(CurrentStyleTypeProperty, ref _currentStyleType, value);
    }

    private bool _currentArrowVisible;

    internal bool CurrentArrowVisible
    {
        get => _currentArrowVisible;
        private set => SetAndRaise(CurrentArrowVisibleProperty, ref _currentArrowVisible, value);
    }

    private bool _isPinActive;

    internal bool IsPinActive
    {
        get => _isPinActive;
        private set => SetAndRaise(IsPinActiveProperty, ref _isPinActive, value);
    }

    #endregion

    private readonly StepCollection _steps;
    private Popup? _popup;
    private TourStepsView? _stepsView;
    private TourLayer? _layer;
    private Control? _target;
    private ITourStepOption? _activeStep;
    private TopLevel? _host;
    private IInputElement? _previousFocus;

    /// <summary>
    /// Creates an empty tour. Its own collections remain editable while it is detached.
    /// </summary>
    public Tour()
    {
        _steps = new StepCollection(this);
        CustomActions.CollectionChanged += HandleCustomActionsChanged;
        CoerceValue(CurrentIndexProperty);
    }

    /// <summary>
    /// Requests the current step, waiting for a loaded template and at least one step.
    /// </summary>
    public void ShowTour() => SetCurrentValue(IsOpenProperty, true);

    /// <summary>
    /// Closes the tour and returns to the first step unless pinned.
    /// </summary>
    public void HideTour()
    {
        if (!IsPopupPinnedOpen)
        {
            SetCurrentValue(IsOpenProperty, false);
        }
    }

    /// <summary>
    /// Returns to the first step and closes an unpinned tour.
    /// </summary>
    public void ResetState()
    {
        HideTour();
        SetCurrentValue(CurrentIndexProperty, 0);
    }

    /// <inheritdoc />
    public IReadOnlyList<Visual> GetCrossRoots() =>
        _layer is { IsVisible: true } layer ? new Visual[] { layer } : Array.Empty<Visual>();

    /// <summary>
    /// Supplies the default indicator if none was provided. Overrides must call the base member.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (Indicator is null)
        {
            SetCurrentValue(IndicatorProperty, new DefaultTourIndicator());
        }
        UpdateIndicator();
    }

    /// <summary>
    /// Retires the old host before detaching its template closes the popup. The open request belongs
    /// to this control and is replayed by the next template. Overrides must call the base member.
    /// </summary>
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        ReleasePresentation();
        base.OnTemplateChanged(e);
    }

    /// <summary>
    /// Releases the previous popup and presents the requested step in the new template.
    /// Overrides must call the base member.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleasePresentation();
        if (_popup is not null)
        {
            _popup.PositionFlipped -= HandlePositionFlipped;
            _popup.Closed -= HandlePopupClosed;
        }
        _stepsView?.ReleaseItems();
        base.OnApplyTemplate(e);
        _popup     = e.NameScope.Find<Popup>("PART_Popup");
        _stepsView = e.NameScope.Find<TourStepsView>("StepsView");
        if (_popup is not null)
        {
            _popup.PositionFlipped += HandlePositionFlipped;
            _popup.Closed += HandlePopupClosed;
        }
        Present();
    }

    /// <summary>
    /// Honors a pending open request and the initial index. Overrides must call the base member.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (IsPopupPinnedOpen && !IsOpen)
        {
            ShowTour();
        }
        else
        {
            Present();
        }
    }

    /// <summary>
    /// Releases the popup, target and mask even when pinned. Overrides must call the base member.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        EndPresentation();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Applies the effective step options when the source, index or owner settings change.
    /// Overrides must call the base member.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == StepsSourceProperty)
        {
            if (change.OldValue is not null || Steps.Count != 0)
            {
                ResetState();
            }
            if (!Steps.IsReadOnly)
            {
                Steps.Clear();
            }
            _steps.SetItemsSource(StepsSource);
            UpdateSteps();
        }
        else if (property == IsOpenProperty)
        {
            if (IsOpen)
            {
                Present();
            }
            else if (IsPinActive)
            {
                ShowTour();
            }
            else
            {
                EndPresentation();
            }
        }
        else if (property == IsPopupPinnedOpenProperty)
        {
            IsPinActive = IsPopupPinnedOpen && _layer is not null;
            if (IsPopupPinnedOpen)
            {
                ShowTour();
            }
        }
        else if (property == CurrentIndexProperty)
        {
            var previous = _activeStep;
            Present();
            if (previous is not null && _activeStep is not null)
            {
                StepChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        else if (property == IndicatorProperty)
        {
            UpdateIndicator();
        }
        else if (property == GapOffsetXProperty || property == GapOffsetYProperty ||
                 property == GapRadiusProperty || property == PopupMarginToAnchorProperty ||
                 property == MaskColorProperty || property == IsMaskVisibleProperty ||
                 property == IsTargetInteractionEnabledProperty || property == StyleTypeProperty ||
                 property == IsArrowVisibleProperty || property == IsPointAtCenterProperty ||
                 property == IsScrollIntoViewEnabledProperty || property == PlacementProperty ||
                 property == IsMotionEnabledProperty || property == CloseIconProperty ||
                 property == ItemTemplateProperty)
        {
            Present();
        }
    }

    #region 内部协作 API

    internal void Navigate(TourStepNavType action)
    {
        if (_activeStep is null)
        {
            return;
        }
        var hadFocus = _stepsView?.IsKeyboardFocusWithin == true;
        switch (action)
        {
            case TourStepNavType.Previous when CurrentIndex > 0:
                SetCurrentValue(CurrentIndexProperty, CurrentIndex - 1);
                break;
            case TourStepNavType.Next when CurrentIndex + 1 < StepCount:
                SetCurrentValue(CurrentIndexProperty, CurrentIndex + 1);
                break;
            case TourStepNavType.Finished when !IsPopupPinnedOpen && CurrentIndex == StepCount - 1:
                Finished?.Invoke(this, EventArgs.Empty);
                HideTour();
                return;
        }
        if (hadFocus && IsOpen && _stepsView is { } view)
        {
            view.FocusNavigation();
        }
    }

    #endregion

    private static bool IsValidGap(double value) => double.IsFinite(value) && value >= 0;

    private int NormalizeIndex(int index) => StepCount == 0 ? -1 : Math.Clamp(index, 0, StepCount - 1);

    private void UpdateSteps()
    {
        StepCount = Steps.Count;
        if (StepCount == 0)
        {
            if (_activeStep is not null)
            {
                EndPresentation();
            }
            _stepsView?.ClearCurrent();
        }

        var index = CurrentIndex;
        if (_activeStep is not null && (index < 0 || index >= StepCount || !ReferenceEquals(Steps[index], _activeStep)))
        {
            var retained = NormalizeIndex(index);
            for (var i = 0; i < StepCount; ++i)
            {
                if (ReferenceEquals(Steps[i], _activeStep))
                {
                    retained = i;
                    break;
                }
            }
            SetCurrentValue(CurrentIndexProperty, retained);
        }
        else
        {
            CoerceValue(CurrentIndexProperty);
        }
        if (index == CurrentIndex)
        {
            Present();
        }
    }

    private void HandleCustomActionsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _stepsView?.UpdateActions();
    }

    private void UpdateIndicator()
    {
        // The indicator is supplied by the caller and can be replaced independently of the template.
        // Project values without leaving a binding from a retired indicator back to this tour.
        if (Indicator is { } indicator)
        {
            indicator.SetCurrentValue(TourIndicator.StepCountProperty, StepCount);
            indicator.SetCurrentValue(TourIndicator.ActiveIndexProperty, CurrentIndex);
            indicator.SetCurrentValue(TourIndicator.StyleTypeProperty, CurrentStyleType);
            indicator.SetCurrentValue(TourIndicator.IsMotionEnabledProperty, IsMotionEnabled);
        }
    }

    private void Present()
    {
        if (!IsOpen || !IsLoaded || _popup is null || _stepsView is null ||
            CurrentIndex < 0 || CurrentIndex >= Steps.Count)
        {
            UpdateIndicator();
            return;
        }

        if (Steps[CurrentIndex] is not ITourStepOption step)
        {
            throw new InvalidOperationException("Each tour step must implement ITourStepOption.");
        }

        var target = step.Target;
        var host = TopLevel.GetTopLevel(this);
        if (host is null || !IsEffectivelyEnabled || !IsEffectivelyVisible ||
            (target is not null && (!target.IsEffectivelyVisible || TopLevel.GetTopLevel(target) != host)))
        {
            EndPresentation();
            return;
        }

        var opening = _layer is null;
        if (opening)
        {
            var layer = TourLayer.GetTourLayer(this);
            if (layer is null)
            {
                return;
            }
            if (layer.Parent is Tour previous && previous != this)
            {
                previous.EndPresentation();
            }
            _host = host;
            host.SizeChanged += HandleHostSizeChanged;
            UpdateAvailableWidth(host);
            _previousFocus = host.FocusManager?.GetFocusedElement();
            host.AddHandler(KeyDownEvent, HandleHostKeyDown, RoutingStrategies.Bubble);
            _layer = layer;
            layer.Attach(this);
        }

        var stepChanged = !ReferenceEquals(step, _activeStep);
        ObserveStep(step);
        var targetChanged = !ReferenceEquals(target, _target);
        ObserveTarget(target);
        if ((stepChanged || targetChanged) && (step.IsScrollIntoViewEnabled ?? IsScrollIntoViewEnabled))
        {
            target?.BringIntoView();
        }

        CurrentStyleType = step.StyleType ?? StyleType;
        UpdateIndicator();
        _stepsView.Present(this, step);
        if (_layer is not { } activeLayer || !ReferenceEquals(_activeStep, step))
        {
            return;
        }

        // BringIntoView changes the scroll offset before layout moves the target. Popup closes immediately
        // when given an off-screen anchor. Use its centered presentation until the target enters the viewport.
        ConfigurePlacement(_popup, step, VisibleTarget());
        if (!ReferenceEquals(activeLayer, _layer))
        {
            return;
        }
        UpdateMask(activeLayer, step);
        IsPinActive = IsPopupPinnedOpen;
        if (opening && ReferenceEquals(activeLayer, _layer))
        {
            _popup.IsOpen = true;
            if (!IsPopupPinnedOpen && _popup.IsOpen)
            {
                _stepsView.FocusNavigation();
            }
        }
    }

    private void ObserveStep(ITourStepOption? step)
    {
        if (ReferenceEquals(step, _activeStep))
        {
            return;
        }
        if (_activeStep is INotifyPropertyChanged old)
        {
            old.PropertyChanged -= HandleStepChanged;
        }
        _activeStep = step;
        if (step is INotifyPropertyChanged current)
        {
            current.PropertyChanged += HandleStepChanged;
        }
    }

    private void HandleStepChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not TourStep || e.PropertyName is nameof(TourStep.Target) or nameof(TourStep.Placement)
            or nameof(TourStep.StyleType) or nameof(TourStep.IsMaskVisible) or nameof(TourStep.IsArrowVisible)
            or nameof(TourStep.IsPointAtCenter) or nameof(TourStep.IsTargetInteractionEnabled)
            or nameof(TourStep.IsScrollIntoViewEnabled) or nameof(TourStep.CloseIcon) or nameof(TourStep.MaskColor))
        {
            Present();
        }
    }

    private void ObserveTarget(Control? target)
    {
        if (ReferenceEquals(target, _target))
        {
            return;
        }
        if (_target is not null)
        {
            _target.LayoutUpdated -= HandleTargetLayoutUpdated;
            _target.DetachedFromVisualTree -= HandleTargetDetached;
        }
        _target = target;
        if (target is not null)
        {
            target.LayoutUpdated += HandleTargetLayoutUpdated;
            target.DetachedFromVisualTree += HandleTargetDetached;
        }
    }

    private void HandleTargetDetached(object? sender, VisualTreeAttachmentEventArgs e) => EndPresentation();

    private Control? VisibleTarget()
    {
        if (_target is { } target && target.GetTransformedBounds() is { } bounds &&
            bounds.Bounds.TransformToAABB(bounds.Transform).Intersects(bounds.Clip))
        {
            return target;
        }
        return null;
    }

    private void HandleTargetLayoutUpdated(object? sender, EventArgs e)
    {
        if (_target is { IsEffectivelyVisible: false } || !IsEffectivelyVisible)
        {
            EndPresentation();
        }
        else if (_popup is { } popup && _activeStep is { } step)
        {
            var target = VisibleTarget();
            if (popup.PlacementTarget != (target ?? _host))
            {
                ConfigurePlacement(popup, step, target);
            }
            if (_layer is { IsVisible: true } layer)
            {
                UpdateTargetRegion(layer);
            }
        }
    }

    private void UpdateMask(TourLayer layer, ITourStepOption step)
    {
        var visible = step.IsMaskVisible ?? IsMaskVisible;
        var changed = visible != layer.IsVisible;
        layer.IsTargetInteractionEnabled = step.IsTargetInteractionEnabled ?? IsTargetInteractionEnabled;
        layer.IsVisible = visible;
        layer.SetCurrentValue(TourLayer.BackgroundProperty, step.MaskColor ?? MaskColor);
        layer.TargetRegionCornerRadius = GapRadius;
        UpdateTargetRegion(layer);
        layer.IsMotionEnabled = visible && IsMotionEnabled;
        if (changed)
        {
            CrossRootsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void UpdateTargetRegion(TourLayer layer)
    {
        var region = default(Rect);
        if (_target is { } target && target.GetTransformedBounds() is { } bounds &&
            layer.GetTransformedBounds() is { } mask && mask.Transform.TryInvert(out var inverse))
        {
            var visible = bounds.Bounds.TransformToAABB(bounds.Transform).Intersect(bounds.Clip);
            if (visible.Width > 0 && visible.Height > 0)
            {
                region = visible.TransformToAABB(inverse).Inflate(new Thickness(GapOffsetX, GapOffsetY));
            }
        }
        layer.SetRegion(region);
    }

    private void HandleHostSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (sender is TopLevel host)
        {
            UpdateAvailableWidth(host);
        }
    }

    private void UpdateAvailableWidth(TopLevel host)
    {
        if (_popup is { } popup)
        {
            popup.MaxWidth = Math.Max(0, host.ClientSize.Width - 2 * PopupMarginToAnchor);
        }
    }

    private void HandleHostKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && !IsPopupPinnedOpen)
        {
            e.Handled = true;
            HideTour();
        }
    }

    private void HandlePopupClosed(object? sender, EventArgs e)
    {
        if (_layer is not null)
        {
            EndPresentation();
        }
    }

    private void EndPresentation()
    {
        var wasOpen = _layer is not null;
        ReleasePresentation();
        if (IsOpen)
        {
            SetCurrentValue(IsOpenProperty, false);
        }
        if (wasOpen)
        {
            SetCurrentValue(CurrentIndexProperty, 0);
            Closed?.Invoke(this, EventArgs.Empty);
        }
    }

    private void ReleasePresentation()
    {
        if (_layer is not { } layer)
        {
            return;
        }
        _layer = null;
        IsPinActive = false;
        ObserveStep(null);
        ObserveTarget(null);
        var restoreFocus = _stepsView?.IsKeyboardFocusWithin == true;
        if (_host is { } host)
        {
            host.SizeChanged -= HandleHostSizeChanged;
            host.RemoveHandler(KeyDownEvent, HandleHostKeyDown);
        }
        _host = null;
        _popup?.CloseForLifecycle();
        if (_popup is not null)
        {
            _popup.PlacementTarget = null;
        }
        var visible = layer.IsVisible;
        layer.Release(this);
        if (restoreFocus)
        {
            _previousFocus?.Focus();
        }
        _previousFocus = null;
        if (visible)
        {
            CrossRootsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void HandlePositionFlipped(object? sender, PopupFlippedEventArgs args)
    {
        if (_popup?.RequestedPlacement is { } placement)
        {
            SetArrowPosition(placement, args.HorizontalFlipped, args.VerticalFlipped);
        }
    }

    private void SetArrowPosition(PlacementMode placement, bool horizontal, bool vertical)
    {
        if (PopupUtils.CalculateArrowPosition(placement, null, null) is { } arrow)
        {
            ArrowPosition = ArrowPositionUtils.FlipArrowPosition(arrow, horizontal, vertical);
        }
    }

    private void ConfigurePlacement(Popup popup, ITourStepOption step, Control? target)
    {
        var placement = target is null ? TourPlacementMode.Center : step.Placement ?? Placement;
        var requested = GetPopupPlacement(placement);
        var gap = placement switch
        {
            TourPlacementMode.Center => 0,
            TourPlacementMode.Left or TourPlacementMode.LeftTop or TourPlacementMode.LeftBottom
                or TourPlacementMode.Right or TourPlacementMode.RightTop or TourPlacementMode.RightBottom => GapOffsetX,
            _ => GapOffsetY
        };
        var center = step.IsPointAtCenter ?? IsPointAtCenter;
        var arrow = placement != TourPlacementMode.Center && (step.IsArrowVisible ?? IsArrowVisible);
        var arrowChanged = popup.IsPointAtCenter != center || CurrentArrowVisible != arrow;
        CurrentArrowVisible = arrow;
        popup.IsPointAtCenter = center;
        popup.MarginToAnchor = PopupMarginToAnchor + gap;
        SetArrowPosition(requested, popup.IsHorizontalFlipped, popup.IsVerticalFlipped);
        popup.RequestedPlacement = requested;
        popup.PlacementTarget = target ?? _host;
        if (arrowChanged && popup.IsOpen)
        {
            popup.HandlePositionChange();
        }
    }

    private static PlacementMode GetPopupPlacement(TourPlacementMode placement)
    {
        return placement switch
        {
            TourPlacementMode.Left => PlacementMode.Left,
            TourPlacementMode.LeftTop => PlacementMode.LeftEdgeAlignedTop,
            TourPlacementMode.LeftBottom => PlacementMode.LeftEdgeAlignedBottom,
            TourPlacementMode.Right => PlacementMode.Right,
            TourPlacementMode.RightTop => PlacementMode.RightEdgeAlignedTop,
            TourPlacementMode.RightBottom => PlacementMode.RightEdgeAlignedBottom,
            TourPlacementMode.Top => PlacementMode.Top,
            TourPlacementMode.TopLeft => PlacementMode.TopEdgeAlignedLeft,
            TourPlacementMode.TopRight => PlacementMode.TopEdgeAlignedRight,
            TourPlacementMode.Bottom => PlacementMode.Bottom,
            TourPlacementMode.BottomLeft => PlacementMode.BottomEdgeAlignedLeft,
            TourPlacementMode.BottomRight => PlacementMode.BottomEdgeAlignedRight,
            TourPlacementMode.Center => PlacementMode.Center,
            _ => PlacementMode.Bottom
        };
    }

    // The items presenter must process an edit before an open request can create its panel. Otherwise
    // adding the first step realizes it from the initial snapshot and again from the same Add notification.
    private sealed class StepCollection(Tour owner) : ItemCollection
    {
        internal override void OnSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            base.OnSourceCollectionChanged(sender, e);
            owner.UpdateSteps();
        }
    }
}

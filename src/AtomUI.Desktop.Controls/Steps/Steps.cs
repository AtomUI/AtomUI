using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Desktop steps control: shows its items as a sequence of steps and marks the progress through them with
/// <see cref="Current" />. The form of the steps is chosen with <see cref="Type" /> and their direction with
/// <see cref="Orientation" />.
/// Each item is presented by a <see cref="StepsItem" /> container, and the appearance values set on the
/// control are forwarded to every step.
/// Activating a step does not change <see cref="Current" />: while <see cref="IsItemClickable" /> is
/// <see langword="true" />, the control raises <see cref="CurrentChangeRequested" /> and the application
/// decides whether to move <see cref="Current" />.
/// </summary>
public partial class Steps : AbstractSteps,
                              ISizeTypeAware,
                              IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the read-only <see cref="EffectiveOrientation" /> property.
    /// </summary>
    public static readonly DirectProperty<Steps, Orientation> EffectiveOrientationProperty =
        AvaloniaProperty.RegisterDirect<Steps, Orientation>(nameof(EffectiveOrientation), owner => owner.EffectiveOrientation);

    private Orientation _effectiveOrientation = Orientation.Horizontal;

    /// <summary>
    /// Gets the direction used by the panel and its items. Panel steps always run horizontally.
    /// Other types use the requested <see cref="AbstractSteps.Orientation" />.
    /// </summary>
    public Orientation EffectiveOrientation => _effectiveOrientation;

    /// <summary>
    /// Identifies the <see cref="Percent" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> PercentProperty =
        AvaloniaProperty.Register<Steps, double?>(nameof(Percent), coerce: CoercePercent);

    /// <summary>
    /// Identifies the <see cref="Type" /> property.
    /// </summary>
    public static readonly StyledProperty<StepsType> TypeProperty =
        AvaloniaProperty.Register<Steps, StepsType>(nameof(Type));

    /// <summary>
    /// Identifies the <see cref="PanelVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<StepsPanelVariant> PanelVariantProperty =
        AvaloniaProperty.Register<Steps, StepsPanelVariant>(nameof(PanelVariant), StepsPanelVariant.Filled);

    /// <summary>
    /// Identifies the <see cref="TitlePlacement" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> TitlePlacementProperty =
        AvaloniaProperty.Register<Steps, Orientation>(nameof(TitlePlacement), Orientation.Horizontal);

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<SizeType> SizeTypeProperty =
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<Steps>();

    /// <summary>
    /// Identifies the <see cref="IsItemClickable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsItemClickableProperty =
        AvaloniaProperty.Register<Steps, bool>(nameof(IsItemClickable));

    /// <summary>
    /// Identifies the <see cref="Offset" /> property.
    /// </summary>
    public static readonly StyledProperty<int> OffsetProperty =
        AvaloniaProperty.Register<Steps, int>(nameof(Offset), coerce: CoerceOffset);

    /// <summary>
    /// Identifies the <see cref="HorizontalContentAlignment" /> property.
    /// </summary>
    public static readonly StyledProperty<HorizontalAlignment> HorizontalContentAlignmentProperty =
        AvaloniaProperty.Register<Steps, HorizontalAlignment>(
            nameof(HorizontalContentAlignment),
            HorizontalAlignment.Center);

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Steps>();

    /// <summary>
    /// Identifies the <see cref="ItemHeaderForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> ItemHeaderForegroundProperty =
        AvaloniaProperty.Register<Steps, IBrush?>(nameof(ItemHeaderForeground));

    /// <summary>
    /// Identifies the <see cref="ItemSubHeaderForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> ItemSubHeaderForegroundProperty =
        AvaloniaProperty.Register<Steps, IBrush?>(nameof(ItemSubHeaderForeground));

    /// <summary>
    /// Identifies the <see cref="ItemRailBackground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> ItemRailBackgroundProperty =
        AvaloniaProperty.Register<Steps, IBrush?>(nameof(ItemRailBackground));

    /// <summary>
    /// Identifies the <see cref="BorderDashArray" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> BorderDashArrayProperty =
        AvaloniaProperty.Register<Steps, IReadOnlyList<double>?>(nameof(BorderDashArray));

    /// <summary>
    /// Identifies the <see cref="BorderDashOffset" /> property.
    /// </summary>
    public static readonly StyledProperty<double> BorderDashOffsetProperty =
        AvaloniaProperty.Register<Steps, double>(nameof(BorderDashOffset));

    /// <summary>
    /// Progress of the current step in percent, from 0 to 100, or <see langword="null" /> to show no progress.
    /// The value is forwarded to every step, but only the current step displays it, as an arc in the indicator
    /// while its status is <see cref="StepsStatus.Process" /> and the item has no icon, in the
    /// <see cref="StepsType.Default" /> and <see cref="StepsType.Navigation" /> forms.
    /// A value outside 0 to 100 is clamped to that range; a value that is NaN or infinite becomes
    /// <see langword="null" />.
    /// </summary>
    public double? Percent
    {
        get => GetValue(PercentProperty);
        set => SetValue(PercentProperty, value);
    }

    /// <summary>
    /// Form of the steps, for example a numbered indicator with a connector, a dot or arrow-shaped panels.
    /// The value is forwarded to every step and to the panel that arranges them.
    /// The default is <see cref="StepsType.Default" />.
    /// </summary>
    public StepsType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>
    /// Fill style of the step panels: filled with the color of their status, or outlined. It only applies in the
    /// <see cref="StepsType.Panel" /> form; the other forms ignore it.
    /// The default is <see cref="StepsPanelVariant.Filled" />.
    /// </summary>
    public StepsPanelVariant PanelVariant
    {
        get => GetValue(PanelVariantProperty);
        set => SetValue(PanelVariantProperty, value);
    }

    /// <summary>
    /// Placement of the title and the description of a step in relation to its indicator: beside the indicator, or
    /// below it, so that the indicator stands above the title.
    /// The value is forwarded to every step and to the panel that arranges them. The default is
    /// <see cref="Avalonia.Layout.Orientation.Horizontal" />.
    /// </summary>
    public Orientation TitlePlacement
    {
        get => GetValue(TitlePlacementProperty);
        set => SetValue(TitlePlacementProperty, value);
    }

    /// <summary>
    /// Preset size of the steps: <c>Large</c>, <c>Middle</c> or <c>Small</c>. The theme derives the size of the
    /// indicator and the layout of a step from it.
    /// The value is forwarded to every step. It does not inherit and the default is <c>Middle</c>.
    /// </summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Lets the user activate a step with the pointer or the keyboard while <see langword="true" />.
    /// Activating a step raises <see cref="CurrentChangeRequested" />; the control does not change
    /// <see cref="Current" /> itself, so the application sets it in the event handler.
    /// The value is forwarded to every step. The default is <see langword="false" />.
    /// </summary>
    public bool IsItemClickable
    {
        get => GetValue(IsItemClickableProperty);
        set => SetValue(IsItemClickableProperty, value);
    }

    /// <summary>
    /// Number of step widths of empty space to leave before the first step. It only applies in the
    /// <see cref="StepsType.Inline" /> form; the other forms ignore it.
    /// A negative value is treated as 0, which is also the default.
    /// </summary>
    public int Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    /// <summary>
    /// Horizontal placement of the steps inside the control when they do not fill its width: <c>Left</c>,
    /// <c>Center</c>, <c>Right</c>, or <c>Stretch</c> to make each step as wide as the control. The default is
    /// <c>Center</c>.
    /// </summary>
    public HorizontalAlignment HorizontalContentAlignment
    {
        get => GetValue(HorizontalContentAlignmentProperty);
        set => SetValue(HorizontalContentAlignmentProperty, value);
    }

    /// <summary>
    /// Lets the steps animate their state changes while <see langword="true" />; while it is
    /// <see langword="false" />, a change takes effect at once, without a transition.
    /// The value is forwarded to every step. The theme takes it from the <c>EnableMotion</c> token; a value set on
    /// the control replaces that, and without either it is <see langword="false" />.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Foreground of the title of every step. The value is forwarded to each step and replaces the foreground of
    /// its theme. <see langword="null" />, the default, leaves the foreground to the theme of the step.
    /// </summary>
    public IBrush? ItemHeaderForeground
    {
        get => GetValue(ItemHeaderForegroundProperty);
        set => SetValue(ItemHeaderForegroundProperty, value);
    }

    /// <summary>
    /// Foreground of the description (the sub-header) of every step. The value is forwarded to each step and
    /// replaces the foreground of its theme. <see langword="null" />, the default, leaves the foreground to the
    /// theme of the step.
    /// </summary>
    public IBrush? ItemSubHeaderForeground
    {
        get => GetValue(ItemSubHeaderForegroundProperty);
        set => SetValue(ItemSubHeaderForegroundProperty, value);
    }

    /// <summary>
    /// Background of the connector line of every step. The value is forwarded to each step and replaces the
    /// background of its theme. <see langword="null" />, the default, leaves the background to the theme of the
    /// step.
    /// </summary>
    public IBrush? ItemRailBackground
    {
        get => GetValue(ItemRailBackgroundProperty);
        set => SetValue(ItemRailBackgroundProperty, value);
    }

    /// <summary>
    /// Dash pattern of the border that the template draws around the control, as the alternating lengths of dashes
    /// and gaps. <see langword="null" />, the default, draws the border without dashes.
    /// </summary>
    public IReadOnlyList<double>? BorderDashArray
    {
        get => GetValue(BorderDashArrayProperty);
        set => SetValue(BorderDashArrayProperty, value);
    }

    /// <summary>
    /// Position within the dash pattern of <see cref="BorderDashArray" /> at which the border of the control
    /// starts. The default is 0, the start of the pattern.
    /// </summary>
    public double BorderDashOffset
    {
        get => GetValue(BorderDashOffsetProperty);
        set => SetValue(BorderDashOffsetProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when the user activates a step with the pointer or the keyboard while <see cref="IsItemClickable" />
    /// is <see langword="true" />. The event data carries the number of the activated step.
    /// The control does not change <see cref="Current" />: the handler decides whether to assign that number to
    /// <see cref="Current" />.
    /// No event is raised for the current step, or while the control or the step is disabled.
    /// </summary>
    public event EventHandler<StepsCurrentChangeRequestedEventArgs>? CurrentChangeRequested;

    #endregion

    #region 内部协作 API

    internal void RequestCurrentChange(StepsItem item)
    {
        if (!ReferenceEquals(item.Owner, this) ||
            !IsItemClickable ||
            !IsEffectivelyEnabled ||
            !item.CanInvoke ||
            item.StepNumber == Current)
        {
            return;
        }

        CurrentChangeRequested?.Invoke(
            this,
            new StepsCurrentChangeRequestedEventArgs(item.StepNumber));
    }

    #endregion

    // These properties share a registration with StepsItem. Preparation precedes logical insertion,
    // so the container cannot get its initial values through a ControlTheme ancestor binding.
    private static readonly AvaloniaProperty[] s_itemProperties =
    [
        TypeProperty, PanelVariantProperty, TitlePlacementProperty, SizeTypeProperty,
        IsItemClickableProperty, IsMotionEnabledProperty, PercentProperty,
        ItemHeaderForegroundProperty, ItemSubHeaderForegroundProperty, ItemRailBackgroundProperty
    ];

    static Steps()
    {
        AffectsMeasure<Steps>(
            TypeProperty,
            PanelVariantProperty,
            TitlePlacementProperty,
            SizeTypeProperty,
            OffsetProperty);
    }

    /// <summary>
    /// Creates a desktop step for a data item. Overrides must return a <see cref="StepsItem" />.
    /// </summary>
    protected override AbstractStepsItem CreateStepsItem() => new StepsItem();

    /// <summary>
    /// Returns whether an item needs a container from this control. An item that is itself a
    /// <see cref="StepsItem" /> is used as its own container; any other item gets one from
    /// <see cref="CreateStepsItem" />.
    /// An override must accept exactly the type that <see cref="CreateStepsItem" /> creates.
    /// </summary>
    /// <returns>
    /// <c>true</c> when <paramref name="item" /> is not a <see cref="StepsItem" />; otherwise <c>false</c>.
    /// </returns>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<StepsItem>(item, out recycleKey);
    }

    /// <summary>
    /// Applies the owner values before the container enters the logical tree. A generated step presents
    /// the data item in its content area using the item template supplied by the base items control.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="container" /> is not a <see cref="StepsItem" />.
    /// </exception>
    private protected override void PrepareStepContainer(AbstractStepsItem container, object? item, int index)
    {
        if (container is not StepsItem stepsItem)
        {
            throw new ArgumentOutOfRangeException(
                nameof(container),
                "The container type is incorrect, it must be type StepsItem.");
        }

        stepsItem.Classes.Add(StepsSemanticParts.ItemClass);
        stepsItem.Orientation = EffectiveOrientation;

        if (!ReferenceEquals(container, item))
        {
            // ItemsControl prepares HeaderTemplate and recreates data containers when ItemTemplate changes.
            stepsItem.ContentTemplate = stepsItem.HeaderTemplate;
            stepsItem.ClearValue(HeaderedContentControl.HeaderProperty);
            stepsItem.ClearValue(HeaderedContentControl.HeaderTemplateProperty);
        }

        foreach (var property in s_itemProperties)
        {
            stepsItem.SetValue(property, GetValue(property));
        }
    }

    /// <summary>
    /// Forwards each changed presentation value to the realized steps. Containers that have left this
    /// owner have no subscription to it and receive no further updates.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MaxCountProperty || change.Property == ItemCountProperty ||
            change.Property == CurrentProperty || change.Property == InitialProperty)
        {
            UpdateDisplayedSteps();
        }
        if (change.Property == TypeProperty)
        {
            OnOrientationChanged();
        }
        var property = change.Property;
        if (property == EffectiveOrientationProperty)
        {
            UpdateOrientationPseudoClasses(EffectiveOrientation);
            property = OrientationProperty;
        }
        else if (Array.IndexOf(s_itemProperties, property) < 0)
        {
            return;
        }

        var value = change.NewValue;
        foreach (var container in GetRealizedContainers())
        {
            if (container is StepsItem item && ReferenceEquals(item.Owner, this))
            {
                item.SetValue(property, value);
            }
        }
    }

    /// <summary>
    /// Applies to the step the status of the connector after it: the effective status of the next step, or
    /// <see cref="StepsStatus.Wait" /> behind the last step. The step then updates whether it can be invoked
    /// based on its owner and enabled state.
    /// </summary>
    private protected override void OnOrientationChanged()
    {
        var effective = Type == StepsType.Panel ? Orientation.Horizontal : Orientation;
        SetAndRaise(EffectiveOrientationProperty, ref _effectiveOrientation, effective);
    }

    /// <summary>
    /// Updates the connector to reflect the following step, or the waiting state at the end.
    /// </summary>
    private protected override void OnStepStateChanged(AbstractStepsItem item, int index)
    {
        var connectorStatus = index < ItemCount - 1 ? GetEffectiveStepStatus(index + 1) : StepsStatus.Wait;
        ApplyStepVisibility((StepsItem)item, index);
        ((StepsItem)item).ApplyDesktopConnectorStatus(connectorStatus);
    }

    /// <summary>
    /// Clears the local values supplied during preparation, keeping a direct item's content template.
    /// </summary>
    private protected override void OnStepDetached(AbstractStepsItem item, bool generatedContainer)
    {
        item.ClearValue(OrientationProperty);
        foreach (var property in s_itemProperties)
        {
            item.ClearValue(property);
        }
        if (generatedContainer)
        {
            item.ClearValue(ContentControl.ContentTemplateProperty);
        }
    }

    private static double? CoercePercent(AvaloniaObject sender, double? value)
    {
        if (!value.HasValue || !double.IsFinite(value.Value))
        {
            return null;
        }

        return Math.Clamp(value.Value, 0d, 100d);
    }

    private static int CoerceOffset(AvaloniaObject sender, int value)
    {
        return Math.Max(0, value);
    }
}

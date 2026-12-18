using System.Diagnostics;
using AtomUI.Animations;
using AtomUI.Controls.Primitives;
using AtomUI.Controls.Utils;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of one option of an <see cref="AbstractOptionButtonGroup" />, which must be its parent.
/// The button paints its background and border using the corners exposed by its position in the group.
/// A custom template can take over drawing by providing <c>PART_Frame</c>.
/// </summary>
[TemplatePart("PART_Frame", typeof(Control))]
public abstract class AbstractOptionButton : ToggleButton
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<AbstractOptionButton, PathIcon?>(nameof(Icon));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractOptionButton>();

    /// <summary>
    /// Identifies the <see cref="ButtonStyle" /> property.
    /// </summary>
    public static readonly StyledProperty<OptionButtonStyle> ButtonStyleProperty =
        AbstractOptionButtonGroup.ButtonStyleProperty.AddOwner<AbstractOptionButton>();

    /// <summary>
    /// Identifies the read-only <see cref="GroupPosition" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractOptionButton, OptionButtonPosition> GroupPositionProperty =
        AvaloniaProperty.RegisterDirect<AbstractOptionButton, OptionButtonPosition>(
            nameof(GroupPosition), option => option.GroupPosition);

    /// <summary>
    /// Identifies the <see cref="GroupOrientation" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractOptionButton, Orientation> GroupOrientationProperty =
        AvaloniaProperty.RegisterDirect<AbstractOptionButton, Orientation>(
            nameof(GroupOrientation),
            o => o.GroupOrientation,
            (o, v) => o.GroupOrientation = v,
            Orientation.Horizontal);

    /// <summary>
    /// Identifies the <see cref="EffectiveCornerRadius" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractOptionButton, CornerRadius> EffectiveCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<AbstractOptionButton, CornerRadius>(
            nameof(EffectiveCornerRadius),
            o => o.EffectiveCornerRadius,
            (o, v) => o.EffectiveCornerRadius = v);

    /// <summary>
    /// Identifies the <see cref="OutlineCheckedFill" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> OutlineCheckedFillProperty =
        AvaloniaProperty.Register<AbstractOptionButton, IBrush?>(nameof(OutlineCheckedFill));

    /// <summary>
    /// Icon shown to the left of the option text, tinted with <see cref="TemplatedControl.Foreground" />.
    /// <see langword="null" />, the default, shows the text only. Set it on the option button, or let an
    /// <see cref="OptionButtonData" /> item provide it.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Size step of the option, <c>Middle</c> by default. The default theme takes it from
    /// <see cref="AbstractOptionButtonGroup.SizeType" />, unless a local value overrides it. The
    /// theme selects on it to take the font size, padding, corner radius and icon size from the Tokens of that
    /// step, and in a vertical group the height of the option as well. A change invalidates the measure of the
    /// option.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Inherits <see cref="AbstractOptionButtonGroup.ButtonStyle" /> unless overridden on the option.
    /// In <c>Outline</c>, the default, the group paints the selected border and <see cref="OutlineCheckedFill" />.
    /// In <c>Solid</c> the selected button paints its own fill.
    /// </summary>
    public OptionButtonStyle ButtonStyle
    {
        get => GetValue(ButtonStyleProperty);
        set => SetValue(ButtonStyleProperty, value);
    }

    private OptionButtonPosition _groupPosition;

    /// <summary>
    /// The position of the option in collection order. An option outside a group or in a group
    /// of one has position <see cref="OptionButtonPosition.Single" />.
    /// </summary>
    public OptionButtonPosition GroupPosition => _groupPosition;

    private Orientation _groupOrientation;

    /// <summary>
    /// Orientation of the group the option belongs to, <see cref="Orientation.Horizontal" /> by default; the group
    /// assigns its own <c>Orientation</c> to every option. Together with position in the group it decides
    /// which corners keep the radius of <see cref="TemplatedControl.CornerRadius" /> in
    /// <see cref="EffectiveCornerRadius" />. The theme selects on a vertical group to give the option a fixed height
    /// and to stretch its content layout.
    /// </summary>
    public Orientation GroupOrientation
    {
        get => _groupOrientation;
        internal set => SetAndRaise(GroupOrientationProperty, ref _groupOrientation, value);
    }

    private CornerRadius _effectiveCornerRadius;

    /// <summary>
    /// Corner radius the option paints its background and border with: the corners on the outside of the group keep
    /// the radius of <see cref="TemplatedControl.CornerRadius" /> and the corners that touch a neighbor are square.
    /// The option rebuilds it when <see cref="TemplatedControl.CornerRadius" />, the group position or
    /// <see cref="GroupOrientation" /> changes.
    /// </summary>
    public CornerRadius EffectiveCornerRadius
    {
        get => _effectiveCornerRadius;
        private set => SetAndRaise(EffectiveCornerRadiusProperty, ref _effectiveCornerRadius, value);
    }

    /// <summary>
    /// Fill of the checked option in the <see cref="OptionButtonStyle.Outline" /> style. The option button
    /// leaves this fill to the group, which draws it inside the selected border behind the enabled option.
    /// The theme takes the
    /// value from the <c>ButtonOutlineCheckedBackground</c> token, which is transparent by default;
    /// <see langword="null" /> paints no fill.
    /// </summary>
    public IBrush? OutlineCheckedFill
    {
        get => GetValue(OutlineCheckedFillProperty);
        set => SetValue(OutlineCheckedFillProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractOptionButton>();

    internal static readonly StyledProperty<bool> IsVisualFeedbackEnabledProperty =
        InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<AbstractOptionButton>();

    internal void NotifyGroupPositionChanged(OptionButtonPosition position)
    {
        SetAndRaise(GroupPositionProperty, ref _groupPosition, position);
    }

    /// <summary>
    /// Whether the option animates. The default theme takes it from
    /// <see cref="AbstractOptionButtonGroup.IsMotionEnabled" />, unless a local value overrides it.
    /// While it is <see langword="true" />, the theme of the <c>Solid</c> style animates the color changes of the
    /// option.
    /// </summary>
    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Whether the option may play interaction feedback. The default theme takes it from
    /// <see cref="AbstractOptionButtonGroup.IsVisualFeedbackEnabled" /> unless overridden.
    /// Feedback also requires <see cref="IsMotionEnabled" />.
    /// </summary>
    internal bool IsVisualFeedbackEnabled
    {
        get => GetValue(IsVisualFeedbackEnabledProperty);
        set => SetValue(IsVisualFeedbackEnabledProperty, value);
    }

    #endregion

    private BorderRenderHelper? _borderRenderHelper;
    private readonly TransitionInitializationSession _transitionInitialization;
    private bool _hasTemplateFrame;

    static AbstractOptionButton()
    {
        ToggleInteractionFeedback.Configure<AbstractOptionButton>(static owner => owner, static _ => true);
        AffectsMeasure<AbstractOptionButton>(SizeTypeProperty, ButtonStyleProperty);
        AffectsRender<AbstractOptionButton>(IsCheckedProperty,
            EffectiveCornerRadiusProperty,
            ForegroundProperty,
            BackgroundProperty,
            BorderBrushProperty,
            BorderThicknessProperty,
            UseLayoutRoundingProperty);
    }

    /// <summary>
    /// Initializes the drawing and transition state for one option.
    /// </summary>
    protected AbstractOptionButton()
    {
        _transitionInitialization = new TransitionInitializationSession(this);
    }

    /// <summary>
    /// Turns the transitions off again when the template is replaced, so that the initial state of the new
    /// template is shown without an animation. Overrides must call the base method.
    /// </summary>
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _hasTemplateFrame = false;
        _transitionInitialization?.Reset();
        base.OnTemplateChanged(e);
    }

    /// <summary>
    /// Turns the transitions off when the button leaves the visual tree, so that attaching it again does
    /// not animate. Overrides must call the base method.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _transitionInitialization.Reset();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Turns the transitions back on once the button is loaded and its initial state is in place.
    /// Overrides must call the base method.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _transitionInitialization.CompleteInitialization();
    }

    /// <summary>
    /// Checks in debug builds that the parent is an <see cref="AbstractOptionButtonGroup" />.
    /// Overrides must call the base method.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        Debug.Assert(Parent is AbstractOptionButtonGroup, "AbstractOptionButton parent must be type of OptionButtonGroup");
    }

    /// <summary>
    /// Projects the selection of the owning group onto the button and updates its corner geometry.
    /// Overrides must call the base method.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SelectingItemsControl.IsSelectedProperty && Parent is AbstractOptionButtonGroup)
        {
            SetChecked(SelectingItemsControl.GetIsSelected(this));
        }
        else if (change.Property == ParentProperty && Parent is null)
        {
            // Inline options also leave their group without a generated-container cleanup callback.
            GroupOrientation = Orientation.Horizontal;
            NotifyGroupPositionChanged(OptionButtonPosition.Single);
            ClearValue(SelectingItemsControl.IsSelectedProperty);
        }
        else if (change.Property == OutlineCheckedFillProperty ||
                 change.Property == ButtonStyleProperty ||
                 change.Property == IsEffectivelyEnabledProperty)
        {
            (Parent as AbstractOptionButtonGroup)?.InvalidateGroupChrome();
        }

        if (change.Property == CornerRadiusProperty ||
            change.Property == GroupPositionProperty ||
            change.Property == GroupOrientationProperty)
        {
            EffectiveCornerRadius = BuildEffectiveCornerRadius(
                GroupPosition,
                GroupOrientation,
                CornerRadius);
        }
    }

    /// <summary>
    /// A click selects this option. Repeated activation keeps it selected.
    /// </summary>
    protected override void Toggle()
    {
        SetChecked(true);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new OptionAutomationPeer(this);

    /// <summary>
    /// Paints the option independently of content layout unless a custom template supplies <c>PART_Frame</c>.
    /// Overrides must call the base method.
    /// </summary>
    public override void Render(DrawingContext context)
    {
        if (_hasTemplateFrame)
        {
            return;
        }

        (_borderRenderHelper ??= new BorderRenderHelper()).Render(context,
            Bounds.Size,
            BorderUtils.BuildRenderScaleAwareThickness(this, BorderThickness),
            EffectiveCornerRadius,
            BackgroundSizing.InnerBorderEdge,
            Background,
            BorderBrush);
    }

    /// <summary>
    /// Checks whether the template declares <c>PART_Frame</c> and completes transition initialization.
    /// Overrides must call the base method.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _hasTemplateFrame = e.NameScope.Find<Control>("PART_Frame") is not null;
        _transitionInitialization.CompleteInitialization();
    }

    #region 内部协作 API

    internal void SetChecked(bool value)
    {
        if (IsChecked != value)
        {
            SetCurrentValue(IsCheckedProperty, value);
        }
    }

    internal static CornerRadius BuildEffectiveCornerRadius(
        OptionButtonPosition position,
        Orientation orientation,
        CornerRadius cornerRadius)
    {
        if (position == OptionButtonPosition.First)
        {
            return orientation == Orientation.Horizontal
                ? new CornerRadius(cornerRadius.TopLeft, 0, 0, cornerRadius.BottomLeft)
                : new CornerRadius(cornerRadius.TopLeft, cornerRadius.TopRight, 0, 0);
        }

        if (position == OptionButtonPosition.Last)
        {
            return orientation == Orientation.Horizontal
                ? new CornerRadius(0, cornerRadius.TopRight, cornerRadius.BottomRight, 0)
                : new CornerRadius(0, 0, cornerRadius.BottomRight, cornerRadius.BottomLeft);
        }

        if (position == OptionButtonPosition.Middle)
        {
            return new CornerRadius(0);
        }

        return cornerRadius;
    }

    #endregion

    private sealed class OptionAutomationPeer(AbstractOptionButton owner) : ToggleButtonAutomationPeer(owner), ISelectionItemProvider
    {
        public bool IsSelected => Owner.IsChecked == true;

        public ISelectionProvider? SelectionContainer => Owner.Parent is AbstractOptionButtonGroup group
            ? CreatePeerForElement(group) as ISelectionProvider
            : null;

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.RadioButton;

        public void Select()
        {
            EnsureEnabled();
            Owner.SetCurrentValue(IsCheckedProperty, true);
        }

        public void AddToSelection()
        {
            if (!IsSelected)
            {
                throw new InvalidOperationException("Use Select to change the selected option.");
            }
        }

        public void RemoveFromSelection()
        {
            EnsureEnabled();
            Owner.SetCurrentValue(IsCheckedProperty, false);
        }
    }
}

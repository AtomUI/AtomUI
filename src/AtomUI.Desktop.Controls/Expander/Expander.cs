using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Automation.Peers;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaExpander = Avalonia.Controls.Expander;

/// <summary>
/// Element of an <see cref="Expander" /> that toggles its expanded state and takes keyboard focus.
/// </summary>
public enum ExpanderTriggerType
{
    /// <summary>
    /// The whole header toggles the expander and is the keyboard stop of the control.
    /// </summary>
    Header,
    /// <summary>
    /// Only the expand icon button toggles the expander; the button is the keyboard stop instead of the control.
    /// </summary>
    Icon
}

/// <summary>
/// Side of the expander header that holds the expand icon.
/// </summary>
public enum ExpanderIconPosition
{
    /// <summary>
    /// Before the title.
    /// </summary>
    Start,
    /// <summary>
    /// After the title and the add-on content.
    /// </summary>
    End
}

/// <summary>
/// Appearance of the frame, divider and surfaces of an <see cref="Expander" />.
/// </summary>
public enum ExpanderStyleVariant
{
    /// <summary>
    /// Draw the outer frame and the divider between header and body. This is the default.
    /// </summary>
    Outlined,
    /// <summary>
    /// Use the header background for both surfaces and omit the frame and divider.
    /// </summary>
    Borderless,
    /// <summary>
    /// Leave both surfaces transparent and omit the frame and divider.
    /// </summary>
    Ghost
}

/// <summary>
/// Shows or hides a single panel in the selected direction. <see cref="TriggerType" /> chooses
/// whether the header or just its icon toggles the panel.
/// </summary>
[TemplatePart("PART_HeaderDecorator", typeof(Control))]
[TemplatePart("PART_ExpandButton", typeof(IconButton))]
[TemplatePart("PART_Frame", typeof(DashedBorder))]
[PseudoClasses(ExpanderPseudoClass.CustomHeaderPadding, ExpanderPseudoClass.CustomContentPadding)]
public partial class Expander : AvaloniaExpander, IMotionAwareControl, IFocusOutlineShapeProvider
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<Expander>();

    /// <summary>
    /// Identifies the <see cref="IsShowExpandIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowExpandIconProperty =
        AvaloniaProperty.Register<Expander, bool>(nameof(IsShowExpandIcon), true);

    /// <summary>
    /// Identifies the <see cref="ExpandIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> ExpandIconProperty =
        AvaloniaProperty.Register<Expander, PathIcon?>(nameof(ExpandIcon));

    /// <summary>
    /// Identifies the <see cref="AddOnContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> AddOnContentProperty =
        AvaloniaProperty.Register<Expander, object?>(nameof(AddOnContent));

    /// <summary>
    /// Identifies the <see cref="AddOnContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> AddOnContentTemplateProperty =
        AvaloniaProperty.Register<Expander, IDataTemplate?>(nameof(AddOnContentTemplate));

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<ExpanderStyleVariant> StyleVariantProperty =
        AvaloniaProperty.Register<Expander, ExpanderStyleVariant>(nameof(StyleVariant));

    /// <summary>
    /// Identifies the <see cref="TriggerType" /> property.
    /// </summary>
    public static readonly StyledProperty<ExpanderTriggerType> TriggerTypeProperty =
        AvaloniaProperty.Register<Expander, ExpanderTriggerType>(nameof(TriggerType));

    /// <summary>
    /// Identifies the <see cref="ExpandIconPosition" /> property.
    /// </summary>
    public static readonly StyledProperty<ExpanderIconPosition> ExpandIconPositionProperty =
        AvaloniaProperty.Register<Expander, ExpanderIconPosition>(nameof(ExpandIconPosition));

    /// <summary>
    /// Identifies the <see cref="HeaderPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness?> HeaderPaddingProperty =
        AvaloniaProperty.Register<Expander, Thickness?>(nameof(HeaderPadding));

    /// <summary>
    /// Identifies the <see cref="ContentPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness?> ContentPaddingProperty =
        AvaloniaProperty.Register<Expander, Thickness?>(nameof(ContentPadding));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Expander>();

    /// <summary>
    /// Size preset of the expander. It selects the padding of the header and of the content and the font size
    /// and line height of the header title. <see cref="CustomizableSizeType.Custom" /> uses the values of
    /// <see cref="CustomizableSizeType.Middle" />, and <see cref="CustomizableSizeType.Small" /> its font. An
    /// explicit <see cref="HeaderPadding" /> or <see cref="ContentPadding" /> replaces the padding of the preset.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Value for showing the expand icon in the header. While <see langword="false" />, the icon is hidden. When
    /// <see cref="TriggerType" /> is <see cref="ExpanderTriggerType.Icon" />, the button is the only trigger, so
    /// the hidden icon leaves setting <see cref="Avalonia.Controls.Expander.IsExpanded" /> as the only way to
    /// expand or collapse.
    /// </summary>
    public bool IsShowExpandIcon
    {
        get => GetValue(IsShowExpandIconProperty);
        set => SetValue(IsShowExpandIconProperty, value);
    }

    /// <summary>
    /// Icon supplied by the caller. At the default <see langword="null" /> the template displays a
    /// right arrow. Expanding rotates the button a quarter turn in the direction of the body.
    /// </summary>
    public PathIcon? ExpandIcon
    {
        get => GetValue(ExpandIconProperty);
        set => SetValue(ExpandIconProperty, value);
    }

    /// <summary>
    /// Extra content in the header, placed after the title. With <see cref="ExpanderIconPosition.End" /> as
    /// icon position, the expand icon sits to its right.
    /// </summary>
    public object? AddOnContent
    {
        get => GetValue(AddOnContentProperty);
        set => SetValue(AddOnContentProperty, value);
    }

    /// <summary>
    /// Template used to present <see cref="AddOnContent" />. When <see langword="null" />, the presenter shows a
    /// control as it is and any other value as text.
    /// </summary>
    public IDataTemplate? AddOnContentTemplate
    {
        get => GetValue(AddOnContentTemplateProperty);
        set => SetValue(AddOnContentTemplateProperty, value);
    }

    /// <summary>
    /// Appearance of the panel. The default <see cref="ExpanderStyleVariant.Outlined" /> uses
    /// <see cref="TemplatedControl.BorderThickness" /> for the frame and its bottom thickness for the divider.
    /// The other variants omit both lines without changing the configured thickness.
    /// </summary>
    public ExpanderStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// The default header responds to a left mouse press, a touch or pen tap, and unmodified Enter
    /// and Space while focused. Pressing plain body content can focus the panel without activating
    /// those keys. In icon mode only the visible button is a keyboard stop and a trigger.
    /// </summary>
    public ExpanderTriggerType TriggerType
    {
        get => GetValue(TriggerTypeProperty);
        set => SetValue(TriggerTypeProperty, value);
    }

    /// <summary>
    /// Side of the header that holds the expand icon. When <see cref="HeaderPadding" /> is set, the margin
    /// between the icon and the title is taken from that padding instead of the theme spacing.
    /// </summary>
    public ExpanderIconPosition ExpandIconPosition
    {
        get => GetValue(ExpandIconPositionProperty);
        set => SetValue(ExpandIconPositionProperty, value);
    }

    /// <summary>
    /// Padding inside the header, around the expand icon, the title and the add-on content. When
    /// <see langword="null" />, the padding of the <see cref="SizeType" /> preset is used. A value replaces it
    /// for every size and also sets the spacing between the expand icon and the title.
    /// </summary>
    public Thickness? HeaderPadding
    {
        get => GetValue(HeaderPaddingProperty);
        set => SetValue(HeaderPaddingProperty, value);
    }

    /// <summary>
    /// Padding inside the content area, between the body frame and the expanded content. When
    /// <see langword="null" />, the padding of the <see cref="SizeType" /> preset is used.
    /// </summary>
    public Thickness? ContentPadding
    {
        get => GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <summary>
    /// Value for the motion of the expander, set on the control and not inherited. While
    /// <see langword="false" />, the content appears and disappears without the expand and collapse motion.
    /// The value is also passed to the expand icon button. The theme takes it from the
    /// <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        // Zero leaves the duration to the expand and collapse motions of the design language; a positive value
        // replaces it.
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<Expander>(
            new StyledPropertyMetadata<TimeSpan>(TimeSpan.Zero));

    internal static readonly DirectProperty<Expander, Thickness> ContentBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<Expander, Thickness>(nameof(ContentBorderThickness),
            o => o.ContentBorderThickness);

    internal static readonly DirectProperty<Expander, Thickness> EffectiveExpandButtonMarginProperty =
        AvaloniaProperty.RegisterDirect<Expander, Thickness>(nameof(EffectiveExpandButtonMargin),
            o => o.EffectiveExpandButtonMargin);

    internal TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    private Thickness _contentBorderThickness;

    internal Thickness ContentBorderThickness
    {
        get => _contentBorderThickness;
        private set => SetAndRaise(ContentBorderThicknessProperty, ref _contentBorderThickness, value);
    }

    private Thickness _effectiveExpandButtonMargin;

    internal Thickness EffectiveExpandButtonMargin
    {
        get => _effectiveExpandButtonMargin;
        private set => SetAndRaise(EffectiveExpandButtonMarginProperty, ref _effectiveExpandButtonMargin, value);
    }

    #endregion

    private INameScope? _parts;
    private bool _isContentFocus;

    static Expander()
    {
        FocusableProperty.OverrideDefaultValue<Expander>(true);
        IconButton.ClickEvent.AddClassHandler<Expander>(static (owner, e) => owner.HandleButtonClick(e));
        PointerPressedEvent.AddClassHandler<Expander>(static (owner, e) => owner.TrackPointerFocus(e),
            RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new PanelAutomationPeer(this);

    /// <summary>
    /// Keeps the names of the current template parts until Avalonia removes the template root.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _parts = e.NameScope;
        VisualChildren.CollectionChanged += HandleTemplateRemoved;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == BorderThicknessProperty || change.Property == StyleVariantProperty ||
            change.Property == ExpandDirectionProperty || change.Property == FlowDirectionProperty)
        {
            UpdateDivider();
        }
        else if (change.Property == HeaderPaddingProperty || change.Property == ExpandIconPositionProperty)
        {
            var padding = HeaderPadding;
            EffectiveExpandButtonMargin = ExpandIconPosition == ExpanderIconPosition.Start
                ? new Thickness(0, 0, padding.GetValueOrDefault().Left, 0)
                : new Thickness(padding.GetValueOrDefault().Right, 0, 0, 0);
            PseudoClasses.Set(ExpanderPseudoClass.CustomHeaderPadding, padding.HasValue);
        }
        else if (change.Property == ContentPaddingProperty)
        {
            PseudoClasses.Set(ExpanderPseudoClass.CustomContentPadding, ContentPadding.HasValue);
        }
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.Handled && TriggerType == ExpanderTriggerType.Header && e.Pointer.Type == PointerType.Mouse &&
            e.GetCurrentPoint(this).Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed &&
            IsHeaderSource(e.Source))
        {
            ToggleExpanded(e);
        }
    }

    /// <inheritdoc />
    protected override void OnTapped(TappedEventArgs e)
    {
        base.OnTapped(e);
        // A drag in a scroll viewer must finish without opening the panel. Buttons handle their own clicks.
        if (!e.Handled && e.Pointer.Type != PointerType.Mouse && TriggerType == ExpanderTriggerType.Header &&
            IsHeaderSource(e.Source))
        {
            ToggleExpanded(e);
        }
    }

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (ReferenceEquals(e.Source, this) && e.NavigationMethod != NavigationMethod.Pointer)
        {
            _isContentFocus = false;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!e.Handled && !_isContentFocus && ReferenceEquals(e.Source, this) &&
            TriggerType == ExpanderTriggerType.Header && e.KeyModifiers == KeyModifiers.None &&
            e.Key is Key.Enter or Key.Space)
        {
            ToggleExpanded(e);
        }
    }

    #region 实现 IFocusOutlineShapeProvider 接口

    // The header has no radius of its own; PART_Frame rounds and clips it. Report the frame corners the
    // header touches, in the header's own space (left / right headers are rotated 90 degrees clockwise).
    CornerRadius IFocusOutlineShapeProvider.FocusOutlineCornerRadius
    {
        get
        {
            var frame = _parts?.Find<DashedBorder>("PART_Frame")?.CornerRadius ?? default;
            return (GetLocalExpandDirection(), IsExpanded) switch
            {
                (ExpandDirection.Down, true) => new CornerRadius(frame.TopLeft, frame.TopRight, 0, 0),
                (ExpandDirection.Up, true) => new CornerRadius(0, 0, frame.BottomRight, frame.BottomLeft),
                (ExpandDirection.Left, true) => new CornerRadius(frame.TopRight, frame.BottomRight, 0, 0),
                (ExpandDirection.Right, true) => new CornerRadius(0, 0, frame.BottomLeft, frame.TopLeft),
                (ExpandDirection.Left or ExpandDirection.Right, false) =>
                    new CornerRadius(frame.TopRight, frame.BottomRight, frame.BottomLeft, frame.TopLeft),
                _ => frame
            };
        }
    }

    #endregion

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // A detach can temporarily unset Template and reuse the same tree. Only retire parts on removal.
        if (e.Action != NotifyCollectionChangedAction.Remove || _parts is null)
        {
            return;
        }

        VisualChildren.CollectionChanged -= HandleTemplateRemoved;
        // Property selectors on the retired parts otherwise keep observing this panel after logical detach.
        _parts.Find<Control>("PART_Frame")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_HeaderDecorator")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_ExpandButton")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_HeaderLayoutTransform")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_ContentViewport")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_ContentPresenter")?.ReleaseTemplatedParentTheme();

        // The base class retains its last two presenters until new ones register. Unlink them from the
        // retired layout so clearing Template cannot keep the frame, button and viewport alive.
        if (HeaderPresenter is { } title && _parts.Find<DockPanel>("PART_HeaderLayout") is { } layout)
        {
            layout.Children.Remove(title);
        }
        if (_parts.Find<ContentViewport>("PART_ContentViewport") is { } viewport &&
            ReferenceEquals(viewport.Content, Presenter))
        {
            viewport.Content = null;
        }
        _parts = null;
    }

    private void HandleButtonClick(RoutedEventArgs e)
    {
        if (e.Source is IconButton { IsEffectivelyVisible: true } button &&
            ReferenceEquals(button, _parts?.Find<IconButton>("PART_ExpandButton")))
        {
            ToggleExpanded(e);
        }
    }

    private void TrackPointerFocus(PointerPressedEventArgs e)
    {
        // A plain body press can leave keyboard focus on the same panel without another GotFocus.
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _isContentFocus = !IsHeaderSource(e.Source);
        }
    }

    private bool IsHeaderSource(object? source)
    {
        var header = _parts?.Find<Control>("PART_HeaderDecorator");
        for (var current = source as Visual; current is not null && current != this; current = current.GetVisualParent())
        {
            if (current == header)
            {
                return true;
            }
            if (current is InputElement { Focusable: true })
            {
                return false;
            }
        }
        return false;
    }

    private void ToggleExpanded(RoutedEventArgs e)
    {
        if (IsEffectivelyEnabled)
        {
            SetCurrentValue(IsExpandedProperty, !IsExpanded);
            e.Handled = true;
        }
    }

    private ExpandDirection GetLocalExpandDirection() =>
        FlowDirection == FlowDirection.RightToLeft
            ? ExpandDirection switch
            {
                ExpandDirection.Left => ExpandDirection.Right,
                ExpandDirection.Right => ExpandDirection.Left,
                _ => ExpandDirection
            }
            : ExpandDirection;

    private void UpdateDivider()
    {
        if (StyleVariant != ExpanderStyleVariant.Outlined)
        {
            ContentBorderThickness = default;
            return;
        }

        var line = BorderThickness.Bottom;
        ContentBorderThickness = GetLocalExpandDirection() switch
        {
            ExpandDirection.Down => new Thickness(0, line, 0, 0),
            ExpandDirection.Up => new Thickness(0, 0, 0, line),
            ExpandDirection.Left => new Thickness(0, 0, line, 0),
            ExpandDirection.Right => new Thickness(line, 0, 0, 0),
            _ => throw new ArgumentOutOfRangeException(nameof(ExpandDirection), ExpandDirection,
                "Invalid value for ExpandDirection")
        };
    }

    private sealed class PanelAutomationPeer(Expander owner) : ExpanderAutomationPeer(owner)
    {
        protected override string? GetNameCore()
        {
            var name = base.GetNameCore();
            return string.IsNullOrWhiteSpace(name) && owner.Header is string header ? header : name;
        }
    }
}

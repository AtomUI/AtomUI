using Avalonia;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Status of a dot badge, which the theme maps to the color of the dot.
/// </summary>
public enum DotBadgeStatus
{
    /// <summary>
    /// No specific status. Painted with the theme's placeholder text color.
    /// </summary>
    Default,
    /// <summary>
    /// Painted with the theme's success color.
    /// </summary>
    Success,
    /// <summary>
    /// Painted with the theme's info color.
    /// </summary>
    Processing,
    /// <summary>
    /// Painted with the theme's error color.
    /// </summary>
    Error,
    /// <summary>
    /// Painted with the theme's warning color.
    /// </summary>
    Warning
}

/// <summary>
/// Base class of badges that show a status dot. With a <see cref="DecoratedTarget" /> the dot is rendered in the
/// adorner layer over the target's top-right corner; without one the badge consists of the dot and its
/// <see cref="Text" /> alone. Derived classes create the indicator in <c>CreateAdorner</c>.
/// </summary>
public abstract class AbstractDotBadge : AbstractOverlayBadge
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="DotColor" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> DotColorProperty =
        AvaloniaProperty.Register<AbstractDotBadge, string?>(
            nameof(DotColor));

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<DotBadgeStatus?> StatusProperty =
        AvaloniaProperty.Register<AbstractDotBadge, DotBadgeStatus?>(
            nameof(Status));

    /// <summary>
    /// Identifies the <see cref="Text" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<AbstractDotBadge, string?>(nameof(Text));

    /// <summary>
    /// Fill of the dot. A preset color name such as <c>Red</c>, or a status color name such as <c>primary</c>,
    /// <c>success</c>, <c>warning</c>, <c>error</c> or <c>danger</c>, is resolved from the theme and follows theme
    /// changes. Any other value is parsed as a color, for example <c>#52c41a</c>. <see langword="null" />, an
    /// empty string or a value that cannot be resolved removes the override: the color of
    /// <see cref="Status" /> applies, or the theme's default dot color when that is unset too.
    /// </summary>
    public string? DotColor
    {
        get => GetValue(DotColorProperty);
        set => SetValue(DotColorProperty, value);
    }

    /// <summary>
    /// Status of the dot, which selects its color. <see langword="null" /> leaves the theme's default dot
    /// color in effect. An explicit <see cref="DotColor" /> overrides the status color.
    /// </summary>
    public DotBadgeStatus? Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// Text shown beside the dot while <see cref="DecoratedTarget" /> is <see langword="null" />. The indicator
    /// theme hides the label while a target is decorated, so the value has no effect then.
    /// </summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    #endregion

    private protected AbstractDotBadge()
    {
    }

    /// <summary>
    /// Only named colors follow the palette. A literal dot color stays fixed across themes.
    /// </summary>
    private protected override bool IsColorThemeDependent => BadgeColorUtils.IsThemeDependent(DotColor);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StatusProperty || change.Property == TextProperty)
        {
            UpdateIndicator();
        }
        else if (change.Property == DotColorProperty)
        {
            UpdateColorTracking();
        }
    }

    /// <inheritdoc />
    private protected override void UpdateContent(BadgeAdorner indicator)
    {
        var dot = (AbstractDotBadgeAdorner)indicator;
        dot.Status = Status;
        dot.Text = Text;
    }

    /// <inheritdoc />
    private protected override void ApplyColor(BadgeAdorner indicator)
    {
        BadgeColorUtils.SetSolidIfChanged(indicator, AbstractDotBadgeAdorner.BadgeDotColorProperty,
            BadgeColorUtils.CalculateColor(this, DotColor));
    }
}

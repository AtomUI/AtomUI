using Avalonia;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Size preset of a count badge indicator. It selects the theme values for the indicator height, the corner
/// radius and the text font size.
/// </summary>
public enum CountBadgeSize
{
    /// <summary>
    /// The regular set of those values.
    /// </summary>
    Default,
    /// <summary>
    /// The small set of those values.
    /// </summary>
    Small
}

/// <summary>
/// Base class of badges that show a count or custom content in an indicator. With a
/// <see cref="DecoratedTarget" /> the indicator is rendered in the adorner layer at the target's top-right
/// corner; without one the badge consists of the indicator alone. Derived classes create the indicator in
/// <c>CreateAdorner</c>.
/// </summary>
public abstract class AbstractCountBadge : AbstractOverlayBadge
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="BadgeColor" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> BadgeColorProperty =
        AvaloniaProperty.Register<AbstractCountBadge, string?>(
            nameof(BadgeColor));

    /// <summary>
    /// Identifies the <see cref="Count" /> property.
    /// </summary>
    public static readonly StyledProperty<int> CountProperty =
        AvaloniaProperty.Register<AbstractCountBadge, int>(nameof(Count),
            coerce: (o, v) => Math.Max(0, v));

    /// <summary>
    /// Identifies the <see cref="OverflowCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int> OverflowCountProperty =
        AvaloniaProperty.Register<AbstractCountBadge, int>(nameof(OverflowCount), 99,
            coerce: (o, v) => Math.Max(0, v));

    /// <summary>
    /// Identifies the <see cref="IsZeroVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsZeroVisibleProperty =
        AvaloniaProperty.Register<AbstractCountBadge, bool>(nameof(IsZeroVisible));

    /// <summary>
    /// Identifies the <see cref="Size" /> property.
    /// </summary>
    public static readonly StyledProperty<CountBadgeSize> SizeProperty =
        AvaloniaProperty.Register<AbstractCountBadge, CountBadgeSize>(nameof(Size));

    /// <summary>
    /// Identifies the <see cref="Content" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ContentProperty =
        AvaloniaProperty.Register<AbstractCountBadge, object?>(nameof(Content));

    /// <summary>
    /// Fill of the indicator. A preset color name such as <c>Red</c>, or a status name such as <c>primary</c>,
    /// <c>success</c>, <c>warning</c>, <c>error</c> or <c>danger</c>, is resolved from the theme and follows theme
    /// changes. Any other value is parsed as a color, for example <c>#52c41a</c>. <see langword="null" />, an empty
    /// string or a value that cannot be resolved leaves the theme's indicator color in effect.
    /// </summary>
    public string? BadgeColor
    {
        get => GetValue(BadgeColorProperty);
        set => SetValue(BadgeColorProperty, value);
    }

    /// <summary>
    /// Number shown in the indicator: the count itself, or <c>OverflowCount+</c> once it exceeds
    /// <see cref="OverflowCount" />. Negative values are clamped to 0, and 0 hides the indicator unless
    /// <see cref="IsZeroVisible" /> is <see langword="true" />. <see cref="Content" /> replaces the count when it is
    /// not <see langword="null" />.
    /// </summary>
    public int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    /// <summary>
    /// Highest count shown as a number; above it the indicator shows <c>OverflowCount+</c>. Negative values are
    /// clamped to 0. The default is 99. It has no effect while <see cref="Content" /> is not <see langword="null" />.
    /// </summary>
    public int OverflowCount
    {
        get => GetValue(OverflowCountProperty);
        set => SetValue(OverflowCountProperty, value);
    }

    /// <summary>
    /// Shows the indicator with <c>0</c> when <see cref="Count" /> is 0. The default, <see langword="false" />, hides
    /// it instead. It has no effect while <see cref="Content" /> is not <see langword="null" />.
    /// </summary>
    public bool IsZeroVisible
    {
        get => GetValue(IsZeroVisibleProperty);
        set => SetValue(IsZeroVisibleProperty, value);
    }

    /// <summary>
    /// Size preset of the indicator. <see cref="CountBadgeSize.Small" /> switches the theme to its small indicator
    /// height, corner radius and text font size.
    /// </summary>
    public CountBadgeSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>
    /// Content shown in the indicator instead of the count. <see langword="null" /> shows the count. An empty string
    /// hides the indicator; any other value bypasses the zero rule, regardless of the count.
    /// </summary>
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    #endregion

    private protected AbstractCountBadge()
    {
    }

    /// <summary>
    /// Custom content takes precedence over the zero rule. An empty string hides the indicator.
    /// </summary>
    private protected override bool IsContentVisible => Content switch
    {
        null => Count > 0 || IsZeroVisible,
        string text => text.Length > 0,
        _ => true
    };

    /// <summary>
    /// All valid instance fills depend on the theme because the label must remain readable on the fill.
    /// </summary>
    private protected override bool IsColorThemeDependent => BadgeColorUtils.IsInstanceColor(BadgeColor);

    /// <summary>
    /// The foreground token used to fit the count label to an instance fill.
    /// A <see langword="null" /> key uses the default solid label foreground.
    /// </summary>
    private protected virtual object? LabelTokenKey => null;

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CountProperty || change.Property == IsZeroVisibleProperty ||
            change.Property == ContentProperty || change.Property == SizeProperty ||
            change.Property == OverflowCountProperty)
        {
            UpdateIndicator();
        }
        else if (change.Property == BadgeColorProperty || change.Property == ColorFit.ModeProperty)
        {
            UpdateColorTracking();
        }
    }

    /// <inheritdoc />
    private protected override void UpdateContent(BadgeAdorner indicator)
    {
        var count = (AbstractCountBadgeAdorner)indicator;
        count.Size = Size;
        count.UpdateContent(Count, OverflowCount, Content);
    }

    /// <inheritdoc />
    private protected override void ApplyColor(BadgeAdorner indicator)
    {
        var (fill, label) = BadgeColorUtils.CalculateSolidLabel(this, BadgeColor, LabelTokenKey, indicator);
        BadgeColorUtils.SetSolidIfChanged(indicator, AbstractCountBadgeAdorner.BadgeColorProperty, fill);
        BadgeColorUtils.SetSolidIfChanged(indicator, AbstractCountBadgeAdorner.InstanceLabelColorProperty, label);
    }
}

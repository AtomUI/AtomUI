using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AtomUI.Controls.Commons;

using AvaloniaSeparator = Avalonia.Controls.Separator;

/// <summary>
/// Base class of a separator: a horizontal or vertical line with an optional title that splits it into two rails.
/// The template holds the title text block <c>PART_Title</c> and the rails <c>PART_RailStart</c> and
/// <c>PART_RailEnd</c>, two <see cref="SeparatorRail" /> that it binds to <see cref="LineColor" />,
/// <see cref="LineWidth" />, <see cref="Variant" /> and <see cref="Orientation" />.
/// </summary>
[PseudoClasses(SeparatorPseudoClass.HasTitleText)]
public abstract class AbstractSeparator : AvaloniaSeparator, ICustomizableSizeTypeAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Title" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<AbstractSeparator, string?>(nameof(Title));

    /// <summary>
    /// Identifies the <see cref="TitlePosition" /> property.
    /// </summary>
    public static readonly StyledProperty<SeparatorTitlePosition> TitlePositionProperty =
        AvaloniaProperty.Register<AbstractSeparator, SeparatorTitlePosition>(nameof(TitlePosition),
            SeparatorTitlePosition.Center);

    /// <summary>
    /// Identifies the <see cref="TitleColor" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> TitleColorProperty =
        AvaloniaProperty.Register<AbstractSeparator, IBrush?>(nameof(TitleColor));

    /// <summary>
    /// Identifies the <see cref="LineColor" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> LineColorProperty =
        AvaloniaProperty.Register<AbstractSeparator, IBrush?>(nameof(LineColor));

    /// <summary>
    /// Identifies the <see cref="Orientation" /> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<AbstractSeparator, Orientation>(nameof(Orientation));

    /// <summary>
    /// Identifies the <see cref="TitleEdgeDistance" /> property.
    /// </summary>
    public static readonly StyledProperty<double> TitleEdgeDistanceProperty =
        AvaloniaProperty.Register<AbstractSeparator, double>(nameof(TitleEdgeDistance), double.NaN,
            validate: static value => double.IsNaN(value) || (double.IsFinite(value) && value >= 0));

    /// <summary>
    /// Identifies the <see cref="Variant" /> property.
    /// </summary>
    public static readonly StyledProperty<SeparatorVariant> VariantProperty =
        AvaloniaProperty.Register<AbstractSeparator, SeparatorVariant>(nameof(Variant), SeparatorVariant.Solid);

    /// <summary>
    /// Identifies the <see cref="LineWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> LineWidthProperty =
        AvaloniaProperty.Register<AbstractSeparator, double>(nameof(LineWidth), 1,
            validate: static value => double.IsFinite(value) && value >= 0);

    /// <summary>
    /// Identifies the <see cref="IsPlain" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPlainProperty =
        AvaloniaProperty.Register<AbstractSeparator, bool>(nameof(IsPlain), false);

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractSeparator>();

    /// <summary>
    /// Identifies the <see cref="VerticalMarginBlock" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness?> VerticalMarginBlockProperty =
        AvaloniaProperty.Register<AbstractSeparator, Thickness?>(nameof(VerticalMarginBlock));

    /// <summary>
    /// Text that breaks a horizontal separator line into two rails. Set it as the XAML content of the control.
    /// A vertical separator does not lay the title out. <see langword="null" /> or an empty string draws one
    /// continuous line and clears the <c>:has-title</c> pseudo-class.
    /// </summary>
    [Content]
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// End of the line the title is placed at, or its center. Applies to a horizontal separator with a title only.
    /// <see cref="SeparatorTitlePosition.Center" /> by default.
    /// </summary>
    public SeparatorTitlePosition TitlePosition
    {
        get => GetValue(TitlePositionProperty);
        set => SetValue(TitlePositionProperty, value);
    }

    /// <summary>
    /// Brush that paints the title text. The default theme supplies its <c>ColorTextHeading</c> token; an explicit
    /// <see langword="null" /> leaves the title without a brush.
    /// </summary>
    public IBrush? TitleColor
    {
        get => GetValue(TitleColorProperty);
        set => SetValue(TitleColorProperty, value);
    }

    /// <summary>
    /// Brush that paints both rails of the line. The default theme supplies its <c>ColorSplit</c> token; an explicit
    /// <see langword="null" /> leaves the line unpainted.
    /// </summary>
    public IBrush? LineColor
    {
        get => GetValue(LineColorProperty);
        set => SetValue(LineColorProperty, value);
    }

    /// <summary>
    /// Direction of the line. <see cref="Avalonia.Layout.Orientation.Horizontal" />, the default, draws it across
    /// the control; <see cref="Avalonia.Layout.Orientation.Vertical" /> draws it from top to bottom and ignores the
    /// title.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Nonnegative distance in DIPs from the physical left or right edge to the title padding.
    /// The default, <see cref="double.NaN" />, uses the theme ratio and shows both rails. An explicit
    /// distance hides the near rail and stops at the centered position. A centered title ignores this value.
    /// </summary>
    public double TitleEdgeDistance
    {
        get => GetValue(TitleEdgeDistanceProperty);
        set => SetValue(TitleEdgeDistanceProperty, value);
    }

    /// <summary>
    /// Line style of both rails, <see cref="SeparatorVariant.Solid" /> by default. The theme binds the rails to it.
    /// </summary>
    public SeparatorVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>
    /// Finite, nonnegative line thickness in DIPs. Zero hides the stroke. The theme supplies
    /// <c>LineWidth</c> and the rails align the stroke to the display scale independently of layout.
    /// </summary>
    public double LineWidth
    {
        get => GetValue(LineWidthProperty);
        set => SetValue(LineWidthProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> renders the title as plain body text. <see langword="false" />, the default, renders
    /// it as a heading with the large font size and the title font weight. The theme styles the title from this value.
    /// </summary>
    public bool IsPlain
    {
        get => GetValue(IsPlainProperty);
        set => SetValue(IsPlainProperty, value);
    }

    /// <summary>
    /// Size preset of a horizontal separator: the theme selects the margin above and below the line by it.
    /// <see cref="CustomizableSizeType.Small" />, <see cref="CustomizableSizeType.Middle" /> (the default) and
    /// <see cref="CustomizableSizeType.Large" /> each map to a block margin of the theme.
    /// <see cref="CustomizableSizeType.Custom" /> has no size style, so the block margin that the theme sets for a
    /// horizontal separator stays. A vertical separator ignores the value.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Top and bottom insets of a vertical rail in DIPs. Zero fills its height. The default,
    /// <see langword="null" />, follows the theme. With zero theme insets, an unsized, non-stretched
    /// separator reserves a rounded fifth of its height at each end. Negative insets count as zero.
    /// </summary>
    public Thickness? VerticalMarginBlock
    {
        get => GetValue(VerticalMarginBlockProperty);
        set => SetValue(VerticalMarginBlockProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsTitleVisibleProperty =
        AvaloniaProperty.Register<AbstractSeparator, bool>(nameof(IsTitleVisible));

    internal static readonly StyledProperty<double> TitleFontSizeProperty =
        AvaloniaProperty.Register<AbstractSeparator, double>(nameof(TitleFontSize),
            TextBlock.FontSizeProperty.GetDefaultValue(typeof(TextBlock)));

    internal static readonly StyledProperty<double> TextPaddingInlineProperty =
        AvaloniaProperty.Register<AbstractSeparator, double>(nameof(TextPaddingInline));

    internal static readonly StyledProperty<double> OrientationMarginPercentProperty =
        AvaloniaProperty.Register<AbstractSeparator, double>(nameof(OrientationMarginPercent));

    internal static readonly StyledProperty<double> VerticalMarginInlineProperty =
        AvaloniaProperty.Register<AbstractSeparator, double>(nameof(VerticalMarginInline));

    internal static readonly StyledProperty<Thickness> DefaultVerticalMarginBlockProperty =
        AvaloniaProperty.Register<AbstractSeparator, Thickness>(nameof(DefaultVerticalMarginBlock));

    /// <summary>
    /// Whether the theme displays the horizontal title.
    /// </summary>
    internal bool IsTitleVisible
    {
        get => GetValue(IsTitleVisibleProperty);
        set => SetValue(IsTitleVisibleProperty, value);
    }

    /// <summary>
    /// Title size in DIPs. It does not change the em used for the space around the title.
    /// </summary>
    internal double TitleFontSize
    {
        get => GetValue(TitleFontSizeProperty);
        set => SetValue(TitleFontSizeProperty, value);
    }

    /// <summary>
    /// Space on each side of the title in em units.
    /// </summary>
    internal double TextPaddingInline
    {
        get => GetValue(TextPaddingInlineProperty);
        set => SetValue(TextPaddingInlineProperty, value);
    }

    /// <summary>
    /// Fraction of the available width reserved for the rail next to a side title.
    /// </summary>
    internal double OrientationMarginPercent
    {
        get => GetValue(OrientationMarginPercentProperty);
        set => SetValue(OrientationMarginPercentProperty, value);
    }

    /// <summary>
    /// Total horizontal space added to the thickness of a vertical separator.
    /// </summary>
    internal double VerticalMarginInline
    {
        get => GetValue(VerticalMarginInlineProperty);
        set => SetValue(VerticalMarginInlineProperty, value);
    }

    /// <summary>
    /// Theme insets used while the application leaves the vertical rail in automatic mode.
    /// </summary>
    internal Thickness DefaultVerticalMarginBlock
    {
        get => GetValue(DefaultVerticalMarginBlockProperty);
        set => SetValue(DefaultVerticalMarginBlockProperty, value);
    }

    #endregion

    /// <summary>
    /// Updates the title selector and invalidates the template panel when its layout inputs change.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == TitleProperty)
        {
            PseudoClasses.Set(SeparatorPseudoClass.HasTitleText, !string.IsNullOrEmpty(Title));
        }

        // The panel reads owner metrics during layout. Its slot may stay the same when those metrics change.
        if (VisualChildren is not [SeparatorPanel panel])
        {
            return;
        }

        if (property == OrientationProperty || property == LineWidthProperty || property == FontSizeProperty ||
            property == VerticalMarginInlineProperty || property == TextPaddingInlineProperty)
        {
            panel.InvalidateMeasure();
        }
        else if (property == TitlePositionProperty || property == FlowDirectionProperty ||
                 property == TitleEdgeDistanceProperty || property == OrientationMarginPercentProperty ||
                 property == VerticalMarginBlockProperty || property == DefaultVerticalMarginBlockProperty ||
                 property == HeightProperty || property == VerticalAlignmentProperty)
        {
            panel.InvalidateArrange();
        }
    }
}

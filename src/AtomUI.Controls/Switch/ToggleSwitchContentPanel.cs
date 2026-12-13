using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace AtomUI.Controls;

/// <summary>
/// Content panel used inside a toggle switch template to measure on/off content presenters and position them via
/// render transforms driven by <see cref="OnContentOffset" /> and <see cref="OffContentOffset" />.
/// </summary>
public sealed class ToggleSwitchContentPanel : Panel
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="OnContentOffset" /> property.
    /// </summary>
    public static readonly StyledProperty<Point> OnContentOffsetProperty =
        AbstractToggleSwitch.OnContentOffsetProperty.AddOwner<ToggleSwitchContentPanel>();

    /// <summary>
    /// Identifies the <see cref="OffContentOffset" /> property.
    /// </summary>
    public static readonly StyledProperty<Point> OffContentOffsetProperty =
        AbstractToggleSwitch.OffContentOffsetProperty.AddOwner<ToggleSwitchContentPanel>();

    /// <summary>
    /// Offset applied to <c>PART_OnContentPresenter</c> inside the switch groove.
    /// </summary>
    public Point OnContentOffset
    {
        get => GetValue(OnContentOffsetProperty);
        set => SetValue(OnContentOffsetProperty, value);
    }

    /// <summary>
    /// Offset applied to <c>PART_OffContentPresenter</c> inside the switch groove.
    /// </summary>
    public Point OffContentOffset
    {
        get => GetValue(OffContentOffsetProperty);
        set => SetValue(OffContentOffsetProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal double OnLabelOffsetY { get; private set; }
    internal double OffLabelOffsetY { get; private set; }

    #endregion

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OnContentOffsetProperty || change.Property == OffContentOffsetProperty)
        {
            var name = change.Property == OnContentOffsetProperty ? "PART_OnContentPresenter" : "PART_OffContentPresenter";
            foreach (var child in Children)
            {
                if (child.Name == name)
                {
                    ApplyOffset(child, change.GetNewValue<Point>());
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Measures both labels and records their independent visual centers. A smaller label can change
    /// without affecting the maximum size reported to the template.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        var desired = base.MeasureOverride(availableSize);
        foreach (var child in Children)
        {
            var offset = CalculateContentInkOffsetY(child as ContentPresenter) - child.DesiredSize.Height / 2;
            if (child.Name == "PART_OnContentPresenter")
            {
                OnLabelOffsetY = offset;
            }
            else
            {
                OffLabelOffsetY = offset;
            }
        }

        if (TemplatedParent is AbstractToggleSwitch owner)
        {
            owner.InvalidateArrange();
        }
        return desired;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var child in Children)
        {
            child.Arrange(new Rect(child.DesiredSize));
            ApplyOffset(child, child.Name == "PART_OnContentPresenter" ? OnContentOffset : OffContentOffset);
        }
        return finalSize;
    }

    private static void ApplyOffset(Control child, Point offset)
    {
        // The interpolated point contains both the measured ink correction and the slide. Reuse the
        // presenter's translation so animation frames do not allocate a new transform or trigger layout.
        if (child.RenderTransform is TranslateTransform transform)
        {
            transform.X = offset.X;
            transform.Y = offset.Y;
        }
        else
        {
            child.SetCurrentValue(RenderTransformProperty, new TranslateTransform(offset.X, offset.Y));
        }
    }

    private static double CalculateContentInkOffsetY(ContentPresenter? presenter)
    {
        if (presenter is not { Content: string, ContentTemplate: null, Child: TextBlock textBlock } ||
            presenter.FindDataTemplate(presenter.Content) is not null)
        {
            return 0;
        }

        // A plain string label is centered on its visible glyphs: the line box of the font reserves room for
        // descenders, so centering the line box puts labels such as On / Off too high. A custom template keeps its
        // own layout. The real glyphs, the fallback fonts and the shaping offsets are results of the run-time text
        // layout, which a ControlTheme cannot express. The existing text layout is reused and only the ink bounds are
        // extracted in the measure pass; the arrange pass of every animation frame builds no Geometry.
        // GlyphRun.InkBounds is a conservative bounding box and GlyphMetrics may provide only the advance, so neither
        // can replace the visible outline.
        var layout = textBlock.TextLayout;
        var inkTop = double.PositiveInfinity;
        var inkBottom = double.NegativeInfinity;
        var lineTop = 0d;
        foreach (var line in layout.TextLines)
        {
            foreach (var textRun in line.TextRuns)
            {
                if (textRun is not ShapedTextRun run)
                {
                    continue;
                }

                var inkBounds = CalculateGlyphRunInkBounds(run.GlyphRun);
                if (MathUtils.GreaterThan(inkBounds.Height, 0))
                {
                    var baselineOffset = lineTop + line.Baseline - run.Baseline;
                    inkTop = Math.Min(inkTop, baselineOffset + inkBounds.Top);
                    inkBottom = Math.Max(inkBottom, baselineOffset + inkBounds.Bottom);
                }
            }

            lineTop += line.Height;
        }

        if (double.IsFinite(inkTop) && double.IsFinite(inkBottom))
        {
            return (layout.Height - inkTop - inkBottom) / 2;
        }

        return 0;
    }

    private static Rect CalculateGlyphRunInkBounds(GlyphRun glyphRun)
    {
        if (glyphRun.GlyphInfos.All(glyph => MathUtils.IsZero(glyph.GlyphOffset.Y)))
        {
            return glyphRun.BuildGeometry().Bounds;
        }

        // In Avalonia 12 the Skia outline is built without the GlyphOffset, while drawing applies it. With a vertical
        // shaping offset the baseline is therefore set per glyph, so that the outline bounds match the drawn position.
        var bounds = default(Rect);
        foreach (var glyph in glyphRun.GlyphInfos)
        {
            using var single = new GlyphRun(glyphRun.GlyphTypeface, glyphRun.FontRenderingEmSize,
                glyphRun.Characters, [new GlyphInfo(glyph.GlyphIndex, 0, glyph.GlyphAdvance)],
                new Point(0, glyphRun.BaselineOrigin.Y + glyph.GlyphOffset.Y));
            var glyphBounds = single.BuildGeometry().Bounds;
            if (MathUtils.GreaterThan(glyphBounds.Height, 0))
            {
                bounds = bounds.Union(glyphBounds);
            }
        }

        return bounds;
    }
}

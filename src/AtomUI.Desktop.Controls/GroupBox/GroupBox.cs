using System.Collections.Specialized;
using AtomUI.Controls.Utils;
using AtomUI.Reflection;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The horizontal placement of the header block, icon and title together, inside a <see cref="GroupBox" />.
/// </summary>
public enum GroupBoxTitlePosition
{
    /// <summary>
    /// Header block at the left edge of the header row. This is the default.
    /// </summary>
    Left,
    /// <summary>
    /// Header block at the right edge of the header row.
    /// </summary>
    Right,
    /// <summary>
    /// Header block centered in the header row.
    /// </summary>
    Center
}

/// <summary>
/// Groups related content inside a frame. The built-in template places the optional title and icon
/// in a gap in the top border. A template without <c>PART_HeaderContent</c> supplies its own frame.
/// </summary>
[TemplatePart("PART_HeaderContent", typeof(Control))]
[PseudoClasses(":has-title", ":has-icon", ":custom-title")]
public partial class GroupBox : ContentControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="HeaderTitle" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> HeaderTitleProperty =
        AvaloniaProperty.Register<GroupBox, string?>(nameof(HeaderTitle));

    /// <summary>
    /// Identifies the <see cref="HeaderTitleTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> HeaderTitleTemplateProperty =
        AvaloniaProperty.Register<GroupBox, IDataTemplate?>(nameof(HeaderTitleTemplate));

    /// <summary>
    /// Identifies the <see cref="HeaderTitleColor" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> HeaderTitleColorProperty =
        AvaloniaProperty.Register<GroupBox, IBrush?>(nameof(HeaderTitleColor));

    /// <summary>
    /// Identifies the <see cref="HeaderIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> HeaderIconProperty =
        AvaloniaProperty.Register<GroupBox, PathIcon?>(nameof(HeaderIcon));

    /// <summary>
    /// Identifies the <see cref="HeaderTitlePosition" /> property.
    /// </summary>
    public static readonly StyledProperty<GroupBoxTitlePosition> HeaderTitlePositionProperty =
        AvaloniaProperty.Register<GroupBox, GroupBoxTitlePosition>(nameof(HeaderTitlePosition));

    /// <summary>
    /// Identifies the <see cref="HeaderFontSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> HeaderFontSizeProperty =
        AvaloniaProperty.Register<GroupBox, double>(nameof(HeaderFontSize));

    /// <summary>
    /// Identifies the <see cref="HeaderFontStyle" /> property.
    /// </summary>
    public static readonly StyledProperty<FontStyle> HeaderFontStyleProperty =
        AvaloniaProperty.Register<GroupBox, FontStyle>(nameof(HeaderFontStyle));

    /// <summary>
    /// Identifies the <see cref="HeaderFontWeight" /> property.
    /// </summary>
    public static readonly StyledProperty<FontWeight> HeaderFontWeightProperty =
        AvaloniaProperty.Register<GroupBox, FontWeight>(nameof(HeaderFontWeight), FontWeight.Normal);

    /// <summary>
    /// Title of the group and its default accessible name. A blank title leaves only the icon in the
    /// header. Without either, the content uses the full frame.
    /// </summary>
    public string? HeaderTitle
    {
        get => GetValue(HeaderTitleProperty);
        set => SetValue(HeaderTitleProperty, value);
    }

    /// <summary>
    /// Presents a nonblank <see cref="HeaderTitle" /> in place of the default text.
    /// The template receives the original string and owns its typography and trimming.
    /// A null template restores the default text. The icon and accessible name are independent.
    /// </summary>
    public IDataTemplate? HeaderTitleTemplate
    {
        get => GetValue(HeaderTitleTemplateProperty);
        set => SetValue(HeaderTitleTemplateProperty, value);
    }

    /// <summary>
    /// Brush of the title text. It does not recolor <see cref="HeaderIcon" />, and the theme applies the
    /// <c>ColorText</c> token while the value is unset.
    /// </summary>
    public IBrush? HeaderTitleColor
    {
        get => GetValue(HeaderTitleColorProperty);
        set => SetValue(HeaderTitleColorProperty, value);
    }

    /// <summary>
    /// Icon shown in front of the title in the header. <see langword="null" /> hides the icon element without
    /// removing it from the visual tree.
    /// </summary>
    public PathIcon? HeaderIcon
    {
        get => GetValue(HeaderIconProperty);
        set => SetValue(HeaderIconProperty, value);
    }

    /// <summary>
    /// Horizontal placement of the header block, the icon and the title together, within the header row. The default
    /// is <see cref="GroupBoxTitlePosition.Left" />, and the gap in the top border follows the block.
    /// </summary>
    public GroupBoxTitlePosition HeaderTitlePosition
    {
        get => GetValue(HeaderTitlePositionProperty);
        set => SetValue(HeaderTitlePositionProperty, value);
    }

    /// <summary>
    /// Font size, in DIPs, of the title text. The theme applies the <c>FontSize</c> token while the value is unset.
    /// </summary>
    public double HeaderFontSize
    {
        get => GetValue(HeaderFontSizeProperty);
        set => SetValue(HeaderFontSizeProperty, value);
    }

    /// <summary>
    /// Style of the title text. The theme supplies no default, so the value is <see cref="FontStyle.Normal" /> unless
    /// it is set.
    /// </summary>
    public FontStyle HeaderFontStyle
    {
        get => GetValue(HeaderFontStyleProperty);
        set => SetValue(HeaderFontStyleProperty, value);
    }

    /// <summary>
    /// Weight of the title text. The theme applies the <c>HeaderFontWeight</c> token while the value is unset.
    /// </summary>
    public FontWeight HeaderFontWeight
    {
        get => GetValue(HeaderFontWeightProperty);
        set => SetValue(HeaderFontWeightProperty, value);
    }

    #endregion

    private Control? _header;
    private Rect _frameBounds;
    private Thickness _renderThickness;
    private CornerRadius _cornerRadius;
    private BackgroundSizing _backgroundSizing;
    private Geometry? _background;
    private CombinedGeometry? _border;

    static GroupBox()
    {
        AffectsRender<GroupBox>(
            BackgroundProperty,
            BackgroundSizingProperty,
            BorderBrushProperty,
            BorderThicknessProperty,
            CornerRadiusProperty,
            UseLayoutRoundingProperty);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new GroupBoxAutomationPeer(this);

    /// <summary>
    /// Tracks the arranged header that defines the gap. Overrides must call the base implementation.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _header = e.NameScope.Find<Control>("PART_HeaderContent");
        if (_header is not null)
        {
            _header.PropertyChanged += HandleHeaderChanged;
            VisualChildren.CollectionChanged += HandleTemplateRemoved;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == HeaderTitleProperty)
        {
            PseudoClasses.Set(":has-title", !string.IsNullOrWhiteSpace(HeaderTitle));
        }
        else if (change.Property == HeaderTitleTemplateProperty)
        {
            PseudoClasses.Set(":custom-title", HeaderTitleTemplate is not null);
        }
        else if (change.Property == HeaderIconProperty)
        {
            PseudoClasses.Set(":has-icon", HeaderIcon is not null);
        }
    }

    /// <summary>
    /// Draws the background and the border from the middle of the visible header, or from the top
    /// edge when the header is hidden. Only the border excludes the header rectangle.
    /// </summary>
    public override void Render(DrawingContext context)
    {
        if (_header is null)
        {
            return;
        }

        var gap = _header.IsVisible && _header.TransformToVisual(this) is { } transform
            ? new Rect(_header.Bounds.Size).TransformToAABB(transform)
            : default;
        var top = Math.Max(0, gap.Center.Y);
        var frame = new Rect(0, top, Bounds.Width, Bounds.Height - top);
        if (frame.Width <= 0 || frame.Height <= 0)
        {
            return;
        }

        var thickness = BorderUtils.BuildRenderScaleAwareThickness(this, BorderThickness);
        if (_frameBounds != frame || _renderThickness != thickness ||
            _cornerRadius != CornerRadius || _backgroundSizing != BackgroundSizing)
        {
            RebuildFrame(frame, thickness, gap);
        }

        if (_background is not null && Background is { } background)
        {
            context.DrawGeometry(background, null, _background);
        }

        if (_border is not null && BorderBrush is { } brush)
        {
            if (_border.Geometry2 is RectangleGeometry cutout && cutout.Rect != gap)
            {
                cutout.Rect = gap;
            }
            context.DrawGeometry(brush, null, _border);
        }
    }

    private void HandleHeaderChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == BoundsProperty || change.Property == IsVisibleProperty)
        {
            // Alignment can move just the header, with no layout pass on the group.
            InvalidateVisual();
        }
    }

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs change)
    {
        // Wait for the actual removal. Reparenting can temporarily unset Template and reuse the same parts.
        if (change.Action != NotifyCollectionChangedAction.Remove || _header is null)
        {
            return;
        }

        VisualChildren.CollectionChanged -= HandleTemplateRemoved;
        _header.PropertyChanged -= HandleHeaderChanged;
        // Logical detach leaves the template selectors subscribed to this group.
        _header.ReleaseTemplatedParentTheme();

        // ContentControl keeps its last presenter until the next one registers. Disconnect the retired
        // presenter from our frame so it cannot retain the header subtree when Template is cleared.
        if (change.OldItems?[0] is DockPanel { Name: "PART_Frame" } frame && Presenter is { } presenter)
        {
            frame.Children.Remove(presenter);
        }

        _header      = null;
        _frameBounds = default;
        _background  = null;
        _border      = null;
        InvalidateVisual();
    }

    private void RebuildFrame(Rect frame, Thickness thickness, Rect gap)
    {
        _frameBounds      = frame;
        _renderThickness  = thickness;
        _cornerRadius     = CornerRadius;
        _backgroundSizing = BackgroundSizing;

        var radius = RoundRectGeometryBuilder.ScaleCornerRadiusToStrokeCenter(_cornerRadius, frame.Size, thickness);
        var innerBounds = frame.Deflate(thickness);
        var inner = innerBounds.Width > 0 && innerBounds.Height > 0
            ? CreateContour(frame, thickness, radius, BackgroundSizing.InnerBorderEdge)
            : null;
        if (thickness == default)
        {
            _border     = null;
            _background = inner;
            return;
        }

        var outer = CreateContour(frame, thickness, radius, BackgroundSizing.OuterBorderEdge);
        _background = _backgroundSizing switch
        {
            BackgroundSizing.InnerBorderEdge => inner,
            BackgroundSizing.OuterBorderEdge => outer,
            _ => CreateContour(frame, thickness, radius, BackgroundSizing.CenterBorder)
        };
        // CombinedGeometry observes its operands. Replace just the two contours on resize and
        // keep the cutout independent so moving the title never rebuilds either contour.
        if (_border?.Geometry1 is CombinedGeometry ring)
        {
            ring.Geometry1 = outer;
            ring.Geometry2 = inner;
        }
        else
        {
            var outline = new CombinedGeometry(GeometryCombineMode.Exclude, outer, inner);
            _border = new CombinedGeometry(GeometryCombineMode.Exclude, outline, null);
        }

        if (frame.Y > 0 && thickness.Top > 0)
        {
            _border.Geometry2 ??= new RectangleGeometry(gap);
        }
        else
        {
            _border.Geometry2 = null;
        }
    }

    private static StreamGeometry CreateContour(Rect bounds, Thickness thickness, CornerRadius radius,
                                               BackgroundSizing sizing)
    {
        var points = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(bounds, thickness, radius, sizing);
        var geometry = new StreamGeometry();
        using var context = geometry.Open();
        RoundRectGeometryBuilder.DrawRoundedCornersRectangle(context, ref points);
        return geometry;
    }

    private sealed class GroupBoxAutomationPeer(GroupBox owner) : ControlAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Group;

        protected override string? GetNameCore()
        {
            var name = base.GetNameCore();
            return string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(owner.HeaderTitle)
                ? owner.HeaderTitle
                : name;
        }
    }
}

internal sealed class GroupBoxHeaderPanel : DockPanel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        if (TemplatedParent is GroupBox { HeaderTitleTemplate: not null })
        {
            // A custom grid can reserve an auto-sized badge before trimming its title column.
            return base.MeasureOverride(availableSize);
        }

        // Measure the single line at its natural width so resizing the group does not reformat
        // a title that still fits. DockPanel arranges the title in the space left by the icon.
        return base.MeasureOverride(availableSize.WithWidth(double.PositiveInfinity)).Constrain(availableSize);
    }
}

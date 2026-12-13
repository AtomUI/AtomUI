using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Controls.Utils;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Arranges its children with the layout of <see cref="AbstractSpace" />, takes the gaps between items and
/// lines from the size preset, optionally places a separator between adjacent items and paints a background
/// and border behind them. It has no template: <see cref="Render" /> paints the background and border.
/// </summary>
public partial class Space : AbstractSpace,
                             ICustomizableSizeTypeAware
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<Space>();

    /// <summary>
    /// Identifies the <see cref="SplitTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<ITemplate<Control>?> SplitTemplateProperty =
        AvaloniaProperty.Register<Space, ITemplate<Control>?>(
            nameof(SplitTemplate));

    /// <summary>
    /// Identifies the <see cref="Background" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        AvaloniaProperty.Register<Space, IBrush?>(nameof(Background));

    /// <summary>
    /// Identifies the <see cref="BorderBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> BorderBrushProperty =
        AvaloniaProperty.Register<Space, IBrush?>(nameof(BorderBrush));

    /// <summary>
    /// Identifies the <see cref="BorderThickness" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> BorderThicknessProperty =
        AvaloniaProperty.Register<Space, Thickness>(nameof(BorderThickness));

    /// <summary>
    /// Identifies the <see cref="CornerRadius" /> property.
    /// </summary>
    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        AvaloniaProperty.Register<Space, CornerRadius>(nameof(CornerRadius));

    /// <summary>
    /// Identifies the <see cref="Padding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> PaddingProperty =
        AvaloniaProperty.Register<Space, Thickness>(nameof(Padding));

    /// <summary>
    /// Identifies the <see cref="BorderDashArray" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> BorderDashArrayProperty =
        AvaloniaProperty.Register<Space, IReadOnlyList<double>?>(nameof(BorderDashArray));

    /// <summary>
    /// Identifies the <see cref="BorderDashOffset" /> property.
    /// </summary>
    public static readonly StyledProperty<double> BorderDashOffsetProperty =
        AvaloniaProperty.Register<Space, double>(nameof(BorderDashOffset));

    /// <summary>
    /// The preset gap for both axes. Small, Middle and Large take precedence over template bindings.
    /// In Custom mode each axis can use its own binding and falls back to the small token at style
    /// priority. Local values override all presets. The default is Small.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Template for the separators between adjacent children, or <see langword="null" /> to omit them.
    /// Each child after the first owns one separator, styled by <c>SpaceSeparatorStyle</c>.
    /// It appears only between visible items on the same line. The default is <see langword="null" />.
    /// </summary>
    public ITemplate<Control>? SplitTemplate
    {
        get => GetValue(SplitTemplateProperty);
        set => SetValue(SplitTemplateProperty, value);
    }

    /// <summary>
    /// Fill painted inside the border behind the items, or <see langword="null" /> to paint no fill.
    /// The default is <see langword="null" />.
    /// </summary>
    public IBrush? Background
    {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    /// <summary>
    /// Stroke of the border drawn along the edge of the control, or <see langword="null" /> to draw no border.
    /// The default is <see langword="null" />.
    /// </summary>
    public IBrush? BorderBrush
    {
        get => GetValue(BorderBrushProperty);
        set => SetValue(BorderBrushProperty, value);
    }

    /// <summary>
    /// Width of the border on each edge, in device-independent pixels. The items are laid out inside the border:
    /// the measured size grows by it on every edge. The default is 0.
    /// </summary>
    public Thickness BorderThickness
    {
        get => GetValue(BorderThicknessProperty);
        set => SetValue(BorderThicknessProperty, value);
    }

    /// <summary>
    /// Radius of each corner of the border and of the background inside it, in device-independent pixels.
    /// The default is 0.
    /// </summary>
    public CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Insets the layout area of the items from the inner edge of the border; the measured size grows by it on
    /// every edge. Use <see cref="AbstractSpace.ItemSpacing" /> and <see cref="AbstractSpace.LineSpacing" />
    /// for the gaps between items and between lines. The default is 0.
    /// </summary>
    public Thickness Padding
    {
        get => GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// Dash pattern of the border stroke, as alternating dash and gap lengths. <see langword="null" /> or an
    /// empty list draws a solid border. While a pattern is set, the border is drawn as one stroke whose width is
    /// the top value of <see cref="BorderThickness" />. The default is <see langword="null" />.
    /// </summary>
    public IReadOnlyList<double>? BorderDashArray
    {
        get => GetValue(BorderDashArrayProperty);
        set => SetValue(BorderDashArrayProperty, value);
    }

    /// <summary>
    /// Offset into the dash pattern of <see cref="BorderDashArray" /> at which the border stroke starts.
    /// It has no effect while the border is solid. The default is 0.
    /// </summary>
    public double BorderDashOffset
    {
        get => GetValue(BorderDashOffsetProperty);
        set => SetValue(BorderDashOffsetProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<Space, double> TokenSpacingProperty =
        AvaloniaProperty.RegisterDirect<Space, double>(nameof(TokenSpacing), space => space.TokenSpacing);

    private double _tokenSpacing;
    internal double TokenSpacing
    {
        get => _tokenSpacing;
        private set => SetAndRaise(TokenSpacingProperty, ref _tokenSpacing, value);
    }

    #endregion

    private OwnerTokenSet? _spacingToken;
    private ITemplate<Control>? _projectedSplitTemplate;
    // Only caller-supplied markers survive removal. Ordinary items need no ownership entry.
    private HashSet<Control>? _preexistingItemMarkers;
    private BorderRenderHelper? _borderRenderHelper;

    static Space()
    {
        AffectsMeasure<Space>(SizeTypeProperty,
            BorderThicknessProperty,
            PaddingProperty);
        AffectsRender<Space>(BackgroundProperty,
            BorderBrushProperty,
            BorderThicknessProperty,
            CornerRadiusProperty,
            BorderDashArrayProperty,
            BorderDashOffsetProperty);
        CustomizableSizeTypeControlProperty.SizeTypeProperty.OverrideDefaultValue<Space>(CustomizableSizeType.Small);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Space);

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _spacingToken = new OwnerTokenSet(this, 1, (_, _, value) => TokenSpacing = value is double gap ? gap : 0);
        try
        {
            SelectSpacingToken();
        }
        catch
        {
            _spacingToken.Dispose();
            _spacingToken = null;
            throw;
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _spacingToken?.Dispose();
        _spacingToken = null;
        TokenSpacing = 0;
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Updates the active spacing token and projects template changes into the child trees,
    /// including when the control is detached.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SizeTypeProperty)
        {
            SelectSpacingToken();
        }
        else if (change.Property == SplitTemplateProperty)
        {
            ChangeSeparators(SplitTemplate);
        }
    }

    /// <summary>
    /// Projects business children and their semantic markers. With a split template, children occupy the
    /// even slots and each interior gap owns one separator, including gaps adjacent to hidden children.
    /// </summary>
    protected override void HandleChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        ConfigureSemanticItemMarkers(e);
        if (_projectedSplitTemplate is not { } template || e.Action == NotifyCollectionChangedAction.Reset)
        {
            base.HandleChildrenChanged(sender, e);
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                _projectedSplitTemplate = null;
            }
            if (!ReferenceEquals(_projectedSplitTemplate, SplitTemplate))
            {
                ChangeSeparators(SplitTemplate);
            }
            return;
        }
        ApplySeparatedChange(e, template);
    }

    /// <inheritdoc />
    private protected override bool HasSeparators => _projectedSplitTemplate is not null;

    /// <summary>
    /// Returns the layout inset of the control, which is its padding plus its border thickness. The base class
    /// deducts it from the available size before it breaks the items into lines and adds it to the measured size,
    /// so the items are laid out inside the padding and the border.
    /// </summary>
    /// <returns>
    /// The sum of <c>Padding</c> and <c>BorderThickness</c>.
    /// </returns>
    private protected override Thickness GetLayoutInset()
    {
        return Padding + BorderThickness;
    }

    /// <summary>
    /// Paints the background and the border of the control. No template part draws them: they come only from the
    /// values set on the control.
    /// </summary>
    public sealed override void Render(DrawingContext context)
    {
        if (Background is null && BorderBrush is null)
        {
            _borderRenderHelper = null;
            return;
        }
        var borderRenderHelper = _borderRenderHelper ??= new BorderRenderHelper();
        borderRenderHelper.Render(
            context,
            Bounds.Size,
            BorderThickness,
            CornerRadius,
            BackgroundSizing.InnerBorderEdge,
            Background,
            BorderBrush,
            BorderDashArray,
            BorderDashOffset);
    }

    private void SelectSpacingToken()
    {
        if (_spacingToken is not { } token)
        {
            return;
        }
        var kind = SizeType switch
        {
            CustomizableSizeType.Middle => SpaceTokenKind.GapMiddleSize,
            CustomizableSizeType.Large => SpaceTokenKind.GapLargeSize,
            _ => SpaceTokenKind.GapSmallSize
        };
        // Both axes share one lookup. Use the public owner key so local resource dictionaries can
        // override the preset. A derived owner can register its own control token identity.
        var key = GetType() == typeof(Space)
            ? ControlTokenResourceKey.Own(SpaceTokens.Identity, kind)
            : ControlTokenResourceKey.Own(GetType(), kind);
        token.SetResourceKey(0, key);
        TokenSpacing = token.GetValue(0) is double gap ? gap : 0;
    }

    private void ApplySeparatedChange(NotifyCollectionChangedEventArgs e, ITemplate<Control> template)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                var append = e.NewStartingIndex + e.NewItems!.Count == Children.Count;
                var slot = append ? VisualChildren.Count : 2 * e.NewStartingIndex;
                foreach (Control child in e.NewItems)
                {
                    if (append && slot > 0)
                    {
                        InsertLayoutChild(slot++, CreateSemanticSeparator(template));
                    }
                    InsertLayoutChild(slot++, child);
                    if (!append)
                    {
                        InsertLayoutChild(slot++, CreateSemanticSeparator(template));
                    }
                }
                break;

            case NotifyCollectionChangedAction.Remove:
                var first = 2 * e.OldStartingIndex;
                if (Children.Count == 0)
                {
                    RemoveLayoutRange(0, VisualChildren.Count);
                }
                else
                {
                    // A suffix owns its preceding gap. Every other removed range owns its following gap.
                    RemoveLayoutRange(e.OldStartingIndex == Children.Count ? first - 1 : first, 2 * e.OldItems!.Count);
                }
                break;

            case NotifyCollectionChangedAction.Replace:
                for (var i = 0; i < e.NewItems!.Count; i++)
                {
                    ReplaceLayoutChild(2 * (e.NewStartingIndex + i), (Control)e.NewItems[i]!);
                }
                break;

            case NotifyCollectionChangedAction.Move:
                MoveSeparatedRange(e.OldStartingIndex, e.NewStartingIndex, e.OldItems!.Count);
                break;
        }
    }

    private void ChangeSeparators(ITemplate<Control>? current)
    {
        var previous = _projectedSplitTemplate;
        if (ReferenceEquals(previous, current))
        {
            return;
        }
        if (current is null)
        {
            for (var i = VisualChildren.Count - 2; i > 0; i -= 2)
            {
                RemoveLayoutRange(i, 1);
            }
        }
        else
        {
            for (var i = 1; i < Children.Count; i++)
            {
                var separator = CreateSemanticSeparator(current);
                if (previous is null)
                {
                    InsertLayoutChild(2 * i - 1, separator);
                }
                else
                {
                    ReplaceLayoutChild(2 * i - 1, separator);
                }
            }
        }
        _projectedSplitTemplate = current;
        InvalidateMeasure();
    }

    private void MoveSeparatedRange(int oldIndex, int newIndex, int count)
    {
        if (count == 0 || oldIndex == newIndex)
        {
            return;
        }
        // MoveRange reports the forward destination in pre-removal coordinates. Move the children
        // with their interior separators, then place the single boundary separator between the two blocks.
        var width = 2 * count - 1;
        var from = 2 * oldIndex;
        var to = 2 * (newIndex > oldIndex ? newIndex - count + 1 : newIndex);
        var forward = to > from;
        if (from == to)
        {
            return;
        }
        MoveLayoutRange(from, width, forward ? to + width - 1 : to);
        MoveLayoutRange(forward ? from : from + width - 1, 1, forward ? to - 1 : to + width);
    }

    private void ConfigureSemanticItemMarkers(NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                foreach (Control child in e.NewItems!)
                {
                    EnsureSemanticItemMarker(child);
                }
                break;

            case NotifyCollectionChangedAction.Remove:
                foreach (Control child in e.OldItems!)
                {
                    ReleaseSemanticItemMarker(child);
                }
                break;

            case NotifyCollectionChangedAction.Replace:
                foreach (Control child in e.OldItems!)
                {
                    ReleaseSemanticItemMarker(child);
                }

                foreach (Control child in e.NewItems!)
                {
                    EnsureSemanticItemMarker(child);
                }
                break;

            case NotifyCollectionChangedAction.Move:
                break;

            case NotifyCollectionChangedAction.Reset:
                ReleaseStaleSemanticItemMarkers();
                break;
        }
    }

    private void EnsureSemanticItemMarker(Control child)
    {
        if (child.Classes.Contains(SpaceSemanticParts.ItemClass))
        {
            (_preexistingItemMarkers ??= new(ReferenceEqualityComparer.Instance)).Add(child);
        }
        else
        {
            child.Classes.Add(SpaceSemanticParts.ItemClass);
        }
    }

    private void ReleaseSemanticItemMarker(Control child)
    {
        if (_preexistingItemMarkers?.Remove(child) != true)
        {
            child.Classes.Remove(SpaceSemanticParts.ItemClass);
        }
    }

    private void ReleaseStaleSemanticItemMarkers()
    {
        // Reset has no old items. The outgoing layout still contains the business children.
        var stride = _projectedSplitTemplate is null ? 1 : 2;
        for (var i = 0; i < VisualChildren.Count; i += stride)
        {
            ReleaseSemanticItemMarker((Control)VisualChildren[i]);
        }
        foreach (var child in Children)
        {
            EnsureSemanticItemMarker(child);
        }
    }

    private Control CreateSemanticSeparator(ITemplate<Control> template)
    {
        try
        {
            var separator = template.Build();
            if (separator is null || separator.Parent is not null || separator.GetVisualParent() is not null ||
                (separator.Classes.Contains(SpaceSemanticParts.ItemClass) && Children.Contains(separator)))
            {
                throw new InvalidOperationException("SplitTemplate must build a distinct, unparented separator.");
            }
            if (!separator.Classes.Contains(SpaceSemanticParts.SeparatorClass))
            {
                separator.Classes.Add(SpaceSemanticParts.SeparatorClass);
            }
            return separator;
        }
        catch
        {
            // Children already contains the caller's change. Retire a partial projection before
            // propagating the factory error, so the next edit or template can operate on a valid tree.
            _projectedSplitTemplate = null;
            base.HandleChildrenChanged(Children, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            InvalidateMeasure();
            throw;
        }
    }
}

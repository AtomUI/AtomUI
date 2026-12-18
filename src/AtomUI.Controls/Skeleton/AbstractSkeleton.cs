using System.ComponentModel;
using System.Runtime.CompilerServices;
using AtomUI.Controls.Commons;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// Base of every skeleton. A group of nested skeletons shares one shimmer: only the outermost skeleton of the group,
/// the <i>shimmer host</i>, runs it. Blocks are <see cref="Border" />s marked with <see cref="IsShimmerBlockProperty" />;
/// each registers with its host. While the shimmer runs, the host hides the blocks' own backgrounds and a custom
/// composition visual on the host's shimmer layer paints every block with one band on the render thread. Whether it
/// runs is decided by <see cref="MotionGate" /> together with <see cref="IsShimmerEnabled" /> and
/// <see cref="MotionDuration" />.
/// </summary>
public abstract class AbstractSkeleton : TemplatedControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsShimmerEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShimmerEnabledProperty =
        AvaloniaProperty.Register<AbstractSkeleton, bool>(nameof(IsShimmerEnabled));

    /// <summary>
    /// Identifies the <see cref="MotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<AbstractSkeleton>();

    /// <summary>
    /// Identifies the <see cref="MotionEasingCurve" /> property.
    /// </summary>
    public static readonly StyledProperty<Easing?> MotionEasingCurveProperty =
        AvaloniaProperty.Register<AbstractSkeleton, Easing?>(nameof(MotionEasingCurve));

    /// <summary>
    /// Marks a <see cref="Border" /> as a shimmer block. A marked, attached border registers with its host: the
    /// outermost <see cref="AbstractSkeleton" /> among its visual ancestors, where a composite skeleton counts only
    /// for visuals inside its placeholder. Template infrastructure: public only because the XAML compiler resolves
    /// attached properties through public members, so skeleton templates in other assemblies can mark blocks.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static readonly AttachedProperty<bool> IsShimmerBlockProperty =
        AvaloniaProperty.RegisterAttached<AbstractSkeleton, Border, bool>("IsShimmerBlock");

    /// <summary>
    /// Switches the shimmer of this skeleton on or off. While true, one band sweeps the blocks of this skeleton and
    /// of the nested skeletons it hosts whenever the skeleton is visible and active in the foreground; while false
    /// the blocks keep their base color. Only the shimmer host acts on it: a skeleton nested in another skeleton
    /// shares that host's shimmer whatever its own value. The default is false. A composite skeleton shimmers only
    /// while it is loading.
    /// </summary>
    public bool IsShimmerEnabled
    {
        get => GetValue(IsShimmerEnabledProperty);
        set => SetValue(IsShimmerEnabledProperty, value);
    }

    /// <summary>
    /// Duration of one sweep of the band across the blocks. The skeleton theme binds it to the
    /// <c>LoadingMotionDuration</c> token. Zero or less keeps the shimmer stopped; a change while it runs applies
    /// to the running band without restarting the cycle.
    /// </summary>
    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    /// <summary>
    /// Easing of the band's motion across the blocks, evaluated on the render thread; <see langword="null" /> uses
    /// the default cubic spline. A custom easing must be stateless and must not change after it is assigned; a
    /// <see cref="SplineEasing" /> is copied for each scene, so it is safe to share. A change while the shimmer runs
    /// applies without restarting the cycle.
    /// </summary>
    public Easing? MotionEasingCurve
    {
        get => GetValue(MotionEasingCurveProperty);
        set => SetValue(MotionEasingCurveProperty, value);
    }

    /// <summary>
    /// Returns whether <paramref name="border" /> is marked as a shimmer block.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool GetIsShimmerBlock(Border border) => border.GetValue(IsShimmerBlockProperty);

    /// <summary>
    /// Marks <paramref name="border" /> as a shimmer block or removes the mark. A marked border registers with its
    /// shimmer host while it is attached, so the host's band paints it and hides its own background meanwhile.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static void SetIsShimmerBlock(Border border, bool value) => border.SetValue(IsShimmerBlockProperty, value);

    #endregion

    #region 内部属性定义

    /// <summary>
    /// Base color of the band; the theme sets it to the blocks' background color. Color tokens are
    /// published as solid brushes, so the property takes the brush and the scene uses its color.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> ShimmerFromColorProperty =
        AvaloniaProperty.Register<AbstractSkeleton, IBrush?>(nameof(ShimmerFromColor));

    /// <summary>
    /// Highlight color of the band, as a solid brush.
    /// </summary>
    internal static readonly StyledProperty<IBrush?> ShimmerToColorProperty =
        AvaloniaProperty.Register<AbstractSkeleton, IBrush?>(nameof(ShimmerToColor));

    internal static readonly StyledProperty<SkeletonShimmerColorTokenResourceKeys?> ShimmerColorTokenResourceKeysProperty =
        AvaloniaProperty.Register<AbstractSkeleton, SkeletonShimmerColorTokenResourceKeys?>(nameof(ShimmerColorTokenResourceKeys));

    internal IBrush? ShimmerFromColor
    {
        get => GetValue(ShimmerFromColorProperty);
        set => SetValue(ShimmerFromColorProperty, value);
    }

    internal IBrush? ShimmerToColor
    {
        get => GetValue(ShimmerToColorProperty);
        set => SetValue(ShimmerToColorProperty, value);
    }

    /// <summary>
    /// Resource keys of the two colors the shimmer moves between. The skeleton observes them when it first reads its
    /// colors and repaints when a value changes; <see cref="ShimmerFromColor" /> and <see cref="ShimmerToColor" />
    /// set explicitly take precedence. <see langword="null" /> observes nothing. The theme sets the keys.
    /// </summary>
    internal SkeletonShimmerColorTokenResourceKeys? ShimmerColorTokenResourceKeys
    {
        get => GetValue(ShimmerColorTokenResourceKeysProperty);
        set => SetValue(ShimmerColorTokenResourceKeysProperty, value);
    }

    #endregion

    #region 内部协作 API

    /// <summary>
    /// Template part the shimmer visual hangs on; a composite skeleton looks it up in its placeholder.
    /// </summary>
    internal const string ShimmerLayerPart = "PART_ShimmerLayer";

    /// <summary>
    /// Background layer of the element templates; the shimmer layer when no <see cref="ShimmerLayerPart" />
    /// exists.
    /// </summary>
    internal const string ContentLayerPart = "PART_ContentLayer";

    internal virtual bool CanRunShimmer => true;

    internal virtual void ClearTemplateParts()
    {
        StopShimmer();
        ReleaseShimmerVisual();
        _templateShimmerLayer = null;
        _contentLayer = null;
        _shimmerLayer = null;
        ReleaseMotionGate();
    }

    /// <summary>
    /// The shimmer layer this skeleton would use now.
    /// </summary>
    internal virtual Control ResolveShimmerLayer()
    {
        if (_templateShimmerLayer is not null)
        {
            return _templateShimmerLayer;
        }
        if (_shimmerBlocks.Count == 0)
        {
            return _contentLayer ?? this;
        }

        // A named content layer may be just one of several sibling blocks. Select a layer
        // that covers all of them whenever the set changes, never on animation frames.
        Visual common = _shimmerBlocks[0].Border;
        if (_shimmerBlocks.Count == 1 && _contentLayer is not null &&
            (_contentLayer == common || _contentLayer.IsVisualAncestorOf(common)))
        {
            return _contentLayer;
        }
        for (var i = 1; i < _shimmerBlocks.Count && common != this; i++)
        {
            common = common.FindCommonVisualAncestor(_shimmerBlocks[i].Border) ?? this;
        }
        return common as Control ?? this;
    }

    /// <summary>
    /// Re-evaluates the current host's playback conditions without changing the requested
    /// shimmer state or restarting a running shimmer. Has no effect while detached.
    /// </summary>
    protected void UpdateShimmerState()
    {
        if (this.IsAttachedToVisualTree())
        {
            (_isShimmerHost ? this : FindShimmerHost(this))?.UpdateShimmer();
        }
    }

    /// <summary>
    /// Re-resolves the shimmer layer; a running shimmer moves to the new layer.
    /// </summary>
    internal void RefreshShimmerLayer()
    {
        var layer = ResolveShimmerLayer();
        if (!ReferenceEquals(layer, _shimmerLayer))
        {
            StopShimmer();
            ReleaseShimmerVisual();
            _shimmerLayer = layer;
        }
        UpdateShimmer();
    }

    /// <summary>
    /// Stops a running shimmer, restoring the blocks' backgrounds.
    /// </summary>
    internal void StopShimmer()
    {
        if (!IsShimmerRunning)
        {
            return;
        }
        LayoutUpdated -= HandleHostLayoutUpdated;
        UntrackGeometry();
        Send(new SkeletonShimmerStop());
        for (var i = 0; i < _shimmerBlocks.Count; i++)
        {
            _shimmerBlocks[i] = _shimmerBlocks[i].Release();
        }
        ReleaseShimmerColorTokenSubscription();
        IsShimmerRunning = false;
    }

    #endregion

    private static readonly Easing s_defaultShimmerEasing = new SplineEasing(0.25, 0.1, 0.25, 1.0);

    private static readonly ConditionalWeakTable<Border, AbstractSkeleton> s_blockHosts = new();
    private static readonly EventHandler<VisualTreeAttachmentEventArgs> s_blockAttachedHandler = HandleBlockAttached;
    private static readonly EventHandler<VisualTreeAttachmentEventArgs> s_blockDetachedHandler = HandleBlockDetached;

    private readonly List<ShimmerBlock> _shimmerBlocks = [];
    private List<RoundedRect>? _blockScratch;
    private HashSet<Visual>? _geometrySources;
    private bool _geometryDirty;
    private MotionGate? _motionGate;
    private Control? _templateShimmerLayer;
    private Control? _contentLayer;
    private Control? _shimmerLayer;
    private CompositionCustomVisual? _shimmerVisual;
    private Control? _shimmerVisualLayer;
    private RoundedRect[] _sceneBlocks = [];
    private Size _sceneLayerSize;
    private SkeletonShimmerScene? _lastScene;
    private OwnerTokenSet? _shimmerColorTokens;
    private bool _isShimmerHost;

    /// <summary>
    /// True when this skeleton is attached and no qualifying skeleton ancestor hosts it.
    /// </summary>
    internal bool IsShimmerHost => _isShimmerHost;

    internal bool IsShimmerRunning { get; private set; }

    /// <summary>
    /// Blocks registered with this host.
    /// </summary>
    internal int ShimmerBlockCount => _shimmerBlocks.Count;

    internal CompositionCustomVisual? ShimmerVisual => _shimmerVisual;

    internal SkeletonShimmerScene? LastShimmerScene => _lastScene;

    static AbstractSkeleton()
    {
        IsShimmerBlockProperty.Changed.AddClassHandler<Border>(HandleIsShimmerBlockChanged);
    }

    /// <summary>
    /// Re-evaluates whether the shimmer runs when <see cref="IsShimmerEnabled" /> changes, and re-sends the scene while it
    /// runs when the duration, the easing, the shimmer colors or the color token keys change. Overrides must call
    /// the base member.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsShimmerEnabledProperty)
        {
            UpdateShimmer();
        }
        else if (change.Property == MotionDurationProperty)
        {
            if (IsShimmerRunning && MotionDuration > TimeSpan.Zero)
            {
                SendScene();
            }
            else
            {
                UpdateShimmer();
            }
        }
        else if (change.Property == ShimmerColorTokenResourceKeysProperty)
        {
            ReleaseShimmerColorTokenSubscription();
            ResendShimmerScene();
        }
        else if (change.Property == MotionEasingCurveProperty ||
                 change.Property == ShimmerFromColorProperty ||
                 change.Property == ShimmerToColorProperty)
        {
            ResendShimmerScene();
        }
    }

    /// <summary>
    /// Resolves the shimmer host and starts tracking motion only when needed. Overrides must call the base member.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isShimmerHost = FindShimmerHost(this) is null;
        UpdateShimmer();
    }

    /// <summary>
    /// Re-evaluates the shimmer once the whole subtree is attached, which is when the shimmer layer gets its
    /// compositor and the shimmer can actually start. Overrides must call the base member.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        // The layer's composition visual exists only once the whole subtree is attached.
        UpdateShimmer();
    }

    /// <summary>
    /// Stops the shimmer, releases the shimmer visual and the motion gate and gives up the host role; attaching the
    /// skeleton again starts from scratch. Overrides must call the base member.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        StopShimmer();
        ReleaseShimmerVisual();
        ReleaseMotionGate();
        _isShimmerHost = false;
    }

    /// <summary>
    /// Locates the layer the shimmer hangs on in the new template and marks the template as applied, which lets the
    /// shimmer start. Overrides must call the base member.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _templateShimmerLayer = e.NameScope.Find<Control>(ShimmerLayerPart);
        _contentLayer         = e.NameScope.Find<Control>(ContentLayerPart);
        RefreshShimmerLayer();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        // A cleared template has no TemplateApplied callback. Retire the parts once the old
        // root has actually gone, not during a transient style change that reuses the root.
        if (_shimmerLayer is not null && VisualChildren.Count == 0)
        {
            ClearTemplateParts();
        }
        return base.MeasureOverride(availableSize);
    }

    private void ReleaseMotionGate()
    {
        _motionGate?.Dispose();
        _motionGate = null;
    }

    private void HandleShouldRunChanged(bool shouldRun) => UpdateShimmer();

    /// <summary>
    /// Starts or stops the shimmer to match the run conditions.
    /// </summary>
    private void UpdateShimmer()
    {
        if (!_isShimmerHost || _shimmerBlocks.Count == 0 || _shimmerLayer is null || !IsShimmerEnabled || MotionDuration <= TimeSpan.Zero || !CanRunShimmer)
        {
            StopShimmer();
            ReleaseMotionGate();
            return;
        }

        _motionGate ??= new MotionGate(this, HandleShouldRunChanged);
        if (_motionGate.ShouldRun)
        {
            StartShimmer(_shimmerLayer);
        }
        else
        {
            StopShimmer();
        }
    }

    private void StartShimmer(Control layer)
    {
        if (IsShimmerRunning)
        {
            return;
        }
        AttachShimmerVisual(layer);
        if (_shimmerVisual is null)
        {
            // No compositor yet; OnLoaded or the next template or placeholder change retries.
            return;
        }

        for (var i = 0; i < _shimmerBlocks.Count; i++)
        {
            _shimmerBlocks[i] = _shimmerBlocks[i].Suppress();
            TrackGeometry(_shimmerBlocks[i].Border);
        }
        IsShimmerRunning = true;
        LayoutUpdated += HandleHostLayoutUpdated;
        RefreshShimmerScene(true);
        Send(new SkeletonShimmerStart());
    }

    // Hangs the shimmer visual on layer, creating it when layer has a compositor. A visual on another layer is taken
    // off first, so a host owns at most one handler.
    private void AttachShimmerVisual(Control layer)
    {
        if (!ReferenceEquals(layer, _shimmerVisualLayer))
        {
            ReleaseShimmerVisual();
        }
        if (_shimmerVisual is not null ||
            ElementComposition.GetElementVisual(layer)?.Compositor is not { } compositor)
        {
            return;
        }

        _shimmerVisual      = compositor.CreateCustomVisual(new SkeletonShimmerVisualHandler());
        _shimmerVisualLayer = layer;
        ElementComposition.SetElementChildVisual(layer, _shimmerVisual);
    }

    private void ReleaseShimmerVisual()
    {
        if (_shimmerVisual is null)
        {
            return;
        }
        if (_shimmerVisualLayer is not null &&
            ReferenceEquals(ElementComposition.GetElementChildVisual(_shimmerVisualLayer), _shimmerVisual))
        {
            ElementComposition.SetElementChildVisual(_shimmerVisualLayer, null);
        }
        _shimmerVisual      = null;
        _shimmerVisualLayer = null;
        _lastScene          = null;
        _sceneBlocks        = [];
        _sceneLayerSize     = default;
        _blockScratch       = null;
        _geometrySources    = null;
    }

    // A block can move when a wrapper moves even if its own bounds do not change.
    // Shared ancestors are observed once, up to and including the drawing layer.
    private void TrackGeometry(Border block)
    {
        _geometrySources ??= [];
        for (Visual? part = block; part is not null && _geometrySources.Add(part); part = part.GetVisualParent())
        {
            part.PropertyChanged += HandleGeometryChanged;
            if (part.RenderTransform is Transform transform)
            {
                transform.Changed += HandleTransformChanged;
            }
            if (part == _shimmerLayer || part == this)
            {
                break;
            }
        }
    }

    private void UntrackGeometry()
    {
        if (_geometrySources is null)
        {
            return;
        }
        foreach (var part in _geometrySources)
        {
            part.PropertyChanged -= HandleGeometryChanged;
            if (part.RenderTransform is Transform transform)
            {
                transform.Changed -= HandleTransformChanged;
            }
        }
        _geometrySources.Clear();
    }

    private void HandleGeometryChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == BoundsProperty || change.Property == IsVisibleProperty)
        {
            _geometryDirty = true;
            return;
        }

        // Render-only changes may never trigger LayoutUpdated.
        if (change.Property == RenderTransformProperty)
        {
            if (change.OldValue is Transform previous)
            {
                previous.Changed -= HandleTransformChanged;
            }
            if (change.NewValue is Transform current)
            {
                current.Changed += HandleTransformChanged;
            }
        }
        else if (change.Property != RenderTransformOriginProperty &&
                 change.Property != Border.CornerRadiusProperty && change.Property != Border.BorderThicknessProperty)
        {
            return;
        }
        RefreshShimmerScene(false);
    }

    private void HandleTransformChanged(object? sender, EventArgs e) => RefreshShimmerScene(false);

    private void HandleHostLayoutUpdated(object? sender, EventArgs e)
    {
        if (_geometryDirty)
        {
            _geometryDirty = false;
            RefreshShimmerScene(false);
        }
    }

    // Compare the resolved blocks in layer coordinates before allocating an immutable scene.
    private void RefreshShimmerScene(bool force)
    {
        if (_shimmerVisual is null || _shimmerLayer is not { } layer)
        {
            return;
        }
        _blockScratch ??= [];
        _blockScratch.Clear();
        for (var i = 0; i < _shimmerBlocks.Count; i++)
        {
            var block = _shimmerBlocks[i].Border;
            if (!block.IsEffectivelyVisible || block.Bounds.Width <= 0 || block.Bounds.Height <= 0 ||
                block.TransformToVisual(layer) is not { } transform)
            {
                continue;
            }
            // The shimmer is drawn above the block, so it fills only the area inside the border: a border set by a
            // custom style keeps its stroke visible while the band moves.
            var thickness = block.BorderThickness;
            var inner     = new Rect(block.Bounds.Size).Deflate(thickness);
            if (inner.Width <= 0 || inner.Height <= 0)
            {
                continue;
            }
            var rect = inner.TransformToAABB(transform);
            _blockScratch.Add(CreateBlockShape(rect, DeflateCornerRadius(block.CornerRadius, thickness)));
        }

        var layerSize = layer.Bounds.Size;
        if (!force && layerSize == _sceneLayerSize && SameBlocks(_sceneBlocks, _blockScratch))
        {
            return;
        }

        _sceneBlocks        = _blockScratch.ToArray();
        _sceneLayerSize     = layerSize;
        _shimmerVisual.Size = new Vector(layerSize.Width, layerSize.Height);
        SendScene();
    }

    private void ResendShimmerScene()
    {
        if (IsShimmerRunning)
        {
            SendScene();
        }
    }

    private void SendScene()
    {
        var colors = ReadShimmerColors();
        var scene = new SkeletonShimmerScene(_sceneBlocks, _sceneLayerSize.Width,
            colors.From, colors.To, MotionDuration,
            CreateRenderEasing(MotionEasingCurve ?? s_defaultShimmerEasing));
        _lastScene = scene;
        Send(scene);
    }

    private (Color From, Color To) ReadShimmerColors()
    {
        if (_shimmerColorTokens is null && ShimmerColorTokenResourceKeys is { } keys)
        {
            // Only the active compositor host submits a scene. Nested and inactive skeletons do not observe the palette.
            _shimmerColorTokens = new OwnerTokenSet(this, 2, ResendShimmerScene);
            _shimmerColorTokens.SetResourceKey(0, keys.From);
            _shimmerColorTokens.SetResourceKey(1, keys.To);
        }

        var from = _shimmerColorTokens is null || IsSet(ShimmerFromColorProperty)
            ? ToShimmerColor(ShimmerFromColor)
            : ReadShimmerColor(_shimmerColorTokens.GetValue(0), _lastScene?.From ?? Colors.Transparent);
        var to = _shimmerColorTokens is null || IsSet(ShimmerToColorProperty)
            ? ToShimmerColor(ShimmerToColor)
            : ReadShimmerColor(_shimmerColorTokens.GetValue(1), _lastScene?.To ?? Colors.Transparent);
        return (from, to);
    }

    private static Color ReadShimmerColor(object? value, Color previous) => value switch
    {
        IBrush brush => ToShimmerColor(brush),
        Color color => color,
        string text when Color.TryParse(text, out var color) => color,
        _ when ReferenceEquals(value, BindingOperations.DoNothing) => previous,
        _ => Colors.Transparent
    };

    private void ReleaseShimmerColorTokenSubscription()
    {
        _shimmerColorTokens?.Dispose();
        _shimmerColorTokens = null;
    }

    /// <summary>
    /// The easing the render thread evaluates. A <see cref="SplineEasing" /> keeps mutable state (its key spline caches
    /// parameters and rebuilds lazily, and its control points are settable), so the render thread gets a private copy
    /// per scene instead of an instance the UI thread may also use. Avalonia's other built-in easings hold no state
    /// and pass through. A custom <see cref="Easing" /> passes through as well and must therefore be pure: no state
    /// written by <c>Ease</c> and none changed after it is assigned.
    /// </summary>
    private static Easing CreateRenderEasing(Easing easing)
    {
        if (easing is SplineEasing spline)
        {
            return new SplineEasing(spline.X1, spline.Y1, spline.X2, spline.Y2);
        }
        return easing;
    }

    // A solid brush's color with the brush opacity folded into its alpha; any other brush shimmers transparent.
    private static Color ToShimmerColor(IBrush? brush)
    {
        if (brush is not ISolidColorBrush solid)
        {
            return Colors.Transparent;
        }
        var color = solid.Color;
        return Color.FromArgb((byte)Math.Round(color.A * Math.Clamp(solid.Opacity, 0, 1)), color.R, color.G, color.B);
    }

    private void Send(object message)
    {
        _shimmerVisual?.SendHandlerMessage(message);
    }

    private static bool SameBlocks(RoundedRect[] scene, List<RoundedRect> current)
    {
        if (scene.Length != current.Count)
        {
            return false;
        }
        for (var i = 0; i < scene.Length; i++)
        {
            if (!scene[i].Equals(current[i]))
            {
                return false;
            }
        }
        return true;
    }

    // The inner edge's radius at each corner: the outer radius less the larger of the two borders meeting there.
    private static CornerRadius DeflateCornerRadius(CornerRadius radius, Thickness thickness)
    {
        if (thickness == default)
        {
            return radius;
        }
        return new CornerRadius(
            Math.Max(0, radius.TopLeft - Math.Max(thickness.Left, thickness.Top)),
            Math.Max(0, radius.TopRight - Math.Max(thickness.Right, thickness.Top)),
            Math.Max(0, radius.BottomRight - Math.Max(thickness.Right, thickness.Bottom)),
            Math.Max(0, radius.BottomLeft - Math.Max(thickness.Left, thickness.Bottom)));
    }

    // Shrink adjacent radii together when their sum would exceed the length of an edge.
    private static RoundedRect CreateBlockShape(Rect rect, CornerRadius radius)
    {
        var scale = 1d;
        scale = ShrinkFactor(scale, rect.Width, radius.TopLeft + radius.TopRight);
        scale = ShrinkFactor(scale, rect.Width, radius.BottomLeft + radius.BottomRight);
        scale = ShrinkFactor(scale, rect.Height, radius.TopLeft + radius.BottomLeft);
        scale = ShrinkFactor(scale, rect.Height, radius.TopRight + radius.BottomRight);
        return new RoundedRect(rect,
            radius.TopLeft * scale,
            radius.TopRight * scale,
            radius.BottomRight * scale,
            radius.BottomLeft * scale);
    }

    private static double ShrinkFactor(double scale, double length, double sum)
    {
        return sum > length && sum > 0 ? Math.Min(scale, length / sum) : scale;
    }

    #region 微光块登记

    /// <summary>
    /// The shimmer host for a visual: the outermost qualifying <see cref="AbstractSkeleton" /> among its visual
    /// ancestors, or null. Any skeleton qualifies except a composite one, which qualifies only when the visual lies
    /// inside its placeholder; a composite's content is outside its shimmer.
    /// </summary>
    private static AbstractSkeleton? FindShimmerHost(Visual visual)
    {
        AbstractSkeleton? host = null;
        AbstractCompositeSkeleton? placeholderOwner = null;
        var current = visual;
        while (current is not null)
        {
            if (current is Control control &&
                control.TemplatedParent is AbstractCompositeSkeleton owner &&
                ReferenceEquals(owner.Placeholder, control))
            {
                placeholderOwner = owner;
            }
            var parent = current.GetVisualParent();
            if (parent is AbstractSkeleton skeleton &&
                (skeleton is not AbstractCompositeSkeleton composite || ReferenceEquals(composite, placeholderOwner)))
            {
                host = skeleton;
            }
            current = parent;
        }
        return host;
    }

    private static void HandleIsShimmerBlockChanged(Border border, AvaloniaPropertyChangedEventArgs e)
    {
        border.AttachedToVisualTree   -= s_blockAttachedHandler;
        border.DetachedFromVisualTree -= s_blockDetachedHandler;
        UnregisterBlock(border);
        if (e.GetNewValue<bool>())
        {
            border.AttachedToVisualTree   += s_blockAttachedHandler;
            border.DetachedFromVisualTree += s_blockDetachedHandler;
            if (border.IsAttachedToVisualTree())
            {
                RegisterBlock(border);
            }
        }
    }

    private static void HandleBlockAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Border border)
        {
            RegisterBlock(border);
        }
    }

    private static void HandleBlockDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Border border)
        {
            UnregisterBlock(border);
        }
    }

    private static void RegisterBlock(Border border)
    {
        UnregisterBlock(border);
        if (FindShimmerHost(border) is not { } host)
        {
            return;
        }
        s_blockHosts.AddOrUpdate(border, host);
        host.AddShimmerBlock(border);
    }

    private static void UnregisterBlock(Border border)
    {
        if (s_blockHosts.TryGetValue(border, out var host))
        {
            s_blockHosts.Remove(border);
            host.RemoveShimmerBlock(border);
        }
    }

    private void AddShimmerBlock(Border border)
    {
        var block = new ShimmerBlock(border, null);
        if (IsShimmerRunning)
        {
            block = block.Suppress();
            TrackGeometry(border);
        }
        _shimmerBlocks.Add(block);
        RefreshShimmerLayer();
        if (IsShimmerRunning && border.Bounds.Width > 0 && border.Bounds.Height > 0)
        {
            RefreshShimmerScene(false);
        }
    }

    private void RemoveShimmerBlock(Border border)
    {
        for (var i = 0; i < _shimmerBlocks.Count; i++)
        {
            if (ReferenceEquals(_shimmerBlocks[i].Border, border))
            {
                _shimmerBlocks[i].Release();
                _shimmerBlocks.RemoveAt(i);
                break;
            }
        }
        RefreshShimmerLayer();
        if (IsShimmerRunning)
        {
            // The old visual path may already have been severed by the time the block detaches.
            UntrackGeometry();
            foreach (var remaining in _shimmerBlocks)
            {
                TrackGeometry(remaining.Border);
            }
            RefreshShimmerScene(false);
        }
    }

    // A registered block and, while the shimmer runs, the animation-priority null that hides its own background so
    // the base color is not painted twice under the band.
    private readonly record struct ShimmerBlock(Border Border, IDisposable? Suppression)
    {
        public ShimmerBlock Suppress()
        {
            if (Suppression is not null)
            {
                return this;
            }
            return this with { Suppression = Border.SetValue(Border.BackgroundProperty, null, BindingPriority.Animation) };
        }

        public ShimmerBlock Release()
        {
            Suppression?.Dispose();
            return this with { Suppression = null };
        }
    }

    #endregion
}

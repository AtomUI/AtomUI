using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Controls.Utils;
using AtomUI.Data;
using AtomUI.Media;
using AtomUI.Native;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal class ShadowsAwareContainer : Decorator
{
    #region 公共属性定义

    public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
        Border.BoxShadowProperty.AddOwner<ShadowsAwareContainer>();

    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        Border.CornerRadiusProperty.AddOwner<ShadowsAwareContainer>();

    public static readonly StyledProperty<bool> IsOverlayModeProperty =
        AvaloniaProperty.Register<ShadowsAwareContainer, bool>(nameof(IsOverlayMode));

    public BoxShadows BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }

    public CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public bool IsOverlayMode
    {
        get => GetValue(IsOverlayModeProperty);
        set => SetValue(IsOverlayModeProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> SurfaceBackgroundProperty =
        Popup.SurfaceBackgroundProperty.AddOwner<ShadowsAwareContainer>();

    internal static readonly StyledProperty<Thickness> SurfaceBorderThicknessProperty =
        AvaloniaProperty.Register<ShadowsAwareContainer, Thickness>(nameof(SurfaceBorderThickness));

    internal IBrush? SurfaceBackground
    {
        get => GetValue(SurfaceBackgroundProperty);
        set => SetValue(SurfaceBackgroundProperty, value);
    }

    internal Thickness SurfaceBorderThickness
    {
        get => GetValue(SurfaceBorderThicknessProperty);
        set => SetValue(SurfaceBorderThicknessProperty, value);
    }

    #endregion

    #region 内部协作 API

    /// <summary>
    /// Content shape (the rounded body and any visible arrow, excluding the shadow), as DIP
    /// geometry in the coordinate system of <paramref name="relativeTo" />, or <c>null</c> when it cannot be
    /// computed. Use it only while no motion transform is applied: the corner radius is treated as unscaled, and
    /// the transform contributes only the bounding rectangle.
    /// </summary>
    internal PopupContentShape? GetContentShape(Visual relativeTo)
    {
        if (this.TransformToVisual(relativeTo) is not { } transform)
        {
            return null;
        }

        var body = _frameRenderer?.Bounds ?? Child?.Bounds ?? default;
        if (body.Width <= 0 || body.Height <= 0)
        {
            return null;
        }

        var arrowBounds = default(Rect);
        var arrowSide   = PopupArrowSide.None;
        // ArrowIndicatorLayoutBounds is relative to the docked strip in the template (for bottom and right
        // arrows its origin differs from the ArrowDecoratedBox origin), so the arrow layout part itself is transformed
        // into the target coordinate system.
        if (_frameRenderer is not null &&
            _arrowDecoratedBox is { IsArrowVisible: true, ArrowIndicatorLayoutPart: { IsVisible: true } arrowLayout } box &&
            arrowLayout.TransformToVisual(relativeTo) is { } arrowTransform)
        {
            arrowBounds = new Rect(arrowLayout.Bounds.Size).TransformToAABB(arrowTransform);
            arrowSide = box.ArrowDirection switch
            {
                Direction.Left => PopupArrowSide.Left,
                Direction.Top => PopupArrowSide.Top,
                Direction.Right => PopupArrowSide.Right,
                _ => PopupArrowSide.Bottom
            };
        }

        return new PopupContentShape(body.TransformToAABB(transform), CornerRadius, arrowBounds, arrowSide);
    }

    #endregion

    private PopupFrameRenderer? _frameRenderer;
    private CompositeDisposable? _frameRenderBindings;
    private readonly List<ContentPresenter> _contentPresenterChain = [];
    private CompositeDisposable? _surfaceBindings;
    private AbstractArrowDecoratedBox? _arrowDecoratedBox;
    private bool _isContentSurfaceTrackingActive;

    private bool HasBoxShadow => BoxShadow.Count != 0;
    private bool HasSurfaceBackground => SurfaceBackground is not null;
    
    static ShadowsAwareContainer()
    {
        ClipToBoundsProperty.OverrideDefaultValue<ShadowsAwareContainer>(false);
        ChildProperty.Changed.AddClassHandler<ShadowsAwareContainer>((x, e) => x.ChildChanged(e));
        BoxShadowProperty.Changed.AddClassHandler<ShadowsAwareContainer>((x, _) =>
        {
            if (x.HasBoxShadow)
            {
                x.EnsureFrameRenderer();
            }
        });
        SurfaceBackgroundProperty.Changed.AddClassHandler<ShadowsAwareContainer>((x, _) =>
        {
            if (x.HasSurfaceBackground)
            {
                x.EnsureFrameRenderer();
            }
        });
        AffectsMeasure<ShadowsAwareContainer>(BoxShadowProperty, IsOverlayModeProperty);
        AffectsRender<ShadowsAwareContainer>(CornerRadiusProperty);
    }

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        _isContentSurfaceTrackingActive = true;
        ConfigureContentSurface();
        var popup = this.FindLogicalAncestorOfType<Popup>();
        if (popup != null)
        {
            // The popup owns this runtime host across visual roots and has no template path to it.
            _frameRenderBindings?.Dispose();
            _frameRenderBindings = new CompositeDisposable(2)
            {
                BindUtils.RelayBind(popup, Popup.FrameShadowProperty, this, BoxShadowProperty),
                BindUtils.RelayBind(popup, Popup.SurfaceBackgroundProperty, this, SurfaceBackgroundProperty)
            };
        }
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        _isContentSurfaceTrackingActive = false;
        ClearContentSurfaceTracking();
        _frameRenderBindings?.Dispose();
        _frameRenderBindings = null;
        base.OnDetachedFromLogicalTree(e);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var shadowThickness = !IsOverlayMode && HasBoxShadow
            ? GetEffectiveShadowThickness(BoxShadow.Thickness())
            : default;
        var size = base.MeasureOverride(availableSize.Deflate(shadowThickness));
        return size.Inflate(shadowThickness);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (!IsOverlayMode)
        {
            var shadowThickness = HasBoxShadow
                ? GetEffectiveShadowThickness(BoxShadow.Thickness())
                : default;
            Child?.Arrange(new Rect(finalSize).Deflate(shadowThickness).Deflate(Padding));
        }
        else
        {
            finalSize = base.ArrangeOverride(finalSize);
        }
        
        if (_frameRenderer != null)
        {
            var shadowBounds = Child?.Bounds ?? default;
            if (_arrowDecoratedBox is { } box && box.TryGetCurrentMaskBounds(this, out var bodyBounds))
            {
                // The presenter can round its bounds wider than the actual body. Using those bounds for the
                // shadow cutout leaves a transparent strip beyond the body's outline.
                shadowBounds = bodyBounds;
            }
            _frameRenderer.Arrange(shadowBounds);
        }
        return finalSize;
    }

    private void ChildChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (HasBoxShadow || HasSurfaceBackground)
        {
            EnsureFrameRenderer();
        }

        if (_isContentSurfaceTrackingActive)
        {
            ConfigureContentSurface();
        }
    }

    private Thickness GetEffectiveShadowThickness(Thickness shadowThickness)
    {
        if (_arrowDecoratedBox is not { IsArrowVisible: true } box)
        {
            return shadowThickness;
        }

        var left   = shadowThickness.Left;
        var top    = shadowThickness.Top;
        var right  = shadowThickness.Right;
        var bottom = shadowThickness.Bottom;
        
        var bounds = box.ArrowIndicatorLayoutBounds;
        switch (box.ArrowDirection)
        {
            case Direction.Left:
                left = Math.Max(left - bounds.Width, 0);
                break;
            case Direction.Right:
                right = Math.Max(right - bounds.Width, 0);
                break;
            case Direction.Top:
                top = Math.Max(top - bounds.Height, 0);
                break;
            case Direction.Bottom:
                bottom = Math.Max(bottom - bounds.Height, 0);
                break;
        }

        return new Thickness(left, top, right, bottom);
    }

    private void EnsureFrameRenderer()
    {
        if (_frameRenderer != null)
        {
            return;
        }

        // This decorator has no ControlTemplate. Its renderer lives in the same visual and logical tree.
        _frameRenderer = new PopupFrameRenderer();
        _frameRenderer[!PopupFrameRenderer.BoxShadowProperty]         = this[!BoxShadowProperty];
        _frameRenderer[!PopupFrameRenderer.CornerRadiusProperty]      = this[!CornerRadiusProperty];
        _frameRenderer[!PopupFrameRenderer.SurfaceBackgroundProperty] = this[!SurfaceBackgroundProperty];
        _frameRenderer[!PopupFrameRenderer.SurfaceBorderThicknessProperty] = this[!SurfaceBorderThicknessProperty];
        ((ISetLogicalParent)_frameRenderer).SetParent(this);
        VisualChildren.Insert(0, _frameRenderer);
        LogicalChildren.Insert(0, _frameRenderer);
    }

    private void ConfigureContentSurface()
    {
        ClearContentSurfaceTracking();

        Control? surface = Child;
        while (surface is ContentPresenter presenter)
        {
            presenter.PropertyChanged += HandleContentPresenterPropertyChanged;
            _contentPresenterChain.Add(presenter);
            surface = presenter.Child;
        }

        ConfigureShadowsInfo(surface);
    }

    private void ClearContentSurfaceTracking()
    {
        foreach (var presenter in _contentPresenterChain)
        {
            presenter.PropertyChanged -= HandleContentPresenterPropertyChanged;
        }
        _contentPresenterChain.Clear();

        _surfaceBindings?.Dispose();
        _surfaceBindings = null;
        _arrowDecoratedBox = null;
    }

    private void HandleContentPresenterPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ContentPresenter.ChildProperty)
        {
            ConfigureContentSurface();
        }
    }

    private void HandleContentDecoratorPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BoundsProperty && _frameRenderer is not null)
        {
            InvalidateArrange();
        }
    }

    private void ConfigureShadowsInfo(Control? child)
    {
        // This runtime surface can sit behind multiple content presenters and a separate popup root.
        // Its identity and the body of its current template determine which bindings the frame owns.
        var bindings = _surfaceBindings = new CompositeDisposable();
        if (child is IArrowAwareShadowMaskInfoProvider provider)
        {
            if (child is TemplatedControl presenter)
            {
                presenter.TemplateApplied += HandleSurfaceTemplateApplied;
                bindings.Add(Disposable.Create(() => presenter.TemplateApplied -= HandleSurfaceTemplateApplied));
            }
            else if (child is Decorator decorator)
            {
                decorator.PropertyChanged += HandleDecoratorPropertyChanged;
                bindings.Add(Disposable.Create(() => decorator.PropertyChanged -= HandleDecoratorPropertyChanged));
            }

            var box = _arrowDecoratedBox = provider.GetArrowDecoratedBox();
            if (box is null)
            {
                SetCurrentValue(CornerRadiusProperty, default);
                SetCurrentValue(SurfaceBorderThicknessProperty, default(Thickness));
                return;
            }

            // The presenter can replace the box, or the same box can replace its own template independently.
            if (!ReferenceEquals(box, child))
            {
                box.TemplateApplied += HandleSurfaceTemplateApplied;
                bindings.Add(Disposable.Create(() => box.TemplateApplied -= HandleSurfaceTemplateApplied));
            }
            box.PropertyChanged += HandleBoxPropertyChanged;
            bindings.Add(Disposable.Create(() => box.PropertyChanged -= HandleBoxPropertyChanged));
            if (box.ContentDecorator is { } body)
            {
                bindings.Add(BindUtils.RelayBind(body, Border.CornerRadiusProperty, this, CornerRadiusProperty));
                body.PropertyChanged += HandleContentDecoratorPropertyChanged;
                bindings.Add(Disposable.Create(() => body.PropertyChanged -= HandleContentDecoratorPropertyChanged));
            }
            else
            {
                bindings.Add(BindUtils.RelayBind(box, TemplatedControl.CornerRadiusProperty, this, CornerRadiusProperty));
            }
            if (box.ArrowIndicatorLayoutPart is { } layout)
            {
                layout.PropertyChanged += HandleArrowLayoutPropertyChanged;
                bindings.Add(Disposable.Create(() => layout.PropertyChanged -= HandleArrowLayoutPropertyChanged));
            }
            bindings.Add(BindUtils.RelayBind(box, ArrowDecoratedBox.BorderThicknessProperty, this, SurfaceBorderThicknessProperty));
            return;
        }

        SetCurrentValue(SurfaceBorderThicknessProperty, default(Thickness));
        if (child is Border border)
        {
            bindings.Add(BindUtils.RelayBind(border, Border.CornerRadiusProperty, this, CornerRadiusProperty));
        }
        else if (child is TemplatedControl control)
        {
            bindings.Add(BindUtils.RelayBind(control, TemplatedControl.CornerRadiusProperty, this, CornerRadiusProperty));
        }
        else
        {
            SetCurrentValue(CornerRadiusProperty, default);
        }
    }

    private void HandleDecoratorPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ChildProperty)
        {
            ConfigureContentSurface();
        }
    }

    private void HandleBoxPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TemplatedControl.TemplateProperty)
        {
            // TemplateApplied is not raised when the box loses its template.
            ConfigureContentSurface();
            InvalidateMeasure();
        }
        else if (e.Property == ArrowDecoratedBox.ArrowDirectionProperty || e.Property == ArrowDecoratedBox.IsArrowVisibleProperty)
        {
            InvalidateMeasure();
        }
    }

    private void HandleArrowLayoutPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        // Sliding the arrow along its edge never changes how much space the shadow occupies.
        if (e.Property == BoundsProperty && e.GetOldValue<Rect>().Size != e.GetNewValue<Rect>().Size)
        {
            InvalidateMeasure();
        }
    }

    private void HandleSurfaceTemplateApplied(object? sender, TemplateAppliedEventArgs e)
    {
        ConfigureContentSurface();
        InvalidateMeasure();
    }

    private sealed class PopupFrameRenderer : Control
    {
        #region 公共属性定义

        public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
            AvaloniaProperty.Register<PopupFrameRenderer, BoxShadows>(nameof(BoxShadow));

        public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
            AvaloniaProperty.Register<PopupFrameRenderer, CornerRadius>(nameof(CornerRadius));

        public static readonly StyledProperty<IBrush?> SurfaceBackgroundProperty =
            AvaloniaProperty.Register<PopupFrameRenderer, IBrush?>(nameof(SurfaceBackground));

        public static readonly StyledProperty<Thickness> SurfaceBorderThicknessProperty =
            AvaloniaProperty.Register<PopupFrameRenderer, Thickness>(nameof(SurfaceBorderThickness));

        public BoxShadows BoxShadow
        {
            get => GetValue(BoxShadowProperty);
            set => SetValue(BoxShadowProperty, value);
        }

        public CornerRadius CornerRadius
        {
            get => GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public IBrush? SurfaceBackground
        {
            get => GetValue(SurfaceBackgroundProperty);
            set => SetValue(SurfaceBackgroundProperty, value);
        }

        public Thickness SurfaceBorderThickness
        {
            get => GetValue(SurfaceBorderThicknessProperty);
            set => SetValue(SurfaceBorderThicknessProperty, value);
        }

        #endregion

        // The painted shadows: BoxShadow without its outline rings while the surface has its own border; rebuilt only when
        // either changes. Layout keeps using BoxShadow, the value Popup places the surface with.
        private BoxShadows _paintedShadow;

        static PopupFrameRenderer()
        {
            ClipToBoundsProperty.OverrideDefaultValue<PopupFrameRenderer>(false);
            AffectsRender<PopupFrameRenderer>(BoxShadowProperty, CornerRadiusProperty, SurfaceBackgroundProperty,
                SurfaceBorderThicknessProperty);
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == BoxShadowProperty || change.Property == SurfaceBorderThicknessProperty)
            {
                _paintedShadow = SurfaceBorderThickness != default ? WithoutOutlineRings(BoxShadow) : BoxShadow;
            }
        }

        public override void Render(DrawingContext context)
        {
            var bounds = new Rect(Bounds.Size);
            if ((BoxShadow.Count == 0 && SurfaceBackground is null) ||
                bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            var roundedRect = RoundRectGeometryBuilder.BuildOuterRoundedRect(
                bounds, CornerRadius, SurfaceBorderThickness);
            var fill = SurfaceBackground ?? Brushes.Transparent;
            context.DrawRectangle(fill, null, roundedRect, _paintedShadow);
        }

        /// <summary>
        /// Drops the outline rings, the outer shadows with no offset, no blur and a positive spread, which stand in
        /// for a border on surfaces that have none.
        /// </summary>
        private static BoxShadows WithoutOutlineRings(BoxShadows shadows)
        {
            var kept = new List<BoxShadow>(shadows.Count);
            foreach (var shadow in shadows)
            {
                var isRing = !shadow.IsInset && shadow.OffsetX == 0 && shadow.OffsetY == 0 && shadow.Blur == 0 &&
                             shadow.Spread > 0;
                if (!isRing)
                {
                    kept.Add(shadow);
                }
            }

            if (kept.Count == shadows.Count)
            {
                return shadows;
            }

            return kept.Count switch
            {
                0 => default,
                1 => new BoxShadows(kept[0]),
                _ => new BoxShadows(kept[0], kept.GetRange(1, kept.Count - 1).ToArray())
            };
        }
    }
}

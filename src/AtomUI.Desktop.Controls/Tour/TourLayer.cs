using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Controls.Utils;
using AtomUI.Media;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia.Rendering;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal sealed class TourLayer : Control, IMotionAwareControl, ICustomHitTest
{
    #region 公共属性定义
    public static readonly StyledProperty<Rect> TargetRegionProperty =
        AvaloniaProperty.Register<TourLayer, Rect>(nameof(TargetRegion));

    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        AvaloniaProperty.Register<TourLayer, IBrush?>(nameof(Background));

    public static readonly StyledProperty<CornerRadius> TargetRegionCornerRadiusProperty =
        AvaloniaProperty.Register<TourLayer, CornerRadius>(nameof(TargetRegionCornerRadius));

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TourLayer>();

    public Rect TargetRegion
    {
        get => GetValue(TargetRegionProperty);
        set => SetValue(TargetRegionProperty, value);
    }

    public IBrush? Background
    {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    public CornerRadius TargetRegionCornerRadius
    {
        get => GetValue(TargetRegionCornerRadiusProperty);
        set => SetValue(TargetRegionCornerRadiusProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    #endregion

    private readonly RectangleGeometry _layerGeometry = new();
    private CombinedGeometry? _combinedGeometry;
    private Rect _combinedLayerRect;
    private Rect _requestedRegion;
    private Rect _combinedTargetRegion;
    private CornerRadius _combinedTargetRegionCornerRadius;

    internal bool IsInteractive { get; set; }

    protected override bool BypassFlowDirectionPolicies => true;

    static TourLayer()
    {
        AffectsRender<TourLayer>(BackgroundProperty, TargetRegionProperty, TargetRegionCornerRadiusProperty);
    }

    public sealed override void Render(DrawingContext context)
    {
        context.DrawGeometry(Background, null, GetCombinedGeometry());
    }

    public bool HitTest(Point point)
    {
        return new Rect(Bounds.Size).Contains(point) &&
               (!IsInteractive || !TargetRegion.Contains(point) || GetCombinedGeometry().FillContains(point));
    }

    #region 内部协作 API

    // The public value can be an intermediate animation frame. Compare the requested endpoint so that
    // unrelated layout passes cannot restart a transition that is already in flight.
    internal void SetRegion(Rect region)
    {
        if (_requestedRegion != region)
        {
            _requestedRegion = region;
            TargetRegion = region;
        }
    }

    internal void Attach(Tour owner)
    {
        // The manager retains the visual. Logical ownership follows the open tour so its semantic styles
        // reach the mask, including when the tour is scoped to a nested layer manager.
        if (Parent is not null)
        {
            ((ISetLogicalParent)this).SetParent(null);
        }
        ((ISetLogicalParent)this).SetParent(owner);
    }

    internal void Release(Tour owner)
    {
        if (ReferenceEquals(Parent, owner))
        {
            IsMotionEnabled = false;
            IsVisible = false;
            ClearValue(BackgroundProperty);
            _requestedRegion = default;
            ClearValue(TargetRegionProperty);
            ClearValue(TargetRegionCornerRadiusProperty);
            ((ISetLogicalParent)this).SetParent(null);
        }
    }

    #endregion

    private Geometry GetCombinedGeometry()
    {
        var layerRect                = new Rect(Bounds.Size);
        var targetRegion            = TargetRegion;
        var targetRegionCornerRadius = TargetRegionCornerRadius;

        if (_combinedGeometry is not null &&
            _combinedLayerRect == layerRect &&
            _combinedTargetRegion == targetRegion &&
            _combinedTargetRegionCornerRadius == targetRegionCornerRadius)
        {
            return _combinedGeometry;
        }

        _combinedLayerRect                = layerRect;
        _combinedTargetRegion            = targetRegion;
        _combinedTargetRegionCornerRadius = targetRegionCornerRadius;
        _layerGeometry.Rect               = layerRect;
        var radius = CornerRadiusUtils.ScaleToSize(targetRegionCornerRadius, targetRegion.Width, targetRegion.Height);
        var points = RoundRectGeometryBuilder.CalculateRoundedCornersRectangleWinUI(
            targetRegion, default, radius, BackgroundSizing.OuterBorderEdge);
        var cutout = new StreamGeometry();
        using (var path = cutout.Open())
        {
            RoundRectGeometryBuilder.DrawRoundedCornersRectangle(path, ref points);
        }

        _combinedGeometry = new CombinedGeometry(GeometryCombineMode.Exclude, _layerGeometry, cutout);
        return _combinedGeometry;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        e.Handled = true;
    }

    public static TourLayer? GetTourLayer(Visual visual)
    {
        var manager = LayerLadder.FindTopLevelLayerManager(visual);
        if (manager == null)
        {
            return null;
        }

        var tourLayer = VisualLayerManagerUtils.FindLayer<TourLayer>(manager);
        if (tourLayer == null)
        {
            tourLayer = new TourLayer()
            {
                IsVisible = false
            };

            tourLayer.Classes.Add(TourSemanticParts.PopupMaskClass);
            LayerLadder.AddLayer(manager, tourLayer, LayerLadder.Tour);
        }
        return tourLayer;
    }
}

using AtomUI.Animations;
using AtomUI.Controls.Commons;
using AtomUI.Media;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace AtomUI.Controls;

/// <summary>
/// Renders the sliding knob and optional loading indicator inside a toggle switch template.
/// </summary>
public class SwitchKnob : TemplatedControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="KnobBoxShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadow?> KnobBoxShadowProperty =
        AvaloniaProperty.Register<SwitchKnob, BoxShadow?>(nameof(KnobBoxShadow));

    /// <summary>
    /// Identifies the <see cref="KnobCornerRadius" /> property.
    /// </summary>
    public static readonly StyledProperty<CornerRadius?> KnobCornerRadiusProperty =
        AvaloniaProperty.Register<SwitchKnob, CornerRadius?>(nameof(KnobCornerRadius));

    /// <summary>
    /// Identifies the <see cref="LoadIndicatorBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> LoadIndicatorBrushProperty =
        AvaloniaProperty.Register<SwitchKnob, IBrush?>(nameof(LoadIndicatorBrush));

    /// <summary>
    /// Identifies the <see cref="KnobWidthExtension" /> property.
    /// </summary>
    public static readonly StyledProperty<double> KnobWidthExtensionProperty =
        AvaloniaProperty.Register<SwitchKnob, double>(nameof(KnobWidthExtension));

    /// <summary>
    /// Identifies the <see cref="IsLoading" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsLoadingProperty =
        AvaloniaProperty.Register<SwitchKnob, bool>(nameof(IsLoading));

    /// <summary>
    /// Shadow rendered beneath the knob surface, or <see langword="null" /> for no shadow.
    /// </summary>
    public BoxShadow? KnobBoxShadow
    {
        get => GetValue(KnobBoxShadowProperty);
        set => SetValue(KnobBoxShadowProperty, value);
    }

    /// <summary>
    /// Corner radius of the knob surface, or <see langword="null" /> to draw a circle or capsule pill.
    /// </summary>
    public CornerRadius? KnobCornerRadius
    {
        get => GetValue(KnobCornerRadiusProperty);
        set => SetValue(KnobCornerRadiusProperty, value);
    }

    /// <summary>
    /// Brush of the loading arc that the knob draws while it is loading. The switch theme sets it on the knob part
    /// from the <c>OffStateLoadIndicatorColor</c> Token and, while the switch is checked, from the
    /// <c>SwitchColor</c> Token. The default theme supplies the standalone brush.
    /// </summary>
    public IBrush? LoadIndicatorBrush
    {
        get => GetValue(LoadIndicatorBrushProperty);
        set => SetValue(LoadIndicatorBrushProperty, value);
    }

    /// <summary>
    /// Extra width of the knob, in DIPs, on top of the resting knob width while pressed and press stretch is
    /// enabled; <c>0</c> otherwise. The switch template forwards this value to the knob.
    /// </summary>
    public double KnobWidthExtension
    {
        get => GetValue(KnobWidthExtensionProperty);
        set => SetValue(KnobWidthExtensionProperty, value);
    }

    /// <summary>
    /// Shows the loading arc. The default is false. A switch template binds this to the host in one direction.
    /// </summary>
    public bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<int> RotationProperty =
        AvaloniaProperty.Register<SwitchKnob, int>(nameof(Rotation));

    internal static readonly StyledProperty<Size> KnobSizeProperty =
        AvaloniaProperty.Register<SwitchKnob, Size>(nameof(KnobSize));

    /// <summary>
    /// Identifies the <see cref="LoadIndicatorThickness" /> property.
    /// </summary>
    internal static readonly StyledProperty<double> LoadIndicatorThicknessProperty =
        AvaloniaProperty.Register<SwitchKnob, double>(nameof(LoadIndicatorThickness));

    internal static readonly StyledProperty<TimeSpan> LoadingAnimationDurationProperty =
        AvaloniaProperty.Register<SwitchKnob, TimeSpan>(nameof(LoadingAnimationDuration));

    internal int Rotation
    {
        get => GetValue(RotationProperty);
        set => SetValue(RotationProperty, value);
    }

    /// <summary>
    /// The resting size supplied by the switch template. Pressing stretches only the painted bounds.
    /// </summary>
    internal Size KnobSize
    {
        get => GetValue(KnobSizeProperty);
        set => SetValue(KnobSizeProperty, value);
    }

    internal double LoadIndicatorThickness
    {
        get => GetValue(LoadIndicatorThicknessProperty);
        set => SetValue(LoadIndicatorThicknessProperty, value);
    }

    /// <summary>
    /// Duration of one turn of the loading arc. A change restarts a running rotation with the new duration.
    /// <see cref="TimeSpan.Zero" /> keeps the arc from rotating. The switch theme sets it from the
    /// <c>LoadingAnimationDuration</c> Token.
    /// </summary>
    internal TimeSpan LoadingAnimationDuration
    {
        get => GetValue(LoadingAnimationDurationProperty);
        set => SetValue(LoadingAnimationDurationProperty, value);
    }

    #endregion

    private IDisposable? _loadingAnimation;
    private MotionGate? _loadingMotionGate;
    private IPen? _loadIndicatorPen;

    static SwitchKnob()
    {
        AffectsRender<SwitchKnob>(
            BackgroundProperty, IsLoadingProperty, RotationProperty, KnobSizeProperty, KnobWidthExtensionProperty,
            KnobCornerRadiusProperty, LoadIndicatorBrushProperty, LoadIndicatorThicknessProperty);
        AffectsMeasure<SwitchKnob>(KnobSizeProperty);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateLoading();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseLoading();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsLoadingProperty)
        {
            UpdateLoading();
        }
        else if (change.Property == LoadingAnimationDurationProperty && _loadingMotionGate?.ShouldRun == true)
        {
            StartLoadingAnimation();
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        return KnobSize;
    }

    /// <inheritdoc />
    public sealed override void Render(DrawingContext context)
    {
        var renderWidth = Bounds.Width + KnobWidthExtension;
        var targetRect  = new Rect(0, 0, renderWidth, Bounds.Height);
        if (KnobCornerRadius is { } knobCornerRadius)
        {
            var clampedRadius = CornerRadiusUtils.ClampToSize(knobCornerRadius, targetRect.Width, targetRect.Height);
            context.DrawRectangle(Background, null, new RoundedRect(targetRect, clampedRadius));
        }
        else if (MathUtils.AreClose(renderWidth, targetRect.Height))
        {
            context.DrawEllipse(Background, null, targetRect);
        }
        else
        {
            context.DrawPilledRect(Background, null, targetRect);
        }

        if (!IsLoading || LoadIndicatorThickness <= 0)
        {
            return;
        }

        var diameter = Math.Min(Bounds.Width, targetRect.Height) - 5;
        if (diameter <= 0)
        {
            return;
        }

        PenUtils.TryModifyOrCreate(ref _loadIndicatorPen, LoadIndicatorBrush, LoadIndicatorThickness,
            lineCap: PenLineCap.Round);
        var arc = new Rect(-diameter / 2, -diameter / 2, diameter, diameter);
        using var center = context.PushTransform(Matrix.CreateTranslation(targetRect.Center.X, targetRect.Center.Y));
        using var rotation = context.PushTransform(Matrix.CreateRotation(Rotation * Math.PI / 180));
        context.DrawArc(_loadIndicatorPen, arc, 0, 90);
    }

    private void UpdateLoading()
    {
        if (!IsLoading || !this.IsAttachedToVisualTree())
        {
            ReleaseLoading();
            return;
        }

        _loadingMotionGate ??= new MotionGate(this, HandleLoadingGateChanged);
        HandleLoadingGateChanged(_loadingMotionGate.ShouldRun);
    }

    private void ReleaseLoading()
    {
        _loadingMotionGate?.Dispose();
        _loadingMotionGate = null;
        _loadIndicatorPen = null;
        StopLoadingAnimation();
    }

    private void HandleLoadingGateChanged(bool animate)
    {
        if (animate)
        {
            StartLoadingAnimation();
        }
        else
        {
            StopLoadingAnimation();
        }
    }

    private void StopLoadingAnimation()
    {
        var animation = _loadingAnimation;
        _loadingAnimation = null;
        animation?.Dispose();
    }

    private void StartLoadingAnimation()
    {
        StopLoadingAnimation();
        var duration = LoadingAnimationDuration;
        if (!IsLoading || _loadingMotionGate?.ShouldRun != true || duration <= TimeSpan.Zero)
        {
            return;
        }

        var loadingAnimation = new Animation
        {
            Duration = duration,
            Children =
            {
                new KeyFrame { KeyTime = TimeSpan.Zero, Setters = { new Setter(RotationProperty, 0) } },
                new KeyFrame { KeyTime = duration, Setters = { new Setter(RotationProperty, 360) } }
            }
        };
        // Duration is a runtime snapshot and loading has explicit start/stop
        // ownership; putting this in ControlTheme would require duplicate state.
        var subscription = loadingAnimation.PlayLoop(this, RotationProperty);
        if (IsLoading && this.IsAttachedToVisualTree() && _loadingAnimation is null)
        {
            _loadingAnimation = subscription;
        }
        else
        {
            subscription.Dispose();
        }
    }
}

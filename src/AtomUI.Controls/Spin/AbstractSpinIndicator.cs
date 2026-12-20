using System.Collections.Specialized;
using AtomUI.Animations;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Metadata;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.Rendering.Composition.Animations;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base of the loading indicator that <see cref="AbstractSpin" /> shows over its content. It switches between the
/// built-in four-dot indicator and the custom indicator, and runs the animation of the shown one while the control
/// is loaded, visible, and active in the foreground. A derived control supplies the template; in
/// <see cref="IndicatorAnimationMode.Custom" /> mode it also supplies the animation.
/// </summary>
public abstract class AbstractSpinIndicator : TemplatedControl, ICustomizableSizeTypeAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<AbstractSpinIndicator>();

    /// <summary>
    /// Identifies the <see cref="CustomIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> CustomIndicatorProperty =
        AbstractSpin.CustomIndicatorProperty.AddOwner<AbstractSpinIndicator>();

    /// <summary>
    /// Identifies the <see cref="CustomIndicatorTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> CustomIndicatorTemplateProperty =
        AbstractSpin.CustomIndicatorTemplateProperty.AddOwner<AbstractSpinIndicator>();

    /// <summary>
    /// Identifies the <see cref="MotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<AbstractSpinIndicator>();

    /// <summary>
    /// Identifies the <see cref="MotionEasingCurve" /> property.
    /// </summary>
    public static readonly StyledProperty<Easing?> MotionEasingCurveProperty =
        AbstractSpin.MotionEasingCurveProperty.AddOwner<AbstractSpinIndicator>();

    /// <summary>
    /// Identifies the <see cref="IndicatorSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> IndicatorSizeProperty =
        AvaloniaProperty.Register<AbstractSpinIndicator, double>(nameof(IndicatorSize), double.NaN);

    /// <summary>
    /// Identifies the <see cref="DotSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> DotSizeProperty =
        AvaloniaProperty.Register<AbstractSpinIndicator, double>(nameof(DotSize), double.NaN);

    /// <summary>
    /// Identifies the <see cref="DotBgBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> DotBgBrushProperty =
        AvaloniaProperty.Register<AbstractSpinIndicator, IBrush?>(nameof(DotBgBrush));

    /// <summary>
    /// Identifies the <see cref="AnimationMode" /> property.
    /// </summary>
    public static readonly StyledProperty<IndicatorAnimationMode> AnimationModeProperty =
        AvaloniaProperty.Register<AbstractSpinIndicator, IndicatorAnimationMode>(nameof(AnimationMode));

    /// <summary>
    /// Size step of the indicator; the Spin control forwards its own step to it. The SpinIndicator theme takes the
    /// width and height of the indicator area and of its dots from the tokens of that step, and
    /// <see cref="CustomizableSizeType.Custom" /> uses the middle values unless <see cref="IndicatorSize" /> and
    /// <see cref="DotSize" /> are set explicitly. The default is <see cref="CustomizableSizeType.Middle" />.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Content shown in place of the built-in dots, or <see langword="null" /> to show the dots. Use
    /// <see cref="CustomIndicatorTemplate" /> to build the content from a data object. When the content is a
    /// <see cref="PathIcon" />, a missing dimension follows the specified one. With neither dimension set,
    /// both follow <see cref="IndicatorSize" />. The same rules apply to a template whose root is an icon.
    /// A change restarts the animation.
    /// </summary>
    [DependsOn(nameof(CustomIndicatorTemplate))]
    public object? CustomIndicator
    {
        get => GetValue(CustomIndicatorProperty);
        set => SetValue(CustomIndicatorProperty, value);
    }

    /// <summary>
    /// Data template that builds the content of <see cref="CustomIndicator" />. It is used only while
    /// <see cref="CustomIndicator" /> is not <see langword="null" />, so a template on its own leaves the built-in dots
    /// shown. A change restarts the animation when custom content is present.
    /// </summary>
    public IDataTemplate? CustomIndicatorTemplate
    {
        get => GetValue(CustomIndicatorTemplateProperty);
        set => SetValue(CustomIndicatorTemplateProperty, value);
    }

    /// <summary>
    /// Duration of one turn of the built-in indicator and of one fade-in of its dots. The SpinIndicator theme binds it
    /// to the <c>IndicatorDuration</c> token. Non-positive durations stop the built-in indicator animation, and a
    /// change restarts it.
    /// </summary>
    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    /// <summary>
    /// Easing of the rotation and of the dot opacity animation of the built-in indicator.
    /// <see langword="null" /> animates linearly, and the SpinIndicator theme sets <see cref="LinearEasing" />. A
    /// change restarts the animation.
    /// </summary>
    public Easing? MotionEasingCurve
    {
        get => GetValue(MotionEasingCurveProperty);
        set => SetValue(MotionEasingCurveProperty, value);
    }

    /// <summary>
    /// Side length of the dot area and minimum side length for custom icons. A custom indicator is centered
    /// in it; a custom indicator that is a <see cref="PathIcon" /> uses it as its default width and height. The
    /// SpinIndicator theme sets it from the token of the <see cref="SizeType" /> step. The registered default is
    /// <see cref="double.NaN" />, so clearing an explicit value returns to that token.
    /// </summary>
    public double IndicatorSize
    {
        get => GetValue(IndicatorSizeProperty);
        set => SetValue(IndicatorSizeProperty, value);
    }

    /// <summary>
    /// Width and height of each dot of the built-in indicator; it has no effect on a custom indicator. The
    /// SpinIndicator theme sets it from the token of the <see cref="SizeType" /> step. The registered default is
    /// <see cref="double.NaN" />, so clearing an explicit value returns to that token.
    /// </summary>
    public double DotSize
    {
        get => GetValue(DotSizeProperty);
        set => SetValue(DotSizeProperty, value);
    }

    /// <summary>
    /// Fill of the four dots of the built-in indicator; it has no effect on a custom indicator. The SpinIndicator theme
    /// binds it to the <c>ColorPrimary</c> token, and <see langword="null" /> leaves the dots unfilled.
    /// </summary>
    public IBrush? DotBgBrush
    {
        get => GetValue(DotBgBrushProperty);
        set => SetValue(DotBgBrushProperty, value);
    }

    /// <summary>
    /// Selects who animates the indicator. In <see cref="IndicatorAnimationMode.Rotate" />, the default, the base class
    /// rotates the shown indicator and fades the dots of the built-in one. In
    /// <see cref="IndicatorAnimationMode.Custom" />, a derived control animates through
    /// <see cref="StartCustomAnimation" /> and <see cref="StopCustomAnimation" />, while the base class still decides
    /// when the animation starts and stops. A change restarts the animation.
    /// </summary>
    public IndicatorAnimationMode AnimationMode
    {
        get => GetValue(AnimationModeProperty);
        set => SetValue(AnimationModeProperty, value);
    }

    #endregion

    private const float DotStartOpacity = 0.3f;
    private const float FullRotationRadians = (float)(Math.PI * 2);

    private INameScope? _templateParts;
    private MotionGate? _motionGate;
    private Control? _animatedTarget;
    private IndicatorAnimationMode _runningMode;
    private AnimationPhase _phase;
    private SpinRotation? _builtInRotation;

    /// <summary>
    /// Tracks the lifetime of the current template root, including removal without a replacement.
    /// </summary>
    protected AbstractSpinIndicator()
    {
        // A null template removes the old root without calling OnApplyTemplate. Its names belong to that root
        // until Avalonia removes it, even if the same template is reused across detach and reattach.
        VisualChildren.CollectionChanged += HandleTemplateRootChanged;
    }

    /// <summary>
    /// Starts the animation in <see cref="IndicatorAnimationMode.Custom" /> mode when the control is loaded, visible
    /// and active. Changes to the target, active template, mode or timing restart it. The base implementation
    /// returns <see langword="false" />. An override can supply an animation without calling the base method.
    /// </summary>
    /// <param name="target">
    /// The <c>PART_IndicatorLayout</c> part of the template, or, when the template has no such part, the built-in dot
    /// panel or the presenter of the custom indicator.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when the animation runs. After <see langword="false" /> the indicator does not count as
    /// animating, so no <see cref="StopCustomAnimation" /> call follows.
    /// </returns>
    protected virtual bool StartCustomAnimation(Visual target)
    {
        return false;
    }

    /// <summary>
    /// Stops the animation that <see cref="StartCustomAnimation" /> started. It is called exactly once for each start
    /// that returned <see langword="true" />: when the motion gate closes, when the control is detached, when the
    /// template is removed, and before the animation restarts. Overrides can omit the empty base implementation.
    /// </summary>
    /// <param name="target">
    /// The target that was passed to <see cref="StartCustomAnimation" />.
    /// </param>
    protected virtual void StopCustomAnimation(Visual target)
    {
    }

    /// <summary>
    /// Restarts the active animation after a derived indicator changes its geometry or other animation inputs.
    /// A request inside a start callback takes effect once the callback has returned.
    /// </summary>
    protected void RestartIndicatorAnimation()
    {
        if (_phase != AnimationPhase.Idle)
        {
            if (_phase == AnimationPhase.Starting)
            {
                _phase = AnimationPhase.RestartRequested;
            }
            return;
        }

        try
        {
            do
            {
                // A stop callback can change the mode or replace the target. Read both after it returns.
                _phase = AnimationPhase.Stopping;
                StopIndicatorAnimation();
                _phase = AnimationPhase.Starting;
                StartIndicatorAnimation();
            } while (_phase == AnimationPhase.RestartRequested);
        }
        finally
        {
            _phase = AnimationPhase.Idle;
        }
    }

    /// <summary>
    /// Starts tracking visibility and foreground activity when the template can animate. Overrides must call base.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (IsLoaded)
        {
            _motionGate = new MotionGate(this, _ => RestartIndicatorAnimation());
            RestartIndicatorAnimation();
        }
    }

    /// <summary>
    /// Releases activity subscriptions and stops the active target. Overrides must call base.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _motionGate?.Dispose();
        _motionGate = null;
        RestartIndicatorAnimation();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Resolves animation targets in the new template's name scope. Overrides must call base.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _templateParts = e.NameScope;
        RestartIndicatorAnimation();
    }

    /// <summary>
    /// Re-evaluates the active target and timing when the indicator changes. Overrides must call base.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_motionGate is not null &&
            (change.Property == AnimationModeProperty ||
             change.Property == MotionDurationProperty ||
             change.Property == MotionEasingCurveProperty ||
             change.Property == CustomIndicatorProperty ||
             (change.Property == CustomIndicatorTemplateProperty && CustomIndicator is not null)))
        {
            RestartIndicatorAnimation();
        }
    }

    private void HandleTemplateRootChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (VisualChildren.Count == 0)
        {
            _templateParts = null;
            RestartIndicatorAnimation();
        }
    }

    private void StartIndicatorAnimation()
    {
        if (_motionGate?.ShouldRun != true || _templateParts is null)
        {
            return;
        }

        var mode = AnimationMode;
        Control? target = mode == IndicatorAnimationMode.Custom
            ? _templateParts.Find<Control>("PART_IndicatorLayout")
            : null;
        target ??= CustomIndicator is null
            ? _templateParts.Find<SpinIndicatorDotPanel>("BuiltInIndicatorLayout")
            : _templateParts.Find<ContentPresenter>("PART_CustomIndicatorPresenter");
        if (target is null)
        {
            return;
        }

        var started = mode == IndicatorAnimationMode.Custom ? StartCustomAnimation(target) : StartRotation(target);
        if (started)
        {
            _animatedTarget = target;
            _runningMode = mode;
        }
    }

    private void StopIndicatorAnimation()
    {
        if (_animatedTarget is not { } target)
        {
            return;
        }

        _animatedTarget = null;
        if (_runningMode == IndicatorAnimationMode.Custom)
        {
            StopCustomAnimation(target);
            return;
        }

        target.SizeChanged -= HandleTargetSizeChanged;
        _builtInRotation?.Stop();
        _builtInRotation = null;
        if (ElementComposition.GetElementVisual(target) is { } visual)
        {
            CompositionAnimationReset.ResetRotation(visual);
        }

        if (target is SpinIndicatorDotPanel panel)
        {
            foreach (var dot in panel.Children)
            {
                if (ElementComposition.GetElementVisual(dot) is { } dotVisual)
                {
                    CompositionAnimationReset.RestoreOpacity(dotVisual, dotVisual.Opacity);
                }
            }
        }
    }

    private bool StartRotation(Control target)
    {
        var duration = MotionDuration;
        if (duration <= TimeSpan.Zero || ElementComposition.GetElementVisual(target) is not { } visual)
        {
            return false;
        }

        var easing = MotionEasingCurve ?? new LinearEasing();
        if (target is SpinIndicatorDotPanel panel)
        {
            if (TopLevel.GetTopLevel(panel) is not { } topLevel)
            {
                return false;
            }

            // A compositor-only rotation can leave the displayed dots frozen while the scene advances.
            _builtInRotation = new SpinRotation(topLevel, panel, visual, duration, easing);
            _builtInRotation.Start();
            StartDotAnimations(panel, visual.Compositor, duration, easing);
        }
        else
        {
            var rotation = visual.Compositor.CreateScalarKeyFrameAnimation();
            rotation.Target            = nameof(CompositionVisual.RotationAngle);
            rotation.Duration          = duration;
            rotation.IterationBehavior = AnimationIterationBehavior.Forever;
            rotation.StopBehavior      = AnimationStopBehavior.SetToInitialValue;
            rotation.InsertKeyFrame(0, 0, easing);
            rotation.InsertKeyFrame(1, FullRotationRadians, easing);
            visual.StartAnimation(rotation.Target, rotation);
        }

        // The arranged size accounts for layout rounding and constraints on either template part.
        target.SizeChanged += HandleTargetSizeChanged;
        SetRotationCenter(visual, target.Bounds.Size);
        return true;
    }

    private static void HandleTargetSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (sender is Control target && ElementComposition.GetElementVisual(target) is { } visual)
        {
            SetRotationCenter(visual, e.NewSize);
        }
    }

    private static void SetRotationCenter(CompositionVisual visual, Size size)
    {
        visual.CenterPoint = new Vector3D(size.Width / 2, size.Height / 2, 0);
    }

    private static void StartDotAnimations(SpinIndicatorDotPanel panel, Compositor compositor, TimeSpan duration, Easing easing)
    {
        for (var index = 0; index < panel.Children.Count; index++)
        {
            if (ElementComposition.GetElementVisual(panel.Children[index]) is not { } dot)
            {
                continue;
            }

            var opacity = compositor.CreateScalarKeyFrameAnimation();
            opacity.Target            = nameof(CompositionVisual.Opacity);
            opacity.Duration          = duration;
            opacity.DelayBehavior     = AnimationDelayBehavior.SetInitialValueBeforeDelay;
            opacity.DelayTime         = TimeSpan.FromTicks(duration.Ticks * index / 3);
            opacity.Direction         = PlaybackDirection.Alternate;
            opacity.IterationBehavior = AnimationIterationBehavior.Forever;
            opacity.StopBehavior      = AnimationStopBehavior.SetToInitialValue;
            opacity.InsertKeyFrame(0, DotStartOpacity, easing);
            opacity.InsertKeyFrame(1, 1, easing);
            dot.StartAnimation(opacity.Target, opacity);
        }
    }

    private enum AnimationPhase
    {
        Idle,
        Stopping,
        Starting,
        RestartRequested
    }

    private sealed class SpinRotation
    {
        private readonly TimeSpan _duration;
        private readonly Easing _easing;
        private readonly Action<TimeSpan> _frame;
        private TopLevel? _topLevel;
        private Control? _target;
        private CompositionVisual? _visual;
        private TimeSpan? _started;

        internal SpinRotation(TopLevel topLevel, Control target, CompositionVisual visual, TimeSpan duration, Easing easing)
        {
            _topLevel = topLevel;
            _target = target;
            _visual = visual;
            _duration = duration;
            _easing = easing;
            _frame = Advance;
        }

        internal void Start() => _topLevel?.RequestAnimationFrame(_frame);

        internal void Stop()
        {
            // A queued callback can run after detach. Releasing these references also
            // avoids retaining the control through a root that has stopped presenting.
            _topLevel = null;
            _target = null;
            _visual = null;
        }

        private void Advance(TimeSpan time)
        {
            if (_topLevel is not { } topLevel || _target is not { } target || _visual is not { } visual)
            {
                return;
            }

            _started ??= time;
            var phase = ((time - _started.Value).Ticks % _duration.Ticks) / (double)_duration.Ticks;
            visual.RotationAngle = (float)(_easing.Ease(phase) * FullRotationRadians);
            // The angle advancing alone does not guarantee the dot panel is repainted.
            target.InvalidateVisual();
            topLevel.RequestAnimationFrame(_frame);
        }
    }
}

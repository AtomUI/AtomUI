using AtomUI.Animations;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace AtomUI.Controls.Commons;

/// <summary>
/// The indicator surface carries the motion independently of the badge and its decorated target.
/// </summary>
[TemplatePart("PART_IndicatorSurface", typeof(Control))]
internal abstract class BadgeAdorner : TemplatedControl
{
    #region 内部属性定义

    internal static readonly DirectProperty<BadgeAdorner, bool> IsAdornerModeProperty =
        AvaloniaProperty.RegisterDirect<BadgeAdorner, bool>(nameof(IsAdornerMode), o => o.IsAdornerMode);

    internal static readonly StyledProperty<Point> OffsetProperty =
        AvaloniaProperty.Register<BadgeAdorner, Point>(nameof(Offset));

    internal static readonly StyledProperty<bool> IsBorderedProperty =
        AvaloniaProperty.Register<BadgeAdorner, bool>(nameof(IsBordered), true);

    internal static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<BadgeAdorner>();

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<BadgeAdorner>();

    internal static readonly StyledProperty<AbstractMotion?> ShowMotionProperty =
        AbstractOverlayBadge.ShowMotionProperty.AddOwner<BadgeAdorner>();

    internal static readonly StyledProperty<AbstractMotion?> HideMotionProperty =
        AbstractOverlayBadge.HideMotionProperty.AddOwner<BadgeAdorner>();

    private bool _isAdornerMode;

    internal bool IsAdornerMode
    {
        get => _isAdornerMode;
        set => SetAndRaise(IsAdornerModeProperty, ref _isAdornerMode, value);
    }

    internal Point Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    internal bool IsBordered
    {
        get => GetValue(IsBorderedProperty);
        set => SetValue(IsBorderedProperty, value);
    }

    internal TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal AbstractMotion? ShowMotion
    {
        get => GetValue(ShowMotionProperty);
        set => SetValue(ShowMotionProperty, value);
    }

    internal AbstractMotion? HideMotion
    {
        get => GetValue(HideMotionProperty);
        set => SetValue(HideMotionProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void ShowIndicator()
    {
        _motion.Show(IsShowMotionSupported && IsMotionEnabled && EffectiveMotion(true) is not null, MotionDuration);
    }

    internal void HideIndicator(Action completed)
    {
        _motion.Hide(IsMotionEnabled && EffectiveMotion(false) is not null, MotionDuration, completed);
    }

    #endregion

    internal AbstractOverlayBadge? MotionSource { get; set; }
    internal bool IsShowing => _motion.IsShowing;

    private readonly BadgeMotionSession _motion;
    private Control? _surface;

    static BadgeAdorner()
    {
        AffectsMeasure<BadgeAdorner>(IsAdornerModeProperty);
        AffectsArrange<BadgeAdorner>(OffsetProperty);
    }

    protected BadgeAdorner()
    {
        _motion = new BadgeMotionSession(this, EffectiveMotion);
    }

    protected virtual bool IsShowMotionSupported => true;

    protected abstract Rect GetSurfaceRect(Control surface, Size finalSize);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _surface = e.NameScope.Find<Control>("PART_IndicatorSurface");
        _motion.SetTarget(_surface);
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _motion.TryStart();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _motion.Detach();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsMotionEnabledProperty || change.Property == MotionDurationProperty)
        {
            _motion.UpdateConfiguration(IsMotionEnabled, MotionDuration);
        }
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        if (IsAdornerMode && _surface is { } surface)
        {
            surface.Arrange(GetSurfaceRect(surface, finalSize));
        }
        return size;
    }

    private AbstractMotion? EffectiveMotion(bool visible)
    {
        // A local null explicitly opts out. Read it at playback time since setting null may raise no change.
        var property = visible ? AbstractOverlayBadge.ShowMotionProperty : AbstractOverlayBadge.HideMotionProperty;
        if (MotionSource is { } source && source.IsSet(property))
        {
            return source.GetValue(property);
        }
        return visible ? ShowMotion : HideMotion;
    }
}

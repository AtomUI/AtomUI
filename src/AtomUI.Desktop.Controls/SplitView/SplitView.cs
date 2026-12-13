using System.Runtime.CompilerServices;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

using AvaloniaSplitView = Avalonia.Controls.SplitView;

/// <summary>
/// A split view that animates the pane between its open and closed position, with a separate duration for
/// opening and for closing.
/// </summary>
public class SplitView : AvaloniaSplitView, IMotionAwareControl
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="PaneMotionEasing" /> property.
    /// </summary>
    public static readonly StyledProperty<Easing?> PaneMotionEasingProperty =
        AvaloniaProperty.Register<SplitView, Easing?>(nameof(PaneMotionEasing));

    /// <summary>
    /// Identifies the <see cref="PaneOpenMotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> PaneOpenMotionDurationProperty =
        AvaloniaProperty.Register<SplitView, TimeSpan>(nameof(PaneOpenMotionDuration));

    /// <summary>
    /// Identifies the <see cref="PaneCloseMotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> PaneCloseMotionDurationProperty =
        AvaloniaProperty.Register<SplitView, TimeSpan>(nameof(PaneCloseMotionDuration));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<SplitView>();

    /// <summary>
    /// Easing curve of the pane open and close animations. It is used only while <see cref="IsMotionEnabled" />
    /// is <see langword="true" />. The theme sets it from <see cref="SplitViewToken.PaneMotionEasing" />, so an
    /// explicit value overrides the token and clearing it returns to the token value.
    /// </summary>
    public Easing? PaneMotionEasing
    {
        get => GetValue(PaneMotionEasingProperty);
        set => SetValue(PaneMotionEasingProperty, value);
    }

    /// <summary>
    /// Duration of the animation that opens the pane. It is used only while <see cref="IsMotionEnabled" /> is
    /// <see langword="true" />. A non-positive duration opens immediately. The theme sets the default
    /// from <see cref="SplitViewToken.PaneOpenMotionDuration" />. Clearing an explicit value restores that default.
    /// </summary>
    public TimeSpan PaneOpenMotionDuration
    {
        get => GetValue(PaneOpenMotionDurationProperty);
        set => SetValue(PaneOpenMotionDurationProperty, value);
    }

    /// <summary>
    /// Duration of the animation that closes the pane. It is used only while <see cref="IsMotionEnabled" /> is
    /// <see langword="true" />. A non-positive duration closes immediately. The theme sets the default
    /// from <see cref="SplitViewToken.PaneCloseMotionDuration" />. Clearing an explicit value restores that default.
    /// </summary>
    public TimeSpan PaneCloseMotionDuration
    {
        get => GetValue(PaneCloseMotionDurationProperty);
        set => SetValue(PaneCloseMotionDurationProperty, value);
    }

    /// <summary>
    /// Enables the animation of the pane between its open and closed position. When it is
    /// <see langword="false" /> the pane jumps to its new position. The theme sets it from the token value
    /// <c>EnableMotion</c>, so an explicit value overrides that value and clearing it returns to it.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<SplitView, Transitions?> PaneTransitionsProperty =
        AvaloniaProperty.RegisterDirect<SplitView, Transitions?>(nameof(PaneTransitions), o => o.PaneTransitions);

    internal static readonly DirectProperty<SplitView, Thickness> CompactOverlayInsetProperty =
        AvaloniaProperty.RegisterDirect<SplitView, Thickness>(nameof(CompactOverlayInset), o => o.CompactOverlayInset);

    private Transitions? _paneTransitions;

    internal Transitions? PaneTransitions
    {
        get => _paneTransitions;
        private set => SetAndRaise(PaneTransitionsProperty, ref _paneTransitions, value);
    }

    private Thickness _compactOverlayInset;

    internal Thickness CompactOverlayInset
    {
        get => _compactOverlayInset;
        private set => SetAndRaise(CompactOverlayInsetProperty, ref _compactOverlayInset, value);
    }

    #endregion

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // Avalonia releases the window handlers on detach. An open pane with a retained
        // template receives neither OnApplyTemplate nor OnPaneOpened on reattachment.
        if (IsPaneOpen && DisplayMode is SplitViewDisplayMode.Overlay or SplitViewDisplayMode.CompactOverlay)
        {
            InvalidateLightDismissSubscription(this);
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        PaneTransitions = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        // The base class switches the open/closed selectors synchronously. Prepare the
        // transition before the size changes so a reversal starts at the current length.
        if (change.Property == IsPaneOpenProperty && IsLoaded)
        {
            UpdatePaneTransition();
        }
        else if (change.Property == PanePlacementProperty &&
                 IsHorizontal(change.GetOldValue<SplitViewPanePlacement>()) != IsHorizontal(PanePlacement))
        {
            // The old axis returns to Auto. It must never animate to or from NaN.
            PaneTransitions = null;
        }

        base.OnPropertyChanged(change);

        if (change.Property == DisplayModeProperty || change.Property == PanePlacementProperty ||
            change.Property == CompactPaneLengthProperty)
        {
            CompactOverlayInset = GetCompactOverlayInset();
        }
        else if (PaneTransitions is not null &&
                 (change.Property == IsMotionEnabledProperty || change.Property == PaneMotionEasingProperty ||
                  change.Property == (IsPaneOpen ? PaneOpenMotionDurationProperty : PaneCloseMotionDurationProperty)))
        {
            UpdatePaneTransition();
        }
    }

    // The base class owns the subscription and its disposal, but exposes no protected
    // entry point to restore it without raising another pane event.
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "InvalidateLightDismissSubscription")]
    private static extern void InvalidateLightDismissSubscription(AvaloniaSplitView splitView);

    private static bool IsHorizontal(SplitViewPanePlacement placement)
    {
        return placement is SplitViewPanePlacement.Left or SplitViewPanePlacement.Right;
    }

    private Thickness GetCompactOverlayInset()
    {
        if (DisplayMode != SplitViewDisplayMode.CompactOverlay)
        {
            return default;
        }

        var length = CompactPaneLength;
        return PanePlacement switch
        {
            SplitViewPanePlacement.Left => new Thickness(length, 0, 0, 0),
            SplitViewPanePlacement.Right => new Thickness(0, 0, length, 0),
            SplitViewPanePlacement.Top => new Thickness(0, length, 0, 0),
            SplitViewPanePlacement.Bottom => new Thickness(0, 0, 0, length),
            _ => throw new ArgumentOutOfRangeException(nameof(PanePlacement))
        };
    }

    private void UpdatePaneTransition()
    {
        var duration = IsPaneOpen ? PaneOpenMotionDuration : PaneCloseMotionDuration;
        if (!IsMotionEnabled || duration <= TimeSpan.Zero)
        {
            PaneTransitions = null;
            return;
        }

        if (PaneTransitions is [DoubleTransition transition])
        {
            transition.Duration = duration;
            transition.Easing   = PaneMotionEasing ?? new LinearEasing();
            return;
        }

        var axis = IsHorizontal(PanePlacement) ? WidthProperty : HeightProperty;
        PaneTransitions = [TransitionUtils.CreateTransition<DoubleTransition>(axis, duration, PaneMotionEasing)];
    }
}

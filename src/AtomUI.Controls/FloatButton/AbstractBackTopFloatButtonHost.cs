using Avalonia;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

using AvaScrollViewer = Avalonia.Controls.ScrollViewer;

/// <summary>
/// Base class of hosts that place a back-to-top button in the scoped overlay layer. The properties set on the
/// host are forwarded to the button that it creates.
/// </summary>
public abstract class AbstractBackTopFloatButtonHost : AbstractFloatButtonHost
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="ToTopDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> ToTopDurationProperty =
        AbstractBackTopFloatButton.ToTopDurationProperty.AddOwner<AbstractBackTopFloatButtonHost>();
    
    /// <summary>
    /// Identifies the <see cref="Target" /> property.
    /// </summary>
    public static readonly StyledProperty<AvaScrollViewer?> TargetProperty =
        AbstractBackTopFloatButton.TargetProperty.AddOwner<AbstractBackTopFloatButtonHost>();
    
    /// <summary>
    /// Identifies the read-only <see cref="EffectiveTarget" /> property.
    /// </summary>
    public static readonly DirectProperty<AbstractBackTopFloatButtonHost, AvaScrollViewer?> EffectiveTargetProperty =
        AvaloniaProperty.RegisterDirect<AbstractBackTopFloatButtonHost, AvaScrollViewer?>(
            nameof(EffectiveTarget), host => host.EffectiveTarget);

    /// <summary>
    /// Identifies the <see cref="VisibilityHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double> VisibilityHeightProperty =
        AbstractBackTopFloatButton.VisibilityHeightProperty.AddOwner<AbstractBackTopFloatButtonHost>();
    
    /// <summary>
    /// Identifies the <see cref="MotionDuration" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<AbstractBackTopFloatButtonHost>(
            new StyledPropertyMetadata<TimeSpan>(TimeSpan.Zero));

    /// <summary>
    /// Identifies the <see cref="IsShowProgress" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowProgressProperty =
        AbstractBackTopFloatButton.IsShowProgressProperty.AddOwner<AbstractBackTopFloatButtonHost>();

    /// <summary>
    /// Gets or sets how long the animated scroll to the top takes when the button is clicked. The value is
    /// forwarded to the button. Unset means 450 milliseconds.
    /// </summary>
    public TimeSpan ToTopDuration
    {
        get => GetValue(ToTopDurationProperty);
        set => SetValue(ToTopDurationProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the scroll viewer that the button watches and scrolls to the top. The value is forwarded to
    /// the button. When the host is attached and <see cref="Target" /> is <see langword="null" />, the nearest
    /// ancestor scroll viewer is used without assigning it to this property.
    /// </summary>
    public AvaScrollViewer? Target
    {
        get => GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }
    
    /// <summary>
    /// The explicit <see cref="Target" /> or the nearest ancestor scroll viewer while attached.
    /// The value is <see langword="null" /> outside the visual tree or when neither is available.
    /// </summary>
    public AvaScrollViewer? EffectiveTarget => _effectiveTarget;

    /// <summary>
    /// Gets or sets the vertical scroll offset of <see cref="EffectiveTarget" />, in device-independent pixels, at which the
    /// button becomes visible. The value is forwarded to the button. Unset means 400.
    /// </summary>
    public double VisibilityHeight
    {
        get => GetValue(VisibilityHeightProperty);
        set => SetValue(VisibilityHeightProperty, value);
    }
    
    /// <summary>
    /// Gets or sets a duration that replaces the duration of the show and hide motions of the button. The value is
    /// forwarded to the button. Zero, the default, keeps the duration that the motions give, which comes from the
    /// design language.
    /// </summary>
    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    /// <summary>
    /// Gets or sets whether a ring that shows the scroll progress of <see cref="Target" /> is drawn around the
    /// button. The value is forwarded to the button. Unset hides the ring.
    /// </summary>
    public bool IsShowProgress
    {
        get => GetValue(IsShowProgressProperty);
        set => SetValue(IsShowProgressProperty, value);
    }

    #endregion

    private AvaScrollViewer? _effectiveTarget;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        UpdateEffectiveTarget();
        base.OnAttachedToVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        SetAndRaise(EffectiveTargetProperty, ref _effectiveTarget, null);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TargetProperty && this.IsAttachedToVisualTree())
        {
            UpdateEffectiveTarget();
        }
    }

    private void UpdateEffectiveTarget()
    {
        var target = Target ?? this.FindAncestorOfType<AvaScrollViewer>();
        SetAndRaise(EffectiveTargetProperty, ref _effectiveTarget, target);
    }
}

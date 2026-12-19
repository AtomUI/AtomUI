using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace AtomUI.Controls;

/// <summary>
/// Hosts one region of an <see cref="AdaptiveLayout" />. Its slot changes continuously
/// even when its content switches between a full view and compact actions.
/// </summary>
/// <remarks>
/// Keep the pane stretched with automatic width and no horizontal margin. Put size
/// constraints, padding and decoration inside the slot. The template must clip its
/// presenter and hide the presenter's container while <see cref="IsContentVisible" /> is false.
/// </remarks>
[PseudoClasses(":compact", ":expanded", ":collapsed")]
[TemplatePart("PART_CompactContentPresenter", typeof(ContentPresenter), IsRequired = false)]
[TemplatePart("PART_ContentPresenter", typeof(ContentPresenter), IsRequired = true)]
public sealed partial class AdaptivePane : ContentControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="GrowthRange" /> property.
    /// </summary>
    public static readonly StyledProperty<PaneGrowthRange?> GrowthRangeProperty =
        AvaloniaProperty.Register<AdaptivePane, PaneGrowthRange?>(nameof(GrowthRange),
            validate: static range => range == null || range.Value.End > range.Value.Start);

    /// <summary>
    /// Identifies the <see cref="RevealWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> RevealWidthProperty =
        AvaloniaProperty.Register<AdaptivePane, double>(nameof(RevealWidth), validate: IsValidWidth);

    /// <summary>
    /// Identifies the <see cref="RestoreDelta" /> property.
    /// </summary>
    public static readonly StyledProperty<double> RestoreDeltaProperty =
        AvaloniaProperty.Register<AdaptivePane, double>(nameof(RestoreDelta), validate: IsValidWidth);

    /// <summary>
    /// Identifies the <see cref="CompactRevealWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> CompactRevealWidthProperty =
        AvaloniaProperty.Register<AdaptivePane, double?>(nameof(CompactRevealWidth),
            validate: static value => value == null || IsValidWidth(value.Value));

    /// <summary>
    /// Identifies the <see cref="CompactContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> CompactContentProperty =
        AvaloniaProperty.Register<AdaptivePane, object?>(nameof(CompactContent));

    /// <summary>
    /// Identifies the <see cref="CompactContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> CompactContentTemplateProperty =
        AvaloniaProperty.Register<AdaptivePane, IDataTemplate?>(nameof(CompactContentTemplate));

    /// <summary>
    /// Identifies the read-only <see cref="ContentState" /> property.
    /// </summary>
    public static readonly DirectProperty<AdaptivePane, AdaptivePaneState> ContentStateProperty =
        AvaloniaProperty.RegisterDirect<AdaptivePane, AdaptivePaneState>(nameof(ContentState), pane => pane.ContentState);

    /// <summary>
    /// Identifies the <see cref="FocusFallback" /> property.
    /// </summary>
    public static readonly StyledProperty<Control?> FocusFallbackProperty =
        AvaloniaProperty.Register<AdaptivePane, Control?>(nameof(FocusFallback));

    /// <summary>
    /// Identifies the read-only <see cref="IsContentVisible" /> property.
    /// </summary>
    public static readonly DirectProperty<AdaptivePane, bool> IsContentVisibleProperty =
        AvaloniaProperty.RegisterDirect<AdaptivePane, bool>(nameof(IsContentVisible), pane => pane.IsContentVisible);

    /// <summary>
    /// Gets or sets the layout widths over which the pane grows. The default,
    /// <see langword="null" />, marks the single pane that receives the remaining width.
    /// </summary>
    public PaneGrowthRange? GrowthRange
    {
        get => GetValue(GrowthRangeProperty);
        set => SetValue(GrowthRangeProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum width for full content, including padding and borders.
    /// Defaults to zero. A slot without usable area is always closed.
    /// </summary>
    public double RevealWidth
    {
        get => GetValue(RevealWidthProperty);
        set => SetValue(RevealWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the additional width needed to reopen content or restore the full
    /// view after it shrinks. Defaults to zero. Does not change the allocated width.
    /// </summary>
    public double RestoreDelta
    {
        get => GetValue(RestoreDeltaProperty);
        set => SetValue(RestoreDeltaProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum usable width of compact content. By default only
    /// full content is shown. The value must not exceed <see cref="RevealWidth" />.
    /// </summary>
    public double? CompactRevealWidth
    {
        get => GetValue(CompactRevealWidthProperty);
        set => SetValue(CompactRevealWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets a separate compact view. Leave this unset to let the original
    /// content respond to <see cref="ContentState" /> without changing presenters.
    /// </summary>
    public object? CompactContent
    {
        get => GetValue(CompactContentProperty);
        set => SetValue(CompactContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the data template used to present <see cref="CompactContent" />.
    /// </summary>
    public IDataTemplate? CompactContentTemplate
    {
        get => GetValue(CompactContentTemplateProperty);
        set => SetValue(CompactContentTemplateProperty, value);
    }

    private AdaptivePaneState _contentState;

    /// <summary>
    /// Gets the presentation selected by the last arrangement. A compact slot may
    /// be too narrow for input. Check <see cref="IsContentVisible" /> for availability.
    /// </summary>
    public AdaptivePaneState ContentState => _contentState;

    /// <summary>
    /// Gets or sets the preferred focus destination when the focused pane closes
    /// or switches presenters.
    /// By default the layout uses keyboard navigation within the current root.
    /// </summary>
    public Control? FocusFallback
    {
        get => GetValue(FocusFallbackProperty);
        set => SetValue(FocusFallbackProperty, value);
    }

    private bool _isContentVisible;

    /// <summary>
    /// Gets whether the last arrangement opened this pane's content. Initially false.
    /// This does not reflect clipping or visibility of ancestors.
    /// </summary>
    public bool IsContentVisible => _isContentVisible;

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<AdaptivePane, bool> IsPrimaryActiveProperty =
        AvaloniaProperty.RegisterDirect<AdaptivePane, bool>(nameof(IsPrimaryActive), pane => pane.IsPrimaryActive);

    internal static readonly DirectProperty<AdaptivePane, bool> IsCompactActiveProperty =
        AvaloniaProperty.RegisterDirect<AdaptivePane, bool>(nameof(IsCompactActive), pane => pane.IsCompactActive);

    private bool _isPrimaryActive;
    internal bool IsPrimaryActive => _isPrimaryActive;

    private bool _isCompactActive;
    internal bool IsCompactActive => _isCompactActive;

    #endregion

    internal bool IsExpansionPending { get; set; }
    internal bool IsRestorePending { get; set; }

    private bool _measureCompact;
    private ContentPresenter? _compactPresenter;
    private bool _measureContent;
    private double _measuredWidth = double.NaN;

    static AdaptivePane()
    {
        HorizontalContentAlignmentProperty.OverrideDefaultValue<AdaptivePane>(HorizontalAlignment.Stretch);
        VerticalContentAlignmentProperty.OverrideDefaultValue<AdaptivePane>(VerticalAlignment.Stretch);
        FocusableProperty.OverrideDefaultValue<AdaptivePane>(false);
    }

    /// <summary>
    /// Creates a region that tracks presses in its content until release or capture loss.
    /// </summary>
    public AdaptivePane()
    {
        PseudoClasses.Set(":collapsed", true);
        AddHandler(PointerPressedEvent, HandlePointerPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerReleasedEvent, HandlePointerReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    private static bool IsValidWidth(double value) => double.IsFinite(value) && value >= 0;

    private bool UsesCompactPresenter(AdaptivePaneState state) =>
        state == AdaptivePaneState.Compact && CompactContent != null;

    internal bool ChangesPresenter(AdaptivePaneState state) =>
        IsContentVisible && UsesCompactPresenter(state) != IsCompactActive;

    internal void MeasureSlot(Size available, bool measureContent, AdaptivePaneState state, bool arranging = false)
    {
        var compact = UsesCompactPresenter(state);
        if (_measureContent != measureContent || _measureCompact != compact)
        {
            _measureCompact = compact;
            _measureContent = measureContent;
            InvalidateMeasure();
        }

        // Preserve the original height constraint of an Auto row. Re-measuring with its
        // desired height on every arrange would make it alternate between two constraints.
        if (!arranging || !IsMeasureValid || available.Width != _measuredWidth)
        {
            Measure(available);
            _measuredWidth = available.Width;
        }
    }

    internal void CommitPresentation(AdaptivePaneState state, bool isOpen)
    {
        var compact = isOpen && UsesCompactPresenter(state);
        if (_isContentVisible == isOpen && _contentState == state && _isCompactActive == compact)
        {
            return;
        }

        if (!isOpen || _isCompactActive != compact)
        {
            ReleaseCaptures();
        }

        // Both public values describe one arrangement. A synchronous observer of
        // either property must see the new pair and its matching pseudo-class.
        var previousState = _contentState;
        var wasVisible = _isContentVisible;
        _contentState = state;
        _isContentVisible = isOpen;

        if (_isCompactActive && !compact)
        {
            SetAndRaise(IsCompactActiveProperty, ref _isCompactActive, false);
        }

        SetAndRaise(IsPrimaryActiveProperty, ref _isPrimaryActive, isOpen && !compact);
        if (compact)
        {
            SetAndRaise(IsCompactActiveProperty, ref _isCompactActive, true);
        }

        if (previousState != state)
        {
            PseudoClasses.Set(":compact", state == AdaptivePaneState.Compact);
            PseudoClasses.Set(":expanded", state == AdaptivePaneState.Expanded);
            PseudoClasses.Set(":collapsed", state == AdaptivePaneState.Collapsed);
        }

        if (wasVisible != isOpen)
        {
            RaisePropertyChanged(IsContentVisibleProperty, wasVisible, isOpen);
        }

        if (previousState != state)
        {
            RaisePropertyChanged(ContentStateProperty, previousState, state);
        }

        InvalidateMeasure();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        e.NameScope.Get<ContentPresenter>("PART_ContentPresenter");
        _compactPresenter = e.NameScope.Find<ContentPresenter>("PART_CompactContentPresenter");
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        // The host stays hidden until arrange. Measure its presenter directly so an Auto
        // row can acquire height on the first frame without publishing a trial state.
        if (!_measureContent)
        {
            return default;
        }

        var presenter = _measureCompact ? _compactPresenter : Presenter;
        if (_measureCompact && presenter == null)
        {
            throw new InvalidOperationException("CompactContent requires PART_CompactContentPresenter.");
        }

        if (presenter != null && (!IsContentVisible || _measureCompact != IsCompactActive))
        {
            presenter.Measure(availableSize);
            return presenter.DesiredSize;
        }

        return base.MeasureOverride(availableSize);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == CompactRevealWidthProperty || property == CompactContentProperty ||
            property == CompactContentTemplateProperty || property == GrowthRangeProperty ||
            property == RevealWidthProperty || property == RestoreDeltaProperty ||
            property == IsVisibleProperty || property == ContentProperty || property == ContentTemplateProperty)
        {
            IsExpansionPending = false;
            IsRestorePending = false;
            (Parent as AdaptiveLayout)?.InvalidateConfiguration();
        }
        else if (property == WidthProperty || property == MinWidthProperty || property == MaxWidthProperty ||
                 property == HorizontalAlignmentProperty || property == MarginProperty)
        {
            (Parent as AdaptiveLayout)?.InvalidateConfiguration();
        }
        else if (property == VisualParentProperty && change.NewValue == null)
        {
            ResetPresentation();
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ResetPresentation();
        base.OnDetachedFromVisualTree(e);
    }

    private void ResetPresentation()
    {
        IsRestorePending = false;
        IsExpansionPending = false;
        IsClosing = false;
        CommitPresentation(AdaptivePaneState.Collapsed, false);
    }
}

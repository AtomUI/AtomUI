using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Base class of a timeline entry: a content control with a label, a node and a rail toward the next node.
/// The owning <see cref="AbstractTimeline" /> supplies the layout settings and the position among the items.
/// </summary>
public abstract class AbstractTimelineItem : ContentControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Label" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> LabelProperty =
        AvaloniaProperty.Register<AbstractTimelineItem, object?>(nameof(Label));

    /// <summary>
    /// Identifies the <see cref="LabelTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> LabelTemplateProperty =
        AvaloniaProperty.Register<AbstractTimelineItem, IDataTemplate?>(nameof(LabelTemplate));

    /// <summary>
    /// Identifies the <see cref="IndicatorIconTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IIconTemplate?> IndicatorIconTemplateProperty =
        AvaloniaProperty.Register<AbstractTimelineItem, IIconTemplate?>(nameof(IndicatorIconTemplate));

    /// <summary>
    /// Identifies the <see cref="IndicatorColor" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> IndicatorColorProperty =
        AvaloniaProperty.Register<AbstractTimelineItem, IBrush?>(nameof(IndicatorColor));

    /// <summary>
    /// Label text, a control or the data for <see cref="LabelTemplate" />. Null and blank strings
    /// are hidden. A visible label reserves a common label column on a vertical timeline.
    /// </summary>
    public object? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    /// Optional presentation of the label. With no template, strings wrap inside the label slot.
    /// </summary>
    public IDataTemplate? LabelTemplate
    {
        get => GetValue(LabelTemplateProperty);
        set => SetValue(LabelTemplateProperty, value);
    }

    /// <summary>
    /// Creates a separate icon for this node. Null, the default, shows the built-in dot.
    /// </summary>
    public IIconTemplate? IndicatorIconTemplate
    {
        get => GetValue(IndicatorIconTemplateProperty);
        set => SetValue(IndicatorIconTemplateProperty, value);
    }

    /// <summary>
    /// Color of the node. Null falls back to the color of the theme.
    /// </summary>
    public IBrush? IndicatorColor
    {
        get => GetValue(IndicatorColorProperty);
        set => SetValue(IndicatorColorProperty, value);
    }

    #endregion

    /// <summary>
    /// Pseudo-class of an item at an odd index among the visible items, counted from 0 in display order.
    /// </summary>
    public const string OrderOddPC = "order-odd";
    /// <summary>
    /// Pseudo-class of an item at an even index among the visible items, counted from 0 in display order.
    /// </summary>
    public const string OrderEvenPC = "order-even";
    /// <summary>
    /// Pseudo-class of the first visible item in display order.
    /// </summary>
    public const string OrderFirstPC = "order-first";
    /// <summary>
    /// Pseudo-class of the last visible item in display order.
    /// </summary>
    public const string OrderLastPC = "order-last";
    /// <summary>
    /// Pseudo-class of the pending item, which a timeline creates when
    /// <see cref="AbstractTimeline.PendingContent" /> is set.
    /// </summary>
    public const string PendingItemPC = "pending-item";

    #region 内部属性定义

    internal static readonly DirectProperty<AbstractTimelineItem, Orientation> OrientationProperty =
        AvaloniaProperty.RegisterDirect<AbstractTimelineItem, Orientation>(nameof(Orientation), item => item.Orientation);

    internal static readonly DirectProperty<AbstractTimelineItem, TimelineMode> ModeProperty =
        AvaloniaProperty.RegisterDirect<AbstractTimelineItem, TimelineMode>(nameof(Mode), item => item.Mode);

    internal static readonly DirectProperty<AbstractTimelineItem, bool> HasLabelProperty =
        AvaloniaProperty.RegisterDirect<AbstractTimelineItem, bool>(nameof(HasLabel), item => item.HasLabel);

    internal static readonly DirectProperty<AbstractTimelineItem, bool> IsOddProperty =
        AvaloniaProperty.RegisterDirect<AbstractTimelineItem, bool>(nameof(IsOdd), item => item.IsOdd);

    internal static readonly DirectProperty<AbstractTimelineItem, bool> IsFirstProperty =
        AvaloniaProperty.RegisterDirect<AbstractTimelineItem, bool>(nameof(IsFirst), item => item.IsFirst);

    internal static readonly DirectProperty<AbstractTimelineItem, bool> IsLastProperty =
        AvaloniaProperty.RegisterDirect<AbstractTimelineItem, bool>(nameof(IsLast), item => item.IsLast);

    internal static readonly DirectProperty<AbstractTimelineItem, bool> NextIsPendingProperty =
        AvaloniaProperty.RegisterDirect<AbstractTimelineItem, bool>(nameof(NextIsPending), item => item.NextIsPending);

    internal static readonly DirectProperty<AbstractTimelineItem, bool> IsPendingProperty =
        AvaloniaProperty.RegisterDirect<AbstractTimelineItem, bool>(nameof(IsPending), item => item.IsPending);

    internal static readonly DirectProperty<AbstractTimelineItem, bool> IsLabelLayoutProperty =
        AvaloniaProperty.RegisterDirect<AbstractTimelineItem, bool>(nameof(IsLabelLayout), item => item.IsLabelLayout);

    private Orientation _orientation = Orientation.Vertical;

    internal Orientation Orientation
    {
        get => _orientation;
        private set => SetAndRaise(OrientationProperty, ref _orientation, value);
    }

    private TimelineMode _mode = TimelineMode.Start;

    internal TimelineMode Mode
    {
        get => _mode;
        private set => SetAndRaise(ModeProperty, ref _mode, value);
    }

    private bool _hasLabel;

    internal bool HasLabel
    {
        get => _hasLabel;
        private set => SetAndRaise(HasLabelProperty, ref _hasLabel, value);
    }

    private bool _isOdd;

    internal bool IsOdd
    {
        get => _isOdd;
        private set => SetAndRaise(IsOddProperty, ref _isOdd, value);
    }

    private bool _isFirst;

    internal bool IsFirst
    {
        get => _isFirst;
        private set => SetAndRaise(IsFirstProperty, ref _isFirst, value);
    }

    private bool _isLast;

    internal bool IsLast
    {
        get => _isLast;
        private set => SetAndRaise(IsLastProperty, ref _isLast, value);
    }

    private bool _nextIsPending;

    internal bool NextIsPending
    {
        get => _nextIsPending;
        private set => SetAndRaise(NextIsPendingProperty, ref _nextIsPending, value);
    }

    private bool _isPending;

    internal bool IsPending
    {
        get => _isPending;
        set => SetAndRaise(IsPendingProperty, ref _isPending, value);
    }

    private bool _isLabelLayout;

    internal bool IsLabelLayout
    {
        get => _isLabelLayout;
        private set => SetAndRaise(IsLabelLayoutProperty, ref _isLabelLayout, value);
    }

    #endregion

    #region 内部协作 API

    internal TimelineSectionPanel? Section { get; private set; }

    internal void SetPosition(Orientation orientation, TimelineMode mode, int index, int count,
        bool hasLabels, bool nextIsPending)
    {
        Orientation = orientation;
        Mode = mode;
        IsOdd = (index & 1) != 0;
        IsFirst = index == 0;
        IsLast = index == count - 1;
        IsLabelLayout = hasLabels;
        NextIsPending = nextIsPending;
    }

    internal void ClearPosition()
    {
        Orientation = Orientation.Vertical;
        Mode = TimelineMode.Start;
        IsOdd = false;
        IsFirst = false;
        IsLast = false;
        IsLabelLayout = false;
        NextIsPending = false;
    }

    #endregion

    static AbstractTimelineItem()
    {
        // The connector crosses the bottom edge of its item to reach the next node.
        ClipToBoundsProperty.OverrideDefaultValue<AbstractTimelineItem>(false);
        AffectsMeasure<AbstractTimelineItem>(ModeProperty, OrientationProperty, PaddingProperty, IsLabelLayoutProperty);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        Section = e.NameScope.Find<TimelineSectionPanel>("Section");
        Section?.Connect(e.NameScope);
        SetOrderClasses();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LabelProperty)
        {
            HasLabel = Label is not null && (Label is not string text || !string.IsNullOrWhiteSpace(text));
        }
        else if (change.Property == IsVisibleProperty || change.Property == HasLabelProperty)
        {
            (this.GetVisualParent() as TimelineStackPanel)?.InvalidatePositions();
        }
        else if (change.Property == IsOddProperty)
        {
            SetOrderClasses();
        }
        else if (change.Property == IsFirstProperty)
        {
            PseudoClasses.Set(OrderFirstPC, IsFirst);
        }
        else if (change.Property == IsLastProperty)
        {
            PseudoClasses.Set(OrderLastPC, IsLast);
        }
        else if (change.Property == IsPendingProperty)
        {
            PseudoClasses.Set(PendingItemPC, IsPending);
        }
        else if (change.Property == TemplateProperty)
        {
            Section = null;
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) =>
        VisualChildren.Count > 0 && VisualChildren[0] is Layoutable root
            ? LayoutHelper.MeasureChild(root, availableSize, Padding)
            : base.MeasureOverride(availableSize);

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize) =>
        VisualChildren.Count > 0 && VisualChildren[0] is Layoutable root
            ? LayoutHelper.ArrangeChild(root, finalSize, Padding)
            : base.ArrangeOverride(finalSize);

    private void SetOrderClasses()
    {
        PseudoClasses.Set(OrderOddPC, IsOdd);
        PseudoClasses.Set(OrderEvenPC, !IsOdd);
    }
}

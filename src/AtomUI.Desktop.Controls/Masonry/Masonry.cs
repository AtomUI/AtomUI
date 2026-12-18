using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A masonry (waterfall) layout control that organizes children of uneven heights into columns
/// using stable-column assignments by default, with classic shortest-column reflow available
/// through <see cref="LayoutStrategy" />.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Masonry" /> derives from <see cref="ItemsControl" /> and supports two content styles:
/// placing arbitrary <see cref="Control" /> children directly (the child itself acts as its container,
/// no extra visual layer), or binding a data collection via <see cref="ItemsControl.ItemsSource" />
/// (the base class generates <c>ContentPresenter</c> containers). Container generation, collection
/// change synchronization and container recycling are provided by the base class.
/// </para>
/// <para>
/// The layout engine is the internal <c>MasonryPanel</c> assembled as the <c>ItemsPanel</c> by
/// the control theme; it is not exposed to developers.
/// </para>
/// </remarks>
public partial class Masonry : ItemsControl
{
    #region 公共属性定义

    /// <summary>
    /// Defines the <see cref="ColumnCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int> ColumnCountProperty =
        AvaloniaProperty.Register<Masonry, int>(nameof(ColumnCount));

    /// <summary>
    /// Defines the <see cref="ColumnInfo" /> property.
    /// </summary>
    public static readonly StyledProperty<ResponsiveInt?> ColumnInfoProperty =
        AvaloniaProperty.Register<Masonry, ResponsiveInt?>(nameof(ColumnInfo));

    /// <summary>
    /// Defines the <see cref="MinColumnWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MinColumnWidthProperty =
        AvaloniaProperty.Register<Masonry, double>(nameof(MinColumnWidth), 320d);

    /// <summary>
    /// Defines the <see cref="MaxColumnCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxColumnCountProperty =
        AvaloniaProperty.Register<Masonry, int>(nameof(MaxColumnCount), 4);

    /// <summary>
    /// Defines the <see cref="ColumnGap" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ColumnGapProperty =
        AvaloniaProperty.Register<Masonry, double>(nameof(ColumnGap), 16d);

    /// <summary>
    /// Defines the <see cref="RowGap" /> property.
    /// </summary>
    public static readonly StyledProperty<double> RowGapProperty =
        AvaloniaProperty.Register<Masonry, double>(nameof(RowGap), 16d);

    /// <summary>
    /// Defines the <see cref="Gutter" /> property.
    /// </summary>
    public static readonly StyledProperty<ResponsiveGutter?> GutterProperty =
        AvaloniaProperty.Register<Masonry, ResponsiveGutter?>(nameof(Gutter));

    /// <summary>
    /// Defines the <see cref="LayoutStrategy" /> property.
    /// </summary>
    public static readonly StyledProperty<MasonryLayoutStrategy> LayoutStrategyProperty =
        AvaloniaProperty.Register<Masonry, MasonryLayoutStrategy>(
            nameof(LayoutStrategy),
            MasonryLayoutStrategy.StableColumns);

    /// <summary>
    /// Defines the attached <c>Masonry.Column</c> property, which pins a child to a specific
    /// column. A <c>null</c> value (the default) delegates automatic placement to
    /// <see cref="LayoutStrategy" />.
    /// </summary>
    public static readonly AttachedProperty<int?> ColumnProperty =
        AvaloniaProperty.RegisterAttached<Masonry, Control, int?>("Column");

    /// <summary>
    /// Defines the attached <c>Masonry.Span</c> property, which controls how a child occupies
    /// columns. Defaults to <see cref="MasonryItemSpan.Auto" />.
    /// </summary>
    public static readonly AttachedProperty<MasonryItemSpan> SpanProperty =
        AvaloniaProperty.RegisterAttached<Masonry, Control, MasonryItemSpan>("Span", MasonryItemSpan.Auto);

    /// <summary>
    /// Gets or sets the fixed number of columns. When greater than zero, Masonry uses a fixed
    /// column count. When less than or equal to zero, Masonry computes the effective column count
    /// from <see cref="MinColumnWidth" />, <see cref="MaxColumnCount" /> and the available width.
    /// Defaults to <c>0</c> (container adaptive).
    /// </summary>
    public int ColumnCount
    {
        get => GetValue(ColumnCountProperty);
        set => SetValue(ColumnCountProperty, value);
    }

    /// <summary>
    /// Gets or sets the responsive column count. When the current breakpoint is configured,
    /// this value takes precedence over <see cref="ColumnCount" />.
    /// </summary>
    public ResponsiveInt? ColumnInfo
    {
        get => GetValue(ColumnInfoProperty);
        set => SetValue(ColumnInfoProperty, value);
    }

    /// <summary>
    /// Gets or sets the target minimum width of a single column used by the container-adaptive
    /// column count computation. Defaults to <c>320</c>.
    /// </summary>
    public double MinColumnWidth
    {
        get => GetValue(MinColumnWidthProperty);
        set => SetValue(MinColumnWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the upper bound for the adaptive column count to prevent runaway column
    /// counts on wide screens. Defaults to <c>4</c>.
    /// </summary>
    public int MaxColumnCount
    {
        get => GetValue(MaxColumnCountProperty);
        set => SetValue(MaxColumnCountProperty, value);
    }

    /// <summary>
    /// Gets or sets the horizontal gap between columns. Negative, <see cref="double.NaN" />
    /// and infinite values are normalized to a valid non-negative value in the effective state.
    /// Defaults to <c>16</c>.
    /// </summary>
    public double ColumnGap
    {
        get => GetValue(ColumnGapProperty);
        set => SetValue(ColumnGapProperty, value);
    }

    /// <summary>
    /// Gets or sets the vertical gap between rows. Negative, <see cref="double.NaN" />
    /// and infinite values are normalized to a valid non-negative value in the effective state.
    /// Defaults to <c>16</c>.
    /// </summary>
    public double RowGap
    {
        get => GetValue(RowGapProperty);
        set => SetValue(RowGapProperty, value);
    }

    /// <summary>
    /// Gets or sets the responsive horizontal and vertical gutter. When the current breakpoint is
    /// configured, this value takes precedence over <see cref="ColumnGap" /> and <see cref="RowGap" />.
    /// </summary>
    public ResponsiveGutter? Gutter
    {
        get => GetValue(GutterProperty);
        set => SetValue(GutterProperty, value);
    }

    /// <summary>
    /// Gets or sets the strategy used to assign automatic items to columns. The default
    /// <see cref="MasonryLayoutStrategy.StableColumns" /> keeps existing items in their columns
    /// while the effective column count is unchanged. <see cref="MasonryLayoutStrategy.Reflow" />
    /// recomputes automatic assignments from the current shortest column on each layout calculation.
    /// </summary>
    public MasonryLayoutStrategy LayoutStrategy
    {
        get => GetValue(LayoutStrategyProperty);
        set => SetValue(LayoutStrategyProperty, value);
    }

    /// <summary>
    /// Gets the value of the attached <c>Masonry.Column</c> property.
    /// </summary>
    public static int? GetColumn(Control element) => element.GetValue(ColumnProperty);

    /// <summary>
    /// Sets the value of the attached <c>Masonry.Column</c> property.
    /// </summary>
    public static void SetColumn(Control element, int? value) => element.SetValue(ColumnProperty, value);

    /// <summary>
    /// Gets the value of the attached <c>Masonry.Span</c> property.
    /// </summary>
    public static MasonryItemSpan GetSpan(Control element) => element.GetValue(SpanProperty);

    /// <summary>
    /// Sets the value of the attached <c>Masonry.Span</c> property.
    /// </summary>
    public static void SetSpan(Control element, MasonryItemSpan value) => element.SetValue(SpanProperty, value);

    #endregion

    /// <summary>
    /// Returns the latest completed assignment in child order without forcing layout or publishing an event.
    /// </summary>
    /// <returns>
    /// A read-only snapshot, empty for an arranged empty collection, or <see langword="null" /> while
    /// detached, before the first arrangement or after layout has been invalidated.
    /// </returns>
    public IReadOnlyList<MasonryItemLayout>? GetLayoutSnapshot()
    {
        return IsMeasureValid && IsArrangeValid && ItemsPanelRoot is MasonryPanel panel
            ? panel.GetLayoutSnapshot()
            : null;
    }

    #region 公共事件定义

    /// <summary>
    /// Reports the latest arrangement after layout when item or container identity, order, column or full-span
    /// status changes. Intermediate arrangements are coalesced. Size or position changes alone are silent.
    /// </summary>
    public event EventHandler<MasonryLayoutChangedEventArgs>? LayoutChanged;

    #endregion

    #region 内部属性定义

    /// <summary>
    /// The theme supplies the item fade-in duration. Zero disables the fade.
    /// </summary>
    internal static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        MotionAwareControlProperty.MotionDurationProperty.AddOwner<Masonry>();

    /// <summary>
    /// Defines the internal <see cref="LeaveMotionDuration" /> property. Removed item fade-out
    /// duration, fed from the <c>MotionDurationFast</c> token by the control theme.
    /// </summary>
    internal static readonly StyledProperty<TimeSpan> LeaveMotionDurationProperty =
        AvaloniaProperty.Register<Masonry, TimeSpan>(nameof(LeaveMotionDuration), TimeSpan.FromMilliseconds(100));

    internal TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    internal TimeSpan LeaveMotionDuration
    {
        get => GetValue(LeaveMotionDurationProperty);
        set => SetValue(LeaveMotionDurationProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal bool IsLayoutChangedObserved => LayoutChanged is not null;

    internal void NotifyLayoutChanged(IReadOnlyList<MasonryItemLayout> items)
    {
        LayoutChanged?.Invoke(this, new MasonryLayoutChangedEventArgs(items));
    }

    internal void RemoveItem(MasonryPanel panel, Control child, Rect bounds)
    {
        if (_motionGhostLayer is not { } layer || LeaveMotionDuration <= TimeSpan.Zero ||
            bounds.Width <= 0 || bounds.Height <= 0 || !child.IsVisible ||
            panel.TransformToVisual(layer) is not { } transform)
        {
            child.Classes.Remove(MasonrySemanticParts.ItemClass);
            return;
        }

        // A removed container needs its last arranged rectangle, in the overlay's coordinate space.
        // The transient host isolates the fade from the child's own opacity and transforms.
        var rect = bounds.TransformToAABB(transform);
        var host = new LeaveHost
        {
            Width = rect.Width,
            Height = rect.Height,
            IsHitTestVisible = false,
            Child = child
        };
        Canvas.SetLeft(host, rect.X);
        Canvas.SetTop(host, rect.Y);
        layer.Children.Add(host);
        _ = host.FadeAsync(LeaveMotionDuration, MasonryMotionEasing.Resolve(this));
    }

    #endregion

    private Canvas? _motionGhostLayer;

    static Masonry()
    {
        // Layout properties live on Masonry; the internal MasonryPanel reads them via
        // RelativeSource binding assembled by the control theme. A change here must trigger
        // a re-measure of MasonryPanel (the ItemsPanel).
        AffectsMeasure<Masonry>(
            ColumnCountProperty,
            ColumnInfoProperty,
            MinColumnWidthProperty,
            MaxColumnCountProperty,
            ColumnGapProperty,
            RowGapProperty,
            GutterProperty,
            LayoutStrategyProperty);
        ColumnProperty.Changed.AddClassHandler<Control>(HandleItemLayoutPropertyChanged);
        SpanProperty.Changed.AddClassHandler<Control>(HandleItemLayoutPropertyChanged);
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        ClearMotionGhosts();
        _motionGhostLayer = null;
        base.OnTemplateChanged(e);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ClearMotionGhosts();
        base.OnApplyTemplate(e);
        _motionGhostLayer = e.NameScope.Find<Canvas>("PART_MotionGhostLayer");
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ClearMotionGhosts();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LeaveMotionDurationProperty && LeaveMotionDuration <= TimeSpan.Zero)
        {
            ClearMotionGhosts();
        }
    }

    /// <summary>
    /// Returns a leaving item to the generator before it attaches the container, including moves between
    /// different Masonry controls. Derived overrides must call the base implementation for item styles to apply.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        if (container.Parent is LeaveHost host)
        {
            host.Cancel();
            // Direct Items can already be in LogicalChildren while the leave host still owned their parent.
            // The generator skips adding a second logical entry in that case.
            if (LogicalChildren.Contains(container))
            {
                ((ISetLogicalParent)container).SetParent(this);
            }
        }

        base.PrepareContainerForItemOverride(container, item, index);
        container.Classes.Set(MasonrySemanticParts.ItemClass, true);
    }

    private static void HandleItemLayoutPropertyChanged(Control control, AvaloniaPropertyChangedEventArgs args)
    {
        if (control.GetVisualParent() is MasonryPanel panel)
        {
            panel.InvalidateStableAssignments();
        }
    }

    private void ClearMotionGhosts()
    {
        if (_motionGhostLayer is not { } layer)
        {
            return;
        }

        for (var i = layer.Children.Count - 1; i >= 0; i--)
        {
            if (layer.Children[i] is LeaveHost host)
            {
                host.Cancel();
            }
        }
    }

    private sealed class LeaveHost : Border
    {
        private readonly CancellationTokenSource _cancellation = new();

        public void Cancel()
        {
            // Detaching the host can complete the animation synchronously and dispose its source.
            _cancellation.Cancel();
            Release();
        }

        public async Task FadeAsync(TimeSpan duration, Easing easing)
        {
            try
            {
                var animation = new Animation
                {
                    Duration = duration,
                    Easing = easing,
                    FillMode = FillMode.Forward,
                    Children =
                    {
                        new KeyFrame { Cue = new Cue(0d), Setters = { new Setter(Visual.OpacityProperty, 1d) } },
                        new KeyFrame { Cue = new Cue(1d), Setters = { new Setter(Visual.OpacityProperty, 0d) } }
                    }
                };
                await animation.RunAsync(this, _cancellation.Token);
            }
            catch (OperationCanceledException) when (_cancellation.IsCancellationRequested)
            {
            }
            finally
            {
                Release();
                _cancellation.Dispose();
            }
        }

        private void Release()
        {
            if (Child is { } child)
            {
                Child = null;
                child.Classes.Remove(MasonrySemanticParts.ItemClass);
            }
            if (Parent is Canvas layer)
            {
                layer.Children.Remove(this);
            }
        }
    }
}

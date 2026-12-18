using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Internal layout engine for <see cref="Masonry" />. Derives from <see cref="Panel" /> and is
/// assembled as the <c>ItemsPanel</c> by the Masonry control theme. Not exposed to developers.
/// </summary>
/// <remarks>
/// The layout properties below mirror those on <see cref="Masonry" /> and are populated via
/// RelativeSource binding in the control theme. This keeps the engine decoupled from the
/// owner control and lets it be assembled purely in XAML.
/// </remarks>
internal class MasonryPanel : Panel
{
    #region 公共属性定义

    public static readonly StyledProperty<int> ColumnCountProperty =
        Masonry.ColumnCountProperty.AddOwner<MasonryPanel>();

    public static readonly StyledProperty<ResponsiveInt?> ColumnInfoProperty =
        Masonry.ColumnInfoProperty.AddOwner<MasonryPanel>();

    public static readonly StyledProperty<double> MinColumnWidthProperty =
        Masonry.MinColumnWidthProperty.AddOwner<MasonryPanel>();

    public static readonly StyledProperty<int> MaxColumnCountProperty =
        Masonry.MaxColumnCountProperty.AddOwner<MasonryPanel>();

    public static readonly StyledProperty<double> ColumnGapProperty =
        Masonry.ColumnGapProperty.AddOwner<MasonryPanel>();

    public static readonly StyledProperty<double> RowGapProperty =
        Masonry.RowGapProperty.AddOwner<MasonryPanel>();

    public static readonly StyledProperty<ResponsiveGutter?> GutterProperty =
        Masonry.GutterProperty.AddOwner<MasonryPanel>();

    public static readonly StyledProperty<MasonryLayoutStrategy> LayoutStrategyProperty =
        Masonry.LayoutStrategyProperty.AddOwner<MasonryPanel>();

    public static readonly StyledProperty<TimeSpan> MotionDurationProperty =
        Masonry.MotionDurationProperty.AddOwner<MasonryPanel>();

    public int ColumnCount
    {
        get => GetValue(ColumnCountProperty);
        set => SetValue(ColumnCountProperty, value);
    }

    public ResponsiveInt? ColumnInfo
    {
        get => GetValue(ColumnInfoProperty);
        set => SetValue(ColumnInfoProperty, value);
    }

    public double MinColumnWidth
    {
        get => GetValue(MinColumnWidthProperty);
        set => SetValue(MinColumnWidthProperty, value);
    }

    public int MaxColumnCount
    {
        get => GetValue(MaxColumnCountProperty);
        set => SetValue(MaxColumnCountProperty, value);
    }

    public double ColumnGap
    {
        get => GetValue(ColumnGapProperty);
        set => SetValue(ColumnGapProperty, value);
    }

    public double RowGap
    {
        get => GetValue(RowGapProperty);
        set => SetValue(RowGapProperty, value);
    }

    public ResponsiveGutter? Gutter
    {
        get => GetValue(GutterProperty);
        set => SetValue(GutterProperty, value);
    }

    public MasonryLayoutStrategy LayoutStrategy
    {
        get => GetValue(LayoutStrategyProperty);
        set => SetValue(LayoutStrategyProperty, value);
    }

    public TimeSpan MotionDuration
    {
        get => GetValue(MotionDurationProperty);
        set => SetValue(MotionDurationProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void InvalidateStableAssignments()
    {
        _stableColumnCount = 0;
        _measuredLayout = null;
        InvalidateMeasure();
    }

    #endregion

    // The scratch slots belong to the current measure. Only a completed arrange can change the
    // container-to-slot mapping used for stable columns, first appearance and leave positions.
    private ItemSlot[] _slots = [];
    private double[] _columnHeights = [];
    private LayoutSize? _measuredLayout;
    private double _previousAvailableWidth = double.NaN;
    private double? _arrangedEffectiveWidth;
    private readonly Dictionary<Control, ItemSlot> _arranged = new(ReferenceEqualityComparer.Instance);
    private int _stableColumnCount;
    private IMediaBreakAwareControl? _mediaOwner;
    private Masonry? _owner;
    private Rect? _motionViewport;
    private readonly Dictionary<Control, CancellationTokenSource> _itemMotions = new(ReferenceEqualityComparer.Instance);
    private bool _hasArrangement;
    private MasonryItemLayout[]? _published;
    private DispatcherOperation? _notification;

    static MasonryPanel()
    {
        AffectsMeasure<MasonryPanel>(
            ColumnCountProperty,
            ColumnInfoProperty,
            MinColumnWidthProperty,
            MaxColumnCountProperty,
            ColumnGapProperty,
            RowGapProperty,
            GutterProperty,
            LayoutStrategyProperty);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _owner = this.FindAncestorOfType<Masonry>();
        if (_owner is not null)
        {
            EffectiveViewportChanged += HandleEffectiveViewportChanged;
        }
        _mediaOwner = MediaQueryHost.FindOwner(this);
        if (_mediaOwner is not null)
        {
            _mediaOwner.MediaBreakPointChanged += HandleMediaBreakChanged;
        }
        InvalidateMeasure();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        EffectiveViewportChanged -= HandleEffectiveViewportChanged;
        if (_mediaOwner is not null)
        {
            _mediaOwner.MediaBreakPointChanged -= HandleMediaBreakChanged;
            _mediaOwner = null;
        }
        _notification?.Abort();
        _notification = null;
        _published = null;
        CancelAppearMotions();
        _motionViewport = null;
        _hasArrangement = false;
        _owner = null;
        _arranged.Clear();
        _stableColumnCount = 0;
        _measuredLayout = null;
        _previousAvailableWidth = double.NaN;
        _arrangedEffectiveWidth = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LayoutStrategyProperty)
        {
            _stableColumnCount = 0;
        }
        if (change.Property == MotionDurationProperty && MotionDuration <= TimeSpan.Zero)
        {
            CancelAppearMotions();
        }
    }

    protected override void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _hasArrangement = false;
        _measuredLayout = null;
        base.ChildrenChanged(sender, e);
        if (e.Action is not (NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace) ||
            e.OldItems is null)
        {
            return;
        }

        foreach (Control child in e.OldItems)
        {
            if (_itemMotions.Remove(child, out var motion))
            {
                motion.Cancel();
            }
            if (_arranged.Remove(child, out var slot) && _owner is not null && IsInMotionRange(slot.Bounds))
            {
                _owner.RemoveItem(this, child, slot.Bounds);
            }
            else
            {
                child.Classes.Remove(MasonrySemanticParts.ItemClass);
            }
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        // A host can measure at a fractional or infinite width and arrange at a different width.
        // Reuse that final width until the constraint changes to avoid oscillating child heights.
        if (!_previousAvailableWidth.Equals(availableSize.Width))
        {
            _arrangedEffectiveWidth = null;
        }
        _previousAvailableWidth = availableSize.Width;
        var layout = CalculateLayout(_arrangedEffectiveWidth ?? availableSize.Width);
        _measuredLayout = layout;
        // The extent still follows the measure constraint so a shrinking viewport can release space.
        var width = _arrangedEffectiveWidth.HasValue ? ResolveEffectiveWidth(availableSize.Width) : layout.Width;
        return new Size(width, layout.Height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _hasArrangement = false;
        var width = ResolveEffectiveWidth(finalSize.Width);
        _arrangedEffectiveWidth = width;
        var layout = _measuredLayout is { } measured && measured.Count == Children.Count &&
                     measured.Width.Equals(width) ? measured : CalculateLayout(width);
        _measuredLayout = null;

        var animate = _motionViewport.HasValue && MotionDuration > TimeSpan.Zero;
        for (var i = 0; i < layout.Count; i++)
        {
            var child = Children[i];
            var bounds = _slots[i].Bounds;
            if (animate && !_arranged.ContainsKey(child) && IsInMotionRange(bounds))
            {
                StartAppearMotion(child);
            }
            child.Arrange(bounds);
        }

        if (layout.Count != Children.Count || _owner is null || _owner.ItemsView.Count != layout.Count)
        {
            return finalSize;
        }
        for (var i = 0; i < layout.Count; i++)
        {
            // A later measure may overwrite the scratch slots. Keep item identity with the committed placement.
            _arranged[Children[i]] = _slots[i] with { Item = _owner.ItemsView[i] };
        }
        _hasArrangement = true;
        _stableColumnCount = LayoutStrategy == MasonryLayoutStrategy.StableColumns ? layout.ColumnCount : 0;
        QueueLayoutChanged();
        return finalSize;
    }

    private void HandleMediaBreakChanged(object? sender, MediaBreakPointChangedEventArgs args)
    {
        _measuredLayout = null;
        _arrangedEffectiveWidth = null;
        InvalidateMeasure();
    }

    private double ResolveEffectiveWidth(double availableWidth)
    {
        if (double.IsFinite(availableWidth))
        {
            return Math.Max(0, availableWidth);
        }
        return ResolveAvailableWidth(availableWidth, ResolveGaps(GetBreakPoint()).ColumnGap);
    }

    private LayoutSize CalculateLayout(double availableWidth)
    {
        var breakPoint = GetBreakPoint();
        var (columnGap, rowGap) = ResolveGaps(breakPoint);
        var width = ResolveAvailableWidth(availableWidth, columnGap);
        var columnCount = CalculateColumnCount(width, columnGap, breakPoint);
        var columnWidth = Math.Max(0, (width - columnGap * (columnCount - 1)) / columnCount);
        var reuseColumns = _stableColumnCount == columnCount;
        var count = Children.Count;
        if (_slots.Length < count)
        {
            _slots = new ItemSlot[Math.Max(count, _slots.Length * 2)];
        }
        if (_columnHeights.Length < columnCount)
        {
            _columnHeights = new double[columnCount];
        }
        var heights = _columnHeights.AsSpan(0, columnCount);
        heights.Clear();
        var maxHeight = 0d;
        for (var i = 0; i < count; i++)
        {
            var child = Children[i];
            if (!child.IsVisible)
            {
                _slots[i] = new ItemSlot(default, -1, false);
                continue;
            }

            var full = Masonry.GetSpan(child) == MasonryItemSpan.Full;
            var targetWidth = full ? width : columnWidth;
            child.Measure(new Size(targetWidth, double.PositiveInfinity));
            var column = 0;
            if (!full)
            {
                if (Masonry.GetColumn(child) is { } pinned)
                {
                    column = Math.Clamp(pinned, 0, columnCount - 1);
                }
                else if (reuseColumns && _arranged.TryGetValue(child, out var previous) &&
                         previous is { Column: >= 0, IsFullSpan: false })
                {
                    column = previous.Column;
                }
                else
                {
                    column = IndexOfShortestColumn(heights);
                }
            }

            var top = full ? maxHeight : heights[column];
            var y = top > 0 ? top + rowGap : 0;
            var rect = new Rect(column * (columnWidth + columnGap), y, targetWidth, child.DesiredSize.Height);
            _slots[i] = new ItemSlot(rect, column, full);
            maxHeight = Math.Max(maxHeight, rect.Bottom);
            if (full)
            {
                heights.Fill(rect.Bottom);
            }
            else
            {
                heights[column] = rect.Bottom;
            }
        }
        return new LayoutSize(width, maxHeight, columnCount, count);
    }

    private double ResolveAvailableWidth(double availableWidth, double columnGap)
    {
        if (double.IsFinite(availableWidth))
        {
            return Math.Max(0, availableWidth);
        }

        var maxColumns     = Math.Max(1, MaxColumnCount);
        var minColumnWidth = Math.Max(1, NormalizeFinite(MinColumnWidth, 1d));
        return minColumnWidth * maxColumns + columnGap * (maxColumns - 1);
    }

    private int CalculateColumnCount(double width, double columnGap, MediaBreakPoint breakPoint)
    {
        if (ColumnInfo?.TryResolve(breakPoint, out var responsiveColumnCount) == true && responsiveColumnCount > 0)
        {
            return responsiveColumnCount;
        }

        if (ColumnCount > 0)
        {
            return ColumnCount;
        }

        var maxColumns     = Math.Max(1, MaxColumnCount);
        var minColumnWidth = Math.Max(1, NormalizeFinite(MinColumnWidth, 1d));
        var columnCount    = (int)Math.Floor((width + columnGap) / (minColumnWidth + columnGap));
        return Math.Clamp(columnCount, 1, maxColumns);
    }

    private (double ColumnGap, double RowGap) ResolveGaps(MediaBreakPoint breakPoint)
    {
        var fallback = (NormalizeGap(ColumnGap), NormalizeGap(RowGap));
        if (Gutter is { } responsive && responsive.TryResolve(breakPoint, fallback, out var gutter))
        {
            return (NormalizeGap(gutter.Horizontal), NormalizeGap(gutter.Vertical));
        }

        return fallback;
    }

    private MediaBreakPoint GetBreakPoint()
    {
        return (_mediaOwner ?? MediaQueryHost.FindOwner(this))?.MediaBreakPoint ?? MediaBreakPoint.Large;
    }

    private static double NormalizeGap(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
        {
            return 0;
        }
        return value;
    }

    private static double NormalizeFinite(double value, double fallback)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return fallback;
        }
        return value;
    }

    private static int IndexOfShortestColumn(ReadOnlySpan<double> columnHeights)
    {
        var columnIndex = 0;
        var minHeight   = columnHeights[0];
        for (var i = 1; i < columnHeights.Length; i++)
        {
            if (columnHeights[i] < minHeight)
            {
                columnIndex = i;
                minHeight   = columnHeights[i];
            }
        }
        return columnIndex;
    }

    private bool IsArrangementValid => _hasArrangement && IsMeasureValid && IsArrangeValid &&
        _owner is { IsMeasureValid: true, IsArrangeValid: true } && ReferenceEquals(_owner.ItemsPanelRoot, this);

    internal IReadOnlyList<MasonryItemLayout>? GetLayoutSnapshot()
    {
        return IsArrangementValid ? Array.AsReadOnly(CaptureLayout()) : null;
    }

    private MasonryItemLayout[] CaptureLayout()
    {
        var items = new MasonryItemLayout[Children.Count];
        for (var i = 0; i < items.Length; i++)
        {
            var child = Children[i];
            var slot = _arranged[child];
            items[i] = new MasonryItemLayout(child, i, slot.Column, slot.IsFullSpan) { Item = slot.Item };
        }
        return items;
    }

    private void QueueLayoutChanged()
    {
        if (_owner?.IsLayoutChangedObserved != true)
        {
            _published = null;
            return;
        }
        if (_notification is not null || MatchesPublishedLayout())
        {
            return;
        }
        _notification = Dispatcher.InvokeAsync(PublishLayoutChanged, DispatcherPriority.Loaded);
    }

    private bool MatchesPublishedLayout()
    {
        if (_published is null)
        {
            return Children.Count == 0;
        }
        if (_published.Length != Children.Count)
        {
            return false;
        }
        for (var i = 0; i < _published.Length; i++)
        {
            ref readonly var item = ref _published[i];
            var child = Children[i];
            var slot = _arranged[child];
            if (!ReferenceEquals(item.Element, child) || !ReferenceEquals(item.Item, slot.Item) ||
                item.Column != slot.Column || item.IsFullSpan != slot.IsFullSpan)
            {
                return false;
            }
        }
        return true;
    }

    private void PublishLayoutChanged()
    {
        _notification = null;
        // A new measure or collection change can precede this callback. The next arrange will queue
        // the current result. A sequence that returned to its published assignment stays silent.
        if (!IsArrangementValid || _owner?.IsLayoutChangedObserved != true || MatchesPublishedLayout())
        {
            return;
        }
        var items = CaptureLayout();
        _published = items;
        _owner.NotifyLayoutChanged(Array.AsReadOnly(items));
    }

    private void HandleEffectiveViewportChanged(object? sender, EffectiveViewportChangedEventArgs e)
    {
        var firstViewport = !_motionViewport.HasValue;
        _motionViewport = e.EffectiveViewport;
        // The first viewport arrives after arrange and before rendering. Starting here avoids creating
        // animations for every off-screen item and immediately cancelling them on the same frame.
        if (firstViewport && MotionDuration > TimeSpan.Zero)
        {
            foreach (var (child, slot) in _arranged)
            {
                if (IsInMotionRange(slot.Bounds))
                {
                    StartAppearMotion(child);
                }
            }
        }
        else if (_itemMotions.Count > 0)
        {
            foreach (var (child, motion) in _itemMotions.ToArray())
            {
                if (!_arranged.TryGetValue(child, out var slot) || !IsInMotionRange(slot.Bounds))
                {
                    motion.Cancel();
                }
            }
        }
    }

    private bool IsInMotionRange(Rect arrangedRect)
    {
        if (_motionViewport is not { } viewport ||
            !double.IsFinite(viewport.X) || !double.IsFinite(viewport.Y) ||
            !double.IsFinite(viewport.Width) || !double.IsFinite(viewport.Height))
        {
            return true;
        }
        if (viewport.Width <= 0 || viewport.Height <= 0)
        {
            return false;
        }
        return viewport.Inflate(new Thickness(viewport.Width, viewport.Height)).Intersects(arrangedRect);
    }

    private void CancelAppearMotions()
    {
        foreach (var motion in _itemMotions.Values.ToArray())
        {
            motion.Cancel();
        }
        _itemMotions.Clear();
    }

    // First arrangement and proximity to the viewport are runtime decisions unavailable to ControlTheme.
    private void StartAppearMotion(Control child)
    {
        if (!child.IsVisible || MotionDuration <= TimeSpan.Zero)
        {
            return;
        }
        var cancellation = new CancellationTokenSource();
        _itemMotions.Add(child, cancellation);
        _ = RunAppearMotionAsync(child, MotionDuration, cancellation);
    }

    private async Task RunAppearMotionAsync(Control child, TimeSpan duration, CancellationTokenSource cancellation)
    {
        try
        {
            // Dispose the animation-priority preset to restore the item's own style or local opacity.
            using var preset = child.SetValue(Visual.OpacityProperty, 0d, BindingPriority.Animation);
            var animation = new Animation
            {
                Duration = duration,
                Easing = MasonryMotionEasing.Resolve(this),
                Children =
                {
                    new KeyFrame { Cue = new Cue(0d), Setters = { new Setter(Visual.OpacityProperty, 0d) } },
                    new KeyFrame { Cue = new Cue(1d), Setters = { new Setter(Visual.OpacityProperty, 1d) } }
                }
            };
            await animation.RunAsync(child, cancellation.Token);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
        }
        finally
        {
            if (_itemMotions.TryGetValue(child, out var current) && ReferenceEquals(current, cancellation))
            {
                _itemMotions.Remove(child);
            }
            cancellation.Dispose();
        }
    }

    private readonly record struct ItemSlot(Rect Bounds, int Column, bool IsFullSpan, object? Item = null);
    private readonly record struct LayoutSize(double Width, double Height, int ColumnCount, int Count);
}

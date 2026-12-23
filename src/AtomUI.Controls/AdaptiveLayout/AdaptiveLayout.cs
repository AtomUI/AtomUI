using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AtomUI.Controls;

/// <summary>
/// Arranges <see cref="AdaptivePane" /> children horizontally according to the width
/// their immediate container provides. One main pane receives all unassigned space.
/// </summary>
/// <remarks>
/// Leave <see cref="AdaptivePane.GrowthRange" /> unset on exactly one pane. Growth
/// intervals may touch but must not overlap, even for hidden panes. Children keep
/// declaration order regardless of the order in which they grow. An empty layout is valid.
/// </remarks>
public sealed class AdaptiveLayout : Panel
{
    private Configuration? _configuration;
    private double _heightConstraint;

    internal void InvalidateConfiguration()
    {
        _configuration = null;
        InvalidateMeasure();
    }

    /// <inheritdoc />
    protected override void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _configuration = null;
        base.ChildrenChanged(sender, e);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _configuration = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        _heightConstraint = availableSize.Height;
        if (Children.Count == 0)
        {
            return default;
        }

        var config = _configuration ??= new Configuration(Children);
        var width = double.IsPositiveInfinity(availableSize.Width)
            ? config.MeasureNaturalWidth(availableSize.Height)
            : availableSize.Width;
        config.Solve(width, UseLayoutRounding ? LayoutHelper.GetLayoutScale(this) : 0);

        var height = 0d;
        for (var i = 0; i < config.Panes.Length; i++)
        {
            var slot = config.Slots[i];
            var pane = config.Panes[i];
            pane.MeasureSlot(new Size(slot.Width, availableSize.Height), slot.IsOpen, slot.State);
            if (slot.IsOpen)
            {
                height = Math.Max(height, pane.DesiredSize.Height);
            }
        }

        return new Size(width, Math.Min(height, availableSize.Height));
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count == 0)
        {
            return finalSize;
        }

        var config = _configuration ??= new Configuration(Children);
        config.Solve(finalSize.Width, UseLayoutRounding ? LayoutHelper.GetLayoutScale(this) : 0);
        var hasArea = finalSize.Width > 0 && finalSize.Height > 0;
        AdaptivePane? focused = null;
        for (var i = 0; i < config.Panes.Length; i++)
        {
            var pane = config.Panes[i];
            var slot = config.Slots[i];
            pane.IsClosing = !hasArea || !slot.IsOpen || pane.ChangesPresenter(slot.State);
            if (pane.IsClosing && pane.IsKeyboardFocusWithin)
            {
                focused = pane;
            }

            if (hasArea && IsEffectivelyVisible && pane.IsVisible)
            {
                pane.IsRestorePending = !slot.IsOpen;
                pane.IsExpansionPending = slot.State != AdaptivePaneState.Expanded;
            }
        }

        // Mark every closing region before considering a fallback in a sibling.
        focused?.MoveFocusOutside();
        for (var i = 0; i < config.Panes.Length; i++)
        {
            var pane = config.Panes[i];
            var slot = config.Slots[i];
            if (pane.Parent != this)
            {
                continue;
            }

            // A zero-height row hides the presentation without advancing its recovery thresholds.
            var state = hasArea ? slot.State : AdaptivePaneState.Collapsed;
            var isOpen = hasArea && slot.IsOpen;
            pane.CommitPresentation(state, isOpen);
            pane.IsClosing = false;
            // Opening a presenter invalidates its measure. Keep the parent's height constraint
            // so deferred content can still grow beyond the first arranged height in a scroll viewer.
            pane.MeasureSlot(new Size(slot.Width, _heightConstraint), isOpen, state);
            pane.Arrange(new Rect(slot.Offset, 0, slot.Width, finalSize.Height));
        }

        return finalSize;
    }

    // Rebuild only for structural and configuration changes. A local reference keeps
    // one arrangement consistent if a visibility observer edits the next configuration.
    private sealed class Configuration
    {
        internal AdaptivePane[] Panes { get; }
        internal PaneSlot[] Slots { get; }
        private readonly PaneConstraint[] _constraints;
        private readonly bool[] _wasClosed;
        private readonly bool[] _wasCompact;
        private double _width = double.NaN;
        private double _scale;

        internal Configuration(Avalonia.Controls.Controls children)
        {
            Panes = new AdaptivePane[children.Count];
            Slots = new PaneSlot[children.Count];
            _constraints = new PaneConstraint[children.Count];
            _wasClosed = new bool[children.Count];
            _wasCompact = new bool[children.Count];
            var ranges = new List<(PaneGrowthRange Range, int Index)>();
            var main = -1;
            for (var i = 0; i < children.Count; i++)
            {
                if (children[i] is not AdaptivePane pane)
                {
                    throw new InvalidOperationException($"AdaptiveLayout child {i} must be an AdaptivePane.");
                }

                if (!double.IsNaN(pane.Width) || pane.MinWidth != 0 || !double.IsPositiveInfinity(pane.MaxWidth) ||
                    pane.HorizontalAlignment != HorizontalAlignment.Stretch || pane.Margin.Left != 0 || pane.Margin.Right != 0)
                {
                    throw new InvalidOperationException(
                        $"AdaptivePane {i} must stretch horizontally with automatic width, no width limits or horizontal margin.");
                }

                if (pane.CompactRevealWidth > pane.RevealWidth)
                {
                    throw new InvalidOperationException($"AdaptivePane {i}: CompactRevealWidth exceeds RevealWidth.");
                }

                if (pane.GrowthRange is { } range)
                {
                    if (pane.RevealWidth + pane.RestoreDelta > range.End - range.Start)
                    {
                        throw new InvalidOperationException(
                            $"AdaptivePane {i}: RevealWidth + RestoreDelta exceeds the capacity of [{range}].");
                    }

                    ranges.Add((range, i));
                }
                else if (main >= 0)
                {
                    throw new InvalidOperationException($"AdaptiveLayout has two main panes at {main} and {i}.");
                }
                else
                {
                    main = i;
                }

                Panes[i] = pane;
                _constraints[i] = new PaneConstraint(pane.GrowthRange, pane.IsVisible, pane.RevealWidth,
                                                     pane.RestoreDelta, pane.CompactRevealWidth);
            }

            if (main < 0)
            {
                throw new InvalidOperationException("AdaptiveLayout requires one main pane without a GrowthRange.");
            }

            ranges.Sort(static (a, b) => a.Range.Start.CompareTo(b.Range.Start));
            for (var i = 1; i < ranges.Count; i++)
            {
                var previous = ranges[i - 1];
                var current = ranges[i];
                if (current.Range.Start < previous.Range.End)
                {
                    throw new InvalidOperationException(
                        $"AdaptivePane {current.Index} [{current.Range}] overlaps pane {previous.Index} [{previous.Range}].");
                }
            }
        }

        internal double MeasureNaturalWidth(double height)
        {
            var width = 0d;
            var lastEnd = 0d;
            for (var i = 0; i < Panes.Length; i++)
            {
                if (!_constraints[i].IsVisible)
                {
                    continue;
                }

                if (_constraints[i].Range is { } range)
                {
                    lastEnd = Math.Max(lastEnd, range.End);
                    width += range.End - range.Start;
                }
                else
                {
                    Panes[i].MeasureSlot(new Size(double.PositiveInfinity, height), true, AdaptivePaneState.Expanded);
                    width += Panes[i].DesiredSize.Width;
                }
            }

            return Math.Max(lastEnd, width);
        }

        internal void Solve(double width, double scale)
        {
            if (_width == width && _scale == scale)
            {
                return;
            }

            for (var i = 0; i < Panes.Length; i++)
            {
                _wasClosed[i] = Panes[i].IsRestorePending;
                _wasCompact[i] = Panes[i].IsExpansionPending;
            }

            AdaptiveLayoutSolver.Solve(_constraints, _wasClosed, Slots, width, scale, _wasCompact);
            _width = width;
            _scale = scale;
        }
    }
}

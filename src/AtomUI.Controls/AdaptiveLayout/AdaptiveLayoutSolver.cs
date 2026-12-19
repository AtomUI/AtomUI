namespace AtomUI.Controls;

internal readonly record struct PaneConstraint(
    PaneGrowthRange? Range, bool IsVisible, double RevealWidth, double RestoreDelta,
    double? CompactRevealWidth = null);

internal readonly record struct PaneSlot(double Offset, double Width, bool IsOpen, AdaptivePaneState State);

internal static class AdaptiveLayoutSolver
{
    // A zero scale selects continuous DIP arithmetic. With rounding, shared endpoints must
    // map to the same pixel even if two independently rounded capacities would disagree.
    internal static void Solve(ReadOnlySpan<PaneConstraint> constraints, ReadOnlySpan<bool> wasClosed,
                               Span<PaneSlot> slots, double width, double scale,
                               ReadOnlySpan<bool> wasCompact = default)
    {
        var total = ToUnits(width, scale);
        var remaining = total;
        for (var i = 0; i < constraints.Length; i++)
        {
            var extent = 0d;
            var constraint = constraints[i];
            if (constraint is { IsVisible: true, Range: { } range })
            {
                var start = ToUnits(Math.Min(width, range.Start), scale);
                var end = ToUnits(Math.Min(width, range.End), scale);
                extent = end - start;
                remaining -= extent;
            }

            slots[i] = new PaneSlot(0, extent, false, AdaptivePaneState.Collapsed);
        }

        var offset = 0d;
        var divisor = scale > 0 ? scale : 1;
        for (var i = 0; i < constraints.Length; i++)
        {
            var constraint = constraints[i];
            var isMain = constraint.Range == null;
            var extent = isMain ? Math.Max(0, remaining) : slots[i].Width;
            // Presentation has no influence on allocation. Below the smallest usable
            // action we keep the slot but take its presenter out of the input tree.
            var hasWidth = constraint.IsVisible && extent > 0;
            var restore = wasClosed[i] ? constraint.RestoreDelta : 0;
            var minimum = constraint.CompactRevealWidth ?? constraint.RevealWidth;
            var isOpen = hasWidth && extent >= MinimumUnits(minimum + restore, scale);
            var expand = constraint.RevealWidth;
            if (constraint.CompactRevealWidth != null && !wasCompact.IsEmpty && wasCompact[i])
            {
                expand += constraint.RestoreDelta;
            }

            var state = !hasWidth ? AdaptivePaneState.Collapsed
                : isOpen && extent >= MinimumUnits(expand, scale) ? AdaptivePaneState.Expanded
                : AdaptivePaneState.Compact;
            slots[i] = new PaneSlot(offset / divisor, extent / divisor, isOpen, state);
            offset += extent;
        }
    }

    private static double MinimumUnits(double length, double scale) =>
        scale > 0 ? Math.Ceiling(length * scale) : length;

    private static double ToUnits(double length, double scale) =>
        scale > 0 ? Math.Round(length * scale, MidpointRounding.AwayFromZero) : length;
}

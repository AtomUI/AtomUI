using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Theme.Resources;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal static class TimelineIndicatorResources
{
    public static TimelineIndicatorTokenResourceKeys IndicatorTokenResourceKeys { get; } = new(
        ControlTokenResourceKey.Global(TimelineTokens.Identity, SharedTokenKind.RelativeLineHeight),
        ControlTokenResourceKey.Global(TimelineTokens.Identity, SharedTokenKind.ColorPrimary));
}

/// <summary>
/// Displays a sequence of items along a vertical or horizontal line, each item in a
/// <see cref="TimelineItem" /> marked by an indicator node.
/// </summary>
public partial class Timeline : AbstractTimeline
{
    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new TimelineItem();

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is TimelineItem timelineItem)
        {
            timelineItem.Classes.Add(TimelineSemanticParts.ItemClass);
        }
    }

    /// <inheritdoc />
    protected override AbstractTimelineItem CreatePendingItem()
    {
        var item = new TimelineItem();
        item.Classes.Add(TimelineSemanticParts.ItemClass);
        return item;
    }
}

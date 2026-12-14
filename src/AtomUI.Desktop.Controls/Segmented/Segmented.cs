using AtomUI.Controls.Commons;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A single-selection group that presents data and inline <see cref="SegmentedItem" /> options in a row or column.
/// </summary>
public partial class Segmented : AbstractSegmented
{
    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new SegmentedItem();
    }

    /// <inheritdoc />
    protected override void PrepareSegmentedItem(AbstractSegmentedItem segmentedItem, object? item, int index)
    {
        base.PrepareSegmentedItem(segmentedItem, item, index);
        if (segmentedItem is SegmentedItem)
        {
            segmentedItem.Classes.Add(SegmentedSemanticParts.ItemClass);
        }
    }
}

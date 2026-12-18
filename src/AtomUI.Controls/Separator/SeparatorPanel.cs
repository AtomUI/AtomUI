using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Lays out the two rails and the intervening title in the separator template.
/// </summary>
internal sealed class SeparatorPanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        var desired = base.MeasureOverride(availableSize);
        return TemplatedParent is AbstractSeparator owner &&
               Children is [SeparatorRail start, TextBlock title, SeparatorRail end]
            ? new SeparatorLayout(this, start, title, end).Measure(owner, availableSize)
            : desired;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (TemplatedParent is not AbstractSeparator owner ||
            Children is not [SeparatorRail start, TextBlock title, SeparatorRail end])
        {
            return base.ArrangeOverride(finalSize);
        }

        new SeparatorLayout(this, start, title, end).Arrange(owner, finalSize);
        return finalSize;
    }
}

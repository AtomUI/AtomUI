using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Concrete arrow-decorated box with its default theme: a content box with a triangular arrow. Tooltips, tours
/// and flyout presenters host it as their arrow decorator part; the contract is the one of
/// <see cref="AbstractArrowDecoratedBox" />.
/// </summary>
public class ArrowDecoratedBox : AbstractArrowDecoratedBox
{
}

// Reserves the docked strip during measure. The box arranges its arrow once, after the body size is known.
// A general-purpose panel would first stretch the arrow over the strip and publish transient bounds.
internal sealed class ArrowPositionDecorator : Decorator
{
    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize) => finalSize;
}

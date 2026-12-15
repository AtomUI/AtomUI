using AtomUI.Controls.Commons;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The desktop dot badge. It adds to <see cref="AbstractDotBadge" /> the adorner that paints the status dot.
/// </summary>
public partial class DotBadge : AbstractDotBadge
{
    /// <inheritdoc />
    private protected override BadgeAdorner CreateAdorner() =>
        new DotBadgeAdorner { Classes = { "semantic-scope-indicator" } };
}

using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Controls.Commons;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The desktop count badge. It adds to <see cref="AbstractCountBadge" /> the adorner that paints the count
/// indicator.
/// </summary>
public partial class CountBadge : AbstractCountBadge
{
    /// <inheritdoc />
    private protected override object? LabelTokenKey => CountBadgeTokenKind.TextColor;

    /// <inheritdoc />
    private protected override BadgeAdorner CreateAdorner() =>
        new CountBadgeAdorner { Classes = { "semantic-scope-indicator" } };
}

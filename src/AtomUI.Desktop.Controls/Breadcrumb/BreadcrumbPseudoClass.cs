namespace AtomUI.Desktop.Controls;

/// <summary>
/// The default theme uses <see cref="HasIcon" /> to select the icon template and the item's
/// <c>IsLast</c> property to style the last item. Both states are available to custom selectors.
/// </summary>
public static class BreadcrumbPseudoClass
{
    /// <summary>
    /// Pseudo-class of an item whose <see cref="BreadcrumbItem.Icon" /> is not <see langword="null" />.
    /// </summary>
    public const string HasIcon = ":has-icon";
    /// <summary>
    /// Pseudo-class of the last item of a breadcrumb, which has no separator after it.
    /// </summary>
    public const string IsLast = ":is-last";
}
namespace AtomUI.Desktop.Controls;

/// <summary>
/// A navigation item that can open the entries of its node in a <see cref="NavItemFlyout" />. The static members of
/// <see cref="NavItemFlyout" /> coordinate the flyouts of the items of one navigation through it.
/// </summary>
internal interface INavFlyoutItem
{
    /// <summary>
    /// The node of the item, or <see langword="null" /> while the container is not bound.
    /// </summary>
    INavNode? Node { get; }

    bool IsEffectivelyEnabled { get; }

    /// <summary>
    /// Whether the item can open a flyout now.
    /// </summary>
    bool CanOpenFlyout { get; }

    /// <summary>
    /// The flyout of the item, or <see langword="null" /> before its first opening and after it was released.
    /// </summary>
    NavItemFlyout? ItemFlyout { get; }

    /// <summary>
    /// Returns the flyout of the item, creating it when the item can open one, or <see langword="null" />.
    /// </summary>
    NavItemFlyout? EnsureFlyout();

    /// <summary>
    /// Closes and drops the flyout of the item, if it was created. The next opening creates a new one.
    /// </summary>
    void ReleaseFlyout();
}

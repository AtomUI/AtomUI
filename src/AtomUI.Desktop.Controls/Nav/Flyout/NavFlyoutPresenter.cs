using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Presents the entries of a navigation node in the popup of a navigation flyout, the popup that a collapsed
/// <c>SideNav</c> and a <c>TopNav</c> open for an item with child entries. It is a <see cref="MenuFlyoutPresenter" />,
/// so the menu family provides cascading, hover delays, keyboard navigation and scrolling; this type adds the
/// navigation look of its theme and the mapping of the entries: a node becomes a menu item, a group a menu item
/// group and a divider a menu separator. The navigation control creates and configures the presenter; it is not
/// meant to be created in application code.
/// </summary>
public sealed class NavFlyoutPresenter : MenuFlyoutPresenter
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsDarkStyleProperty =
        AvaloniaProperty.Register<NavFlyoutPresenter, bool>(nameof(IsDarkStyle), inherits: true);

    internal bool IsDarkStyle
    {
        get => GetValue(IsDarkStyleProperty);
        set => SetValue(IsDarkStyleProperty, value);
    }

    #endregion

    #region 内部协作 API

    /// <summary>
    /// The selection state that the item containers read their selection marks from. Containers prepared after a
    /// change read the new value.
    /// </summary>
    internal NavSelectionState? NavSelection { get; set; }

    #endregion

    internal NavFlyoutPresenter()
    {
    }

    /// <summary>
    /// Returns <see langword="true" /> for every entry, with a recycle key per entry kind.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The item is not an <see cref="INavNode" />, a <see cref="NavGroup" /> or a <see cref="NavDivider" />.
    /// </exception>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NavFlyoutItem.NeedsEntryContainer(item, out recycleKey);
    }

    /// <summary>
    /// Creates the container of an entry: a navigation menu item for a node, a menu item group for a group and a
    /// <see cref="MenuSeparator" /> with the navigation divider look for a divider.
    /// </summary>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return NavFlyoutItem.CreateEntryContainer(item);
    }

    /// <summary>
    /// Prepares the container as the base member does, gives a menu item or group container the sub-menu semantic
    /// level, so that it carries the sub-menu markers of the navigation and its contents follow, then binds it to its
    /// entry and applies the selection marks.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        // The entries of a navigation flyout are the sub-menu level of the navigation: the base gives a plain menu
        // container the first-level item marker, which the top-level parts of the navigation would match.
        switch (container)
        {
            case MenuItem menuItem:
                menuItem.SemanticLevel = MenuSemanticLevel.SubMenu;
                break;
            case MenuItemGroup group:
                group.SemanticLevel = MenuSemanticLevel.SubMenu;
                break;
        }

        NavFlyoutItem.PrepareEntryContainer(container, item, NavSelection);
    }

    /// <summary>
    /// Releases the binding of the container to its entry, then clears it as the base member does.
    /// </summary>
    protected override void ClearContainerForItemOverride(Control container)
    {
        NavFlyoutItem.ClearEntryContainer(container);
        base.ClearContainerForItemOverride(container);
    }
}

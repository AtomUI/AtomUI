namespace AtomUI.Desktop.Controls;

/// <summary>
/// Pseudo-class names that <see cref="SideNav" /> sets on itself, on its item containers and on their headers.
/// </summary>
public static class SideNavPseudoClass
{
    /// <summary>
    /// Set on the <see cref="SideNav" /> while <c>IsDarkStyle</c> is <see langword="true" />.
    /// </summary>
    public const string DarkStyle = ":dark";

    /// <summary>
    /// Set on the <see cref="SideNav" /> while <c>IsDarkStyle</c> is <see langword="false" />, so that exactly one of
    /// this class and <see cref="DarkStyle" /> is set.
    /// </summary>
    public const string LightStyle = ":light";

    /// <summary>
    /// Set on the <see cref="SideNav" /> while <c>IsCollapsed</c> is <see langword="true" /> and the navigation shows
    /// its icon rail.
    /// </summary>
    public const string Collapsed = ":collapsed";

    /// <summary>
    /// Set on an item container while its node is expanded and its child items are shown below its header.
    /// </summary>
    public const string Expanded = ":expanded";

    /// <summary>
    /// Set on an item container whose node is an entry of the first level of the navigation, directly or inside a
    /// top-level group.
    /// </summary>
    public const string TopLevel = ":toplevel";

    /// <summary>
    /// Set on an item container whose node is the selected node.
    /// </summary>
    public const string Selected = ":selected";

    /// <summary>
    /// Set on an item container whose node is an ancestor of the selected node. The selected item itself does not
    /// carry it.
    /// </summary>
    public const string SelectedPath = ":selected-path";

    /// <summary>
    /// Set on an item container while it is the keyboard active item and the keyboard focus is visible.
    /// </summary>
    public const string KeyboardActive = ":keyboard-active";

    // Set on an item header while its Icon is set. The header is internal, so the name is not public.
    internal const string Icon = ":icon";
}

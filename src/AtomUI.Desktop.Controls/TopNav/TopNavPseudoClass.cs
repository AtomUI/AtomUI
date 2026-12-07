namespace AtomUI.Desktop.Controls;

/// <summary>
/// Pseudo-class names that <see cref="TopNav" /> sets on itself and on its item containers.
/// </summary>
public static class TopNavPseudoClass
{
    /// <summary>
    /// Set on the <see cref="TopNav" /> while <c>IsDarkStyle</c> is <see langword="true" />.
    /// </summary>
    public const string DarkStyle = ":dark";

    /// <summary>
    /// Set on the <see cref="TopNav" /> while <c>IsDarkStyle</c> is <see langword="false" />, so that exactly one of
    /// this class and <see cref="DarkStyle" /> is set.
    /// </summary>
    public const string LightStyle = ":light";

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

    /// <summary>
    /// Set on an item container while the flyout with the child entries of its node is open.
    /// </summary>
    public const string Open = ":open";
}

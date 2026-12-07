using AtomUI.Desktop.Controls;
using Avalonia.Controls;

namespace AtomUI.Toolkits.GalleryBase.Shell;

/// <summary>
/// Exposes the parts of a sidebar navigation view that <see cref="GalleryShellView" /> lays out and collapses.
/// </summary>
/// <remarks>
/// When the navigation view passed to the shell implements this interface and <see cref="SidebarNav" /> is not
/// <see langword="null" />, <see cref="SideNav.IsCollapsed" /> of that navigation is the collapsed state of the
/// sidebar. The view may toggle it, for example from <see cref="SidebarHeaderAction" />, and the shell sets it from the
/// enclosing media breakpoint. The shell owns the width of the sidebar: the configured sidebar width while the
/// navigation is expanded, and the <c>InlineCollapsedWidth</c> token of the navigation while it is collapsed. The shell
/// never sets the width of the navigation itself. Otherwise the sidebar keeps its configured width.
/// </remarks>
public interface IGallerySidebarNavHost
{
    /// <summary>
    /// The side navigation of the sidebar, whose <see cref="SideNav.IsCollapsed" /> is the collapsed state of the
    /// sidebar, or <see langword="null" /> when the view has none; the sidebar then keeps its configured width.
    /// </summary>
    SideNav? SidebarNav { get; }

    /// <summary>
    /// The control shown at the right end of the brand header of the sidebar, such as the button that collapses the
    /// navigation. <see langword="null" /> when the navigation view has no such control.
    /// </summary>
    Control? SidebarHeaderAction { get; }
}

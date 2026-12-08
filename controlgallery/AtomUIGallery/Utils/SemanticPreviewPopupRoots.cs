using AtomUI.Desktop.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaPopup = Avalonia.Controls.Primitives.Popup;

namespace AtomUIGallery.Utils;

/// <summary>
/// Registers the open popups of semantic previews whose owners show popup parts as additional preview roots.
/// </summary>
/// <remarks>
/// <para>
/// The popups of these previews are rendered outside the owner's visual root. The plain Menu creates its submenu
/// popup in the menu item template; SideNav and TopNav open their flyouts through the FlyoutHost of a
/// runtime-generated item container. TemplateExtensions.GetTemplateDescendants only walks down template descendants
/// whose TemplatedParent is the owner and stops at runtime-generated containers, so the highlight session cannot
/// discover those popups by itself. Following the AdditionalRoots pattern also used by DropdownButton and InfoFlyout,
/// the Child of each open popup is registered with the preview explicitly.
/// </para>
/// <para>
/// Keeping the popup open is the job of the public pin property of each control (the previews declare
/// IsPopupPinnedOpen="True" in AXAML). This class only registers the popup root with the preview once the popup is
/// open, and registers it again after the popup closes for lifetime reasons, such as the preview scrolling out of
/// the viewport.
/// </para>
/// </remarks>
internal sealed class SemanticPreviewPopupRoots
{
    private readonly List<AvaloniaPopup> _trackedPopups = [];
    private readonly List<SemanticPartPreview> _previews = [];

    /// <summary>
    /// Starts registering the popup roots of a preview; call it from the Loaded event of the preview.
    /// </summary>
    public void Attach(object? sender)
    {
        if (sender is not SemanticPartPreview preview)
        {
            return;
        }

        if (!_previews.Contains(preview))
        {
            _previews.Add(preview);
        }
        // The controls open the pinned popup asynchronously after the containers are created, later than this
        // callback, and in overlay mode the popup content hangs in the overlay layer, so it cannot be inferred
        // reliably from the owner subtree. The additional root is registered on layout passes once the popup is
        // really open. The callback only registers idempotently and never writes control state, so it cannot loop
        // with opening and closing.
        preview.LayoutUpdated += HandlePreviewLayoutUpdated;
        RegisterPopupRoots();
    }

    /// <summary>
    /// Stops registering the popup roots of a preview; call it from the Unloaded event of the preview.
    /// </summary>
    public void Detach(object? sender)
    {
        if (sender is not SemanticPartPreview preview)
        {
            return;
        }

        preview.LayoutUpdated -= HandlePreviewLayoutUpdated;
        preview.AdditionalRoots.Clear();
        _previews.Remove(preview);
        if (_previews.Count > 0)
        {
            return;
        }

        foreach (var popup in _trackedPopups)
        {
            popup.Opened -= HandlePopupOpened;
            popup.Closed -= HandlePopupClosed;
        }

        _trackedPopups.Clear();
    }

    private void HandlePreviewLayoutUpdated(object? sender, EventArgs args)
    {
        RegisterPopupRoots();
    }

    private void HandlePopupOpened(object? sender, EventArgs args)
    {
        RegisterPopupRoots();
    }

    // When the preview scrolls out of the viewport the popup closes for placement-target lifetime reasons;
    // the popup root is registered again when it scrolls back.
    private void HandlePopupClosed(object? sender, EventArgs args)
    {
        Dispatcher.UIThread.Post(RegisterPopupRoots, DispatcherPriority.Loaded);
    }

    private void RegisterPopupRoots()
    {
        foreach (var preview in _previews)
        {
            if (preview.PreviewContent is not { } content)
            {
                continue;
            }

            // No rescan is needed while a registered popup is still open; this early return keeps the LayoutUpdated
            // handler light.
            if (preview.AdditionalRoots.Count > 0 &&
                _trackedPopups.Any(static popup => popup.IsOpen))
            {
                continue;
            }

            foreach (var popup in EnumeratePreviewPopups(content))
            {
                if (popup.IsOpen && popup.Child is { } child)
                {
                    TrackPopup(popup);
                    if (!preview.AdditionalRoots.Contains(child))
                    {
                        preview.AdditionalRoots.Add(child);
                    }
                }
            }
        }
    }

    // The template popups of the preview content, and the popups of the flyouts that the FlyoutHosts of its item
    // containers have created. A FlyoutHost has no flyout before its first opening.
    private static IEnumerable<AvaloniaPopup> EnumeratePreviewPopups(Avalonia.Visual content)
    {
        foreach (var descendant in content.GetVisualDescendants())
        {
            if (descendant is AvaloniaPopup popup)
            {
                yield return popup;
            }
            else if (descendant is FlyoutHost { Flyout: { } flyout })
            {
                yield return flyout.Popup;
            }
        }
    }

    private void TrackPopup(AvaloniaPopup popup)
    {
        if (_trackedPopups.Contains(popup))
        {
            return;
        }

        popup.Opened += HandlePopupOpened;
        popup.Closed += HandlePopupClosed;
        _trackedPopups.Add(popup);
    }
}

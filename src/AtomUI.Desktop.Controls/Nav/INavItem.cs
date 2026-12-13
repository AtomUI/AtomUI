using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The realized projection of a navigation node. A header is both the activation target and the focus anchor.
/// The container owns its flyout for the lifetime of that anchor.
/// </summary>
internal interface INavItem
{
    Control? Navigation { get; }
    INavNode? Node { get; }
    Control? HeaderPart { get; }
    bool HasChildren { get; }
    bool IsSelected { get; }
    bool IsEffectivelyEnabled { get; }
    bool IsKeyboardActive { get; set; }
    bool IsPointerHold { get; set; }
    void ApplySelection(bool isSelected, bool isInSelectedPath);

    bool CanOpenFlyout { get; }
    NavItemFlyout? ItemFlyout { get; }
    NavItemFlyout? EnsureFlyout();
    void ReleaseFlyout();
}

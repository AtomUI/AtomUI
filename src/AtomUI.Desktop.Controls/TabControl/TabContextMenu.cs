using Avalonia;
using Avalonia.Metadata;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Declares the header menu of one tab control or tab strip. Entries are mounted in an AtomUI context menu
/// only while it is in use, so a menu item instance must belong to a single declaration.
/// </summary>
public sealed class TabContextMenu
{
    /// <summary>
    /// Menu items, groups, separators and <see cref="TabDefaultMenuItems" /> markers in display order.
    /// Changes take effect on the next request. An empty list suppresses the menu.
    /// </summary>
    [Content]
    public IList<object> Items { get; } = new List<object>();
}

/// <summary>
/// Expands to the standard tab actions at this position in the top level of a <see cref="TabContextMenu" />.
/// </summary>
public sealed class TabDefaultMenuItems
{
}

/// <summary>
/// A built-in tab operation in a <see cref="TabContextMenu" />. The menu supplies the command and a localized
/// header for the action. Set the inherited header and icon to customize its appearance.
/// </summary>
public sealed class TabMenuItem : MenuItem
{
    /// <summary>
    /// Identifies the <see cref="Action" /> property.
    /// </summary>
    public static readonly StyledProperty<TabMenuAction> ActionProperty =
        AvaloniaProperty.Register<TabMenuItem, TabMenuAction>(nameof(Action));

    /// <summary>
    /// The operation to perform on the tab that requested the menu. Defaults to <see cref="TabMenuAction.Close" />.
    /// </summary>
    public TabMenuAction Action
    {
        get => GetValue(ActionProperty);
        set => SetValue(ActionProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(MenuItem);
}

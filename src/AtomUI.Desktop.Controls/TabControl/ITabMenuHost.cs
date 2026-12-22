using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal interface ITabMenuHost
{
    TabContextMenu? TabContextMenu { get; }
    bool IsSelectOnRightClick { get; }
    TabMenuSession? ActiveTabMenu { get; set; }

    void NotifyTabContextMenuOpening(TabContextMenuOpeningEventArgs args);
    bool TryCloseTab(Control container);
}

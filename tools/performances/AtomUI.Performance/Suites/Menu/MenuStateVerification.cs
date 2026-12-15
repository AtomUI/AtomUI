using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia.Controls.Presenters;

namespace AtomUI.Performance;

using AtomContextMenu = AtomUI.Desktop.Controls.ContextMenu;
using AtomPopup = AtomUI.Desktop.Controls.Popup;
using AtomTextBlock = AtomUI.Desktop.Controls.TextBlock;

internal static partial class Program
{
    private static bool RunMenuStateVerification()
    {
        var failures = new List<string>();
        VerifyMenuItemClosedLeafIsLightweight(failures);
        VerifyMenuItemToggleLifecycle(failures);
        VerifyMenuItemIconAndGestureLifecycle(failures);
        VerifyMenuItemSubmenuPopupLifecycle(failures);
        VerifyTopLevelMenuItemHoverTransitions(failures);
        VerifyContextMenuLifecycle(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Menu state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Menu state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyMenuItemClosedLeafIsLightweight(ICollection<string> failures)
    {
        var item = CreateMenuLeaf();
        using var _ = RealizeControl(item);

        Expect(FindVisualByName<Panel>(item, "ToggleItemsLayout") is { IsVisible: false },
            "A plain entry must not reserve a toggle column.", failures);
        Expect(FindVisualByName<IconPresenter>(item, "ItemIconPresenter") is { IsVisible: false },
            "An entry without an icon must collapse its icon slot.", failures);
        Expect(FindVisualByName<AtomTextBlock>(item, "InputGestureText") is { IsVisible: false },
            "An entry without a gesture must collapse its shortcut slot.", failures);
        var popup = FindVisualByName<AtomPopup>(item, "PART_Popup");
        Expect(popup?.IsOpen == false && popup.Child?.IsAttachedToVisualTree() != true,
            "A leaf must not allocate a popup host.", failures);
    }

    private static void VerifyTopLevelMenuItemHoverTransitions(ICollection<string> failures)
    {
        var menu = CreateBasicMenu();
        menu.IsMotionEnabled = true;
        using var _ = RealizeControl(menu);

        var topLevelItem = menu.GetSelfAndVisualDescendants()
                               .OfType<Desktop.Controls.MenuItem>()
                               .FirstOrDefault(item => item.IsTopLevel);
        var colorTransitions = topLevelItem?.Transitions?.OfType<SolidColorBrushTransition>().ToList();
        Expect(colorTransitions?.Any(transition => transition.Property?.Name == "Background") == true,
            "Top-level MenuItem should animate Background for hover/open state.",
            failures);
        Expect(colorTransitions?.Any(transition => transition.Property?.Name == "Foreground") == true,
            "Top-level MenuItem should animate Foreground for hover/open state.",
            failures);
    }

    private static void VerifyMenuItemToggleLifecycle(ICollection<string> failures)
    {
        var item = CreateMenuLeaf(toggleType: MenuItemToggleType.CheckBox);
        using var realized = RealizeControl(item);

        var column = FindVisualByName<Panel>(item, "ToggleItemsLayout");
        var checkBox = FindVisualByName<CheckBox>(item, "PART_ToggleCheckbox");
        var radio = FindVisualByName<RadioButton>(item, "PART_ToggleRadio");
        Expect(column?.IsVisible == true && checkBox?.IsVisible == true && radio?.IsVisible == false,
            "CheckBox must show just the check mark.", failures);

        item.ToggleType = MenuItemToggleType.Radio;
        RefreshLayout(realized.Window);
        Expect(column?.IsVisible == true && checkBox?.IsVisible == false && radio?.IsVisible == true,
            "Switching to Radio must replace the visible mark.", failures);

        item.ToggleType = MenuItemToggleType.None;
        RefreshLayout(realized.Window);
        Expect(column?.IsVisible == false && checkBox?.IsVisible == false && radio?.IsVisible == false,
            "None must hide both marks and collapse the column.", failures);
    }

    private static void VerifyMenuItemIconAndGestureLifecycle(ICollection<string> failures)
    {
        var item = CreateMenuLeaf();
        using var realized = RealizeControl(item);

        item.Icon = new CopyOutlined();
        RefreshLayout(realized.Window);
        var iconPresenter = FindVisualByName<IconPresenter>(item, "ItemIconPresenter");
        Expect(iconPresenter is { IsVisible: true, Icon: not null },
            "Assigning an icon must show its presenter.", failures);
        item.Icon = null;
        RefreshLayout(realized.Window);
        Expect(iconPresenter is { IsVisible: false, Icon: null },
            "Clearing the icon must release it and collapse the slot.", failures);

        item.InputGesture = KeyGesture.Parse("Ctrl+C");
        RefreshLayout(realized.Window);
        var gestureText = FindVisualByName<AtomTextBlock>(item, "InputGestureText");
        Expect(gestureText is { IsVisible: true, Text.Length: > 0 },
            "The shortcut must show its platform text.", failures);
        item.InputGesture = null;
        RefreshLayout(realized.Window);
        Expect(gestureText?.IsVisible == false && string.IsNullOrEmpty(gestureText.Text),
            "Clearing the shortcut must clear the text and collapse the slot.", failures);
    }

    private static void VerifyMenuItemSubmenuPopupLifecycle(ICollection<string> failures)
    {
        var item = CreateSubMenuItem();
        var menu = new Desktop.Controls.Menu { IsMotionEnabled = false };
        menu.Items.Add(item);
        using var realized = RealizeMenuHost(menu);
        var popup = FindVisualByName<AtomPopup>(item, "PART_Popup");
        Expect(popup?.IsOpen == false && popup.Child?.IsAttachedToVisualTree() != true, "A closed branch must not own a popup host.", failures);

        menu.Open();
        item.Open();
        RefreshLayout(realized.Window);
        var firstChild = popup?.Child;
        Expect(popup?.IsOpen == true && firstChild?.IsAttachedToVisualTree() == true &&
               FindVisualByName<ItemsPresenter>(firstChild, "PART_ItemsPresenter") != null &&
               item.ContainerFromIndex(0) is Desktop.Controls.MenuItem,
            "The first open must realize the popup and its items.", failures);

        menu.Close();
        RefreshLayout(realized.Window);
        Expect(!item.IsSubMenuOpen && popup?.IsOpen == false && popup.Child?.IsAttachedToVisualTree() != true,
            "Closing a branch must release the physical host.", failures);
        menu.Open();
        item.Open();
        RefreshLayout(realized.Window);
        Expect(popup?.IsOpen == true && ReferenceEquals(firstChild, popup.Child),
            "Reopening the same template must reuse its content.", failures);
        menu.Close();
    }

    private static void VerifyContextMenuLifecycle(ICollection<string> failures)
    {
        var host = CreateContextMenuHost();
        using var realized = RealizeMenuHost(host);
        var menu = (AtomContextMenu)host.ContextMenu!;
        menu.IsMotionEnabled = false;
        var closed = 0;
        menu.Closed += (_, _) => closed++;
        for (var i = 1; i <= 2; i++)
        {
            menu.Open(host);
            RefreshLayout(realized.Window);
            Expect(menu.IsOpen && menu.IsAttachedToVisualTree(), "Context menu did not open.", failures);
            menu.Close();
            RefreshLayout(realized.Window);
            Expect(!menu.IsOpen && !menu.IsAttachedToVisualTree() && closed == i,
                "Each close must detach the context menu and publish exactly one Closed event.", failures);
        }
    }

    private static RealizedScenario RealizeMenuHost(Control content)
    {
        // The popup scenarios require the visual layer manager from the AtomUI window template.
        var window = new Desktop.Controls.Window { Width = 900, Height = 640, Content = content, ShowInTaskbar = false };
        window.Show();
        RefreshLayout(window);
        return new RealizedScenario(window, [content]);
    }
}

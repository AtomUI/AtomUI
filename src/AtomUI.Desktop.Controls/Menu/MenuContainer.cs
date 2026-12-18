using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

// The five hosts share one mapping. Recycling keys must separate different container types.
internal static class MenuContainer
{
    internal static object? RecycleKey(object? item) => item switch
    {
        MenuItem or MenuSeparator or MenuItemGroup => null,
        MenuSeparatorData => typeof(MenuSeparator),
        MenuItemGroupData => typeof(MenuItemGroup),
        _ => typeof(MenuItem)
    };

    internal static Control Create(object? item) => item switch
    {
        MenuSeparatorData => new MenuSeparator(),
        MenuItemGroupData => new MenuItemGroup(),
        _ => new MenuItem()
    };

    // The base presenter binds an ITreeDataTemplate against Header during preparation. Keep the
    // data object for a template, and supply a plain caption only on the template-free path.
    internal static void PrepareData(ItemsControl owner, Control container, object? item)
    {
        if (item is not IMenuItemData data || item is Visual)
        {
            return;
        }

        if (container is MenuItemGroup group)
        {
            group.SetCurrentValue(MenuItemGroup.HeaderProperty, data.Header);
            group.SetCurrentValue(ItemsControl.ItemsSourceProperty, data.Children);
            return;
        }

        if (container is not MenuItem entry)
        {
            return;
        }

        var template = entry.HeaderTemplate ?? owner.ItemTemplate;
        if (template is null && owner.DisplayMemberBinding is null && !entry.IsSet(MenuItem.HeaderProperty))
        {
            entry.SetCurrentValue(MenuItem.HeaderProperty, data.Header);
        }
        if (template is not ITreeDataTemplate && !entry.IsSet(ItemsControl.ItemsSourceProperty))
        {
            entry.SetCurrentValue(ItemsControl.ItemsSourceProperty, data.Children);
        }
        if (data.Icon is { } icon && !entry.IsSet(MenuItem.IconProperty))
        {
            entry.SetCurrentValue(MenuItem.IconProperty, icon);
        }
        if (!data.IsEnabled && !entry.IsSet(InputElement.IsEnabledProperty))
        {
            entry.SetCurrentValue(InputElement.IsEnabledProperty, false);
        }
        if (data.InputGesture is { } gesture && !entry.IsSet(MenuItem.InputGestureProperty))
        {
            entry.SetCurrentValue(MenuItem.InputGestureProperty, gesture);
        }
        if (data.IsDanger && !entry.IsSet(MenuItem.IsDangerProperty))
        {
            entry.SetCurrentValue(MenuItem.IsDangerProperty, true);
        }
        entry.ItemKey ??= data.ItemKey;
    }

    internal static void Attach(ItemsControl owner, Control container, object? item, MenuSemanticLevel level)
    {
        // ItemsControl copies ItemContainerTheme to generated ItemsControls. A bar's theme is
        // specific to its first level and would give the popup rows the horizontal template.
        if (owner is Menu && container is ItemsControl children && !ReferenceEquals(container, item) &&
            owner.ItemContainerTheme is { } theme && ReferenceEquals(children.ItemContainerTheme, theme))
        {
            children.ClearValue(ItemsControl.ItemContainerThemeProperty);
        }

        switch (container)
        {
            case MenuItem entry:
                entry.SemanticLevel = level;
                while (owner is MenuItemGroup && owner.Parent is ItemsControl parent)
                {
                    owner = parent;
                }
                entry.AttachOwner(owner);
                break;
            case MenuItemGroup group:
                group.SemanticLevel = level;
                break;
            case MenuSeparator separator when !separator.IsSet(MenuSeparator.OrientationProperty):
                separator.SetCurrentValue(MenuSeparator.OrientationProperty,
                    owner is Menu ? Orientation.Vertical : Orientation.Horizontal);
                break;
        }
    }

    internal static void Clear(Control container)
    {
        switch (container)
        {
            case MenuItem entry:
                entry.CloseForLifecycle();
                entry.ReleaseOwner();
                entry.SemanticLevel = MenuSemanticLevel.None;
                entry.ItemKey = null;
                entry.ClearValue(MenuItem.IconProperty);
                entry.ClearValue(MenuItem.InputGestureProperty);
                entry.ClearValue(MenuItem.IsDangerProperty);
                entry.ClearValue(InputElement.IsEnabledProperty);
                entry.ClearValue(ItemsControl.ItemsSourceProperty);
                break;
            case MenuItemGroup group:
                group.SemanticLevel = MenuSemanticLevel.None;
                group.ClearValue(MenuItemGroup.HeaderProperty);
                group.ClearValue(ItemsControl.ItemsSourceProperty);
                break;
        }
    }

    internal static void ClearGroupSelection(ItemsControl owner)
    {
        foreach (var container in owner.GetRealizedContainers())
        {
            if (container is MenuItemGroup group)
            {
                ClearGroupSelection(group);
            }
        }
        if (owner is MenuItemGroup selected && selected.SelectedIndex >= 0)
        {
            selected.SetCurrentValue(MenuItemGroup.SelectedIndexProperty, -1);
        }
    }

    internal static void CloseBranches(ItemsControl owner)
    {
        for (var i = 0; i < owner.ItemCount; i++)
        {
            switch (owner.ContainerFromIndex(i))
            {
                case MenuItem { IsSubMenuOpen: true } item:
                    CloseBranches(item);
                    item.Close();
                    break;
                case MenuItemGroup group:
                    CloseBranches(group);
                    group.SetCurrentValue(MenuItemGroup.SelectedIndexProperty, -1);
                    break;
            }
        }
    }

    internal static void CloseForLifecycle(ItemsControl owner)
    {
        for (var i = 0; i < owner.ItemCount; i++)
        {
            switch (owner.ContainerFromIndex(i))
            {
                case MenuItem item:
                    item.CloseForLifecycle();
                    break;
                case MenuItemGroup group:
                    CloseForLifecycle(group);
                    group.SetCurrentValue(MenuItemGroup.SelectedIndexProperty, -1);
                    break;
            }
        }
    }
}

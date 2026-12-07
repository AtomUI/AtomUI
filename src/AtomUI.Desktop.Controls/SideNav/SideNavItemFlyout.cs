using System.Reactive.Disposables;
using AtomUI.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaMenuItem = Avalonia.Controls.MenuItem;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The flyout of a top-level <see cref="SideNavItem" /> of a collapsed <see cref="SideNav" />: a
/// <see cref="NavFlyout" /> with the entries of the node, opened and closed by the <see cref="FlyoutHost" /> in the
/// item template. An instance exists only from the first opening of the flyout until the item releases it, when the
/// navigation expands, the item leaves the visual tree, its container is cleared or the node loses its entries.
/// </summary>
/// <remarks>
/// <para>
/// The host owns the popup, the hover trigger and its delays. This object only supplies the flyout, reports leaf
/// choices to the activation transaction of the navigation, and gives the keyboard focus back to the navigation after
/// a flyout that the keyboard opened closes.
/// </para>
/// <para>
/// The static members coordinate the flyouts of all rail items: <see cref="ReleaseAll" /> before the navigation
/// expands, so that the flyout items give the node icons back before the inline items show them again, and
/// <see cref="ReconcilePinned" /> for <c>SideNav.IsPopupPinnedOpen</c>.
/// </para>
/// </remarks>
internal sealed class SideNavItemFlyout
{
    private readonly SideNavItem _item;
    private readonly FlyoutHost _host;
    private readonly NavFlyout _flyout;
    private readonly CompositeDisposable _bindings = new();
    private bool _returnsFocus;

    public SideNavItemFlyout(SideNavItem item, FlyoutHost host)
    {
        var nav = item.OwnerNav!;
        _item   = item;
        _host   = host;
        _flyout = new NavFlyout
        {
            OwnerNode = item.Node,
            // The selection state is the single instance of the navigation, given before the first opening.
            Selection = nav.SelectionState
        };
        _bindings.Add(BindUtils.RelayBind(nav, SideNav.IsDarkStyleProperty, _flyout, NavFlyout.IsDarkStyleProperty));
        _flyout.ItemInvoked += HandleItemInvoked;
        _flyout.Closed      += HandleClosed;
        _host.Flyout        =  _flyout;
    }

    public bool IsOpen => _flyout.IsOpen;

    public bool IsPinned => _host.IsPopupPinnedOpen;

    /// <summary>
    /// Returns whether <paramref name="item" /> can open a flyout: it is a top-level item with child items of a
    /// collapsed navigation, and its template has a <see cref="FlyoutHost" />.
    /// </summary>
    public static bool CanOpen(SideNavItem item)
    {
        return item is { IsNavCollapsed: true, IsTopLevel: true, HasChildren: true, OwnerNav: not null, Node: not null } &&
               item.FlyoutHostPart is not null;
    }

    /// <summary>
    /// Opens the flyout at once, unless it is open, and moves the keyboard focus to its first enabled item when
    /// <paramref name="focusMenu" /> is set. A flyout opened for the keyboard gives the focus back to the navigation
    /// when it closes.
    /// </summary>
    public void Open(bool focusMenu)
    {
        if (!_flyout.IsOpen)
        {
            _host.ShowFlyout(immediately: true);
        }

        if (focusMenu && _flyout.IsOpen)
        {
            _returnsFocus = true;
            if (!FocusFirstItem())
            {
                // The items are realized by the layout pass of the popup.
                Dispatcher.UIThread.Post(FocusFirstItemAfterLayout, DispatcherPriority.Loaded);
            }
        }
    }

    public void Close()
    {
        if (_flyout.IsOpen)
        {
            _host.HideFlyout(immediately: true);
        }
    }

    public void SetPinned(bool isPinned)
    {
        if (_host.IsPopupPinnedOpen == isPinned)
        {
            return;
        }

        _host.IsPopupPinnedOpen = isPinned;
        if (!isPinned)
        {
            Close();
        }
    }

    /// <summary>
    /// Closes the flyout for good and drops every reference between it and the item, the node and the navigation.
    /// </summary>
    public void Release()
    {
        _flyout.ItemInvoked -= HandleItemInvoked;
        _host.IsPopupPinnedOpen = false;
        if (ReferenceEquals(_host.Flyout, _flyout))
        {
            // Unregistering the flyout closes it without a close motion, so its items release the node icons now.
            _host.ClearValue(FlyoutHost.FlyoutProperty);
        }

        _flyout.Closed -= HandleClosed;
        _bindings.Dispose();
        _flyout.OwnerNode = null;
        _flyout.Selection = null;
    }

    /// <summary>
    /// Releases the flyouts of every rail item.
    /// </summary>
    public static void ReleaseAll(SideNav nav)
    {
        foreach (var item in EnumerateRailItems(nav))
        {
            item.ReleaseFlyout();
        }
    }

    /// <summary>
    /// Closes the open flyout of a rail item, if any, and returns its item.
    /// </summary>
    public static SideNavItem? CloseOpen(SideNav nav)
    {
        foreach (var item in EnumerateRailItems(nav))
        {
            if (item.ItemFlyout is { IsOpen: true } itemFlyout)
            {
                itemFlyout.Close();
                return item;
            }
        }

        return null;
    }

    /// <summary>
    /// Applies <c>SideNav.IsPopupPinnedOpen</c>: while it and <c>SideNav.IsCollapsed</c> are set and the navigation
    /// is in a visual tree, exactly one rail item pins its flyout open. A pinned or open flyout keeps the pin, as the
    /// pinned popup of the earlier navigation menu did; otherwise the first enabled rail item with child items takes
    /// it. Every other rail item is unpinned.
    /// </summary>
    public static void ReconcilePinned(SideNav nav)
    {
        var items = EnumerateRailItems(nav).ToList();
        SideNavItem? target = null;
        if (nav is { IsPopupPinnedOpen: true, IsCollapsed: true } && nav.IsAttachedToVisualTree())
        {
            var candidates = items.Where(item => item.IsEffectivelyEnabled && CanOpen(item)).ToList();
            target = candidates.FirstOrDefault(item => item.ItemFlyout is { IsPinned: true }) ??
                     candidates.FirstOrDefault(item => item.ItemFlyout is { IsOpen: true }) ??
                     candidates.FirstOrDefault();
        }

        foreach (var item in items)
        {
            if (ReferenceEquals(item, target))
            {
                item.EnsureFlyout()?.SetPinned(true);
            }
            else
            {
                item.ItemFlyout?.SetPinned(false);
            }
        }
    }

    // The items of the rail: the realized top-level items, also those inside top-level groups.
    private static IEnumerable<SideNavItem> EnumerateRailItems(ItemsControl owner)
    {
        foreach (var container in owner.GetRealizedContainers())
        {
            switch (container)
            {
                case SideNavItem item:
                    yield return item;
                    break;
                case SideNavGroupItem group:
                    foreach (var groupedItem in EnumerateRailItems(group))
                    {
                        yield return groupedItem;
                    }
                    break;
            }
        }
    }

    // A leaf chosen in the flyout is activated like a leaf on the rail, then the flyout is closed: the menu family
    // does not close it for a leaf inside a group.
    private void HandleItemInvoked(object? sender, NavFlyoutItemInvokedEventArgs e)
    {
        if (_item.OwnerNav is not { } nav)
        {
            return;
        }

        nav.Activation.Commit(e.Node);
        // A handler may have released this flyout, for example by expanding the navigation.
        if (ReferenceEquals(_host.Flyout, _flyout))
        {
            Close();
        }
    }

    private void HandleClosed(object? sender, EventArgs e)
    {
        if (!_returnsFocus)
        {
            return;
        }

        _returnsFocus = false;
        if (_item.OwnerNav is { } nav && _item.Node is { } node && IsFocusLeftBehind(nav))
        {
            nav.KeyboardNavigator.ReturnFocus(node);
        }
    }

    // After the popup closed, the focus is either on an element that left the visual tree with it, or nowhere. A
    // focus that the user already moved to another element is left there.
    private static bool IsFocusLeftBehind(SideNav nav)
    {
        if (!nav.IsAttachedToVisualTree() || TopLevel.GetTopLevel(nav) is not { } topLevel)
        {
            return false;
        }

        return topLevel.FocusManager?.GetFocusedElement() switch
        {
            null => true,
            TopLevel => true,
            Visual visual => !visual.IsAttachedToVisualTree() ||
                             visual.FindAncestorOfType<NavFlyoutPresenter>(includeSelf: true) is not null,
            _ => false
        };
    }

    private void FocusFirstItemAfterLayout()
    {
        if (!_flyout.IsOpen || FocusFirstItem())
        {
            return;
        }

        _flyout.NavPresenter?.UpdateLayout();
        FocusFirstItem();
    }

    private bool FocusFirstItem()
    {
        return _flyout.NavPresenter is { } presenter && FocusFirstItem(presenter);
    }

    private static bool FocusFirstItem(ItemsControl owner)
    {
        for (var i = 0; i < owner.ItemCount; i++)
        {
            switch (owner.ContainerFromIndex(i))
            {
                case MenuItemGroup group when FocusFirstItem(group):
                    return true;
                case AvaloniaMenuItem { IsEffectivelyEnabled: true } menuItem:
                    return menuItem.Focus(NavigationMethod.Directional);
            }
        }

        return false;
    }
}

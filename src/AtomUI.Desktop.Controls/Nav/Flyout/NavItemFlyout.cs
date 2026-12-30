using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaMenuItem = Avalonia.Controls.MenuItem;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The flyout of one navigation item: a <see cref="NavFlyout" /> with the entries of the node of the item, opened and
/// closed by the <see cref="FlyoutHost" /> in the item template. The item creates an instance on the first opening of
/// the flyout and releases it when the flyout may no longer open, for example when the item leaves the visual tree,
/// its container is cleared or the node loses its entries.
/// </summary>
/// <remarks>
/// <para>
/// The host owns the popup, the hover trigger and its delays. This object only supplies the flyout, reports leaf
/// choices to the activation of the navigation, and gives the keyboard focus back to the navigation after a flyout
/// that the keyboard opened closes.
/// </para>
/// <para>
/// The static members coordinate the flyouts of the items of one navigation: <see cref="ReleaseAll" />,
/// <see cref="CloseOpen" /> and <see cref="ReconcilePinned" />.
/// </para>
/// </remarks>
internal sealed class NavItemFlyout
{
    private readonly FlyoutHost _host;
    private readonly NavFlyout _flyout;
    private readonly Control _navigation;
    private readonly Action<INavNode> _commit;
    private readonly Action _returnFocus;
    private readonly CompositeDisposable _bindings = new();
    private bool _returnsFocus;

    /// <summary>
    /// Creates the flyout of <paramref name="ownerNode" /> and registers it with <paramref name="host" />.
    /// </summary>
    /// <param name="host">
    /// The host in the item template that opens and closes the flyout.
    /// </param>
    /// <param name="ownerNode">
    /// The node whose entries the flyout shows.
    /// </param>
    /// <param name="navigation">
    /// The navigation control that owns the item. Its <paramref name="isDarkStyleProperty" /> is relayed to the
    /// flyout, and the focus is given back to it.
    /// </param>
    /// <param name="selection">
    /// The single selection state of the navigation, given before the first opening.
    /// </param>
    /// <param name="isDarkStyleProperty">
    /// The dark style property of <paramref name="navigation" />.
    /// </param>
    /// <param name="commit">
    /// Activates a leaf node chosen in the flyout, as the user would activate it in the navigation.
    /// </param>
    /// <param name="returnFocus">
    /// Gives the keyboard focus back to the navigation, with the item of the node keyboard active.
    /// </param>
    public NavItemFlyout(FlyoutHost host,
                         INavNode ownerNode,
                         Control navigation,
                         NavSelectionState selection,
                         AvaloniaProperty<bool> isDarkStyleProperty,
                         Action<INavNode> commit,
                         Action returnFocus)
    {
        _host        = host;
        _navigation  = navigation;
        _commit      = commit;
        _returnFocus = returnFocus;
        _flyout = new NavFlyout
        {
            OwnerNode = ownerNode,
            Selection = selection
        };
        // The flyout is created on demand outside the item template and released with the host.
        _bindings.Add(BindUtils.RelayBind(navigation, isDarkStyleProperty, _flyout, NavFlyout.IsDarkStyleProperty));
        _flyout.ItemInvoked += HandleItemInvoked;
        _flyout.Opened      += HandleOpened;
        _flyout.Closed      += HandleClosed;
        _host.Flyout        =  _flyout;
    }

    public bool IsOpen => _flyout.IsOpen;

    public bool IsPinned => _host.IsPopupPinnedOpen;

    /// <summary>
    /// The flyout, for the item to configure what its template does not, such as the least width of the popup.
    /// </summary>
    public NavFlyout Flyout => _flyout;

    /// <summary>
    /// Raised after the flyout opened or closed, also when the host opened it on hover or <see cref="Release" />
    /// closed it.
    /// </summary>
    public event EventHandler? IsOpenChanged;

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

        _flyout.Opened -= HandleOpened;
        _flyout.Closed -= HandleClosed;
        IsOpenChanged  =  null;
        _bindings.Dispose();
        _flyout.OwnerNode = null;
        _flyout.Selection = null;
        _flyout.ReleasePresenter();
    }

    /// <summary>
    /// Releases the flyouts of <paramref name="items" />.
    /// </summary>
    public static void ReleaseAll(IEnumerable<INavItem> items)
    {
        foreach (var item in items)
        {
            item.ReleaseFlyout();
        }
    }

    /// <summary>
    /// Closes the open flyout of one of <paramref name="items" />, if any, and returns its item.
    /// </summary>
    public static INavItem? CloseOpen(IEnumerable<INavItem> items)
    {
        foreach (var item in items)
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
    /// Applies the pinned-open state of a navigation to its items: while <paramref name="isPinned" /> is set exactly
    /// one item pins its flyout open. A pinned or open flyout keeps the pin, as the pinned popup of the earlier
    /// navigation menu did; otherwise the first enabled item that can open a flyout takes it. Every other item is
    /// unpinned.
    /// </summary>
    public static void ReconcilePinned(IEnumerable<INavItem> items, bool isPinned)
    {
        INavItem? target = null;
        if (isPinned)
        {
            // Keep a live pin ahead of a hover-open item, then prefer the first eligible anchor.
            foreach (var item in items)
            {
                if (!item.IsEffectivelyEnabled || !item.CanOpenFlyout)
                {
                    continue;
                }

                if (item.ItemFlyout is { IsPinned: true })
                {
                    target = item;
                    break;
                }

                if (target is null || (target.ItemFlyout?.IsOpen != true && item.ItemFlyout?.IsOpen == true))
                {
                    target = item;
                }
            }
        }

        foreach (var item in items)
        {
            if (!ReferenceEquals(item, target))
            {
                item.ItemFlyout?.SetPinned(false);
            }
        }

        target?.EnsureFlyout()?.SetPinned(true);
    }

    // A leaf chosen in the flyout is activated like a leaf of the navigation, then the flyout is closed: the menu
    // family does not close it for a leaf inside a group.
    private void HandleItemInvoked(object? sender, NavFlyoutItemInvokedEventArgs e)
    {
        _commit(e.Node);
        // A handler may have released this flyout.
        if (ReferenceEquals(_host.Flyout, _flyout))
        {
            Close();
        }
    }

    private void HandleOpened(object? sender, EventArgs e) => IsOpenChanged?.Invoke(this, EventArgs.Empty);

    private void HandleClosed(object? sender, EventArgs e)
    {
        IsOpenChanged?.Invoke(this, EventArgs.Empty);
        if (!_returnsFocus)
        {
            return;
        }

        _returnsFocus = false;
        if (IsFocusLeftBehind(_navigation))
        {
            _returnFocus();
        }
    }

    // After the popup closed, the focus is either on an element that left the visual tree with it, or nowhere. A
    // focus that the user already moved to another element is left there.
    private static bool IsFocusLeftBehind(Control navigation)
    {
        if (!navigation.IsAttachedToVisualTree() || navigation.GetOwningTopLevel() is not { } topLevel)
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
        if (!_returnsFocus || !_flyout.IsOpen || FocusFirstItem())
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

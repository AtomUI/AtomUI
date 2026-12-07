using System.Reactive.Disposables;
using System.Reactive.Linq;
using AtomUI.Data;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Container creation and binding shared by <see cref="TopNav" /> and <see cref="TopNavGroupItem" />, the two owners
/// of the entries of the row. A node becomes a <see cref="TopNavItem" />, a group a <see cref="TopNavGroupItem" />
/// that continues the row, and a divider a <see cref="TopNavDividerItem" />. The entries of a node get no container.
/// </summary>
internal static class TopNavEntryContainers
{
    private static readonly object NodeRecycleKey = new();
    private static readonly object GroupRecycleKey = new();
    private static readonly object DividerRecycleKey = new();

    internal static bool NeedsEntryContainer(ItemsControl owner, object? item, int index, out object? recycleKey)
    {
        var entry = NavEntryValidation.Validate(item, owner, index);
        recycleKey = entry switch
        {
            INavNode => NodeRecycleKey,
            NavGroup => GroupRecycleKey,
            NavDivider => DividerRecycleKey,
            _ => throw new InvalidOperationException($"Unsupported TopNav entry type {entry.GetType().Name}.")
        };
        return true;
    }

    internal static Control CreateEntryContainer(object? item, int index, object? recycleKey)
    {
        return item switch
        {
            INavNode when ReferenceEquals(recycleKey, NodeRecycleKey) => new TopNavItem(),
            NavGroup when ReferenceEquals(recycleKey, GroupRecycleKey) => new TopNavGroupItem(),
            NavDivider when ReferenceEquals(recycleKey, DividerRecycleKey) => new TopNavDividerItem(),
            _ => throw new InvalidOperationException(
                $"Cannot create a TopNav container for index {index} and type {item?.GetType().Name ?? "<null>"}.")
        };
    }

    internal static void PrepareEntryContainer(ItemsControl owner, Control container, object? item, int index)
    {
        var ownerNav = owner switch
        {
            TopNav nav => nav,
            TopNavGroupItem group => group.OwnerNav,
            _ => throw new InvalidOperationException($"Unsupported TopNav entry owner {owner.GetType().Name}.")
        };

        switch (container, item)
        {
            case (TopNavItem navItem, INavNode node):
                navItem.UpdateEntryContext(ownerNav);
                if (!navItem.Classes.Contains(TopNavSemanticParts.ItemClass))
                {
                    navItem.Classes.Add(TopNavSemanticParts.ItemClass);
                }

                PrepareNodeContainer(owner, ownerNav, navItem, node);
                break;

            case (TopNavGroupItem groupItem, NavGroup group):
                groupItem.UpdateEntryContext(ownerNav);
                groupItem.SetCurrentValue(ItemsControl.ItemsSourceProperty, group.Entries);
                break;

            case (TopNavDividerItem, NavDivider):
                break;

            default:
                throw new InvalidOperationException(
                    $"TopNav container {container.GetType().Name} is incompatible with entry {item?.GetType().Name ?? "<null>"} at index {index}.");
        }
    }

    internal static void ClearEntryContainer(Control container)
    {
        switch (container)
        {
            case TopNavItem navItem:
                navItem.OwnerNav?.ForgetItem(navItem);
                navItem.ClearEntryContext();
                break;

            case TopNavGroupItem groupItem:
                groupItem.UpdateEntryContext(null);
                groupItem.ClearValue(ItemsControl.ItemsSourceProperty);
                break;
        }
    }

    private static void PrepareNodeContainer(ItemsControl owner, TopNav? ownerNav, TopNavItem navItem, INavNode node)
    {
        var bindings = navItem.ResetEntryBindings();
        Control resourceHost = ownerNav is not null ? ownerNav : owner;
        navItem.SetCurrentValue(TopNavItem.HeaderProperty, node);
        NavEntryBinding.BindWhileAttached(resourceHost, scope =>
        {
            if (node is NavNode navNode)
            {
                scope.Add(navNode.AttachResourceHost(resourceHost));
            }

            BindValue(scope, nameof(INavNode.Icon), n => n.Icon, TopNavItem.IconProperty);
            BindValue(scope, nameof(INavNode.IsEnabled), n => n.IsEnabled, InputElement.IsEnabledProperty);
            BindValue(scope, nameof(INavNode.IsDanger), n => n.IsDanger, TopNavItem.IsDangerProperty);
            BindValue(scope, nameof(INavNode.Command), n => n.Command, TopNavItem.CommandProperty);
            BindValue(scope, nameof(INavNode.CommandParameter), n => n.CommandParameter,
                TopNavItem.CommandParameterProperty);
            // The node holds this subscription, so it ends with the attachment like the values above; otherwise an
            // entry tree that outlives the navigation would keep the detached navigation alive.
            if (!scope.IsDisposed)
            {
                scope.Add(navItem.Bind(TopNavItem.HeaderTemplateProperty,
                    NavEntryBinding.ObserveHeaderTemplate(node).CombineLatest(
                        ((Control?)ownerNav ?? owner).GetObservable(ItemsControl.ItemTemplateProperty),
                        (template, fallback) => template ?? fallback)));
            }
        }, bindings);
        if (bindings.IsDisposed)
        {
            return;
        }

        if (ownerNav is not null)
        {
            bindings.Add(BindUtils.RelayBind(ownerNav, TopNav.IsDarkStyleProperty, navItem, TopNavItem.IsDarkStyleProperty));
            bindings.Add(BindUtils.RelayBind(ownerNav, TopNav.IsMotionEnabledProperty, navItem,
                TopNavItem.IsMotionEnabledProperty));
            ownerNav.ApplySelectionMarks(navItem, node);
            ownerNav.KeyboardNavigator.ApplyActiveMark(navItem, node);
        }

        void BindValue<T>(CompositeDisposable scope, string propertyName, Func<INavNode, T> getter,
                          AvaloniaProperty<T> targetProperty)
        {
            if (!scope.IsDisposed)
            {
                scope.Add(BindUtils.RelayBind(node, propertyName, getter, navItem, targetProperty));
            }
        }
    }
}

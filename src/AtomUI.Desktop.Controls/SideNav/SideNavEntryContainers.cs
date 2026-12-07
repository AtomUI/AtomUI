using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using AtomUI.Data;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Container creation and binding shared by <see cref="SideNav" />, <see cref="SideNavItem" /> and
/// <see cref="SideNavGroupItem" />, the three owners of entries.
/// </summary>
internal static class SideNavEntryContainers
{
    private static readonly object NodeRecycleKey = new();
    private static readonly object GroupRecycleKey = new();
    private static readonly object DividerRecycleKey = new();

    // Marker classes that give a group container its semantic level for route hops. A top-level group and a group
    // inside a node never carry the same marker, so the routes of itemTitle/list and subMenu.itemTitle/subMenu.list
    // tell the two levels apart. Groups are not public owners, so no part constants are generated for them.
    private const string TopLevelGroupSemanticClass = "semantic-scope-group";
    private const string SubMenuGroupSemanticClass = "semantic-sub-menu-group";

    internal static bool NeedsEntryContainer(ItemsControl owner, object? item, int index, out object? recycleKey)
    {
        var entry = NavEntryValidation.Validate(item, owner, index);
        recycleKey = entry switch
        {
            INavNode => NodeRecycleKey,
            NavGroup => GroupRecycleKey,
            NavDivider => DividerRecycleKey,
            _ => throw new InvalidOperationException($"Unsupported SideNav entry type {entry.GetType().Name}.")
        };
        return true;
    }

    internal static Control CreateEntryContainer(object? item, int index, object? recycleKey)
    {
        return item switch
        {
            INavNode when ReferenceEquals(recycleKey, NodeRecycleKey) => new SideNavItem(),
            NavGroup when ReferenceEquals(recycleKey, GroupRecycleKey) => new SideNavGroupItem(),
            NavDivider when ReferenceEquals(recycleKey, DividerRecycleKey) => new SideNavDividerItem(),
            _ => throw new InvalidOperationException(
                $"Cannot create a SideNav container for index {index} and type {item?.GetType().Name ?? "<null>"}.")
        };
    }

    internal static void PrepareEntryContainer(ItemsControl owner, Control container, object? item, int index)
    {
        (SideNav? OwnerNav, SideNavItem? ParentItem, int Level, bool IsTopLevel) context = owner switch
        {
            SideNav nav => (nav, null, 0, true),
            SideNavItem parent => (parent.OwnerNav, parent, parent.Level + 1, false),
            SideNavGroupItem group => (group.OwnerNav, group.ParentItem, group.Level, group.IsTopLevel),
            _ => throw new InvalidOperationException($"Unsupported SideNav entry owner {owner.GetType().Name}.")
        };

        switch (container, item)
        {
            case (SideNavItem navItem, INavNode node):
                navItem.UpdateEntryContext(context.OwnerNav, context.ParentItem, context.Level, context.IsTopLevel);
                ApplySemanticLevelClass(navItem, SideNavSemanticParts.ItemClass, SideNavSemanticParts.SubMenuItemClass,
                    context.IsTopLevel);
                PrepareNodeContainer(owner, context.OwnerNav, navItem, node);
                break;

            case (SideNavGroupItem groupItem, NavGroup group):
                groupItem.UpdateEntryContext(context.OwnerNav, context.ParentItem, context.Level, context.IsTopLevel);
                ApplySemanticLevelClass(groupItem, TopLevelGroupSemanticClass, SubMenuGroupSemanticClass,
                    context.IsTopLevel);
                PrepareGroupContainer(owner, context.OwnerNav, groupItem, group);
                break;

            case (SideNavDividerItem, NavDivider):
                break;

            default:
                throw new InvalidOperationException(
                    $"SideNav container {container.GetType().Name} is incompatible with entry {item?.GetType().Name ?? "<null>"} at index {index}.");
        }
    }

    internal static void ClearEntryContainer(Control container)
    {
        switch (container)
        {
            case SideNavItem navItem:
                navItem.OwnerNav?.ForgetItem(navItem);
                navItem.ClearEntryContext();
                break;

            case SideNavGroupItem groupItem:
                groupItem.ClearEntryContext();
                break;
        }
    }

    private static void PrepareNodeContainer(ItemsControl owner, SideNav? ownerNav, SideNavItem navItem, INavNode node)
    {
        var bindings = navItem.ResetEntryBindings();
        Control resourceHost = ownerNav is not null ? ownerNav : owner;
        navItem.SetCurrentValue(HeaderedItemsControl.HeaderProperty, node);
        BindEntryLifetime(resourceHost, scope =>
        {
            if (node is NavNode navNode)
            {
                scope.Add(navNode.AttachResourceHost(resourceHost));
            }

            BindValue(scope, nameof(INavNode.Icon), n => n.Icon, SideNavItem.IconProperty);
            BindValue(scope, nameof(INavNode.IsEnabled), n => n.IsEnabled, InputElement.IsEnabledProperty);
            BindValue(scope, nameof(INavNode.IsDanger), n => n.IsDanger, SideNavItem.IsDangerProperty);
            BindValue(scope, nameof(INavNode.Command), n => n.Command, SideNavItem.CommandProperty);
            BindValue(scope, nameof(INavNode.CommandParameter), n => n.CommandParameter,
                SideNavItem.CommandParameterProperty);
            // Only a top-level item shows the collapsed tooltip.
            if (navItem.IsTopLevel)
            {
                BindValue(scope, nameof(INavNode.Header), n => n.Header, SideNavItem.NodeHeaderProperty);
                BindValue(scope, nameof(INavNode.Tooltip), n => n.Tooltip, SideNavItem.TooltipProperty);
                BindValue(scope, nameof(INavNode.IsTooltipEnabled), n => n.IsTooltipEnabled,
                    SideNavItem.IsTooltipEnabledProperty);
            }
        }, bindings);
        if (bindings.IsDisposed)
        {
            return;
        }

        bindings.Add(navItem.Bind(HeaderedItemsControl.HeaderTemplateProperty,
            ObserveHeaderTemplate(node).CombineLatest(owner.GetObservable(ItemsControl.ItemTemplateProperty),
                (template, fallback) => template ?? fallback)));

        if (ownerNav is not null)
        {
            bindings.Add(BindUtils.RelayBind(ownerNav, SideNav.IsDarkStyleProperty, navItem, SideNavItem.IsDarkStyleProperty));
            bindings.Add(BindUtils.RelayBind(ownerNav, SideNav.IsItemBackgroundEnabledProperty, navItem,
                SideNavItem.IsItemBackgroundEnabledProperty));
            bindings.Add(BindUtils.RelayBind(ownerNav, SideNav.IsMotionEnabledProperty, navItem, SideNavItem.IsMotionEnabledProperty));
            bindings.Add(BindUtils.RelayBind(ownerNav, SideNav.IsCollapsedProperty, navItem, SideNavItem.IsNavCollapsedProperty));
            if (navItem.IsTopLevel)
            {
                bindings.Add(BindUtils.RelayBind(ownerNav, SideNav.IsCollapsedTooltipEnabledProperty, navItem,
                    SideNavItem.IsCollapsedTooltipEnabledProperty));
            }

            navItem.ApplyExpanded(ownerNav.IsNodeExpanded(node), false);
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

    private static void PrepareGroupContainer(ItemsControl owner, SideNav? ownerNav, SideNavGroupItem groupItem,
                                              NavGroup group)
    {
        var bindings = groupItem.ResetEntryBindings();
        Control resourceHost = ownerNav is not null ? ownerNav : owner;
        BindEntryLifetime(resourceHost, scope =>
        {
            scope.Add(group.AttachResourceHost(resourceHost));
            if (!scope.IsDisposed)
            {
                scope.Add(BindUtils.RelayBind(group, NavGroup.HeaderProperty, groupItem, SideNavGroupItem.HeaderProperty));
            }

            if (!scope.IsDisposed)
            {
                scope.Add(BindUtils.RelayBind(group, NavGroup.HeaderTemplateProperty, groupItem,
                    SideNavGroupItem.HeaderTemplateProperty));
            }
        }, bindings);
        if (bindings.IsDisposed)
        {
            return;
        }

        groupItem.SetCurrentValue(ItemsControl.ItemsSourceProperty, group.Entries);
        bindings.Add(BindUtils.RelayBind(owner, ItemsControl.ItemTemplateProperty, groupItem, ItemsControl.ItemTemplateProperty));
        if (ownerNav is not null)
        {
            bindings.Add(BindUtils.RelayBind(ownerNav, SideNav.IsDarkStyleProperty, groupItem, SideNavGroupItem.IsDarkStyleProperty));
            bindings.Add(BindUtils.RelayBind(ownerNav, SideNav.IsCollapsedProperty, groupItem,
                SideNavGroupItem.IsNavCollapsedProperty));
        }
    }

    // A container keeps exactly one of the two level markers. A recycled container is prepared again by the same
    // owner, but the marker is still recomputed so that it always matches the level of the current entry.
    private static void ApplySemanticLevelClass(Control container, string topLevelClass, string subMenuClass,
                                                bool isTopLevel)
    {
        container.Classes.Remove(isTopLevel ? subMenuClass : topLevelClass);
        var keep = isTopLevel ? topLevelClass : subMenuClass;
        if (!container.Classes.Contains(keep))
        {
            container.Classes.Add(keep);
        }
    }

    private static IObservable<IDataTemplate?> ObserveHeaderTemplate(INavNode node)
    {
        return node switch
        {
            NavNode navNode => navNode.GetObservable(NavNode.HeaderTemplateProperty),
            INotifyPropertyChanged observableNode => Observable
                .FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                    handler => observableNode.PropertyChanged += handler,
                    handler => observableNode.PropertyChanged -= handler)
                .Where(change => string.IsNullOrEmpty(change.EventArgs.PropertyName) ||
                                 change.EventArgs.PropertyName == nameof(INavNode.HeaderTemplate))
                .Select(_ => node.HeaderTemplate)
                .StartWith(node.HeaderTemplate),
            _ => Observable.Return(node.HeaderTemplate)
        };
    }

    // Binds the entry while the resource host is attached to a visual tree, so that the resources of a node resolve
    // against the mounted navigation and the subscriptions do not outlive it.
    private static void BindEntryLifetime(Control host, Action<CompositeDisposable> bindEntry,
                                          CompositeDisposable disposables)
    {
        var attachment = new SerialDisposable();

        void BindCurrentEntry()
        {
            var scope = new CompositeDisposable();
            // Own the scope before publishing values: a callback can recycle the container.
            attachment.Disposable = scope;
            if (!scope.IsDisposed)
            {
                bindEntry(scope);
            }

            if (!host.IsAttachedToVisualTree())
            {
                scope.Dispose();
            }
        }

        void Attach(object? sender, VisualTreeAttachmentEventArgs e) => BindCurrentEntry();
        void Detach(object? sender, VisualTreeAttachmentEventArgs e) => attachment.Disposable = null;

        host.AttachedToVisualTree   += Attach;
        host.DetachedFromVisualTree += Detach;
        disposables.Add(Disposable.Create(() =>
        {
            host.AttachedToVisualTree   -= Attach;
            host.DetachedFromVisualTree -= Detach;
            attachment.Dispose();
        }));
        if (host.IsAttachedToVisualTree())
        {
            BindCurrentEntry();
        }
    }
}

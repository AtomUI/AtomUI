using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

// Semantic Part declarations of SideNav. The part names reuse the key paths of the upstream Menu in its inline form:
// root, item, itemIcon, itemContent, itemTitle and list at the top level; subMenu.item, subMenu.itemIcon,
// subMenu.itemContent, subMenu.itemTitle and subMenu.list below it. "subMenu" names the child entries that an
// expanded node shows in place, below its header, and the entries that a collapsed rail item shows in its flyout:
// NavFlyoutPresenter gives the flyout containers the sub-menu level markers, so the top-level parts never reach
// them. Every subMenu part is declared CrossVisualRoot because its targets are inline while the navigation is
// expanded and in the visual root of a runtime-created popup while it is collapsed.
// A nested inline item is a HeaderedItemsControl and a flyout item a MenuItem, so the contract of subMenu.item is
// their common public base, ItemsControl. subMenu.itemIcon and subMenu.itemContent pass the header scope, which the
// header of a nested inline item and the header of a flyout item both carry (.semantic-scope-header).
// SideNav is the only public owner. SideNavItem, SideNavGroupItem and SideNavDividerItem are internal containers that
// can neither hold a descriptor nor serve as a ContractType, so every part is declared on SideNav, and a
// container-level ContractType is the nearest public base class.
// When a container is prepared, SideNavEntryContainers adds a mutually exclusive level marker to each item and group
// container:
//   top-level container  .semantic-item          / .semantic-scope-group
//   nested container     .semantic-sub-menu-item / .semantic-sub-menu-group
// Every route therefore starts with >>: the anchor is a runtime-created container that /template/ cannot reach.
// CrossNestedOwners is set because the generator's route syntax requires it for such a route. The markers inside the
// item header and the group are static template classes.
// An item placed directly in the navigation, at the top level, also inside a top-level group: its whole container.
// One instance per top-level item, created at runtime.
// SideNavItemStyle applies to every top-level item container.
[SemanticPart(
    "item",
    SelectorClass = "semantic-item",
    SelectorRoute = ">> .semantic-item",
    ContractType = typeof(HeaderedItemsControl),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The icon in the header of a top-level item. One per top-level item, created at runtime; shown only when the item
// has an icon.
// SideNavItemIconStyle applies to the icon.
[SemanticPart(
    "itemIcon",
    SelectorClass = "semantic-item-icon",
    SelectorRoute = ">> .semantic-item /template/ .semantic-scope-header /template/ .semantic-item-icon",
    ContractType = typeof(IconPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The content area in the header of a top-level item. It shows the item title or custom header content. One per
// top-level item, created at runtime.
// SideNavItemContentStyle applies to it.
[SemanticPart(
    "itemContent",
    SelectorClass = "semantic-item-content",
    SelectorRoute = ">> .semantic-item /template/ .semantic-scope-header /template/ .semantic-item-content",
    ContractType = typeof(ContentPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The title of a group placed directly in the navigation, at the top level. One per top-level group, created at
// runtime.
// SideNavItemTitleStyle applies to every top-level group title.
[SemanticPart(
    "itemTitle",
    SelectorClass = "semantic-item-title",
    SelectorRoute = ">> .semantic-scope-group /template/ .semantic-item-title",
    ContractType = typeof(ContentPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The list of entries below the title of a top-level group. One per top-level group, created at runtime.
// SideNavListStyle applies to every top-level group list.
[SemanticPart(
    "list",
    SelectorClass = "semantic-list",
    SelectorRoute = ">> .semantic-scope-group /template/ .semantic-list",
    ContractType = typeof(ItemsPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// An item below the top level: shown below the header of an expanded node, or in the flyout of a collapsed rail item.
// Its whole container. One per nested item, created at runtime.
// SideNavSubMenuItemStyle applies to every nested item container.
[SemanticPart(
    "subMenu.item",
    SelectorClass = "semantic-sub-menu-item",
    SelectorRoute = ">> .semantic-sub-menu-item",
    ContractType = typeof(ItemsControl),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossVisualRoot = true,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The icon in the header of a nested item. One per nested item, created at runtime; shown only when the item has an
// icon.
// SideNavSubMenuItemIconStyle applies to the icon.
[SemanticPart(
    "subMenu.itemIcon",
    SelectorClass = "semantic-sub-menu-item-icon",
    SelectorRoute = ">> .semantic-sub-menu-item /template/ .semantic-scope-header /template/ .semantic-sub-menu-item-icon",
    ContractType = typeof(IconPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossVisualRoot = true,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The content area in the header of a nested item. It shows the item title or custom header content. One per nested
// item, created at runtime.
// SideNavSubMenuItemContentStyle applies to it.
[SemanticPart(
    "subMenu.itemContent",
    SelectorClass = "semantic-sub-menu-item-content",
    SelectorRoute = ">> .semantic-sub-menu-item /template/ .semantic-scope-header /template/ .semantic-sub-menu-item-content",
    ContractType = typeof(ContentPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossVisualRoot = true,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The title of a group among the child entries of a node, below the top level, inline or in a flyout. One per nested
// group, created at runtime.
// SideNavSubMenuItemTitleStyle applies to every nested group title.
[SemanticPart(
    "subMenu.itemTitle",
    SelectorClass = "semantic-sub-menu-item-title",
    SelectorRoute = ">> .semantic-sub-menu-group /template/ .semantic-sub-menu-item-title",
    ContractType = typeof(ContentPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossVisualRoot = true,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The list of entries below the title of a nested group, inline or in a flyout. One per nested group, created at
// runtime.
// SideNavSubMenuListStyle applies to every nested group list.
[SemanticPart(
    "subMenu.list",
    SelectorClass = "semantic-sub-menu-list",
    SelectorRoute = ">> .semantic-sub-menu-group /template/ .semantic-sub-menu-list",
    ContractType = typeof(ItemsPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossVisualRoot = true,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The frame of a popup of the collapsed navigation: the root box of the flyout that a top-level item opens, and the
// frame of each cascading submenu popup inside it. The flyout is created in code on its first opening and lives in
// the visual root of its popup, but its logical parent chain leads back through the FlyoutHost of the item, so the
// owner-scoped >> route reaches it. The first level is an ArrowDecoratedBox and the submenus are Borders, so the
// contract is Control. One per open popup, created at run time.
// SideNavPopupRootStyle applies to every popup frame.
[SemanticPart(
    "popup.root",
    SelectorClass = "semantic-popup-root",
    SelectorRoute = ">> .semantic-popup-root",
    ContractType = typeof(Control),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossVisualRoot = true,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
public partial class SideNav
{
}

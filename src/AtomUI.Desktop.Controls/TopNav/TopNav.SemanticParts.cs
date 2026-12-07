using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia.Controls;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

// Semantic Part declarations of TopNav. The part names reuse the key paths of the upstream Menu in its horizontal
// form: item, itemIcon and itemContent for the top-level items of the row; subMenu.item, subMenu.itemIcon,
// subMenu.itemContent, subMenu.itemTitle and subMenu.list for the contents of the flyouts; and popup.root.
// The row has no group titles or group lists: a group at the root continues the row in place, so the top-level
// itemTitle and list keys have no target and are not declared.
// TopNav is the only public owner. TopNavItem is an internal container that can neither hold a descriptor nor serve
// as a ContractType, so every part is declared on TopNav, and a container-level ContractType is the nearest public
// base class.
// When an item container is prepared, TopNavEntryContainers adds the .semantic-item marker to it, and
// NavFlyoutPresenter gives every flyout container the sub-menu level markers (.semantic-sub-menu-item,
// .semantic-sub-menu-group), so the top-level parts never reach the flyout. Every route therefore starts with >>: the
// anchor is a runtime-created container that /template/ cannot reach. CrossNestedOwners is set because the
// generator's route syntax requires it for such a route. The flyout parts are code-created and live in the visual
// root of a popup, but their logical parent chain leads back through the FlyoutHost of the item, so the
// owner-scoped >> route reaches them; they are declared CrossVisualRoot. The icon and the content of a flyout item
// sit in its header, which carries the .semantic-scope-header marker as the header of a SideNav item does.
// A top-level item of the row, also one contributed by a group at the root: its whole container. One instance per
// top-level item, created at runtime.
// TopNavItemStyle applies to every item container.
[SemanticPart(
    "item",
    SelectorClass = "semantic-item",
    SelectorRoute = ">> .semantic-item",
    ContractType = typeof(TemplatedControl),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The icon of a top-level item. One per top-level item, created at runtime; shown only when the item has an icon.
// TopNavItemIconStyle applies to the icon.
[SemanticPart(
    "itemIcon",
    SelectorClass = "semantic-item-icon",
    SelectorRoute = ">> .semantic-item /template/ .semantic-item-icon",
    ContractType = typeof(IconPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The content area of a top-level item. It shows the item title or custom header content. One per top-level item,
// created at runtime.
// TopNavItemContentStyle applies to it.
[SemanticPart(
    "itemContent",
    SelectorClass = "semantic-item-content",
    SelectorRoute = ">> .semantic-item /template/ .semantic-item-content",
    ContractType = typeof(ContentPresenter),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// An item of a flyout, at any depth, also one inside a group: its whole container. One per item of an open popup,
// created at runtime.
// TopNavSubMenuItemStyle applies to every flyout item container.
[SemanticPart(
    "subMenu.item",
    SelectorClass = "semantic-sub-menu-item",
    SelectorRoute = ">> .semantic-sub-menu-item",
    ContractType = typeof(MenuItem),
    Cardinality = SemanticPartCardinality.Multiple,
    CrossVisualRoot = true,
    CrossNestedOwners = true,
    RuntimeCreated = true,
    Since = "6.3.4")]
// The icon of a flyout item. One per flyout item, created at runtime; shown only when the item has an icon.
// TopNavSubMenuItemIconStyle applies to the icon.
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
// The content area of a flyout item. It shows the item title or custom header content. One per flyout item, created
// at runtime.
// TopNavSubMenuItemContentStyle applies to it.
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
// The title of a group among the entries of a flyout. One per group of an open popup, created at runtime.
// TopNavSubMenuItemTitleStyle applies to every group title.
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
// The list of entries below the title of a group in a flyout. One per group of an open popup, created at runtime.
// TopNavSubMenuListStyle applies to every group list.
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
// The frame of a popup of the navigation: the root box of the flyout that a top-level item opens below it, and the
// frame of each cascading submenu popup inside it. The flyout is created in code on its first opening and lives in
// the visual root of its popup, but its logical parent chain leads back through the FlyoutHost of the item, so the
// owner-scoped >> route reaches it. The first level is an ArrowDecoratedBox and the submenus are Borders, so the
// contract is Control. One per open popup, created at run time.
// TopNavPopupRootStyle applies to every popup frame.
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
public partial class TopNav
{
}

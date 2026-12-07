# NavMenu Regression Matrix

## Functional matrix

- [ ] Pointer press has no selection, command, or routed-event side effects; a same-item primary-button release commits once.
- [ ] Press-and-hold changes only the background to the exact selected background with the 300ms CSS-ease-equivalent transition while text color and logical selection remain unchanged; no hover/transparent/default background frame appears during the release handoff, and selection commits only on release.
- [ ] Override `Controls[NavMenu].MotionDurationSlow` and verify Base/Inline/Horizontal item header background transitions follow it.
- [ ] Pointer capture stays on the hand-cursor item header for the full hold gesture.
- [ ] Pointer capture loss cancels only when it belongs to the transaction pointer.
- [ ] Pointer-hold and keyboard-active have independent owners and project through separate hover/active visual channels without overwriting each other.
- [ ] Leaf activation order is selected state -> `SelectedItem` -> `NavMenuNodeSelected` -> command -> `NavMenuItemClick`.
- [ ] A synchronous `SelectedItem` redirect suppresses the superseded node's stale selected event and remaining invocation.
- [ ] A redirect from `NavMenuNodeSelected` suppresses the superseded node's command and `NavMenuItemClick`.
- [ ] Inline parent activation toggles the submenu; Default parent activation opens the popup; press alone does neither.
- [ ] Enter/Space leaf activation uses the same ordered commit as pointer release; Default parent Enter retains submenu-navigation behavior.

## Gallery ShowCase scripts

- [ ] NavMenu Gallery: press and hold a leaf -> routed content remains unchanged -> release on the same leaf -> content changes once.
- [ ] NavMenu Gallery: press a leaf -> drag outside -> release -> selection and routed content remain unchanged.
- [ ] NavMenu Gallery: navigate with arrow keys while a pointer transaction is active -> keyboard-active and pointer-hold visuals remain independently correct.

## Lifecycle matrix

- [ ] Replace the interaction handler by changing mode during a pointer transaction -> capture and pointer-hold state are released without activation.
- [ ] Remove or recycle the pressed container -> transaction target, capture-lost subscription, and pointer-hold state are released.
- [ ] Detach and reattach the menu -> no stale pointer or keyboard active state and no duplicate routed-event subscriptions.

## 2026-12-07: NavMenu suite moved to SideNav / TopNav

The matrices above were written for the legacy `NavMenu` and are kept as they were. The suite now measures `SideNav`
and `TopNav` (`--suite sidenav`, `--verify-sidenav-states`). The legacy numbers below are `NavMenu`, the new ones
`SideNav` / `TopNav`: where a scenario changed, the difference is not like-for-like.

Same machine (macOS arm64), Debug, headless, `--count 80`. The `NavMenu` column was measured once on this branch
before the migration; the new columns are two runs after it. Values are ms/item, KB/item and visuals per root.

| Legacy scenario (`NavMenu`) | New scenario | Legacy | New, run 1 | New, run 2 | Comparable |
| --- | --- | --- | --- | --- | --- |
| Inline.Leaf.NoIcon.Closed | SideNav.Leaf.NoIcon | 8.79 / 1193 / 48 | 8.69 / 1314 / 57 | 8.13 / 1314 / 57 | yes |
| Inline.Leaf.Icon.Closed | SideNav.Leaf.Icon | 7.45 / 1250 / 49 | 7.44 / 1367 / 58 | 7.55 / 1367 / 58 | yes |
| Inline.Submenu.Closed | SideNav.Parent.NotExpanded | 6.79 / 1729 / 62 | 6.32 / 1904 / 74 | 6.20 / 1903 / 74 | yes |
| Inline.Submenu.DefaultOpenPath | SideNav.Parent.DefaultExpandedPath | 18.48 / 4261 / 144 | 10.09 / 3296 / 130 | 10.13 / 3297 / 130 | no: the default selection no longer expands its branch |
| Vertical.Submenu.Closed | SideNav.Collapsed.Rail | 4.69 / 1858 / 62 | 4.11 / 1676 / 71 | 4.00 / 1676 / 71 | no: icon rail instead of a vertical popup menu |
| (none) | SideNav.Collapsed.PinnedFlyoutOpen | - | 16.02 / 4484 / 194.5 | 16.14 / 4484 / 194.5 | new: includes the first NavFlyout opening |
| Horizontal.TopLevel.Closed | TopNav.TopLevel.Closed | 5.19 / 1851 / 60 | 2.52 / 1149 / 53 | 2.39 / 1149 / 53 | no: different control |
| (none) | TopNav.PinnedFlyoutOpen | - | 12.67 / 3830 / 167.7 | 12.78 / 3829 / 167.7 | new: includes the first NavFlyout opening |
| WorkspaceNavigationShape | SideNav.WorkspaceNavigationShape | 14.63 / 5174 / 187 | 15.06 / 5751 / 223 | 14.85 / 5751 / 223 | yes |
| MenuShowCaseShape | SideNav.MenuShowCaseShape | 78.12 / 19895 / 631 | 43.93 / 15026 / 604 | 44.57 / 15025 / 604 | no: rail and TopNav replace the vertical and horizontal menus |

- An expanded `SideNav` costs about the same time as the inline `NavMenu`, but allocates about 10% more and creates more
  visuals: 3 more per item header in the leaf scenarios, and more `ContentPresenter`s (11 instead of 5 per root).
- The two pinned flyout scenarios wrap each navigation in a 40 px tall `VisualLayerManager` with a popup overlay layer,
  so that the overlay popups can open in the headless window and every anchor of the batch stays inside its client
  area; the popup content is counted in the visuals.

Rerun after the hosts changed (same machine and settings, one run). Every `SideNav` now sits in a host `Border` that
sets its width, as the Gallery shell does: 300 when expanded, the `InlineCollapsedWidth` token when collapsed; the
`SideNav` itself has no `Width`. The runs above measured the collapsed rail 300 wide, and the host adds one visual per
navigation.

| New scenario | ms/item / KB/item / visuals |
| --- | --- |
| SideNav.Leaf.NoIcon | 8.98 / 1320 / 58 |
| SideNav.Leaf.Icon | 7.53 / 1374 / 59 |
| SideNav.Parent.NotExpanded | 6.12 / 1903 / 75 |
| SideNav.Parent.DefaultExpandedPath | 10.14 / 3302 / 131 |
| SideNav.Collapsed.Rail | 4.06 / 1681 / 72 |
| SideNav.Collapsed.PinnedFlyoutOpen | 15.79 / 4490 / 195.5 |
| TopNav.TopLevel.Closed | 2.50 / 1149 / 53 |
| TopNav.PinnedFlyoutOpen | 12.79 / 3830 / 167.7 |
| SideNav.WorkspaceNavigationShape | 15.09 / 5765 / 226 |
| SideNav.MenuShowCaseShape | 43.54 / 15053 / 610 |

Apart from the added host visuals, the differences from the runs above are within their run-to-run spread; the
narrower rail did not change its cost measurably.

Native Gallery sidebar motion (`run_native_motion.py --scenario sidebar --processes 3 --warmup 5 --iterations 30
--sample-ms 450`, Debug apphost), macOS 27.2 arm64, `Avalonia.Native`, render scaling 2, refresh rate not declared;
intervals of about 8.3 ms show a 120 Hz output. The sample is the width of the Gallery shell's sidebar `Border`,
animated by a 200 ms `CubicEaseOut` `DoubleTransition`; the legacy `NavMenu` animated its own width on the presentation
clock, so there is no legacy number for this target on macOS.

| Action | Width updates: median / P95 / P99 / max (ms) | Rendered intervals: median / P95 / P99 / max (ms) | Layout passes per action | CPU per action (median) |
| --- | --- | --- | --- | --- |
| Collapse (90) | 8.33 / 9.65 / 11.82 / 17.67 | 8.28 / 11.10 / 13.02 / 22.04 | 26 | 113.6 ms |
| Expand (90) | 8.33 / 8.41 / 11.48 / 14.46 | 8.26 / 9.47 / 10.54 / 14.51 | 26 | 126.9 ms |

The Linux Wayland and X11 numbers of the 2026-10-28 investigation were measured on other hosts at 60 Hz and are not
comparable with these; the Linux Wayland run is still to be done.

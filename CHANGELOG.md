# Changelog

All notable changes to AtomUI are documented in this file.

`AtomUI` follows Semantic Versioning 2.0.0.

## 6.4.2

`2026-12-30`

📖 [Migration Guide](docs/releases/6.4.2-api-changes.md) · [中文迁移指南](docs/releases/6.4.2-api-changes.zh-CN.md)

- Breaking Changes
  - Five generated `ControlPackageGroup_*` types have new names. Rebuild applications and extensions together and republish trimmed and NativeAOT builds. [Generated registrations](docs/releases/6.4.2-api-changes.md#generated-groups)
  - Segmented items and the ComboBox input frame now handle left-button presses. Parent controls that monitor these presses should opt in to handled events. [Segmented](docs/releases/6.4.2-api-changes.md#segmented-press) · [ComboBox](docs/releases/6.4.2-api-changes.md#combo-box-press)
- Controls
  - Restore clicks, focus, keyboard shortcuts and clipboard access for controls in custom title bars. #588
  - Open ImagePreviewer on the host window's display using its working area and scale. On Wayland, keep non-modal previews associated with the visible host. #589
  - Keep single-line input text, the caret and selection vertically centered at different line heights and display scales. #590
- Theme
  - Use the optional `State` filter on Semantic Part styles for AutoComplete, Cascader, ComboBox, Select and TreeSelect popup items. DataGrid row styles can distinguish selected rows under the pointer from other selected rows.
  - Style the count badge surface and label separately, target in-progress Steps icons and match automatically sized OtpLineEdit cells. Set brushes for the CheckBox indeterminate mark and the RadioButton inner circle through their icon styles.
  - Agent Docs builds can export desktop token values and their Semantic Part mappings for Ant Design, PrimeNG and Shadcn.
- Gallery (separate release)
  - Keep brand color selections in sync, improve text contrast and show tooltips for truncated navigation labels.

## 6.4.1

`2026-12-27`

📖 [Migration Guide](docs/releases/6.4.1-api-changes.md) · [中文迁移指南](docs/releases/6.4.1-api-changes.zh-CN.md)

- Breaking Changes
  - Generated `ControlPackageGroup_*` type names changed. Rebuild applications and extensions that reference them and republish trimmed and NativeAOT apps. [Generated registrations](docs/releases/6.4.1-api-changes.md#generated-groups)
  - Custom control authors must use at most one `>>` per Semantic Part route. Rewrite longer routes and regenerate the styles to resolve `ATOMUIGEN027`. [Selector routes](docs/releases/6.4.1-api-changes.md#semantic-routes)
  - Check replacement templates and styles that relied on matching parts inside nested controls. [Tags, popups and form marks](docs/releases/6.4.1-api-changes.md#control-templates) · [DataGrid rows, cells and pagination](docs/releases/6.4.1-api-changes.md#grid-templates)
  - In custom Window templates, place the breakpoint indicator directly inside the query panel. [Window breakpoints](docs/releases/6.4.1-api-changes.md#window-breakpoints)
- Controls
  - Keep AutoComplete suggestions clear of the editor and title bar as the window resizes. #587
  - Fit overlay popups above or below their anchors. When space is tight, scroll the content so calendar rows keep their spacing and picker actions stay accessible. #587
  - Keep the scrollbar track at its themed thickness when auto-hide is off and the scroll range becomes empty. Adjacent content stays in place. #586
  - Prevent a closing ComboBox popup from returning focus to an editor being removed.
  - Apply DatePicker and TimePicker part styles when their popups first open after layout, including range pickers.
- Performance
  - Reduce style subscriptions for Semantic Parts and window breakpoints. Simplify DataGrid and FormItem templates.
  - Limit image source snapshots to `EncodedMemoryCacheEntries` and release tracking data for idle cache partitions.
- NativeAOT
  - Fix `ATOMUIREG008` when publishing .NET 8 desktop applications outside macOS Arm64. AtomUI now selects the SDK tools for the build host and verifies the native executable for the target architecture.
- Building from source
  - Command-line Debug builds target .NET 11 with SDK 11 and .NET 10 with SDK 10. Release packages still support .NET 8, 10 and 11.
  - The desktop Gallery runs on .NET 11 and ships separately from the NuGet packages.

## 6.4.0

`2026-12-24`

📖 [Migration Guide](docs/releases/6.4.0-api-changes.md) · [中文迁移指南](docs/releases/6.4.0-api-changes.zh-CN.md)

This release includes the changes listed under 6.4.0-preview.1 and 6.4.0-preview.2. The items below cover the upgrade from 6.3.5 and the changes made since preview.2.

- Breaking Changes
  - From 6.3.5, migrate the APIs, packages and theme resources changed during the previews and rebuild compiled AXAML. [Upgrading from 6.3.5](docs/releases/6.4.0-api-changes.md#stable)
  - From 6.3.5 or preview.1, review tab close permissions, generated API annotations and compact layouts. [Changes since preview.1](docs/releases/6.4.0-api-changes.md#previews)
  - AtomUI animations now stop when Windows or macOS requests reduced motion. Set `Motion.Preference` to `MotionPreference.Full` to keep them. [Reduced motion](docs/releases/6.4.0-api-changes.md#motion)
  - Forms no longer override a size set on an input, and blank labels no longer reserve space. Clear buttons join the Tab order. [Forms and keyboard input](docs/releases/6.4.0-api-changes.md#desktop-behavior)
  - Tree paths match sibling keys before values. Clearing one child of a selected Cascader branch keeps its checked siblings. [Selection paths](docs/releases/6.4.0-api-changes.md#selection-paths)
  - Directory uploads show relative paths and reject invalid names with `UploadRejectionReason.InvalidRelativePath`. [Directory uploads](docs/releases/6.4.0-api-changes.md#upload-paths)
- DataGrid and ListView
  - Expand or collapse the details of every row on a page with `SetPageDetailsExpanded` or a header toggle enabled through `IsPageToggleVisible`.
  - Align a row at the top, center or bottom when scrolling to it. Key lookups validate the target column and stop when canceled.
  - Keep group headings visible with `IsGroupHeaderSticky` and jump to a group with `ScrollToGroup`.
- Pagination
  - Keep the first visible item when the page size changes with `IsPagePositionPreserved`, or read `PageChangedEventArgs.RecommendedPage`.
- Date and selection inputs
  - Select several days in DatePicker with `IsMultipleEnabled` and `SelectedDates`. Remove a day from its tag with the pointer or keyboard.
  - Hide the clear button of date and time pickers with `IsClearButtonEnabled`, and respond to it through `Cleared`.
  - Split typed or pasted text into Select options with `TokenSeparators` or `TokenParser`. `TokensRejected` reports entries without a match.
  - Check Cascader levels independently with `IsCheckStrictly`. Find and reveal tree nodes with `FindItemByPath` and `ScrollToPathAsync`.
  - Align single-line text and tags in compact inputs. Announce OTP position, field labels, validation messages and option positions to assistive technology.
- Layout
  - Resize a Drawer with the pointer or keyboard through `IsResizable`, `MinDialogSize` and `MaxDialogSize`.
  - Collapse long Steps with `MaxCount`, stretch Space items across their line and release collapsed Splitter content with `Splitter.IsContentReleasedOnCollapse`.
  - Build content on demand with `DeferredContentControl`. AdaptiveLayout panes grow with content loaded later inside a scroll viewer.
- QRCode
  - Reserve blank modules around the code with `QuietZone`.
- Window
  - Allow windows narrower than the natural width of the title bar. Dragging the left edge no longer pushes the window to the right.
  - Preserve the window size when restoring on Wayland.
- Gallery source
  - Add a focused example reader, responsive showcases and theme-aware catalog illustrations. This release ships NuGet packages only.

## 6.4.0-preview.2

`2026-12-22`

📖 [Migration Guide](docs/releases/6.4.0-preview.2-api-changes.md) · [中文迁移指南](docs/releases/6.4.0-preview.2-api-changes.zh-CN.md)

- Breaking Changes
  - TabControl and TabStrip now honor an explicit close permission on a data item. Omit `TabItemData.IsClosable` to follow the host. [Tab permissions](docs/releases/6.4.0-preview.2-api-changes.md#tabs)
  - Regenerate control, language and rule libraries. Review nullable API baselines for resource keys and registration methods. [Generated APIs](docs/releases/6.4.0-preview.2-api-changes.md#generated-api)
  - Review nullable overrides and API baselines for generated Ant Design icons and the icon catalog. [Icons](docs/releases/6.4.0-preview.2-api-changes.md#icons)
- Tabs and navigation
  - Enable localized header menus with `IsTabContextMenuEnabled` or supply a `TabContextMenu`. Customize each request through `TabContextMenuOpening` and opt into selection with `IsSelectOnRightClick`.
  - Close other tabs, all tabs or tabs before or after the target. Bulk actions respect per-tab cancellation and close permissions.
  - Set `SideNav.PopupMinWidth` for collapsed menus and their submenus. The theme supplies the default.
- Input and layout
  - Keep the caret visible after clearing an auto-sized input or editable ComboBox. #574
  - Let a second click on the body of a non-editable ComboBox close the dropdown. Cancel the click on pointer capture loss or release outside the body. #575
  - Fix clipped text and misaligned add-ons in compact editors, selectors, pickers and form rows. Honor custom heights in menus, pagination, segmented controls, lists and DataGrid headers and cells. [Layout checks](docs/releases/6.4.0-preview.2-api-changes.md#layout) #577
- Window
  - Keep live resizing responsive on macOS displays with a lower refresh rate than the main display.
  - Release custom full-screen title bar content when replacing the window template or closing the window.
- Build and deployment
  - Fix IL2037 when using the animation clock in .NET 8 NativeAOT and select the correct registration mode for .NET 11 trimming and NativeAOT. [Republish applications](docs/releases/6.4.0-preview.2-api-changes.md#deployment)
  - Keep the restore graph stable when switching between Debug and Release in Visual Studio.
- Gallery source
  - Add a component catalog with previews, separate guide language selection and examples for tab menus and compact layouts. This release ships NuGet packages only.

## 6.4.0-preview.1

`2026-12-20`

📖 [Migration Guide](docs/releases/6.4.0-preview.1-api-changes.md) · [中文迁移指南](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md)

- Breaking Changes
  - Upgrade Avalonia, replace GalleryBase in custom galleries and rebuild compiled AXAML. [Packages and build](docs/releases/6.4.0-preview.1-api-changes.md#packages)
  - Regenerate token keys and resolve theme callbacks through the manager. Review dimension arithmetic and missing keys. [Themes and shared types](docs/releases/6.4.0-preview.1-api-changes.md#themes)
  - Handle file admission separately from upload attempts and specify how hidden form fields participate in validation. [Upload and validation](docs/releases/6.4.0-preview.1-api-changes.md#upload)
  - Update clear and password reveal button properties, time and date ranges, raw numeric text, affixes and color formatters. [Editors and ranges](docs/releases/6.4.0-preview.1-api-changes.md#input)
  - Update async query handlers, tree parent links and selection collections. [Selection and trees](docs/releases/6.4.0-preview.1-api-changes.md#selection)
  - Update DataGrid filtering and frozen columns, list selection and page events. [Lists and grids](docs/releases/6.4.0-preview.1-api-changes.md#lists)
  - Choose popup placement independently of its host. Migrate window templates, flyouts and drawers. [Windows and popups](docs/releases/6.4.0-preview.1-api-changes.md#popups)
  - Separate dialog actions from results and update message and tour lifetimes. [Dialogs and feedback](docs/releases/6.4.0-preview.1-api-changes.md#feedback)
  - Update button templates, pointer interactions, slider commits and progress styles. [Buttons and indicators](docs/releases/6.4.0-preview.1-api-changes.md#buttons)
  - Migrate grid sizing, framed panels, tab headers and navigation templates. [Layout and navigation](docs/releases/6.4.0-preview.1-api-changes.md#layout)
  - Review text highlights, image state, timing and custom presentation templates. [Content and motion](docs/releases/6.4.0-preview.1-api-changes.md#display)
- AdaptiveLayout
  - Allocate space between panes using the host width. Configure compact content and a focus fallback when a pane collapses.
  - Set separate reveal and restore thresholds to keep panes from flickering near a breakpoint.
- Upload and data entry
  - Report admission and per-attempt transfer results separately. Keep the outcome of each attempt available even after a retry.
  - Preserve the confirmed endpoint when editing a partial range. Keep raw numeric input separate from the parsed value.
  - Ignore stale query results and keep the active candidate distinct from the committed selection.
  - Keep the caret visible in long SearchEdit queries and leave space between TextBox text and trailing buttons. #571 #572
- Lists and navigation
  - Keep checked tree nodes, parent links and selection snapshots consistent across subtree changes and reloads.
  - Synchronize DataGrid filter values with column state. Keep selections stable across ListView updates and transfer between panels.
- Themes and controls
  - Track the system appearance when enabled at runtime. #567
  - Correct the Ant Design Slider rail and handle styling, PrimeNG Aura panel spacing and the alignment of expanded content.
  - Keep tab headers aligned when side content changes and restore focus after pane dismissal.
  - Fix a crash in TabControl and CardTabControl when a tab with its own content template shares a view model with a cached parent page. #573
- Window and Popup
  - Keep macOS title bar buttons aligned during live resize and correct the Windows 10 top border.
  - Keep anchored overlays clear of the title bar and prevent a crash when a menu anchor is removed. #569
- Resource lifetime
  - Release drag previews when TreeView loses capture or leaves the window. Release old content hosts when a tab or button is reused.
  - Stop idle render callbacks on Windows and release detached composition visuals when content is retained by the application.
- Language pack template
  - Default new projects to the template’s own `AtomUI.Generator` version. Pass `--atomUIVersion` to select another version.
- Gallery
  - Restore the desktop taskbar title and use the shared application icon. #559 #560
  - Show adaptive layouts and explain keyboard shortcuts for multi-selection.

## 6.3.5

`2026-12-12`

📖 [Migration Guide](docs/releases/6.3.5-api-changes.md) · [中文迁移指南](docs/releases/6.3.5-api-changes.zh-CN.md)

- Breaking Changes
  - Migrate Upload to the control-owned file list, admission policy and transport API. [Migration guide](docs/releases/6.3.5-api-changes.md#upload)
  - Read completed tree loads through the node and handle recycled containers. Wait for the current options request before accessing the Select popup. [Migration guide](docs/releases/6.3.5-api-changes.md#trees-and-selectors)
  - Request page changes through the view or pager. Update custom collection views, group and filter descriptions and page totals. [Migration guide](docs/releases/6.3.5-api-changes.md#listview-and-collection-views)
  - Move custom ListView and ListBox row state to container preparation and cleanup. [Migration guide](docs/releases/6.3.5-api-changes.md#recycled-rows)
  - Update Transfer search settings and custom tree views. Selection events report the final checked keys on both sides. [Migration guide](docs/releases/6.3.5-api-changes.md#transfer)
  - Rebuild Form integrations and check text limits on data loaded into inputs. [Migration guide](docs/releases/6.3.5-api-changes.md#form-and-text-input)
  - Republish Browser assets and regenerate registration data and compiled themes. [Migration guide](docs/releases/6.3.5-api-changes.md#browser-and-generated-assets)
- Upload
  - Restore previously uploaded files, reject files before scheduling, report byte progress and retry or cancel individual uploads. Keyboard users can reach preview and file actions in text rows.
- Lists, trees and selection
  - Preserve row identity when groups collapse, pages change or a full page receives a draft. Shared views retain their settings, and recycled rows no longer carry stale state.
  - Discard late tree and selector loads after a source change. Transfer keeps matches and their ancestors visible and restores expansion after search.
  - Refresh menu, tree and navigation flyouts when their item source changes after the presenter is created.
- Forms and input
  - Publish a single value snapshot per batch and discard stale validation results. Fix caret position and character counts after paste. Masked input no longer supplies its text to automatic overflow tips.
  - Release retired template parts and event handlers. Improve error and warning text contrast on input, ComboBox and Upload surfaces.
- Layout, Browser and builds
  - Keep Space separators and CompactSpace layout in sync with content and orientation changes. Restore Browser IME input and OTP composition, and enable SplitView and tree flyouts in the browser.
  - Check incremental AXAML compilation before copying or publishing assemblies from the repository.

## 6.3.4

`2026-12-09`

📖 [Migration Guide](docs/releases/6.3.4-api-changes.md) · [中文迁移指南](docs/releases/6.3.4-api-changes.zh-CN.md)

- Breaking Changes
  - Replace inline `NavMenu` with `SideNav` and horizontal `NavMenu` with `TopNav`. Migrate node types, events, tokens and Semantic PART styles. The legacy vertical flyout mode has no direct replacement. [Migration guide](docs/releases/6.3.4-api-changes.md#navigation)
  - Update custom GalleryBase sidebars to `IGallerySidebarNavHost` and rebuild code that consumes navigation nodes. [Migration guide](docs/releases/6.3.4-api-changes.md#gallerybase-sidebar)
  - Update repository performance scripts to use `--suite sidenav` and `--verify-sidenav-states`. [Migration guide](docs/releases/6.3.4-api-changes.md#navigation-performance-tool)
  - Review color-dependent theme overrides. Affected controls now fit named colors and select readable foregrounds on application-supplied fills. [Migration guide](docs/releases/6.3.4-api-changes.md#custom-colors-and-theme-values)
  - Rebuild packages and apps that refer to generated registration types or carry precomputed registration data. [Migration guide](docs/releases/6.3.4-api-changes.md#generated-registration-types)
  - Recompile code that uses Button-family and Tour Token enums. Migrate keys stored as numbers before loading them with this version. [Migration guide](docs/releases/6.3.4-api-changes.md#token-enum-values)
- Navigation and popups
  - SideNav supports collapsible rails, inline expansion and accordion behavior. TopNav shows the selected navigation path and opens cascading flyouts. Both support keyboard navigation and share a node model.
  - Refresh flyout selection marks immediately, keep a flyout open when its parent header is clicked and correct arrowed popup spacing. The Gallery gives command menus and navigation separate showcase pages.
- Themes and motion
  - Let design languages supply component motions for navigation, badges, floating buttons, expandable content, masonry layout and tab reordering. Set the relevant control motion property to override a design language or disable that motion.
  - Choose readable foregrounds for named colors and application-supplied fills across buttons, tags, badges, tooltips and other controls. Keep an explicit foreground or opt in to preserving a named fill with `ColorFit.Mode`.
  - Keep theme labels readable during fill transitions. TextShimmer dims the label around its moving band.
- Packaging
  - Include the AtomUI package icon in the `AtomUI.I18n.PtBR` aggregate package.

## 6.3.3

`2026-12-07`

📖 [Migration Guide](docs/releases/6.3.3-api-changes.md) · [中文迁移指南](docs/releases/6.3.3-api-changes.zh-CN.md)

- Breaking Changes
  - Raise the minimum Avalonia version to 12.2.1. Update explicit and centrally managed Avalonia references before restoring and publishing. [Migration guide](docs/releases/6.3.3-api-changes.md#avalonia-1221)
  - Rebuild packages and apps that reference generated `ControlPackageGroup_*` types or carry precomputed registration data. Use the package registration entry points to avoid binding to generated names. [Migration guide](docs/releases/6.3.3-api-changes.md#generated-registration-types)
- Text effects
  - Add TextReveal for slide, fade, and wipe entrances, TextMorph for crossfading short labels, and TextShimmer for indicating ongoing work. The effects respect inherited motion settings and preserve text layout.
  - Replay TextReveal when text exits the viewport during playback and reenters with repeat enabled.
- Pointer gestures
  - Add opt-in mouse hold and horizontal drag gestures. Holds confirm on release using backend timestamps. Horizontal drags lock to the horizontal axis and yield to vertical scrolling when it wins.
- Transfer and scoped themes
  - Fix Transfer initialization in Browser Mono AOT by removing the static dependency cycle between Transfer and its dropdown.
  - Validate the scoped theme adapter against the members and IL it uses in the resolved Avalonia assembly so compatible servicing builds can use it.

## 6.3.2

`2026-12-04`

📖 [Migration Guide](docs/releases/6.3.2-api-changes.md) · [中文迁移指南](docs/releases/6.3.2-api-changes.zh-CN.md)

- Breaking Changes
  - Rebuild custom control and design-language packages with the matching Core and Generator for startup manifest v5. Migrate legacy language theme keys to typed keys in language-owned resource dictionaries. [Migration guide](docs/releases/6.3.2-api-changes.md#startup-registration-and-language-themes)
  - Reference the Alibaba font packages you use directly and register them on `AppBuilder`. `AtomUI.Controls` drops its transitive Alibaba Sans dependency. [Migration guide](docs/releases/6.3.2-api-changes.md#alibaba-font-packages)
  - Update full third-party Upload translations for the new `Retry` unit and rebuild their language packages. [Migration guide](docs/releases/6.3.2-api-changes.md#upload-translations)
  - Review custom RTL workarounds for physical placement, reversed sliders, and popup input. [Migration guide](docs/releases/6.3.2-api-changes.md#layout-and-input-behavior)

- Layout direction and themes
  - Set the application layout to follow the language, stay left-to-right, or stay right-to-left. Windows and subtrees can set their own direction. Gallery exposes the setting in the desktop title bar and the browser toolbar.
  - Resolve implicit control themes from the active design language or the nearest ancestor Token type, including in nested scopes. Validate Semantic PARTs against the effective template. Reduce theme lookup and subscription overhead.
- Drawer, ProgressBar, and ListView
  - Enable drag-to-close on bottom drawers with `IsDragToCloseEnabled` and customize the handle with `DrawerDragHandleStyle`.
  - Configure indeterminate animation with `IndeterminateSegmentRatio` and `IndeterminateEasing` on line, steps, circle, and dashboard progress bars. Explicit success and error states take precedence.
  - Enable group expansion and collapse with `IsGroupExpansionEnabled` and count data rows when paging grouped items.
- Popups and menus
  - Show popups and tooltips anchored in drawn title bars, including mirrored title bars. Keep pointer-positioned popups anchored through layout changes and dismiss light-dismiss popups on window decoration presses. [#556](https://github.com/AtomUI/AtomUI/issues/556)
  - Reopen context menus on the first right-click after moving or resizing a window on native Wayland. Preserve a shared Flyout's light-dismiss policy when it is opened from a different host. [#554](https://github.com/AtomUI/AtomUI/issues/554) · [#556](https://github.com/AtomUI/AtomUI/issues/556)
- DataGrid
  - Align grouped headers with visible and reordered columns. Keep header backgrounds full width, center horizontal grid lines between rows, and draw continuous shadows at frozen column boundaries. [#552](https://github.com/AtomUI/AtomUI/issues/552)
- Desktop controls
  - Preserve the text selection in an editable ComboBox when filtering opens the popup or an earlier popup finishes closing.
  - Accept platform clipboard paste shortcuts in `OtpLineEdit` and apply its usual filtering and length limit.
  - Cancel unconfirmed `RangeDatePicker` edits with Escape from a calendar cell and return focus when the popup closes.
  - Keep keyboard focus on dialog actions when clicking a modal mask that is configured to stay open.
  - Retry failed Upload transfers in the original list item and preserve the trigger when changing list presentation. Keep dropdown placement, keyboard navigation, and selection aligned with the effective layout direction.

## 6.3.1

`2026-11-30`

📖 [Migration Guide](docs/releases/6.3.1-api-changes.md) · [中文迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md)

- Breaking Changes
  - Upgrade Avalonia references to 12.2.0. Review package filters for the registration assets now shipped by the Shadcn desktop theme package. [Migration guide](docs/releases/6.3.1-api-changes.md#avalonia-and-package-assets)
  - Update FlexPanel configuration to use Avalonia's flex types and attached properties, and rebuild affected assemblies. AXAML literals such as `Direction="Row"` remain valid. [Migration guide](docs/releases/6.3.1-api-changes.md#flexpanel)
  - TabStripItem inherits Avalonia's `object?`-typed `Icon` and supports `IconTemplate`. Update typed reads and custom themes, and rebuild consumers. [Migration guide](docs/releases/6.3.1-api-changes.md#tabstrip-item-icons)
  - Migrate WaveSpirit APIs, AXAML, and theme seeds to `InteractionEffect`, `IsInteractionEffectEnabled`, and `EnableInteractionEffect`. [Migration guide](docs/releases/6.3.1-api-changes.md#interaction-feedback)
  - Move hover and checked-state timing overrides to the new state-transition tokens and rebuild compiled themes. [Migration guide](docs/releases/6.3.1-api-changes.md#motion-durations)
  - Read the authored primary seed from configuration when an editor needs the original color. The effective `ColorPrimary` Token can be contrast-adjusted. [Migration guide](docs/releases/6.3.1-api-changes.md#primary-color-seeds)
  - Remove `IsMotionEnabled` bindings on `AbstractSkeleton`, `AbstractSpinIndicator`, and `SwitchKnob`. Use the owning control's loading or active state to control its indicator. [Migration guide](docs/releases/6.3.1-api-changes.md#continuous-loading-indicators)
  - Rebuild custom CheckBox value packages for the new indeterminate-mark schema. Set `IndicatorTristateMarkHeight` when a mark needs a separate height. [Migration guide](docs/releases/6.3.1-api-changes.md#checkbox-indeterminate-mark)
  - Move window shadow overrides from `BoxShadowsSecondary` to `WindowFrameShadows` or the Window token `FrameShadows`. [Migration guide](docs/releases/6.3.1-api-changes.md#window-frame-shadows)
  - Numeric Token keys and generated registration identities have changed. Migrate stored keys, rebuild dependent packages and compiled themes, and republish trimmed and NativeAOT applications. [Migration guide](docs/releases/6.3.1-api-changes.md#generated-registration-and-token-schemas)

- Theme and motion
  - Apply design languages, control themes, and motion schemes to nested scopes. Preserve application overrides and defer ancestor theme changes while a text composition is active.
  - Derive readable foreground and background pairs for control states across Ant Design, Shadcn, and PrimeNG while preserving explicit overrides.
  - Give design languages their own interaction effects, including wave, ripple, and press scale. Improve focus preservation across owned popups and align focus rings with control borders.
  - Improve animation pacing on macOS Metal, Windows, and Linux Wayland. Cache Wayland window shadows independently of live window content.
- DataGrid
  - Add `RowSpacing` and `BodyPadding`. Keep row gaps outside hit targets and match column headers to the padded body. [#551](https://github.com/AtomUI/AtomUI/pull/551)
- Control behavior and styling
  - Keep Carousel autoplay independent of transition motion and snap to the target page when transitions are disabled.
  - Add line ProgressBar indeterminate animation in both orientations and expose the properties external templates need. Correct success and exception icon layout.
  - Add Slider thumb and ToggleSwitch track and knob corner-radius options, Separator insets, and template customization for Segmented and OptionButtonGroup.
  - Improve compact DatePicker and ColorPicker layout, Button loading-icon sizing, and BorderBeam rendering in compact hosts.
- Gallery
  - Expose control token definitions through GalleryBase and update the design-language menus.
- Performance tooling
  - Capture compositor batches before submission in the native motion probe. Report consumers should read schema 4.

## 6.3.0

`2026-11-24`

📖 [Migration Guide](docs/releases/6.3.0-api-changes.md) · [中文迁移指南](docs/releases/6.3.0-api-changes.zh-CN.md)

- Breaking Changes
  - Select and register a design language at startup. Install the matching value package for each enabled control package, including optional DataGrid and ColorPicker. [Migration guide](docs/releases/6.3.0-api-changes.md#enabling-a-design-language)
  - Replace theme algorithm chains and legacy theme selection with `ThemeSelection`. Update renamed theme APIs and switch to the language, style, appearance and density axes. [Migration guide](docs/releases/6.3.0-api-changes.md#selecting-a-theme)
  - Convert theme definitions to XML v2 and rebuild compiled theme packages for ABI 4. [Migration guide](docs/releases/6.3.0-api-changes.md#theme-definition-xml-v2)
  - Migrate custom control tokens to public partial declarations and move their value rules to language-specific packages using `IControlTokenRule.Apply`. [Migration guide](docs/releases/6.3.0-api-changes.md#control-token-classes-and-third-party-control-packages)
  - Update direct references to the public value package calculators to their language-scoped names. [Migration guide](docs/releases/6.3.0-api-changes.md#calculator-names-in-value-packages)
  - Move custom control token overrides to their current owners, adapt changed value types and migrate the removed `SharedTokenResourceValue` extension. [Migration guide](docs/releases/6.3.0-api-changes.md#control-token-overrides)
  - Upgrade related packages and the generator together, then rebuild generated startup data and republish trimmed and NativeAOT applications. [Migration guide](docs/releases/6.3.0-api-changes.md#generated-registration-and-startup-images)

- Design languages
  - Ship Ant Design, Shadcn and PrimeNG as three design language packages, each with value packages for Controls, Desktop Controls, DataGrid and ColorPicker. The Gallery switches language, style, appearance and density through the same framework APIs used by applications.
- Startup and controls
  - Compact generated startup manifests and reuse token resources and unaffected control snapshots when applying theme changes.
  - Fix ToggleSwitch knob position after a bound transition, FlexPanel relayout after a child size change, and scoped popup placement and window chrome behavior.
  - Expose `Button.ContentPadding` and the ColorPicker views' `SliderTrackHeight` for customization.

- Warm startup registry queries no longer take the entry gate or format the Control identity per hit; registered (hit) queries on the generated startup identity, validation and type routes are allocation-free after warm-up (a miss still formats its diagnostic key).
- Theme consumption metadata includes actual `TokenTransitions.Duration` reads. Migrated control packages and GalleryBase enforce active consumption diagnostics as compiler errors.
- Watermark text defaults follow scoped `ColorTextBase` and `FontSizeLG` on attach, theme publish and reattach. Explicit glyph values remain authoritative; default opacity stays 0.3.
- Theme publish cost: an unchanged Token keeps its resource instance across publishes (global, control effective-global and Own resource maps), and `OwnerTokenResource`, `TokenTransitions` and `TokenResourceBinder` bindings skip a publish whose changed keys do not include theirs instead of re-resolving on every `ResourcesChanged`; `OwnerTokenResource` / `TokenTransitions` observe only `ThemeScope.TokenOwner` through one static observer instead of every property change of their target. Variant switches, scoped `ThemeConfigProvider` changes, live owner changes, duration changes and local resource changes refresh as before.
- New public API: `AtomUI.Theme.Resources.OwnerTokenResourceExtension` (`{atom:OwnerTokenResource Kind}`, the owner-effective global Token read for shared primitives), `AtomUI.Theme.Resources.TokenTransitions` (`<atom:TokenTransitions>` with the attached `atom:TokenTransitions.Duration` Token on a transition), `AtomUI.Theme.DesignTokens.ReservedTokenAttribute` (marks an Own Token that is declared but not consumed yet).

- ColorPicker
  - Gradient stop labels now update during live token publication and disabled/enabled transitions; closing restores the panel ColorText inheritance instead of retaining a copied trigger brush, while preserving local foregrounds. Popup Views honor their own EnableMotion default, with a trigger-false disable gate and explicit View local values taking priority.
  - ColorPicker, GradientColorPicker and both public Views use independent effective tokens. Public popup Views and nested editors retain their own scopes; palette swatches follow their View across Collapse.
  - Alpha input width and numeric handle width now affect their real editors; preserve the existing 48px alpha, 16px handle, 11px compact font and 262px row. Preset check marks now paint their intended light/dark contrast brush through FillBrush/StrokeBrush (Foreground alone did not paint the icon). The empty-colour slash now uses ColorError/LineWidthBold; the light-swatch check uses ColorTextSecondary instead of fixed rgba(0,0,0,.45).

- DataGrid
  - Grid parts and filter flyouts now honor DataGrid-effective globals; the Spin content forwards the grid owner while nested public controls retain their identities. Scoped named resources continue updating real column text/editors after publish and owner replacement.
  - Activate expand-button and menu-filter backgrounds, filter-hover aliases and sort-indicator margin; the default sort icon gains its existing 8px margin, and dragged-header background uses ColumnReorderActiveBg instead of fixed #808080. Expand-button background is now opaque by default, including over hovered/selected rows.
  - Header hover icons use ColorIconHover RGB; group-header dimensions/inline margins and separators follow existing globals with original default sizes and scrolling/layout behavior preserved.
  - Keep 11 unsupported CSS-expander/sticky-header/filter-search/height and automatic column-width fields Reserved; selection/detail columns retain automatic measurement and explicit Column.Width behavior.

- Theme consistency
  - Theme consistency: NumericUpDown Large text now uses FontSizeLG (default16); Small/Middle remain FontSize (default14). Small empty-multiple Cascader uses its small padding. Public title-bar addon buttons use the inactive hover colour in inactive windows.

- Windows, scrolling and primitives
  - Preserve Shared/custom/already-typed resource keys in the protected flyout pointer-offset API; an open flyout can retarget directly with ShowAt(newTarget), keeping the new scope live while preserving same-target close-motion cancellation.
  - Window / WindowTitleBar, ScrollViewer, FlyoutHost, TreeViewFlyoutPresenter and ArrowDecoratedBox use control-effective globals; shared parts, PathIcon, embedding and startup Splash follow their effective owner. Scrollbar dimensions, visibility and input geometry are preserved.
  - Icon.FallbackColor now controls fallback drawing regions (default white unchanged); ArrowSize rebuilds arrow geometry on theme changes. Window startup backgrounds honor scoped Own overrides; internal surface, resize and feedback visibility updates preserve user bindings.
  - TreeViewFlyoutPresenter now paints PopupBgColor (previously masked by a null template binding); pointer menu/tree offsets honor scoped Own overrides. TextSelectionHandle restores the Avalonia12-required transparent indicator and caret/start/end selectors, and follows owner selection colour while preserving its32px visible shape. Splash close strokes now follow LineWidth (default1px, previously1.5px); spacing, close icon size and inset follow their existing global tokens.

- Data-entry remainder
  - Form, Descriptions, Upload, Mentions, OtpLineEdit and Segmented now read their control-effective globals throughout their themes and transparent parts; candidate popup globals follow Mentions / AutoComplete, candidate parts use their host globals, and the internal Mentions editor follows Mentions while standalone TextArea remains independent.
  - Visible changes: vertical Form labels use their natural text height plus `VerticalLabelPadding` (8 px below by default), instead of the horizontal control-height minimum; the vertical bordered Descriptions divider follows `LineWidth` instead of a fixed 1 px border; OTP separators follow `CellGap` (default 4 px unchanged), OTP status styles and root border brush projection apply without a local cell brush, Upload progress line thickness refreshes on Token changes, and Segmented track backgrounds / radii redraw on Token changes.
- Button family
  - Control-level overrides (`Controls[Button]`, `Controls[DropdownButton]`, ...) now reach every theme read and the code-side variant colours; scoped and Application resources apply to variant colours.
  - Fix HyperLinkButton icon-only, loading and danger visuals, the BackTop badge, and FloatButtonGroup shadows supplied by the group or its host.
- Input family
  - Control-level overrides (`Controls[LineEdit]`, `Controls[TextBox]`, `Controls[NumericUpDown]`, ...) now reach the shared input surface (border, background, radius, status colours, focus shadow, padding) of that control only; NumericUpDown no longer follows `Controls[ButtonSpinner]` or `Controls[TextBox]` for its surface and editor.
  - LineEdit and SearchEdit apply size presets to their font size (`LineEdit.InputFontSize*`, SearchEdit `FontSize*`): large inputs now use 16px and small inputs keep the middle size (`LineEdit.InputFontSizeSM` defaults to `InputFontSize`, as in antd); set `IsCustomFontSize` to keep an inherited or local size.
  - Input focus shadows now render, the TextArea resize indicator is drawn above the input surface (`TextArea.ResizeHandleSize`), AutoComplete passes `PlaceholderForeground` to its input, and add-on status colours no longer erase user brushes on add-on icons.
- Select family
  - Control-level overrides (`Controls[Select]`, `Controls[ComboBox]`, `Controls[Cascader]`, `Controls[TreeSelect]`) now reach the input surface, drop-down frame, options and handle of that control only; ComboBoxItem, CascaderView and CascaderViewItem keep their own identities for global Tokens.
  - Root `BorderBrush` / `Background` of these controls are projected onto the input surface instead of being written as local values; Select option rows apply `OptionHeight` and the newly wired `Select.OptionPadding`, option text uses `ColorText`, and TreeSelect applies `MinPopupWidth`.
  - Focus shadows of these controls are no longer clipped; `Select.SelectAffixPadding` and `Select.FixedItemMargin` are reserved and have no visual effect yet.
  - Visible changes: the Select drop-down height now follows `OptionHeight` (option height x page size); TreeSelect drop-downs are at least 300 px wide (`TreeSelect.MinPopupWidth`); the ComboBox placeholder uses `ColorTextPlaceholder` instead of 30% opacity; disabled Cascader option icons are tinted `ColorTextDisabled` instead of drawn at 0.3 opacity.
- Choice family
  - Control-level overrides (`Controls[CheckBox]`, `Controls[RadioButton]`, `Controls[ToggleSwitch]`, `Controls[Slider]`, `Controls[Rate]`, and the CheckBoxGroup / RadioButtonGroup spacing) now reach every theme read of that control, including its indicator, switch knob, slider track and thumb, and rate stars; SliderTrack and SliderThumb are Token-owner transparent, so `Controls[Slider]` also sets their transition durations; group items keep the CheckBox / RadioButton identity.
  - `Controls[CheckBox]` sizes the indicator (`CheckIndicatorSize`, `CheckedMarkSize`, `BorderRadiusSM`), the check mark follows `ColorWhite`, the checked RadioButton fill uses `RadioButton.RadioBgColor`, and the ToggleSwitch loading arc width follows `LineWidth`.
  - Token changes now re-lay out or redraw the RadioButton dot, the ToggleSwitch content margins, the Slider track (size, rail and padding) and the Slider thumb background; `Slider.MarginPartWithMark` and `Slider.SliderTrackSize` are reserved and have no visual effect yet (the track cross size and its padding follow `ThumbCircleSizeHover`, which has the same default).
  - Visible changes: Rate applies `SizeType` (small and large stars use `StarSizeSM` / `StarSizeLG`); the Rate keyboard focus outline is `BorderThickness` (1 px) instead of 0.75 px; a disabled or loading ToggleSwitch is dimmed once as a whole with `SwitchDisabledOpacity`, as in antd, so its knob (0.9 before) and its on / off content (not dimmed before) now share the groove opacity.
- Progress family
  - Control-level overrides (`Controls[ProgressBar]`, `Controls[StepsProgressBar]`, `Controls[CircleProgress]`, `Controls[DashboardProgress]`) now reach every theme read of that control, including its status colours, status icons and transition durations; each control computes `DefaultColor` / `RemainingColor` from its own effective globals.
  - `ProgressBar.LineBorderRadius` sets the rounded bar radius, `StepsProgressBar.ProgressStepMarginInlineEnd` / `ProgressStepMinWidth` set the step gap and minimum step width, and `CircleTextColor` colours the circle percentage; `ProgressBar.ProgressActiveMotionDuration` is reserved (the Active shimmer is not implemented yet).
  - A local or Style `MinWidth` / `MinHeight` on a line or steps progress bar, and a local `FontSize` on a circle or dashboard progress, are no longer overwritten by the computed text geometry; Token changes re-lay out the circle label and status icon.
  - Visible changes: the circle and dashboard percentage text uses `ColorText` (`CircleTextColor`) instead of `ColorTextLabel`; an explicit `ChunkWidth` below 2 px is raised to `ProgressStepMinWidth`.
- Steps
  - `Controls[Steps]` now reaches every theme read of the items, icons, tails, arrows and panels; StepsItem is Token-owner transparent, so the Steps also sets their transition durations, and the custom icon keeps the IconPresenter identity.
  - Template defaults that state styles override are now style setters, so the size, type and panel states apply: the Small panel arrow uses `LineWidth` and `PanelArrowWidthSM`; Dot and OutlineDot connectors use `DotLineThickness`; the indicator spacing follows the Panel, vertical title, Dot, Navigation (`NavItemGutter`) and Inline states; the last vertical item drops its bottom padding; Inline items have no rail gap.
  - Visible changes: Dot and OutlineDot connectors are `LineWidthBold` (2 px, `DotLineThickness` now defaults to `LineWidthBold` as antd) instead of 1 px; the OutlineDot border reads the new `Steps.OutlineDotBorderThickness` (2 px, unchanged) and the indicator border reads `BorderThickness`; the spacing and padding changes listed above.
- Tag / Badge family
  - Control-level overrides (`Controls[Tag]`, `Controls[CheckableTag]`, `Controls[CheckableTagGroup]`, `Controls[CountBadge]`, `Controls[DotBadge]`, `Controls[RibbonBadge]`) now reach every theme read of that control, including the Tag status colours and solid text, the badge indicators drawn in the adorner layer and their motion durations; `Tag.TagCloseIconSize` sets the close icon size; group tags keep the CheckableTag identity.
  - Tag preset, status and custom colours are projected by the theme instead of written at Template priority, so application styles, Semantic Part styles and local values override `Background`, `Foreground` and `BorderBrush`, including on default solid and outlined tags; Token changes now reapply the Tag border thickness.
  - Badge preset colours (`BadgeColor`, `DotColor`, `RibbonColor`) come from the theme's preset palettes and are recomputed when the theme changes; clearing or invalidating the colour restores the theme colour (`IndicatorColor`, the status or `DotColor`, `ColorPrimary`) instead of leaving the count or dot indicator unfilled or the ribbon at its previous colour; the DotBadge ring redraws when `ShadowColor` changes; detaching a decorated DotBadge or CountBadge clears the adorned element before removing the indicator from the adorner layer.
  - Visible changes: under a dark theme preset-coloured badges use the dark palette (antd `color-6` of the dark algorithm) instead of the light colours; the light background of a custom-coloured Tag is step 1 of the palette generated from that colour instead of the colour at a fixed HSL lightness of 0.95, and under a dark theme it is the dark palette's step 1 instead of a near-white tint. This deliberately differs from antd 6.7.0, which sets the HSL lightness to 0.95 in every theme; the palette keeps custom tags readable under dark themes.
  - FloatButton badge presets (`BadgeColor`) are palette-derived like the badges: resolved when the button attaches (a XAML value set before attach now applies instead of falling back to `ColorError`), recomputed when the theme changes (dark palette under a dark theme), and clearing the colour restores `ColorError`.
- Feedback family
  - Control-level overrides (`Controls[Alert]`, `Controls[ToolTip]`) now reach every theme read of that control; `Alert.CloseIconSize` sizes the Alert close icon (default `FontSizeIcon`, the same 12px as before) and `ToolTip.MotionDuration` sets the tooltip zoom duration (default `MotionDurationFast`, unchanged).
  - ToolTip preset colours (`ToolTip.PresetColor`) come from the theme's preset palettes and are recomputed on attach and when the theme changes; preset and custom colours are projected by the theme, so application styles and a local `Background` override them, and a tooltip reopened without a colour returns to `ToolTipBackground` instead of keeping the previous colour.
  - Visible changes: under a dark theme preset-coloured tooltips use the dark palette (antd `color-6` of the dark algorithm) instead of the light colours.
  - Control-level overrides (`Controls[Dialog]`, `Controls[MessageBox]`, `Controls[DialogButtonBox]`, `Controls[MessageCard]`, `Controls[WindowMessageManager]`, `Controls[NotificationCard]`, `Controls[WindowNotificationManager]`, `Controls[PopupConfirm]`) now reach every theme read of that control; the dialog surface (header, caption buttons, mask, presenter motion) follows the Dialog or MessageBox that hosts it, the message backplates follow `Controls[MessageCard]`, and nested buttons keep the Button / IconButton identity.
  - A maximized overlay dialog drops its corner radius through the theme (restoring returns to `BorderRadiusLG`), and the window safe-area margins of the message and notification managers are no longer written as local values.
  - Visible changes: the notification description applies the `FontHeight` line height (22px by default) instead of the font's natural line height, so multi-line descriptions are slightly taller.
- Navigation family
  - Control-level overrides (`Controls[NavMenu]`, `Controls[Menu]`, `Controls[MenuItem]`, `Controls[MenuItemGroup]`, `Controls[MenuSeparator]`, `Controls[ContextMenu]`, `Controls[MenuFlyoutPresenter]`) now reach every theme read of that control. NavMenu items, group titles, dividers, the horizontal bottom line and submenu popups follow `Controls[NavMenu]`; the horizontal and inline item headers are Token-owner transparent, so their transition durations follow the NavMenu too. Menu Own Tokens keep styling every menu popup (menu bar submenus, context menus, drop-down flyouts).
  - The NavMenu inline-collapse width animation reads the NavMenu's effective `MotionDurationMid` (a local `ThemeConfigProvider` applies) instead of an application resource with a 200 ms fallback; the Menu resolves its `TopLevelMenuItemTheme` from its own resource scope, so a locally supplied theme wins over the application one.
  - Danger items: `NavMenuNode.IsDanger` / `INavMenuNode.IsDanger` (default `false`; projected to the public `BaseNavMenuItemHeader.IsDanger` / `IsDangerProperty`) and `MenuItem.IsDanger` / `MenuItemData.IsDanger` (`IMenuItemData.IsDanger`, default `false`) draw items with the `Danger*` / `DarkDanger*` Tokens; `NavMenu.DangerItemActiveBg` and `DangerItemSelectedBg` default to `ColorErrorBg` as in antd.
  - Newly wired Tokens (defaults keep the previous rendering): light horizontal NavMenu top-level items use `HorizontalItemSelectedColor` (selected text and active bar), `HorizontalItemSelectedBg`, `HorizontalItemHoverBg` and `HorizontalItemBorderRadius` (default 0 as antd; light top-level backgrounds are transparent in every state, so it shows only on a background a theme or application style gives them), `HorizontalLineHeight` applies to the item text, `TopLevelItemPopupMarginToAnchor` (now `UniformlyMarginXXS`) is the top-level popup gap; Menu top-level items use `TopLevelItemColor`, `TopLevelItemBg` (now transparent) and, when open, `TopLevelItemSelectedColor` / `TopLevelItemSelectedBg`; menu icons use `Menu.ItemIconMarginInlineEnd` (now `UniformlyMarginXXS`); the new `Menu.GroupTitlePadding` replaces the fixed 16,8 group title padding.
  - Control-level overrides (`Controls[TabControl]`, `Controls[CardTabControl]`, `Controls[TabStrip]`, `Controls[CardTabStrip]`, `Controls[TabItem]`, `Controls[TabStripItem]`) now reach every theme read of that control; the shared tab bases, the tab scroll viewer (overflow button, edge shadows) and the overflow menu follow their host. TabControl Own Tokens style all four tab hosts. Tab items resolve their named themes (`TabItemTheme`, `CardTabItemTheme`, `TabStripItemTheme`, `CardTabStripItemTheme`) from their own resource scope, so a locally supplied theme wins over the application one.
  - A change of `TabControl.InkBarThickness` re-lays the ink bar out at once, and a change of the card radius Tokens re-shapes CardTabControl / CardTabStrip tabs at once (before, both waited for the next selection or size change).
  - Control-level overrides (`Controls[Breadcrumb]`, `Controls[BreadcrumbItem]`, `Controls[Pagination]`, `Controls[SimplePagination]`, `Controls[Tour]`, `Controls[TourStep]`, `Controls[DefaultTourIndicator]`) now reach every theme read of that control; the page items shared by Pagination and SimplePagination follow their host.
  - `Pagination.PaginationMiniQuickJumperInputWidth` sizes the small quick jumper and simple pager inputs, `Pagination.ItemInputBg` fills the simple pager input, and `Pagination.PaginationItemPaddingInline` now pads the page number (it sat on an empty background border before and never applied; its default is now horizontal only).
  - Tour: the popup gap (`Tour.PopupMarginToAnchor` plus the step gap offset) follows Token and gap changes while the tour is open and is no longer reconfigured while it is closed; the mask colour is no longer copied into the steps at initialization, so `ColorBgMask` changes reach an open tour.
  - Visible changes: the small quick jumper input is 44 px wide (antd `controlHeightLG * 1.1`, 50 px before); page numbers of four or more digits get 6 px of inline padding.
  - Visible changes: items inside NavMenu Vertical / Horizontal submenu popups use `NavMenu.SubMenuItemBorderRadius` (`BorderRadiusSM`, 4 px, as antd) instead of `ItemBorderRadius` (8 px).
- Layout / container family
  - Control-level overrides (`Controls[Card]`, `Controls[CardActionButton]`, `Controls[CardMetaContent]`, `Controls[Collapse]`, `Controls[Expander]`, `Controls[GroupBox]`, `Controls[Splitter]`, `Controls[SplitView]`, `Controls[Separator]`, `Controls[CompactSpaceAddOn]`, `Controls[Masonry]`) now reach every theme read of that control. Card grid items, the Card tabs content and Collapse items are Token-owner transparent and read their host's Tokens, so `Controls[Card]` / `Controls[Collapse]` reach them; the card action row and the splitter handle and drag bar follow their host. The Card corner radius is `Controls[Card].BorderRadiusLG`.
  - `Card.ExtraColor` colours the header extra, `Card.ActionsBg` now fills the action row (the template background had masked it), and the new `Separator.TitleFontWeight` (default 500, as antd) and the newly wired `Separator.HorizontalWithTextGutterMargin` (a large divider with a title: antd's unsized divider; antd's `md` / `sm` size margins win over it, as AtomUI Middle / Small do) replace the fixed title weight and the plain margin.
  - Added `Card.RestingShadows` (an AtomUI extension, no antd counterpart): the resting shadow of an outlined card, so theme presets can give cards a permanent shadow; it defaults to transparent layers matching `CardShadows`, borderless cards keep `BoxShadowsTertiary` and hovered hoverable cards still use `CardShadows`.
  - Token changes now re-lay out at once: the Splitter panel spacing (`Splitter.SplitBarSize`, read once per measure before) and the Separator title padding, edge ratio and vertical inline margin (`TextPaddingInline`, `OrientationMarginPercent`, `VerticalMarginInline`).
  - Visible changes: Collapse and Expander contents paint `ContentBg` (`ColorBgContainer`) as antd, instead of staying transparent, and ghost Collapse / Expander headers are transparent instead of `ContentBg`; this shows on pages whose background is not the container colour (for example dark themes on `ColorBgLayout`). The SplitView pane animates open and close by default (`IsMotionEnabled` follows `EnableMotion`; it was off unless set), and its pane divider is a `LineWidth` strip in `ColorBorder` (same 1 px rendering). A large horizontal Separator with a title uses `HorizontalWithTextGutterMargin` (16 px) instead of `HorizontalMarginBlockLG` (24 px) as its block margin.
- Data family (lists, tree, skeleton)
  - Control-level overrides (`Controls[ListBox]`, `Controls[ListView]`, `Controls[TreeView]`, `Controls[Skeleton]` and the Skeleton placeholders `Controls[SkeletonAvatar]`, `Controls[SkeletonButton]`, `Controls[SkeletonInput]`, `Controls[SkeletonImage]`, `Controls[SkeletonNode]`, `Controls[SkeletonParagraph]`) now reach every theme read of that control. ListBoxItem, ListViewItem and TreeViewItem are Token-owner transparent, so the list or tree override also reaches the items, the tree node headers and switchers and their transition durations; the list and tree base themes read their globals from the owner, so the Cascader filter list and the Select candidate list follow the Cascader / Select.
  - Skeleton is Token-owner transparent: the content it wraps (Card and Dialog bodies, Statistic values) keeps the host's Token owner, so `Controls[Card]` / `Controls[Dialog]` overrides, including motion durations, reach identity-less parts inside it; `CardGridContent` is Token-owner transparent for the same reason.
  - `ListBox.ItemDisabledColor` / `ListView.ItemDisabledColor` colour disabled items and `Skeleton.TitleHeight` sizes the title line (both keep their defaults); the shimmer brushes follow explicit `Skeleton.GradientFromColor` / `GradientToColor` overrides. Added `Skeleton.ImageColor` (an AtomUI extension, default `#bfbfbf` as antd) for the image placeholder icon. `TreeView.DirectoryNodeSelectedBg` / `DirectoryNodeSelectedColor` (antd DirectoryTree) are reserved and have no visual effect.
  - List item split lines are drawn from `LineWidth` (an application or Semantic Part `BorderThickness` still replaces them), and tree node / switcher icons take their size and colour from the tree (`IconSize`, `ColorText`).
  - Visible changes: the ListBox selected-item check mark is now `ColorPrimary` and `IconSize` with `SelectedIndicatorMargin` (its style targeted the wrong element and never applied); disabled tree nodes draw their icon and switcher in `ColorTextDisabled` instead of 0.3 opacity.
- Data family (avatar, timeline, statistic, carousel, image previewers)
  - Control-level overrides (`Controls[Avatar]`, `Controls[AvatarGroup]`, `Controls[Timeline]`, `Controls[Statistic]`, `Controls[TimerStatistic]`, `Controls[StatisticCountUp]`, `Controls[Carousel]`, `Controls[CarouselNavButton]`, `Controls[ImagePreviewer]`, `Controls[ImageGroupPreviewer]`) now reach every theme read of that control. TimelineItem and CarouselPage are Token-owner transparent, so the Timeline / Carousel override reaches the items, the timeline indicator and the page content; grouped avatars and the carousel arrows keep the Avatar / CarouselNavButton identity. The image preview UI (cover, overlay, viewer, toolbars, title bar, preview dialog) follows `Controls[ImagePreviewer]`.
  - Added `Carousel.ArrowOpacity` (the resting arrow opacity, default 0.2; antd fixes 0.4) and `ImagePreviewer.ErrorIconSize` (the load-failure icon size, default 48 px), both AtomUI extensions replacing theme literals; `ImagePreviewer.FloatToolbarIndicatorPadding` now defaults to 0 (its former inline-only value never rendered).
  - Timeline nodes without an `IndicatorColor` follow `ColorPrimary` when the theme or `Controls[Timeline]` changes (the default colour was copied once when the template applied), and `Timeline.ItemPaddingBottom*` changes re-measure the items at once.
  - Visible changes: the Carousel previous / next arrows are inset by `Carousel.ArrowOffset` (8 px, antd `arrowOffset`) instead of `PaginationOffset` (12 px); the arrow margin now also updates when the pagination position changes (a property-change notification for the wrong property kept it stale).
- Data family (calendar, date viewer, date and time pickers)
  - Control-level overrides (`Controls[Calendar]`, `Controls[LunarCalendar]`, `Controls[DateViewer]`, `Controls[RangeDateViewer]`, `Controls[DatePicker]`, `Controls[RangeDatePicker]`, `Controls[TimePicker]`, `Controls[RangeTimePicker]`) now reach every theme read of that control. The Calendar forwards its Token owner to the DateViewer of its template, so its date cells, panel and range bars follow `Controls[Calendar]` / `Controls[LunarCalendar]`; a picker forwards its owner to its popup presenter (which sits in the registered ArrowDecoratedBox), the date presenter forwards it to its DateViewer / RangeDateViewer and the time view to its columns (in registered ScrollViewers), so the popup date panel (cells, header, panel text), buttons frame, time view and the now Token-owner transparent TimeViewCell follow the picker: `Controls[DatePicker].ColorPrimary` recolours the selected date cell as antd `components.DatePicker.colorPrimary` does, and `Controls[DateViewer]` globals no longer reach a picker popup. The popup frame and the Calendar header selects keep their own identity. The shared InfoPickerInput themes read the concrete picker's globals; the range arrow / active bar Own Tokens are set through the actual `RangeDatePicker` / `RangeTimePicker` terminal.
  - `TimePicker.ButtonsMargin` now spaces the time picker buttons (it read `DatePicker.ButtonsPanelMargin` before, same default) and `TimePicker.PeriodHostWidth` sizes the AM/PM column; time cells read the picker's globals instead of the ListView Own Tokens (same defaults). Added AtomUI extensions replacing theme and code literals, all keeping the current defaults: `Calendar.FullCellMargin`, `FullCellPadding`, `FullCellBorderThickness`, `RangeBarGap`, `RangeBarLabelPadding`; `LunarCalendar.MarkerSize`, `MarkerMargin`, `MarkerCornerRadius`; `DateViewer.HeaderBorderThickness`, `FooterBorderThickness`, `WeekNumberOpacity`; `DatePicker.HeaderBorderThickness`; `TimePicker.ItemMargin`. Calendar range bar labels use `FontSizeSM` and `ColorTextLightSolid` instead of fixed 12 px white text.
  - The root `BorderBrush` of the pickers is projected onto the input surface (`HostBorderBrush`) instead of being written as a local value; the range arrow takes its size and colour from the picker; a new active bar thickness re-positions the bar on the bottom edge of the input; the disabled time cell style now targets the cell's content presenter; Calendar range bars no longer stay alive after they are removed (each bar and label was bound to the range bar panel).
  - Visible changes: the pickers no longer clip the focus shadow of their input frame, so the focus ring (`InputActiveShadow`, `InputErrorActiveShadow`, `InputWarningActiveShadow`) now shows around a focused picker, range pickers included (it was cut to a sliver on DatePicker / TimePicker and hidden on the range pickers). While the pointer previews a date or time in the popup, the previewed input text is `ColorTextPlaceholder` (antd `-input-placeholder`); otherwise the input keeps `ColorText` while the popup is open, and disabled text stays `ColorTextDisabled` as before.
- Popup
  - Popup motion (`MotionDurationMid`, `EnableMotion`) follows `Controls[Popup]`, and the text defaults of the popup hosts (`OverlayPopupHost`, `PopupRoot`) follow the control hosting the Popup; tooltip and popover zoom origins inset by the corner radius the frame actually draws instead of the root `BorderRadius` / `BorderRadiusLG`, so Control-level radius overrides move the origin (default radii keep it).
  - Popup content (drop-down options, popup frames) now inherits the Token owner of the control that hosts the Popup, so `Controls[X]` overrides, including motion durations, reach the drop-downs of X; `Controls[Popup]` keeps applying to the Popup's own shadow, corner radius and anchor margin.
- Theme
  - Token reads written on ControlTemplate elements (`{atom:XxxTokenResource}`, `{atom:SharedTokenResource}`) now use Template priority like `DynamicResource`, so triggered styles (`:pointerover`, `:disabled`, classes, property selectors), including application styles, override them; plain style setters still do not, and reads outside templates keep their priority.
  - Transform Token values (`ImmutableTransform`, for example `RibbonBadge.CornerTransform`) are formatted as their matrix (`1,0,0,0.75,0,0`), so distinct transforms no longer share one canonical text and override values round-trip.
  - Visible changes: state styles that these reads masked now apply. Dark-style NavMenu group titles use `NavMenu.DarkGroupTitleColor` instead of `GroupTitleColor`, and LunarCalendar workday markers use `LunarCalendar.WorkdayMarkerColor` instead of `HolidayMarkerColor`.

- Display remainder
  - When QRCode.Color is explicitly null, rasterization falls back to that QRCode's effective ColorText (including its alpha) and refreshes on local theme changes, rather than using fixed black; an explicit non-null Color keeps precedence.
  - Transfer frames, filter decorations and spacing, Drawer overlays, Spin indicators / tips / masks, Result text / content, Empty preset images / descriptions, QRCode borders, link / selection text, BorderBeam and default focus adorners now use their effective control globals. Drawer overlays refresh after local theme publishes and release their resource bridge on close; registered nested controls keep their own identities.
  - Result status icons keep their status colour and size after a theme publish that changes the icon Tokens (for example switching to dark): the status brush and size are applied as removable template values instead of being written over the icon's own theme values, and a custom `Icon` keeps its own explicit `FillBrush`, `StrokeBrush`, `Width` and `Height`.
  - Visible changes: HyperLinkTextBlock keeps its transparent default so tinted, hovered and selected table-row surfaces remain visible; an explicit application Background paints on its existing text visual. Its default theme does not consume ColorBgContainer. Transfer search icon colour and filter margins follow the transfer host; existing geometry and animation endpoints remain unchanged.

## 6.2.15

`2026-11-15`

📖 [Migration Guide](docs/releases/6.2.15-api-changes.md) · [中文迁移指南](docs/releases/6.2.15-api-changes.zh-CN.md)

- Breaking Changes
  - Implement the new `ValidateAsync(FormValidateOptions, CancellationToken)` overload on custom `IForm` implementations. Review localized default messages and validation feedback. [Migration guide](docs/releases/6.2.15-api-changes.md#form-validation-contract)
  - Use Desktop `Rate.ToolTips` for star tooltips. `AbstractRate` and its shared subclasses no longer provide this property. [Migration guide](docs/releases/6.2.15-api-changes.md#rate-tooltips)
  - Qualify the Desktop text input base if both namespaces are imported. Rebuild subclasses after virtual hooks move to shared bases, and review custom templates and property or model assembly lookups. [Migration guide](docs/releases/6.2.15-api-changes.md#shared-control-bases-and-forwarded-types)
  - Carousel autoplay pauses while the control is hidden, detached or disabled, the application is inactive, or the window is minimized. [Migration guide](docs/releases/6.2.15-api-changes.md#carousel-autoplay)
  - Tab and arrow keys focus ListBox, ListView and Transfer rows. Update custom themes and tests that expect container, group header, or checkbox focus. [Migration guide](docs/releases/6.2.15-api-changes.md#list-keyboard-focus)
  - Upgrade related packages and Generator together, rebuild generated consumers and republish trimmed and NativeAOT applications. [Migration guide](docs/releases/6.2.15-api-changes.md#generated-registration)
- Form
  - Validate selected fields or run silently, inspect the field-level report, and handle `SubmitFailed`. Add the `RequiredText` mark and localized validation messages in English, Simplified Chinese, Traditional Chinese and the Brazilian Portuguese language pack.
- Button, Slider and Rate
  - Add `Success` and `Warning` button colors and the `Rectangular` shape.
  - Use `IsDotsVisible` and `IsSnapToMarksOnly` to display a discrete scale and snap to its marks.
  - Make Rate read-only or disable its hover preview independently.
- TreeView, Transfer, ComboBox and Mentions
  - Keep expanded, selected and checked states across TreeView container recycling. Navigate across viewport boundaries and extend Shift selection across unrealized rows. #541
  - Apply check cascades to the entire tree data set and preserve `CheckedItems` when TreeView or Transfer virtualizes its rows.
  - Keep candidate highlighting aligned after recycling, navigate visible options in ComboBox, and skip disabled Mentions candidates in preselection, keyboard and pointer navigation. #541
  - Restore keyboard entry to ListBox, ListView and Transfer. Move one item per arrow press and keep the focus outline inside each row.
- DataGrid, TabControl and Segmented
  - Prevent a scroll crash at fractional scaling when an offset falls between adjacent slots. #540
  - Align the active TabControl and TabStrip indicator with mirrored headers in right-to-left layouts.
  - Keep the Segmented selection thumb and its transition inside the padded track.
- Shared controls
  - Add the shared `AbstractEllipsis` base with start, end and middle truncation.
  - Preview FloatButton drag movement with `DragTranslation` and commit it to the anchor offsets with `CommitDragTranslation()`.
  - Add `ArrowAnchorOffset` to decorated boxes and add start-aligned scrolling to the internal virtualizing stack panel.
  - Allow composite badges to delegate target ownership to their inner badge without reparenting the same target twice.
- Control performance
  - Reduce construction and recurring work in Icon, Button, Pagination, progress indicators and input controls. Pause hidden icon motion, reuse text measurements, and animate ToggleSwitch with render transforms.
  - Make repeated NavMenu entry insertion scale linearly with the number of built-in entries.

## 6.2.14

`2026-11-13`

📖 [Migration Guide](docs/releases/6.2.14-api-changes.md) · [中文迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md)

- Breaking Changes
  - Dependencies: require Avalonia 12.1.6. Applications pinned to 12.1.5 must upgrade Avalonia before installing AtomUI 6.2.14; see the [migration guide](docs/releases/6.2.14-api-changes.md#avalonia-dependency-advances-to-1216).
  - Skeleton: Move `AbstractSkeleton` to the shared assembly and replace the old active animation layer with shimmer block markers. Review the changes to custom easing, start and stop hooks, and standalone paragraph width. [Migration guide](docs/releases/6.2.14-api-changes.md#skeleton-base-class-moves-to-the-shared-layer)
  - Space: Move `SpaceItemsAlignment` to `AtomUI.Controls` and rebuild consumers of `Space.ItemsAlignment`. [Migration guide](docs/releases/6.2.14-api-changes.md#spaceitemsalignment-changes-namespace)
  - Card: Declare `Extra`, `Cover`, `IsLoading` and related property fields on the shared `AbstractCard` base. Rebuild assemblies compiled against 6.2.13. [Migration guide](docs/releases/6.2.14-api-changes.md#card-property-fields-move-to-abstractcard)
  - Empty and Result: Widen `Description` and `Icon` respectively to `object?`. Update typed reads and rebuild consumers of the previous signatures. [Migration guide](docs/releases/6.2.14-api-changes.md#emptydescription-and-resulticon-become-object)
  - Empty: Update `EmptyDescriptionStyle` setters for its new `ContentPresenter` target. [Migration guide](docs/releases/6.2.14-api-changes.md#empty-description-semantic-part-becomes-a-content-presenter)
  - Keyboard and theme: Update focus token overrides, automated Tab order and date/time picker confirmation steps. [Migration guide](docs/releases/6.2.14-api-changes.md#keyboard-focus-and-picker-interaction)
  - Watermark and Motion: Text watermarks follow the owner theme by default. Theme-commit transitions settle within the first frame. [Migration guide](docs/releases/6.2.14-api-changes.md#watermark-and-theme-motion)
  - Registration: Upgrade related packages and Generator together, rebuild generated consumers and republish trimmed/NativeAOT applications. [Migration guide](docs/releases/6.2.14-api-changes.md#generated-registration-identities)
- TreeView and TreeSelect
  - Navigate with the keyboard, distinguish the active node from the selection, and extend TreeView selection ranges without clearing and re-adding existing items. TreeSelect can browse the dropdown without committing until Enter or Space. #535
- Keyboard focus
  - Use an Ant Design-style focus outline and improve Tab order across input controls. Reach ComboBox clear and NumericUpDown from the keyboard, and preserve focus outlines on selected active tree and menu items.
- DatePicker and TimePicker
  - Parse dates typed in the displayed format, navigate popup panels from the input, and handle Enter, Escape and range confirmation from the keyboard.
  - Commit the time shown in the panel and use muted text only for hover previews.
- ComboBox, Select and Dialog
  - Use the placeholder color consistently in ComboBox. Add keyboard-accessible clear, a clear Semantic Part and more stable filtered content while the dropdown closes. #534
  - Remove the leftover “+ 0 …” tag when clearing a responsive multi-select. #537
  - Preserve focus when clicking content popups and keep a Dialog mounted when raising it above other overlays. #532
- DataGrid and Card
  - Keep row reordering active while scrolling and continue autoscrolling when the drag crosses a viewport edge. #536
  - Draw frozen-column shadows outside the divider and scale shadow offsets correctly on high-DPI displays.
  - Create the Card loading skeleton only while loading.
- Content, layout and motion
  - Add custom image and description content to Empty, custom icons and a waiting state to Result, and custom information content to ProgressBar.
  - Add wrapping and main-axis distribution options to Space, content and border options to badges, and an outline variant to Tag.
  - Share one shimmer per Skeleton group. Add custom SpinIndicator animation hooks and MarqueeLabel start delay and hover controls.
  - Add theme-aware text color and font options to Watermark.
- Image loading
  - Add viewport-based lazy loading to AsyncImage and use a cover-aware decode size for raster images.
- Startup and theme
  - Reduce JIT startup waiting and generated code size for language definitions and startup registration. Resolve root theme context from the application scope and reduce allocations during token and resource lookups.
- TextArea
  - Fill the available height when stretched by a parent without an explicit `Height`; `Lines` now only sets the natural height. (Gitee IKV2LQ)
- Windows rendering and Splash
  - Drive the Windows render loop from DWM composition so Spin, Skeleton and other composition animations no longer skip frames. Advance the indeterminate Splash progress per rendered frame.
- Build and NativeAOT
  - Ship `net11.0` assets in Release packages next to net8.0 and net10.0, and support building with SDK 11. The net8 trimming, NativeAOT and compatibility-bridge backends follow the SDK-selected official engines instead of fixed SDK versions. #538
  - Fix Native8 publishing for generated package definitions, and keep packages built before 6.2.14 compatible with the ILLink8 backend and the bridge.

## 6.2.13

`2026-11-06`

📖 [Migration Guide](docs/releases/6.2.13-api-changes.md) · [中文迁移指南](docs/releases/6.2.13-api-changes.zh-CN.md)

- Breaking Changes
  - Dependencies: require Avalonia 12.1.5. Applications pinned to 12.1.4 must upgrade Avalonia before installing AtomUI 6.2.13; see the [migration guide](docs/releases/6.2.13-api-changes.md).
  - Registration: Generated `ControlPackageGroup_*` identities change with the assembly version. Upgrade related packages and Generator together, rebuild consumers and republish trimmed/NativeAOT applications; see the [migration guide](docs/releases/6.2.13-api-changes.md).
- Avalonia and Wayland
  - Upgrade to Avalonia 12.1.5 and retire the Wayland shared-clock compatibility path now fixed upstream; Wayland frame pacing and initial scaling validate their member contracts and log the applied status.
  - Input controls use Avalonia's `TextPresenter` directly now that selection foreground refreshes correctly upstream; `PART_TextPresenter`, the `input` Semantic Part and selection/password behavior are unchanged.
- DataGrid
  - Add `SelectTriggerType="Row"`: clicking anywhere in a row changes selection; in `Extended` mode an ordinary click toggles the row and Shift selects a range. The `SelectIndicator` default and `Cell` semantics are unchanged. #418
  - Keep ElementName sources in editor OneWay binding copies and remove the reflection-based binding construction from the public editing path.
- Select
  - Keep selected values that are hidden by the current filter in multiple mode. #531
- Masonry
  - Fix a permanent layout cycle when the Measure constraint width differs from the final Arrange width and items have width-dependent sizes.
  - Relayout no longer glides existing items; new items still fade in (only within the extended viewport) and removed items still fade out.
- NavMenu and Popup
  - Composite menu and inline submenu opacity as a group so item backgrounds no longer remain visible after the menu background fades out.
- Gallery
  - Keep a spacing between the collapsed sidebar header action and the first navigation item; follow `UniformlyMarginXXS` by default, or set `GalleryShellOptions.CollapsedSidebarHeaderSpacing`. Remove product-side margin workarounds to avoid doubled spacing.
  - Repair Gallery NativeAOT publishing and the performance tool build for Avalonia 12.1.5.

## 6.2.12

`2026-11-04`

📖 [Migration Guide](docs/releases/6.2.12-api-changes.md) · [中文迁移指南](docs/releases/6.2.12-api-changes.zh-CN.md)

- Breaking Changes
  - Motion: Popup-based components use consistent default enter/leave animations. A close request can finish asynchronously; wait for `Closed` before assuming the host is removed, or disable the relevant motion. See the [migration guide](docs/releases/6.2.12-api-changes.md).
  - ComboBox: Empty sources now display an empty indicator by default. Set `IsShowEmptyIndicator="False"` to retain the previous display; see the [migration guide](docs/releases/6.2.12-api-changes.md).
  - DataGrid: In the default `SelectIndicator` mode, ordinary cell clicks preserve selection. Use `SelectTriggerType="Cell"` for cell-driven selection; see the [migration guide](docs/releases/6.2.12-api-changes.md).
  - Registration: Generated `ControlPackageGroup_*` identities change with the assembly version. Upgrade related packages and Generator together, rebuild consumers and republish trimmed/NativeAOT applications; see the [migration guide](docs/releases/6.2.12-api-changes.md).
- Motion
  - Add `OpenMotion`/`CloseMotion` configuration to selector, picker, autocomplete, button and submenu owners, with component-specific direction and origin. Explicit null disables the corresponding direction; direct Popup instances remain unanimated by default.
  - Preserve application Style/binding overrides, isolate default definitions per instance, and release retired popup hosts, forwarding subscriptions and composition resources on replacement, retemplating or detachment.
  - Complete active playback when motion is disabled, and keep overlay and native popup presentation consistent.
- ComboBox and Empty
  - Add customizable empty content, content templates and padding for empty sources and filters without matches, with Gallery examples using the dedicated semantic-part Style.
  - Restore Empty illustrations when reattaching to the visual tree and avoid clearing an existing image while theme resources are temporarily unavailable.
- DataGrid
  - Keep current-cell, focus and editing behavior available while selection is controlled by indicators; retain Ctrl/Shift selection in `Cell` mode.
- DatePicker and TimePicker
  - Restore right-side add-on content templates, icons and Form feedback after moving their bindings into the shared input theme.
- Window
  - Fix rendering failure for Windows borderless topmost windows entering fullscreen, including restoration and window-style lifecycle handling. #528
- Gallery
  - Fix AXAML element-name bindings, include showcase source files at build time, and add the missing range-date separator example.

## 6.2.11

`2026-11-01`

📖 [Migration Guide](docs/releases/6.2.11-api-changes.md) · [中文迁移指南](docs/releases/6.2.11-api-changes.zh-CN.md)

- Breaking Changes
  - FloatButtonGroup: trigger interactions now update `IsOpen` even when it has a local value or binding, and `Clicked`/`Opened`/`Closed` now fire. Review controlled-state handlers; see the [migration guide](docs/releases/6.2.11-api-changes.md). #518
  - DataGrid: field-schema and local-field/descriptor signatures add editability and write-back parameters. Rebuild compiled consumers and explicitly opt writable fields into source-backed editing; see the [migration guide](docs/releases/6.2.11-api-changes.md).
  - Registration: generated `ControlPackageGroup_*` identities change with the assembly version. Upgrade related packages and Generator together, rebuild consumers and republish trimmed/NativeAOT applications; see the [migration guide](docs/releases/6.2.11-api-changes.md).
  - Gallery packaging: replace the removed `EnsureAppImageLauncher.ps1` and external AtomUITools calls with the repository's AppImage, DMG and zip packaging scripts; see the [migration guide](docs/releases/6.2.11-api-changes.md).
- DataGrid
  - Commit cell and whole-row inline edits through `IDataGridEditableSource`; add local-field setters and scalar conversion, validate editable fields, and keep invalid values in edit mode.
  - Support row reordering on writable local sources, show target-row and insertion-position feedback, and fix drag-ghost layout. #519
  - Keep the viewport in place after row reordering so a row dropped at the top is immediately visible. #522
  - Clear obsolete scroll intent when data generations change, clamp offsets after viewport growth, and fix scroll rollback, row-deletion and details-collapse offset errors. #520 #521
  - Fix Shift selection, current-row projection, `ScrollIntoView` and pending keyboard navigation overriding a later pointer selection.
  - Synchronize nested column groups, align frozen group headers, avoid double-counting frozen widths, and resize a right-frozen column from its own left edge.
  - Release row, header and filter-popup bindings when containers are discarded, and recover expanded groups after snapshot-expiry restarts.
- FloatButton
  - Keep hover-triggered menus open while the pointer moves from the trigger to the menu. #516
  - Ignore trigger interactions on disabled groups and synchronize open-state bindings and lifecycle events. #518
- Resource Lifecycle
  - Release global-input and shared-flyout subscriptions when ColorPicker, ButtonSpinner and NavMenu detach from the visual tree. #517
- Localization
  - Cache catalog misses and skip non-enum keys to avoid repeated reflection allocations during resource lookup.
- Registration and Build
  - Materialize TypeMap registrations for supported linked iOS/Android Mono applications, including iOS partial linking.
  - Add an optional `VersionOverride` to the NuGet packaging script while keeping `AtomUIVersion` as the default version source.
- Gallery
  - Build Windows zip, Linux AppImage and macOS DMG artifacts with repository-owned scripts and one shared build stamp.
  - Pin and verify external packaging tools, preserve signing identities, and validate downloads, installer configuration and uploaded artifacts.

## 6.2.10

`2026-10-30`

📖 [Migration Guide](docs/releases/6.2.10-api-changes.md) · [中文迁移指南](docs/releases/6.2.10-api-changes.zh-CN.md)

- Breaking Changes
  - Motion: public motion types move from `AtomUI.MotionScene` to `AtomUI.Animations`; `IMotion`, `MotionSpiritType`, the motion actors (`BaseMotionActor`, `BaseLayoutAwareMotionActor`, `MotionActor`, `LayoutAwareMotionActor`, `IMotionActor`) and the actor-based `Run`/`RunAsync` are removed. `AbstractMotion` becomes abstract with `Build(MotionBuilder, in MotionContext)` and `PlayAsync(Control)`, and its `Duration`/`Easing` defaults now follow theme tokens; see the [6.2.10 migration guide](docs/releases/6.2.10-api-changes.md).
  - Controls: `OpenMotion`/`CloseMotion` on Popup, Flyout, FlyoutHost, ContextMenu and TreeView now use `AtomUI.Animations.AbstractMotion`, and motion template parts are renamed in Badge, Collapse, Expander, Dialog, Drawer, FloatButton, Message, Notification, NavMenu, TreeView, TreeSelect and Transfer themes; see the [6.2.10 migration guide](docs/releases/6.2.10-api-changes.md).
  - Window: `WithAtomUIDefaultOptions()` now prefers `RedirectionSurface` on Windows, so `AcrylicBlur` and `Mica` require configuring `WinUIComposition` first; see the [6.2.10 migration guide](docs/releases/6.2.10-api-changes.md).
  - Registration: generated `ControlPackageGroup_*` identities change with the 6.2.10 assembly version. Upgrade AtomUI packages and the Generator together, rebuild compiled consumers, and republish trimmed/NativeAOT applications; see the [6.2.10 migration guide](docs/releases/6.2.10-api-changes.md).
- Motion
  - Play motions directly on controls with frame-driven, compositor-channel transforms instead of actor wrappers; reversed requests continue from the presented value instead of restarting.
  - Declare show/hide and expand/collapse motion with `Motion.IsVisible`/`Enter`/`Leave` and the new `ContentViewport`, and add `SequenceMotion` and `ParallelMotion`.
  - Limit layout-motion invalidation to the animated viewport and re-arrange only ancestors whose size changed, removing per-frame full-window redraws in submenus, Expander, Collapse and TreeView.
  - Fix opening content briefly exposing its natural height, and preparation re-entrancy that let an earlier request overwrite a newer layout.
- Popup
  - Use the same `BoxShadowsSecondary` shadow for window-type popups as for overlay popups, and keep content at the same distance from the anchor.
  - Let the shadow area of window-type popups pass pointer input to the content below on Windows, X11, Wayland and macOS, including other applications.
- Window
  - Eliminate opposite-edge lag and white flashes during live resize on Windows by preferring `RedirectionSurface`.
  - Restore the active-state left, right and bottom frame borders on Windows 10 under `RedirectionSurface`.
  - Predict the Wayland window scale before the first layout, removing the relayout about 250 ms after startup.
- Dialog and Drawer
  - Composite cached window content while the modal mask or drawer animates, cutting render-thread time per frame by about 70% on the measured Wayland Gallery.
  - Zoom dialogs without a placement target from the panel center.
- NavMenu
  - Drive inline-collapsed width animation from the native clock instead of a 16 ms timer loop.
- Wayland
  - Submit prepared EGL frames with presentation-time pacing by default; opt out with the `AtomUI.Experimental.WaylandFramePacing` AppContext switch.
- DataGrid
  - Open the context menu when right-clicking the blank area of a grid that is not filled by rows.
- Documentation
  - Add Chinese and English design language and theme customization guidelines.

## 6.2.9

`2026-10-25`

📖 [Migration Guide](docs/releases/6.2.9-api-changes.md) · [中文迁移指南](docs/releases/6.2.9-api-changes.zh-CN.md)

- Breaking Changes
  - Registration: generated `ControlPackageGroup_*` identities change with the 6.2.9 assembly version. Upgrade AtomUI packages and the Generator together, rebuild compiled consumers, and republish trimmed/NativeAOT applications; see the [6.2.9 migration guide](docs/releases/6.2.9-api-changes.md).
- Splash
  - Restore the full card shadow and cache the static shadow separately from animated content, preserving card clipping and appearance customization.
- Fonts and Packaging
  - Include `AtomUI.Fonts.AlibabaPuHuiTi` in the standard NuGet release, with the existing PuHuiTi 3.0 Regular font.
  - Allow the first publication of the explicitly marked font package to omit a nonexistent historical baseline only after NuGet confirms that no versions exist; retain ordinary baseline checks for published packages and network failures.
- Documentation
  - Add the Headless and xUnit testing integration guide. #512

## 6.2.8

`2026-10-21`

📖 [Migration Guide](docs/releases/6.2.8-api-changes.md) · [中文迁移指南](docs/releases/6.2.8-api-changes.zh-CN.md)

- Breaking Changes
  - Registration: generated `ControlPackageGroup_*` identities change with the 6.2.8 assembly version. Upgrade AtomUI packages and the Generator together, rebuild compiled consumers, and republish trimmed/NativeAOT applications; see the [6.2.8 migration guide](docs/releases/6.2.8-api-changes.md).
  - Window tokens: adding the Windows 10 frame-border tokens shifts existing generated `WindowTokenKind` and `WindowTokenKey` values. Recompile custom themes and resource consumers, and replace persisted or hard-coded token numbers with named members; see the migration guide.
- DashedBorder
  - Fix crashes during display scaling by updating child clipping before rendering, while preserving rounded clipping and fractional-scale border alignment.
- Window
  - Restore the missing Windows 10 CSD top frame border with active/inactive colors and a one-physical-pixel thickness at high DPI; preserve platform-owned borders on other platforms and window states.
- ImagePreviewer
  - Keep rotation continuous during rapid repeated clicks instead of reversing direction or oscillating.
- TypeMap and Build
  - Default TypeMap publishing to .NET 10 and later stable versions, remove SDK/servicing-version allowlists, and follow the SDK-selected Browser ILLink/WASM toolchain while retaining mapping conversion, ABI and consumed-output checks. #510
  - Allow build tools to roll forward to later runtime majors; use the TypeMap introduction version, 10.0.0, as the minimum tool version.

## 6.2.7

`2026-10-20`

📖 [Migration Guide](docs/releases/6.2.7-api-changes.md) · [中文迁移指南](docs/releases/6.2.7-api-changes.zh-CN.md)

- Breaking Changes
  - Startup: execute `UseAtomUI` application configuration after platform services are ready, before Application construction. Callback side effects and exceptions occur during platform setup rather than during the registration call; see the [6.2.7 migration guide](docs/releases/6.2.7-api-changes.md).
  - Registration: generated registration group identities follow the 6.2.7 assembly version. Upgrade AtomUI packages and the Generator together, rebuild compiled consumers, and republish trimmed/NativeAOT applications; see the migration guide.
  - Theme resources: AtomUI defaults now resolve before resources in independent application Style children. Move intentional global same-key overrides from `Style.Resources` to `Application.Resources`; ordinary setters and local scopes keep their precedence. See the migration guide.
- Theme and Localization
  - Keep AtomUI window decorations when FluentTheme is declared in App.axaml, and preserve language resources when AXAML replaces Application.Resources. #506 #507
  - Preserve explicit application overrides and existing merged-dictionary order; keep theme/language providers stable through changes and clean partial ownership failures.
  - Add the developer guide for integrating AtomUI with other frameworks' themes.
- Startup and Core
  - Prevent ordinary module configuration that indirectly creates an AvaloniaObject from creating the Dispatcher before platform initialization and causing persistent animation/timer stalls.
  - Preserve background theme preparation, per-Application configuration isolation and AtomUI commit before Initialize; add an on-demand native process acceptance entry for startup ordering and steady-state timer behavior.
- Controls and Motion
  - Commit parent-template IconButton and ToggleIconButton appearance immediately, including Tag close-button foreground, while preserving subsequent transitions across remounts and template replacement.
  - Commit the initial state of ToggleSwitch, Segmented, TabControl, TabStrip, RadioButton, ListBox, ListView, ComboBox, Carousel, Pagination, Breadcrumb and icon buttons directly instead of replaying selection, size or appearance transitions on first display, remount and template reapplication; later user-driven changes keep their normal duration and easing.
  - Center ToggleSwitch default text by the actual glyph outline, including font fallback and shaping offsets.

## 6.2.6

`2026-10-19`

📖 [Migration Guide](docs/releases/6.2.6-api-changes.md) · [中文迁移指南](docs/releases/6.2.6-api-changes.zh-CN.md)

- Breaking Changes
  - Startup and Theme: move AtomUI configuration to `AppBuilder.UseAtomUI`, require generated application startup hookup, replace the legacy Extras Splash with the framework-managed `AtomUI.Controls` Splash, introduce staged package loading and generated compiled-theme registration, and advance the startup package manifest to version 2. Applications and generated consumers must follow the [6.2.6 API migration guide](docs/releases/6.2.6-api-changes.md).
  - Registration: generated `ControlPackageGroup_*` type names change with the 6.2.6 assembly identity in six control packages, and the font packages now join the registration pipeline. Upgrade AtomUI packages and the Generator together, rebuild compiled consumers and republish trimmed/NativeAOT applications; see the migration guide.
  - Dependencies: require Avalonia 12.1.4. Applications pinned to 12.1.3 must upgrade Avalonia before installing AtomUI 6.2.6; see the migration guide.
- Startup and Core
  - Reduce startup work, allocations and theme/resource initialization cost through staged registration, lazy theme compilation and generated registration.
  - Fix Splash handoff after the main window's first rendered batch and share the Wayland dispatcher clock to prevent animation timing stalls.
  - Update the Wayland compatibility path for Avalonia 12.1.4 by validating the dispatcher backend and clock structure rather than a hard-coded assembly version.
  - Isolate Avalonia Grid measurement scratch to prevent retained Grids from keeping closed dialogs alive; automatically skip the compatibility path when upstream measurement cleanup is detected.
- Cascader
  - Align keyboard navigation with Ant Design and fix search focus routing. #502
- NumericUpDown, Skeleton and Window
  - Fix clear-button hit testing and square step-button layout in NumericUpDown.
  - Drive Skeleton shimmer through styles and observe asynchronous animation failures.
  - Fix `TitleBarFrameBackground` updates.
- Dialog, ImagePreviewer and SplitView
  - Fix Dialog overlay natural-size restoration, independent axis state and scale offsets. #499
  - Unify ImagePreviewer zoom transforms and correct layout checks.
  - Correct SplitView motion-property and scrollbar owner registration.
- Controls and Gallery
  - Correct owner registration for styled properties and routed events across shared and desktop controls.
  - Fix TreeView `ItemsSource` replay exposing transient selection, checked-state and Form value changes, which caused duplicate TreeSelect Form notifications; preserve consecutive edits and nested source replacements, and remap equal-valued nodes to their new instances.
  - Fix intermittent missing Gallery code highlighting caused by concurrent access to TextMate tokenization state.
  - Reuse Gallery route configuration and defer command/timer creation to reduce startup overhead.
- Build and Dependencies
  - Add `buildTransitive/AtomUI.CompiledThemes.targets` and the Avalonia assemblies the compiled-theme build task loads from `tools/net10.0`; the font packages now ship the registration payload.
  - Upgrade the supported Avalonia dependency and package-consumer fixtures to 12.1.4.

## 6.2.5

`2026-10-10`

📖 [Migration Guide](docs/releases/6.2.5-api-changes.md) · [中文迁移指南](docs/releases/6.2.5-api-changes.zh-CN.md)

- Breaking Changes
  - Registration: version-specific public `ControlPackageGroup_*` types change in six control packages. Upgrade AtomUI packages together, rebuild compiled consumers and republish trimmed/NativeAOT applications; see the [6.2.5 API migration guide](docs/releases/6.2.5-api-changes.md).
- Window
  - Fix the content background failing to update when the application theme changes, while preserving transparency behavior and explicit fallback backgrounds. #496

## 6.2.4

`2026-10-07`

📖 [Migration Guide](docs/releases/6.2.4-api-changes.md) · [中文迁移指南](docs/releases/6.2.4-api-changes.zh-CN.md)

- Breaking Changes
  - TimePicker and RangeTimePicker: enable `IsNeedConfirm` by default, use the 24-hour clock and make ordinary scrolling browse without selection. Configure individual modes explicitly and review changed submission/Now timing; review the [6.2.4 API migration guide](docs/releases/6.2.4-api-changes.md).
  - TimePicker themes: update column sizing, item padding and cyclic scrolling templates; review custom themes and scroll assumptions against the migration guide.
  - Packaging and registration: restore Release `net8.0` alongside `net10.0` and add .NET 8 trimming/AOT build assets. Upgrade AtomUI packages together, rebuild precompiled consumers and republish trimmed/AOT applications; see the migration guide for build prerequisites and platform limits.
- TimePicker
  - Separate committed values, candidates and hover previews; apply valid candidates consistently on explicit confirmation or on close/focus loss when confirmation is disabled.
  - Add `IsChangeOnScroll`, keep cyclic hour/minute/second selections centered, and prevent column focus scrolling from moving the surrounding page.
  - Fix invalid text, external updates, range endpoint switching and repeated confirmation in pinned popups; align Gallery examples with committed-value feedback.
- ColorPicker
  - Add optional `IsNeedConfirm` to ColorPicker and GradientColorPicker, with localized confirmation and cancellation actions.
  - Keep draft edits and clearing cancellable, isolate gradient drafts, and commit valid input once while preserving the existing default synchronization mode.
- NativeAOT, Build and Packaging
  - Use the .NET 8 compatibility dependency backend only for .NET 8 targets; modern targets use the matching official TypeMap engine, with automatic input conversion for supported precompiled .NET 8 packages.
  - Consolidate tooling in AtomUI.Toolchain, validate package framework/content contracts, and keep tool runtime files out of application output.
  - Fix clean/parallel builds of test projects without Generator references and prevent re-export of imported localization catalogs.
- Gallery
  - Fix fractional-scale ShowCase layout loops that hide Form labels and start DateViewer deferred examples with one materialized item.

## 6.2.3

`2026-10-05`

📖 [Migration Guide](docs/releases/6.2.3-api-changes.md) · [中文迁移指南](docs/releases/6.2.3-api-changes.zh-CN.md)

- Breaking Changes
  - Calendar: replace `CalendarCellType` with `DateViewerCellType` and make `CalendarCellContext` inherit `DateViewerCellContext`; rebuild custom cell contexts and templates. See the [6.2.3 API migration guide](docs/releases/6.2.3-api-changes.md).
  - DatePicker: remove the public legacy `CalendarView` types, move and seal `DateSelectedEventArgs`, and seal `ChoosingStatusEventArgs`; migrate to the shared viewer contracts described in the guide.
  - Theme and Tokens: replace legacy date-panel templates and Semantic Part targets, remove obsolete DatePicker token keys, rename `RangeCalendarSpacing` to `RangePanelSpacing`, and change generated Calendar/DatePicker token enum values. Rebuild custom themes and use named token members; see the migration guide.
  - Registration: version-specific generated `ControlPackageGroup_*` identities change in six control packages; rebuild generated-registration consumers and republish trimmed/NativeAOT applications. See the migration guide.
- DateViewer, Calendar and DatePicker
  - Add standalone DateViewer and RangeDateViewer with Date, Week, Month, Quarter and Year selection, Compact/Content presentation, typed templates, atomic ranges and Semantic Part styles.
  - Share date panels across Calendar, LunarCalendar and DatePicker, preserving Calendar business headers, lunar content and range bars.
  - Improve date-panel geometry, Today/focus visuals, week formatting and language switching; align range highlights and endpoint corners.
  - Fix RangeDatePicker endpoint rotation, popup anchoring, reverse hover previews and partial confirmation across close/reopen; keep reusable confirm and time controls interactive.
- Input and Window Lifecycle
  - Prevent cross-window pointer input from changing Rate, Slider, TimePicker, ButtonSpinner, ToolTip and TreeView drag state; release transient state safely on disable, detach and window close.
  - Remove inherited dividers from CandidateList, Select and Cascader dropdown items.
- Watermark and Layout
  - Fix localized Watermark glyph resources, owner attachment and theme/language updates; skip invalid or fully clipped tiles without changing rotation, stagger or mirror phases.
  - Correct final-bounds geometry for Rate, ToggleSwitch, Segmented, Skeleton, ColorBlock and popup shadow/arrow layouts, including margins and scaling.
- Gallery and Generator
  - Add localized DateViewer examples and Semantic Part previews.
  - Fix deferred ShowCase materialization and placeholder visuals; improve zoomed content bounds, overlays and hit testing while preserving scrolling.
  - Cache generated registration descriptors to reduce startup work without changing registration contracts.

## 6.2.2

`2026-09-30`

📖 [Migration Guide](docs/releases/6.2.2-api-changes.md) · [中文迁移指南](docs/releases/6.2.2-api-changes.zh-CN.md)

- Breaking Changes
  - Packaging: product packages now ship only `lib/net10.0`; applications and libraries targeting `net8.0` must move to `net10.0` and use a .NET 10 SDK. See the [6.2.2 API migration guide](docs/releases/6.2.2-api-changes.md).
  - Registration and Theme: replace the Unit/Plan/Sidecar AOT registration ABI with generated TypeMaps and remove the old registration, single-theme provider and asset-schema contracts. Third-party control packages must rebuild with the v6.2.2 generator; see the migration guide.
  - Build and platform metadata: retire `AtomUI.LinkedRegistration*` assets and custom theme-platform metadata in favor of `AtomUI.Registration.targets` and standard platform attributes. Custom build imports and theme authors must migrate as described in the guide.
  - Generated tokens and desktop registration: remove token-key types for controls without an own token and `UseAllDesktopControls()`; DataGrid and WindowTitleBar token enum numbers change. Rebuild integrations and use `UseDesktopControls()` and named token members; see the migration guide.
- DataGrid
  - Add top and bottom pagination extra content and templates, plus `IsShowPageSizeSelector` for page-size selector visibility.
- Button, WindowTitleBar and Steps
  - Restore the Button keyboard focus ring and align WindowTitleBar AddOn/caption geometry.
  - Fix Steps natural-size measurement while preserving connector lines.
- Flyout, FloatButton and RibbonBadge
  - Support keyboard-triggered Flyout and FloatButton group expansion and collapse.
  - Fix RibbonBadge corner rendering coordinates.
- Dialog, Motion and Gallery
  - Move Dialog overlay motion to the compositor and unify zoom state.
  - Add Gallery showcase zoom and DataGrid pagination examples; update Badge examples and Gallery branding.
- NativeAOT, Build and Dependencies
  - Replace linked registration and trimming with the TypeMap pipeline, improve reflection trimming and reduce generated Token descriptor size.
  - Keep desktop trimmed and NativeAOT publishing compatible with later .NET 10 patch toolchains while retaining the pinned Browser toolchain.
  - Upgrade Avalonia to 12.1.3.

## 6.2.1

`2026-09-22`

📖 [Migration Guide](docs/releases/6.2.1-api-changes.md) · [中文迁移指南](docs/releases/6.2.1-api-changes.zh-CN.md)

- Breaking Changes
  - Pagination: reduce the fixed navigation container and Semantic Part marker pool from 11 to 9 while aligning the visible page window and jump behavior with Ant Design. Snapshot, automation or theme tooling that depends on the previous count must update; see the [6.2.1 API change examples](docs/releases/6.2.1-api-changes.md).
- Pagination
  - Add interactive previous/next jump items with pointer and Enter-key activation, localized automation names, five-page default jumps and three-page jumps when `IsShowLessItems=true`.
  - Add `IsShowLessItems` and `IsShowPrevNextJumpers`, and preserve hover/focus transitions by reusing stable navigation containers during page-window updates.
  - Add `SizeChangerTemplate` and `PaginationSizeChangerContext` so applications can replace the default page-size ComboBox without taking ownership of Pagination state or breaking TwoWay bindings.
- Menu
  - Prevent keyboard navigation from opening an empty submenu on leaf items, and reconcile pinned or dynamically populated submenu state after collection changes.
- Steps
  - Fix vertical subtitle overlap and align Inline hover backgrounds and Panel clipping with the selected Steps type.
- Message and Notification
  - Keep cross-manager feedback stacking deterministic by reactivating a window feedback layer when its manager becomes active.
- Gallery
  - Fix the login Form options-row layout.
  - Keep the ColorPicker Semantic Part trigger fully visible above its pinned popup and add the Pagination custom size-changer example.

## 6.2.0

`2026-09-18`

📖 [Migration Guide](docs/releases/6.2.0-api-changes.md) · [中文迁移指南](docs/releases/6.2.0-api-changes.zh-CN.md)

- Breaking Changes
  - SearchEdit: rename the public `SearchEditButtonStyle` enum to `SearchButtonType`. `SearchButtonStyle` keeps its name and values; update the enum type in C# and XAML integrations. See [6.2.0 API change examples](docs/releases/6.2.0-api-changes.md).
  - OtpLineEdit: remove `SeparatorInterval`. `Separator` now renders between every adjacent cell; use `SeparatorTemplate` and `OtpLineEditToken.CellGap` for customization. See the migration guide.
  - Button: remove `CustomBackground` and use the standard `Background` and `BorderBrush` properties. See the migration guide.
  - ProgressBar: remove the protected `AbstractGeneralProgressBar.DrawIndicatorBar` helper; custom derived controls must own their drawing path or use template/Semantic Part styling.
  - Separator: remove `AbstractSeparator.DashStyle` and `DotStyle`; use `SeparatorRail.DashStyle` and `SeparatorRail.DotStyle` for standard dash definitions.
  - Theme manager: add `IThemeManager.SemanticParts` for the Semantic Part registry. Custom implementations must add the property; the built-in `ThemeManager` needs no change. See the migration guide.
  - Notification: remove the legacy eight-parameter constructor and the `CardExpiredPollingInterval` / `CleanupPollingInterval` properties; the lifetime scheduler is now the only expiration coordinator.
  - Notification managers: add `IMessageManager.DestroyAll()` and `INotificationManager.DestroyAll()`; custom implementations must add these methods.
  - Transfer: change the protected `BuildSourcePanelSource` and `BuildTargetPanelSource` return types to `IReadOnlyList<IItemKey>?`; custom derived controls must update overrides and callers.
  - Notification tokens: remove `NotificationMarginBottom`, `NotificationContentMargin`, and `HeaderMargin`; generated token enum values follow the current declarations.
- Semantic Parts and Gallery
  - Add generated Semantic Part contracts and dedicated style entry points across the control families, including input, navigation, data display, feedback and layout controls.
  - Add Gallery previews and cross-visual-root highlighting for popups, dialogs, drawers, tours and image previews, with owner-scoped styling and corrected localization catalogs.
  - Add semantic examples for ComboBox, Splash, GroupBox, Expander, DataGrid, Menu, TabControl, TabStrip, NumericUpDown and related controls.
  - Fix a queued sticky-tab elevation update racing template teardown and dereferencing released visual parts.
- Popup, Dialog and Theme
  - Fix pinned overlay ownership, cross-window popup routing, semantic scope tracking and root surface customization across Dialog, Drawer, PopupConfirm, Menu and picker controls.
  - Fix theme source namespace drift and keep Semantic Part preview contracts in the public `AtomUI.Theme` namespace.
- Async, Motion and Caching
  - Prevent duplicate concurrent async expand/search loads, classify explicit cancellation correctly, and close completion-publication races in the bounded theme cache.
  - Improve feedback stacking, masonry motion, segmented selection transitions and hidden-control shutdown behavior.
- Localization, Build and AOT
  - Align generated design-token enums with the current source declarations; adding or renaming token properties is part of the v6.2.0 API surface.
  - Restore canonical XLIFF ordering and Portuguese (Brazil) catalog coverage across the Gallery.
  - Add release API and package-layout validation against the previous NuGet release and use content-addressed repository task tooling to avoid stale MSBuild assemblies.
  - Keep linked registration, trimming and NativeAOT Gallery validation paths aligned with the expanded semantic control surface.

## 6.1.9

`2026-09-11`

📖 [Migration Guide](docs/releases/6.1.9-api-changes.md) · [中文迁移指南](docs/releases/6.1.9-api-changes.zh-CN.md)

- Breaking Changes
  - Build: AtomUI MSBuild tasks now run through the SDK compiler adapter in single-use .NET processes instead of loading `AtomUI.Build.Tasks` in-process from a shadow copy. The build tools ship as `net10.0` assemblies, so consuming projects must build with the .NET 10 SDK; the previous in-process entry points and shadow-directory layout are removed. Product target frameworks are unchanged. See [6.1.9 API change examples](docs/releases/6.1.9-api-changes.md).
- DataGrid
  - Fix single-row selection needing a second click when switching between rows. #461
  - Fix recycled cells leaking sort state after sorting. #462
  - Fix dynamically changing the right frozen column count not taking effect.
- Motion, Collapse, Expander and NavMenu
  - Unify content expand/collapse motion over a shared animator: full-height and opacity interpolation, stable content clipping, reversal continuity and a single execution owner with one clock. Fix accordion flicker and jitter during expand/collapse and rapid branch switching.
- Window and ImagePreviewer
  - Fix a crash caused by mounting the fullscreen title-bar logo twice.
  - Fix ImagePreviewer title-bar buttons not being clickable, and align the Windows title-bar AddOn button and toggle geometry with managed caption buttons while keeping Linux/macOS visuals.
- Avatar and Image Loading
  - Support safe local SVG resources with duplicate ids through the new `SvgConformanceMode` option: `Compatible` (default) tolerates duplicate ids, while `Strict` rejects them as `InvalidImageData`.
  - Fix Avatar text centering for short, boundary-width and long labels by moving text measurement, downscaling and centering into the template.
- BorderBeam
  - Add the `Count` property to draw multiple equidistant beams from one animation clock and presenter.
  - Fix the default border geometry so the beam hugs the content boundary when `Outset` is not set.
  - Add Gallery examples for multiple beams, hover-triggered beams and custom containers.

## 6.1.8

`2026-09-08`

📖 [Migration Guide](docs/releases/6.1.8-api-changes.md) · [中文迁移指南](docs/releases/6.1.8-api-changes.zh-CN.md)

- Breaking Changes
  - DataGrid: replace collection-backed `ItemsSource` and mutable collection-view state with the range-based `IDataGridSource`, immutable `DataGridQuery`, `DataGridSelectionState` and `CurrentRowKey` contracts. Local collections must be wrapped with `DataGridLocalSource<T>`; remote sources implement `IDataGridSource`. Columns now bind query behavior through `FieldId` and source schema instead of member-path sorting/filtering APIs.
  - Image Loading: replace `ImageLoadSource` and its factories with the closed `ImageSource` hierarchy; split `ImageCacheMode` into `ImageCacheReadPolicy` and `ImageCacheStoragePolicy`; and replace cache-source result reporting with `ImageLoadOrigin`, `ImageSourceValidation` and content identity.
  - Theme: concrete `[ControlDesignToken]` types must now be sealed. Shared inheritance must use explicitly marked abstract token layers; `ColorPickerToken` is now sealed and can no longer be subclassed. See [6.1.8 API change examples](docs/releases/6.1.8-api-changes.md).
- DataGrid
  - Add immutable query, page, group-expansion and declarative selection state over range-based local or remote sources, including bounded viewport loading, cancellation, snapshot validation and remote-capability interfaces. #455
  - Preserve selected-row styling when sorting, and reset viewport range and automatic row-height estimates correctly when data changes. #454 #457
- Image Loading and ImagePreviewer
  - Add a closed, strongly typed image-source model with source validation, content-addressed caching, independent cache read/storage policies and safer borrowed-image ownership.
  - Add `ImageSwitchMode.Immediate` and `WaitForLoaded`, and fix rapid preview switching so stale loads cannot replace the current image. #450
- Window and Navigation
  - Add `Window.IsTitleVisible`, improve live title-bar logo fallback behavior and extend the Gallery title-bar examples. #451
  - Make NavMenu pointer and keyboard activation ordering deterministic, protect reentrant selection changes and restore pressed-state visuals and motion easing. #452
- Select Family
  - Fix multiple-selection prefix spacing in Select, TreeSelect and Cascader, and align empty-result indicators across Select, AutoComplete and Mentions.
- NativeAOT, Browser Gallery and Build
  - Preserve cross-project and binary-only linked-registration closure for trimmed and NativeAOT applications. #453
  - Keep native WebAssembly linking enabled for ordinary Browser Gallery builds so SkiaSharp native assets are present at runtime.
  - Fix NuGet release artifact upload paths, standardize canonical XLIFF output on one trailing LF, and add automatic VSTest temporary-directory cleanup without collecting crash dumps.
- Gallery, Dependencies and Platform
  - Reduce ShowCase masonry flicker while resizing.
  - Upgrade Avalonia to `12.1.2` and simplify platform-specific project wiring.

## 6.1.7

`2026-09-02`

- DataGrid
  - Fix the top-left corner header so DataGrid no longer renders an extra column-header separator beside row headers when grid lines and frozen columns are enabled.
- TextBox
  - Fix `SizeType=Small` and custom-height TextBox layout so the input frame follows the expected shared size token or local height.
- Button and Browser Gallery
  - Use the shared Button, DropdownButton and IconButton theme assets in browser-hosted desktop controls instead of Browser-only override copies, keeping Button family visuals consistent across targets.
- Documentation
  - Refresh README sponsor acknowledgements.

## 6.1.6

`2026-08-29`

📖 [Migration Guide](docs/releases/6.1.6-api-changes.md) · [中文迁移指南](docs/releases/6.1.6-api-changes.zh-CN.md)

- Breaking Changes
  - Avatar: move `Avatar` and `AbstractAvatar` to `AtomUI.Controls`; replace `Src` and `BitmapSrc` with typed `Source`, `FallbackSource` and `RequestOptions`; internalize `TextRenderTransform`; and move generated Avatar token APIs to `AtomUI.Controls.DesignTokens`. `CardMetaContent.Avatar` now uses the base-controls Avatar type.
  - ImagePreviewer: replace `Source`, `Sources`, `FallbackSource`, `MaxConcurrentLoads` and the preview-specific source/loader contracts with `ItemsSource` containing immutable `ImagePreviewItem` values backed by `ImageLoadSource`. Configure concurrency through application-level `UseImageLoading`, and update title resolvers to accept `in ImagePreviewTitleResolveContext` and read `context.Item`.
  - Input controls: `LineEdit` no longer derives from AtomUI `TextBox`; `LineEdit`, `TextBox` and `TextArea` now share the public `AbstractTextInput` base. `OtpLineEditCell` and its generated cell-token surface are internal; configure OTP appearance through `OtpLineEdit` and the shared input-frame contract. See [6.1.6 API change examples](docs/releases/6.1.6-api-changes.md).
- Image Loading, Avatar and ImagePreviewer
  - Add an application-scoped image-loading pipeline with `AsyncImage`, typed URI/file/asset/storage/bytes/stream/image sources, request options, load state, progress and error events, bounded concurrency, priorities and encoded/decoded caching.
  - Add secure network SVG loading with redirect, response-size, image-dimension and credential-forwarding controls, and harden cancellation, cache ownership and attach/detach lifecycle behavior.
  - Migrate Avatar and ImagePreviewer to the unified pipeline, including thumbnail/fallback sources, reload support, cover/current load state, immutable preview items and stable title metadata.
- Input Controls and Form
  - Establish `AbstractTextInput` and `InputControlFrame` as the shared validation, status, size, variant, add-on and feedback architecture for TextBox, TextArea, LineEdit and OTP inputs.
  - Keep TextBox frame width stable while editing and preserve validation feedback subscriptions across template and lifecycle changes.
- Steps, Masonry and Navigation
  - Add the Steps `Panel` type with Filled and Outlined variants, tokenized surfaces and responsive layout behavior.
  - Add Masonry `StableColumns` and `Reflow` layout strategies, using stable columns by default while preventing decode/layout feedback loops and restoring final-width measurement and loading skeleton layout.
  - Restore TreeView node bindings after visual-tree reattachment, preserve NavMenu selection when transient popup state closes, and remeasure ToggleSwitch content after language changes.
- TabControl and TabStrip
  - Fix overflow-tab closing to honor effective `IsClosable`, route requests through the owner close workflow, preserve the source tab and menu item when closing is rejected or canceled, and keep `Closing`/`Closed`, selection and collection semantics consistent for `Items` and `ItemsSource`.
- Window and Platform
  - Add public `WindowTitleBarButton` and `WindowTitleBarToggleButton` controls for title-bar add-ons.
  - Fix Windows live-resize composition fallback alignment and macOS caption-button placement after screen recording or display-geometry changes.
- Motion, Popup and Lifecycle
  - Pause recurring animations, timers and visual work while controls are effectively hidden, then resume from current state when they become visible.
- Build, Packaging and Localization
  - Load MSBuild tasks from content-keyed shadow copies to prevent stale task assemblies and dependency collisions across repeated builds.
  - Move managed build outputs to `.artifacts` and hide language-pack implementation files from consumer project trees.

## 6.1.5

`2026-08-21`

- Dialog, Drawer and MessageBox
  - Add `Dialog.IsMaskClosable` (default `true`) and `MessageBoxOptions.IsMaskClosable` to control whether pressing the modal mask closes the dialog. `IsClosable` continues to gate only the header close button; with `IsMaskClosable=false`, mask presses are ignored.
  - Keep Popup, Flyout, MenuFlyout, ToolTip, ContextMenu and popup-bearing controls inside Dialog or Window Drawer content in the owning Window `TopLevel`, above modal content and below normal light-dismiss handling, including DataGrid filter popups.
  - Center directly instantiated Dialogs by default, matching `DialogOptions` and static Dialog APIs while preserving explicit `Custom` anchors and offsets.
  - Keep the complete Dialog surface content attached through close motion so text, inputs, footer actions and shadows animate and tear down together.
- Popup
  - Add optional `Popup.SurfaceBackground` with a `null` default. A non-null brush opts into a host-owned surface, while built-in Flyout, ToolTip, ContextMenu, selector, picker, menu, Tour and ColorPicker families keep their existing content-owned surfaces without duplicate frame fills.
- ToolTip
  - Add `TextWrapping` (default `Wrap`) and `TextTrimming` attached properties so long tip text wraps within `ToolTipMaxWidth` instead of being clipped.
  - Allow a `ToolTip` instance used as `Tip` to override host presentation properties; presentation properties set on the instance take precedence and unset ones fall back to the host.
  - Treat `IsOpen` as a declarative desired-open state and reconcile it with tip readiness and host attachment instead of edge-triggered open-on-set behavior.
- Window and WindowTitleBar
  - Unify title-bar host behavior and CSD geometry across logical-tree title bars; content-area title bars receive caption, drag and double-click behavior without owning size hints.
  - Preserve `WindowDecorations.Full` when the AtomUI title bar is hidden, hiding only the drawn title-bar visual and avoiding a title-bar-height blank band.
- Candidate interaction
  - Unify pointer and keyboard candidate navigation for Select, AutoComplete, ComboBox, Cascader and Mentions so the highlighted item and `Enter` commit target stay consistent; pointer movement remains non-committing.
- NativeAOT and Build
  - Canonicalize linked-registration Sidecar inputs by assembly identity and contract hash, prefer formal project or package Sidecars over metadata extraction, and report conflicting manifests instead of feeding duplicate registration plans into linked builds.
  - Run linked-registration, localization and theme-asset MSBuild tasks in isolated .NET task hosts to avoid task dependency and load-context conflicts across builds.

## 6.1.4

`2026-08-18`

📖 [Migration Guide](docs/releases/6.1.4-api-changes.md) · [中文迁移指南](docs/releases/6.1.4-api-changes.zh-CN.md)

- Breaking Changes
  - SearchEdit: replace `SearchButtonClick` with `SearchRequested`. Migrate handlers to `SearchRequestedEventArgs`, which exposes the query snapshot and `Button` / `EnterKey` trigger; Enter now requests a search by default and can be disabled with `IsSearchOnEnterEnabled=false`.
  - Localization: remove `ContractVersion` from `LanguageCatalogAttribute`, `LanguageCatalogDescriptor` and `TranslationBundleDescriptor`, including the descriptor constructor arguments; remove `AtomUILanguageContractVersion` and `AtomUIRequireVerifiedLanguageContract`; and replace the custom build-task path override `AtomUILocalizationBuildTasksAssembly` with `AtomUIBuildTasksAssembly`. Custom catalogs and language packages must use stable catalog keys and source fingerprints, then rebuild against 6.1.4. See [6.1.4 API change examples](docs/releases/6.1.4-api-changes.md).
- AOT, Generator and Build
  - Add compile-time linked registration for trimmed, NativeAOT and WebAssembly AOT applications. AtomUI now generates a static registration plan from C# and AXAML usage, preserves required control-package resources and uses bounded package-level fallbacks without runtime assembly scanning.
  - Add build-generated linked-registration sidecars and package manifests, keep publish analyzers out of ordinary builds, avoid implicit publish work in Gallery builds and reduce duplicate generated descriptor factories.
  - Add `ControlPackageRegistrationEntryAttribute` and package-granularity registration for third-party control packages, with opt-in directory granularity for independently trimmable control families.
  - Centralize the NuGet release manifest, include `AtomUI.Desktop.Controls.Extras` in extension package build, pack and artifact verification, and skip theme-asset generation when a project has no AXAML inputs.
- Window and Navigation
  - Add `Window.IsMinimizeCaptionButtonVisible` and `IsMaximizeCaptionButtonVisible`, completing independent visibility controls for minimize, maximize, close, fullscreen and pin caption buttons while keeping platform capabilities and window state authoritative.
  - Fix the Wayland startup title-bar flash, avoid retaining the complete Ant Design icon catalog in trimmed Window applications, and add tokenized spacing between the title-bar logo and left add-on.
  - Add configurable collapsed NavMenu tooltips with node-level content, header fallback, placement and delay controls.
  - Preserve `TabControl.HeaderTemplate` and `CardTabStrip.ItemTemplate` rendering when tab headers move into overflow menus. #430
- Data Entry and DataGrid
  - Unify pointer hover and keyboard navigation around one active Select candidate so the highlighted item and Enter commit target remain consistent across Single, Multiple and Tags modes.
  - Fix non-editable ComboBox keyboard focus after reopening so consecutive Down and Enter selections continue to update the selected item. #428
  - Fix DataGrid star columns when `ItemsSource` is empty by resolving widths from the active finite header viewport.
- Gallery
  - Add responsive content breakpoints, metadata layout and sidebar collapse behavior to the desktop and browser Gallery shells.
  - Add real-time Icon Gallery filtering and one-click icon-name copy with localized success or failure feedback.

## 6.1.3

`2026-08-08`

📖 [Migration Guide](docs/releases/6.1.3-api-changes.md) · [中文迁移指南](docs/releases/6.1.3-api-changes.zh-CN.md)

- Breaking Changes
  - Theme: custom theme and control packages must migrate from manually maintained token/theme registration to generated control-package descriptors and `Themes/**/*.axaml` asset manifests registered through `Application.UseAtomUI(...)` before the theme schema freezes. Replace string algorithm IDs in theme builders, attributes, descriptors and state with `ThemeAlgorithm` enum values.
  - Localization: replace the removed `LanguageCode`, `LanguageVariant`, language provider/pool and ThemeManager language registration APIs with `LanguageTag`, catalog enums, XLIFF 2.1 resources, `UseLanguages()` and generated module registration. Catalog enum member names and XLIFF unit IDs are now the stable contract identity; applications and static language packages must be rebuilt together and must not mix the former numeric-ID catalogs with key-based catalogs.
  - Upload: remove `Upload.IsOpenFileDialogOnClick` in favor of `UploadDropZone.IsOpenFileDialogOnClick` and `SourceKind`; replace `Upload.Accepts` with `AllowedFileTypes`; remove the old drop events and URI-only file contract; and migrate custom integrations to the typed source, input-batch, admission and completion contracts with `Files` as the single state owner.
  - Timeline: add horizontal `Orientation`, replace `TimelineMode.Left` / `Right` with logical `Start` / `End`, and rename `IndicatorLeftModeMargin` / `IndicatorRightModeMargin` to `IndicatorStartModeMargin` / `IndicatorEndModeMargin`.
  - Tag: replace `IsBordered` with `TagVariant` (`Filled`, `Solid` or `Outlined`), and use the new `CheckableTag` / `CheckableTagGroup` selection APIs for checkable tag scenarios.
  - Separator: change `SizeType` from `SizeType` to `CustomizableSizeType` and implement `ICustomizableSizeTypeAware`; `Custom` spacing is owned by the control instance or its containing style. See [6.1.3 API change examples](docs/releases/6.1.3-api-changes.md) for migration guidance.
- Calendar and DatePicker
  - Add the new Calendar control with date, month and year views, Mini and Fullscreen densities, custom headers and cells, week-number display, notices, range bars, disabled-date composition, keyboard navigation and automation support.
  - Add switchable DatePicker modes and `MinDate` / `MaxDate` constraints.
- Localization, Generator and Build
  - Replace runtime language providers with generated XLIFF 2.1 catalogs, strongly typed resource extensions, application bootstrap code and immutable language snapshots while preserving existing `{atom:XxxLangResource Key}` XAML usage.
  - Add static language-package build contracts, generated registration for active and dormant modules, verified and deferred package manifests, partial overrides, catalog validation and NativeAOT-safe registration without runtime assembly scanning or XLIFF parsing.
  - Add official Portuguese (Brazil) (`pt-BR`) packages for AtomUI modules and language switching in the Gallery.
- Theme
  - Compile theme definitions and generated control-theme manifests into complete immutable root and scoped snapshots, publish changes atomically, and cache equivalent definitions by normalized content digest.
  - Align Ant Design token semantics, complete control token snapshots and composite input states, including generated exact control identities, resource keys and effective Global/Own token access.
- Upload
  - Rebuild picker, directory picker, drag-and-drop and programmatic input around one cross-platform admission pipeline with typed file-source ownership, serialized batches and deterministic terminal states.
  - Add directory policies, traversal limits, count-overflow policy, snapshot error reporting and consistent `IsMultipleEnabled` behavior across picker and drop input.
  - Harden replacement, cancellation, cleanup and upload progress finalization so accepted sources remain valid until execution exits and updates stop after terminal status.
- Navigation and Selection Controls
  - Add `Menu.IsScrollEnabled` for scrollable popup menus.
  - Add hierarchical NavMenu composition, collapsible sidebar headers, improved inline-collapsed presentation and stale-selection cleanup when items are replaced.
  - Add vertical and round Segmented variants, keyboard navigation and dynamic option loading.
  - Add vertical OptionButtonGroup layout and horizontal Timeline layouts with logical Start/End/Alternate placement.
- Data Entry, Display and General Controls
  - Add Tag Filled/Solid/Outlined variants, preset/status/custom color handling, CheckableTag and single/multiple-selection CheckableTagGroup.
  - Add multi-handle Slider values with per-handle disabled state.
  - Add Button `IconWidth` and `IconHeight`, and Steps `ItemHeaderForeground`, `ItemSubHeaderForeground` and `ItemRailBackground` semantic styling properties.
  - Improve TextBox and TextArea OverflowTip decisions with text viewport metrics, restore Separator preset spacing, and add a Gallery form-in-Drawer example.
  - Add LunarCalendar with lunar date projection, solar terms, traditional festivals, holiday/workday markers and configurable weekend highlighting.
- Window, DataGrid, Gallery and Dependencies
  - Add the Window title-bar add-on facade and route ImagePreviewer toolbar requests correctly from client-side decoration overlays.
  - Fix DataGrid row-reorder reset crashes, collection moves and reorder lifecycle handling, while reducing allocations in the reorder path.
  - Include the Gallery Developer Tools runtime dependencies required by packaged builds.
  - Upgrade Avalonia from `12.1.0` to `12.1.1`; this patch dependency upgrade does not require AtomUI source migration.

## 6.1.2

`2026-07-27`

- Theme and Gallery
  - Add the shared `ThemePreference` enum with `Light`, `Dark` and `System` values.
  - Add Light, Dark and Follow System appearance modes to the Gallery. Follow System updates the Gallery theme when the operating system appearance changes.
- Dialog, Drawer and Window
  - Fix overlay Dialog and Drawer masks so they cover drawn window chrome without changing the window content geometry.
- Splitter
  - Fix measurement when the cross axis is unconstrained so Splitter returns a finite desired size.

## 6.1.1

`2026-07-25`

📖 [Migration Guide](docs/releases/6.1.1-api-changes.md) · [中文迁移指南](docs/releases/6.1.1-api-changes.zh-CN.md)

- Breaking Changes
  - ListView: replace the settable Avalonia `ISelectionModel` contract with a read-only `IListViewSelection` facade. Code that directly set `Selection`, `SelectedItem`, `SelectedItems` or `SelectedValue` should migrate to `SelectedIndex` or `Selection.Select` / `Selection.Deselect` / `Selection.Clear` / `Selection.SelectAll`; `SelectionChanged` now uses `ListViewSelectionChangedEventArgs`, and the old `ListCollectionViewChangedEventArgs` type has been removed. `ListItemData.IsSelected` has been removed, and `ListItemData`, `GroupListItemData` and `SelectOption` are now classes instead of records. See [6.1.1 API change examples](docs/releases/6.1.1-api-changes.md).
- Window and Dialog
  - Fix macOS modal dialog window title-bar and resize-region behavior so only one outer resizer is shown and owner-outside modal activation no longer causes visible flashing.
  - Fix Wayland dialog/window resize constraints, sudden resize growth, fractional-scale borders and mask alignment.
  - Fix Windows CSD dialog/window resize handling, background priming, frame dark mode and minimum-height constraints so native bounds stay aligned with drawn decorations.
  - Consolidate platform chrome boundaries while keeping Windows, macOS, Wayland, X11 and other Linux decoration behavior separated.
- WindowTitleBar
  - Add `WindowTitleBar.TitleAlignment` and `Window.TitleAlignment` with `Auto`, `Left`, `Center`, `WindowCenter` and `Right` modes.
  - Fix Windows/Linux logo ordering before the left add-on, Windows caption-button cursors and title-bar padding.
- ListView, Select and Transfer
  - Fix selection state and data-view index mismatches across filtering, grouping, pagination and duplicate item occurrences.
  - Add `ItemKeySelector` and `SelectedIndexes` so ListView can preserve selection by stable business keys and source indexes.
- DataGrid
  - Fix pagination state replay after the DataGrid template is reapplied.
- ImagePreviewer
  - Fix preview dialog resize motion, title centering and background stability.
- Drawer, ScrollViewer and Base Layout
  - Fix Drawer masks so they cover the visible window frame.
  - Fix fractional-scale sub-pixel overflow causing auto scrollbars to appear incorrectly.
  - Fix SplitButton child bounds across arrange passes.
- Gallery, Documentation and Build
  - Remove built-in Gallery API and design-token metadata table sidecars, and stop referencing those Gallery tables from LLMS output.
  - Stop tracking reproducible generated files and fix CRLF output in generated theme asset manifests.

## 6.1.0

`2026-07-20`

📖 [Migration Guide](docs/releases/6.1.0-api-changes.md) · [中文迁移指南](docs/releases/6.1.0-api-changes.zh-CN.md)

- Breaking Changes
  - Dialog and MessageBox: rebuild the static display and host lifecycle around async sessions. Custom code that referenced `IDialogHost`, `IDialogHostProvider`, `IDialogActionResult` or `IMessageBoxActionResult`, or depended on callback-style host close APIs, should migrate to `ShowDialogAsync`, `ShowDialogModalAsync`, `ShowMessageBoxAsync`, `ShowMessageBoxModalAsync`, `Dialog.OpenAsync`, `Dialog.BeforeCloseAsync` and the returned `Task<object?>`. See [6.1.0 API change examples](docs/releases/6.1.0-api-changes.md).
  - Steps: replace the selection-based contract with controlled step state. Migrate `CurrentStep` to `Current`, `InitialStep` to `Initial`, `CurrentStepStatus` / `StepsItemStatus` to `Status` / `StepsStatus`, `Style` / `ItemIndicatorType` to `Type`, `LabelPlacement` to `TitlePlacement`, and `ProgressValue` / `IsShowItemProgress` to nullable `Percent`; move item descriptions from `Description` / `DescriptionTemplate` to `Content` / `ContentTemplate`, and handle clickable step changes with `CurrentChangeRequested` instead of relying on selection mutation. See [6.1.0 API change examples](docs/releases/6.1.0-api-changes.md).
- Theme
  - Add resolver-based theme definition loading for built-in assets, application assets and explicitly enabled user theme directories using the XML theme definition format.
  - Add `IThemeDefinitionResolver`, `IThemeManager.AvailableThemes`, `IThemeManager.CurrentTheme`, `ThemeCatalogDiagnostics`, `ThemeCatalogChanged` and `ReloadThemesAsync` so applications can discover, switch and reload theme catalogs atomically.
  - Add `WithApplicationId`, `UseUserThemeDirectory()` and `UseUserThemeDirectory(string directory)`; the default user directory is the application data folder under `{ApplicationId}/Themes` when explicitly enabled.
  - Rebuild theme parsing, binding, catalog compilation, snapshot caching and token resource publication so root and scoped themes publish complete snapshots and preserve the previous state when parsing or compilation fails.
  - Generate shared control token resource metadata for AXAML and isolate control token scopes so primary, link and text-button states follow the active theme consistently.
- Gallery Themes
  - Add built-in theme definitions including Daybreak Blue, Polar Green, Sunset Orange, Golden Purple and Magenta, and expose them through a Theme Settings submenu with color swatches.
  - Enable Gallery theme switching through the theme manager and enable user theme directory loading for the desktop Gallery.
- Window and Native
  - Upgrade the Avalonia dependency to `12.1.0` and add native Wayland support.
  - Stabilize Windows and Linux drawn decorations, including Windows 10 CSD frame rendering, dark-theme title bars, caption buttons, live resize, Wayland rounded CSD clipping and Linux client-frame visual layers.
  - Separate complete-window masks, visible-frame bounds and shadow extents for Dialog and Drawer overlays so masks cover drawn title bars while placement remains inside the visible frame.
- Dialog, Drawer and MessageBox
  - Unify Dialog and MessageBox around one session, presenter and surface lifecycle, including UI dispatcher construction, async open/close, close veto, owner close and deterministic teardown.
  - Improve overlay and window presenter sizing, drag, resize, maximize, mask routing, focus restoration, cancellation and reentrancy behavior.
  - Reduce overlay dialog transition work.
- Navigation and Selection Controls
  - Steps: add `OutlineDot`, controlled navigation request events, deterministic step numbering/status/connector semantics, pointer-click wave behavior and new layout panels for horizontal, vertical and navigation layouts.
  - Cascader: support keyboard candidate navigation and stabilize expansion, filtering, selected option synchronization and popup state.
  - Menu and NavMenu: add submenu hover intent, support popups from detached title bars, add lifecycle-safe node commands and fix pointer or layout-induced submenu transitions.
  - Collapse and Expander: improve separator, accordion, content visibility and motion cleanup behavior.
- Data Entry, Display and General Controls
  - Add custom EmptyIndicator support for CascaderView, ListView and ListBox.
  - Add TransferItemDecorator item count handling for list and tree transfer views.
  - Fix AddOnDecoratedBox template-only add-on content, template-owned embedded TextBox inputs, embedded input padding, DatePicker and TimePicker input sizing, and NumericUpDown default input padding coverage.
  - Remove the ColorPicker spectrum color name tooltip and stabilize ImagePreviewer search and theme resources.
  - Fix Row/Splitter layout recovery and exact grid line wrapping.
- Feedback and Overlay Controls
  - Notification: render plain notifications without type icons, align close button hover/pressed states, theme the progress gradient from primary colors, set the default auto-close duration to 4.5 seconds and reduce internal card spacing.
  - Tour: correct target placement and animate the highlighted region.
- Icons, Gallery, Generator and Documentation
  - Add new SVG icons for AI, application and social/service scenarios.
  - Add a Windows rendering fallback for Gallery and refresh Gallery baselines, generated documentation and theme design documentation.
  - Add generated theme schema and control token resource metadata used by XML theme binding, token publication and optional control packages.
  - Update package metadata to `6.1.0`.

## 6.0.8

`2026-07-10`

📖 [Migration Guide](docs/releases/6.0.8-api-changes.md) · [中文迁移指南](docs/releases/6.0.8-api-changes.zh-CN.md)

- Breaking Changes
  - ImagePreviewer: replace `SourceUri`, `SourceUris`, and `FallbackSourceUri` with `Source`, `Sources`, and `FallbackSource` based on `IImagePreviewSource`. Use `UriImagePreviewSource` for URI, local file and Avalonia resource images, and `StreamImagePreviewSource` for lazy stream sources. See [6.0.8 API change examples](docs/releases/6.0.8-api-changes.md).
  - Upload: replace the old `IsUploadDirectoryEnabled`, `IsShowUploadTrigger`, and `DefaultTaskList` composition model with composable `UploadTrigger`, `UploadDropZone`, and `Files`. See [6.0.8 API change examples](docs/releases/6.0.8-api-changes.md).
- Data Entry and Selection Controls
  - Add OtpLineEdit for one-time password input, including `Text` two-way binding, `Length`, `InputMode`, `Formatter`, masking, separators, `Completed`, four `StyleVariant` surfaces, Form integration and `DataValidationErrors` support.
  - Route Form validation through Avalonia `DataValidationErrors` and add `ValidateTrigger`; validation now defaults to value changes and can be configured to run on blur.
  - Add or refine default two-way binding and data validation semantics for Select, Cascader, TreeSelect, ListView, CheckBoxGroup, RadioButtonGroup, Rate, DatePicker, TimePicker, Transfer, ColorPicker, Slider, Dialog, Tour and ImagePreviewer.
  - Add overflow tooltip support for Select, ComboBox and Cascader through `IsShowOverflowTip`, `OverflowTipDelay` and `OverflowTipPlacement`.
  - Add popup display anchor properties for DatePicker and TimePicker, and add range selection binding examples.
- Upload
  - Refactor Upload into a file-state coordinator and add `UploadFileItem`, `UploadTrigger`, `UploadDropZone`, `UploadFileValueMode`, `AutoUpload`, `ListMaxHeight`, `ListScrollBarVisibility`, `SuccessAutoRemoveDelay`, `PendingText` and `TriggerContent`.
  - Improve file selection, directory selection, drag-and-drop upload, upload list scrolling, picture list preview, delete state and success auto-removal behavior.
- ImagePreviewer
  - Add the `IImagePreviewSource` URI and lazy-stream source model with `CoverIndex`, `MaxConcurrentLoads` and `PreloadCount`.
  - Fix fallback behavior so a single failed item is skipped and `FallbackSource` is used only when the whole source batch fails.
  - Improve group preview titles, cover loading, preview title-bar navigation icons and the 20-remote-image showcase.
- DataGrid
  - Add the column filter model with `Filters`, `SelectedFilterValues`, `FilterTextMemberPath`, `FilterValueMemberPath`, `FilterChildrenMemberPath`, `FilterPresenterMode`, `FilterSelectionMode` and `FilterApplyMode`.
  - Improve filter selection, tree filters, selected filter value binding and Gallery examples.
- TabControl and TabStrip
  - Add drag reordering for tabs with `IsTabReorderEnabled`, `TabActivationTrigger`, `TabReordering` and `TabReordered`.
  - Improve Chrome-style drag preview, scroll anchoring while dragging, selected indicator synchronization, no-icon layout for left/right placements and compact vertical spacing for default Line tabs.
- TreeView, Cascader and NavMenu
  - Fix TreeView `ItemsSource` drag-and-drop crashes and improve drag moves, selected item two-way binding, Form values and descendant bring-into-view behavior.
  - Fix Cascader selection synchronization and expand-state crashes, and add `SelectedOption` / `SelectedOptions` two-way binding.
  - Add NavMenu popup frame support for improved popup hosting, placement and dismissal behavior.
- Dialog, FloatButton and Base Visuals
  - Add `BeforeCloseAsync` for Dialog async close validation and unify close request handling.
  - Add command support to FloatButton and improve scrollbar-safe floating overlays and controlled `IsOpen` behavior.
  - Improve Avatar image clipping, layout-scaled control border rendering, Button border rendering and Space preset spacing.
- Gallery, Documentation and Build
  - Flatten standard Showcase examples and add examples for tab reordering, Upload, ImagePreviewer, OtpLineEdit, selection binding and range selection.
  - Update control design documents, Window title bar customization guidance, feature request issue guidelines, README package versions and Gallery banners.
  - Remove unused localization imports, remove the Labs package and update project documentation.

## 6.0.7

`2026-07-03`

- DatePicker
  - Add picker modes for date, week, month, quarter and year scenarios, with improved range panels and preferred input width calculation.
  - Improve range selection state, hover rendering and CalendarView lifecycle handling.
- DataGrid
  - Improve row details height estimation and expanded row virtualization stability.
  - Fix crashes when header/title interactions happen with empty or null `ItemsSource`.
  - Improve selection column initial state handling and frame corner radius behavior for bordered tables.
  - Fix AutoComplete focus preservation inside DataGrid template cells.
- Select
  - Fix Tags mode dynamic option creation so runtime tags do not mutate user `OptionsSource`.
  - Improve Tags keyboard behavior so Enter commits the active dynamic candidate, Escape closes the popup, and Up/Down navigate candidates from the search input.
  - Fix multi-select and Tags placeholders while IME preedit text is rendered.
- ImagePreviewer
  - Add local and remote image source loading through `ImageSourceUri`.
  - Add preview window title resolution, `PreviewTitleIcon`, loading skeletons and localized error states.
- Gallery and Documentation
  - Add reusable Gallery source-code display components, lazy code viewer loading, copyable code selections and generated snippet catalog support.
  - Add selectable Gallery API and design token table text.
  - Add LLMS documentation generation and refresh control documentation coverage.
  - Add organization documentation pages and update README package examples to `6.0.7`.
- Splash and Window
  - Add Splash control and service with owner-window handling, version tags in Gallery and improved show behavior.
  - Add Windows window chrome management with DWM shadow handling and improve resize artifact behavior.
- Controls
  - Add Extras and Labs modules for supplemental controls.
  - Add Splitter line styling APIs and Gallery showcase coverage.
  - Improve NumberUpDown handle customization and mode behavior.
  - Improve Button shadow rendering, SplitButton resize layout stability, Drawer right-click behavior, Message and Notification feedback layering, popup shadow handling and separator compact spacing.
  - Improve Form validator compatibility and add `ExtraExtraExtraLarge` breakpoint layout handling.
- Localization and Build
  - Update language provider generation and add Chinese language support for GalleryBase.
  - Add AppImage launcher validation support and update release workflows for Gallery and NuGet packages.

## 6.0.6

`2026-06-24`

- Compatibility Notes
  - Several size-aware controls now use the customizable size model, allowing `Custom` size behavior in addition to built-in size types. Projects that directly depend on old size-type contracts should verify source compatibility.
- Added
  - Add customizable size support across Button family, DropdownButton, NumericUpDown, Mentions, Select, TreeSelect, ToggleSwitch, SpinIndicator and related size-aware controls.
  - Add configurable Button icon placement.
  - Add Slider desktop control with documentation and Gallery coverage.
  - Add `Col.Flex` support and improve Row/Grid responsive layout behavior.
  - Add editable ComboBox filtering, candidate keyboard navigation, Enter/Escape behavior and empty-result feedback.
  - Add NavMenu keyboard navigation, active item feedback and inline collapsed mode.
  - Add initial theme algorithm configuration so applications can render the first frame with dark theme.
  - Add bindable TreeView/Cascader node or option support for binding-oriented data scenarios.
  - Add reusable GalleryBase toolkit package and integrate Gallery shell/routing foundations.
- Changed
  - Improve custom size layout and Gallery showcases for Button, SplitButton, LineEdit, SearchEdit, DatePicker, TimePicker, ColorPicker, Select, TreeSelect and other controls.
  - Improve Form validation flow so submit-oriented validation does not show errors too early.
  - Improve Collapse accordion state handling, padding calculation and content visibility behavior.
  - Improve Expander indicator spacing, content visibility and layout behavior.
  - Improve Descriptions, Segmented, Steps, ProgressBar, Skeleton, Card, AvatarGroup, Transfer, Upload, Pagination and Breadcrumb implementation structure and correctness.
  - Improve SpinIndicator animation handling, default alignment and customizable size rendering.
  - Improve RibbonBadge positioning and adorner visibility behavior.
  - Improve CompactSpace internal collaboration and layout handling.
  - Upgrade Avalonia dependency from `12.0.4` to `12.0.5`.
- Fixed
  - Fix DatePicker and TimePicker preferred input width calculation.
  - Fix ListBox/ListView filtered item state handling.
  - Fix NavMenu selection preservation in inline collapsed mode.
  - Fix Gallery AppImage installer asset paths.
  - Fix Gallery macOS DMG workflow by avoiding unused Homebrew taps.
  - Fix Breadcrumb generated item state cleanup and `IBreadcrumbItemData.Content` mapping.
- Documentation
  - Add or complete control documentation for LineEdit, SearchEdit, ListView, NumericUpDown, Select, Slider, ToggleSwitch, TreeSelect, Descriptions, Expander, Segmented, ProgressBar, Card, Cascader, Form and other desktop controls.
  - Add control optimization skill documentation, including API layout, file splitting, lifecycle and root-cause optimization rules.
  - Update Gallery showcase examples for custom size, keyboard navigation and newly documented control scenarios.

## 6.0.5

`2026-06-19`

- Breaking Changes
  - Responsive layout APIs are now unified under `AtomUI.Controls.Shared.MediaQuery`.
  - Add shared `ResponsiveInt`, `ResponsiveDouble`, `ResponsiveGutter`, and `ResponsiveValueMap` models.
  - Add the `xxxl` breakpoint and corresponding `ScreenXXXL` token support.
  - Grid, Descriptions, and Masonry now share the same mobile-first responsive parsing and fallback rules.
  - Custom code depending on old per-control responsive parsing, especially `DescriptionsMediaBreakInfo`, should migrate to the shared responsive value types.
- Gallery
  - Redesign the Gallery shell and showcase page structure.
  - Add sticky showcase tabs, deferred showcase loading, scenario diagnostics, and snapshot normalization.
  - Add localized API and Design Token tables for most migrated showcase pages.
  - Align Browser Gallery routing and navigation with shared desktop Gallery components.
  - Add Gallery version display and Community Telegram section.
- New Controls and Layout
  - Add BorderBeam with geometry, color stop, token, Gallery, documentation, and tests.
  - Add Masonry with responsive columns, gutter support, loading skeleton and image demos, Gallery coverage, and layout tests.
  - Add shared responsive layout support for Grid, Descriptions, and Masonry.
- Desktop Controls
  - Button: add `Color`, `Variant`, and `CustomBackground` support, including gradient backgrounds and updated Gallery/API documentation.
  - NumericUpDown: add inline spinner mode and improve handle styling.
  - ButtonSpinner: improve disabled state handling and add style variant support.
  - NavMenu: add `ClearSelection`, `IsItemBackgroundEnabled`, improved selection coordination, inline spacing, and background behavior.
  - TextArea: improve resize behavior.
  - GroupBox: fix border visibility when background is transparent.
  - Pagination: improve page size validation and custom page size options.
  - Dialog and Menu: prevent dialog reentrancy during close/open flows and improve menu close behavior.
  - HyperLinkButton: make icon color follow foreground.
- NativeAOT, Diagnostics, and DataGrid
  - Harden generated data member accessors for NativeAOT scenarios.
  - Add AOT data member path analyzer and compiler diagnostics guidelines.
  - Fix DataGrid sorting path resolution and add sorting regression tests.
  - Fix empty Gallery design token table state.
  - Implement scoped resource and theme hosts for non-visual `AvaloniaObject` usages to prevent dynamic resource retention leaks.
- Native Window and Platform Stability
  - Improve Linux window initialization, scaling, frame extents, window chrome management, popup support, and title bar menu dismissal.
  - Improve macOS title bar logo visibility.
  - Improve Windows Win32 composition options for performance and stability.
  - Correct popup, dialog, title bar, and Gallery text issues.
- Build and Release
  - Restore desktop diagnostics and stable generated source line endings.
  - Improve NativeAOT Gallery publishing workflow and validation.
  - Update `PublishToLocal.ps1` version extraction to use `AtomUIVersion`.
  - Update package metadata for AtomUI 6.0 release positioning.

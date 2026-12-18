# SplitButton Changelog

本文档记录 SplitButton 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-18

- 两段共用 `Color` 和 `Variant` 覆盖，接缝随最终外观更新。
- 主命令不可执行时仍能操作菜单。若要同时关闭两段交互，请绑定宿主的 `IsEnabled`。

## 2026-12-14

- SplitButton 的菜单弹层开关统一采用 `Is` 前缀。`ShouldUseOverlayPopup` → `IsOverlayPopupEnabled`。

## 2026-12-13

- 按设计语言区分实心副按钮的悬停反馈。Ant Design 的副按钮使用默认分隔色高亮，
  PrimeNG 的接缝跟随副按钮的悬停和按下色，Shadcn 保留独立内嵌线和菜单展开高亮。
- 修正实心按钮分隔线被主按钮背景覆盖的问题。底色与线条分层绘制，贯通线默认宽 1 DIP，
  Shadcn 内嵌线保持一个物理像素。
  Ant Design 的默认分隔色随实心底色调整，副按钮悬停时隐藏竖线，主副按钮尺寸保持不变。
- 破坏性变更。移除 `IsPrimaryButtonType`、`EffectiveButtonType` 及其注册字段。原 `True` 改为
  `ButtonType="Primary"`，原 `False` 省略或设为 `Default`。读取有效类型、绑定和主题选择器均使用
  `ButtonType`。支持 `Dashed`、`Text` 和 `Link`。
- `HotKey` 由组合在窗口注册。按键从主操作入口发出可取消的 Click。修正 Enter 重复执行、重新挂载使用旧快捷键
  和卸载期间清除命令后仍禁用的问题。
- `Custom` 的宽度和最小宽度约束整个组合。默认模板以专用面板替换二次排列，分隔线限定在接缝内。
  依赖 `PART_MainLayout` 的 DockPanel 类型、子项顺序和旧分隔层级的模板需要更新。
- 弹层配置在打开前按当前锚点接管。修复共享菜单被其他实例关闭、打开被取消后仍保留锚点、
  打开期间替换菜单时将旧手势传给新菜单的问题。
- Gallery 补充五种类型和焦点触发示例。增加 [Token 设计](token.md)。

## 2026-11-22

- Token：新增公开 Own Token `SplitButtonToken.InsetSeparator`（默认 `false`）。为真时实心 SplitButton 为内缩细线预留布局位置；
  取代此前设计语言经 `AppearanceSettings` 传入的布尔值。Shadcn 设为 `true`，各设计语言渲染不变。

## 2026-11-20

- Shadcn 的实心 SplitButton 使用独立的内缩细线，两段共用按实际高度约束的外侧圆角。危险色填充铺到接缝边缘，主段按压时由内容移动提供反馈。下拉触发器在展开时使用悬停配色。

## 2026-11-17

- Changed
  - 实心（Primary / Danger）形态的接缝分隔色改由 `SplitButtonToken` 自有槽位 `SolidSeparatorColor` / `DangerSeparatorColor`
    表达，`SplitButtonTheme` 两个 Setter 改绑；Ant 默认值仍为全局 `ColorPrimaryHover` / `ColorErrorHover`，渲染不变。
  - `AtomUI.Themes.PrimeNG` 新增 `PrimeNGSplitButtonTokens`（六个算法）：两个槽位取 `ColorPrimary` / `ColorError`（filled 的
    填充色），接缝与两侧同色而不可见，对齐官方 `@primeuix/styles` 3.1.1（`.p-splitbutton-button` 的
    `border-inline-end: 0 none`，接缝由 `button.<severity>.borderColor` 承担，filled 下等于填充色）。
    Outline（Default）形态本就没有接缝线，未改动。

## 2026-11-08

- Changed
  - `SplitButtonTheme` 的全局 Token 改读 `SplitButtonTokenResource`；删除从未绘制的 `BorderBrush` 与默认（outline）形态的
    `SplitSeparatorBrush` Setter，默认形态的 `SplitSeparatorBrush` 为 null。
  - 拼接圆角写入内部 Button 的内部 `HostCornerRadius`，不再以本地值覆盖其公开 `CornerRadius`；分隔线画刷为空时不绘制。

## 2026-11-04

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - SplitButton 自身通过 AddOwner 提供 OpenMotion/CloseMotion，仅作用于次按钮关联浮层，不改变主按钮反馈。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Dropdown 根层 Slide、嵌套菜单 ZoomBig 与实际 Flyout 的配置/释放责任。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-09-15

- Docs
  - Add the `semantic-part.md` contract with 7 Semantic Parts: popup-side `popup.root` / `itemTitle` / `item` / `itemContent` / `itemIcon` aligned with the upstream antd Dropdown semantic DOM, plus trigger-side `primary` / `secondary` as an explicit AtomUI capability supplement (upstream consumers own the trigger buttons, AtomUI consumers get template-internal buttons).
  - Record the marker ownership: trigger-side static markers on `PART_PrimaryButton` / `PART_SecondaryButton`, popup-side runtime markers through the shared MenuFlyout / MenuItem injection paths established by DropdownButton.
- Semantic Parts
  - Register the 7-part descriptor via `SplitButton.SemanticParts.cs` and add `semantic-primary` / `semantic-secondary` static markers in `SplitButtonTheme.axaml` (generator-validated).
  - Align the primary-shape seam separator with the upstream solid compact rule: `SplitSeparatorBrush` resolves to `ColorPrimaryHover` / `ColorErrorHover` (by `IsDanger`) instead of `ColorBorder`, and the separator hides while the line-owning secondary button is hovered (emerges from color: the strip equals the secondary hover background token, no geometry change).
- Bugfix
  - Fix a severe hover regression introduced by the first separator-hide implementation: extending the secondary button 1px left on hover visibly shifted the button and amplified edge jitter into rapid flicker (`IsPrimaryButtonType = true` only). Hover no longer touches layout; a regression test locks the secondary button's identical Bounds while pointed over.
- API
  - Promote `IsPopupPinnedOpen` from internal to public (mirrors `DropdownButton.IsPopupPinnedOpen`) so Gallery semantic previews and diagnostics can pin the cross-visual-root flyout popup.
- Gallery
  - Migrate the SplitButton showcase to `GalleryShowCaseHost` with a Semantic Parts tab (pinned primary-shape preview with 7 part cards) and add a semantic styles example driven by the generated `SplitButton*Style` classes.
  - Fix the semantic preview popup-root registration to follow the resilient MenuShowCase pattern: re-register on `LayoutUpdated` instead of a one-shot `Loaded` pass (the pinned flyout opens asynchronously after `Loaded`, so the one-shot pass silently missed the code-created popup and left all popup-side parts unresolvable), subscribe to popup `Closed` with a deferred rescan, and keep tracking not-yet-opened nested submenu popups so late-opening submenus stay resolvable.
- Pinned popup lifecycle
  - Reopen the pinned flyout after lifecycle closes: the upstream `HideCore` tears down `Flyout.Target` / `Popup.PlacementTarget` and with them the popup-side pinned reconcile subscriptions, so a tab switch (placement target becomes invisible) closed the flyout permanently. SplitButton now arms a `LayoutUpdated`-driven retry (silent while the tree is hidden) and re-`ShowAt`s the anchor once the tree becomes visible again.
  - Propagate `IsPopupPinnedOpen` from MenuFlyout down through MenuFlyoutPresenter and MenuItem containers (the NavMenu `item.IsPopupPinnedOpen` pattern): pinned MenuItems now keep their declarative `IsSubMenuOpen` across the host popup's lifecycle close (rebound by the existing pinned guard) and restore the submenu popup presentation on re-attach.
  - Fix an orphan submenu popup introduced by the pinned rebound: while the host popup is closed (tab switched away), the rebound `IsSubMenuOpen=true` sync used to reopen the nested popup immediately and leave a blank popup shadow hanging beside the restored submenu. `SyncSubMenuPopupOpenState` now skips the open write while the hosting popup is closed (plain menus without a popup host are unaffected); presentation is restored by the re-attach deferred sync instead.
  - Center the semantic preview anchor horizontally (`HorizontalAlignment="Center"`, same as the MenuShowCase popup preview): the control's default `Left` alignment pushed the button and its cascaded menu to the left edge of the stage.
  - Place the semantic preview anchor at the top of the stage with `PreviewStageMinHeight=420` (same pattern as DatePicker / TimePicker / ImagePreviewer): the centered anchor left too little room below, so the flyout and its cascaded submenu overflowed the stage bottom (7px at 1280 wide, 36/73px in the compact layout) and covered the parts cards. Measured with rendered frames; both layouts now report the popups fully inside the stage.
  - Fix the blank popup shell rendering directly under a menu group title (root cause): the pinned flag was relayed to every `MenuItem`'s `PART_Popup`, but a pinned popup force-opens itself — leaf items have no submenu content, so each pinned leaf opened an empty popup that stayed in the overlay layer as a rounded white card with a shadow. Pin relay is preserved end to end (Flyout → Presenter → MenuItem containers), but `MenuItem` now applies it only to popups that actually carry a submenu (`UpdateSubMenuPopupPinnedOpen`, re-synced on pin changes and item-count changes). Covered by `SplitButtonPinnedSubMenuPopupTests`.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record SplitButton as the semantic owner, with Flyout used only as the relay adapter.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `SplitButton`.
  - Align generated output paths with `controls/split-button/index-cn.md` and `controls/split-button/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete SplitButton desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish SplitButton desktop architecture documentation under `docs/controls/desktop/general/split-button/overview.md`.
  - Add SplitButton implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add SplitButton control-level changelog.
  - Document that SplitButton does not require a dedicated Token document and records its theme dependencies in the overview.

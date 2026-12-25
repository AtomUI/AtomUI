# InfoFlyout Changelog

## 2026-12-24

- `popup.container`、`popup.content`、`popup.arrow` 的 `SelectorRoute` 改为 `>> .semantic-popup-root /template/ .semantic-popup-*`，只有 `popup.root` 保留 `>>`。打开后的 class activator 约减少 71%。

## 2026-12-15

- Breaking Changes
  - `FlyoutHost.Trigger` 改为 `TriggerType`，注册字段改为 `TriggerTypeProperty`。原有 `Trigger="Hover"` 写作 `TriggerType="Hover"`，样式 Setter 使用 `Property="TriggerType"`。派生的 `PopupConfirm` 同步迁移，旧名移除。
  - 同一锚点重复打开时保留现有弹层。需要新一轮打开事件时，先等待 `Closed` 再打开。
  - 菜单和树的 `FlyoutPresenterTheme` 在打开期间即时生效，清空后恢复隐式主题查找。需要持续使用自定义主题时保留该属性值。
- API
  - `MenuFlyout` 与 `TreeViewFlyout` 补齐可读写的 `ItemContainerTheme` 属性，沿用已有注册字段。
- Fix
  - 共享弹层由发起打开的宿主接管。旧宿主离树、等待期间换实例及打开回调内替换时不会误操作其他弹层。
  - 关闭回调重开保留新锚点。自定义定位的锚点或重力改变时重新计算箭头方向。

## 2026-12-14

- Flyout、FlyoutHost 和 InfoFlyout 的弹层宿主选项统一采用 `Is` 前缀。`ShouldUseOverlayPopup` → `IsOverlayPopupEnabled`。

- PrimeNG 三个预设的 `FlyoutHost` 使用 `UniformlyMarginXXS` 作为默认锚点间距。箭头保留预设深度，显式 `MarginToAnchor` 仍优先。
- 带框弹层支持通过 `FlyoutHostPopupArrowStyle` 的 `FilledColor` Setter 单独定制箭头填色，框体和箭头共用连续描边。

## 2026-12-02

- 修复已挂载宿主替换 Flyout 后的轻量关闭策略同步。Hover 静止悬停时保持打开，Focus 不挂载轻量关闭遮罩，Click 保留外部点击关闭。#554

## 2026-12-01

- TreeViewFlyoutPresenter 的节点点击通知使用树视图的实际节点事件，回调保留原节点对象。

## 2026-11-15

- Theme / Token：`ArrowDecoratedBoxToken` 新增 `ContentBorderColor`、`ContentBorderThickness`、`ContentMinHeight`（默认即原 `BorderBrush` / `BorderThickness` / `MinHeight` 取值）。带边框的箭头框体不再隐藏箭头，改为框体自绘一条环绕框体与箭头的整体描边；Ant Design 默认无边框，渲染不变。见 [Token 设计](token.md)。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。


- 保留受保护 pointer offset API 对 Shared / 自定义 / 已类型化 resource key 的兼容；同一打开菜单直接切换 ShowAt 目标时，按旧会话释放、新会话建立的顺序切换局部资源，保留同目标关闭动效取消行为。
- FlyoutHost 与树形 flyout presenter 读取有效全局 Token；pointer offsets 改用 placement target 的作用域资源并保留 open/close 释放生命周期。树形 presenter 默认背景接通 PopupBgColor，显式根背景保持优先。


本文档记录 InfoFlyout 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-11-04

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - FlyoutHost 提供 OpenMotion/CloseMotion；托管组合在 Host 配置，独立 Flyout/MenuFlyout/TreeViewFlyout 使用 Flyout 继承的入口。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Popover 对应的 ZoomBig、Mid 时长、alignment 原点及公开配置 owner。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-09-07

- Feature
  - Add Semantic Part contract for InfoFlyout: `root` + `popup.root` / `popup.container` / `popup.content` /
    `popup.arrow`, aligned with Ant Design Popover's semantic DOM (`root` / `container` / `title` /
    `content` / `arrow`); the upstream `title` slot is omitted because InfoFlyout has no title node.
  - Introduce `FlyoutHost.SemanticParts.cs`; make `FlyoutHost.IsPopupPinnedOpen` public (precedent:
    `AbstractColorPicker`) so Gallery semantic preview can pin the flyout open.
  - Inject `popup.root` marker in `Flyout.CreatePresenter()` and `popup.container` / `popup.content` /
    `popup.arrow` markers in `FlyoutPresenter.OnApplyTemplate` (runtime-created cross-visual-root popup).
  - Use a `>>` descendant `SelectorRoute` (instead of `/template/`) for the four `popup.*` parts: the
    code-created popup presenter is a Visual-tree foreign popup root but a logical descendant of
    `FlyoutHost`, so the generated `FlyoutHostPopupXxxStyle` selectors reach it across the visual root.
  - Gallery StyleClass example reproduces the upstream Popover `style-class` demo: Object Style / Function
    Style hover popovers customized declaratively through dedicated generated
    `FlyoutHostPopupRootStyle` styles in AXAML (`Background` / `Foreground` / `Padding` /
    `CornerRadius`).
- Docs
  - Add standalone [InfoFlyout Semantic Part 契约](semantic-part.md) documenting the antd Popover alignment,
    `title` omission, the `>>` descendant route for the code-created cross-visual-root popup, and validation.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record FlyoutHost/Flyout as the semantic owner for InfoFlyout.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `InfoFlyout`.
  - Align generated output paths with `controls/info-flyout/index-cn.md` and `controls/info-flyout/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete InfoFlyout desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish InfoFlyout desktop architecture documentation under `docs/controls/desktop/data-display/info-flyout/overview.md`.
  - Add InfoFlyout implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add InfoFlyout control-level changelog.
  - Add InfoFlyout Token documentation covering FlyoutHostToken, TreeFlyoutToken.

# Tooltip Changelog

本文档记录 Tooltip 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。


## 2026-12-18

- `ToolTip.BetweenShowDelay` 只接受非负整数毫秒。零禁用快速切换，直接切换宿主也遵循目标的 `ShowDelay`。
- 附加属性 `IsShowOnDisabled` 改名为 `IsShownWhenDisabled`，配套使用 `GetIsShownWhenDisabled` 和 `SetIsShownWhenDisabled`。

## 2026-12-14

- ToolTip 附加属性及对应的 Get、Set 访问器统一采用 `Is` 前缀。`ShowOnDisabled` → `IsShowOnDisabled`、`ServiceEnabled` → `IsServiceEnabled`。 例如原 `SetShowOnDisabled` 现为 `SetIsShowOnDisabled`。

## 2026-12-12

- API
  - `ToolTip.SetPresetColor` 的颜色参数改为 `PresetColorType?`，传入 `null` 可取消预设色。已有二进制调用方及编译后的 AXAML 需要重新构建。
  - `ToolTip.ShowDelay` 和 `OverflowTip.ShowDelay` 只接受非负毫秒数，需要立即显示时使用零。`BetweenShowDelay` 仍支持负值。
  - `ToolTipClosing` 在实际开始关闭时通知一次。更新普通内容、首次打开均不触发关闭。清空内容或卸载保留打开请求。
- 行为与主题
  - 打开期间支持替换提示实例和更新呈现属性。模板直接消费当前宽度、文本布局与箭头状态。
  - 悬停服务跟踪当前宿主并复查计时器条件。手动模式接管后停止自动调度。
  - 溢出提示使用可撤销的样式值，保留宿主本地配置和绑定。关闭提示时释放旧弹层的定位引用与合成缓存。

## 2026-11-21

- Token
  - 新增 Own Token `ArrowSize`、`ArrowTipRadius`、`ArrowBaseRadius`、`ArrowStrokeThickness`：Tooltip 箭头自己的宽度、尖角圆角、与主体衔接处的圆弧半径和描边宽度，不再与 Popover 等箭头浮层共用 `ArrowDecoratedBoxToken`。默认值与箭头框相同（`SizePopupArrow`、`BorderRadiusXS`、`BorderRadiusOuter`、1）。
  - 新增 Own Token `MarginToAnchor`（默认 4，即附加属性 `ToolTip.MarginToAnchor` 的默认值）：宿主和 Tooltip 实例都没有设置 `ToolTip.MarginToAnchor` 时，弹层与锚点的距离取它；显式设置的值仍然优先。ControlTheme 写入内部属性 `ThemeMarginToAnchor`。
  - PrimeNG：箭头按 PrimeUIX `tooltip.gutter`（4px）画成 8×4 的直角三角，无圆角、无描边；`MarginToAnchor` 0.5，主体离锚点正好 4px，箭头占满这段间距。此前共用 Popover 的 19px 箭头和 slate 200 描边，箭头偏大，描边在交界处形成一条浅色缝；箭头又额外加在 4px 间距之外。
  - Shadcn：箭头按官方 `TooltipPrimitive.Arrow`（10px 方块旋转 45°、2px 圆角、上移 50% + 2px）为宽 `2 × (5√2 − 2)`、尖角圆角 2、无衔接圆弧。
- Theme：箭头几何重做，见 ArrowDecoratedBox 部分（`ArrowIndicator`）。

## 2026-11-16

- Token
  - 新增 Own Token `ToolTipShadows`：Tooltip 弹层专属阴影，默认等于全局 `BoxShadowsSecondary`（改动前的实际绘制值，Ant Design 渲染不变），主题可置空实现 shadcn 无阴影 Tooltip；ControlTheme 写入 `ToolTip.ToolTipShadows`，由控件代码转发到运行期创建的跨根 Popup。

## 2026-11-15

- Theme：ToolTip 箭头框体的 `BorderThickness` 固定为 0，主题经 `ArrowDecoratedBoxToken.ContentBorderThickness` 给箭头框体加边框时 Tooltip 保持无边框（PrimeUIX tooltip 无边框）。

## 2026-11-08

- Theme / Token
  - ToolTip theme reads its globals through `ToolTipTokenResource`; the Own Token `MotionDuration` (default `MotionDurationFast`) now sets the zoom duration.
  - Preset colours come from the snapshot palettes (dark palette under a dark theme) and are re-resolved on attach and theme change; the colour is projected onto `Background` by the theme, so application styles and local `Background` values win over a preset or custom colour, and a tooltip without a colour returns to `ToolTipBackground`.
  - Edge-aligned zoom origins inset by the frame's drawn corner radius instead of the scope-root `BorderRadius`.

## 2026-11-04

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - ToolTip 实例公开 OpenMotion/CloseMotion；字符串 Tip 创建的实例由主题提供默认。OverflowTip 复用实际 ToolTip，不重复注册，也不新增宿主 Motion 附加属性。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 ZoomBig 使用 Fast 时长、alignment/箭头 Token 原点与实例/宿主来源规则。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-10-03

- Implementation
  - Compare input-root identities in `ToolTipService`, allowing a window to close synchronously during routed pointer dispatch before the service receives the same raw event.
  - Distinguish native Tooltip input roots from overlays sharing the owner root, preserving same-window host switching and same-timestamp native-root transitions.
  - Release tracked hosts and pending show timers on visual-tree detach, reject stale hits, and preserve desired `IsOpen` state for reconciliation after reattachment.
- Tests
  - Replace three visual-root helper assertions with real synchronous-close, Overlay host-switching and detached pending-host lifetime coverage; keep the existing native-root timestamp regression without increasing the permanent test count.

## 2026-09-17

- Implementation
  - Make `IArrowAwareShadowMaskInfoProvider.GetArrowDecoratedBox()` nullable and degrade every ToolTip provider method to arrowless fallbacks when the template has not been applied or the theme does not provide `PART_ArrowDecorator`, removing the `Debug.Assert`-masked contract violation that crashed popup shadow configuration and custom placement with a `NullReferenceException` (issue #477).
  - Keep `DeferSetupArrowDecoratedBox` subscribed while the applied template still lacks the arrow part, so arrow setup completes once a later template application provides the part.
  - Mirror the same null tolerance in `MenuFlyoutPresenter`, matching its already null-safe `GetMask*` methods.
- Tests
  - Add `ToolTipArrowDecoratedBoxContractTests` covering unstyled-provider degradation, opening with a template missing `PART_ArrowDecorator`, arrow-binding recovery when a later template provides the part, and the default-theme arrow wiring.

## 2026-09-16

- Implementation
  - Move `ToolTipService` back to `Tooltip/ToolTipService.cs` and declare its Package Core registration ownership with `[AotTrimUnit(AotTrimGeneralUnits.Core)]`, replacing the retired `PackageCore/` directory boundary; the service no longer depends on a dedicated shared directory for unit attribution. This records the historical registration implementation; the adopted replacement contract is [TypeMap registration](../../../../architecture/foundations/aot-typemap-registration.md).
- Docs
  - Update the implementation source index to the new `ToolTipService` location and record the annotation as a maintenance invariant.

## 2026-09-07

- API
  - Expose `root` / `container` / `arrow` Semantic Parts on `ToolTip`, aligned with the upstream antd Tooltip semantic DOM.
  - Declare `container` and `arrow` with `CrossNestedOwners=true`, routing through the `.semantic-scope-arrow-decorated-box` scope anchor into the shared `ArrowDecoratedBox` template; `arrow` is `Optional`.
- Theme
  - Add the `.semantic-scope-arrow-decorated-box` scope anchor to the `ArrowDecoratedBox#PART_ArrowDecorator` node in `ToolTipTheme.axaml`.
  - Add `.semantic-container` / `.semantic-arrow` markers to `Border#PART_ContentDecorator` / `ArrowIndicator#PART_ArrowIndicator` in the shared `ArrowDecoratedBoxTheme.axaml`.
- Docs
  - Add `semantic-part.md` as the single source for the Tooltip Semantic Part contract.
  - Re-scope overview's semantic region summary to `root` / `container` / `arrow` and link the new contract; document the descriptor↔marker mapping in implementation.
- Gallery
  - Add a Semantic Parts tab to the Tooltip showcase with a `SemanticPartPreview` and localized part descriptions.
  - Center the Semantic Parts preview `ToolTip` (`HorizontalAlignment="Center"`) so the pill hugs its content instead of stretching to `ToolTipMaxWidth`.
  - Add a `Custom Semantic Part styling` example (`SemanticPartStyleTitle` / `SemanticPartStyleDescription`) that customizes `container` via the generated `ToolTipContainerStyle` and hides `arrow` via `ToolTip.IsArrowVisible=False` on the trigger buttons, aligned with the antd `style-class` demo.
- Fix
  - The popup shadow now follows the visible container `Border` radius instead of the `ArrowDecoratedBox`'s own `CornerRadius`: overriding only `ToolTipContainerStyle`'s `CornerRadius` previously left the shadow mask at `ToolTipCornerRadius`, exposing white page corners behind the rounded pill.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record ToolTip as the semantic owner for Tooltip.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-08-19

- Architecture
  - Define `ToolTip.IsOpen` as a declarative desired-open state reconciled against `Tip` readiness and host visual-tree attachment, replacing edge-triggered open-on-set semantics.
  - Establish a single idempotent reconciliation entry as the only path that changes the physical popup state; `ToolTipService` and other callers only write `IsOpen`.
  - `Tip` not being ready no longer resets `IsOpen`; only `ToolTipOpening` cancellation and external popup close write `IsOpen` back to `false`.
  - Host detach closes the physical popup while preserving `IsOpen`; re-attachment reopens through reconciliation.
- Implementation
  - Implement `ReconcileOpenState` in `ToolTip` as the single idempotent entry, driven by `IsOpen`/`Tip` changes and a self-limited one-shot host `AttachedToVisualTree` subscription.
  - Defer popup-closed convergence to after the current detach/attach pass, distinguishing lifecycle closes from external closes by actual host attachment state.
- API
  - Add `TextWrapping` (default `Wrap`) and `TextTrimming` (default `None`) attached properties controlling tip text layout within the maximum width constraint; they propagate to `PART_ContentPresenter` through live bindings while the popup is open.
  - Define the tip-instance customization model: when `Tip` is a `ToolTip` instance, presentation attached properties explicitly set on the instance take precedence over host values, unset ones fall back to the host; lifecycle attached properties stay host-owned.
- Theme
  - `PART_ContentPresenter` declares `TextBlock.TextWrapping="Wrap"` so long tip text wraps within `ToolTipMaxWidth` instead of being clipped.
- Docs
  - Document the ToolTip attached-property contract surface and the `ToolTipOpening`/`ToolTipClosing` routed events in overview.
  - Correct the `ToolTipService` source location in the implementation source index.
  - Document the tip text layout contract in overview and clarify the wrap semantics of `ToolTipMaxWidth` in token.md.

## 2026-08-03

- Architecture
  - Replace OverflowTip's dependency on TextBox visual descendants with an internal text viewport metric published by the input owner.
  - Define reactive viewport updates, template reapply cleanup and the compatibility fallback for third-party Avalonia TextBox templates.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Tooltip`.
  - Align generated output paths with `controls/tooltip/index-cn.md` and `controls/tooltip/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete Tooltip desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish Tooltip desktop architecture documentation under `docs/controls/desktop/data-display/tooltip/overview.md`.
  - Add Tooltip implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add Tooltip control-level changelog.
  - Add Tooltip Token documentation covering ToolTipToken.

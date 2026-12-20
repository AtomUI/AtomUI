# ColorPicker Changelog

本文档记录 ColorPicker 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-20

- API
  - `ColorPicker`、`GradientColorPicker` 及对应的面板将 `IsClearEnabled` 改名为 `IsClearButtonEnabled`。同步迁移样式、绑定和 `IsClearEnabledProperty` 字段引用。确认模式下清除仍先更新候选值。

## 2026-12-18

- `ColorTextFormatter` 改为 `TextFormatter`。渐变回调接收整个渐变，负责完整文案。清除回调恢复内置逐色标格式。
- `Value` 默认双向绑定，显式或绑定的空选择不再被 `DefaultValue` 回填。
- 选择器与独立面板通过 `SpectrumAxes` 配置横轴、纵轴，滑杆编辑剩余通道。

## 2026-12-16

- **破坏性变更**。两个选择器改用实例属性 `ColorTextFormatter`。将 `ColorPicker.SetColorTextFormatter(picker, callback)` 改为 `picker.ColorTextFormatter = callback`。渐变移除 `SetPresetColor` 和操作子控件集合的委托，改用 `Func<GradientStop, ColorFormat, string>`。
- 两种面板支持切换色谱轴，默认值为 `SaturationValue`。纯色面板的编辑会写回 `Value`，渐变面板默认双向绑定。默认颜色只在初始化时应用。
- 空值与透明色独立处理，关闭提交不再覆盖外部更新。渐变触发器色块与轨道统一从左到右显示，业务画刷保留方向和透明度，Delete 可移除活动色标。
- 触发器支持四种输入框外观。输入行通过 `EditorSpacing` 统一间距并按有效宽度分配各通道，切换主题时同步数值框与 HEX 的边框。色谱修正明度插值和选色环描边接缝，通道滑杆改用渐变画刷。

## 2026-12-14

- AbstractColorPicker 的弹层宿主选项统一采用 `Is` 前缀。`ShouldUseOverlayPopup` → `IsOverlayPopupEnabled`。

## 2026-12-01

- 渐变拖拽即时同步活动色标的 offset。替换渐变时使用新停止点位置，两个方向编辑中间色标均保留其余端点。

## 2026-11-24

- API
  - `ColorPickerView` 和 `GradientColorPickerView` 增加标准属性 `SliderTrackHeight`。两个视图各自读取已有的滑轨高度 Token 作为默认值。

## 2026-11-21

- Theme
  - 输入行三个 Small 控件此前顶对齐、高度不一（LineEdit 比 NumericUpDown 矮 2px，PrimeNG 下 NumericUpDown 又高出 2px）。根因在 Small 输入框行高（见 LineEdit / ComboBox changelog）已统一修复；格式下拉框与 HEX 输入框另外纵向拉伸到行高，保证三者对齐。Ant 下该行为 antd 的 24px。
- Token
  - `ColorPickerAlphaInputWidth` 默认值改为 30px 文本视口加两侧边框、`InputPaddingSM.Left` 和 1px 内容内缩：Ant / Shadcn 仍为 48px，PrimeNG（小号内边距多 1px）为 50px，修复 "100%" 末尾被裁切。`InputPaddingSM` 因此成为 ColorPickerView / GradientColorPickerView 的有效全局输入。

## 2026-11-20

- Performance
  - 读取可继承主题输入的 Setter 由反射绑定改为编译绑定（`{CompiledBinding $self.(...)}`），数据流与优先级不变，渲染不变。ColorPickerView 构建耗时约少 8%。

## 2026-11-18

- 带文字的固定宽度 ColorPicker 使用触发器的起始内边距，避免色块和文字整体居中后在起始边留出多余空白。

## 2026-11-11

- Theme
  - 渐变 stop 文本通过动态状态样式读取当前前景，修复选择后主题发布、关闭后文字颜色与禁用往返更新；保留用户本地画刷。
  - Popup View 动效默认读取自身 EnableMotion，trigger false 作为内部宿主门控，用户 View 本地值优先。

## 2026-11-10

- Theme
  - 四个公开终端读取各自有效全局值，共享基元跟随实际 owner；预设项跨 Collapse 只转发自身 owner，公开嵌套编辑器与 Popup View 保持独立。
  - 空色斜线改用 ColorError / LineWidthBold，预设勾选图标的 FillBrush / StrokeBrush 接通真实明暗对比色，浅色勾选改用 ColorTextSecondary；默认 Alpha 48px、数值按钮16px及紧凑字号11px保留。
- Token
  - 面板 Own 从 ColorPicker 移至两个 View，trigger 五项由两个 trigger 分别拥有；逐字段迁移见 token.md。
  - Alpha 输入宽度及数字按钮宽度接通真实消费者，新增 View.EditorFontSize；显式基础尺寸参与默认派生。

## 2026-11-04

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - AbstractColorPicker 声明 OpenMotion/CloseMotion，两类颜色选择器继承；普通 Button 不因此新增同名 API。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Popover 对应的 ZoomBig、Mid 时长、alignment 原点及公开配置 owner。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-10-06

- Design
  - 定义纯色与渐变选择器共享的 `IsNeedConfirm=false` 契约、显式确认优先级，以及宿主提交值与面板候选值的隔离模型。
  - 定义清除可取消、值事件与选择事件时机、渐变对象隔离、外部值重置、配置切换、输入校验及 pinned/lifecycle 边界。
- Docs
  - 增加 [确认与取消设计](confirmation-design.md)，同步总览、实现职责和 Token 边界。
- API
  - 在 `AbstractColorPicker` 实现默认关闭的 `IsNeedConfirm`，纯色和渐变共同继承；开启后显式确认优先于纯色同步策略。
- Behavior
  - 面板草稿与提交值分离，清除可取消；确认只写回一次，普通关闭丢弃草稿，pinned 操作保持打开。
  - 输入确认读取当前有效文本，重置清理无效文本；明确选择编辑默认白色形成非空候选，渐变候选隔离并保留画刷元数据。
  - 外部写入先同步候选再通知观察者，确认操作拥有独立生命周期，回调修改模式不会重复发出选择事件。
- Theme
  - 在面板主题中声明本地化“取消 / 确定”操作区，默认模式不占布局空间；Popup pinned 绑定迁移到宿主 ControlTheme。
- Gallery
  - 增加纯色和渐变的确认示例及绑定值展示，同步中英文、繁体中文和葡萄牙语资源、示例快照及葡萄牙语控件语言包。

## 2026-10-03

- Fixed
  - ColorBlock 的空颜色斜线按最终内容盒定位，排除外部 Margin。

## 2026-09-04

- Behavior
  - Keep the original `CoerceIsPickerOpen` contract: ordinary close requests do not publish a transient closed business state while pinned, while lifecycle closes remain explicitly allowed through `_popupLifecycleCloseDepth`.
  - Keep physical Popup opening code-driven (no `IsOpen` template binding) and retain the `OnApplyTemplate` tail open, so placement, pinned state and dismiss behavior are ready before the host opens.
  - Fix the shared Popup late-actor race: when a lazy popup host raises `Opened` before `PopupMotionActor` attaches, actor readiness now enters the same open-motion path instead of leaving the physically open popup transparent until its second open.
  - Preserve the configured Click/Hover/Focus light-dismiss behavior after unpinning instead of always restoring `true`.
- Docs
  - Record the incident, repository-wide audit, final ownership boundaries and prevention checklist in the long-lived engineering case study `docs/engineering/case-studies/semantic-part-popup-first-open-lifecycle-case-study.md`.
- Tests
  - Add late-motion-actor coverage, keep the no-transient-close assertion, cover Click/Hover/Focus light-dismiss restoration, and add the Gallery first-tab-selection plus hide/show pinned-popup regressions.

## 2026-09-03

- Architecture
  - Publish the ColorPicker and GradientColorPicker Semantic Part contract with five parts (`root`, `body`, `content`, `description`, `popup.root`) aligned one-to-one with the upstream ColorPicker semantic API; see `ColorPicker.SemanticParts.cs`, `GradientColorPicker.SemanticParts.cs` and `semantic-part.md`.
  - Anchor trigger markers in the host templates: `semantic-body` on the trigger `ColorBlock` (`PART_ColorIndicator`) and `semantic-description` on the trigger text (`PART_ColorText`, `PART_ColorTextPanel`); the shared `ColorBlockTheme.axaml` carries the `semantic-content` marker inside the ColorBlock template, so the `content` part declares `CrossNestedOwners=true` and routes through the `semantic-body` anchor.
  - Expose `popup.root` through `ColorPickerPopupRootFrame` (a `Border` subclass) placed as the direct child of `PART_Popup` in the owner template, forwarding `IArrowAwareShadowMaskInfoProvider` to the content-layer `ArrowDecoratedBox` so the semantic border hugs the popup outer edge (matching the upstream popover root): the picker views are created lazily by `CreatePresenter()`, so their template nodes break the owner's `TemplatedParent` chain and neither `/template/` routes nor `>>` descendant steps can reach dynamic popup content under the overlay host, while the shared Popup arrow/shadow-mask machinery only recognizes a direct `Child` implementing `IArrowAwareShadowMaskInfoProvider`, which the forwarding frame satisfies; the frame adds no default visuals.
  - Resolve the `description` contract through an `AvaloniaTextBlock` alias: the `AtomUI.Desktop.Controls` namespace declares its own `TextBlock` that shadows the Avalonia type at generator contract validation.
  - Remove the `IsOpen="{TemplateBinding IsPickerOpen, Mode=TwoWay}"` binding from `PART_Popup` in both picker themes: the binding was evaluated during template inflation (while the Gallery preview had already pinned `IsPickerOpen` to true before the template applied), opening the popup before the anchor was laid out and before the pinned light-dismiss suppression ran, which flipped the placement upward and left a residual interaction-blocking mask. The popup is now driven purely by code in `AbstractColorPicker` — opened after the presenter and suppressions are ready, closed on `IsPickerOpen=false`, with `PopupClosed` writing `IsPickerOpen=false` back on external closes and the tail of `OnApplyTemplate` re-opening a "host open but popup closed" state — aligning with the `AbstractAutoComplete` code-driven dropdown precedent.
- API
  - Promote `AbstractColorPicker.IsPopupPinnedOpen` from internal to public (mirroring `AbstractSelect`) so pinned-open pickers can be declared from XAML, matching the upstream `open` style API; `IsPickerOpen` stays internal.
- Behavior
  - Suppress the light-dismiss mask while the popup is pinned open (aligned with the Select/AutoComplete pinned precedent) so a pinned-open preview no longer intercepts clicks across the whole window. `OnAttachedToVisualTree` restores the pinned business state after reattach, while the end of `OnApplyTemplate` performs the physical open only after relay bindings, event subscriptions and placement inputs are ready.
- Gallery
  - Add the ColorPicker Semantic Parts tab with a pinned-open preview and localized part descriptions (en-US / zh-CN / zh-TW / pt-BR); migrate the showcase host to `GalleryShowCaseHost` per the standard Semantic Part page model.
  - Wrap the Semantic Parts pinned-open preview in a `MinHeight="600"` panel so the pinned popup expands downward instead of flipping up over the Examples/Semantic Parts tabs.
  - Add the "Custom Semantic Part styling" example replicating the upstream `style-class` demo: two pickers (`#1677ff` middle, `#722ed1` large, arrow hidden) styled through `ColorPickerPopupRootStyle` with white and purple popup borders plus the shared border-radius root style.
- Tests
  - Add `ColorPickerSemanticPartTests` covering the descriptor shape for both controls, the template marker inventory, the guard against semantic selectors in default themes, the public pinned-open API surface, and generated-style hits across trigger and overlay popup targets.
  - Migrate `ColorPickerShowCaseExamples.snapshot` to the shared count + SHA256 format used by the other showcase snapshots.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record AbstractColorPicker as the semantic owner for ColorPicker.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-07-06

- API
  - Make `ColorPicker.Value` and `GradientColorPicker.Value` public controlled values with default `TwoWay` binding and Avalonia data validation.
- Behavior
  - Align clear/Form clear behavior so `Value` becomes `null` instead of only clearing trigger visuals.
- Gallery
  - Add a `v6.0.8` value binding example for solid and gradient pickers.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `ColorPicker`.
  - Align generated output paths with `controls/color-picker/index-cn.md` and `controls/color-picker/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete ColorPicker desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish ColorPicker desktop architecture documentation under `docs/controls/desktop/data-entry/color-picker/overview.md`.
  - Add ColorPicker implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add ColorPicker control-level changelog.
  - Add ColorPicker Token documentation covering ColorPickerToken.

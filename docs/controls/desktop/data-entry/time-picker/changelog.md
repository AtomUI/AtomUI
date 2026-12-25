# TimePicker Changelog

本文档记录 TimePicker 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-25

- 修复首次布局之后打开单值和范围选择器时，弹层内部的专用 Semantic Part Style 无法命中的问题。
- 单值和范围选择器沿 presenter 和 TimeView 模板定位弹层部件，时间项限定为列的直接子节点，减少后代选择器创建的类监听器。

## 2026-12-23

- 单值和范围选择器新增 `IsClearButtonEnabled` 与 `Cleared`，可区分用户清除和程序更新。

## 2026-12-22

- Fixed
  - 修复时间输入及范围输入在紧凑高度下的文字偏移与附加内容越界。

## 2026-12-18

- 范围支持独立绑定和重置端点。整段仍用 `SelectedRange`、`DefaultRange`、`Clear()` 和 `Reset()`，单端使用 `ClearEndpoint`、`ResetEndpoint`。
- `IsNeedConfirm` 改名为 `IsConfirmationRequired`，`IsChangeOnScroll` 改名为 `IsScrollSelectionEnabled`。提供 `CancelEdit()` 撤销草稿。
- `IsStrictStepEnabled` 默认开启。关闭时允许在列表步长之间键入合法时刻。单值和范围都支持 `IsAllowOvernight`，整个范围需落在连续允许时段内。

## 2026-12-14

- 弹层打开期间保持输入框激活样式，避免鼠标移入面板或焦点交接时边框短暂恢复默认颜色。
- 四个选择器分别用 `PopupMarginToAnchor` 预留聚焦光晕和弹层间距。自定义取值从 `RangeTimePickerToken.RangeMarginToAnchor` 迁移到 `RangeTimePickerToken.PopupMarginToAnchor`。
- 关闭方法改为 `ClosePicker()`。旧 Flyout 扩展点、清除条件和区间派生类的变更见 [InfoPickerInput 迁移](../date-picker/changelog.md#infopickerinput-迁移)。
- 范围时间选择器复用共享区间模板，保留原有语义部件。关闭动画期间保留对齐方向，从结束框按 Enter 重开时保持结束端。提前打开、切换端点或改变宽度时，弹层锚点和指示条跟随活动输入框。
- 清除按钮跟随提交值、焦点、悬停和可编辑状态更新。重新挂载恢复清除事件，替换弹层内容取消原编辑。

## 2026-12-12

- API 迁移
  - `SelectedTime`、`DefaultTime` 和 `PickerDisplayTime` 使用 `TimeOnly?`。将有效的日内 `TimeSpan` 用 `TimeOnly.FromTimeSpan` 转换。
  - 用 `SelectedRange` 取代 `RangeStartSelectedTime` 和 `RangeEndSelectedTime`，用 `DefaultRange` 取代两端默认值。ViewModel 和 Form 改为绑定可空的 `TimeRange`，整段时间一次发布。更新调用后重新编译 AXAML。
  - 新增格式、小时步进、秒列开关、时间上下限、范围显示锚点及跨午夜选择。
- 编辑与呈现
  - 统一候选、原始输入、预览、端点交接和关闭原因。清除后重挂不恢复默认值。
  - 时间列按视口复用选项。语义样式按已物化行生效。

## 2026-12-01

- 时间输入框把左右键转为屏幕上的相邻列。RTL 下从小时列向左进入分钟列，确认后仍按小时、分、秒提交。

## 2026-11-20

- Token
  - `AbstractTimeViewToken.PopupArrowVisible`（默认 `true`）：TimePicker、RangeTimePicker 弹层是否绘制箭头；PrimeNG 设为 `false`。
- Performance
  - 去掉 `TimeView` 的 8 个可继承主题输入。TimeView 经共享的部件 Token 绑定 从自身 Token owner（四个时间/日期
    picker 终端）读取 Own Token 到普通属性，再经 `TemplateBinding` 与 `DateTimePickerPanel` 的直接绑定传给各行；终端主题不再
    设置这些输入，值也不再沿 picker 与弹层的整棵树继承。渲染不变。

- Fixed
  - Shadcn 的 TimePicker 和 RangeTimePicker 在相邻高亮之间留出空白，行距和点击范围保持原有尺寸。
  - 时间弹层的 Now 采用当前主题主色，保留链接按钮的悬停、按压和禁用反馈。

## 2026-11-14

- Performance
  - Input width measurement reuses earlier text shaping for identical text and font (`TextUtils.CalculateTextSizeCached`). The key includes the resolved typeface, the font collection generation and the current cultures, so results equal a fresh measurement. Each picker used to shape about a dozen strings several times during creation.

## 2026-11-11

- Changed
  - 外框是按 `TabIndex` 排序的局部分组，`LeftAddOn` / `RightAddOn` 中的可聚焦内容因此按视觉位置排在输入与清除按钮的前后（共享 `AddOnDecoratedBoxTheme` 规则），不再排在清除按钮之后。内附加（`ContentLeftAddOn` / `ContentRightAddOn`）尚未分配顺序，仍在清除按钮与右附加之后。
  - 键盘停靠点对齐 Ant Design（输入框，然后清除按钮）；Enter / Escape / 失焦处理迁入共享 `InfoPickerInput`，关闭状态按 Enter 打开弹层。
  - Escape 在 `IsNeedConfirm=false` 时也丢弃候选，不再提交。
  - RangeTimePicker 端点交接按本次打开确认：完整范围从开始端确认后转到结束端，两端都确认后关闭。
  - 新增导航键转发：Up/Down、PageUp/PageDown、Home/End 步进当前列，Left/Right 切换列，当前列选中项显示 `:keyboard-active`。
- Fixed
  - `IsPopupPinnedOpen` 时 Escape 回退候选与输入文本（此前不回退，候选在之后关闭时仍可能被提交）；弹层面板内的 Escape 与输入框一致，`IsNeedConfirm=false` 时不再提交候选。
- Theme
  - RangeTimePicker 焦点样式对齐 Ant Design：主题设置空 `FocusAdorner`，键盘聚焦不再叠加全局方框，焦点只由 frame 的主色边框与 `Outlined` 外发光表达。
- Fixed
  - 共享 `BorderRenderHelper` 在背景/边框几何路径中补绘外侧 `BoxShadow`；输入 frame 固定走该路径，`Outlined` 的 focus 外发光此前被丢弃，现在按主题正确绘制。
  - `RangeTimePickerTheme` 设置 `ClipToBounds=False`（TimePicker 继承 `InfoPickerInputTheme` 的同一设置），`Outlined` focus 外发光不再被宿主裁剪。
- Fixed
  - TimePicker / RangeTimePicker 的可聚焦外框在键盘聚焦时不再画焦点框（经 `InputControlFrameTheme` 统一设置空 `FocusAdorner`）。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。

## 2026-11-09

- Theme
  - 输入框不再在弹层打开时变为 `ColorTextTertiary`（antd 保持 `colorText`）；指针预览时间（`:choosing`）时，预览写入的输入框文字为
    `ColorTextPlaceholder`。禁用文字仍为 `ColorTextDisabled`。
  - Picker 不再裁剪输入框的焦点阴影：焦点环完整显示，RangeTimePicker 也一样（此前完全不可见）。
  - RangeTimePicker 的时间单元使用自身 `ItemMargin` 等 Own Token，共享公式不传播 TimePicker 的显式覆盖。

## 2026-11-08

- Token
  - Breaking：删除从未消费的 `TimePicker.RangePickerArrowMargin`、`RangePickerIndicatorThickness`，配置实际 RangeDatePicker / RangeTimePicker 的同名 Own Token。
  - `ButtonsMargin`、`PeriodHostWidth` 接通消费；新增 `ItemMargin` 替换时间单元 `4,0` 字面量。
- Theme
  - TimeViewCell 标为 Token owner 透明，TimeView 把所属 Picker 的 owner 转发给各列；单元颜色改读所属 Picker 的全局 Token（不再借读
    ListView Own Token，默认值不变），禁用单元的 `ColorTextDisabled` 选择器改正为模板中的 `ContentPresenter`。
  - TimeView 分隔线宽度读所属 Picker 的 `LineWidth`。

## 2026-11-04

- Fixed
  - 共享 InfoPickerInput 右侧内容、内容模板、图标及 Form 反馈显式绑定输入 owner，恢复 template-only 附加内容和动态更新。

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - 从 InfoPickerInput 继承 OpenMotion/CloseMotion；RangeTimePicker 经 RangeInfoPickerInput 继承，范围类型不重复定义。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Select/Picker 对应的上下方 Slide、Mid 时长及实际 Popup 的主题接入责任。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-10-07

- API / Behavior
  - 保留 `IsNeedConfirm` 属性名并默认启用确认；默认 24 小时制，新增默认关闭的 `IsChangeOnScroll`。
  - 分离提交值、面板候选与悬停预览；输入立即显示候选，显式 false 在关闭/失焦提交，OK、Enter 与 Now 统一显式提交。
  - 修正已有值确认、无效文本、外部值重置、范围端点切换及钉住弹层重复确认路径。
- Theme
  - 时、分、秒使用循环列表和独立物理滚动，选中项始终垂直居中，首尾由真实周期值填充；隐藏这三列的纵向滚动条，保留滚轮、触控板和键盘操作，保持既有 Semantic Part；列内焦点滚动请求不传播至页面滚动容器。
  - 格子内部文字按自然文本行高垂直居中，最小行高只由 TimeViewCell 承载，避免内部 presenter 重复约束高度导致文字顶端绘制。
  - Gallery 确认模式对照示例改为独立的提交值与结果显示，并使用等宽、可换行的分组布局。
  - footer 与行视觉由 ControlTheme 声明，单时间面板展示 8 行；共享 DatePicker 宿主保留自己的高度与提交策略。
- Gallery / Docs
  - 基础示例展示默认确认，增加两种确认模式及提交值反馈；同步示例快照、本地化与控件文档。
- Compatibility
  - 默认确认和默认时钟制变化需调用方复核；显式设置 `IsNeedConfirm=false` 或 `ClockIdentifier=HourClock12` 保留对应配置。

## 2026-10-03

- Implementation
  - Isolate TimeView pointer state by its live presentation source and normalize input coordinates to the selector TopLevel; clear transient state on exit and detach.

## 2026-09-07

- Fixed
  - Keep the TimePicker/RangeTimePicker input reserved width on the content baseline when an explicit `Width` or `HorizontalAlignment=Stretch` is set; the input zone no longer jumps between the placeholder and the selected text widths while the owner width stays governed by the external layout.
  - Align `RangeTimePickerTheme.axaml` with the shared code-driven popup open model: drop the template `IsOpen` two-way binding so the physical popup opens through `ApplyPopupOpenState` after the pinned relay, placement and light-dismiss suppression are prepared; add pinned light-dismiss regression tests for `TimePicker` and `RangeTimePicker`.
  - Add `TimePickerInputWidthStabilityTests` covering explicit-width, stretch and natural-width selection stability.
- Fixed
  - Keep the TimePicker/RangeTimePicker input reserved width on the content baseline when an explicit `Width` or `HorizontalAlignment=Stretch` is set; the input zone no longer jumps between the placeholder and the selected text widths while the owner width stays governed by the external layout.
  - Add `TimePickerInputWidthStabilityTests` covering explicit-width, stretch and natural-width selection stability.


## 2026-09-06

- Architecture
  - Publish the TimePicker family Semantic Part contract with eleven parts on `TimePicker` and twelve on `RangeTimePicker` (`root`, `prefix`, `input`, `secondaryInput` (range only), `suffix`, `clear`, `popup.root`, `popup.container`, `popup.content`, `popup.column`, `popup.item`, `popup.footer`) aligned with the Ant Design `TimePicker` / `TimePicker.RangePicker` semantic structure; see `TimePicker.SemanticParts.cs`, `RangeTimePicker.SemanticParts.cs` and `semantic-part.md`.
  - Reuse the shared `InfoPickerInputTheme.axaml` / `PickerClearUpButtonTheme.axaml` trigger-zone markers (also serving the DatePicker family) for the single-value owner, and add a marked template override in `RangeTimePickerTheme.axaml` while keeping the shared `RangeInfoPickerInputTheme.axaml` free of semantic markers.
  - Mark `popup.container` / `popup.footer` in `TimePickerPresenterTheme.axaml` and `popup.content` / `popup.column` in `TimeViewTheme.axaml`; inject `popup.item` markers on `TimeViewCell` creation in `DateTimePickerPanel` so scrolling reuse, loop shifting, increment changes and popup reopen keep the marker set stable.
  - Use `semantic-time-content` / `semantic-time-column` / `semantic-time-item` marker classes inside the shared `TimeView` subtree so DatePicker popups embedding a `TimeView` never match the DatePicker-family `popup.content` / `popup.body` / `popup.cell` contracts.
  - Add an AtomUI-specific `popup.column` part targeting the four column host panels (the per-column width owners); upstream Ant Design has no column-level slot.
- API
  - Make `IsPickerOpen` and `IsPopupPinnedOpen` public on the shared `InfoPickerInput` base (covering `TimePicker`, `RangeTimePicker`, and the DatePicker family), following the Mentions precedent so Semantic Parts previews and applications can drive and pin the picker popup programmatically, matching the upstream Ant Design `open` prop.
- Gallery
  - Add the TimePicker Semantic Parts tab with a pinned-open `RangeTimePicker` preview presenting 12/24-hour columns and localized part descriptions; migrate the showcase host from `GalleryStickyTabsHost` to `GalleryShowCaseHost` per the standard Semantic Part page model.
  - Add the "Custom Semantic Part styling" example with owner-scoped `TimePicker*Style` / `RangeTimePicker*Style` demos covering prefix, popup root, popup item, input and popup column.
- Tests
  - Add `TimePickerSemanticPartTests` covering descriptor shape (11/12 parts), trigger and popup marker inventory, shared-range-theme non-consumption, generated style hits, popup marker exposure with counts, `ClockIdentifier` toggle / increment change / reopen marker persistence, hidden footer marker survival and the SizeType height baseline regression.
  - Update `TimePickerShowCasePageTests` and `TimePickerShowCaseExamples.snapshot` for the migrated host, semantic preview template, style example and deferred materialization assertions.
- Docs
  - Add `semantic-part.md` as the single source of the public contract and sync `overview.md` / `implementation.md` semantic sections, the size-and-state baseline matrix and marker maintenance boundaries.

## 2026-09-04

- Behavior
  - Inherit the shared InfoPickerInput first-open pinned light-dismiss fix for TimePicker and RangeTimePicker.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record InfoPickerInput as the semantic owner for TimePicker.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-08-23

- Architecture
  - Align TimePicker and RangeTimePicker input surfaces with the shared `AbstractTextInput` / `InputControlFrame` model.
  - Keep time-panel state in TimePicker while projecting native validation, FormStatus and explicit status through the shared frame.

## 2026-08-03

- Implementation
  - Use the shared internal `InfoPickerTextBox` for TimePicker input visuals, keeping padding and text-presenter spacing in the child theme instead of crossing the child template from TimePicker themes.

## 2026-07-16

- Changed
  - Make TimePicker and RangeTimePicker preferred input width ignore user placeholder text and reserve the larger value between the widest formatted value text and the Ant Design TimePicker locale baseline (`Select time`, or `Start time` / `End time` for ranges).
  - Render long TextBox placeholder text with character ellipsis inside the reserved input area.
- Docs
  - Clarify that TimePicker and RangeTimePicker default input width follows Ant Design's `picker === 'time'` locale placeholder branch, not DatePicker's `Select quarter` baseline.
  - Document that long placeholder text is ellipsized inside the reserved input area and must not resize the control.

## 2026-07-05

- API
  - Make `TimePicker.SelectedTime` bind `TwoWay` by default while keeping Avalonia data validation enabled.
- Gallery
  - Add a `v6.0.8` `SelectedTime` binding example that shows ViewModel synchronization without explicit `Mode=TwoWay`.
- Docs
  - Document `SelectedTime` as the controlled Form value and native validation projection point.

## 2026-07-04

- API
  - Add `PickerDisplayTime` as the popup panel display anchor for `TimePicker`, separate from `SelectedTime` and `DefaultTime`.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `TimePicker`.
  - Align generated output paths with `controls/time-picker/index-cn.md` and `controls/time-picker/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete TimePicker desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish TimePicker desktop architecture documentation under `docs/controls/desktop/data-entry/time-picker/overview.md`.
  - Add TimePicker implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add TimePicker control-level changelog.
  - Add TimePicker Token documentation covering TimePickerToken.

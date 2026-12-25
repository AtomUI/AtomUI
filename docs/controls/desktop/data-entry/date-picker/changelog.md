# DatePicker Changelog

本文档记录 DatePicker 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-25

- 修复首次布局之后打开单值和范围选择器时，弹层内部的专用 Semantic Part Style 无法命中的问题。
- 单值和范围选择器通过 presenter 与日历模板定位弹层部件，减少后代选择器创建的类监听器，并修复 `popup.content` 误命中弹层按钮内容的问题。

## 2026-12-23

- 多选的自动化操作区分替换、追加和移除，重复选择同一天不会取消选中。单值与集合之间切换时通知表单，切换两个单值单位不重复通知。
- 日期模式支持不连续多选、标签定制、确认与取消、键盘删除及表单回填。

- 单值和范围选择器新增 `IsClearButtonEnabled` 与 `Cleared`，可区分用户清除和程序更新。

## 2026-12-22

- Fixed
  - 修复自定义高度下日期输入和范围输入内边距、文字及附加内容位置不一致的问题。

## 2026-12-18

- `DateViewerRange` 改名为 `DateTimeRange`。范围新增 `SelectedRange` 和 `DefaultRange`，与独立端点、Form 和重置同步。默认值绑定不参与选择验证。
- `ClearEndpoint`、`ResetEndpoint` 处理单端，保留 `Clear()` 和 `Reset()` 的整段语义。四种日期时间选择器公开 `CancelEdit()`，实例弹层间距统一使用 `PopupMarginToAnchor`。
- `PickerPresenter` 只读，派生类按[生命周期约定](implementation.md)重写创建、打开、关闭和释放方法。清除条件改为 `HasValueToClear()`，范围活动端点通过 `OnActiveEndpointChanged(RangeEndpoint)` 通知。

## 2026-12-15

### 范围值迁移

| 原用法 | 当前用法 |
| --- | --- |
| `RangeStartSelectedDate`、`RangeEndSelectedDate` | 改为 `StartDateTime`、`EndDateTime`，分别支持双向绑定。 |
| `RangeStartDefaultDate`、`RangeEndDefaultDate` | 改为 `DefaultStartDateTime`、`DefaultEndDateTime`，支持 AXAML 日期时间字符串、绑定和样式。 |
| Form 使用日期元组 | 读写 `DateViewerRange?`。用 `null` 清空，单端确认后可读取该端。 |

四个属性的类型均为 `DateTime?`。起止端分别判断是否使用默认值，已绑定或显式赋空的端点保持为空。调用 `Reset()` 恢复两个端点的当前默认值。旧属性已移除。

- 单值“现在”使用点击时的日期时间，显式确认和自动提交使用同一候选。
- 范围端点切换保留各自的时间。单独修改日期不会沿用另一端的时间。
- 弹层打开期间修改 `IsShowNow` 会立即更新快捷操作与页脚。
- 统一键入、预览、确认与取消的编辑状态。悬停及选中值变化不再重算输入框预留宽度。
- 范围输入框等分可用宽度，单侧长占位符不会挤掉另一端。
- Gallery 展示下划线外观、起止值独立绑定和直接填写日期时间默认值的用法。

## 2026-12-14

- 弹层打开期间保持输入框激活样式，避免鼠标移入面板或焦点交接时边框短暂恢复默认颜色。
- 日期默认值仅在首次初始化且尚未赋值时生效。范围只确认一端即可清除。恢复同一模板的清除与输入事件，切换只读或禁用状态时撤销编辑。
- 左右附加内容按各自的数据模板呈现，点击附加内容不再激活结束端。范围指示条随输入框尺寸变化。
- 范围日期弹层的箭头偏移在共享布局阶段计算。活动输入端切换、弹层翻转或受限横移后，箭头跟随当前输入框并避开容器圆角。

### InfoPickerInput 迁移

日期和时间选择器共用以下变更。自定义派生控件和模板需重新编译。

| 原用法 | 当前用法 |
| --- | --- |
| `RangeTimePickerToken.RangeMarginToAnchor` | 改为对应选择器的 `PopupMarginToAnchor`。自定义设计语言在四个选择器的取值规则中写入间距，应用仍可直接设置 `MarginToAnchor`。 |
| `ClosePickerFlyout()` | 调用 `ClosePicker()`。固定打开仍由 `IsPopupPinnedOpen` 控制。 |
| `CreatePickerFlyout`、`SetupFlyoutProperties` | 实现 `CreatePickerPresenter`，按需覆写 `SetupPopupProperties`。自定义模板将 Popup 的固定状态绑定到宿主。 |
| `NotifyFlyoutAboutToShow`、`NotifyFlyoutOpened`、`NotifyFlyoutClosed` | 在 `NotifyPickerOpened` 初始化会话，在 `NotifyPickerClosed` 清理会话。 |
| `NotifyFlyoutAboutToClose(bool)`、`CurrentValidSelected` | 在 `NotifyPickerClosing()` 读取当前会话的确认状态，调用基类前处理活动端点。 |
| `NotifyFlyoutPresenterCreated`、`NotifyFlyoutPresenterCleared` | 使用 `NotifyPickerPresenterCreated`、`NotifyPickerPresenterCleared`。 |
| 写入 `InfoInputBox`、缓存 `PickerInnerBox`、调用 `ClickInClearUpButtonWithClearMode` | `InfoInputBox` 改为只读属性。输入框和附加区域由模板提供，基类按事件源和框内位置处理命中。 |
| 覆写 `ConfigureIsClearButtonVisible` 或调用 `SetClearButtonVisibleIfChanged` | 实现 `ShowClearButtonPredicate()` 返回是否有已提交值，值变化后调用基类的 `NotifyFormValueChanged`。 |
| 复用范围基类的默认定位 | 实现 `NotifyRangeActivatedPartChanged()`，按业务处理端点切换。模板负责指示条底边和横向偏移。 |

## 2026-11-20

- Token
  - `AbstractTimeViewToken.PopupArrowVisible`（默认 `true`）：DatePicker、RangeDatePicker 弹层是否绘制指向输入框的箭头；PrimeNG 设为 `false`。弹层头部标题字重改读 DateViewer 的 `HeaderTitleFontWeight`（默认 `Bold`，与原外观一致）。
- Fixed
  - DatePicker 与 RangeDatePicker 弹层的 Today 使用当前主题主色，并保留链接按钮的交互反馈。
- Performance
  - 读取可继承主题输入的 Setter 由反射绑定改为编译绑定（`{CompiledBinding $self.(...)}`），数据流与优先级不变，渲染不变。涉及 `DatePickerPresenter`、`RangeInfoPickerInputTheme` 与弹层 `DateViewerCell`。

## 2026-11-14

- Performance
  - Input width measurement reuses earlier text shaping for identical text and font (`TextUtils.CalculateTextSizeCached`). The key includes the resolved typeface, the font collection generation and the current cultures, so results equal a fresh measurement. Each picker used to shape about a dozen strings several times during creation.

## 2026-11-11

- Changed
  - 外框是按 `TabIndex` 排序的局部分组，`LeftAddOn` / `RightAddOn` 中的可聚焦内容因此按视觉位置排在输入与清除按钮的前后（共享 `AddOnDecoratedBoxTheme` 规则），不再排在清除按钮之后。内附加（`ContentLeftAddOn` / `ContentRightAddOn`）尚未分配顺序，仍在清除按钮与右附加之后。
  - 键盘停靠点对齐 Ant Design：输入框（范围为开始、结束输入）在前，清除按钮在后；外框、图标与范围箭头不再是停靠点，焦点在控件内时显示清除按钮。
  - 新增键入解析：文本完整匹配显示格式时成为候选并定位面板；Enter 提交（无需确认按钮）、Escape 回退、Tab 在范围端点间弱提交、焦点离开时按确认规则提交或丢弃。单值 Escape 不再把候选留到下次打开。
  - 新增导航键转发：弹层打开时方向键、PageUp/PageDown、Home/End 移动面板焦点格（翻页跟随、不越界），焦点格复用悬停外观与范围预览，Enter 提交。日期格 `:hovered` 获得与指针悬停相同的背景。
- Fixed
  - 悬停预览结束时输入框恢复候选文本，不再短暂变空。
  - `Clear()` 与清除按钮不再被当作键入：此前会打开弹层（范围还切换到结束端）；现在清空值与键入草稿并关闭弹层。
  - RangeDatePicker 从结束端 Tab、从开始端 Shift+Tab 离开时，有效键入端点按焦点离开规则提交，不再被丢弃。
  - RangeDatePicker 焦点离开提交单端、部分确认后关闭时按日期排序两端，不再留下开始晚于结束的提交值。
  - 导航键目标格被禁用时不再翻页并静默改变焦点格（此前输入框仍显示旧值，Enter 提交的不是可见焦点）。
  - 脱离逻辑树/视觉树或更换模板时丢弃键入草稿，不再在拆除期间回写 `SelectedDateTime` 或范围端点。
  - `IsPopupPinnedOpen` 时 Escape 也把候选和输入框恢复为提交值。
- Theme
  - InfoPickerInput / RangeInfoPickerInput / RangeDatePicker 焦点样式对齐 Ant Design：主题设置空 `FocusAdorner`，键盘聚焦不再叠加全局方框，焦点只由 frame 的主色边框与 `Outlined` 外发光表达。
- Fixed
  - 共享 `BorderRenderHelper` 在背景/边框几何路径中补绘外侧 `BoxShadow`；输入 frame 固定走该路径，`Outlined` 的 focus 外发光此前被丢弃，现在按主题正确绘制。
  - `InfoPickerInputTheme`、`RangeInfoPickerInputTheme`、`RangeDatePickerTheme` 设置 `ClipToBounds=False`，`Outlined` focus 外发光不再被宿主裁剪。
- Fixed
  - DatePicker / RangeDatePicker 的可聚焦外框在键盘聚焦时不再画焦点框（经 `InputControlFrameTheme` 统一设置空 `FocusAdorner`），7e40bc14a 只覆盖了宿主，遗漏了外框。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。

## 2026-11-09

- Theme
  - 日期 Presenter 把 Picker 的 Token owner 转发给弹层 DateViewer / RangeDateViewer（与 Calendar 相同）：日期格、面板文字与 Header 的
    全局 Token 跟随 `Controls[DatePicker]` / `Controls[RangeDatePicker]`（antd `components.DatePicker.colorPrimary` 改变选中日期格），
    `Controls[DateViewer]` 的全局 Token 不再作用于弹层；弹层日期面板的 Own 值由实际 Picker 终端通过内部样式输入提供，独立 DateViewer 保持自身 Own。Header 模板的
    `ColorBorderSecondary` / `ControlHeight` 改为 `OwnerTokenResource`。
  - 输入框不再在弹层打开时变为 `ColorTextTertiary`（antd 保持 `colorText`）；指针预览日期或时间（`:choosing`）时，预览写入的输入框
    文字为 `ColorTextPlaceholder`（antd `-input-placeholder`）。禁用文字仍为 `ColorTextDisabled`。
  - Picker 不再裁剪输入框的焦点阴影（`ClipToBounds=False`，与 Select / ComboBox 相同）：`InputActiveShadow`、`InputErrorActiveShadow`、
    `InputWarningActiveShadow` 的焦点环完整显示，范围 Picker 也一样（此前完全不可见）。

## 2026-11-08

- Theme
  - Picker 把 Token owner 转发给弹层 Presenter（Presenter 位于注册控件 ArrowDecoratedBox 内），Footer、TimeView 与时间单元跟随
    `Controls[DatePicker]` / `Controls[RangeDatePicker]`（弹层 DateViewer 的 owner 见 2026-11-09）。
  - 共享输入基类 InfoPickerInput / RangeInfoPickerInput 主题以 `OwnerTokenResource` 读取具体 Picker 的全局 Token；根 `BorderBrush` 改经
    `HostBorderBrush` 投射到输入框，不再写 LocalValue。
  - 范围箭头尺寸与颜色在 Picker 上读取后模板绑定（箭头是注册 Icon）；激活条厚度变化后重新定位到输入框底边。
  - 输入文字颜色改由编辑器 Foreground 投射到内部输入框（禁用文字颜色不变；弹层打开时的文字颜色见 2026-11-09）。
  - 新增 `DatePicker.HeaderBorderThickness`，弹层 Header 去掉固定 33 px 高度（由 `ControlHeight` 最小高度与分隔线得出，尺寸不变）。

## 2026-11-04

- Fixed
  - 共享 InfoPickerInput 右侧内容、内容模板、图标及 Form 反馈显式绑定输入 owner，恢复 template-only 附加内容和动态更新。

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Fixed
  - 更换模板时释放旧输入部件的父主题订阅、旧 Popup 内容声明和已脱离的合成缓存；保留 DatePicker/presenter 时旧 Popup/Surface 可回收，新模板可重新打开。

- Changed
  - InfoPickerInput 声明 OpenMotion/CloseMotion；DatePicker 直接继承，RangeDatePicker 经 RangeInfoPickerInput 继承，不重复注册。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Select/Picker 对应的上下方 Slide、Mid 时长及实际 Popup 的主题接入责任。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-10-04

- Fixed
  - Adjust the hosted date panel height to fit the shared 36-unit date rows and body padding, while keeping the picker-owned Today footer.
  - Align Week panel headers, week numbers, whole-row hover and default input formatting with the effective language; refresh formatted values when the language changes.
  - Align Month, Quarter and Year value-frame width, horizontal padding and vertical centering with the shared period-cell geometry.
  - Define and enforce the RangeDatePicker endpoint-rotation contract: each successful endpoint confirmation moves the active input, popup anchor and date-panel active part to the opposite endpoint before the next hover or selection.
  - Keep existing complete ranges visible when reopening, but treat the new edit round as unconfirmed so replacing one endpoint does not immediately close the popup before the other endpoint is selected.
  - Order range hover preview text from the fixed endpoint and hovered endpoint without writing the preview back to committed values.
  - Align RangeDatePicker preview precedence with the shared range model so reverse start editing renders only the normalized live endpoints instead of retaining a third committed endpoint.
  - Keep range Hover state atomic across shared panels and preserve the established endpoint corner geometry.
  - Preserve the opposite endpoint value, input text and DateViewer selected range state when confirming one RangeDatePicker endpoint and rotating the active endpoint.
  - Keep complete range popups anchored to the start period and suppress selected/range endpoint projection on duplicate outside cells in dual-panel range viewers.
  - Preserve individually confirmed range endpoints across popup close and reopen; discard unconfirmed candidates and hover text as soon as the popup closes.
  - Keep reusable DatePicker presenter template handlers connected across Popup hide and reopen so the confirm button and time controls remain interactive.

## 2026-10-03

- Implementation
  - Replace the private CalendarView/CalendarItem/Button engine with hosted DateViewer and RangeDateViewer panels.
  - Add DatePickerEditSession for raw candidates, active range parts, time cursors and partial/final confirmation results.
  - Collapse timed and dual-month range presenter subclasses into one configured RangeDatePickerPresenter.
- Theme
  - Rebuild popup header, panel, range, time and footer composition around the shared viewer while preserving the established picker layout.
- Semantic Parts
  - Change popup header/body/content/cell contracts to the real shared TemplatedControl/Panel topology; range headers are Multiple.

## 2026-10-02

- Docs
  - 按已批准的 DateViewer 方案重写架构、实现、Token 与 Semantic Part 文档，明确这是尚未迁入源码的目标设计。
  - 删除 CalendarView 系统性优化文档，日期内核统一由 DateViewer 家族共享设计拥有。
  - 校正 internal 类型冒充 public API 的旧描述，取消旧类型、模板、资源与 route 兼容约束。
- Architecture
  - 定义公共日期面板、统一 Cell、宿主编辑会话与输入提交 owner 的组合关系。
  - 将 DatePicker/RangeDatePicker 的视觉、交互、绑定、Form、部分确认及关闭路径逐步等价设为重建验收要求。

## 2026-09-07

- Fixed
  - Keep the DatePicker/RangeDatePicker input reserved width on the content baseline when an explicit `Width` or `HorizontalAlignment=Stretch` is set; the input zone no longer jumps between the placeholder and the selected text widths while the owner width stays governed by the external layout.


## 2026-09-06

- Architecture
  - Publish the DatePicker family Semantic Part contract with two owners: `DatePicker` (twelve parts) and `RangeDatePicker` (thirteen parts, adding `secondaryInput`), aligned with the Ant Design `DatePicker` / `RangePicker` semantic structure; see `DatePicker.SemanticParts.cs`, `RangeDatePicker.SemanticParts.cs` and `semantic-part.md`.
  - Anchor trigger-part markers in the shared `InfoPickerInputTheme.axaml` (single owner) and the `RangeDatePickerTheme.axaml` host template (range owner), reusing the `AddOnDecoratedBoxTheme` scope anchors for `prefix` / `suffix` and adding the `semantic-prefix` projection presenter for `ContentLeftAddOn`.
  - Resolve `clear` through the shared `PickerClearUpButtonTheme.axaml` template (`CrossNestedOwners=true`); the marker stays inert for the TimePicker family until its own contract lands.
  - Carry the popup part markers on the runtime-assembled presenter subtree: `popup.container` / `popup.footer` on the three presenter theme templates, `popup.header` / `popup.body` / `popup.content` on the single-month and dual-month CalendarItem themes, and `popup.cell` injected in the `CalendarDayButton` constructor so month-grid rebuilds and container recycling keep the marker.
- API
  - Make `InfoPickerInput.IsPopupPinnedOpen` and `IsPickerOpen` public (matching the Select family `IsDropDownOpen` precedent) so Semantic Parts previews can open and pin the picker popup.
  - Align the InfoPickerInput pinned-open overlay suppression with the Select family: the light-dismiss flag is assigned as a local value before the popup opens (Avalonia reads it only at open time), and the pinned popup no longer keeps an `OverlayInputPassThroughElement`, so a lingering overlay can no longer make everything outside the input box inert. The same alignment is applied to Mentions and AbstractColorPicker.
  - Relay the owner root `BorderBrush` onto `AddOnDecoratedBox` as a `LocalValue` (unset value clears the relay and restores the shared state machine), mirroring the NumericUpDown root-border relay so root-level Semantic customization can recolor the trigger frame.
- Theme
  - Make the shared `ArrowDecoratedBoxTheme` content decorator consume `BorderBrush` / `BorderThickness` with a zero default thickness, so the popup-root Semantic Part can paint the popup frame border while every built-in popup (Date/Time pickers, ColorPicker, ToolTip, flyouts, DataGrid filter flyouts) keeps its borderless visual.
  - Add the `:bordered` pseudo-class to `AbstractArrowDecoratedBox` (set when `BorderThickness` is non-default) and hide the floating arrow through the ControlTheme while bordered: the built-in visuals cannot fuse the arrow with a custom border, so a bordered popup renders as a clean panel.
  - Cap `PART_InfoInputBox` with a per-size-type `MaxHeight` (`FontHeightLG` / `FontHeight` / `FontHeightSM`, `Custom` stays natural) so Semantic Style setters on the inputs participate in natural measurement without breaking the AddOnDecoratedBox size-type height baseline.
- Gallery
  - Add the DatePicker Semantic Parts tab with a pinned-open range preview (dual month, both inputs and prefix) and localized part descriptions; migrate the showcase host to `GalleryShowCaseHost` per the standard Semantic Part page model. The preview stage asks for a 560px floor (`PreviewStageMinHeight`) with a top-aligned anchor so the tall dual-month popup opens downwards instead of flipping over the page tabs.
  - Fix the shared `SemanticPartPreviewLayoutPanel` height contract: the template content row now passes the host height clamp through to the panel, the stage floor moves into the panel (`PreviewStageMinHeight`, shrinkable under the clamp), so a tall preview can no longer push the parts pane past the visible viewport and the part list can always scroll to its last item.
  - Add the "Custom Semantic Part styling" example with version-gated badge (`GalleryVersionInfo.DisplayVersion`), covering single-picker input italic / prefix / suffix / popup-root styles and range-picker root border / input / secondary-input / cell / popup-footer / popup-root styles; replace the stale hardcoded example badges.
- Tests
  - Add `DatePickerSemanticPartTests` covering descriptor shape for both owners, host / shared / runtime-assembly marker inventories, default-theme non-consumption, generated style hits for both owners, popup marker exposure (single, dual-month, timed single-month), cell marker survival across rebuild and reopen, footer visibility marker stability, and the Small-size semantic padding height-baseline regression.
  - Update `DatePickerShowCasePageTests`, `DatePickerShowCaseExamples.snapshot` and the catalog order / coverage baselines for the migrated host, semantic preview template, added example and new localization entries.

## 2026-09-04

- Behavior
  - Apply the shared InfoPickerInput pinned light-dismiss suppression before the first DatePicker or RangeDatePicker Popup open and restore the template default after unpinning.
- Tests
  - Cover a DatePicker pin request made before template materialization, including physical open state and unpin restoration.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record InfoPickerInput as the semantic owner for DatePicker.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-08-23

- Architecture
  - Align DatePicker and RangeDatePicker input surfaces with the shared `AbstractTextInput` / `InputControlFrame` model.
  - Keep picker and calendar state in DatePicker while projecting native validation, FormStatus and explicit status through the shared frame.

## 2026-08-03

- Implementation
  - Use the shared internal `InfoPickerTextBox` for DatePicker input visuals, keeping padding and text-presenter spacing in the child theme instead of crossing the child template from DatePicker themes.

## 2026-07-30

- Docs
  - Define the inclusive `MinDate` / `MaxDate` contract shared by DatePicker and RangeDatePicker, including PickerMode normalization and invalid-boundary convergence.
  - Define presenter-owned range synchronization so Calendar bounds are applied before valid selected values and out-of-range controlled values are not written back.
  - Specify visible disabled cells, bounded panel navigation, Today/Now/Confirm guards, dual-panel range behavior, and reuse of existing disabled-state tokens.

## 2026-07-16

- Changed
  - Make DatePicker and RangeDatePicker preferred input width ignore placeholder text and reserve from a stable formatted value baseline.
  - Keep default DatePicker and RangeDatePicker width at an Ant Design style input baseline for Date, Week, Month, Quarter and Year modes when `Format` is not set.
  - Render long TextBox placeholder text with character ellipsis inside the reserved input area.
- Docs
  - Clarify that DatePicker and RangeDatePicker default input width is reserved from a formatted value baseline, not from placeholder text.
  - Document that non-Date picker modes keep a stable Ant Design style input baseline unless an explicit `Format` is provided.
  - Document that long placeholder text is ellipsized inside the reserved input area and must not resize the control.

## 2026-07-05

- API
  - Make `DatePicker.SelectedDateTime` default to `BindingMode.TwoWay` while preserving Avalonia data validation support.
- Gallery
  - Add a `v6.0.8` `SelectedDateTime` binding example showing ViewModel synchronization without explicit `Mode=TwoWay`.
- Docs
  - Document `SelectedDateTime` as the single-value controlled Form value contract.

## 2026-07-04

- Docs
  - Document the `PickerDisplayDate` panel display anchor contract for keeping committed values, default selected values and popup display position separate.
  - Clarify that internal CalendarView `DisplayDate` state is not the outer DatePicker selected value contract.

## 2026-07-02

- API
  - Add `DatePickerMode` and `PickerMode` to `DatePicker` and `RangeDatePicker` for Date, Week, Month, Quarter and Year selection granularity.
- Changed
  - Propagate picker granularity through presenter templates into CalendarView state, panel model generation and selection normalization.
  - Add a dedicated quarter panel model rendering Q1-Q4 instead of using the month panel as a substitute.
  - Render `PickerMode=Quarter` with a compact one-row quarter panel instead of inheriting the 12-slot year panel height.
  - Render `PickerMode=Week` as an 8-column week panel with an ISO week number column and continuous selected-week and hover-week row highlights.
  - Render range committed and hover preview states for Month, Quarter and Year picker cells with the same endpoint and middle-cell model as Date mode.
  - Route Month, Quarter and Year panel hover through `Calendar.NotifyHoverDateChanged` so range inputs and popup preview update from the same CalendarButton interaction.
  - Keep `RangeDatePicker` popup panels dual-pane for Week, Month, Quarter and Year picker modes.
  - Normalize non-date committed values to week start, month start, quarter start or year start while keeping `DateTime?` as the value contract.
  - Make time selection effective only for `PickerMode=Date`.
  - Reserve input width by picker granularity so selected and hover text do not resize the input.
- Gallery
  - Update the basic DatePicker showcase to display Date, Week, Month, Quarter and Year modes.
- Docs
  - Document the PickerMode granularity model and CalendarView target panel mapping.

## 2026-07-01

- Docs
  - Add CalendarView system optimization design covering one-way state flow, panel models, renderer ownership, generated container lifecycle and verification matrix.
  - Add CalendarView system optimization implementation plan with test-first development tasks and verification checkpoints.
  - Link CalendarView optimization design from DatePicker overview and implementation docs.
- Changed
  - Add the first CalendarView state/model/controller foundation and mirror Calendar/RangeCalendar property state into a normalized `CalendarViewState`.
  - Isolate CalendarItem pointer tracking behind an explicit lifecycle helper and remove fixed `Children[7]` month bounds dependency.
  - Rebuild CalendarView month, year and decade button rendering around panel models, renderer-owned visual updates and explicit generated container lifecycle.
  - Remove CalendarView range highlight grid scans and selection-range suppression side effects.
  - Align DatePicker and RangeDatePicker input width reservation with the effective date/time format so selected and hover preview text no longer resize the input.
  - Make range picker inner layout stretch to the reserved range width while preserving constrained shrink behavior.
  - Split CalendarView committed range state from hover preview state while keeping hover preview endpoints visually aligned with range endpoints.
  - Preserve the active range part before endpoint values reach the calendar so opening or selecting the end part no longer lets the start date rewind the displayed months.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `DatePicker`.
  - Align generated output paths with `controls/date-picker/index-cn.md` and `controls/date-picker/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete DatePicker desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish DatePicker desktop architecture documentation under `docs/controls/desktop/data-entry/date-picker/overview.md`.
  - Add DatePicker implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add DatePicker control-level changelog.
  - Add DatePicker Token documentation covering DatePickerToken.

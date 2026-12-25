# Cascader Changelog

本文档记录 Cascader 控件级设计、API、主题契约、Token 和实现结构的变化。
它不替代仓库根目录 CHANGELOG.md，也不作为正式版本发布说明。

## 2026-12-24

- `item`、`itemContent`、`itemRemove` 的 `SelectorRoute` 改为逐级路由 `/template/ .semantic-scope-tags /template/ .semantic-scope-tag-panel > .semantic-item`，标签框模板的两个标签面板新增 `semantic-scope-tag-panel` 锚点。每个实例的 class activator 约减少 89%，嵌套在 owner 内容中的同类控件的标签不再被命中。

## 2026-12-23

- 增加 `IsCheckStrictly`，支持独立勾选与联动勾选之间切换。

## 2026-12-22

- Fixed
  - 修复紧凑高度下已选路径文字偏移和多选标签被裁切的问题。

## 2026-12-20

- API
  - 清除按钮开关 `IsAllowClear` 改名为 `IsClearButtonEnabled`，对应的属性字段改名为 `IsClearButtonEnabledProperty`。默认值仍为 `false`。

## 2026-12-18

- `IsDropDownOpen` 默认双向绑定，取消开关时恢复绑定源。使用 `CascaderInputStyle` 同时定制单选和多选搜索框。普通标签与折叠数量标签共用 `MultipleItemBg` 和 `FilledMultipleItemBg`。
- Cascader 与 CascaderView 统一以 `HighlightMode`、`HighlightFontWeight`、`HighlightForeground` 和 `HighlightBackground` 设置命中路径样式。外观变化保留过滤结果。
- 自定义节点实现 `ICascaderOption.SetParentNode`。内置节点通过集合维护只读父引用，移除时仅解除仍指向原父节点的引用。

## 2026-12-15

- 破坏性变更。将 `Cascader.OptionsSource` 的 CLR 类型收紧为 `IEnumerable<ICascaderOption>?`，与属性注册一致。非泛型来源需提供类型化集合。自定义 `ICascaderOption` 必须实现 `UpdateParentNode`，传入 `null` 表示解除父引用。使用旧程序集编译的调用方需重新编译。
- 统一路径解析和换源重映射，清除失效选择。修正子项替换和清空后的父引用、弹层首次打开时的预选回显、集合原地修改与行重挂后的状态同步。
- 子树勾选统一汇总祖先状态，按有效选项处理禁用和数量限制。视图在勾选状态更新后触发 `SelectedOptionsChanged`。
- 搜索期间跟踪可观察分支变化。异步失败可重试，空结果可结束展开，过期结果不再写入旧节点。

## 2026-12-14

- Cascader 从 AbstractSelect 继承的弹层开关统一采用 `Is` 前缀。`ShouldUseOverlayPopup` → `IsOverlayPopupEnabled`。

- Changed
  - TreeSelect 与 Cascader 共用 `HierarchicalSelectDecoratedBox` 和多选布局主题。下拉打开时，边框颜色按各自宿主的 Token 作用域解析。

## 2026-12-13

- 将 FilterHighlightStrategy 迁移为 FilterHighlightMode 与 IsFilterHighlightBoldEnabled。搜索结果模板读取路径显示选项，加载前输入的查询在加载时应用。
- 修复离树换源时旧过滤结果、行绑定和回收池中的呈现器保留已替换选项的问题。

## 2026-11-21

- Token：新增 `OptionMargin`（默认 0）与 `OptionBorderRadius`（默认 `BorderRadius`，此前主题直接读 `CascaderViewItem` 作用域的
  `BorderRadius`）。PrimeNG Aura 与 Select 一致：选项圆角 4、上下各 1px 外边距（行间 2px，`list.gap`），`MenuPadding` 相应减 1；
  Lara、Nora 选项为直角无间隙。Ant Design 外观不变。

- Token：`AbstractSelectInputToken` 新增 Own Token `InputFontSizeSM`（小号选择框字体，默认 `FontSize`，与 antd 一致），Cascader 的 Small 字号改读它。Ant Design / Shadcn 渲染不变；PrimeNG 取 `FontSizeSM`（PrimeUIX `form.field.sm.font.size`，12px），Small 占位文字和选中值与 Small LineEdit 同字号。

## 2026-11-15

- Motion
  - 选中项文字（`Foreground`）与选中背景同时过渡（`MotionDurationMid`，仅 `IsMotionEnabled` 时），实色选中底色下不再先变色。

## 2026-11-11

- Theme
  - 焦点样式对齐 Ant Design：主题设置空 `FocusAdorner`，键盘聚焦不再叠加全局方框，焦点只由 frame 的主色边框与 `Outlined` 外发光表达。
- Fixed
  - 嵌入式 `SelectFilterTextBox` 设置空 `FocusAdorner`；空前缀 add-on 不再保留缩进与间距。
  - 宿主主题设置 `ClipToBounds=False`，`Outlined` focus 外发光不再被宿主裁剪。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。

## 2026-11-08

- Changed
  - 主题改读 Cascader 的有效 Global Token；`CascaderView` / `CascaderViewItem` 以各自 identity 读取 Global Token。见 [Cascader Token](token.md) §7。
  - 根 `BorderBrush` / `Background` 经输入帧投射，移除 LocalValue 中继；装饰盒主题删除与输入帧重复的状态样式。
- Fix
  - 聚焦阴影不再被 Cascader 根裁剪；禁用选项前缀图标改用 `ColorTextDisabled` 着色。

## 2026-11-04

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - 从 AbstractSelect 继承 OpenMotion/CloseMotion，作用于完整根弹层，不用于每列候选的独立展开。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Select/Picker 对应的上下方 Slide、Mid 时长及实际 Popup 的主题接入责任。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-10-18

- Behavior
  - Use data-owned active paths and same-column sibling navigation; activate branches without entering their child column, support RTL and root-level return/close.
  - Open with Down/Enter/Space, submit only an explicit valid candidate, close after permitted parent selection, and toggle subtree checks for multi-select without closing.
  - Preserve valid search candidates by full path, include selectable parent paths, and keep IME/caret editing separate from candidate commands.
- Implementation
  - Complete Enter down/up cycles and retain the inline search input while rebuilding selected tags, preserving focus and preventing repeated commits.
- Gallery
  - Connect both external search examples to the shared keyboard implementation and coordinate search versus confirmation.

## 2026-10-04

- Fix
  - Remove inherited ListBox item dividers from Cascader search-result dropdown options.

## 2026-09-16

- Behavior
  - Relay the owner root `BorderBrush` / `Background` onto the `CascaderAddOnDecoratedBox` frame as local values, so an owner-scoped root setter reaches the visible outline instead of being silently ignored. The frame theme's state setters outrank a `TemplateBinding`, so the relay must use `BindingPriority.LocalValue` from code; it carries an ownership flag and only clears a slot when this control wrote it.
  - Bind `IsMotionEnabled` onto the `CascaderAddOnDecoratedBox` frame (`TemplateBinding`); it was previously only propagated to the inner `SelectHandle`.

## 2026-09-05

- Theme
  - Apply the reused SelectToken `MultiModePrefixIndent*` values as the extra left `Margin` of `PART_ContentLeftAddOn` in `CascaderAddOnDecoratedBoxTheme` for `IsMultiple=True` with a non-empty selection, aligning the multiple-mode prefix with the single-mode horizontal padding (same fix as Select / TreeSelect).

## 2026-09-03

- Architecture
  - Publish the Cascader Semantic Part contract with thirteen parts (`root`, `prefix`, `content`, `placeholder`, `input`, `suffix`, `clear`, `item`, `itemContent`, `itemRemove`, `popup.root`, `popup.list`, `popup.listItem`) aligned with the Ant Design Cascader semantic structure; see `Cascader.SemanticParts.cs` and `semantic-part.md`.
  - Resolve multiple-selection tag parts through the shared tag mechanism: `item` markers are injected when `SelectTagAwareTextBox` creates tag containers, and `itemContent` / `itemRemove` markers live in `TagTheme.axaml` (`SelectTag : Tag`); the generator's cross-nested validation now chains through a declared RuntimeCreated sibling part's ContractType.
  - Anchor trigger-part markers in the host template (`CascaderTheme.axaml`) projected into `CascaderAddOnDecoratedBox`, reusing the shared `AddOnDecoratedBoxTheme` scope anchors for `prefix` / `suffix`.
  - Publish the inline prefix presenter against the `ContentLeftAddOn` public API via a `$parent[atom:Cascader]` compiled binding: template-inflated property-value subtree nodes carry no `TemplatedParent`, so a `TemplateBinding` there resolves to nothing and the prefix falls back to the boxed outer add-on rendering.
  - Validate the `clear` part across the nested owner boundary (`CrossNestedOwners=true`): the physical clear button marker lives in the shared `SelectHandleTheme.axaml`.
  - Keep the cascade menu columns and items runtime-created: `CascaderView` injects `popup.list` markers on child level lists, and `CascaderViewLevelList` / `CascaderViewFilterList` inject `popup.listItem` markers at container creation.
- API
  - Promote `AbstractSelect.IsPopupPinnedOpen` from internal to public (mirroring `AbstractAutoComplete`) so pinned-open popups can be declared from AXAML.
  - Align the pinned-popup light-dismiss mechanism with `AbstractAutoComplete` at the `AbstractSelect` level: suppress the mask in `OnPropertyChanged` and `OnApplyTemplate` before any open, drive template-applied opens through `OpeningDropDown`, sync `IsDropDownOpen=false` on `PopupClosed` (covering light-dismiss closes), and drop the Cascader template's `IsOpen` template binding so the popup is opened purely by code after the suppression.
- Behavior
  - Make the dropdown arrow indicator color customizable through the `suffix` semantic part style: `SelectHandleTheme` now derives the indicator brush from the inherited `TextElement.Foreground`, and the shared `AddOnDecoratedBoxTheme` supplies `ColorTextQuaternary` as the suffix area default, so setting `TextElement.Foreground` on `CascaderSuffixStyle` recolors the arrow while unstyled controls keep the previous quaternary appearance. The mechanism applies to every `SelectHandle` host (Cascader, Select, TreeSelect).
  - Paint the `Filled` variant background across the full border box (`AddOnDecoratedBoxTheme.axaml` switches the content frame to `OuterBorderEdge` for `StyleVariant=Filled`): the variant keeps a 1px transparent border as height compensation, so the previous `InnerBorderEdge` fill rendered 2px shorter than the `Outlined` frame (30px instead of 32px at Middle). The fix applies to every control sharing `AddOnDecoratedBox` (Cascader, Select, LineEdit, AutoComplete, date/time pickers).
- Gallery
  - Add the Cascader Semantic Parts tab with a pinned-open preview and localized part descriptions; migrate the showcase host to `GalleryShowCaseHost` per the standard Semantic Part page model.
  - Add the "Custom Semantic Part styling" example (aligned with the upstream semantic styling demo): object-style and variant-conditioned Cascader part styles covering prefix / placeholder / popup root / popup list item.
- Tests
  - Add `CascaderSemanticPartTests` and `CascaderPinnedPopupTests` covering descriptor shape, template marker inventory, generated style hits, popup part resolution and marker stability across reopen and source reset.
  - Add `AddOnDecoratedBoxVariantTests` asserting the `Filled` frame paints `OuterBorderEdge` while `Outlined` keeps `InnerBorderEdge`, and both variants stay 32px tall at Middle.
  - Add `SelectHandleIndicatorColorTests` covering the arrow indicator default (`ColorTextQuaternary` on Cascader and Select) and the `suffix` semantic style override reaching the presented icon.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record AbstractSelect as the semantic owner for Cascader.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-08-23

- Architecture
  - Align Cascader and `CascaderAddOnDecoratedBox` with the shared `InputControlFrame` surface owner.
  - Keep cascade, filter, popup and option state in Cascader while reusing shared input status and Form/native validation semantics.

## 2026-08-19

- Behavior
  - Make pointer movement and keyboard navigation share one active candidate in both ordinary tree columns and filtered path results.
  - Preserve hover-triggered expansion while excluding disabled, hidden, and loading nodes from active candidate ownership.
  - Make `Enter` commit the filtered or tree candidate represented by the single active visual state.
- Theme
  - Remove independent pointer-over candidate highlighting while preserving expanded and selected visual precedence.
- Tests
  - Add mixed pointer/keyboard and pointer-to-`Enter` coverage for tree and filtered modes.

## 2026-07-05

- API
  - `SelectedOption` 和 `SelectedOptions` 默认 binding mode 调整为 `TwoWay`，并启用 Avalonia data validation。
  - 继承 `IsShowOverflowTip`、`OverflowTipDelay` 和 `OverflowTipPlacement`，用于单选路径和多选 tag 溢出提示。
- Implementation
  - `SelectedOptions` 支持 `INotifyCollectionChanged` 原地集合变化，同步刷新 tag 展示、选中计数、空状态、Form value 和内部 CascaderView 勾选状态。
  - 内部 CascaderView 选择同步改为差量勾选 / 取消，避免外部集合变化时先清空再重选。
  - 单选路径文本、过滤态路径显示和多选 tag 接入共享 `OverflowTip` behavior，只在视觉溢出时使用 `ToolTip`，并支持配置提示位置。
  - 单选路径和过滤输入的溢出 tooltip 以外层 `CascaderAddOnDecoratedBox` 为定位基准，避免按内部文本 padding 对齐。
- Gallery
  - 新增 `SelectedOption / SelectedOptions` 双向绑定示例，标记 `v6.0.8`。

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Cascader`.
  - Align generated output paths with `controls/cascader/index-cn.md` and `controls/cascader/semantic-cn.md`.

## 2026-06-23

- Docs
  - 新增 Cascader 控件文档集，记录控件定位、数据节点模型、级联展开、选择 / 勾选、异步加载、过滤、Token 和兼容性不变量。
  - 记录绑定型选项模型边界，明确 `CascaderOption` 保持轻量数据对象定位。
  - 补齐 Cascader 设计文档中的外层 public API、内部 CascaderView 事件、template part、伪类、单选 / 多选状态流、过滤、默认路径、Form、Token 使用和分层验证策略。
  - 在 Data Entry 分类入口登记 Cascader 文档。
- API
  - 新增 `BindableCascaderOption`，用于选项属性需要作为 Avalonia binding target、`DynamicResource` 或 scoped resource host 的场景。
- Implementation
  - `CascaderViewItem` 接入绑定型选项的 owner resource host attach/release、属性同步和 checked / expanded 反写。
  - `CascaderViewLevelList` 在容器准备和清理路径管理绑定型选项生命周期，回收容器时先释放订阅再清空容器值。
- Tests
  - 新增绑定型选项 parent 维护、容器同步、资源宿主优先级和 WeakReference 生命周期覆盖。

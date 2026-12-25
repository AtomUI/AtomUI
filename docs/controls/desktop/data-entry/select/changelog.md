# Select Changelog

本文档记录 Select 控件级设计、API、主题契约、Token 和实现结构的变化。
它不替代仓库根目录 CHANGELOG.md，也不作为正式版本发布说明。

## 2026-12-25

- 弹层列表和列表项改为逐级匹配直接子节点，减少后代选择器创建的类监听器。

## 2026-12-24

- `item`、`itemContent`、`itemRemove` 的 `SelectorRoute` 改为逐级路由 `/template/ .semantic-scope-tags /template/ .semantic-scope-tag-panel > .semantic-item`，标签框模板的两个标签面板新增 `semantic-scope-tag-panel` 锚点。每个实例的 class activator 约减少 89%，嵌套在 owner 内容中的同类控件的标签不再被命中。

## 2026-12-23

- 批量输入仅处理当前选择器自己的搜索框，选项模板里的独立编辑器不触发选中。
- 自动化位置和总数排除分组标题及已隐藏的选项。
- 选择器允许 Tab 访问清除按钮，虚拟选项提供自动化名称、位置及总数。
- 新增 `TokenSeparators`、`TokenParser` 和 `TokensRejected`，支持筛选框批量选择和创建标签。

## 2026-12-22

- Fixed
  - 修复低高度下单选文字偏移和多选标签被裁切的问题，清除显式内边距后恢复对应模式的主题默认值。

## 2026-12-20

- API
  - 清除按钮开关 `IsAllowClear` 改名为 `IsClearButtonEnabled`，对应的属性字段改名为 `IsClearButtonEnabledProperty`。默认值仍为 `false`。

## 2026-12-18

- Select 通过 `OptionsProvider` 或 `Populating` 按输入查询。新增 `QueryDelay`、`QueryTimeout` 和 `Populated`。搜索开关使用 `IsSearchEnabled`，用户选中后是否清空由 `IsSearchClearedOnSelect` 决定。
- `IsDropDownOpen` 默认双向绑定，取消开关时恢复绑定源。使用 `SelectInputStyle` 同时定制单选和多选搜索框。普通标签与折叠数量标签共用 `MultipleItemBg` 和 `FilledMultipleItemBg`。

## 2026-12-14

- AbstractSelect 的弹层开关和 Select 的自动滚动选项统一采用 `Is` 前缀。`ShouldUseOverlayPopup` → `IsOverlayPopupEnabled`、`AutoScrollToSelectedOptions` → `IsAutoScrollToSelectedOptions`。

- 候选列表在提交前重新检查当前视图、分组、禁用状态和限选条件。没有活动候选时，Enter 不再复用旧选择。

## 2026-12-13

- 新增 `SelectToken.FilledMultipleItemBg`，区分 Filled 输入框和标签的底色。PrimeNG 与 Shadcn 在浅色和深色主题下分别取值。
- 移除 `AbstractSelect.IsDefaultOpen` 和注册字段。Select、TreeSelect、Cascader 的初始展开统一使用 `IsDropDownOpen="True"`。
- `Select.Filter` 默认使用忽略大小写的子串匹配。需要服务端独立筛选时显式设置 `Filter="{x:Null}"`。多选和标签搜索默认在选中后清空，设 `IsAutoClearSearchValue="False"` 可保留查询。
- 启用 `IsDefaultActiveFirstOption` 后高亮首个可用项。支持覆盖 `OptionFontSize`、`EmptyIndicatorPadding` 和 `MaxTagPlaceholder`。固定数量折叠只创建需要显示的标签。
- 内置加载器调用前触发可取消的 `OptionsLoading`。取消或替换请求时忽略过期结果。仅当前选择模式的变化通知表单和 `SelectionChanged`。
- 同键换源优先保留原实例，依序匹配其余条目。修正数量上限、响应式折叠、键盘开关、弹层跟宽和重复展开通知。
- `SelectInputStyle` 同时命中单选与多选搜索框。Gallery 补齐下划线样式。

## 2026-12-10

- 普通 Select 的鼠标、键盘及程序打开请求共用异步加载流程。当前请求成功且有候选时打开，失败后可重试，超时或失效的请求不能覆盖新数据。
- 弹层关闭后复用候选列表，替换模板和卸载时解除旧列表的绑定与订阅。
- 候选集按源集合变更增量更新。删除选项和关闭标签按实例同步当前选择，换源后保留有效选择并合并 Form 通知。

## 2026-11-30

- 默认模板使用 `Placement` 计算的下拉位置，上方展开及对齐设置会传到实际弹层。

## 2026-11-22

- Token：输入框外框形态不再经 `AppearanceSettings` 传入，改为公开 Own Token `SelectToken.TransparentOutlineBorder`、`BottomOutlineBorder`、`MutedSelectIndicator`（默认 `false`，见
  [Token 设计](token.md)）。各设计语言渲染不变。

## 2026-11-21（勾选图标）

- Token：`SelectToken` 新增 `OptionSelectedIndicatorColor`（多选下选中项的勾选图标颜色，默认 `ColorPrimary`）。PrimeNG 取
  `OptionSelectedColor`（`highlight.color`），修复 noir 实心选中背景上勾选不可见。Shadcn 的勾选为 muted 前景色，与官方
  SelectItem 的 `text-muted-foreground` 一致，不变。

## 2026-11-21（下拉间隙）

- PrimeNG：下拉面板与输入框的间隙在三个预设中都与 DropdownButton 的菜单一致（可见边缘相距 `MarginXXS`），`Popup.MarginToAnchor`
  为 `MarginXXS` 加面板外侧 1px 描边环的宽度。官方 `anchor.gutter` 为 2（Nora 0，面板边框叠在输入框边框上）。Select、ComboBox、
  Cascader、TreeSelect、AutoComplete、Mentions 与日期 / 时间选择器共用该值。

## 2026-11-21

- Token：新增 Own Token `OptionBorderRadius`（选项背景圆角，默认 0，保持原直角，Ant Design / Shadcn 不变）。
- PrimeNG Aura：选项圆角 4（`list.option.border.radius` = `border.radius.sm`），选项间距 2（`list.gap`，以选项背景上下各内缩 1 实现，面板内边距相应为 4,3），primeng.dev 实测。Lara / Nora 官方为直角、无间距，不变。
- Token：`AbstractSelectInputToken` 新增 Own Token `InputFontSizeSM`（小号选择框字体，默认 `FontSize`，与 antd 一致），Select 的 Small 字号改读它。Ant Design / Shadcn 渲染不变；PrimeNG 取 `FontSizeSM`（PrimeUIX `form.field.sm.font.size`，12px），Small 占位文字和选中值与 Small LineEdit 同字号。

## 2026-11-20

- Fixed
  - 多选标签（SelectTag）文字改读所属选择器的 `ColorText`，不再沿用独立 Tag 的默认文字色；主题把 Tag 默认色配为实心填充时，选择器浅色标签底上的文字仍可读。Ant Design 与 Shadcn 外观不变。
- Performance
  - 读取可继承主题输入的 Setter 由反射绑定改为编译绑定（`{CompiledBinding $self.(...)}`），数据流与优先级不变，渲染不变。涉及 `SelectTag` 的标签输入。

## 2026-11-11

- Theme
  - 焦点样式对齐 Ant Design：主题设置空 `FocusAdorner`，键盘聚焦不再叠加全局方框，焦点只由 frame 的主色边框与 `Outlined` 外发光表达。
- Fixed
  - 多选标签前留出的 11 DIP 空白：空前缀 add-on 的外层 `AddOnContentPresenter` 现在跟随内层可见性，不再保留前缀缩进与面板间距，标签距边框与 Ant Design 一致。
  - 嵌入式 `SelectFilterTextBox` 设置空 `FocusAdorner`，搜索框聚焦时不在外框内部绘制方框。
  - 宿主主题设置 `ClipToBounds=False`：`Outlined` focus 外发光绘制在 frame 外侧，此前被 `TemplatedControl` 默认裁剪丢弃。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。

## 2026-11-08

- Changed
  - 主题改读 Select 的有效 Global Token：`Controls[Select]` 的覆盖作用于输入表面、下拉候选项、弹层框体、多选标签区和手柄；共用部件读取宿主有效值。见 [Select Token](token.md) §7。
  - 根 `BorderBrush` / `Background` 经输入帧 `HostBorderBrush` / `HostBackground` 投射，移除 `AbstractSelect.RelayRootSurfaceBrush` 的 LocalValue 中继；`SelectAddOnDecoratedBoxTheme` 删除与输入帧重复的状态样式，只保留展开激活边框。
  - `OptionPadding` 接入候选行内边距；`SelectAffixPadding`、`FixedItemMargin` 标为 Reserved。
- Fix
  - 候选行 `OptionHeight` 与内边距此前被 ListViewItem 尺寸触发样式遮蔽，现在生效；弹层最大高度按 `OptionHeight` 计算。
  - 候选行默认文本色改为 `ColorText`（原为 ListView 的 `ColorTextSecondary`），对齐 antd。
  - 聚焦阴影不再被 Select 根裁剪；过滤输入跟随宿主字号。

## 2026-11-04

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - AbstractSelect 声明 OpenMotion/CloseMotion，Select、Cascader、TreeSelect 继承同一配置契约。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Select/Picker 对应的上下方 Slide、Mid 时长及实际 Popup 的主题接入责任。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-10-04

- Fix
  - Remove inherited ListView item dividers from Select dropdown options while preserving the standard ListView divider contract.

## 2026-09-16

- Behavior
  - Relay the owner root `BorderBrush` / `Background` onto the `SelectAddOnDecoratedBox` frame as local values, so an owner-scoped root setter reaches the visible outline instead of being silently ignored. The frame state machine owns those two property slots, and the frame theme's `:focus-within` / `[IsInnerBoxHover]` setters outrank a `TemplateBinding`, so the relay must use `BindingPriority.LocalValue` from code. The relay carries an ownership flag and only clears a slot when this control wrote it.
  - Bind `IsMotionEnabled` onto the `SelectAddOnDecoratedBox` frame (`TemplateBinding`). It was previously only propagated to the inner `SelectHandle`, so the frame kept its `BorderBrush` / `Background` transitions on even with motion disabled; a `SolidColorBrush` transition then keeps its value ahead of the relay's local value and the root customization appeared not to apply.

## 2026-09-05

- Fix
  - Restore the built-in empty indicator for the dropdown: `SelectCandidateList.ConfigureEmptyIndicator()` now maintains `IsDefaultEmptyIndicatorVisible` like the `ListView` base, so an empty or fully filtered candidate list shows the default `Empty` (`PresetImage=Simple`, localized No data) instead of a blank panel, matching Ant Design's default `notFoundContent`.
  - Wire `AbstractSelect.IsShowEmptyIndicator`, `EmptyIndicator` and `EmptyIndicatorTemplate` to the candidate list in `EnsurePopupContent()`; a custom empty indicator is honored and hides the default one. `EmptyIndicatorPadding` stays unwired (same as TreeSelect) so the theme per-size padding remains effective.
- Theme
  - Add `MultiModePrefixIndent` / `MultiModePrefixIndentSM` / `MultiModePrefixIndentLG` tokens and apply them as the extra left `Margin` of `PART_ContentLeftAddOn` in `SelectAddOnDecoratedBoxTheme` for Multiple / Tags mode with a non-empty selection.
  - The content frame keeps the small multi-mode left padding for the tag area while the prefix (ContentLeftAddOn) aligns with the single-mode horizontal padding, matching Ant Design's selector-padding + prefix-margin model.
- Tests
  - Add headless tests for the empty dropdown indicator (default shown, custom honored, `IsShowEmptyIndicator=false` respected).
  - Add headless layout tests asserting Multiple / Tags prefix left inset equals the Single mode inset, and a SelectToken unit test asserting `MultiModePadding*.Left + MultiModePrefixIndent*.Left == SingleModePadding*.Left` per size.

## 2026-09-04

- Architecture
  - Publish the Select Semantic Part contract with thirteen parts (`root`, `prefix`, `content`, `placeholder`, `input`, `suffix`, `clear`, `item`, `itemContent`, `itemRemove`, `popup.root`, `popup.list`, `popup.listItem`) aligned with the Ant Design Select semantic structure; see `Select.SemanticParts.cs` and `semantic-part.md`.
  - Anchor trigger-part markers in the host template (`SelectTheme.axaml`) projected into `SelectAddOnDecoratedBox`, reusing the shared `AddOnDecoratedBoxTheme` scope anchors for `prefix` / `suffix`.
  - Resolve multiple-selection tag parts through the shared tag mechanism: `item` markers are injected when `SelectResultOptionsBox` creates tag containers, and `itemContent` / `itemRemove` markers live in `TagTheme.axaml` (`SelectTag : Tag`); the generator's cross-nested validation chains through the declared RuntimeCreated `item` sibling part's ContractType.
  - Keep the popup root static while injecting the candidate list at runtime: `popup.root` is the static `PopupFrame` border child of `PART_Popup`, `popup.list` markers are injected in `EnsurePopupContent`, and `popup.listItem` markers are injected at `SelectCandidateList` container creation.
  - Resolve `PopupFrame` from `Popup.Child` at point of use instead of caching it in a field: template re-application in a pinned-open state inflates a fresh `Popup` whose static frame becomes the new `Popup.Child`, so a cached reference previously pointed at the stale frame and rejected the candidate list as "already has a parent".
- Gallery
  - Add the Select Semantic Parts tab with a pinned-open preview and localized part descriptions; migrate the showcase host to `GalleryShowCaseHost` per the standard Semantic Part page model.
  - Add the "Custom Semantic Part styling" example (aligned with the upstream semantic styling demo): object-style and variant-conditioned Select part styles covering prefix / placeholder / suffix / popup root / popup list item.
- Tests
  - Add `SelectSemanticPartTests` covering descriptor shape, template marker inventory, default-theme non-consumption, generated style hits, tag part style hits, inline prefix presentation and popup part marker exposure.
  - Update `SelectShowCasePageTests` and `SelectShowCaseExamples.snapshot` for the migrated host, added example and semantic preview template.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record AbstractSelect as the semantic owner for Select.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-08-23

- Architecture
  - Align Select input surfaces with the shared `InputControlFrame` / `AddOnDecoratedBox` composition.
  - Keep selection, candidate, popup and result state in Select while using the shared EffectiveStatus and Form/native validation pipeline.
  - Pair `SelectHandle` Form feedback observation with logical attach/detach so reused Select input surfaces reconnect deterministically.

## 2026-08-19

- Design
  - Generalize `candidate-interaction-design.md` from the Select-specific implementation into the shared contract for Select, AutoComplete, Mentions, ComboBox, and Cascader candidate lists.
  - Record the explicit boundary for TreeSelect, DatePicker/Calendar, and TimePicker state models so their tree selection, range preview, focus, and current-value semantics are not replaced by list hover suppression.
- Tests
  - Align family-level verification with pointer-to-keyboard, keyboard-to-pointer, `Enter`, disabled candidate, lifecycle, and projection invariants.

## 2026-08-18

- Design
  - Define a single active candidate shared by pointer movement and keyboard navigation across `Single`, `Multiple` and `Tags` modes.
  - Separate active candidate, committed selection and Avalonia pointer hit state so the visual target and `Enter` commit target remain identical.
  - Define pointer hot-path, keyboard scrolling, virtualization projection, lifecycle invalidation and selected-visual precedence invariants.
- Docs
  - Add `candidate-interaction-design.md` and synchronize the Select overview and implementation maintenance boundaries.

## 2026-07-05

- API
  - Add `IsShowOverflowTip`, `OverflowTipDelay` and `OverflowTipPlacement` to the Select family input surface for selected result overflow tooltips.
- Theme
  - Wire overflow tooltip behavior and placement to single selected text and multiple selected tags through the shared `OverflowTip` attached behavior.
  - Align single selected text overflow tooltip against the outer `SelectAddOnDecoratedBox` instead of the padded inner text node.
- Docs
  - Document the overflow tooltip API, template boundary and lifecycle ownership.

## 2026-07-03

- Docs
  - Document the root ownership model for Tags dynamic options: user option sources, runtime dynamic options and effective candidate options are separate state layers.
  - Clarify that Tags runtime options must not be written into user `OptionsSource` or XAML child `Options`, preserving the ItemsSource contract.
  - Add verification expectations for `Mode=Tags` with `OptionsSource` and custom tag creation.
- Implementation
  - Move Tags runtime options into Select-owned internal state and bind the candidate list to effective options built from user options plus runtime options.
  - Preserve selected runtime tags across `OptionsSource` replacement and remap them to formal user options when an identity match appears.
- Tests
  - Add regression coverage for `Mode=Tags` with `OptionsSource`, custom tag creation and source replacement remapping.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Select`.
  - Align generated output paths with `controls/select/index-cn.md` and `controls/select/semantic-cn.md`.

## 2026-06-21

- Docs
  - Add Select control documentation set with architecture overview, implementation notes, Token design and changelog.
  - Document Select mode, option source, selection, filtering, async loading, popup lifecycle, Form / CompactSpace integration and compatibility invariants.
  - Add Select to the Data Entry control documentation index.
- Implementation
  - Reorder `Select` and `AbstractSelect` so control-owned public/protected API members stay before explicit interface regions, with private implementation methods after those contract regions.
  - Consolidate internal drop-down state restoration and candidate selection sync suppression into paired helper paths.
  - Move stable Select template part state binding to AXAML compiled ancestor binding; keep C# `BindUtils.RelayBind` only for AddOnDecoratedBox to SelectHandle hover / pressed sibling part coordination.
- Tests
  - Add Select behavior coverage for option replacement selection preservation, default value selection, Form value mapping and candidate sync suppression recovery.
  - Add Select template binding coverage for AXAML-owned right add-on / count / handle state and the remaining AddOnDecoratedBox hover / pressed relay binding.

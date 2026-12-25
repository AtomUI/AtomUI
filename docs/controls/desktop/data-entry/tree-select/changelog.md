# TreeSelect Changelog

本文档记录 TreeSelect 控件级设计、API、主题契约、Token 和实现结构的变化。
它不替代仓库根目录 CHANGELOG.md，也不作为正式版本发布说明。

## 2026-12-25

- 弹层列表限定为弹层根的直接子节点，减少后代选择器创建的类监听器。树节点仍按后代匹配，以支持多层嵌套。

## 2026-12-24

- `item`、`itemContent`、`itemRemove` 的 `SelectorRoute` 改为逐级路由 `/template/ .semantic-scope-tags /template/ .semantic-scope-tag-panel > .semantic-item`，标签框模板的两个标签面板新增 `semantic-scope-tag-panel` 锚点。每个实例的 class activator 约减少 89%，嵌套在 owner 内容中的同类控件的标签不再被命中。

## 2026-12-22

- Fixed
  - 修复紧凑高度下单选文字和多选标签错位的问题，保留自定义内边距。

## 2026-12-20

- API
  - 清除按钮开关 `IsAllowClear` 改名为 `IsClearButtonEnabled`，对应的属性字段改名为 `IsClearButtonEnabledProperty`。默认值仍为 `false`。

## 2026-12-18

- `TreeDefaultExpandedPaths` 更名为 `DefaultExpandedPaths`，接入候选树的首次展开、晚到节点和重开处理。
- 删除未生效的 `IsShowTreeLine`。改用 `IsShowLine`，候选树节点模板恢复连线绘制层。
- `IsDropDownOpen` 默认双向绑定，取消开关时恢复绑定源。使用 `TreeSelectInputStyle` 同时定制单选和多选搜索框。普通标签与折叠数量标签共用 `MultipleItemBg` 和 `FilledMultipleItemBg`。

## 2026-12-14

- TreeSelect 从 AbstractSelect 继承的弹层开关统一采用 `Is` 前缀。`ShouldUseOverlayPopup` → `IsOverlayPopupEnabled`。 复用 Avalonia 注册的 `AutoScrollToSelectedItem` 保留原名。

- Changed
  - TreeSelect 与 Cascader 共用 `HierarchicalSelectDecoratedBox` 和多选布局主题。下拉打开时，边框颜色按各自宿主的 Token 作用域解析。

## 2026-12-10

- 修复重套模板后旧弹层树仍被宿主绑定保留的问题。普通关闭后继续复用同一棵树。
- 同一根集合的增删直接传给候选树。追加兄弟节点保留在途请求，替换数据源继续按路径恢复选择。
- 选择、标签和 Form 按节点引用同步。批量赋值保留原集合，删除子树时同步清理宿主选择并保留节点自身勾选值。
- `FilterValueSelector` 参与实际过滤，在弹层打开时更换选择器也会更新结果。

## 2026-11-21

- Token：`AbstractSelectInputToken` 新增 Own Token `InputFontSizeSM`（小号选择框字体，默认 `FontSize`，与 antd 一致），TreeSelect 的 Small 字号改读它。Ant Design / Shadcn 渲染不变；PrimeNG 取 `FontSizeSM`（PrimeUIX `form.field.sm.font.size`，12px），Small 占位文字和选中值与 Small LineEdit 同字号。

## 2026-11-11

- Behavior
  - 新增键盘操作：焦点留在 TreeSelect，导航键转发给下拉树；`F4` / `Alt+↓↑` 切换下拉，↓ / ↑ / Enter 打开下拉，`Escape` 关闭；方向键只移动活动项，Enter / Space 提交，单选提交后关闭下拉。
- Implementation
  - 新增 `TreeSelect.KeyboardNavigation.cs`；下拉树设置 `Focusable=False` 与 `IsKeyboardMoveSelectionEnabled=False`，关闭浮层时清除活动项。
- Docs
  - 更新 `overview.md` 键盘行为与兼容性不变量，更新 `implementation.md` 源码结构、键盘路径、维护不变量与验证。
- Tests
  - 新增 `TreeSelectKeyboardNavigationTests`。
- Fixed
  - 候选树节点模板 `TreeSelectTreeViewItemTheme` 未把 `IsKeyboardActive` 投射到 header，键盘浏览时弹层没有活动项背景；现已投射并固定 header `Focusable=False`。
  - 多选（含可勾选）标签前多出的 11 DIP 空白：空前缀 add-on 不再保留缩进与面板间距。
- Theme
  - 焦点样式对齐 Ant Design：`TreeSelect` 设置空 `FocusAdorner` 与 `ClipToBounds=False`；`Outlined` 聚焦时 frame 叠加 `InputActiveShadow`（Error / Warning 对应状态外发光），`Filled` 不叠加；嵌入式搜索框不再绘制内部方框。
- Tests
  - `TreeSelectKeyboardNavigationTests` 断言弹层活动项 header 带 `:keyboard-active`。
- Fix
  - 隧道阶段的键盘转发只接收 TreeSelect 自身的过滤输入框；附加区或项模板中的输入框保留自己的按键，按 Enter 不再提交活动节点并关闭下拉。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。

## 2026-11-08

- Changed
  - 主题改读 TreeSelect 的有效 Global Token；根 `BorderBrush` / `Background` 经输入帧投射，移除 LocalValue 中继；装饰盒主题删除与输入帧重复的状态样式。
- Fix
  - `MinPopupWidth` 此前被弹层框体的模板绑定遮蔽，现在作为 `EffectivePopupWidth` 的下限生效（见 [TreeSelect Token](token.md)）；聚焦阴影不再被根裁剪。

## 2026-11-04

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - 从 AbstractSelect 继承 OpenMotion/CloseMotion，控制根弹层，不改变 TreeView 内容展开。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Select/Picker 对应的上下方 Slide、Mid 时长及实际 Popup 的主题接入责任。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-10-19

- Behavior
  - Keep TreeSelect Form value notifications tied to the final selected nodes when the popup TreeView replaces its `ItemsSource`; temporary deselection and replay no longer produce duplicate notifications. Compare selected and checked nodes by instance identity so an equal-valued source replacement updates the owner to the new node. Ignore selection and checked events from a closed popup tree, then restore the owner selection when it reopens.

## 2026-09-16

- Behavior
  - Relay the owner root `BorderBrush` / `Background` onto the `TreeSelectAddOnDecoratedBox` frame as local values, so an owner-scoped root setter reaches the visible outline instead of being silently ignored. The frame theme's state setters outrank a `TemplateBinding`, so the relay must use `BindingPriority.LocalValue` from code; it carries an ownership flag and only clears a slot when this control wrote it.
  - Bind `IsMotionEnabled` onto the `TreeSelectAddOnDecoratedBox` frame (`TemplateBinding`); it was previously only propagated to the inner `SelectHandle`.

## 2026-09-05

- Architecture
  - Publish the TreeSelect Semantic Part contract with thirteen parts (`root`, `prefix`, `content`, `placeholder`, `input`, `suffix`, `clear`, `item`, `itemContent`, `itemRemove`, `popup.root`, `popup.list`, `popup.listItem`) aligned with the Ant Design TreeSelect semantic structure (popup tree node internals are covered by the `TreeViewItem` contract); see `TreeSelect.SemanticParts.cs` and `semantic-part.md`.
  - Anchor trigger-part markers in the host template (`TreeSelectTheme.axaml`) projected into `TreeSelectAddOnDecoratedBox`, reusing the shared `AddOnDecoratedBoxTheme` scope anchors for `prefix` / `suffix`, and make `PopupFrame` a static template child of `PART_Popup` instead of a runtime-created border.
  - Resolve multiple-selection tag parts through the shared tag mechanism: `item` markers are injected when `SelectTagAwareTextBox` creates tag containers, the multiple-mode search input carries the `semantic-input` marker, and `itemContent` / `itemRemove` markers live in `TagTheme.axaml` (`SelectTag : Tag`).
  - Inject `popup.list` markers when `EnsurePopupContent` creates the candidate tree and `popup.listItem` markers in the `TreeViewSelectTreeViewItem` constructor, covering every nesting level and container recycle.
- Theme
  - Apply the reused SelectToken `MultiModePrefixIndent*` values as the extra left `Margin` of `PART_ContentLeftAddOn` in `TreeSelectAddOnDecoratedBoxTheme` for `IsMultiple=True` with a non-empty selection, aligning the TreeSelect multiple-mode prefix with its single-mode horizontal padding.
  - Fix the multiple-selection non-filter cursor style that targeted the nonexistent `SelectAddOnDecoratedBox` type inside the TreeSelect template, so `IsMultiple=True` with `IsFilterEnabled=False` now shows the hand cursor as the single-selection variant already does.
- Gallery
  - Add the TreeSelect Semantic Parts tab with a pinned-open multiple-selection preview and localized part descriptions; migrate the showcase host to `GalleryShowCaseHost` per the standard Semantic Part page model.
  - Add the "Custom Semantic Part styling" example (aligned with the upstream semantic styling demo): object-style and variant-conditioned TreeSelect part styles covering prefix / suffix / popup root.
- Tests
  - Add `TreeSelectSemanticPartTests` covering descriptor shape, template marker inventory, default-theme non-consumption, generated style hits, tag part style hits, multiple-mode search input marker, inline prefix presentation and popup part marker exposure.
  - Update `TreeSelectShowCasePageTests` and `TreeSelectShowCaseExamples.snapshot` for the migrated host, added example and semantic preview template.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record AbstractSelect as the semantic owner for TreeSelect.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-08-23

- Architecture
  - Align TreeSelect and `TreeSelectAddOnDecoratedBox` with the shared `InputControlFrame` surface owner.
  - Keep tree selection, filtering and popup state in TreeSelect while reusing shared input status and Form/native validation semantics.

## 2026-07-05

- API
  - Make `SelectedItem` and `SelectedItems` default to `BindingMode.TwoWay` and enable Avalonia data validation.
- Implementation
  - Subscribe to `SelectedItems` `INotifyCollectionChanged` sources while attached and refresh tags, count, Form value notifications, max-count state, and popup TreeView selection / checked items on collection mutation.
- Gallery
  - Add a `v6.0.8` binding example that demonstrates single and multiple TreeSelect selection binding.
- Tests
  - Add TreeSelect selection binding regression coverage for default binding mode, data validation metadata, collection mutation, and checkable mode.

- API
  - Add inherited `IsShowOverflowTip`, `OverflowTipDelay` and `OverflowTipPlacement` support for selected result overflow tooltips.
- Theme
  - Wire single selected text and multiple selected tags to the shared `OverflowTip` attached behavior, including tooltip placement.
  - Align single selected text overflow tooltip against the outer `TreeSelectAddOnDecoratedBox` instead of the padded inner text node.
- Docs
  - Document the overflow tooltip API and template ownership boundary.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `TreeSelect`.
  - Align generated output paths with `controls/tree-select/index-cn.md` and `controls/tree-select/semantic-cn.md`.

## 2026-06-21

- Docs
  - Add TreeSelect control documentation set with architecture overview, implementation notes, Token design and changelog.
  - Document TreeSelect tree data, selection, checkable mode, filter strategy, popup lifecycle, Form / CompactSpace integration and compatibility invariants.
  - Add TreeSelect to the Data Entry control documentation index.
- Implementation
  - Reorder `TreeSelect` so control-owned public/protected API members stay before the Form interface region, with private implementation methods after the contract region.
  - Move stable TreeSelect right add-on, count and handle state binding to AXAML compiled ancestor binding.
  - Keep C# `BindUtils.RelayBind` only for AddOnDecoratedBox to SelectHandle hover / pressed sibling part coordination.
- Tests
  - Add TreeSelect template binding coverage for AXAML-owned right add-on / count / handle state and the remaining AddOnDecoratedBox hover / pressed relay binding.

# AutoComplete Changelog

本文档记录 AutoComplete 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-25

- 三个输入变体的前缀和清除按钮按输入框模板定位，候选项按列表的直接子节点匹配，减少后代选择器创建的类监听器。

## 2026-12-22

- Fixed
  - 修复单行、搜索和多行输入在紧凑高度下文字被裁切的问题，候选行可通过专用样式缩小高度。

## 2026-12-20

- API
  - `AutoComplete`、`AutoCompleteSearchEdit` 和 `AutoCompleteTextArea` 的 `IsAllowClear` 改名为 `IsClearButtonEnabled`，继续将开关传给内部编辑器。

## 2026-12-18

- `Populating` 通过 `SetOptions` 接受候选或异步任务。读取最终候选改用 `Populated.Options`。
- `MinimumPrefixLength` 改为 `MinQueryLength`。原来用 -1 停用查询的场景改为 `IsQueryEnabled="False"`。
- `DisplayCandidateCount`、`AsyncLoadDebounce`、`AsyncLoadTimeout` 依次改为 `MaxVisibleOptions`、`QueryDelay`、`QueryTimeout`。
- `IsPopupMatchSelectWidth` 改为 `PopupWidth`，原来的 true、false 分别使用 `MatchInput`、`Auto`。派生类读取 `InputBox` 并通过 `GetPopupWidth` 返回宽度。
- 搜索按钮使用 `SearchButtonContent` 和 `SearchButtonContentTemplate`。多行输入使用 `PreferredLines`。

## 2026-12-15

### AutoComplete 输入与候选查询

- 破坏性变更
  - 删除未生效的 `DefaultValue`，初始值直接设置 `Value`。Value 默认双向绑定，如只希望单向输入请指定 `Mode=OneWay`。
  - `OptionsSource` 保留本地数据。消费远程结果改为读取 `OptionsLoaded.Result.Data` 或 `Populated.Data`，
    远程匹配在加载器内完成。不要再修改事件返回的只读候选集合。
  - `DisplayCandidateCount` 必须大于零。延迟及超时拒绝计时器范围以外的值。
  - 自定义派生控件改用 `ConfigurePopupWidth` 覆写宽度。输入和列表部件改为只读，由模板提供。
    使用 IsKeyboardFocusWithin 查询焦点，使用 ValueChanged 观察编辑，清空源或修改过滤条件更新候选。
    移除旧的 HasFocus、HandleTextInputBoxTextChanged、ClearView 扩展入口。
- 修复
  - MaxLength、MaxDropDownHeight、IsAutoFocus 生效。过滤器切换刷新候选，行内补全跳过禁用项。
  - 取消、失败、超时及过期结果不再覆盖有效查询，IsLoading 包括防抖和远程等待。
  - 修正 AutoCompleteTextAreaPrefixStyle 的路由，使其命中多行输入框的前缀呈现器。
  - 搜索框确认候选时不会在松开 Enter 后重复搜索。多行弹层随光标与布局更新。
- 实现
  - 将编辑与候选投影、查询调度和弹层生命周期按职责拆分。单行与搜索框共享紧凑布局边框读取。

### 搜索按钮与反馈

- Changed
  - `AutoCompleteSearchEdit.SearchButtonText` 改为 `string?`，非字符串值须先格式化。详见[搜索框变更](../search-edit/changelog.md)。
- Fixed
  - 搜索模式下将表单反馈传给内层编辑器。

## 2026-12-14

- AbstractAutoComplete 的候选弹层开关统一采用 `Is` 前缀。`ShouldUseOverlayPopup` → `IsOverlayPopupEnabled`。

- 三种输入宿主以实际弹层事件发布打开和关闭通知。精确匹配后可直接提交，未匹配时不再误交旧值。卸载清理输入订阅、加载和防抖计时。

## 2026-11-21

- Token：`AbstractAutoCompleteToken` 新增 `OptionMargin` 与 `OptionBorderRadius`（默认 0，候选行无间隙、直角，与此前一致），经
  `CandidateList` 传给每个候选行。PrimeNG Aura 与 Select 一致：候选行圆角 4、行间 2px，`PopupContentPadding` 为 (4,3)；
  Lara、Nora 取 Select 的列表内边距，候选行直角无间隙。
- 候选行（中号）高度改读宿主的 `OptionHeight`（经 `CandidateList.ItemMinHeight` 传给候选行；Mentions 传自身 `ControlHeight`，
  外观不变）。Ant Design 下 `OptionHeight` 等于 `ControlHeight`，渲染不变；PrimeNG 取 Select 选项的实际行高（Aura 再扣除
  选项背景的上下 1px 内缩，即行外的间隙），与 Select 逐行对齐。

## 2026-11-20

- Token
  - `AbstractAutoCompleteToken.OptionColor` / `OptionSelectedColor`（默认 `ColorTextSecondary` / `ColorText`）：候选项与选中候选项文字颜色（AutoComplete、AutoCompleteSearchEdit、AutoCompleteTextArea），经主题传给候选列表；默认值与原外观一致。

## 2026-11-14

- Fixed
  - 候选列表超过视口、虚拟化回收容器后，键盘活动候选的高亮会落到错误的行上，滚回后活动候选不高亮。修复位于共享的 CandidateList，详见 [ListBox Changelog](../../data-display/list-box/changelog.md)。

## 2026-11-11

- Theme
  - 继承输入家族焦点样式对齐：`Filled` 聚焦只改变边框与背景，不绘制 focus 外发光；`Outlined` 外发光现在可见。
- Tests
  - `AutoCompleteFocusTests` 的 Filled 用例改为断言聚焦边框存在且无 `BoxShadow`。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。


- Theme
  - CandidateList / CandidateListItem 透传 AutoComplete owner；候选列表 Own Token 仍复用 ListBox。

## 2026-11-08

- Changed
  - 共享主题的全局值以 `OwnerTokenResource` 读取，AutoComplete、AutoCompleteSearchEdit、AutoCompleteTextArea 各自的覆盖生效；
    候选弹层背景经控件内部属性 `PopupBackground` 绑定进弹层（弹层内容位于注册控件 Popup 之内）。
- Fixed
  - `PlaceholderForeground` 此前未传给内部输入框，现经模板绑定生效。

## 2026-11-04

- Changed
  - 默认 OpenMotion/CloseMotion 改为按样式实例创建的直接主题值，移除默认值回传与几何绑定链；播放准备保留原方向、原点和覆盖优先级。定义不持有控件或运行资源。

## 2026-11-03

- Changed
  - AbstractAutoComplete 声明 OpenMotion/CloseMotion，AutoComplete、AutoCompleteSearchEdit、AutoCompleteTextArea 继承；不在 CompactSpace 子类重复声明。
  - 明确 Motion 纯定义、单向配置和旧宿主释放边界；实际 AXAML 与共享定义的可回收性作为交付门禁。实现与验证状态见共享 Motion 验证页。

## 2026-11-02

- Changed
  - 明确 Select/Picker 对应的上下方 Slide、Mid 时长及实际 Popup 的主题接入责任。见[控件架构](overview.md)与共享动效契约；已完成对应默认规格接入。

## 2026-10-04

- Fix
  - Remove inherited ListBox item dividers from the shared candidate dropdown used by all AutoComplete variants.

## 2026-09-05

- Fix
  - The shared `CandidateList` now maintains `IsDefaultEmptyIndicatorVisible`, so an AutoComplete dropdown with an empty or fully filtered option set shows the built-in default `Empty` indicator instead of a blank panel. Note: Ant Design's combobox-mode AutoComplete renders no default empty content; if combobox-parity is preferred, set `IsShowEmptyIndicator=False` on the candidate list theme.

## 2026-09-02

- Architecture
  - Add 9 semantic parts (`root`, `prefix`, `content`, `placeholder`, `input`, `clear`, `popup.root`, `popup.list`, `popup.listItem`) to `AutoComplete`, `AutoCompleteSearchEdit` and `AutoCompleteTextArea`, with cross-nested-owner routes for host input parts and runtime-created popup list items.
- API
  - Promote `IsPopupPinnedOpen` on `AbstractAutoComplete` (and its subclasses) from internal to public, exposing the shared Popup pinned-open mechanism; the semantic parts preview pins the candidate popup open so `popup.*` parts stay highlightable.
  - A pinned popup now suppresses the light-dismiss overlay: `IsLightDismissEnabled` is turned off on the template popup before it opens (and restored on unpin), because a pinned popup ignores dismiss anyway and Avalonia only creates the dismiss overlay at open time.
- Docs
  - Add the [AutoComplete Semantic Part contract](semantic-part.md) covering part routes, contract types, cardinality and customization boundaries.
- Gallery
  - Align the 10 AutoComplete showcase examples with the Ant Design AutoComplete documentation, including a semantic structure style/class example and a Semantic Parts preview tab.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record AbstractAutoComplete as the semantic owner for AutoComplete.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-08-23

- Architecture
  - Align `AutoCompleteLineEditBox`, `AutoCompleteSearchEditBox` and `AutoCompleteTextAreaBox` with the shared `AbstractTextInput` and `InputControlFrame` layers.
  - Keep candidate, filter, popup and async state in AutoComplete while delegating input-surface status to the shared frame.

## 2026-08-19

- Behavior
  - Unify pointer and keyboard candidate navigation through the shared `CandidateList` active candidate owner.
  - Keep pointer movement non-committing and non-scrolling while ensuring `Enter` commits the single visual active candidate.
- Theme
  - Stop inherited `:pointerover` styling from rendering a second candidate highlight; committed selection remains visually dominant.
- Tests
  - Add popup integration coverage for pointer migration followed by `Enter` commit.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `AutoComplete`.
  - Align generated output paths with `controls/auto-complete/index-cn.md` and `controls/auto-complete/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete AutoComplete desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish AutoComplete desktop architecture documentation under `docs/controls/desktop/data-entry/auto-complete/overview.md`.
  - Add AutoComplete implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add AutoComplete control-level changelog.
  - Add AutoComplete Token documentation covering AutoCompleteToken.

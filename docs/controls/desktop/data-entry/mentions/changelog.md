# Mentions Changelog

本文档记录 Mentions 控件级设计、API、主题契约、Token 和实现结构的变化。它用于维护控件设计历史，不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

记录原则：

- 只记录会影响 Mentions 设计理解、兼容边界、实现架构或维护方式的变化。
- 不记录临时讨论、纯格式化或没有长期价值的实现细节。
- 架构文档始终描述最新设计状态；历史变化记录在本文档。

## 2026-12-25

- 前缀、清除按钮和弹层列表改用模板路由，候选项只匹配列表的直接子节点，减少后代选择器创建的类监听器。

## 2026-12-22

- Fixed
  - 修复多行输入未按外层字号、内边距和高度上限布局的问题。

## 2026-12-20

- API
  - 清除按钮开关 `IsAllowClear` 改名为 `IsClearButtonEnabled`，对应的属性字段改名为 `IsClearButtonEnabledProperty`。默认值仍为 `false`。

## 2026-12-18

- `PopulateComplete` 改为在 `Populating` 中调用 `e.SetOptions`。手动和远程结果按原顺序显示。
- 增加 `OptionClicked`、`MentionInserting` 和 `MentionInserted`。支持取消或替换本次插入文本。
- `DisplayCandidateCount`、`AsyncLoadDebounce`、`AsyncLoadTimeout` 依次改为 `MaxVisibleOptions`、`QueryDelay`、`QueryTimeout`。
- `Lines` 改为正整数 `PreferredLines`，默认 1。自适应高度使用 `IsAutoSize`。

## 2026-12-15

- 文本编辑器从当前 Mentions 读取前缀、分隔符和展开状态，省去三个内部属性及对应的模板绑定。
- 弹层尺寸资源在第一次展开前解析，后续展开复用，卸载时释放。两种弹层宿主复用 Popup 主题的阴影。内部主题开关改名为 `IsPopupLayoutTokenEnabled`。

## 2026-12-14

- 支持多字符前缀与分隔符。触发范围随光标位置更新。提交时复用已有分隔符，保留前后文和撤销记录。
- **迁移**。手动填充不再先改数据源再调用无参方法。处理 `Populating` 时设 `e.Cancel = true`，在 UI 线程以同一参数调用 `mentions.PopulateComplete(e, results)`。旧请求和重复完成不再生效。
- 加载器随查询词变化重新请求。远程结果仅用于当前查询，读取原始响应使用 `OptionsLoaded.Result.Data`，读取实际候选使用 `Populated.Options`。后者改为非空的 `IReadOnlyList<IMentionOption>`。`MentionOptionsLoadedEventArgs.Predicate` 改为只读属性。
- 移除无事件引用的 `MentionOptionClickedEventArgs` 和内部打开请求使用的 `ShowMentionCandidateRequestEventArgs`。通过 `CandidateTriggered` 读取完整触发前缀。
- 默认主题接入空态的内容、模板、开关与内边距。候选行最小高度和弹层限高统一读取 `OptionHeight`。`DisplayCandidateCount` 必须为正数。只读、禁用或隐藏的控件不会打开候选列表。

- Mentions 的候选弹层开关统一采用 `Is` 前缀。`ShouldUseOverlayPopup` → `IsOverlayPopupEnabled`。

- 首次填充时才建立候选缓存。首个启用项成为初始活动候选，Enter 只提交有效目标。卸载时释放候选缓存并停止防抖计时。

## 2026-11-20

- Fixed
  - 宿主不再绘制方形焦点装饰（`FocusAdorner` 置空），焦点由内部输入框边框表现，与其他输入控件一致；宿主以编程方式获得焦点时转交给内部文本区。新增 `MentionsToken.OptionColor` / `OptionSelectedColor`（默认 `ColorTextSecondary` / `ColorText`）：候选项与选中候选项文字颜色，经主题传给候选列表；PrimeNG 取 `ColorText` 与高亮反差色，修正实心高亮下选中候选项文字不可见。

## 2026-11-14

- Fixed
  - `IMentionOption.IsEnabled=false` 的候选项此前按启用项渲染，键盘导航（视口内外）会落到它上面，打开时的预选也可能选中它并被 Enter 提交。现在禁用项呈现禁用视觉，预选取第一个启用项，键盘、指针悬停与点击都跳过禁用项。Mentions 通过 internal `CandidateList.ItemEnabledResolver` 把选项启用状态交给共享 CandidateList，AutoComplete / Select 行为不变。
  - 候选列表超过视口、虚拟化回收容器后，键盘活动候选的高亮会落到错误的行上，滚回后活动候选不高亮。修复位于共享的 CandidateList，详见 [ListBox Changelog](../../data-display/list-box/changelog.md)。

## 2026-11-11

- Behavior
  - `Mentions` 宿主 `IsTabStop` 默认 `False`（与 AutoComplete 一致），键盘停靠点只有内部文本域，不再多出一个没有视觉的停靠点。
- Fixed
  - 清除按钮（内部 TextArea 的停靠点）按 Enter / Space 或被点击清除后，焦点回到文本域；此前按钮随文本清空隐藏，焦点丢失。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。


- Theme
  - 候选列表和条目透传 Mentions owner；内部输入编辑器跟随 Mentions，独立 TextArea 保持自身 identity；候选部件读取宿主 globals，不借用 ListBox Own。

## 2026-11-05

- 实现结构
  - `input` Semantic Part 的实际节点与已公开的 Avalonia `TextPresenter` 契约统一，选择器路由和专用 Style 类型保持一致。

## 2026-10-04

- Fix
  - Remove inherited ListBox item dividers from the shared Mentions candidate dropdown.

## 2026-09-05

- API
  - Promote `IsPopupPinnedOpen` from internal to public, aligning with Select and AutoComplete so the Gallery Semantic Parts preview can pin the candidate Popup open and expose the `popup.*` parts.
- Architecture
  - Publish the Mentions Semantic Part contract with nine parts (`root`, `prefix`, `content`, `placeholder`, `input`, `clear`, `popup.root`, `popup.list`, `popup.listItem`) aligned with the Ant Design Mentions semantic structure; see `Mentions.SemanticParts.cs` and `semantic-part.md`.
  - Reuse the AutoCompleteTextArea cross-nested owner routing for the input region: `MentionTextArea` carries the `.semantic-scope-input` anchor, and `prefix` / `content` / `placeholder` / `input` / `clear` markers live in the shared `TextAreaTheme` and `TextAreaDecoratedBoxTheme`.
  - Add the missing `.semantic-scope-prefix` anchor to the shared `TextAreaDecoratedBoxTheme` so the TextArea-based prefix part can route through the shared scope chain, matching `AddOnDecoratedBoxTheme` and `LineEditTheme`.
  - Keep the popup triple-key structure (`popup.root` static `PopupFrame`, `popup.list` static `CandidateList`, `popup.listItem` runtime-injected at `CandidateList` container creation) identical to AutoComplete.
- Tests
  - Add `MentionsSemanticPartTests` covering descriptor shape, template marker inventory, default-theme non-consumption, generated style hits and popup part marker exposure.
- Fix
  - The shared `CandidateList` now maintains `IsDefaultEmptyIndicatorVisible`, so a Mentions dropdown with no matching options shows the built-in default `Empty` indicator instead of a blank panel, matching Ant Design Mentions' default `notFoundContent` rendering. The `EmptyIndicator` / `EmptyIndicatorTemplate` / `IsShowEmptyIndicator` / `EmptyIndicatorPadding` public properties remain unwired for Mentions itself (see overview limitation note).

## 2026-09-04

- Behavior
  - Apply pinned light-dismiss suppression before the first candidate Popup open and restore the template default after unpinning.
- Tests
  - Cover a pin request made before template materialization, including physical open state and unpin restoration.

## 2026-08-25

- Docs
  - Add the shared Popup pinned-open design link and record Mentions as the semantic owner for Mentions.
  - Preserve ordinary close behavior after unpinning and allow lifecycle teardown to release the Popup host.

## 2026-08-23

- Architecture
  - Align `MentionTextArea` with the shared `AbstractTextInput` logic layer and `InputControlFrame` input-surface layer.
  - Keep trigger, candidate, popup and async state in Mentions while reusing the shared validation and Form status pipeline.

## 2026-08-19

- Behavior
  - Unify pointer and keyboard candidate navigation through the shared `CandidateList` active candidate owner.
  - Keep the current mention trigger context intact while `Enter` inserts the single visual active candidate.
- Theme
  - Stop inherited `:pointerover` styling from rendering a second candidate highlight; committed selection remains visually dominant.
- Tests
  - Add trigger-popup integration coverage for pointer migration followed by mention insertion.

## 2026-07-06

- API
  - Make `Value` a default `TwoWay` Form value and keep validation integrated with Avalonia `DataValidationErrors`.
- Gallery
  - Add a `v6.0.8` `Value` binding example.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Mentions`.
  - Align generated output paths with `controls/mentions/index-cn.md` and `controls/mentions/semantic-cn.md`.

## 2026-06-21

- Docs
  - Establish Mentions desktop architecture documentation under `docs/controls/desktop/data-entry/mentions/overview.md`.
  - Add Mentions implementation documentation covering trigger detection, candidate popup, filtering, async loading, option insertion, Form integration and lifecycle boundaries.
  - Add Mentions Token documentation for `PopupContentPadding`, `OptionHeight` and `MinPopupWidth`.
  - Add Mentions changelog and link the document set from the Data Entry category entry.

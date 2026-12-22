# NumericUpDown Changelog

本文档记录 NumericUpDown 控件级设计、API、主题契约、Token 和实现结构的变化。它用于维护控件设计历史，不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

记录原则：

- 只记录会影响 NumericUpDown 设计理解、兼容边界、实现架构或维护方式的变化。
- 不记录临时讨论、纯格式化或没有长期价值的实现细节。
- 架构文档始终描述最新设计状态；历史变化记录在本文档。

## 2026-12-22

- Fixed
  - 修复输入和步进两种布局的主题最小高度撑开自定义高度、内部文字偏移的问题。

## 2026-12-20

- API
  - `IsAllowClear` 改名为 `IsClearButtonEnabled`，仍与 `TextBox` 共享属性注册。只读或内容为空时继续隐藏按钮。

## 2026-12-18

- `NumericUpDownSuffixStyle` 只定制后缀内容。原先作用于整个尾部区域的间距、对齐等设置迁入 `NumericUpDownSuffixGroupStyle`。
- `StringValue` 默认双向绑定并支持原生校验。切换显示模式保留原始拼写和已提交精度，新的数值或表单回填可撤销待处理原文。
- 增加 `ClearIconTemplate` 和同名作用域资源，实例 `ClearIcon` 优先。
- `OutlineEdges` 与 `OutlineVisibility` 分别选择边线范围与显示状态。旧布尔 Token 的迁移见 [Token 设计](token.md)。

## 2026-12-16

- 数字输入框使用设计语言的输入框配色与边框策略。Shadcn 的 Luma、Rhea 和 Sera 与同行的文本框保持一致，浮动步进柄的外框也遵循底边绘制规则。

## 2026-12-14

- **破坏性变更**。左右 AddOn 和内侧内容的四个模板属性统一为 `IDataTemplate?`。将以 `object` 声明的模板变量改为该接口并重新编译。`Status`、`IsStringMode` 和 `StringValue` 直接继承自 `AbstractNumericUpDown`。依赖声明类型的工具需沿基类查找。`IsCustomFontSizeProperty` 公开并复用桌面输入属性。
- `prefix` 的选择路径改为 `/template/ .semantic-prefix`。自定义模板应将前缀放在 NumericUpDown 模板内。应用样式使用 `NumericUpDownPrefixStyle`。`ClearIcon` 为空时由模板提供默认图标，读取属性本身会得到 null。
- 字符串模式保留前导零、尾零和输入中间态。外部字符串遵循范围和转换器配置。清除按钮及表单重置可以清除数值为空时的无效文本。
- 两种模式共用编辑器。切换布局时保留焦点和选区，左右浮动手柄与前后缀共享同一排列边界，空后缀不挤占居中输入区。内层编辑器只创建文本视口和编辑所需的节点。

## 2026-11-21

- Token：新增 Own Token `InputFontSizeSM`（小号字体，默认 `FontSize`，与 antd 一致），Small 字号改读它。Ant Design / Shadcn 渲染不变；PrimeNG 取 `FontSizeSM`（PrimeUIX `form.field.sm.font.size`，12px），与 Small LineEdit 一致。
- PrimeNG：手柄图标 10.5（PrimeUIX `form.field.font.size` 14 小一档），手柄列宽改为图标加两侧各一个 `InputPadding.Left`，图标离右边框的距离与文字离左边框相同；此前 36px 列宽配 7.875 图标，右侧留白过大、图标过小。

## 2026-11-17

- Theme
  - 手柄图标静息色、悬停背景、按下图标色改读自有槽位 `HandleIconColor` / `HandleHoverBg` / `HandlePressedColor`
    （定义在共享的 `AbstractButtonSpinnerToken`，Ant 取值不变）。
  - 手柄内两个半高按钮按边框宽度外侧内缩，按下/悬停底色不再覆盖输入框边框。
  - `AtomUI.Themes.PrimeNG` 的 `PrimeNGNumericUpDownTokens` 按官方 `inputnumber.button` 写入同一套值。
  - 禁用态保持手柄可见（原先淡出隐藏），禁用外观由手柄 `:disabled` 样式呈现。
  - 图标尺寸在 PrimeNG 下为 7.875（官方 `form.field.font.size` 14 连续两次缩小四分之一，产品口径），Ant 仍为 `fontSize / 2`。

## 2026-11-11

- Theme
  - ButtonSpinner / NumericUpDown 焦点样式对齐 Ant Design：主题设置空 `FocusAdorner`，键盘聚焦不再叠加全局方框，焦点只由 frame 的主色边框与 `Outlined` 外发光表达。
- Fixed
  - NumericUpDown 无法用 Tab 进入：`NumericUpDownSpinnerTheme` 基于 ButtonSpinner 主题，继承了 `KeyboardNavigation.TabNavigation=None`，整个旋钮内部（包括数值输入框）都不在 Tab 顺序中。现在该主题恢复为 `Continue`，输入框是唯一停靠点（Ant Design InputNumber）；外框和步进按钮设为 `IsTabStop=False`，步进仍由输入框内的 Up / Down 完成；清除按钮出现时可 Tab 到达。
  - 共享 `BorderRenderHelper` 在背景/边框几何路径中补绘外侧 `BoxShadow`；输入 frame 固定走该路径，`Outlined` 的 focus 外发光此前被丢弃，现在按主题正确绘制。
  - `ButtonSpinnerDecoratedBoxTheme` 的 content frame 补上 `BoxShadow` 模板绑定；`ButtonSpinner` / `NumericUpDown` 宿主设置空 `FocusAdorner` 与 `ClipToBounds=False`，`Outlined` focus 外发光可见。
  - 允许清除且有值时，Tab 顺序改为“输入 → 清除按钮 → 离开”，与 ComboBox 一致。此前清除按钮在模板中排在输入框之前，Tab 跳过它，从输入框 Shift+Tab 反而停在它上面；按 Enter 清除后按钮隐藏，键盘焦点丢失。
    - 宿主是 Avalonia NumericUpDown 默认的 `TabNavigation=Local` 分组，模板中输入框 `TabIndex=0`、清除按钮 `TabIndex=1`。
    - Avalonia 用本地绑定把宿主 `TabIndex` 转给输入框，会盖掉模板值；`OnApplyTemplate` 以一个立即完成的空本地绑定替换并释放它，宿主自身的 `TabIndex` 仍决定整个分组在外部的顺序。
    - Enter / Space 或点击清除后焦点回到输入框（键盘触发时保持键盘焦点可见），描边在按钮聚焦时挂在按钮上。
    - 从控件后方 Shift+Tab 进入时，Avalonia NumericUpDown 把首次进入的焦点交给输入框，因此落在输入框，再按 Tab 才到清除按钮。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。

## 2026-11-08

- Changed
  - NumericUpDown 的内部 NumericUpDownSpinner 与 EmbeddedTextBox 改为继承 NumericUpDown 的 Token owner：此前 NumericUpDownSpinner
    主题 `BasedOn` 已解析的 ButtonSpinner 默认主题，也继承了其中注入的 ButtonSpinner identity，整个 NumericUpDown 的输入表面跟随
    `Controls[ButtonSpinner]`。现在 `Controls[NumericUpDown]` 的全局覆盖作用于输入表面、内嵌编辑器、圆角、Handle 边框宽度与禁用色，
    `Controls[ButtonSpinner]` / `Controls[TextBox]` 不再改变它们；Handle 的 Own Token 仍读取 ButtonSpinner（见 token.md）。
  - 根 `BorderBrush` 经模板绑定交给内部 spinner，再进入输入表面的 `HostBorderBrush`，不再以本地值写入内部表面。
  - Spinner mode 的 -/+ 分隔线宽度跟随输入表面边框宽度；-/+ 图标尺寸读取 NumericUpDown 的 `IconSize`。
- Fixed
  - 焦点阴影此前未绑定到 spinner 的内容表面、且控件裁剪到自身边界，现在可见。

## 2026-10-18

- Implementation
  - Route the existing floating-handle side-shift animation into a shared input layout panel. The suffix and editor now occupy adjacent layout regions throughout the animation; remove the duplicate suffix transform and hover subscriptions.
  - Derive floating clearance from the handle width and side padding, including Small size, and release side shifts when the handle is hidden.
  - Keep Spinner action buttons square using their actual height, with centered icons and separate divider space.
- Tests
  - Extend existing pointer/layout/state tests to cover clear-button hit areas, editor clearance, handle visibility changes, size changes and square Spinner actions without adding permanent test cases.

## 2026-09-28

- 注册生成器通过真实 type-key 对应的默认主题 TypeMap 条件证明 `NumericUpDownSpinnerTheme.BasedOn` 的保留关系；保持 Application 级 ButtonSpinner 主题替换、content padding、派生模板及局部属性覆盖优先级。

## 2026-09-16

- Behavior
  - Propagate `IsMotionEnabled` from `NumericUpDown` onto `NumericUpDownSpinner` in both mode templates. The spinner control never received the owner motion setting, so the `ButtonSpinnerDecoratedBox` frame fell back to the frame theme's shared-token default and kept its `BorderBrush` / `Background` transitions running even with motion disabled. Besides the motion defect itself, an in-flight `SolidColorBrush` transition outranks the root `BorderBrush` relay that the frame customization relies on, so a root border set on an already-templated control (the documented `styles.root.borderColor` path, and the Gallery semantic styling example) appeared not to apply.

## 2026-08-30

- Behavior
  - Restore the floating-handle hover shift for the suffix group: since the suffix group moved into the spinner content segment (outside the decorated box `ContentRightAddOn` slot), the animated `ButtonSpinnerDecoratedBox.ContentRightShift` no longer reached it through the template. The transform (`translateX`) and its `TransformOperationsTransition` are declared in the ControlTheme behind the `IsMotionEnabled` gate; `NumericUpDown` code only reacts to the decorated box hover state and replaces the `RenderTransform` value, which arms the transition. Re-mirroring the animated property frame by frame was rejected: the per-frame relay fights the render clock and shows up as a one-frame jump ("flicker") when the pointer re-enters quickly. Note: `Transitions` cannot be declared directly inside ControlTemplate content — the template build has no clock attached and throws NRE — so the transition lives in a style setter.
  - Fix `InnerLeftContent` never rendering: the prefix presenter lives in a `ButtonSpinner.InnerLeftContent` property-element subtree where `TemplatedParent` never propagates, so its `TemplateBinding`s stayed dead. The presenter is now named `PART_InnerLeftContentPresenter` and relays `InnerLeftContent` / `InnerLeftContentTemplate` in code, matching the suffix presenter pattern.
  - Consolidate part bindings into the ControlTheme where the template can express them: the clear button's `Icon` / `IsMotionEnabled`, the text box's `IsCustomFontSize`, and the inner-right presenter's `Content` / `ContentTemplate` (already template-bound since the suffix group moved into direct template content) no longer go through code relays. The remaining code relays are exactly the ones the ControlTheme cannot express: the prefix presenter's property-element subtree (dead `TemplatedParent`), and the clear button's visibility from the internal direct property `IsEffectiveShowClearButton`.
  - Move the `clear` button from the suffix addon row into the input segment (right edge of the text area, before the spinner action buttons) in both mode templates; its semantic route simplifies to `/template/ .semantic-clear`.
  - Keep the inner-right content (`suffix` group) attached after the clear button inside the input segment in both mode templates, so `clear`, the user suffix content and the spinner action buttons keep consistent spacing; the `suffix` semantic route simplifies to `/template/ .semantic-suffix`. The Spinner mode adds an 8px inset between the suffix group and the action-button divider, whose content frame has no padding of its own.
  - Relay the owner `BorderBrush` onto the input frame as a local value (mirroring the shared `AbstractTextInput` behavior and antd `styles.root.borderColor`), so application root border customization wins over the frame state machine; clearing the owner value restores the themed border.
  - Fix the Spinner-mode input text riding the top of the frame: `EmbeddedTextBoxTheme` now stretches `PART_InputControlFrame` so the frame follows the text box whenever a host stretches it beyond its natural line height (the frame theme defaults to top alignment); the Input mode is unaffected because its text box already matches its natural height.
- Semantic Part
  - Add Semantic Part descriptors for `NumericUpDown`: `root`（owner）、`prefix`（`AddOnContentPresenter`，`.semantic-prefix`，`ContractType` 为 `ContentPresenter`）、`input`（`EmbeddedTextBox#PART_TextBox`，`.semantic-input`，`ContractType` 为 AtomUI `TextBox`）、`suffix`（内部 `StackPanel`，`.semantic-suffix`）与 `clear`（`InputClearIconButton#PART_ClearButton`，`.semantic-clear`，`ContractType` 为 `Avalonia.Controls.Button`）。所有 Part 均为 `Single`。
  - Fix the `clear` button riding the top of the suffix row: the button template node now pins `VerticalAlignment="Center"` in both mode templates (matching LineEdit) instead of inheriting the `IconButtonTheme` `Top` default, which made the button overshoot the frame top whenever suffix content was taller than the icon.
  - Add static `Classes.semantic-*="True"` markers to both the Input-mode and Spinner-mode templates; `Mode` 切换重建模板子树后仍提供相同 Part 集合。
  - Route `prefix` / `suffix` / `clear` through the spinner scope (`.semantic-scope-spinner`), decorated-box scope (`.semantic-scope-frame`, annotated in `ButtonSpinnerTheme` and `NumericUpDownSpinnerTheme`) and the shared content add-on slots (`.semantic-scope-prefix` / `.semantic-scope-suffix`, annotated in `AddOnDecoratedBoxTheme` and `ButtonSpinnerDecoratedBoxTheme`).
  - Align the Spinner-mode `NumericUpDownSpinner` template to present `InnerLeftContent` / `InnerRightContent` through the decorated box `ContentLeftAddOn` / `ContentRightAddOn` slots, matching the Input-mode structure so both variants share one `SelectorRoute` per part.
  - Keep the spinner action buttons (`PART_IncreaseButton` / `PART_DecreaseButton`) and the floating handle outside the public contract; they are candidates for future compatible part additions.
  - Restore the theme for `SizeTypeAwareIconPresenter` by moving its ControlTheme dictionary under a `Themes/` folder inside `ButtonSpinner` so the theme asset manifest picks it up again; addon `PathIcon`s (for example the `SettingOutlined` right add-on) had been rendering at zero size since the compiled-theme refactor dropped the old `PrimitiveThemes.axaml` include. The hover left-shift behavior of the suffix group is unchanged.
- Gallery
  - Migrate the NumberUpDown ShowCase from `GalleryStickyTabsHost` to `GalleryShowCaseHost` with a lazy Semantic Parts Preview (Input and Spinner mode) and add a custom Semantic Part styling example using the generated `NumericUpDown*Style` types.
- Docs
  - Add `semantic-part.md` and rewrite the stale `root/input/trigger/popup/validation` LLMS semantic table to `root/prefix/input/suffix/clear`.

## 2026-08-23

- Architecture
  - Align NumericUpDown and ButtonSpinner with the shared `InputControlFrame` surface owner.
  - Keep numeric, string-mode and spinner state in NumericUpDown while routing validation, variant, CompactSpace and motion through the shared frame.

## 2026-08-03

- Implementation
  - Extract `NumericUpDownSpinner` as an internal `ButtonSpinner` child control and move the spinner-mode template and action-button visuals into `NumericUpDownSpinnerTheme`.
  - Keep NumericUpDown template parts, `ShowButtonSpinner` visibility, spin handling and rendered behavior unchanged while removing parent selectors that crossed the ButtonSpinner template boundary.

## 2026-07-02

- Implementation
  - Relay inherited `ShowButtonSpinner` into both NumericUpDown templates so input mode floating handles and spinner mode inline action segments respect the user setting.
  - Add regression coverage for `ShowButtonSpinner=false` in input and spinner modes, including runtime visibility changes.
- Docs
  - Document `ShowButtonSpinner` as an inherited NumericUpDown contract consumed by both AtomUI display modes.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `NumericUpDown`.
  - Align generated output paths with `controls/numeric-up-down/index-cn.md` and `controls/numeric-up-down/semantic-cn.md`.

## 2026-06-21

- Docs
  - Align NumericUpDown documentation with `ICustomizableSizeTypeAware`, `CustomizableSizeType.Custom` and `IsCustomFontSize` contracts.
  - Clarify template ownership for spinner mode action buttons and the lifecycle of NumericUpDown relay bindings.
  - Document custom size validation points for `ButtonSpinner`, the inner `TextBox`, floating Handle and spinner actions.
- Implementation
  - Reorder `ICompactSpaceAware` and `IFormItemAware` contract regions after constructors without changing public API.
  - Consolidate template part event subscriptions and relay bindings into paired part setters and `SetupTemplatePartBindings`.
  - Centralize string mode synchronization flag enter/exit paths with paired helpers.

## 2026-06-19

- Docs
  - Add `implementation.md` for NumericUpDown value synchronization, string mode, on-demand template switching, ButtonSpinner integration and maintenance invariants.
  - Refactor `overview.md` to focus on data-entry semantics, public contracts, behavior state, visual theme model and validation entry points.
  - Add NumericUpDown implementation documentation to the Data Entry category entry.

## 2026-06-18

- Docs
  - Establish NumericUpDown desktop architecture documentation under `docs/controls/desktop/data-entry/numeric-up-down/overview.md`.
  - Add dedicated NumericUpDown Token design documentation under `docs/controls/desktop/data-entry/numeric-up-down/token.md`.
  - Introduce per-control changelog under `docs/controls/desktop/data-entry/numeric-up-down/changelog.md`.
  - Document the NumericUpDown composition model based on Avalonia NumericUpDown, ButtonSpinner, TextBox, clear button and AddOnDecoratedBox.
  - Document the string mode, floating Handle and Form integration models.
  - Document NumericUpDown compatibility invariants, template parts, Token scope and validation strategy.
  - Document `NumericUpDownMode` / `Mode=Spinner` design, on-demand template switching, zero-cost default path and spinner mode Token reuse.
- Implementation
  - Add public `NumericUpDownMode` and `Mode` API with `Input` as the default value.
  - Implement `Mode=Spinner` with an independent NumericUpDown template containing inline decrease and increase buttons.
  - Reuse `ButtonSpinner` spin handling for the spinner template so min/max, `AllowSpin`, keyboard and wheel semantics remain shared.
  - Add Gallery API metadata and a NumberUpDown spinner mode showcase.

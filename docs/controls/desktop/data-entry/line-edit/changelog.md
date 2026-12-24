# LineEdit Changelog

## 2026-12-23

- 让键盘可到达输入控件的清除按钮。

## 2026-12-22

- Fixed
  - 修复低高度下文字偏移、附加按钮越界和切换尺寸后内容位置未更新的问题（[#577](https://github.com/AtomUI/AtomUI/issues/577)）。多行输入也遵守显式高度上限。

## 2026-12-21

- Fixed
  - 修复按内容定宽时删空文本导致视口缩到零宽、光标消失的问题（[#574](https://github.com/AtomUI/AtomUI/issues/574)）。

## 2026-12-20

- API
  - `TextBox`、`LineEdit`、`SearchEdit` 和 `TextArea` 的 `IsAllowClear` 改名为 `IsClearButtonEnabled`，`IsEnableRevealButton` 改名为 `IsRevealButtonEnabled`。两个开关仍默认关闭。C#、AXAML、样式选择器及对应的 `Property` 字段须同步迁移并重新编译。显密按钮仍需模板支持。

## 2026-12-18

- `TextArea.Lines` 改为正整数 `PreferredLines`，默认 2。原来设置 0 的场景改用 `IsAutoSize="True"`。自动模式和显式高度均保留首选行数。
- 输入附件使用 `IInputAffixes`，框内内容统一为 `InnerLeftContent`、`InnerRightContent` 及对应模板。

## 2026-12-15

- Changed
  - `TextArea.Lines` 的正值在测量时受当前行数边界约束，直接赋值、绑定及样式行为一致。原来捕获越界异常的调用方应改为主动检查范围。0 表示按内容测量。
  - 文本长度在纯 ASCII 且无回车的情况下按代码单元快速计数。固定行高的多行输入按行数计算高度。
- Fixed
  - 多行输入遵从 `IsCustomFontSize` 与滚动条自动隐藏设置，模板拆除时释放旧装饰框和视口引用。
  - 拖拽手柄按大号图标尺寸取默认边长，斜线避开圆角。拖回起点、丢失捕获和卸载后正确结束拖拽。

## 2026-12-14

- Changed
  - 移除库内没有实现者的公开接口 `IAddOnDecoratedBox`。应用可直接使用对应输入控件的外接内容及前后缀属性。
  - 输入表面统一计算组合圆角和物理边框，各附加内容区域独立管理状态画刷。
- Fixed
  - 从有边框样式切换到 `Borderless` 时清除外接块残留的边框。
  - 隐藏外接内容时释放占位并恢复正文圆角，移除或替换图标时撤销旧图标的状态色并更新新图标。

## 2026-12-11

- Changed
  - 键入、粘贴、选区替换和程序赋值使用统一的长度预算。通过继承的 `MaxLength` 设置上限，通过 `EffectiveMaxLength` 观察有效值。
  - 同一轮修改合并为一次最终表单通知。重复清空不再触发 `Cleared`，搜索仅接受输入框自身完整的回车操作。
- Fixed
  - 重套模板释放旧装饰框、选区监听、附件和图标引用。清除按钮在文本暂时为空时复用，关闭功能后释放。
  - 修复超限编辑后的显示、光标和双向绑定不一致。密码框不再自动显示原文溢出提示。
  - 密码按钮提供本地化的显示和隐藏操作名称。

## 2026-12-10

- Fixed
  - LineEdit、TextArea（及其它基于 `AbstractTextInput` 的输入）新增内部属性 `EffectiveStatus`，按与输入框外框相同的规则（`InputControlState.ResolveEffectiveStatus`）合成 `Status`、表单校验状态 `FormStatus` 与数据校验错误。Borderless / Filled 的正文状态色改为选择 `EffectiveStatus`，不再分别匹配 `[Status=Error]`、`:error`、`:warning`，正文与外框不会再不一致。
  - 修复前：`Status=Warning` 的输入同时有表单或数据校验错误时，外框为 error，正文却是 `ColorWarningText`（`:warning` 样式声明在后，覆盖了 `:error`）。
  - TextArea：禁用时不再套用 error / warning 正文色，与 LineEdit 一致保持禁用文字色。此前禁用的 Borderless / Filled TextArea 在 error 或 warning 状态下正文仍为状态色。

## 2026-12-09

- Fixed
  - Borderless / Filled 的 LineEdit 在 `Status=Error`（或数据校验 `:error`）时正文改用 `ColorErrorText`，`:warning` 时改用 `ColorWarningText`。此前主题的状态色样式写成 `/template/ ScrollViewer#PART_ScrollViewer`，按 Avalonia `ScrollViewer` 类型匹配，而模板中是 `atom:ScrollViewer`，选择器从未命中，正文一直是 `ColorText`。现改为 `atom|ScrollViewer`。
  - 禁用时不套用状态色，正文保持输入框的禁用文字色。Outlined、占位文本、非错误状态不变。

## 2026-11-30

- 显式 LeftAddOn 和 RightAddOn 分别保持在物理左边和右边。输入内的前后缀继续随阅读方向排列。

## 2026-11-22

- Token：输入框外框形态不再经 `AppearanceSettings` 传入，改为公开 Own Token `LineEditToken.TransparentOutlineBorder` / `BottomOutlineBorder`、`TextAreaToken.TransparentOutlineBorder` / `BottomOutlineBorder`（默认 `false`，见
  [Token 设计](token.md)）。各设计语言渲染不变。

## 2026-11-21

- Theme
  - Small 输入框（`AddOnDecoratedBoxTheme` 小号：LineEdit、SearchEdit、AutoComplete、Cascader、单值 DatePicker / TimePicker）的文本行高由 `FontHeightSM` 改为 `FontHeight`，与 NumericUpDown、ComboBox、Select、TreeSelect、范围选择器一致。`InputPaddingSM` 正是按这一行高推导的，所以所有 Small 输入框现在都等于 `ControlHeightSM`。
  - 修复前：Ant 下这组控件为 22px，比 antd 的 24px 小号输入框和同尺寸 NumericUpDown / ComboBox 矮 2px；Shadcn Vega 同样矮 2px。Middle / Large 不变。

## 2026-11-18

- 桌面 TextArea 手柄合并斜线画刷与线宽资源读取，尺寸和拖动继续由原入口管理。

## 2026-11-14

- Performance
  - 输入 frame（LineEdit、TextBox、TextArea、SearchEdit、Select、TreeSelect、Cascader、日期/时间选择器、NumericUpDown、OtpLineEdit、AutoComplete、Mentions 共用）的 variant × 有效状态画刷改由 frame 的内部主题变量提供。`InputControlFrameTheme` 只把它们投射到 hover / focus-within / pressed 状态，不再逐个组合写样式。
  - 同时删除 `InputControlFrameTheme` 中 6 条附加区内边距样式：`AddOnDecoratedBoxTheme` 在其后声明了相同选择器、相同值的样式，这 6 条从不生效。
  - 每个实例创建时的分配减少 5.6%–10.9%（17 个输入家族控件）；常驻对象数 LineEdit 减少 14.8%（5530 → 4709），Select 减少 14.6%（10540 → 9003）。
  - 13 个输入宿主 × 4 variant × 3 status × 8 种交互状态，加上 Large / Small 尺寸，frame 与附加区的表面值、内边距和圆角均与改动前逐项一致。Token、`ThemeConfig.Controls`、`ThemeConfigProvider` 与 `TokenTransitions` 的定制路径不变。

## 2026-11-12

- Fixed
  - TextArea：未设置 `Height` 且由父容器拉伸（Grid `*` 行、`FlexPanel` + `Flex.Grow`）时，文本视口不再塌缩为 `Lines` 高的一条并垂直居中，现在填满输入框，正文从首行开始，滚动条和 PageDown 作用于整个视口。`Lines` 只决定自然高度，未拉伸时（如 StackPanel 中）仍显示 `Lines` 行。此前期望高度会随内容增长，在 FlexPanel 中可能撑出窗口，现已修复。（Gitee IKV2LQ）

## 2026-11-11

- Theme
  - focus 外发光只作用于 `Outlined`：`InputControlFrameTheme`、`LineEditTheme`、`TextBoxTheme`、`TextAreaTheme` 移除 `Filled` / `Underlined` 的 focus/pressed `BoxShadow`，`TextBoxTheme` 的 focus shadow 增加 `Outlined` 条件，嵌入式（Borderless）文本框不再获得阴影。
  - LineEdit、TextBox、TextArea 焦点样式对齐 Ant Design：主题设置空 `FocusAdorner`，键盘聚焦不再叠加全局方框，焦点只由 frame 的主色边框与 `Outlined` 外发光表达。
- Fixed
  - 共享 `BorderRenderHelper` 在背景/边框几何路径中补绘外侧 `BoxShadow`；输入 frame 固定走该路径，`Outlined` 的 focus 外发光此前被丢弃，现在按主题正确绘制。
  - TextArea：`TextAreaDecoratedBox` 的裁剪下移到 `Border#TextAreaContentFrame`，`TextArea` 宿主设置 `ClipToBounds=False`；内容仍被裁剪，frame 外侧的 focus 外发光可见。
- Accessibility
  - 共用清除按钮 `InputClearIconButton` 的自动化名称取自通用语言包 `CommonLangResourceKind.Clear`（Ant Design `locale.global.clear`），随语言切换更新。输入家族的清除按钮因此都有本地化名称。
  - 该名称由 `InputClearIconButtonTheme` 的 setter 绑定语言资源（`{atom:CommonLangResource Clear}`），处于 ControlTheme 层：应用 Style、本地值或绑定都能覆盖。此前代码以 Template 优先级设值，高于 Style，应用样式无法覆盖。
- Fixed
  - 清除按钮按下 Enter / Space 或被点击清除后，焦点回到输入（键盘触发时保持键盘焦点可见）。此前按钮随文本清空隐藏，焦点丢失；TextArea 与 Mentions 的清除按钮是 Tab 停靠点，可直接复现。
- Theme
  - `InputControlFrameTheme` 统一设置空 `FocusAdorner`：模板为接收内边距点击而把外框设为可聚焦时，键盘到达外框也不会叠加焦点描边，焦点仍由 `:focus-within` 外框表达。
  - TextArea：内部 `TextAreaDecoratedBox` 设 `IsTabStop=False`，只保留指针聚焦，不再是额外的 Tab 停靠点。

## 2026-11-08

- Changed
  - 共享输入表面 `InputControlFrame`、`AddOnDecoratedBox` 及 `SearchEditDecoratedBox` / `TextAreaDecoratedBox` 的主题改以
    `OwnerTokenResource` 读取所属公开控件的有效 Global Token，`Controls[TextBox]`、`Controls[LineEdit]`、`Controls[SearchEdit]`、
    `Controls[TextArea]` 的覆盖作用于各自的边框、背景、圆角、状态色、焦点阴影与内边距，且不影响同窗口的其他输入控件；
    LineEdit / SearchEdit / TextArea / TextBox 主题中为 hover / focus 重复设置表面颜色的样式随之删除。默认视觉不变。
  - LineEdit、SearchEdit、TextArea 的主题改读各自的 `XxxTokenResource`；`TextBoxTheme` 的全局值以 `OwnerTokenResource`
    读取，因为它也是 EmbeddedTextBox 等无 identity 内嵌编辑器的基础主题，这些编辑器跟随宿主（NumericUpDown、选择器、筛选框）。
  - 宿主根上的 `BorderBrush` / `Background` 改经模板绑定写入输入表面的内部属性 `HostBorderBrush` / `HostBackground`，由
    `InputControlFrameTheme` 在全部状态色之后投射；`AbstractTextInput` 不再以本地值写入内部表面。
- Fixed
  - LineEdit 按 `SizeType` 使用 `InputFontSize` / `InputFontSizeLG` / `InputFontSizeSM`（`IsCustomFontSize=False` 时；`Custom`
    取中档），SearchEdit 按 `SizeType` 使用自己的 `FontSize` / `FontSizeLG`（小号取 `FontSize`）。此前二者没有字号预设，
    大号与小号沿用继承字号（默认主题下 14px）；现在大号为 16px，小号与中号同为 14px，对齐 antd Input
    （`InputFontSizeSM` 默认等于 `InputFontSize`，原默认 `FontSizeSM` 未曾生效）。
  - 输入框获得焦点和 Error / Warning 焦点时的 `InputActiveShadow` / `InputErrorActiveShadow` / `InputWarningActiveShadow`
    阴影此前不绘制（共享边框绘制在非均匀背景路径中丢弃了阴影），现在可见；TextArea 不再裁剪到自身边界，阴影绘制在控件外。
  - TextArea 的 resize 指示线此前绘制在输入表面之下、被表面背景覆盖；现由叠放在表面之上的 `ResizeHandle` 绘制，指示与命中
    区尺寸使用 `TextArea.ResizeHandleSize`，线宽使用 `LineWidth`。
  - `AddOnDecoratedBox` 的状态色改为可撤销的 Template 优先级值：附加区图标与呈现器上的用户本地 FillBrush / StrokeBrush /
    Foreground 与部件样式不再被 `SetCurrentValue` 覆盖或在退出状态时被 `ClearValue` 擦除，退出状态只释放自身施加的值。
  - TextArea 的内容呈现器位于注册控件 ScrollViewer 之内，行高、最小高度与小号内容边距改为显式读取 TextArea 的有效值。

## 2026-11-05

- 实现结构
  - TextBox、LineEdit、SearchEdit、TextArea 的输入模板统一直接使用 Avalonia `TextPresenter`，移除内部选区缓存兼容子类；PART 名称、绑定、Semantic Part 契约和选择/密码行为保持一致。

## 2026-10-19

- Compatibility
  - Restore `TextBox` rendering for the inherited `InnerLeftContent` and `InnerRightContent` properties, including text, controls and implicit DataTemplates, without adding public API.
- Theme
  - Keep side content outside the text viewport, separate nonempty auxiliary regions from the editor using `SpacingXXS`, collapse null content without reserving space, and preserve clear/reveal/Form feedback/count layout. Side content follows `VerticalContentAlignment`; embedded text boxes inherit the same support.

## 2026-08-29

- Contract
  - Register the `OtpLineEdit` Semantic Part descriptor (`root`, `cellList`, `cell`, `separator`), matching the model documented in `otp-line-edit/overview.md`. `cell` and `separator` are `Multiple` + RuntimeCreated parts realized by the cells host's item template through the internal `.semantic-scope-cell` route scope.
- API
  - Center the `OtpLineEdit` separator glyph automatically: the new internal `OtpSeparatorPresenter` measures the glyph ink box from the current font's glyph metrics at display time and translates the ink center onto the line-box center, so any character, font, and font size renders centered without per-character tuning. The interim `SeparatorGlyphCompensationRatioX/Y` properties and the compensation tokens were removed before release; measurement falls back to no translation when glyph metrics are unavailable, and custom `SeparatorTemplate` content owns its own centering.
- Gallery
  - Add the `OtpLineEdit` Semantic Part preview to the LineEdit Semantic Parts tab, listing the four registered parts next to the LineEdit, Password, TextArea, and SearchEdit previews. The preview uses an empty value without the clear button and zero compensation so the `-` separator stays centered.

## 2026-08-28

- Contract
  - Register dedicated Semantic Part descriptors for `SearchEdit` (`root`, `prefix`, `input`, `suffix`, `clear`, `button`) and `TextArea` (`root`, `textarea`, `clear`, `count`). Each descriptor stays bound to its public owner; inheritance or template reuse does not grant another owner's Semantic Styles.
  - Mark `SearchEdit`'s search `button` as a RuntimeCreated part: the marker class is applied by `SearchEditDecoratedBox` after template application, and the generated `SearchEditButtonStyle` route documents the decorated-box scope.
- Docs
  - Rewrite the family Semantic Part contract to cover the three registered owners, their style types and customization boundaries; drop the earlier "not registered this round" boundary statements.
  - Document the compensation tokens for OTP separator glyph alignment and the self-drawn focused-cell caret for `OtpLineEdit`.


本文档记录 LineEdit 输入控件家族级设计、API、主题契约、Token 和实现结构的变化。它用于维护控件设计历史，不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

记录原则：

- 只记录会影响 LineEdit 家族设计理解、兼容边界、实现架构或维护方式的变化。
- 不记录临时讨论、纯格式化或没有长期价值的实现细节。
- 架构文档始终描述最新设计状态；历史变化记录在本文档。

## 2026-08-27

- API
  - Make the standard root `Background` / `BorderBrush` a real customization channel for `TextBox`, `LineEdit`, `SearchEdit` and `TextArea`. `AbstractTextInput` relays effective owner values onto `InputControlFrame` as local values, mirroring inline style semantics where local values win over state classes: customized slots freeze the interactive color changes of that property, the focus `BoxShadow` glow survives on its own slot, and clearing the value restores the frame state machine. This fixes a broken API surface instead of adding parallel customization properties.
- Theme
  - Remove the dead owner-level `Background` / `BorderBrush` defaults from the LineEdit, TextBox, SearchEdit and TextArea themes, and remove the two `TemplateBinding`s from the TextBox template. The frame theme is the single rest-state source and the owner value doubles as the customization signal.
  - Align the TextBox rest background with `ColorBgContainer`, matching LineEdit / SearchEdit / TextArea.
- Tests
  - Add `TextInputRootBrushRelayTests` covering the relay, hover/focus border yielding, focus glow survival, clear-to-restore, pre-template assignment and the uncustomized rest baseline across all four controls.

## 2026-08-24

- Semantic Parts
  - Publish the `root`, `prefix`, `input`, `suffix`, `clear` and `count` Semantic Part contract for `LineEdit`.
  - Add explicit owner-relative selector routes through `AddOnDecoratedBox` while keeping route scope classes internal.
  - Keep all selector Part markers static and `Single`; content, visibility, status and size changes do not add or remove markers.
  - Keep `SearchEdit`, `TextArea` and `TextBox` outside this descriptor scope.
- Theme
  - Add a stable `AddOnContentPresenter` prefix wrapper that preserves content, template-only and `InnerLeftContentTemplate` behavior while exposing `ContentPresenter` as the public contract type.
  - Preserve the existing Large / Middle / Small and Outlined / Filled / Borderless / Underlined size baselines.
  - Make the TextBox input frame fill the width allocated by its owner so placeholder and text measurement cannot resize the visible input surface.
- Gallery
  - Add the deferred Semantic Parts Preview, localized descriptions and a strongly typed LineEdit Semantic Style example.
- Tests
  - Add descriptor, marker, generated Style, state stability, size matrix, Gallery snapshot and prefix template regressions.
  - Cover stable TextBox frame width across placeholder, short-text and long-text states.
- Docs
  - Add the complete LineEdit Semantic Part contract and regenerate the LineEdit LLMS output from source documentation.

## 2026-08-03

- Architecture
  - Define an internal text viewport metric owned by TextBox/TextArea so consumers can react to effective text width without traversing input templates.
  - Define viewport, padding, presenter margin and template reapply lifecycle as the single source of truth for input text width.

## 2026-08-23

- Architecture
  - Establish `AbstractTextInput` as the shared text-input logic owner for `TextBox`, `LineEdit` and `TextArea`.
  - Establish `InputControlFrame` as the shared input-surface owner for variant, effective status, border, background, corner, shadow, CompactSpace and motion.
  - Define `AddOnDecoratedBox` and its specialized descendants as layout extensions of `InputControlFrame`; they no longer own duplicated input-surface status selectors.
  - Define template-owned events and subscriptions as template-lifetime resources replaced on template reapply, while external Form feedback subscriptions follow logical attach/detach.
- API
  - Align `StyleVariant`, `Status`, clear, count, Form, native validation and CompactSpace semantics across the three base text-input controls.
  - Define `NativeValidationStatus`, `FormStatus`, `ExplicitStatus` and the `EffectiveStatus` priority used by all input surfaces.
- Theme
  - Move shared input-surface values to `SharedToken` and the frame theme; retain control tokens only for stable text/layout or TextArea resize differences.
  - Move stable clear, reveal, feedback, inner-right and count state projection from C# relay bindings to AXAML template or typed ancestor bindings.
- Tests
  - Cover logical detach/reattach for the complete `AbstractTextInput` descendant set and AutoComplete composition hosts.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `LineEdit`.
  - Align generated output paths with `controls/line-edit/index-cn.md` and `controls/line-edit/semantic-cn.md`.

## 2026-06-21

- Docs
  - Establish LineEdit desktop architecture documentation under `docs/controls/desktop/data-entry/line-edit/overview.md`.
  - Add LineEdit implementation documentation covering TextBox, LineEdit, SearchEdit, TextArea, template hookup, Form, CompactSpace and resize flows.
  - Add LineEdit Token documentation for `LineEditToken` and `TextAreaToken`.
  - Add LineEdit changelog and link the document set from the Data Entry category entry.
  - Document `CustomizableSizeType.Custom` as a Middle-baseline custom size path for LineEdit family controls.
  - Link SearchEdit's dedicated control documentation and clarify that SearchEdit's right external add-on slot is occupied by the search button.

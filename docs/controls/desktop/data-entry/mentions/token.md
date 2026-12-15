# Mentions Token 设计

本文档定义 `AtomUI.Desktop.Controls.MentionsToken` 的专属语义、分类、使用范围和兼容边界。共享输入表面分层见 [输入控件共享架构设计](../input-control-architecture-design.md)，控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。Mentions 整体架构见 [Mentions 桌面版架构设计](overview.md)，内部实现原理见 [Mentions 桌面版实现原理](implementation.md)，设计和契约变化记录见 [Mentions Changelog](changelog.md)。

## 1. 定位

MentionsToken 是 Mentions 的控件级 Token scope，描述候选弹层的结构尺寸和候选文字颜色。输入框本体由内部 `MentionTextArea` 复用 TextArea / `AbstractTextInput` / `InputControlFrame` / SharedToken 体系；候选列表项的选择、hover、disabled 和文本状态由 CandidateList 主题处理。

MentionsToken 不承载以下状态：

- `Value`、查询词、`TriggerPrefix`、`OptionsSource`、`OptionsAsyncLoader` 等数据状态。
- `IsDropDownOpen`、`IsLoading`、`IsReadOnly`、`IsAutoSize`、`Status` 等运行状态。
- 候选项 selected、hover、disabled、commit、cancel 等交互状态。
- Popup 当前 offset、placement、实际高度或异步加载结果。

## 2. Token 分类

### 2.1 候选弹层 padding Token

- `PopupContentPadding`

该 Token 控制 `PopupFrame` 内部 padding，并参与 `MaxPopupHeight` 计算。默认值为 `SharedToken.UniformlyPaddingXXS / 2` 的四边等距 padding。

### 2.2 候选项高度 Token

- `OptionHeight`

该 Token 是列表行的最小高度，默认取 `SharedToken.ControlHeight`。弹层最大高度等于 `OptionHeight × DisplayCandidateCount` 加上下内边距。自定义模板实际行高可超过最小值，这时视口内的完整行数会减少。

### 2.3 候选弹层最小宽度 Token

- `MinPopupWidth`

该 Token 控制候选弹层最小宽度，默认值为 `120`。实际弹层宽度仍受 popup placement、候选内容和布局约束影响。

### 2.4 候选文字颜色

`OptionColor` 用于普通行，`OptionSelectedColor` 用于选中行。Ant Design 和 Shadcn 使用主题次要文字与正常文字色。PrimeNG 按预设提供列表色。禁用态由共享候选列表项主题表达。空态使用 Mentions 主题的 `Padding` 作为默认值，允许实例覆盖。

## 3. 控件专项模型中的 Token 使用

`Controls[Mentions].Tokens` 覆盖候选弹层背景、内边距、加载区域间距，以及候选列表基础主题的 owner Global Token。`CandidateList` / `CandidateListItem` 为 Token owner 透明部件，跨 Popup 继承 Mentions identity。候选项为无 Own 的透明部件，按原默认公式读取 Mentions 有效全局颜色与水平 padding，ListBox Own 不再影响它们；候选列表默认无边框、无选中指示器，条目 BorderThickness 为零，因此基础主题的 LineWidth 不绘制分隔线。内部 MentionTextArea 使用自己的内部继承主题并跟随 Mentions owner；独立公开 TextArea 仍使用 TextArea identity，不把未支持的 resize/addon Own 复制给 Mentions。

MentionsToken 使用路径：

```text
SharedToken
   ↓
MentionsToken
   ↓
MentionsTheme.axaml
   ↓
PopupFrame + MaxPopupHeight + CandidateList viewport
```

主题使用点：

- `OptionHeight` 和 `PopupContentPadding` 由同一资源观察组读取。任一项更新时刷新弹层高度。
- `MinPopupWidth` 由实际弹层边框读取。

`MaxPopupHeight` 由候选项基准高度、`DisplayCandidateCount` 和 `PopupContentPadding` 算出，是弹层模板使用的运行时布局结果。

## 4. 控件家族影响

MentionsToken 只影响 Mentions 候选弹层，不直接影响 AutoComplete、Select、TreeSelect、ComboBox 或普通 TextArea。虽然这些控件也有 popup padding、option height 和 min popup width 语义，但它们各自拥有独立 Token scope。

调整 MentionsToken 时必须评估：

- `MentionsTheme.axaml`
- Mentions token.md 语义说明
- `MentionsShowCasePageTests`
- 候选弹层 loading、候选列表可视高度和 popup 最小宽度

## 5. 兼容性要求

MentionsToken 属于 Mentions 主题契约。`MentionsToken` 是公开类，主题算法的控件阶段会直接写它的属性，因此类型本身、生成的 `MentionsTokenKind`、AXAML resource 使用点和 token.md 语义说明已经形成稳定依赖。

Token 变更要求：

- 不擅自重命名或删除 `PopupContentPadding`、`OptionHeight`、`MinPopupWidth`。
- 不把实例数据、过滤状态、loading 状态、候选选择状态或 Form 状态迁移为 Token。
- 不在 MentionsToken 中复制 TextArea 输入边框、字体、清除按钮或校验状态 Token。
- 不把 `DisplayCandidateCount` 变成 Token；它是实例级行为属性。
- 需要破坏性变更时，必须先说明影响范围并获得授权。

## 6. 验证策略

| 改动类型 | 验证要求 |
| --- | --- |
| 修改 `PopupContentPadding` | 验证 popup 内边距、loading 布局、候选项裁剪和 `MaxPopupHeight`。 |
| 修改 `OptionHeight` | 验证候选项高度、键盘选中项可见性和 `DisplayCandidateCount` 对弹层高度的影响。 |
| 修改 `MinPopupWidth` | 验证短候选、长候选、Top/Bottom placement 和 Gallery 示例弹层宽度。 |
| 删除或重命名 Token | 默认不允许；如获授权，需同步 AXAML 引用、生成文件、Token 类型、生成数据和 token.md和控件文档。 |
| 文档改动 | 运行 `git diff --check`，检查文档链接存在。 |

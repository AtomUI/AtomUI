# AutoComplete Token 设计

本文档定义 AutoComplete 相关控件 Token 的专属语义、分类、使用范围和兼容边界。控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。AutoComplete 整体架构见 [AutoComplete 桌面版架构设计](overview.md)，内部实现原理见 [AutoComplete 桌面版实现原理](implementation.md)，设计和契约变化记录见 [AutoComplete Changelog](changelog.md)。

## 1. 定位

AutoComplete Token 只表达组件级视觉变量，例如尺寸、间距、颜色、圆角、阴影、图标尺寸和弹层边界。Token 不承载运行时选择、展开、加载、错误、上传任务、过滤条件或业务状态。

三个宿主分别注册独立的 Token 作用域。

- `AutoCompleteToken` 对应单行输入。
- `AutoCompleteSearchEditToken` 对应搜索输入。
- `AutoCompleteTextAreaToken` 对应多行输入。

## 2. Token 分类

Token 按控件语义分类维护：

| 分类 | 语义 | 代表 Token |
| --- | --- | --- |
| 尺寸与密度 | 控件高度、宽度、图标尺寸、内容最小尺寸。 | `OptionHeight`、`MinPopupWidth`、`MaxPopupWidth` |
| 间距与布局 | padding、margin、gap、offset、popup content padding。 | `PopupContentPadding`、`OptionMargin` |
| 颜色与状态视觉 | 文本、背景、边框、hover、selected、active、disabled 视觉。 | `OptionColor`、`OptionSelectedColor` |
| 结构与装饰 | 圆角、阴影、指示器、弹层和装饰线相关变量。 | `OptionBorderRadius`、`PopupContentPadding`、`MinPopupWidth`、`MaxPopupWidth` |

未出现在上表中的 Token 仍按源码中的组件语义维护，不按代码顺序机械分类。

## 3. 控件专项模型中的 Token 使用

候选弹层内的 `CandidateList` / `CandidateListItem` 为 Token owner 透明部件，其基础主题的 Global Token 和过渡时长跟随实际 AutoComplete 宿主。候选项不承诺 Own Token；颜色与水平 padding 按原默认公式读取实际宿主的有效全局值，ListBox Own 不再影响候选列表。

AutoComplete 的控件专项模型通过 Theme 消费 Token：

- C# 控件负责状态归一和伪类同步。
- AXAML/ControlTheme 负责把 Token 映射到背景、前景、边框、padding、尺寸和动效。
- Token 默认值从 SharedToken 派生，不直接读取控件实例状态。
- Token 类型、生成数据和 token.md 应显式维护，不依赖运行时反射扫描。

各输入部件按以下方式解析资源。

- 共享的 `AbstractAutoCompleteTheme` 以 `OwnerTokenResource` 读取全局值（`EnableMotion`、`ColorTextPlaceholder`、
  `ColorBgElevated`），在 AutoComplete、AutoCompleteSearchEdit、AutoCompleteTextArea 上分别解析为各自的有效值。
  候选弹层边框背景先解析到控件的内部属性 `PopupBackground` 再绑定进弹层（Popup 是 owner 透明容器，弹层内容同样继承
  AutoComplete 的 owner；控件上解析保持读取点集中在控件主题）。`PlaceholderForeground` 经模板绑定交给内部输入框。
- 内部 AutoCompleteTextAreaBox 跟随 AutoCompleteTextArea 宿主；LineEdit/SearchEdit 子控件沿现有独立输入身份使用默认主题，SearchEdit 的公开搜索 Button 保持 Button 身份。
- `OptionHeight` 设置候选行的最小高度，并参与弹层高度计算。上限取 `MaxDropDownHeight` 与
  `OptionHeight × DisplayCandidateCount + PopupContentPadding.Top + PopupContentPadding.Bottom` 中的较小值。
  自定义行内容可能高于最小高度，行数用于计算高度预算，实际可见行数由视口决定。
- 各终端成组读取 `OptionHeight` 与 `PopupContentPadding`。任一项更新时重新计算弹层高度，`MinPopupWidth` 直接由弹层边框读取。
- AutoComplete、AutoCompleteSearchEdit、AutoCompleteTextArea 均有独立 Own：OptionHeight、PopupContentPadding、MinPopupWidth、MaxPopupWidth；共享 AbstractAutoCompleteToken 的属性定义，取值规则由取值包的共享辅助类复用（Ant Design：`AutoCompleteTokenCalculator`），彼此的覆盖不传播。

## 4. 控件家族影响

调整 AutoComplete Token 时必须评估以下范围：

- `AutoComplete`
- `AutoCompleteLineEdit`
- `AutoCompleteSearchEdit`
- `AutoCompleteTextArea`
- 对应 Gallery ShowCase 的示例和源码片段。
- Light/Dark 主题、Browser/Desktop 主题和 Compact/Form/Popup 集成场景。

## 5. 兼容性要求

- 不删除或重命名已生成的 TokenKind、TokenResource key 和 AXAML 引用。
- 不把实例状态、交互状态或 `EffectiveXxx` 状态写成 Token。
- 不在 Token 中展开颜色、variant 和状态的组合矩阵；组合关系应由 Theme selector 表达。
- Token 默认值变更必须同步评估 Gallery 示例和截图可观察外观。
- 如需引入新 Token，必须同步 Token 类型、生成资源、主题引用和本文档。

## 6. 验证策略

| 改动类型 | 验证要求 |
| --- | --- |
| Token 文档 | `git diff --check`，检查相对链接存在。 |
| Token 默认值 | 运行对应控件测试，走查 Light/Dark 和 Browser 主题。 |
| Token 名称或数量 | 检查 generated TokenResource key、AXAML 引用和 token.md。 |
| 主题映射 | 走查 hover、pressed、selected、disabled、loading 等状态视觉。 |

## 独立 Token 身份与共享计算

内部 textarea 的全局值与候选列表跟随真实宿主。独立使用的公开 TextArea 以及调用方提供的独立输入控件保持自身身份；Semantic Part 的 class route 保持不变。

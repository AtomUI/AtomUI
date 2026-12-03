# CheckBox Token 设计

本文档定义 CheckBox 相关控件 Token 的专属语义、分类、使用范围和兼容边界。控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。CheckBox 整体架构见 [CheckBox 桌面版架构设计](overview.md)，内部实现原理见 [CheckBox 桌面版实现原理](implementation.md)，设计和契约变化记录见 [CheckBox Changelog](changelog.md)。

## 1. 定位

CheckBox Token 只表达组件级视觉变量，例如尺寸、间距、颜色、圆角、阴影、图标尺寸和弹层边界。Token 不承载运行时选择、展开、加载、错误、上传任务、过滤条件或业务状态。

当前 Token scope：

- `CheckBoxToken`，scope id 为 `CheckBox`，源码位于 `src/AtomUI.Desktop.Controls/CheckBox/CheckBoxToken.cs`。

## 2. Token 分类

Token 按控件语义分类维护：

| 分类 | 语义 | 代表 Token |
| --- | --- | --- |
| 尺寸与密度 | 指示框、勾选标记和半选标记的尺寸。 | `CheckIndicatorSize`、`CheckedMarkSize`、`IndicatorTristateMarkSize`、`IndicatorTristateMarkHeight` |
| 间距与布局 | padding、margin、gap、offset、popup content padding。 | `TextMargin` |
| 颜色与状态视觉 | 文本、背景、边框、hover、selected、active、disabled 视觉。 | `IndicatorTristateMarkColor`、`IndicatorHoverBorderColor` |
| 结构与装饰 | 圆角、阴影、指示器、弹层和装饰线相关变量。 | `CheckIndicatorSize`、`IndicatorTristateMarkSize` |

未出现在上表中的 Token 仍按源码中的组件语义维护，不按代码顺序机械分类。

## 3. 控件专项模型中的 Token 使用

CheckBox 的控件专项模型通过 Theme 消费 Token：

- C# 控件负责状态归一和伪类同步。
- AXAML/ControlTheme 负责把 Token 映射到背景、前景、边框、padding、尺寸和动效。
- Token 默认值从 SharedToken 派生，不直接读取控件实例状态。
- Token 类型、生成数据和 token.md 应显式维护，不依赖运行时反射扫描。
- CheckBox 与它唯一宿主的无身份部件 `CheckBoxIndicator` 都以 `CheckBoxTokenResource` 读取，`Controls[CheckBox]` 覆盖作用于
  指示器的尺寸（`CheckIndicatorSize`）、勾选标记尺寸（`CheckedMarkSize`）、圆角（全局 `BorderRadiusSM`）、边框与颜色；
  勾选标记读取当前控件作用域的 `ColorWhite`。Shadcn 暗色以主色配对的 `ColorTextLightSolid` 绘制该标记。PrimeNG 预设由其算法的 CheckBox 控件阶段设置
  `CheckIndicatorSize` / `CheckedMarkSize`（Aura、Nora 20 / 14，Lara 24 / 14），圆角沿用全局 `BorderRadiusSM`。
- CheckBoxGroup 以 `CheckBoxGroupTokenResource SpacingXS` 设置选项间距；组内选项是 CheckBox，按 CheckBox 自身 identity 读取，
  `Controls[CheckBoxGroup]` 的颜色覆盖不作用于选项。

### 半选标记

`IndicatorTristateMarkSize` 定义宽度。`IndicatorTristateMarkHeight` 定义可选的独立高度，取值为 `null` 时高度等于宽度。
两个尺寸均以 DIP 为单位。Ant Design、Shadcn 和 PrimeNG 将高度设为 `null`，沿用 `FontSizeLG / 2` 的方块。
设计语言可在 `CheckBoxTokenRule` 中给出较小的高度形成横杠或小矩形，应用也可以用 `Controls[CheckBox]` 为当前主题作用域覆盖尺寸。
模板把标记居中放在指示框内，启用和禁用状态共用同一套尺寸。

`IndicatorTristateMarkColor` 是启用态半选标记的前景。各取值包基于当前控件视图的容器底色给默认值，`Controls[CheckBox]` 可独立覆盖标记色。禁用半选继续使用 `ColorTextDisabled`。外部取值包需为新颜色字段赋值并针对相同 Token Schema 重编。

## 4. 控件家族影响

调整 CheckBox Token 时必须评估以下范围：

- `CheckBox`
- `CheckBoxGroup`
- `CheckBoxItemsControl`
- 对应 Gallery ShowCase 的示例和源码片段。
- Light/Dark 主题、Browser/Desktop 主题和 Compact/Form/Popup 集成场景。

## 5. 兼容性要求

- 不删除或重命名已生成的 TokenKind、TokenResource key 和 AXAML 引用。
- 不把实例状态、交互状态或 `EffectiveXxx` 状态写成 Token。
- 不在 Token 中展开颜色、variant 和状态的组合矩阵；组合关系应由 Theme selector 表达。
- Token 默认值变更必须同步评估 Gallery 示例和截图可观察外观。
- 如需引入新 Token，必须同步 Token 类型、生成资源、主题引用和本文档。
- 升级到包含 `IndicatorTristateMarkHeight` 的控件包时，外部设计语言取值包需要针对新 Token schema 重新构建，
  并在其 CheckBox 取值规则中为高度赋值。采用 `null` 可以保留按 `IndicatorTristateMarkSize` 绘制方块的行为。

## 6. 验证策略

| 改动类型 | 验证要求 |
| --- | --- |
| Token 文档 | `git diff --check`，检查相对链接存在。 |
| Token 默认值 | 运行对应控件测试，走查 Light/Dark 和 Browser 主题。 |
| Token 名称或数量 | 检查 generated TokenResource key、AXAML 引用和 token.md。 |
| 主题映射 | 走查 hover、pressed、selected、disabled、loading 等状态视觉。 |

## 2026-11-20 新增 Token

默认值与新增前的外观一致；PrimeNG 主题在各自控件阶段中赋值。

| Token | 默认值 | 用途 |
| --- | --- | --- |
| `IndicatorHoverBorderColor` | `ColorPrimaryHover` | 未选中 / 半选指示器悬停边框 |

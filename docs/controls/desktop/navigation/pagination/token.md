# Pagination Token 设计

本文档定义 Pagination 相关控件 Token 的专属语义、分类、使用范围和兼容边界。控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。Pagination 整体架构见 [Pagination 桌面版架构设计](overview.md)，内部实现原理见 [Pagination 桌面版实现原理](implementation.md)，设计和契约变化记录见 [Pagination Changelog](changelog.md)。

## 1. 定位

Pagination Token 只表达组件级视觉变量，例如尺寸、间距、颜色、圆角、阴影、图标尺寸和弹层边界。Token 不承载运行时选择、展开、加载、错误、上传任务、过滤条件或业务状态。

当前 Token scope：

- `PaginationToken` 与 `SimplePaginationToken` 分别属于完整和简洁分页器，共用 `AbstractPaginationToken` 的尺寸和颜色定义。

## 2. Token 分类

Token 按控件语义分类维护：

| 分类 | 语义 | 代表 Token |
| --- | --- | --- |
| 尺寸与密度 | 控件高度、宽度、图标尺寸、内容最小尺寸。 | `ItemSize`、`ItemSizeSM`、`PaginationQuickJumperInputWidth`、`PaginationMiniQuickJumperInputWidth` |
| 间距与布局 | padding、margin、gap、offset、popup content padding。 | `InputOutlineOffset`、`PaginationItemPaddingInline` |
| 颜色与状态视觉 | 文本、背景、边框、hover、selected、active、disabled 视觉。 | `ItemBg`、`ItemActiveBg`、`ItemLinkBg`、`ItemActiveBgDisabled`、`ItemActiveColorDisabled`、`ItemInputBg` |
| 结构与装饰 | 圆角、阴影、指示器、弹层和装饰线相关变量。 | 按源码 Token 语义维护 |

未出现在上表中的 Token 仍按源码中的组件语义维护，不按代码顺序机械分类。

## 3. 控件专项模型中的 Token 使用

- `Middle` 使用 `ItemSize`，`Small` 使用 `ItemSizeSM`。`Custom` 从基础尺寸开始，允许通过专用 Style 覆盖尺寸。页码自动宽度取内容宽度与有效高度的较大值。
  `Large` 统一使用当前分页器作用域的 `ControlHeightLG`，将导航项、内置条数选择器和快速跳转输入框对齐。
  `SizeChangerTemplate` 的用户内容不匹配默认选择器样式。

- `ItemLinkBg` 与 `InputOutlineOffset` 是保留 Token（`[ReservedToken]`）：前者对应 antd Pagination `itemLinkBg`，只绘制 bordered 变体的
  上一页/下一页按钮，AtomUI 没有该变体；后者对应 antd 内部 `inputOutlineOffset`（简洁模式输入框焦点阴影的 x 偏移），这里简洁模式输入框
  是 LineEdit，焦点阴影由 Input 家族绘制。
- `ItemInputBg` 是 SimplePagination 输入框背景；`PaginationMiniQuickJumperInputWidth` 是小尺寸时快速跳转与简洁模式输入框的宽度（antd
  `controlHeightLG * 1.1`）。
- `PaginationLayoutMiniSpacing` 是完整分页与简洁分页的小尺寸布局间距，默认取 `UniformlyMarginXXS / 2` 和
  `ControlOutlineWidth` 中的较大值，给紧凑布局里的输入焦点环留出空间。
- `SimplePagination` 使用自己作用域的 `InputPaddingSM` 设置小尺寸编辑框的内边距。Shadcn 预设从两侧纵向内边距中扣除
  `ControlOutlineWidth`，结果最低为零。水平方向内边距和翻页按钮的尺寸沿用各主题的对应 Token。
- `PaginationItemPaddingInline` 是页码项的行内（水平）内间距，作用于页码文字，宽页码（如四位数）不再贴边；默认 `UniformlyMarginXXS * 1.5, 0`。
- 页码项 `PaginationNavItem` 被 Pagination 与 SimplePagination 共用，以 `OwnerTokenResource` 读取所在分页控件的有效全局 Token；页码项内的
  图标呈现器是注册部件，图标尺寸与跳转/省略图标颜色由页码项读取后向下绑定。SimplePagination 有自己的 Own，公共尺寸/禁用色/布局与输入宽度经抽象层共享定义、由取值包的共享辅助类共享取值规则（Ant Design：`PaginationTokenCalculator`），按终端独立覆盖。


Pagination 的控件专项模型通过 Theme 消费 Token：

- C# 控件负责状态归一和伪类同步。
- AXAML/ControlTheme 负责把 Token 映射到背景、前景、边框、padding、尺寸和动效。
- Token 默认值从 SharedToken 派生，不直接读取控件实例状态。
- Token 类型、生成数据和 token.md 应显式维护，不依赖运行时反射扫描。

## 4. 控件家族影响

调整 Pagination Token 时必须评估以下范围：

- `Pagination`
- `SimplePagination`
- `AbstractPagination`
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

ItemInputBg 移到 SimplePagination。PaginationItemPaddingInline 只绘制页码文字，保留在 Pagination，不添加给只有箭头的 SimplePagination；ItemLinkBg/InputOutlineOffset 继续保留原 Reserved 状态。

## 2026-11-20 新增 Token

默认值与新增前的外观一致；PrimeNG 主题在各自控件阶段中赋值。

| Token | 默认值 | 用途 |
| --- | --- | --- |
| `ItemColor` / `ItemHoverColor` / `ItemHoverBg` | `ColorText` / `ColorText` / `ColorBgTextHover` | 页码项文字与悬停 |
| `ItemActiveColor` / `ItemActiveBorderColor` | `ColorPrimary` | 选中页文字与边框 |
| `ItemActiveHoverColor` / `ItemActiveHoverBorderColor` | `ColorPrimaryHover` | 选中页悬停 |
| `ItemActiveFontWeight` | `FontWeightStrong` | 选中页字重 |
| `ItemBorderRadius` | `BorderRadius` | 页码项圆角 |

# Window Token 设计

本文档定义 Window 相关控件 Token 的专属语义、分类、使用范围和兼容边界。控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。Window 整体架构见 [Window 桌面版架构设计](overview.md)，内部实现原理见 [Window 桌面版实现原理](implementation.md)，设计和契约变化记录见 [Window Changelog](changelog.md)。

## 1. 定位

Window Token 只表达组件级视觉变量，例如尺寸、间距、颜色、圆角、阴影、图标尺寸和弹层边界。Token 不承载运行时选择、展开、加载、错误、上传任务、过滤条件或业务状态。

当前 Token scope：

- `WindowToken`，scope id 为 `Window`，源码位于 `src/AtomUI.Desktop.Controls/Window/WindowToken.cs`。

## 2. Token 分类

Token 按控件语义分类维护：

| 分类 | 语义 | 代表 Token |
| --- | --- | --- |
| 尺寸与密度 | 控件高度、宽度、图标尺寸、内容最小尺寸。 | `TitleBarHeight` |
| 颜色与状态视觉 | 文本、背景、边框、hover、selected、active、disabled 视觉。 | `SystemBarColor`、`FrameBorderActive`、`FrameBorderInactive` |
| 结构与装饰 | 圆角、阴影、指示器、弹层和装饰线相关变量。 | `CornerRadius`、`FrameShadows`、`FullscreenPopoverShadows` |

`FrameBorderActive` / `FrameBorderInactive` 只服务 Windows 10 CSD 的客户区顶边补偿，带 alpha 以复现 DWM 阴影纹理的合成效果；它们不是通用窗口边框 Token，也不参与 Win11、Linux 或 macOS 的边框绘制。详细触发条件和禁用范围见 [实现原理](implementation.md#62-windows-10-顶边-frame-补偿)。

`FrameShadows` 控制窗口外框的自绘阴影。各设计语言的默认规则读取全局 `WindowFrameShadows`，其初始值为 Ant Design 的三层窗口阴影。主题与作用域可以覆盖 `WindowFrameShadows` 来调整默认值，也可直接设置 Window 的 `FrameShadows`，包括使用 `none` 关闭阴影。`FrameShadows` 的显式值优先。

Popup 的边框和阴影由 Popup 及其内容主题控制。独立窗口宿主使用 `PopupRootShadow`，Overlay 宿主使用 `OverlayHostShadow`。

`FullscreenPopoverShadows` 是全屏标题栏宿主在 `AutoHide` 与 `Pinned` 覆盖模式下的表面阴影；`Docked` 模式不使用。全屏标题栏的内边距、标题、Logo 和 caption button 尺寸来自默认标题栏自身的 [WindowTitleBar Token](../window-title-bar/token.md)，Window Token 不为全屏状态提供第二套标题栏度量。模式与宿主模型见 [Window 全屏标题栏设计](full-screen-title-bar-design.md)。

未出现在上表中的 Token 仍按源码中的组件语义维护，不按代码顺序机械分类。

窗口初始显示与后续主题发布均读取当前上下文的 Window Token；局部 Provider 经现有顶层 lease 传递到窗口。窗口内部的注册子控件（如 WindowTitleBar）保持自己的身份。

## 3. 控件专项模型中的 Token 使用

Window 的控件专项模型通过 Theme 消费 Token：

- C# 控件负责状态归一和伪类同步。
- AXAML/ControlTheme 负责把 Token 映射到背景、前景、边框、padding、尺寸和动效。
- Token 默认值从 SharedToken 派生，不直接读取控件实例状态。
- Token 类型、生成数据和 token.md 应显式维护，不依赖运行时反射扫描。

## 4. 控件家族影响

调整 Window Token 时必须评估以下范围：

- `Window`
- `ReactiveWindow`
- `WindowChromeManager`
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

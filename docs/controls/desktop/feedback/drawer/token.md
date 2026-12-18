# Drawer Token 设计

本文档定义 Drawer 相关控件 Token 的专属语义、分类、使用范围和兼容边界。控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。Drawer 整体架构见 [Drawer 桌面版架构设计](overview.md)，内部实现原理见 [Drawer 桌面版实现原理](implementation.md)，设计和契约变化记录见 [Drawer Changelog](changelog.md)。

## 1. 定位

Drawer Token 只表达组件级视觉变量，例如尺寸、间距、颜色、圆角、阴影、图标尺寸和弹层边界。Token 不承载运行时选择、展开、加载、错误、上传任务、过滤条件或业务状态。

当前 Token scope：

- `DrawerToken`，scope id 为 `Drawer`，源码位于 `src/AtomUI.Desktop.Controls/Drawer/DrawerToken.cs`。

## 2. Token 分类

Token 按控件语义分类维护：

| 分类 | 语义 | 代表 Token |
| --- | --- | --- |
| 尺寸与密度 | 控件高度、宽度、图标尺寸、内容最小尺寸。 | `MiddleSize`、`LargeSize`、`SmallSize` |
| 间距与布局 | padding、margin、gap、offset、popup content padding。 | `HeaderMargin`、`FooterPadding`、`CloseIconPadding`、`CloseIconMargin`、`ContentPadding`、`PushDistance` |
| 颜色与状态视觉 | 文本、背景、边框、hover、selected、active、disabled 视觉。 | 按源码 Token 语义维护 |
| 结构与装饰 | 圆角、阴影、指示器、弹层和装饰线相关变量。 | `BoxShadowDrawerLeft`、`BoxShadowDrawerRight`、`BoxShadowDrawerUp`、`BoxShadowDrawerDown`、`EdgeBorderColor`、`EdgeBorderThickness` |

未出现在上表中的 Token 仍按源码中的组件语义维护，不按代码顺序机械分类。

## 3. 控件专项模型中的 Token 使用

Drawer 的控件专项模型通过 Theme 消费 Token：

- C# 控件负责状态归一和伪类同步。
- AXAML/ControlTheme 负责把 Token 映射到背景、前景、边框、padding、尺寸和动效。
- Token 默认值从 SharedToken 派生，不直接读取控件实例状态。
- Token 类型、生成数据和 token.md 应显式维护，不依赖运行时反射扫描。
- `Drawer` 挂载后共用一组资源监听，为当前尺寸档的 `DialogSize`、`PushDistance`、`EdgeBorderColor` 和
  `EdgeBorderThickness` 提供 Template 优先级默认值。公开属性可覆盖，卸载时释放监听。
- `DrawerContainer` 按方位把边框厚度组合成单边 `Thickness`，通过 `SetCurrentValue` 写入内容容器，颜色由模板绑定传递。边框朝向底层内容，左侧抽屉画右边框，RTL 下保持物理方向。
- Ant Design 提供四向阴影，边框默认透明且厚度为 0。PrimeNG 直接使用预设的模态阴影、边框、间距和标题排版。Shadcn 的四个方向共用当前样式的抽屉阴影，Vega 额外使用轮廓色和 1 DIP 边框。

## 4. 控件家族影响

调整 Drawer Token 时必须评估以下范围：

- `Drawer`
- 对应 Gallery ShowCase 的示例和源码片段。
- Light/Dark 主题、Browser/Desktop 主题和 Compact/Form/Popup 集成场景。

## 5. 兼容性要求

- 不删除或重命名已生成的 TokenKey、TokenResource key 和 AXAML 引用。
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

## 7. 有效 Token 与作用域边界

面板、遮罩、标题排版、关闭按钮装饰和内边距显式读取 `DrawerTokenResource`，使用 `Controls[Drawer]`
的有效值。运行时创建的容器在覆盖层边界桥接 Drawer 的主题上下文，打开期间的局部 Publish 会刷新同一面板；
关闭/脱离时移除并释放桥接，重新打开按当前上下文重建。嵌套的已注册内容控件保留自己的 Token 身份。
`PushDistance` 使用 `Dimension`。三套主题均默认为 `40%`，按父面板完成排列的尺寸计算。显式长度使用 DIP，清除局部配置后重新采用当前主题。

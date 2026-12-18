# SplitView 桌面版实现原理

## 1. 实现定位

实现位于 [SplitView](../../../../../src/AtomUI.Desktop.Controls/SplitView)。保留 Avalonia 的面板状态、
模板设置和路由事件，在派生类型上配置关闭策略、焦点恢复与长度过渡。

## 2. 源码文件结构

| 文件 | 职责 |
| --- | --- |
| `SplitView.cs` | 状态提交、输入监听、焦点及过渡参数。 |
| `SplitViewPaneDismissTriggers.cs` | 可组合的外部指针、Escape 和返回策略。 |
| `SplitViewReflectionExtensions.cs` | 隔离基类组合订阅的固定成员访问。 |
| `Themes/SplitViewTheme.axaml` | 单一模板、裁剪、区域排布、可见性及过渡绑定。 |
| `SplitViewToken.cs` | 面板长度和动效 Token 契约。 |

## 3. 核心类职责

基类维护 `TemplateSettings` 和方向、模式、开关伪类。派生控件在自身元数据中将继承的
`IsPaneOpenProperty` 设为默认双向。属性强制回调在值实际变化时才进入基类可取消事件。

## 4. 状态与数据流

外部指针和返回通过 `SetCurrentValue` 提交，保留已有绑定。Escape 只在策略允许时进入基类的按键处理。
更改 `PaneDismissTriggers` 或 `DisplayMode` 会丢弃旧手势并按新配置重新建立订阅。

## 5. 生命周期与模板接入

`PART_PaneRoot` 裁剪面板，`PART_PanePresenter` 与 `PART_ContentPresenter` 保留内容实例。
`LightDismissLayer` 位于主内容上方。面板完全折叠时，主题禁用该区域并移除 Tab 导航。
离树解除顶层窗口订阅并清除监听目标和焦点引用。重挂使用原模板时依据当前展开状态恢复监听。

## 6. 交互与事件处理

按下和松开使用顶层窗口的命中结果。命中面板、原生弹窗或覆盖层弹窗时保留面板。
捕获丢失会撤销按下记录。真正收起时只处理即将隐藏区域内的焦点，先检查打开前的同窗口目标，
目标失效后尝试主内容中的可用 Tab 入口。

## 7. 内部算法与关键流程

左右边使用宽度过渡，上下边使用高度过渡。切换轴时先移除旧过渡，避免对自动长度插值。
`CompactOverlayInset` 为主内容留出紧凑条的物理边距，面板长度和书写方向均由模板读取。

## 8. 资源、性能与 AOT 边界

三套主题的 `OpenPaneThemeLength` 和 `CompactPaneThemeLength` 默认值为 320 和 48 DIP。
展开与收起时长默认分别为 200 和 100 毫秒。`PaneMotionEasing` 默认使用 `0.1,0.9,0.2,1.0` 曲线。
主题使用共享颜色和线宽绘制背景、遮罩及边线。

Avalonia 12.2.2 应用模板和切换显示模式时可能重新订阅窗口指针松开和返回事件。
这两个监听共用 `_pointerDisposable`。兼容层用 `FixedMemberReflection` 校验字段名和
`IDisposable` 类型，清除并释放该订阅。仅缓存字段元数据。升级基类时需核对订阅的安装时机与释放路径。

## 9. 维护不变量

单次输入至多提交一次开关请求。切向不替换面板或内容，重挂不重放开合事件。
[SplitViewStateVerification](../../../../../tools/performances/AtomUI.Performance/Suites/SplitView/SplitViewStateVerification.cs)
检查映射、事件和动效，交互改动还需用可输入的面板核对焦点、捕获和绑定。

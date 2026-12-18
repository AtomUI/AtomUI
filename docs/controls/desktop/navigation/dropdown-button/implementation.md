# DropdownButton 桌面版实现原理

## 1. 实现定位

`DropdownButton` 在 [Button](../../general/button/implementation.md) 的内容、命令和外观状态上增加菜单触发与配置。
公开语义见[架构设计](overview.md)，接口迁移见[变更记录](changelog.md)。

## 2. 源码文件结构

在 `src/AtomUI.Desktop.Controls/` 下，`DropdownButton/` 保存控件、Semantic Part 声明与 Token，
`Buttons/Themes/DropdownButtonBaseTheme.axaml` 提供尺寸、状态和动效，
`Buttons/Themes/DropdownButtonTheme.axaml` 定义触发器模板与指示器。共享菜单逻辑位于 `Flyouts/` 与 `Menu/`。

## 3. 核心类职责

| 类型 | 负责的状态 |
| --- | --- |
| `DropdownButton` | 菜单引用、触发配置、当前注册和按钮的展开外观 |
| `FlyoutStateHelper` | 输入路由、悬停计时、焦点范围和共享菜单交接 |
| `MenuFlyout` | 数据源、展示目标、当前配置提供方及运行时 presenter |
| `MenuFlyoutPresenter` | 菜单布局、容器准备与释放、点击转发 |
| `Popup` | 物理宿主、定位翻转、钉住约束以及开关动效 |

## 4. 状态与数据流

触发助手与按钮同寿命。菜单、触发方式和两个延迟由按钮单向提供。菜单接收定位、箭头、动效与宿主选项，
由当前展示目标决定测量下限。`Items` 或 `ItemsSource` 经菜单交给 presenter，容器和分组由菜单系统维护。
按钮不复制集合，也不维护选中项。

## 5. 组合结构模型

```text
DropdownButton
├── Frame、ShadowsFrame
├── PART_DropdownIndicator
├── PART_RootLayout
│   ├── PART_LoadingIcon
│   ├── PART_ButtonIcon
│   └── PART_ContentPresenter
└── DropdownFlyout → Popup → MenuFlyoutPresenter → ArrowDecoratedBox → 菜单容器
```

上图表示协作关系，弹层通过定位目标关联按钮，拥有独立的展示子树。

| 节点 | 类型与边界 | 作用 |
| --- | --- | --- |
| `Frame`、`ShadowsFrame` | `DashedBorder`、`Border`，internal-observable | 分别绘制边框背景和阴影。有效变体为 Dashed 时设置描边序列。 |
| `PART_DropdownIndicator` | `IconPresenter`，template-stable | 停靠在逻辑尾端，独立于内容对齐和主图标尺寸。 |
| `PART_RootLayout` | `DockPanel`，template-stable | 在指示器预留后的空间内排列内容。 |
| `PART_ButtonIcon` | `IconPresenter`，template-stable | 使用按钮前景色及有效图标可见性，按 `IconPlacement` 停靠。 |
| `PART_LoadingIcon` | `ContentPresenter`，template-stable | 加载期间通过 `IconPresenter` 承载 `LoadingIcon` 或应用 `LoadingIndicatorTemplate`，退出时释放模板内容。 |
| `PART_ContentPresenter` | `ContentPresenter`，template-stable | 展示按钮的内容与内容模板。 |

弹层根由 presenter 标记，菜单项由容器准备路径标记。分组标题、菜单项文字及图标在各自模板中声明标记。
应用只依赖 [Semantic Part 契约](semantic-part.md) 所列的生成样式。

## 6. 生命周期与模板接入

挂载时启用触发助手。菜单尚无配置提供方时，按钮建立一次事件订阅和属性转发。共享菜单打开前，助手先通知旧提供方释放，
再核对当前菜单与锚点，交给新触发器配置。模板重建只更换按钮的视觉节点，助手不重复订阅。

释放时先解绑菜单事件，清除展开外观，在定位绑定仍有效时关闭物理宿主，再释放绑定并交还配置权。
关闭回调可以同步替换菜单，旧注册退役后以当前属性为准。卸载同时取消悬停计时、焦点监听和钉住请求。

## 7. 交互与事件处理

Click 服从按钮的点击判定。Hover 在按钮与弹层间移动时保留菜单。Focus 同时监听锚点和已打开的弹层内容失焦，
在输入分派后核对本次打开与最终焦点。切换触发方式或关闭弹层时释放对应的监听。
菜单项执行命令后可能把原始 `Click` 标记为已处理。presenter 仍监听该冒泡事件，向菜单报告被点击的条目。
按钮重新发出携带原菜单项的 `MenuItemClicked`，不重复执行菜单项命令。

## 8. 内部算法与关键流程

- **测量**。打开时使复用的 presenter 重新测量。当前目标以此菜单为 `DropdownFlyout` 时才读取其 `PopupWidth`。
  自动模式保留内容宽度，下限模式取内容和按钮宽度的较大值。等宽与固定模式按请求宽度和可用空间重新测量。
  更改模式或所依赖的按钮宽度只使当前打开的菜单测量失效。
  此路径不写 presenter 的 `MinWidth`，因此取消打开、重开和换主均保留原样式与本地约束。
- **方向**。默认相对阅读起始边对齐。RTL 下显式左右边转换为弹层所用的锚点坐标，实际翻转由 Popup 处理。
- **钉住**。仅在已挂载、已钉住并有关联菜单时跟踪视觉祖先可见性。重新显示时由触发器请求打开。
  取消钉住、菜单更换、卸载或再次隐藏会使已排队的旧请求失效。

## 9. 资源、性能与 AOT 边界

默认指示器由主题的 `IconTemplate` 按实例构建。固定视觉关系使用模板绑定和样式，过渡在样式 Setter 上声明。
运行时菜单位于模板外，使用静态属性对逐项绑定。每次获取前检查注册是否已释放，以处理属性通知引起的同步替换。
资源归属见 [Token 设计](token.md)，动效归属见[共享弹层接入契约](../../../../architecture/systems/motion/popup-motion.md)。

## 10. 维护不变量

一次打开只有一个配置提供方。未获配置权的按钮不得修改当前菜单。菜单关闭后允许复用 presenter，
其测量不能携带旧按钮宽度。普通菜单与钉住预览均须在宿主退役时释放引用。

## 11. 测试与验证

复查共享菜单换主、打开取消、关闭回调替换菜单、内容增删与重置、重套模板、焦点跨根、悬停延迟与钉住页面往返。
对比原生和覆盖层宿主，核对按钮图标、虚线、加载模板及每种设计语言下的实际菜单。
通过重复挂卸后的事件次数与弱引用回收核对资源释放。变更绑定、生成或注册路径时按
[AOT 编程规范](../../../../engineering/development/aot-programming-guidelines.md) 验证。

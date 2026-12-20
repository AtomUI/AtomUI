# Popup 桌面版架构设计

本文档定义 `AtomUI.Desktop.Controls.Popup` 的公共契约、宿主策略、表面所有权和主题边界。内部实现见
[Popup 桌面版实现原理](implementation.md)，Token 语义见 [Popup Token 设计](token.md)，变化记录见
[Popup Changelog](changelog.md)。窗口 layer 的全局职责见
[AtomUI 视觉层规范](../../../../architecture/systems/rendering/visual-layers.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 |  |
| 控件状态 | Stable |

Popup 是 AtomUI 桌面弹层体系的共享低层原语，继承 Avalonia `Popup` 的 anchor、placement、light-dismiss、native
window 与 overlay host 能力，并增加 AtomUI 的定位、阴影、动效、翻转通知和可选表面契约。Flyout、ToolTip、
ContextMenu、菜单、选择器和 Picker 等专用控件复用该原语，但继续拥有各自的 Presenter 和内容表面。

Popup 不提供默认 Padding、边框、箭头或内容布局。调用方负责 Child 内容结构；Popup 只在 Child bounds 内提供可选的
frame surface 与 host shadow。

Popup 同时拥有弹层家族的内部钉住打开物理契约。`internal IsPopupPinnedOpen` 只供测试和内部诊断使用：内容、锚点、attach、effective visible/enabled、TopLevel 和 placement 全部有效后保持 Popup 打开，普通关闭和关闭动效被拦截；PlacementTarget、logical owner、content、TopLevel 或窗口生命周期失效时仍必须立即清理。解除 pin 不关闭已打开 Popup，但必须取消尚未打开的 pending 请求。控件语义 owner、Flyout、ToolTip 和 ContextMenu 的接入规则见 [Popup 钉住打开设计](popup-pinned-open-design.md)。

## 2. 设计语言

Popup 的设计语言是“可定位的透明承载原语”。宿主保持透明并提供窗口/layer 能力，内容默认拥有自己的表面；调用方
显式提供 frame surface 时，该表面只覆盖实际内容 bounds。阴影可以延伸到透明区域，但不能把整个 host 变成不透明矩形。

该模型把 host、frame 和 content 分成稳定职责：host 决定 native/overlay、定位和输入；frame 决定可选表面与阴影；
content 决定 Padding、边框、箭头和业务视觉。

## 3. API 与契约模型

### 弹层宿主

Flyout、FlyoutHost、菜单、下拉按钮及选择器通过 `PopupHostMode` 指定下一次打开弹层时的宿主。
默认值 `Overlay` 使用当前窗口的覆盖层。`Native` 请求独立弹窗，平台无法创建时由 Avalonia 回退到覆盖层。
回退不改写配置。菜单项与子菜单沿用所属菜单的选择，替换 Flyout 后新实例接收当前配置。
模板与运行时创建的弹层都将该枚举映射到 Avalonia 的 `ShouldUseOverlayLayer`。
定位方向、阴影与关闭策略由各自的属性控制。

### Popup 原语

| API | 类型 | 语义 |
| --- | --- | --- |
| `SurfaceBackground` | `IBrush?` | Popup frame 在 Child bounds 内绘制的可选表面；默认 `null`，表示内容拥有表面。只有显式非空 Brush 才启用 host-owned surface。 |
| `PopupRootShadow` | `BoxShadows` | native `PopupRoot` 路径的 frame shadow。 |
| `OverlayHostShadow` | `BoxShadows` | `OverlayPopupHost` 路径的 frame shadow。 |
| `Placement` | `PlacementMode` | 默认 `Bottom`，表示调用方设置的方向或定位方式。发生翻转后仍保留配置值。 |
| `PlacementStrategy` | `PopupPlacementStrategy` | 默认 `Enhanced`，计算锚点间距、阴影、箭头和翻转。`Native` 使用 Avalonia 定位语义，保留原始偏移，不报告翻转。 |
| `MarginToAnchor` | `double` | 内容 frame 与 anchor 之间的逻辑像素间距。 |
| `IsPointAtCenter` | `bool` | 箭头型内容是否按目标中心修正定位。 |
| `CustomPlacementCallback` | `CustomPlacementCallback?` | AtomUI 完成 placement 后的扩展回调。 |
| `IsHorizontalFlipped` / `IsVerticalFlipped` | `bool` | 当前定位相对请求方向的只读翻转结果。 |
| `PositionFlipped` | `EventHandler<PopupFlippedEventArgs>` | 每次 AtomUI 定位完成后报告两个轴的翻转结果，先于 `CustomPlacementCallback` 触发。 |
| `OpenMotion` / `CloseMotion` | `AbstractMotion?` | host 内容打开和关闭动效。 |
| `MotionDuration` / `IsMotionEnabled` | `TimeSpan` / `bool` | 当前 Popup 的动效时长和开关。 |

Avalonia `Popup` 继承属性继续负责 `Child`、`PlacementTarget`、`IsOpen`、`IsLightDismissEnabled`、offset、anchor、
gravity、overlay 选择和焦点行为。AtomUI 不复制这些契约。

### 选择定位方式

直接使用 Popup 时，可用 `<atom:Popup Placement="BottomEdgeAlignedLeft" MarginToAnchor="4" />` 设置方向和间距。
`CustomPlacementCallback` 可以在增强定位后修改计算结果。要完全接管定位，在任一策略下设置
`Placement="Custom"` 并提供 `CustomPopupPlacementCallback`。

打开期间可切换策略或通过绑定更新方向。`PlacementStrategy` 和宿主选择互相独立，在覆盖层和独立弹窗上
均可使用增强或原生定位。需要 Avalonia 原生定位时指定 `PlacementStrategy="Native"`。

窗口自绘标题栏会遮挡覆盖层。两种策略下，锚定控件的弹层都会按标题栏下方的可用空间判断能否放下，
并遵循 `PlacementConstraintAdjustment` 指定的翻转和滑移规则。显式 `Custom` 定位由调用方自行处理边界。

打开期间可以替换 `Child`。新内容接管现有宿主和滚轮事件，旧内容脱离视觉树，替换本身不触发
`Closed` 或 `Opened`。常驻打开模式下移除内容会结束本次会话。

### 打开与关闭动效配置

Popup 提供 OpenMotionProperty/CloseMotionProperty 的共享注册；同包控件族基类通过 AddOwner 复用，保持已有属性身份。直接 Popup 的两项元数据默认均为 null。

配置类型均为 `AbstractMotion?`，通过 AddOwner 复用 Popup 的现有属性注册，不启用逻辑树自动继承。未配置时采用本组件主题默认；显式 `null` 禁用对应方向，ClearValue 恢复主题默认，Style/绑定/本地值遵循正常优先级。

配置归属、继承边界与内存门禁见[共享弹层契约](../../../../architecture/systems/motion/popup-motion.md)；设计与源码/Gallery 的符合程度由[验证状态](../../../../architecture/systems/motion/verification.md#弹层组件动效接入状态)单独维护。

## 4. 行为与状态模型

Popup 使用显式 surface ownership，不根据 Child 类型、Child Background、透明度、Dialog ancestry 或 Theme 应用时序推断。

| 模式 | `SurfaceBackground` | 表面所有者 | 适用场景 |
| --- | --- | --- | --- |
| content-owned | `null`，默认 | Child / Presenter / `PopupFrame` | Direct Popup、Flyout、ToolTip、ContextMenu、菜单、选择器、Picker 等。 |
| host-owned | 显式非 `null` | Popup frame | 调用方明确要求 Popup frame 提供表面，Child 只声明内容和 Padding。 |

`SurfaceBackground` 只改变 frame fill，不增加 wrapper、Padding、border、arrow、DesiredSize、placement offset 或 shadow
thickness。Direct Popup 的 host frame 默认透明；可见弹层内容必须由 Child 自己绘制背景，只有确实需要 frame 拥有表面时，
调用方才显式提供 Brush。

AtomUI 自有的 content-owned 消费者继承 Popup 原语的 `null` 默认值，不在 AXAML 入口或共享 C# 构造路径重复赋值。
新增 Popup-bearing 控件只有在明确选择 host-owned 模式时才设置非空 Brush，并更新库存测试和控件家族回归。

关闭分为普通交互关闭和生命周期 teardown。普通关闭在实际 PlacementTarget 与打开时的 owning `TopLevel` 仍属于同一
有效会话时允许播放 `CloseMotion`；若 Popup 打开时存在 logical owner，该 owner 也必须继续有效。PlacementTarget detach、
已建立的 Popup logical owner detach、PlacementTarget 切换到其他 `TopLevel` 或目标无法转换到原 TopLevel 时，关闭不得被
动效延迟，必须立即释放 Avalonia PopupHost 和定位订阅。自身没有 logical owner、但具有有效显式 PlacementTarget 的 Direct
Popup 仍可使用普通关闭动效。

Pinned 状态不改变上述会话分类：外点、Escape、失焦、window deactivation、`Close`/`Hide` 和业务 open state 写 `false`
属于普通关闭并被拒绝；content removal、target/owner detach、effective visible/enabled 失效、跨 TopLevel、模板重建和窗口销毁
属于生命周期 teardown。无效的 pinned `IsOpen=true` 只保留请求，不发布 `Opened`；unpin 时已打开 Popup 保持打开，pending
请求则被清理且不能在锚点恢复后复活。

## 5. 视觉与主题模型

```text
Popup
  -> PopupRoot or OverlayPopupHost       transparent host
     -> PART_ContentPresenter            native only: transparent motion Deflate
     -> PopupSurface : Panel             open/close motion target
        -> VisualLayerManager
           -> ShadowsAwareContainer      frame surface + shadow
              -> Child                   direct content or specialized presenter
```

native 标准 presenter 的 Child 为 PopupSurface；仅 native 增加该层，Overlay 直接使用 PopupSurface。透明动效缓冲的计算、约束及释放见[共享动效架构](../../../../architecture/systems/motion/popup-motion.md#6-宿主与输入边界)。

native 与 overlay 两条路径共享相同的 frame surface 实现：

| 路径 | 宿主 | frame shadow | layer 语义 |
| --- | --- | --- | --- |
| native | `PopupRoot` / OS popup window | `PopupRootShadow` | 独立窗口，不参与 owning Window 内部 Z-order。 |
| overlay | `OverlayPopupHost` / `PopupOverlayLayer` | `OverlayHostShadow` | owning `TopLevel` 的 popup layer，高于 Dialog `OverlayLayer`。 |

`PopupRoot.Background` 保持 `null`，`TransparencyLevelHint` 保持 `Transparent`。不透明表面只覆盖 Child bounds，不能填满
native popup 的透明 shadow buffer。overlay host 使用同一原则，避免 host 背景改变圆角、箭头或 shadow 几何。

两条路径的默认阴影相同（`BoxShadowsSecondary`）。native 路径的阴影画在 popup 窗口自身的 shadow buffer 中；
Windows 上阴影区域不接收鼠标输入（见 [实现原理](implementation.md)“窗口型 Popup 阴影输入穿透”），行为与 overlay 一致：

| 场景 | 行为 |
| --- | --- |
| 指针在内容形状（圆角矩形 + 箭头）内 | Popup 正常接收输入。 |
| 指针在阴影上，阴影位于所属主窗口内 | 输入交给下方的主窗口或其他 Popup；`Trigger=Hover` 浮层按“移出”处理。 |
| 指针在阴影上，阴影超出主窗口、盖在其他程序上 | 输入交给下方其他程序；指针回到内容形状内后 Popup 恢复可交互。 |
| 点击阴影 | 与点击 Popup 外部完全相同：light dismiss 照常关闭；只有 `OverlayDismissEventPassThrough=True` 时下方控件同时收到这次点击。 |
| 打开/关闭动效期间 | 整窗不接收输入，动效结束后恢复按内容形状命中。 |

内容相对 anchor 的位置与阴影厚度无关：native 路径在朝向 anchor 的一侧扣除残余阴影后再留出 `MarginToAnchor`，
与 overlay 路径落在同一屏幕位置。

### 箭头布局与遮罩边界

`ArrowDecoratedBox` 的 `Bounds` 包含箭头，坐标相对父级。遮罩只覆盖主体，排除箭头与阴影。
下面三个入口均以 DIP 表示轴对齐的外接矩形，读取时不会触发布局。

| 入口 | 用途 |
| --- | --- |
| `ArrangedMaskBounds` | 绑定最近一次排列的框体局部矩形。首次排列前或清除模板后为空。布局待更新时保留上一次结果，矩形未变时不重复通知。 |
| `GetMaskBounds()` | 立即用当前视觉变换计算主体在框体内的位置。仅改变渲染变换时，返回值可能与排列快照不同。 |
| `TryGetMaskBounds(relativeTo, out bounds)` | 将整个主体直接转换到指定视觉对象的坐标系。布局未完成、部件不可用或变换不可建立时返回 `false` 和空矩形，已排好的零尺寸矩形也能查询成功。 |

```xml
<StackPanel>
    <atom:ArrowDecoratedBox x:Name="ArrowBox" ArrowPosition="Top" Content="预览" />
    <TextBlock Text="{Binding #ArrowBox.ArrangedMaskBounds}" />
</StackPanel>
```

在另一个视觉层绘制遮罩时，使用 `if (box.TryGetMaskBounds(maskLayer, out var bounds)) { UpdateMask(bounds); }`。
`ArrowAnchorOffset` 仅沿边移动箭头。框体与锚点之间的距离由宿主的 `MarginToAnchor` 决定。
PrimeNG 的 FlyoutHost 默认保留 4 DIP，隐藏箭头后也一样。ToolTip 使用独立的 0.5 DIP 默认值。
实例上的显式值优先，清除后重新采用当前样式和主题。

### 弹层动效契约

Popup 是语义中立的宿主原语，通用默认允许无动效；具体组件主题或非视觉接入选择对应规格。OpenMotion/CloseMotion 的显式 null 禁用该侧，不能被默认回退重新启用。native/overlay 使用 PopupSurface 让内容、边框、箭头和阴影共同动画。

共享方向/原点、覆盖优先级与宿主规则见[弹层组件动效架构](../../../../architecture/systems/motion/popup-motion.md)，轨迹与时长由[组件规格矩阵](../../../../architecture/systems/motion/built-in-motion.md#弹层组件选择)统一定义。

## 6. 控件家族与集成关系

Flyout、MenuFlyout、TreeViewFlyout、PopupConfirm、ToolTip、ContextMenu、ComboBox、Select、Cascader、TreeSelect、
AutoComplete、Mentions、Picker、菜单、导航弹层（SideNav / TopNav）、Tour 与 ColorPicker 家族全部继承 content-owned 默认值。委托 Flyout 的
DropdownButton、SplitButton、AvatarGroup、Transfer、TabControl 和 DataGrid 不创建第二套表面策略，也不重复写入默认值。

Dialog/Drawer 只影响 Popup 的 owning TopLevel 和 layer 归属，不改变 surface ownership。完整家族和宿主不变量见
[Modal 内容弹层叠放设计](../../feedback/modal/popup-layering-design.md)。

## 7. 兼容性不变量

- Popup placement target、host 与 Dialog/Drawer presentation 必须属于同一 owning `TopLevel`。
- Pinned 打开只能在 content、anchor、attach、effective visible/enabled 和 placement 同时有效时发生；显式 `ShowAt` 与自动恢复使用同一门禁。
- 钉住且宿主有效时，业务打开状态和 Popup 的 `IsOpen` 均在属性求值阶段拒绝普通关闭。生命周期关闭仍能立即释放宿主。
- native/overlay 切换只改变宿主和 shadow token，不改变 `SurfaceBackground` 语义。
- `SurfaceBackground=null` 时 frame renderer 继续使用透明 fill，专用 Presenter 的背景、圆角、Padding、阴影和定位保持不变。
- Popup Child 内未被内部滚动控件消费的 wheel 事件在 popup 边界终止，避免滚动外层 placement target 祖先。
- 普通 close motion、快速重开和 motion completion 必须保持单一关闭状态流；placement target detach、logical detach、
  跨 `TopLevel` 与 transform 失效属于不可延迟的 host teardown。
- `SurfaceBackground` 是可选公共 StyledProperty；默认 `null` 保持 Direct Popup 与专用 Popup 家族的透明 host frame 契约；
  需要遮挡下层内容的 Direct Popup Child 必须拥有自己的背景。

## 8. 宿主与表面专项模型

host-owned/content-owned 是 Popup 家族唯一的表面分类维度；native/overlay 是独立的宿主维度。两者可以正交组合，
不得引入“Dialog Popup”“Linux Popup”或“透明 Child 自动检测”等第三套 surface 状态。平台只能影响 native window
能力和 host 选择，不能改写 `SurfaceBackground` 的语义。

## 9. 文档导航与验证策略

关联文档：

- [Popup 桌面版实现原理](implementation.md)
- [Popup Token 设计](token.md)
- [Popup 钉住打开设计](popup-pinned-open-design.md)
- [Popup Changelog](changelog.md)
- [Modal 内容弹层叠放设计](../../feedback/modal/popup-layering-design.md)

验证分层：

- 临时验收覆盖 公开 surface API、`null` 默认值、显式 surface、透明 frame 和 shadow clipping。
- 临时验收覆盖 定位、普通关闭动效、生命周期强制 teardown、
  native/overlay host 和透明 `PopupRoot` 契约。
- 临时验收覆盖 Direct Popup、Flyout/MenuFlyout、ToolTip/ContextMenu 共享 content-owned 默认值。
- 临时验收覆盖 全部 runtime Popup 入口完成归类、不重复写入 `null` 默认值，且 Popup Theme 不覆盖该默认值。
- Dialog 控件家族矩阵与代表性控件测试：验证共享修复不改变其他控件行为和视觉所有权。

| 平台 | 实机状态 |
| --- | --- |
| Windows | 已测试 |
| macOS | 已测试 |
| Linux X11 / Wayland | 未测试 |

Headless 共享路径测试不能替代 Linux 实机证据。

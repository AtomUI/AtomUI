# Drawer 桌面版实现原理

本文档描述 Drawer 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [Drawer 桌面版架构设计](overview.md)，变化记录见 [Drawer Changelog](changelog.md)。涉及控件 Token 的实现应同时阅读 [Drawer Token 设计](token.md)。

## 1. 实现定位

本文档覆盖 Drawer 的控件实现、主题接入、状态同步和 Gallery 可见维护边界。具体属性注册、默认值、绘制细节和 AXAML selector 仍应直接阅读源码；本文只记录维护者必须理解的稳定结构和不变量。

## 2. 源码文件结构

| 入口 | 责任 |
| --- | --- |
| `Drawer.cs` | 公开契约、宿主解析、尺寸计算、父子关系、开关事件和跨根通知。 |
| `DrawerContainer.cs` | 跨层绑定、主题桥、挂层、遮罩、嵌套推移与动效完成判定。 |
| `DrawerContainer.Drag.cs` | 手柄订阅、指针捕获、跟手和回弹、关闭后的焦点恢复。 |
| `DrawerInfoContainer.cs` | 标题、额外内容、正文和页脚，提供关闭按钮与手柄入口。 |
| `Drawer.SemanticParts.cs` | 声明跨视觉根的语义部件与选择路径。 |
| `DrawerToken.cs`、`Themes/` | 定义外观变量，通过三份 ControlTheme 将资源和状态映射到部件。 |

## 3. 状态归属

`Drawer.IsOpen` 表示使用方的开关请求。运行时容器只记录当前是否正在入场或退场。首次打开时才创建容器，关闭后保留容器以供复用。容器挂层前已需要读取声明处的内容、模板和尺寸，跨层绑定随容器建立，在最终释放时统一解除。

容器与 Drawer 之间的逻辑父子关系使面板内部的抽屉能正常继承 `DataContext`。打开时不写入本地数据上下文。子级关闭、移出或更换父级时，原父级按登记关系移除子级，即使此时已无法从逻辑树向上查找。

## 4. 嵌套推移

每个容器按打开顺序登记直接子抽屉。后代不会覆盖祖父级记录的直接子级。关闭父级先按逆序关闭直接子级，各子级递归处理自己的后代。使用 `SetCurrentValue` 保留绑定。关闭过程中子级会同步注销，因此遍历使用当前列表的快照。

`PART_Surface` 是面板尺寸的唯一约束点。排版结束后，左右抽屉以实际宽度、上下抽屉以实际高度乘以推移比例，向远离停靠边的方向移动。尺寸、停靠方向、比例或当前子级变化都会重新计算。相同位移复用现有变换。方向绑定可能先后生效，只有本轮调度结束仍不匹配时才撤销推移。推移通过模板绑定作用于 `PART_InfoContainer`，与外层手势及动效相互独立。

## 5. 生命周期与模板接入

| 时机 | 获取或释放 |
| --- | --- |
| 挂载 | 绑定父级或顶层宿主，建立动效与 Token 监听。首次注入局部呈现层可能同步重挂内容，解析返回后复核挂载版本、宿主和开关意图。 |
| 等待宿主 | 尚未挂载的目标没有可用层时，监听目标挂载。目标改变、关闭、卸载或完成等待时解除监听。 |
| 打开或迁移 | 按声明处的主题上下文建立或替换资源桥。更新窗口几何和装饰租约。百分比尺寸只在打开期间跟踪目标大小。 |
| 重套模板 | 在移除手柄前结束手势，避免指针捕获转交给仍在树中的祖先。解除旧按钮和模板事件，再接入新部件。 |
| 关闭 | 退场结束后从实际父层移出，解除资源桥、逻辑父级、窗口几何订阅及装饰租约。 |
| 卸载 | 立即退订声明处的监听。若同一轮重新挂载，按新的开关意图复用或关闭容器。真正离树时解除所有者绑定并释放旧内容。 |

### 语义部件基础设施

- 全部非 root 语义部件位于运行时创建的 `DrawerContainer` 内，统一 `CrossVisualRoot + RuntimeCreated`，marker 静态声明在 `DrawerContainerTheme.axaml`（`PART_Mask`）与 `DrawerInfoContainerTheme.axaml`（`Frame`、`InfoHeader`、`HeaderText`、`ExtraContentPresenter`、`InfoContainer`、`InfoFooter`、`PART_CloseButton`、`PART_DragHandle` 内的提示条）。
- 容器可达性不变量：`AttachHost` 在 `layer.Children.Add` 之前调用 `((ISetLogicalParent)this).SetParent(drawer)`（Panel 不会覆盖已显式设置的逻辑父），`DetachFromLayer` 置空；owner 嵌套生成 Semantic Style 的命中依赖此不变量。
- `BindToDrawer` 显式中继 `ThemeVariantScope.ActualThemeVariant`（ImagePreviewer 先例），保证容器跟随 owner 主题变体。
- `Drawer : ISemanticPartCrossRootProvider`：容器挂层（`Open` 末尾）、`NotifyClosed`、`ReleaseDrawerContainer` 三处触发 `CrossRootsChanged`；`GetCrossRoots()` 仅在容器有视觉父时返回 `[container]`。

## 6. 交互与事件处理

仅在允许用户关闭时记录遮罩上的左键按下。松开事件在隧道路由阶段结束此次按下，确保面板内部处理松手后也不会遗留旧指针。捕获期间事件来源可能仍是遮罩，关闭前还要复核实际落点。关闭按钮、遮罩和手柄统一通过 `RequestUserClose` 检查钉住与禁用状态。

`Opened` 在入场完成后触发。`Closed` 在面板离开呈现层、处理焦点恢复后触发，随后发出 `CrossRootsChanged`。

- TopLevel Drawer（`OpenOn is TopLevel`，含 Window Drawer）使用该 TopLevel 宿主的 `TopLevelPresentationLayer`（T7），不读取 OS 类型或用 CSD 标志复制平台路由；`OpenOn` 为 null 或指向局部元素的 Drawer 使用解析出的作用域宿主内的 `ContentPresentationLayer`（T5）。两个呈现层都继承 `ScopeAwareAdornerLayer`，Drawer 的 public / protected API 不变，层归属见 [视觉层规范](../../../../architecture/systems/rendering/visual-layers.md)。
- 嵌套 Drawer 的 layer owner 是父 Drawer container 已进入的呈现层（T5 或 T7）；resolver 在排除不匹配的滚动宿主后复用当前包含层，打开和关闭必须在同一 layer 上成对完成。`OpenOn` 指向父 Drawer 之外时也始终复用父 Drawer 所在的层。

## 7. 内部算法与关键流程

- Window host 与 visible frame：Drawer container 使用 owning TopLevel 宿主的 `TopLevelPresentationLayer`（位于全屏标题栏之上）；root 与百分比尺寸统一使用排除 `FrameShadowThickness`、保留标题栏的 visible frame。
- Window Drawer 打开时获取 chrome suppression lease，关闭、释放或 host 变更时对称释放；多个 Dialog/Drawer 由 Window 引用计数防止提前恢复 drawn chrome。
- Drawer 内容 popup 沿 visual placement target 使用同一 TopLevel 的 Avalonia `LightDismissOverlayLayer` 与 `PopupOverlayLayer`。light-dismiss 是 TopLevel 角色：Avalonia 按最近的 `VisualLayerManager` 会解析到 Drawer 的表面宿主（dismiss 层只铺满 Drawer 表面，作用域 Drawer 外的按下不会关闭弹层），因此 AtomUI `Popup` 的 `PopupLightDismissRegistration` 在打开时把租约改挂到 `LayerLadder.FindTopLevelLayerManager` 解析出的宿主的 dismiss 层，表面宿主上的 dismiss 层保持无注册、不可见。关闭时直接从 container 实际所在的呈现层（视觉父）移除 container，不创建第二套 popup owner。`DrawerContainer` 自带一个表面宿主（`LayerLadder.IsSurfaceHost` 的嵌套 `VisualLayerManager`，只启用 `AdornerLayer`），容器内控件的焦点描边和 Badge 画在 Drawer 表面之上；overlay popup 仍解析到外层窗口。
- 打开期间 `OpenOn` 变化时，`Drawer` 从新 target 重新解析目标呈现层（T5 与 T7 之间按 `OpenOn` 是否为 TopLevel 切换），`DrawerContainer` 在一次状态迁移中更新 adorned element、visible-frame 订阅和 chrome suppression lease，并把自身从旧 layer 移到新 layer。关闭必须优先从 container 的实际 visual parent 移除，不能再根据已变化的 `OpenOn` 猜测旧 host。
- 嵌套 Drawer 继承父 container 的 effective target；父 Drawer 的 `OpenOn` 迁移时，所有已打开子 Drawer 必须迁移到同一 scope，并释放旧 Window 的全部 suppression lease。

实现文档不逐行解释私有方法。若某个私有算法成为稳定维护入口，应在本节补充算法不变量，而不是把代码复述为说明书。

### 动效目标与完成

`PART_Surface` 是静态 Border，只包裹实际面板，并按 Placement 使用有效 DialogSize 约束主轴。
面板 ±100% 位移以该表面的实际尺寸为基准，不使用全窗口或遮罩尺寸。其子节点的 push 变换保持独立。
`PART_Mask` 使用另一个 Motion 目标，保留原有遮罩范围、命中和 Token 背景。

打开/关闭 Motion 期间（无论是否显示遮罩），`DrawerContainer` 向所在 `Window` 申请内容缓存租约
（`AcquireContentCache(this)`），面板滑动与遮罩渐变每帧合成缓存的窗口内容而不重绘其下页面。
容器位于被缓存内容之内（例如图层被注入到页面内的 `ScrollContentPresenter` / `ContentControl`）或缓存条件不满足时，
租约为 null，保持直接绘制。条件与验证见
[覆盖层内容缓存](../../../../architecture/systems/control-infrastructure/overlay-content-cache.md)。

默认面板使用共享的 `EdgeSlideMotion`。位移为沿停靠轴一个完整面板的尺寸，外侧透明度为 0.7，入场终值取目标的基础透明度。默认遮罩在透明与不透明之间淡入淡出。两者使用 CSS ease 和有效 Slow 时长。设计语言和实例可指定自己的动效。
两个播放请求在同一布局准备之后启动，统一等待真实播放结果；不通过 Task.Delay 猜测过渡结束。
首次显示的透明度准备使用作用域覆盖，反向时保留实际矩阵和透明度，由 Core 连续替代。
物理移除和 Opened/Closed 通知前核对本次版本、实际表面、业务 owner、挂载状态及最新 IsOpen。

### 底部拖动关闭

`DrawerContainer` 持有手势和当前平移，`DrawerInfoContainer` 在模板中提供独立手柄行。手柄事件在同一已打开的底部 Drawer 实例内处理。`Drawer` 接受用户关闭请求，并保留 `IsOpen` 的绑定。

- 在所属 `TopLevel` 的 DIP 坐标中测量。鼠标移动 4 DIP、触控移动 8 DIP 后判定方向，只有向下位移大于横向位移才显式捕获。首个有效指针独占本手势。
- 把面板的实际安排高度记为 `H`，向下平移为 `d = clamp(当前 Y − 起点 Y, 0, H)`。松手重新读取坐标。使用 `T = min(H, clamp(0.30 × H, 48, 112))` 判定，`d >= T` 且允许用户关闭时提交。
- 手指跟随直接更新平移，回弹用同一平移值驱动至 0。退场把最后位移交给面板 Motion 的显式起点，在同一 UI 回合撤销跟手变换并播放至原底部退场终点。该路径读取现有关闭时长和缓动，`CloseMotion=null` 时直接到面板退场终点。静止位置的关闭播放常规 `CloseMotion`。遮罩保持原命中和退场路径。
- 结束会话先清除活动指针状态再释放自身捕获。捕获丢失和窗口失活时回弹。宿主、有效方向、尺寸或模板变化时使旧会话失效，卸载时释放手柄和窗口订阅并复位。程序关闭接管当时的位移。
- 关闭前确定焦点恢复资格，容器移出图层后恢复仍在同一窗口且可聚焦的原目标，再发出 `Closed`。应用已经移走的焦点继续归应用。减少动效只影响松手后的退场或复位。

## 8. 资源、性能与 AOT 边界

资源和 AOT 约束：

- 不通过运行时反射扫描 public API、Token 或 Gallery 示例数据。
- 不把可静态声明的模板结构迁移到 C# 动态创建。
- 异步加载、上传、弹层和窗口生命周期必须能取消或释放。
- 缓存对象必须与控件、窗口、弹层或数据 owner 生命周期一致。
- Source generator 生成文件不手工编辑；需要修改时改输入源或 generator。

性能边界：

- 控件应优先复用 Avalonia 原生虚拟化、模板绑定和资源系统。
- 避免为每次状态变化创建不必要的视觉对象、订阅或动画对象。
- 大集合控件必须保证 container recycle 后不会泄漏旧 item 状态。

## 9. 维护不变量

维护 Drawer 时不得破坏：

- Public API、默认值、事件顺序和 Gallery 可观察行为。
- Template part 名称、ControlTheme key、伪类和资源 key。
- 旧 template part、事件订阅、Popup/Flyout/Window host 和 collection view 的释放路径。
- Light/Dark、Browser/Desktop 和不同 SizeType 下的主题一致性。
- Windows、Linux、macOS 以及 CSD/non-CSD 设计上使用同一 visible-frame 语义；平台差异只存在于 Window 如何发布 frame、titlebar 与 shadow metrics，不能把共享设计规则误写成尚未执行平台的测试证据。
- Drawer 内容、popup placement target 与 owning Window 必须保持在同一 `TopLevel`；不得通过 drawn decorations host、局部 ZIndex、延迟打开或强制 native popup 掩盖跨父层遮挡。
- 控件文档、源码 public surface、Token 类型或生成数据与源码契约的一致性。

## 10. 测试与验证

推荐验证：

- 纯文档改动运行 `git diff --check` 并检查相对链接。
- 控件 API 或行为变更按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)完成临时验收。
- Popup-bearing 内容集成变更复用 [Modal 内容弹层叠放设计](../modal/popup-layering-design.md) 的入口库存、原语和控件家族矩阵；Drawer 只额外验证自身呈现层与 chrome lease 生命周期。
- Drawer lifecycle 回归必须覆盖：Window target 到局部 target、Window 到另一 Window，以及父子 Drawer 同时打开时的 `OpenOn` 动态迁移；每条路径都断言旧 layer/lease 已释放且新 layer/lease 已建立。
- 共享 owning TopLevel popup 路径由 Modal Popup 原语、控件家族、DataGrid 与入口库存测试覆盖；Drawer 的容器生命周期由自动化回归直接覆盖，真实窗口证据按平台独立记录。
- DataGrid 数据内核变更运行 `tests/AtomUI.Desktop.Controls.DataGrid.Tests`。受影响的 DataGrid 控件行为按场景临时验收。
- Gallery 示例或源码片段变更临时验收对应页面。
- AOT、生成器或动态数据路径变更按 Gallery NativeAOT 发布流程验证。

本专项当前实机证据为 Windows 已测试、macOS 已测试；Linux X11/Wayland 未测试。未执行平台不得根据共享代码路径
或 Headless 结果推断为已通过。

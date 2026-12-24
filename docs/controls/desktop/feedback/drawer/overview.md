# Drawer 桌面版架构设计

本文档定义 `Drawer` 桌面版的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [Drawer 桌面版实现原理](implementation.md)，Drawer Token 的专项设计见 [Drawer Token 设计](token.md)，设计和契约变化记录见 [Drawer Changelog](changelog.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/Feedback/Drawer` |
| 控件状态 | Stable |

Drawer 是 AtomUI 桌面控件体系中的抽屉控件，用于从窗口边缘滑入承载附加内容或操作面板。

Drawer 不负责模态对话框、普通 Popup 或 SplitView 布局容器。这些职责应由业务层、组合控件或更专用的 AtomUI 控件承担。

主要源码入口：

- `src/AtomUI.Desktop.Controls/Drawer`

## 2. 设计语言

三套桌面设计语言共用开关、嵌套、拖动和布局规则。打开期间切换语言、样式、明暗或密度，面板跟随声明它的作用域更新。

| 设计语言 | 样式 | 抽屉外观 |
| --- | --- | --- |
| Ant Design | Default | 根据停靠方向绘制阴影，默认无边框。 |
| PrimeNG | Aura、Lara、Nora | 采用各预设的对话框间距、投影和单边框。Lara 的标题更大，Nora 的标题使用粗体。 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 采用对应样式的阴影和遮罩。Vega 在朝向底层内容的一侧绘制轮廓线。 |

具体取值入口见 [Drawer Token](token.md)。

## 3. API 与契约模型

Drawer 的公共契约由 public/protected 类型成员、Avalonia 属性、事件、命令、template part、伪类、ControlTheme key 和资源 key 共同组成。维护时应先确认这些契约是否已经被源码、Gallery 示例或文档暴露。

核心 public surface 按语义分组维护：

| 契约组 | 代表成员 | 维护含义 |
| --- | --- | --- |
| 内容与数据 | `Content`、`ContentTemplate`、`ExtraTemplate`、`FooterTemplate`、`Title` | 定义控件展示内容、输入数据、模板或业务对象入口。 |
| 交互与状态 | `IsMaskDismissEnabled`、`IsDragToCloseEnabled`、`IsMotionEnabled`、`IsOpen`、`IsPinnedOpen`、`IsCloseButtonVisible`、`IsMaskVisible` | `IsDragToCloseEnabled` 默认关闭，仅底部 Drawer 生效。`IsPinnedOpen` 拦截用户关闭，外部 `IsOpen` 赋值仍可关闭。 |
| 视觉与布局 | `DialogSize`、`Placement`、`PushDistance`、`SizeType` | 影响尺寸、位置、颜色、形状、密度和模板视觉变量。 |
| 其他稳定入口 | `Extra`、`Footer`、`OpenOn` | 保留为 public surface，变更前需确认 Gallery 和用户 XAML 依赖。 |

`Opened` 在入场完成时发出。`Closed` 在退场结束且面板离开呈现层时发出，其后发出 `CrossRootsChanged`。

主要公开类型与枚举：

- 类型：`Drawer`。
- 枚举：`DrawerPlacement`。

模板部件与公开的[语义样式](semantic-part.md)各有用途。下表列出承载布局、动效和输入的主要部件。

| 模板部件 | 类型 | 职责 |
| --- | --- | --- |
| `PART_Surface` | `Border` | 承载整块面板的尺寸与出入场变换。 |
| `PART_Mask` | `Border` | 显示遮罩，接收遮罩点击。 |
| `PART_InfoContainer` | `DrawerInfoContainer` | 显示内容，承载嵌套推移。 |
| `PART_CloseButton` | `IconButton` | 发起用户关闭请求。 |
| `PART_DragHandle` | `Border` | 接收底部手柄拖动。提示条由 `DrawerDragHandleStyle` 定制。 |

## 4. 行为与状态模型

`IsOpen` 默认双向绑定。打开前可先设置内容、方向、尺寸和宿主。控件挂载且宿主可用后才显示面板。移动同一实例或更换 `OpenOn` 时保留已有面板，开关事件只在对应操作完成后发出。

| 操作 | 结果 |
| --- | --- |
| 从遮罩按下并在遮罩松开 | 仅活动层接收自身遮罩的关闭手势。同一主指针用左键按下和松开，两个落点均须命中该遮罩。 |
| 隐藏遮罩 | 面板之外的区域可继续操作底层内容。 |
| 钉住或禁用抽屉 | 遮罩、关闭按钮和手柄无法提交关闭。应用仍可将 `IsOpen` 设为 `false`。 |
| 关闭过程中再次打开 | 以最近的请求为准。被打断的退场不会移除重开的面板或发出迟到的 `Closed`。 |

### 嵌套抽屉

`IsMaskVisible`、`IsMaskDismissEnabled` 和 `IsCloseButtonVisible` 默认均为 `true`。
隐藏遮罩后，面板外的输入交给实际命中的下层内容。关闭遮罩响应时，遮罩仍拦截输入。
需要透明且拦截输入的遮罩时，通过 `DrawerMaskStyle` 将 `Background` 设为 `Transparent`。
无罩子抽屉处于活动状态时，祖先遮罩阻挡背景输入，点击它会保留所有抽屉。
用户关闭请求不能越过钉住的子抽屉。应用可以主动将父级 `IsOpen` 设为 `false` 关闭整个分支。

子抽屉通过逻辑树继承数据，可以设置独立的 `DataContext` 或绑定。未覆盖时，子抽屉跟随父级的动效设置。
`OpenOn` 的非空值指定宿主。未设置、显式 `null` 或绑定返回 `null` 时，嵌套抽屉跟随父级宿主，根抽屉使用所在 TopLevel。
清除局部值后，样式中的有效宿主配置重新生效。面板等待尚未挂载的目标时保留打开请求，旧宿主立即停止拦截输入。

每层以最后打开且正在显示的直接子抽屉决定推移。同向时，父级的 `PushDistance` 决定移动量。默认 `40%`，
也可用固定 DIP，例如 `PushDistance="64"`。百分比按父面板实际宽度或高度计算，合法范围为 0% 至 100%。
固定值需要有限且非负，零关闭推移。左、右、上、下停靠分别向右、左、下、上移动。
关闭活动子抽屉会恢复前一个子抽屉的推移。关闭父级时，各层子抽屉随之关闭并保留 `IsOpen` 绑定。

### 底部手柄关闭

`IsDragToCloseEnabled` 是可绑定、可由 Style 设置的布尔属性。启用的底部 Drawer 在固定打开高度内提供一条独立手柄区域。向下拖动手柄时面板平移，内容和原有滚动位置保持。轻点、向上或横向手势不提交关闭。短拖、拖回阈值内、指针取消和钉住状态均回到开放位置。

松手时位移达到距离阈值，Drawer 通过现有 TwoWay `IsOpen` 关闭路径处理请求。外部关闭、关闭按钮和遮罩策略各自保持适用条件。成功关闭后，符合焦点恢复条件的触发控件重新取得焦点。保存与取消草稿由应用处理。关闭按钮仍可直接点击或按键激活，手柄不参与 Tab 停靠。多停靠点和滚动接管由 Sheet 承担。 [实现原理](implementation.md#底部拖动关闭) · [手柄样式](semantic-part.md#draghandle)

## 5. 视觉与主题模型

Drawer 的视觉模型由控件模板、ControlTheme、SharedToken 和必要的控件 Token 共同构成。

| 主题文件 | 职责 |
| --- | --- |
| `DrawerTheme.axaml` | 提供出入场动效与正文内边距。 |
| `DrawerContainerTheme.axaml` | 约束面板的主轴尺寸，布置遮罩和面板，分别绑定拖动与嵌套推移。 |
| `DrawerInfoContainerTheme.axaml` | 布置手柄、标题、额外内容、正文和页脚，绘制方向阴影与边框。 |

Drawer 使用 `DrawerToken` 作为控件 Token scope。Token 只表达组件视觉语义，不承载 open/close、motion、visual option 运行时状态。

主题维护规则：

- 不删除或重命名已经稳定的 ControlTheme key、template part、伪类和资源 key。
- 不把可由 AXAML 表达的模板状态迁移为 C# 动态创建视觉。
- 不把 hover、pressed、selected、expanded、loading、filter、popup open 等运行时状态写入 Token。
- Browser 或平台特化主题必须保持同一 API 的语义一致。

## 6. 控件家族或集成关系

`Drawer` 管理公开状态，`DrawerContainer` 管理呈现层与动效，`DrawerInfoContainer` 承载面板内容。三者的协作见[实现原理](implementation.md)。

Drawer 与 Overlay Dialog 共用窗口可见区域、外轮廓裁剪和自绘窗口装饰的抑制机制。两者各自管理面板、动效与关闭流程。Gallery 的源码抽屉直接使用 `Drawer`，关闭后由宿主释放源码内容。

## 7. 兼容性不变量

维护 Drawer 时必须保持以下不变量：

- 不擅自新增、删除、重命名或改变 public/protected API、Avalonia 属性、事件和默认值。
- 不破坏 template part、伪类、ControlTheme key、Token 名称和资源 key。
- 不改变 Gallery 已展示的 XAML 用法、默认外观、交互顺序和状态优先级。
- Template part 重新应用、集合替换、弹层关闭、窗口失活和控件 detach 时必须释放旧订阅和资源宿主。
- 不通过隐藏延迟、强制刷新或吞异常掩盖状态同步问题。
- 不引入运行时反射扫描作为 API、Token 或数据路径发现机制。
- 不按 `OsType` 或 `IsCsdEnabled` 为 Drawer 建立平行窗口几何；Window 发布的 frame 与 titlebar metrics 是唯一几何信号。
- 文档只描述当前稳定设计；历史变化记录在 `changelog.md`。

## 8. 专项模型

### 8.1 弹层与宿主模型

Drawer 涉及弹层、窗口或 overlay 宿主时，打开状态、取消事件、定位和宿主释放必须保持一致。重复打开、关闭、窗口失活和 template reapply 都必须释放旧宿主引用。

TopLevel Drawer 的宿主和几何遵循以下规则：

1. Drawer container 使用 placement target 对应的呈现层：`OpenOn is TopLevel` 时为 `TopLevelPresentationLayer`，否则为作用域宿主的 `ContentPresentationLayer`；Window Drawer 保持在 owning Window `TopLevel` 的视觉树中，位于全屏标题栏之上。
2. Window Drawer 活跃时获取 drawn chrome suppression lease，使 mask 覆盖 managed/drawn titlebar 区域；最后一个 Dialog/Drawer lease 释放后恢复 chrome。
3. 无论 CSD 状态，Drawer root 和百分比 `DialogSize` 都使用 Window visible frame；visible frame 由完整 layer 只排除 `FrameShadowThickness` 得到，标题栏仍属于可用范围。
4. Window CornerRadius 只用于 Drawer root clip；窗口最终外轮廓继续由 `WindowVisualLayerClip` 统一裁剪。
5. 嵌套 Drawer 默认复用父级的有效宿主和作用域。显式传入其他目标时以该目标为准。
6. 任意 popup-bearing 内容沿 placement target 解析同一 TopLevel 的 Avalonia popup/light-dismiss 层；关闭时直接从 container 实际所在的呈现层（视觉父）移除 container，并对称释放 host geometry 与 chrome lease。直接 Popup、Flyout、ToolTip、ContextMenu 及控件家族清单统一维护在 [Modal 内容弹层叠放设计](../modal/popup-layering-design.md)，Drawer 不复制第二份清单。
7. 打开时修改 `OpenOn` 会迁移承载层、尺寸订阅和窗口装饰租约。迁移保留面板与内容，不重放开合事件。

### 8.2 动效模型

Drawer 的动效只表达状态变化反馈，不应改变 public API 语义。初始加载、禁用态和卸载路径应能抑制或取消动效，避免保留旧控件实例。

### 8.3 视觉选项模型

Drawer 的视觉选项通过 public API 归一为 theme variables、伪类或模板绑定。Token 保存组件语义值，不能保存实例运行时状态或业务色值。

## 9. 文档导航与验证策略

关联文档：

- [Drawer 桌面版实现原理](implementation.md)
- [Drawer Semantic Part 契约](semantic-part.md)
- [Drawer Token 设计](token.md)
- [Drawer Changelog](changelog.md)

验证策略：

| 改动类型 | 验证要求 |
| --- | --- |
| 文档改动 | 运行 `git diff --check`，检查相对链接存在。 |
| Public API | 覆盖属性默认值、事件触发、命令和继承语义。 |
| 状态模型 | 覆盖 open/close、motion、visual option、disabled、hover、pressed、focus 以及控件特有状态。 |
| AXAML/Theme | 检查 template part、伪类、资源 key、Light/Dark 主题和 Browser 主题。 |
| Window/Popup 集成 | 运行 Drawer/Window 回归，并复用 Modal Popup 原语、控件家族、DataGrid 与入口库存测试验证共享 owning TopLevel popup 不变量。 |
| Token | 检查 TokenKey、AXAML token resource、Token 类型、生成数据和文档同步。 |
| Gallery | 走查对应 ShowCase 示例和源码片段入口。 |

当前本专项平台证据：Windows 已测试，macOS 已测试；Linux X11/Wayland 未测试。该状态只说明最终 owning
TopLevel/chrome suppression/popup 分层方案的实机证据，不代表 Drawer 的其他平台能力已被本次验收覆盖。

## 边缘调整大小

开启 `IsResizable` 后，从抽屉朝向内容区的边缘拖动。聚焦该边缘后按对应方向键每次移动 8 DIP。底部抽屉的上边缘调高，独立短横条仍用于拖动关闭。`MinDialogSize` 和 `MaxDialogSize` 以 DIP 指定，默认分别为 0 和正无穷，宿主可用大小优先。开关默认关闭。

百分比 `DialogSize` 随宿主重算，手动改动后保存为绝对尺寸。完成有效拖动或键盘调整触发一次 `ResizeCompleted`，可从 `DialogSize` 读取结果。失去捕获或松开时已回到原始尺寸，均恢复拖动前的值，百分比保持不变。

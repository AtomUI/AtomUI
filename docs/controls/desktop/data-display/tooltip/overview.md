# Tooltip 桌面版架构设计

本文档定义 `Tooltip` 桌面版的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [Tooltip 桌面版实现原理](implementation.md)，语义结构契约见 [Tooltip Semantic Part 契约](semantic-part.md)，Tooltip Token 的专项设计见 [Tooltip Token 设计](token.md)，设计和契约变化记录见 [Tooltip Changelog](changelog.md)。

内部预览可使用[弹层钉住契约](../../other/popup/popup-pinned-open-design.md)。钉住时拦截普通关闭请求，卸载和宿主失效仍释放弹层。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataDisplay/Tooltip` |
| 控件状态 | Stable |

Tooltip 是 AtomUI 桌面控件体系中的工具提示控件，用于在目标元素附近展示短文本或轻量说明。

Tooltip 不负责复杂弹层、菜单或模态对话框。这些职责应由业务层、组合控件或更专用的 AtomUI 控件承担。

控件源码位于 `src/AtomUI.Desktop.Controls/Tooltip`。

## 2. 设计语言

提示靠近触发控件，箭头标示锚点。正文在主题最大宽度内换行，背景、文字对比度、阴影和箭头几何由当前设计语言决定。
悬停和手动打开共用同一套呈现，提示出现时保留原有输入焦点。

## 3. API 与契约模型

把 `ToolTip.Tip` 设在宿主 `Control` 上即可启用悬停提示。普通内容由框架包装，显式 `ToolTip` 实例可自行设置内容模板、背景和动效。

| 契约组 | 代表成员 | 维护含义 |
| --- | --- | --- |
| 内容与数据 | `Content` | 接收文本、控件或由内容模板展示的数据。 |
| 交互与状态 | `IsMotionEnabled` | 控制入场和离场动画，独立于悬停延迟。 |
| 宿主内容与呈现 | `Tip`、`TipHostWidth`、`PresetColor`、`Color`、`IsArrowVisible` | 以附加属性配置在任意目标 `Control` 上，目标控件是这些值的 owner。 |
| 宿主文本布局 | `TextWrapping`、`TextTrimming` | 附加属性；控制 Tip 文本在最大宽度约束内的换行与截断行为，默认 `Wrap` / `None`。 |
| 宿主定位与时机 | `Placement`、`HorizontalOffset`、`VerticalOffset`、`MarginToAnchor`、`IsPointAtCenter`、`ShowDelay`、`BetweenShowDelay` | 附加属性；控制弹层相对宿主的定位与悬停出现时机。 |
| 打开状态与服务开关 | `IsOpen`、`IsCustomShowAndHide`、`IsServiceEnabled`、`IsShownWhenDisabled`、`IsUseOverlayHost` | `IsOpen` 是声明式期望打开状态（见第 4.1 节），赋值时序不影响最终物理状态。 |

两个公开事件都使用直接路由，挂接在目标控件上。

| 事件 | 语义 |
| --- | --- |
| `ToolTipOpening` | 打开前引发，可取消；否决时把 `IsOpen` 回写为 `false`。 |
| `ToolTipClosing` | 宿主请求关闭、移除或替换提示实例、卸载宿主时，在开始关闭已打开的提示前通知一次，不可取消。 |

通过 `AddToolTipOpeningHandler` 和 `AddToolTipClosingHandler` 在宿主上订阅，使用对应的 `Remove` 方法解除。
首次打开和仅更新普通内容时不会触发关闭事件。

内置模板提供以下稳定部件。

| Template Part | 类型 | 职责 |
| --- | --- | --- |
| `PART_ArrowDecorator` | `ArrowDecoratedBox` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_ContentPresenter` | `ContentPresenter` | 展示用户内容、文本、图标或模板化数据。 |

`ToolTipPseudoClass.Open` 对应 `:open`，从弹层打开到实际关闭期间有效。

### 打开与关闭动效配置

`OpenMotion` 和 `CloseMotion` 设在提示实例上。普通内容和溢出提示都使用主题提供的动效。

两者类型均为 `AbstractMotion?`，不沿逻辑树继承。设置 `null` 禁用对应方向的动效，`ClearValue` 恢复样式或主题默认值。

配置归属、继承边界与内存门禁见[共享弹层契约](../../../../architecture/systems/motion/popup-motion.md)；设计与源码/Gallery 的符合程度由[验证状态](../../../../architecture/systems/motion/verification.md#弹层组件动效接入状态)单独维护。

## 4. 行为与状态模型

悬停服务沿命中位置的视觉祖先查找最近的有效提示宿主。指针移入提示本身时保持打开，移到无提示区域、按下鼠标键或离开窗口时结束显示。
`ToolTip.ShowDelay` 默认 400 毫秒，`OverflowTip.ShowDelay` 默认 1200 毫秒，零表示立即显示。
`ToolTip.BetweenShowDelay` 默认 100 毫秒。直接从已打开的提示切换宿主，或在上次关闭后进入此时间窗口内的新宿主时跳过等待。
将新宿主的 `BetweenShowDelay` 设为零后，两种情况均按该宿主的 `ShowDelay` 等待。三个延时均只接受非负整数毫秒。

- `IsShownWhenDisabled` 默认关闭，启用后允许禁用控件显示提示。它与 `IsServiceEnabled` 均可从容器继承。
- `IsServiceEnabled=False` 停止悬停跟踪和待显示计时。切换为 `IsCustomShowAndHide=True` 时控制权交还调用方，当前开关值保留。
- `IsUseOverlayHost` 在打开时选择同窗覆盖层。普通弹层使用独立输入根时，跨根移动仍可保持提示。

### 4.1 打开状态调和模型

`IsOpen` 保存宿主的打开请求。只有请求为真、`Tip` 有内容且宿主已挂载时才显示，三者可以按任意顺序就绪。

- 显示前引发 `ToolTipOpening`，取消时回写 `IsOpen=False`。
- 关闭已显示的提示时，先触发 `ToolTipClosing`，再进入离场动画。
- 清空内容或卸载宿主会关闭弹层并保留请求。内容恢复或重新挂载时自动重开。
- 弹层在外部关闭时回写 `IsOpen=False`。

`ToolTipService` 通过 `SetCurrentValue` 更新宿主的 `IsOpen`，保留绑定。打开事件处理器可撤回请求、清空内容或替换提示，事件返回后按最新值处理。
普通内容变更复用当前实例。换用显式实例或从实例改为普通内容时，旧实例先退出，原有内容和绑定保持不变。
同一实例同时只能在一个宿主上显示，转移到另一宿主时结束先前的打开请求。

## 5. 视觉与主题模型

`ToolTipTheme.axaml` 用 `ToolTipToken` 提供气泡的最小高度、最大宽度、内边距、圆角、文字、颜色和阴影。
`TipHostWidth` 的默认值为 `NaN`，表示按内容选择宽度。定位默认为 `Top`，箭头默认可见，切换为 `Center` 或 `Pointer` 时隐藏。
位置翻转后，箭头跟随实际边缘。自定义背景和文本模板遵循控件本地值与样式的优先级。

## 6. 控件家族或集成关系

- Slider 通过 `TipHostWidth` 稳定拖动过程中的文字宽度，拖动期间可接管提示开关。
- SideNav 折叠项可以直接提供 `ToolTip` 实例，配置优先级见第 8.2 节。
- `OverflowTip.IsEnabled` 让文本控件仅在文字超宽时显示完整内容。默认延迟为 1200 毫秒，位置为 `TopEdgeAlignedLeft`。
  应用的提示优先，清除后重新判断溢出。控件本地设置的延迟、定位和偏移优先于溢出提示的默认值。禁用或不再溢出时撤销临时设置。
  密码框不会自动取密码正文作为提示。

## 7. 兼容性不变量

维护 Tooltip 时必须保持以下不变量：

- 不擅自新增、删除、重命名或改变 public/protected API、Avalonia 属性、事件和默认值。
- 不破坏 template part、伪类、ControlTheme key、Token 名称和资源 key。
- 不破坏 Semantic Part 契约：`root`/`container`/`arrow` 的 selector class、route、`ContractType` 与 cardinality 以 [Tooltip Semantic Part 契约](semantic-part.md) 为准。
- 不改变 Gallery 已展示的 XAML 用法、默认外观、交互顺序和状态优先级。
- Template part 重新应用、集合替换、弹层关闭、窗口失活和控件 detach 时必须释放旧订阅和资源宿主。
- 不通过隐藏延迟、强制刷新或吞异常掩盖状态同步问题。
- `IsOpen` 的声明式语义保持稳定：赋值时序无关、`ToolTipOpening` 否决回写、弹层外部关闭回写、宿主 detach/reattach 自动重开。
- Tip 文本的默认布局语义保持稳定：内容受 `ToolTipMaxWidth` 约束，超出时在约束内换行（`TextWrapping.Wrap`）而不是被裁剪或截断。
- 不引入运行时反射扫描作为 API、Token 或数据路径发现机制。
- 文档只描述当前稳定设计；历史变化记录在 `changelog.md`。

## 8. 专项模型

### 8.1 动效模型

ToolTip、OverflowTip 和菜单折叠提示遵循 Tooltip：ZoomBig、MotionDurationFast；原点使用实际 alignment 与箭头 Token 偏移。Fast 是时长规格，不是另一种缩放轨迹；显示与隐藏触发延迟不作为动画时长。

共享方向/原点、覆盖优先级与宿主规则见[弹层组件动效架构](../../../../architecture/systems/motion/popup-motion.md)，轨迹与时长由[组件规格矩阵](../../../../architecture/systems/motion/built-in-motion.md#弹层组件选择)统一定义。

### 8.2 Tip 实例定制模型

`Tip` 附加属性接受任意内容；当内容本身是 `ToolTip` 实例时，调和流程直接使用该实例作为弹层内容控件，实例成为完整定制面：

- 实例自身显式设置（`IsSet`）的呈现类附加属性优先于宿主的值；未设置的回落到宿主。参与实例级覆盖的属性：`Placement`、`HorizontalOffset`、`VerticalOffset`、`MarginToAnchor`、`IsPointAtCenter`、`IsArrowVisible`、`PresetColor`、`Color`、`TipHostWidth`、`TextWrapping`、`TextTrimming`。
- 实例属性（如 `Background`、`ContentTemplate`、`IsMotionEnabled`）按普通控件语义直接生效。
- 生命周期类附加属性（`ShowDelay`、`BetweenShowDelay`、`IsServiceEnabled`、`IsShownWhenDisabled`、`IsCustomShowAndHide`、`IsUseOverlayHost`）不参与覆盖，始终归宿主与悬停服务。
- 打开期间，实例或宿主的有效属性发生变化时重新确定来源。清除实例覆盖后回落到宿主。两端都未设置 `MarginToAnchor` 时使用当前主题值。

对于 SideNav 折叠项这类由控件内部创建宿主的场景，可直接在节点的 `Tooltip` 上提供定制实例。

### 8.3 颜色模型

预设色优先于自定义色。`ToolTip.SetPresetColor(host, null)` 可取消预设色并使用自定义色或主题背景。

`PresetColor` 与 `Color` 给出的气泡颜色按设计语言的 `SolidLabel` 规则求出底色与文字颜色：默认可沿色阶微调底色，让文字达到
4.5∶1；宿主或其容器设置 `atom:ColorFit.Mode="Preserve"` 时按原色绘制，只选择可读文字，打开期间修改也立即生效。显式设置的
`ToolTipColor` 保持不变。详见[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)。

## 9. 文档导航与验证策略

关联文档：

- [Tooltip 桌面版实现原理](implementation.md)
- [Tooltip Semantic Part 契约](semantic-part.md)
- [Tooltip Token 设计](token.md)
- [Tooltip Changelog](changelog.md)

语义结构（Semantic Part）：

Tooltip 公开 `root`、`container`、`arrow` 三个 Semantic Part。`root` 是 `ToolTip` owner 本体；`container` 与
`arrow` 声明 `CrossNestedOwners=true`，marker 由共享 `ArrowDecoratedBox` 模板携带。完整 Part 表、Selector、
数量语义与定制边界见 [Tooltip Semantic Part 契约](semantic-part.md)，此处只保留 owner 与职责摘要：

| Part | 职责 |
| --- | --- |
| `root` | 工具提示根语义区域，承载内容、打开状态与主题入口。 |
| `container` | 内容盒，承载内边距、背景、圆角与文本样式。 |
| `arrow` | 指向锚定控件的箭头指示器。 |

验证策略：

| 改动类型 | 验证要求 |
| --- | --- |
| 文档改动 | 运行 `git diff --check`，检查相对链接存在。 |
| Public API | 覆盖属性默认值、事件触发、命令和继承语义。 |
| 状态模型 | 覆盖 motion、disabled、hover、pressed、focus 以及控件特有状态。 |
| AXAML/Theme | 检查 template part、伪类、资源 key、Light/Dark 主题和 Browser 主题。 |
| Semantic Part | 检查 descriptor 字段、marker 与内置模板一致性、生成 Style 编译、跨嵌套 owner 命中（见 [Tooltip Semantic Part 契约](semantic-part.md)）。 |
| Token | 检查 TokenKey、AXAML token resource、Token 类型、生成数据和 token.md和文档同步。 |
| Gallery | 走查对应 ShowCase 示例和源码片段入口。 |

# FloatButton 桌面版架构设计

本文档定义 `FloatButton` 桌面版的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [FloatButton 桌面版实现原理](implementation.md)，FloatButton Token 的专项设计见 [FloatButton Token 设计](token.md)，设计和契约变化记录见 [FloatButton Changelog](changelog.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/General/FloatButton` |
| 控件状态 | Stable |

FloatButton 是 AtomUI 桌面控件体系中的悬浮动作按钮，用于页面或窗口边缘提供全局快捷操作、回到顶部、帮助和工具入口。

FloatButton 不负责普通表单提交按钮、菜单导航或复杂工具栏。这些职责应由业务层、组合控件或更专用的 AtomUI 控件承担。

主要源码入口：

- `src/AtomUI.Desktop.Controls/FloatButton`
- `src/AtomUI.Controls/FloatButton`

## 2. 设计语言

三种设计语言共用按钮、分组、回顶与 Host 的交互契约。主题决定尺寸、颜色、阴影、描边与动效。

| 设计语言 | 视觉规则 |
| --- | --- |
| AntDesign | 默认按钮使用浮层底色和阴影，方形说明文字位于图标下方。 |
| PrimeNG | Aura、Lara、Nora 采用各自的次级按钮底色和悬停、按下反馈，静止时无阴影。 |
| Shadcn | 默认按钮使用描边。Vega 保留轻阴影，Maia 和 Luma 的独立说明按钮使用胶囊圆角，Sera 将纯文本说明转成大写。 |

## 3. API 与契约模型

FloatButton 的公共契约由 public/protected 类型成员、Avalonia 属性、事件、命令、template part、伪类、ControlTheme key 和资源 key 共同组成。维护时应先确认这些契约是否已经被源码、Gallery 示例或文档暴露。

| 场景 | 入口 | 行为 |
| --- | --- | --- |
| 图标和说明 | `Icon`、`Content`、`ContentTemplate`、`Tooltip`、`TooltipColor` | 圆形显示图标，方形可显示说明。Host 用 `Description` 和 `DescriptionTemplate` 提供内容。 |
| 徽标 | `IsBadgeEnabled`、`IsDotBadge`、`BadgeCount`、`BadgeOverflowCount`、`BadgeColor`、`BadgeOffset` | 数字和圆点互斥。偏移相对按钮实际右上角计算，计数上限默认为 99。 |
| 命令 | `Command`、`CommandParameter` | 由实际按钮检查可执行状态并执行。 |
| 悬浮定位 | `Placement`、`FloatOffsetX`、`FloatOffsetY` | 支持九个锚点。右侧和下侧的正偏移朝向内部。按钮可用 `DragTranslation` 暂移，通过 `CommitDragTranslation()` 提交。 |
| 分组 | `Children`、`Shape`、`Trigger`、`IsOpen`、`MenuPlacement`、`CloseIcon` | 默认直接排列子项，也可点击或悬停展开四向菜单。 |
| 默认导航 | `NavigateUri` | 普通 FloatButton、FloatButtonHost 和分组中的普通按钮可设置地址。命令非空时交给命令处理，即使不可执行或失败也不回退。 |
| 回顶 | `Target`、`EffectiveTarget`、`VisibilityHeight`、`IsShowProgress`、`ToTopDuration` | 默认阈值为 400 DIP，滚动用时 450 毫秒，进度环默认关闭。 |

稳定事件包括 `Clicked`、`Closed`、`Opened`。事件触发顺序属于兼容契约，不能因内部状态重排而改变。`FloatButtonGroup.Opened`/`Closed` 在 `IsOpen` 实际变化后触发；`Clicked` 在点击 trigger 按钮时触发（`Click` 与 `Hover` 模式均触发），对应 Ant Design 的 `onClick`。

`FloatButton` 本体继承 Avalonia `Button` 命令契约，`Command`、`CommandParameter`、`CanExecute` 和禁用状态必须遵循 Avalonia 原生按钮语义。`FloatButtonHost` 与 `BackTopFloatButtonHost` 是 overlay host/adaptor，公开的 `Command` 和 `CommandParameter` 必须投影到运行时创建的真实按钮；host 不直接调用 `ICommand.Execute`，也不复制一套命令状态机。

普通按钮的 `NavigateUri` 默认为空。未配置命令且 Click 未被处理时才调用当前窗口的启动器。地址不会写入命令参数。清空命令即可恢复默认导航。
例如 `<atom:FloatButtonHost NavigateUri="{Binding HelpUri}" />`。

`BackTopFloatButtonHost.Target` 只保存显式配置。只读的 `EffectiveTarget` 返回实际使用的滚动容器，优先取显式值，否则取最近的视觉祖先。离树或没有目标时返回 `null`，自动选择不会写回绑定源。

`FloatButtonGroupHost` 的 `Trigger` 是展开/收起语义，不默认承载业务 `Command`。业务动作应绑定在 group 内部的 `FloatButton` 子项上；这些子项必须能继承 host 的 `DataContext`，同时不得覆盖子项显式设置的本地 `DataContext`。

`IsOpen` 是用户可拥有的受控打开状态，Avalonia Binding 默认使用 `TwoWay`，语义等同 Ant Design 的 `open` + `onOpenChange={setOpen}`；hover、click 和 host 转接触发的打开/关闭都必须回写同一 public 属性，无论 `IsOpen` 来自本地值、绑定还是 host。AtomUI 不提供 Ant Design "只传 `open`、不处理 `onOpenChange`" 的固定受控形态。禁用的 group 不响应打开/收起；`Hover` 模式点击 trigger 不切换状态。该状态不是 Form value，不写入 `DataValidationErrors`。

`IsShowProgress` 是回到顶部进度环的显示开关，类型 `bool`，默认 `false`，语义对齐上游参考实现 `FloatButton.BackTop` 的 `showProgress`（版本注记见专项模型与变更记录）。该属性注册在 `AbstractBackTopFloatButton` 上并由 `BackTopFloatButton` 直接继承；`AbstractBackTopFloatButtonHost` 通过 `AddOwner` 暴露同一属性，`BackTopFloatButtonHost` 将其投影到 overlay 中创建的真实按钮。开关只控制进度环显隐，不改变 `Target`、`VisibilityHeight` 与回到顶部动作语义。

主要公开类型与枚举：

- 类型：`AbstractBackTopFloatButton`、`AbstractBackTopFloatButtonHost`、`AbstractFloatButton`、`AbstractFloatButtonHost`、`BackTopFloatButton`、`BackTopFloatButtonHost`、`FloatButton`、`FloatButtonGroup`、`FloatButtonGroupHost`、`FloatButtonHost`。
- 枚举：`FloatButtonGroupMenuPlacement`、`FloatButtonGroupTrigger`、`FloatButtonPlacement`、`FloatButtonShape`、`FloatButtonType`。

稳定 template part：

| Template Part | 类型 | 职责 |
| --- | --- | --- |
| `PART_BadgeLayout` | `Canvas` | 稳定模板协作入口，重命名前必须同步主题和实现。 |
| `PART_ItemsLayout` | `StackPanel` | 按组内顺序排列子按钮。 |
| `PART_MenuSurface` | `Border` | 在触发模式下承载菜单动效。 |

按钮通过 `ButtonPseudoClass.IconOnly`、`:description` 和 `:plain-description` 区分内容形式。设置提示文本或颜色后，`:tooltip-configured` 启用提示绑定。这些伪类属于主题 selector 可观察契约，不能在未同步主题和 Gallery 的情况下重命名或删除。

## 4. 行为与状态模型

FloatButton 的状态流按以下路径收敛：

```text
Public API / inherited command / item source / user input
  -> 控件实例状态
  -> effective state / pseudo-class / template property
  -> ControlTheme selector / presenter / renderer
  -> Gallery 可观察行为
```

状态维护规则：

- Disabled 或不可交互状态优先屏蔽 pointer、keyboard、motion 和提交类反馈。
- `Command.CanExecute=false` 必须通过 Avalonia Button 语义反映为不可执行状态；BackTop 场景下不可执行命令也应阻止回到顶部动作。
- open/close、motion、visual option 状态由控件实例或明确的数据 owner 推导，不能在 template part 之间双向竞争。
- `IsShowProgress` 开启时，滚动进度由 `Target` 滚动几何派生为 0~1 的 internal 状态；进度值是派生状态，不通过 public API 暴露，也不参与命令或显隐阈值语义。
- `IsOpen` 是默认 `TwoWay` 的受控状态；交互路径应使用 current value 语义更新，不得用样式优先级写入破坏用户绑定。
- Host 创建的 overlay 按钮只能接收 host 公共属性投影；命令执行、`CanExecute`、事件顺序和禁用状态仍由真实 `FloatButton` 作为交互 owner。
- Group host 搬移子按钮到 overlay group 时必须保留原有绑定语义，使未设置本地 `DataContext` 的子项继承 host 数据上下文。
- 模板重套用时必须把 public API 对应状态回放到新的 part、伪类和主题变量。
- 集合、弹层、异步、动效或窗口相关状态必须能处理 reset、close、cancel、detach 和 owner 释放。

## 5. 视觉与主题模型

FloatButton 的视觉模型由控件模板、ControlTheme、SharedToken 和必要的控件 Token 共同构成。

| 主题文件 | 职责 |
| --- | --- |
| `AbstractFloatButtonTheme.axaml` | 定义局部操作入口、按钮或 handle 的状态视觉。 |
| `BackTopFloatButtonHostTheme.axaml` | 定义局部操作入口、按钮或 handle 的状态视觉。 |
| `BackTopFloatButtonTheme.axaml` | 定义局部操作入口、按钮或 handle 的状态视觉。 |
| `FloatButtonGroupHostTheme.axaml` | 定义局部操作入口、按钮或 handle 的状态视觉。 |
| `FloatButtonGroupTheme.axaml` | 定义局部操作入口、按钮或 handle 的状态视觉。 |
| `FloatButtonHostTheme.axaml` | 定义局部操作入口、按钮或 handle 的状态视觉。 |
| `FloatButtonItemsControlTheme.axaml` | 定义集合项、容器项或局部单元的状态视觉。 |
| `FloatButtonTheme.axaml` | 定义局部操作入口、按钮或 handle 的状态视觉。 |

FloatButton 使用 `FloatButtonToken` 作为控件 Token scope。Token 只表达组件视觉语义，不承载 open/close、motion、visual option 运行时状态。

BackTop 进度环不使用控件专属 Token：`BackTopFloatButtonTheme.axaml` 中的进度环节点直接引用全局 SharedToken（`LineWidthBold`、`ColorBorderSecondary`、`ColorPrimary`），显隐由 `IsShowProgress` 驱动的主题 selector 控制。

主题维护规则：

- 不删除或重命名已经稳定的 ControlTheme key、template part、伪类和资源 key。
- 不把可由 AXAML 表达的模板状态迁移为 C# 动态创建视觉。
- 不把 hover、pressed、selected、expanded、loading、filter、popup open 等运行时状态写入 Token。
- Browser 或平台特化主题必须保持同一 API 的语义一致。

## 6. 控件家族或集成关系

FloatButton 与同分类控件共享尺寸、状态、Token、Gallery 展示和验证规则。组合或派生控件应显式说明哪些 API 被继承、覆盖或不支持。

| 直接使用 | 宿主入口 | 适用范围 |
| --- | --- | --- |
| `FloatButton` | `FloatButtonHost` | 普通动作按钮。 |
| `BackTopFloatButton` | `BackTopFloatButtonHost` | 观察滚动位置并回到顶部。 |
| `FloatButtonGroup` | `FloatButtonGroupHost` | 组合普通按钮和回顶按钮。 |

直接使用时，按钮参与父容器布局。Host 将真实控件放在最近的作用域覆盖层中，转发数据上下文和配置，并在脱离时移除浮动表面。隐藏或禁用 Host 及其祖先会同步影响浮动表面，恢复后仍由按钮的命令决定能否执行。

## 7. 兼容性不变量

维护 FloatButton 时必须保持以下不变量：

- 不擅自新增、删除、重命名或改变 public/protected API、Avalonia 属性、事件和默认值。
- 不破坏 template part、伪类、ControlTheme key、Token 名称和资源 key。
- 不改变 Gallery 已展示的 XAML 用法、默认外观、交互顺序和状态优先级。
- 不手动绕过 Avalonia Button 命令机制执行 `ICommand`；所有命令状态必须由真实 `FloatButton` 统一承载。
- 不让 overlay 搬移破坏 group 子按钮的 `DataContext` 继承，也不覆盖子项显式设置的本地数据上下文。
- Template part 重新应用、集合替换、弹层关闭、窗口失活和控件 detach 时必须释放旧订阅和资源宿主。
- 不通过隐藏延迟、强制刷新或吞异常掩盖状态同步问题。
- 不引入运行时反射扫描作为 API、Token 或数据路径发现机制。
- 文档只描述当前稳定设计；历史变化记录在 `changelog.md`。

## 8. 专项模型

### 8.1 分组子项

组内按钮跟随组的形状和动效开关。子项的本地值及绑定保持有效，移出、替换或清空后恢复自身的最新值。调整集合顺序会同步更新菜单与分隔线。

### 8.2 菜单定位

点击或悬停模式只为触发按钮保留布局空间，菜单向上、下、左或右展开。方向切换和增删子项均使用当前布局的尺寸，左右方向在 RTL 下仍对应物理左右。普通列表模式直接占用子项所需空间。

### 8.3 动效模型

FloatButton 的动效只表达状态变化反馈，不应改变 public API 语义。初始加载、禁用态和卸载路径应能抑制或取消动效，避免保留旧控件实例。

动效定义由设计语言给出，应用可以覆盖：

- `FloatButtonGroup.MenuOpenMotion` / `MenuCloseMotion` 默认取 `FloatButtonMenuOpen` / `FloatButtonMenuClose` 槽位；实现 `IPlacementAwareMotion` 的定义在播放前以 `MenuPlacement` 为放置方向、trigger 尺寸为锚点解析。
- `BackTopFloatButton.ShowMotion` / `HideMotion` 默认取 `BackTopShow` / `BackTopHide` 槽位；`BackTopFloatButtonHost` 上的同名属性转发给按钮。
- 属性为 `null` 时立即显示或隐藏。`MenuMotionDuration`、`MotionDuration` 只作时长覆盖：为 0（默认）时使用动效定义自身的时长。
- 各设计语言默认值：AntDesign 菜单为按钮尺寸位移加淡入淡出，`MotionDurationSlow`、CSS `ease`，回到顶部为 `MotionDurationMid` 线性淡入淡出；PrimeNG 菜单同 SpeedDial，从 0 缩放 200 ms、`cubic-bezier(0.4, 0, 0.2, 1)`，回到顶部同 ScrollTop，300 ms `ease` 淡入淡出；Shadcn 没有对应组件，菜单沿用其锚定浮层的进出动效（4 px 位移加淡入淡出、进出 Token），回到顶部为进出 Token 的淡入淡出。

### 8.4 视觉选项模型

FloatButton 的视觉选项通过 public API 归一为 theme variables、伪类或模板绑定。Token 保存组件语义值，不能保存实例运行时状态或业务色值。

### 8.5 命令与 overlay 投影模型

FloatButton 家族的业务命令只属于真实交互按钮。普通 `FloatButton` 直接使用 Avalonia Button 命令模型；host 类型只负责把 `Command`、`CommandParameter`、视觉属性和数据上下文投影给 overlay 中创建的真实按钮。`FloatButtonGroupHost` 的 trigger 负责展开/收起，不默认表达业务动作命令；group 内部子 `FloatButton` 通过继承 host `DataContext` 绑定业务命令。

该模型保证 host、overlay 和 group 搬移不会形成第二套命令系统，也不会让 `CanExecute`、禁用状态、点击事件顺序和 BackTop 行为出现分裂。

### 8.6 回到顶部进度环模型

`BackTopFloatButtonHost` 优先使用显式 `Target`。值为空时，实际按钮使用 Host 最近的祖先滚动容器，Host 的属性值和绑定保持不变。重新挂载时重新查找祖先。独立按钮没有目标时按主题显示，进度为零。改变目标或阈值后立即重算，无需额外滚动。

回顶只改变纵向位置。动画中再次激活会从当前位置重新开始。切换目标或卸载按钮会立即停止写入旧容器。将 `ToTopDuration` 设为零或负值可立即回顶。

`IsShowProgress` 开启后，`BackTopFloatButton` 在按钮边缘显示滚动进度环：进度从 `Target` 的滚动几何派生为 0~1 的 internal 状态，视觉由 `BackTopFloatButtonTheme.axaml` 中的进度环节点表达，线宽与颜色取全局 Token。该模型对齐 antd 6.6.0 `FloatButton.BackTop` 的 `showProgress`。进度环只提供滚动反馈，不改变 `VisibilityHeight` 显隐阈值、命令语义和动效模型；开关关闭时进度环默认隐藏。

## 9. 文档导航与验证策略

关联文档：

- [FloatButton 桌面版实现原理](implementation.md)
- [FloatButton Token 设计](token.md)
- [FloatButton Semantic Part 契约](semantic-part.md)
- [FloatButton Changelog](changelog.md)

`BackTopFloatButton` 的 `root/icon/content` 与 `FloatButtonGroup` 的 `root/trigger/list` descriptor 与主控件分开维护，
完整契约见 [FloatButton Semantic Part 契约](semantic-part.md)。

验证策略：

| 改动类型 | 验证要求 |
| --- | --- |
| 文档改动 | 运行 `git diff --check`，检查相对链接存在。 |
| Public API | 覆盖属性默认值、事件触发、命令和继承语义。 |
| 状态模型 | 覆盖 open/close、motion、visual option、disabled、hover、pressed、focus 以及控件特有状态。 |
| AXAML/Theme | 检查 template part、伪类、资源 key、Light/Dark 主题和 Browser 主题。 |
| Token | 检查 TokenKey、AXAML token resource、Token 类型、生成数据和 token.md和文档同步。 |
| Gallery | 走查对应 ShowCase 示例和源码片段入口。 |

## 返回顶部与减弱动画

`BackTopFloatButton` 遵循 `Motion.Preference`、`IsMotionEnabled` 与目标动画开关。请求减弱动画时直接回到顶部。滚动过程中切换为减弱模式，在下一帧结束。不拦截之后的手动滚动。

# TopNav 桌面版实现原理

本文档描述 `TopNav` 的内部实现原理和维护规则。公共契约见 [TopNav 桌面版架构设计](overview.md)，Semantic Part 契约见 [TopNav Semantic Part 契约](semantic-part.md)，Token 语义见 [TopNav Token 设计](token.md)，变化记录见 [TopNav Changelog](changelog.md)。

`src/AtomUI.Desktop.Controls/Nav/` 下与 `SideNav` 共用的部分（条目数据模型、选择状态、命令状态、指针激活事务、提交序列、键盘焦点状态、导航弹层）由 [SideNav 桌面版实现原理](../side-nav/implementation.md) 维护，本文只描述 `TopNav` 自己的部分。

## 1. 实现定位

本文覆盖 `TopNav` 的顶层容器生成、根分组展平、选择标记、父动作、键盘按键表和弹层宿主设置。`TopNav` 与 `SideNav` 不共享控件基类；两者通过 `Nav/` 下不感知具体控件的状态类协作，没有按控件分支的代码。

## 2. 源码文件结构

`src/AtomUI.Desktop.Controls/TopNav/`：

| 文件 | 职责 |
| --- | --- |
| `TopNav.cs` | public 控件：属性、事件、选择状态 owner、条目变化处理、钉住打开、已实现项枚举。 |
| `TopNav.SemanticParts.cs` | Semantic Part 声明。 |
| `TopNavItem.cs` | internal 顶层项容器（`TemplatedControl`）：节点值投影、选择标记、命令状态、指示条属性、惰性弹层与弹层最小宽度。 |
| `TopNavGroupItem.cs` | internal 根分组容器：延续行的 `ItemsControl`，不显示标题。 |
| `TopNavDividerItem.cs` | internal 竖向分隔线容器。 |
| `TopNavEntryContainers.cs` | `TopNav` 与 `TopNavGroupItem` 共用的容器创建、准备与清理；节点的子条目不生成容器。 |
| `TopNavKeyboardNavigator.cs` | 键盘按键表与可导航节点计算。 |
| `Nav/NavAutomationPeer.cs` | 共享的单选列表与列表项自动化。父项操作菜单，叶子调用统一提交序列。 |
| `TopNavPseudoClass.cs` / `TopNavToken.cs` | 伪类常量与控件 Token。 |
| `Themes/*.axaml` | 行、项、根分组、分隔线主题。 |

## 3. 核心类职责

| 类型 | 职责 |
| --- | --- |
| `TopNav` | 持有 `NavSelectionState`；内置集合按所属节点定位入口，自定义集合按源引用更新所有共用入口的 `HasChildren`，Remove / Replace / Reset 时重新校验键盘 active 节点，已选节点离开树时清空选择，否则重算选择标记（移除可能切断选中路径的父链）。 |
| `TopNavItem` | 读取节点值；`HasChildren` 决定能否打开弹层；弹层打开时设置 `:open`；把项宽度写入弹层的最小宽度。 |
| `TopNav.ActivateNode` | 把指针事务、键盘和弹层叶子汇入 `NavNodeActivation.Commit`；父动作是 `OpenFlyout(focusMenu: false)`。 |
| `TopNavKeyboardNavigator` | Right / Left 移动、Down / Enter / Space 打开弹层、Enter / Space 激活叶子、Escape 关闭弹层。 |

## 4. 状态与数据流

```text
SelectedItem setter / DefaultSelectedPath / NavNodeActivation
  -> NavSelectionState.Set(node)
  -> 通过容器索引更新新旧路径上的 :selected / :selected-path
  -> SelectedItem 属性通知
  -> NodeSelected（仍持有该节点时）

弹层打开时
  -> NavFlyoutItem 从同一 NavSelectionState 读取 :nav-selected / :selected-path
```

`TopNav` 只登记行内节点。选择状态保存父链快照，用新旧路径更新对应的行内项。子项直接由弹层呈现，使用与行内项相同的标题模板优先级与资源作用域。

## 5. 组合结构模型

### 5.1 控件角色图

```text
TopNav (TopNavTheme.axaml)
  -> DockPanel
     -> PixelAlignedBorder#PART_HorizontalLine (template-stable)
     -> PixelAlignedBorder
        -> ItemsPresenter#PART_ItemsPresenter (template-stable)

TopNavItem (TopNavItemTheme.axaml)
  -> FlyoutHost#PART_FlyoutHost (template-stable)
     -> Panel#PART_Header (template-stable)
        -> Border#Frame
           -> Panel
              -> Grid
                 -> IconPresenter#ItemIconPresenter .semantic-item-icon
                 -> ContentPresenter#ItemTextPresenter .semantic-item-content
              -> Rectangle#PART_ActiveIndicator (template-stable)

TopNavGroupItem (TopNavGroupItemTheme.axaml)
  -> ItemsPresenter#PART_ItemsPresenter

TopNavDividerItem (TopNavDividerItemTheme.axaml)
  -> PixelAlignedBorder
```

弹层结构见 [SideNav 实现原理第 5.3 节](../side-nav/implementation.md#53-导航弹层)。

### 5.2 协作节点

| 节点 | 类型 | 来源 | 生命周期 owner | 影响的 public API | 稳定性 | Agent 使用边界 |
| --- | --- | --- | --- | --- | --- | --- |
| 顶层项 | `TopNavItem` | `CreateContainerForItemOverride` | `TopNav` 或根分组容器 | `SelectedItem`、事件 | internal-observable | 只用于理解行为。 |
| 弹层宿主 | `FlyoutHost#PART_FlyoutHost` | 项模板 | 项模板 | `IsPopupPinnedOpen` | template-stable | 定位在 `PART_Header` 下方。 |
| 命中区 | `Panel#PART_Header` | 项模板 | 项模板 | 激活命中、弹层锚点 | template-stable | 改名需同步激活命中与 Popup 动效判定。 |
| 根分组容器 | `TopNavGroupItem` | 容器生成 | `TopNav` | 根分组展平 | internal-observable | 不显示标题、不带 Semantic marker。 |
| 导航弹层 | `NavFlyout` / `NavFlyoutPresenter` | 首次打开时由代码创建 | `NavItemFlyout` | 子条目、`popup.root` | internal-observable / public presenter | 与 `SideNav` 共用。 |

## 6. 生命周期与模板接入

- 构造与加载：与 `SideNav` 相同的协调器、观察者、激活与键盘导航；每次加载在无选择时应用 `DefaultSelectedPath`。
- 容器准备：绑定条目、写入 `.semantic-item`（项）、选择标记；节点的子条目不生成容器。
- 容器清理：先 `ForgetItem`（激活事务与键盘导航放弃该项），再释放绑定与弹层。
- 模板重套：旧宿主上的弹层被释放；键盘 active 项的描边移到新命中区。
- 视觉树：附着时重新应用钉住打开（只有附着在视觉树中时才钉住）；detach 时重置键盘导航并取消指针事务。

## 7. 交互与事件处理

- 指针：`NavPointerActivation` 的目标解析接受本控件某个项 `PART_Header` 内的事件源。合法释放带子条目的项时打开弹层（已打开则保持），再执行命令、派发 `ItemClick`。
- 悬停：首次打开前 `FlyoutHost` 没有弹层；项在第一次悬停时创建弹层，并请求宿主在其进入延时后打开。
- 键盘：按键表见 [TopNav 桌面版架构设计第 4.3 节](overview.md#43-键盘)。键盘打开弹层时把焦点移入第一项；弹层关闭后焦点仍留在已离开视觉树的元素或无处时，焦点回到 `TopNav` 并把该项设为 active。
- 弹层动效：`Popup` 为第一层弹层构造动效上下文时，若放置目标是 `TopNavItem` 模板中的部件，则把它视为横向菜单的第一层，`NavigationMenuOpen` / `NavigationMenuClose` 因此选择向下滑入 / 向上滑出；级联子菜单没有放置目标，按缩放处理。

## 8. 内部算法与关键流程

- 根分组展平：`TopNavGroupItem` 是只有 `ItemsPresenter` 的 `ItemsControl`，使用与 `TopNav` 相同的横向布局与容器生成，因此根分组的条目按顺序成为行内项；分组标题没有呈现节点。枚举穿过分组容器，按节点查找直接使用容器索引。
- 指示条在模板中绑定 `ActiveBarScaleX`，以中心为缩放原点。比例为 1 时无需变换对象。
- 弹层最小宽度：项在创建弹层和尺寸变化时把自身宽度写入 `NavFlyout.PresenterMinWidth`，弹层不窄于该项。
- 钉住打开：`NavItemFlyout.ReconcilePinned` 对全部已实现项执行“保留已打开或已钉住的弹层，否则第一个可用且能打开弹层的项钉住”。

## 9. 资源、性能与 AOT 边界

- 只生成顶层容器；子条目只在弹层打开时由 `NavFlyoutPresenter` 生成。
- 每项至多一个弹层，首次打开时创建。
- 不使用反射或运行时注册；资源、绑定与命令订阅的释放边界与 `SideNav` 相同。

## 10. 维护不变量

- 不为节点子条目生成导航容器；不新增溢出折叠等隐式布局行为。
- 不设置 `TopNav` 的 `Width` / `Height`。
- 选择不打开弹层。
- 键盘打开父项弹层不执行命令、不派发 `ItemClick`。
- 不复制 `SideNav` 的激活、键盘状态或弹层宿主逻辑；共享逻辑留在 `Nav/`。
- 一级 Semantic marker 只出现在行内项上，不出现在弹层内容上。

## 11. 测试与验证

| 范围 | 验证方式 |
| --- | --- |
| 状态与生命周期 | `--verify-sidenav-states` 中的 TopNav 检查：弹层首次打开才创建，附着时不订阅全局输入，弹层开关后无残留订阅。 |
| 构建与生成 | `dotnet build AtomUI.slnx` 无 `ATOMUIGEN` 诊断；主题资产门禁测试把 `TopNav` 注册为控件身份，`TopNavItem`、`TopNavGroupItem` 不注册。 |
| Gallery | Nav ShowCase 的 TopNav 示例与钉住弹层的 Semantic Parts 预览。 |

`TopNav` 的行为（激活、键盘、根分组展平、弹层位置与动效、Semantic Part 命中）目前没有常驻自动化测试；修改这些行为时应编写针对性的测试证明对应不变量。

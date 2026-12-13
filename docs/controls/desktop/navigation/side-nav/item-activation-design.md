# SideNav 项激活事务设计

本文档定义导航项激活的统一提交契约：指针、键盘和导航弹层中的用户输入按固定顺序完成“选择 + 动作”，程序化 `SelectedItem` 则是只更新选择的独立入口。公共契约与状态模型见 [SideNav 桌面版架构设计](overview.md)，实现结构见 [SideNav 桌面版实现原理](implementation.md)，按住与键盘 active 视觉使用的 Token 见 [SideNav Token 设计](token.md)。

该契约由 `SideNav` 与 `TopNav` 共用（共享实现位于 `src/AtomUI.Desktop.Controls/Nav/`）。`TopNav` 只在父节点动作和键盘入口上不同，差异见 [TopNav 桌面版架构设计](../top-nav/overview.md#42-项激活)。

## 1. 设计定位

项激活事务定义“用户操作一个导航项”在什么时刻、以什么顺序产生选择变化和动作派发。它覆盖三种用户输入入口（指针、键盘、导航弹层中的菜单项）和两类激活目标（叶子节点、带子条目的父节点）；程序化选择仅作为选择协调边界出现在本文档。

职责边界：

- 定义激活的提交时机、合法性与取消路径。
- 定义选择状态、节点命令和路由事件的统一顺序。
- 定义事务期间的视觉反馈通道。
- 定义指针事务、提交序列、控件与主题层各自拥有的职责。

它不负责路由切换、页面生命周期、弹层的悬停打开延时（`FlyoutHost` 与 `Menu` 家族负责）或展开动效。

## 2. 设计原则

- **有序提交**：叶子节点先提交选择，再执行命令、派发 `ItemClick`。流程同步执行，但允许用户回调重入；选择被重入替换后，原节点尚未发生的动作和事件停止。
- **按下只准备**：指针按下只建立待提交事务，不移动输入焦点，不改变选择、不切换展开、不打开弹层、不执行命令、不派发事件。
- **单一提交序列**：指针合法释放、键盘激活与弹层叶子调用共用同一个提交序列 `NavNodeActivation.Commit`；程序化选择只进入选择状态。
- **可取消**：从按下到合法释放之间的一切中断路径都无副作用地结束事务，已提交的选择保持不变。
- **状态职责分离**：待提交项、键盘 active、已提交选择和展开状态各有唯一 owner；事务状态不写入 `SelectedItem` 或选中路径。
- **状态先于事件**：开始派发 `NodeSelected` 时 `SelectedItem` 必须仍指向事件节点。
- **命中即提交，未命中即取消**：合法释放以释放点是否命中按下项标题的视觉子树为唯一判据。

## 3. 专项模型与 Public API

### 3.1 交互状态

| 状态 | 语义 | Owner | 公开性 |
| --- | --- | --- | --- |
| Hover | 指针当前位置的命中项视觉。 | 平台命中测试与标题 `:pointerover`。 | 主题 selector |
| 待提交项（press candidate） | “如果发生合法释放就激活这个节点”的事务目标。 | `NavPointerActivation`。 | 否 |
| Pointer hold | 待提交项当前仍被指针命中，显示按住背景但不提交选择。 | `NavPointerActivation`。 | 否 |
| Keyboard active | 键盘漫游的当前节点。 | `NavKeyboardFocus`。 | 否 |
| Selected / selected path | 已提交的选择及其祖先路径。 | `NavSelectionState`。 | `SelectedItem` |
| Expanded | 原地展开状态（`SideNav`）。 | `NavExpansionState`。 | `IsNodeExpanded` / `SetNodeExpanded` |

Pointer hold 与 keyboard active 是两个独立 owner，可以同时指向不同的项；前者投影到项的 `IsPointerHold`，后者投影到 `IsKeyboardActive`，清除其中一个不得覆盖另一个。

### 3.2 激活事务状态机

```text
Begin（主按钮按下标题）
  取消旧事务
  记录待提交项与建立事务的指针
  待提交项进入 pointer hold
  在标题上捕获指针
      ↓
Pointer Commit（同一指针在同一标题上释放主按钮）
  释放捕获与事务字段（pointer hold 保留）
  NavNodeActivation.Commit(node)
  清除 pointer hold

Keyboard Commit（Enter / Space）
  直接进入 NavNodeActivation.Commit，不建立指针事务

Flyout Commit（弹层中叶子菜单项被调用）
  NavNodeActivation.Commit(node)，随后由控件关闭弹层

Cancel（一切中断路径）
  释放捕获与事务字段，清除 pointer hold
  无选择变化、无命令、无事件
```

指针交互契约（当前已选中 A，用户操作项 B）：

| 阶段 | 选择 | 视觉 | 命令与事件 |
| --- | --- | --- | --- |
| 指针移入 B | A 保持选中 | B hover | 无 |
| 在 B 上按下 | A 保持选中 | B 显示按住背景，文字颜色保持按下前状态；既有 keyboard active 保持 | 无 |
| 按住移出 B | A 保持选中 | B 清除按住背景 | 无 |
| 移回 B 后释放 | B 提交为选中 | B selected | 一次 |
| 在 B 外释放 | A 保持选中 | 恢复普通状态 | 无 |

### 3.3 提交顺序契约

`NavNodeActivation.Commit` 先确认节点仍属于本控件，且节点自身与全部祖先都可用（`IsEnabled` 为真、命令可执行）；否则什么也不做。

叶子节点（没有子条目）：

1. 选择状态记录节点，更新选中项与祖先路径上已实现容器的标记。
2. 派发 `SelectedItem` 属性变化通知。
3. 若 `SelectedItem` 仍是该节点，派发 `NodeSelected`。
4. 若 `SelectedItem` 已不是该节点（属性观察者或 `NodeSelected` 处理器改选了其他节点），原节点的提交标记为 superseded 并停止。
5. 重新检查节点归属、祖先可用性和命令可执行性。若处理器已移除或禁用该节点，停止提交，否则执行当前命令。
6. 仅当命令返回后节点仍在树中并仍被选中时派发 `ItemClick`。

已选中的叶子再次被激活时，第 1–3 步不发生（选择没有变化），第 5–6 步照常执行。

带子条目的父节点不修改选择、不派发 `NodeSelected`：

1. 执行控件的父动作（第 4 节）。
2. 重新检查节点归属和可用性，满足条件时执行命令。
3. 若该节点仍在树中，派发 `ItemClick`。

顺序不变量：

- `NodeSelected` 开始派发时 `SelectedItem` 是事件节点；较早的处理器可以重入改写，后续处理器按普通可变状态读取当前值。
- 节点命令只从提交序列执行；`NodeSelected` 不会再次执行命令。
- 同一节点重复提交不重复派发 `NodeSelected`；`ItemClick` 每次合法激活都派发。
- 被同步改选 supersede 的原节点不执行尚未发生的命令或 `ItemClick`。

### 3.4 Public API 语义

`SelectedItem` 表示已提交的选择。程序化赋值 `SelectedItem` 与应用 `DefaultSelectedPath` 只经过选择状态，派发 `NodeSelected`，不经过事务、不执行节点命令、不派发 `ItemClick`。不提供控制提交时机的公共开关：指针激活只有“合法释放提交”一种行为。

## 4. 父动作与输入入口矩阵

| 激活目标与入口 | `SideNav` 展开 | `SideNav` 折叠（图标栏顶层项） |
| --- | --- | --- |
| 叶子：指针释放 / Enter / Space | 提交序列（第 3.3 节）。 | 同左。 |
| 父节点：指针释放 | 切换展开，再执行命令、派发 `ItemClick`。 | 打开该项的弹层（已打开则保持），再执行命令、派发 `ItemClick`；隐藏的展开状态不变。 |
| 父节点：Enter / Space | 同指针释放。 | 只打开弹层并把焦点移入第一项，不执行命令、不派发 `ItemClick`。 |
| 父节点：Right / Left | 只展开 / 收起（或回到父节点），不提交。 | Right 同 Enter；Left 被消费但无效果。 |
| 弹层中的叶子 | — | 提交序列，然后关闭弹层。 |
| 弹层中的父节点 | — | 由 `Menu` 家族打开子菜单，不提交。 |

悬停打开弹层属于 `FlyoutHost` 的独立流程，不进入激活事务；指针在父项上悬停仍按 400 ms 延时打开弹层，与按下、释放事务互不干扰。

## 5. 架构、文件结构与职责

```text
NavPointerActivation（Nav/）
  owns 指针事务：待提交项、指针身份、捕获目标、pointer hold 目标
  owns 合法释放判定与取消路径
  ↓ 合法释放
SideNav.ActivateNode / TopNav.ActivateNode
  调用 NavNodeActivation.Commit(owner, node)
  父动作由 INavActivationOwner.ActivateParent 提供
  ↓
NavNodeActivation（Nav/）
  唯一提交序列：可用性判定 → 选择或父动作 → 命令 → ItemClick
  ↓ 叶子
SideNav.CommitSelection
  通过 SelectedItem 写入选择，返回选择是否仍是该节点
```

- `NavPointerActivation` 不感知具体控件：通过 `INavItem` 核对标题、所属导航和可用性，控件提供提交回调。可激活判定在按下与释放时各求值一次，按下期间被移除或禁用的项在释放时取消。
- 键盘导航只移动 active 节点，不进入提交序列；方向键移动不构成激活。
- 导航弹层（`NavFlyout`）只派发叶子调用，从不写选择、从不执行命令；控件把调用交给同一提交序列。

## 6. Template、组合与集成契约

### 6.1 Pointer hold 视觉

- 标题的 `IsPointerHold` 使用 `ItemPressedBg`（Dark 使用 `DarkItemPressedBg`，危险项使用 `DangerItemActiveBg` / `DarkDangerItemActiveBg`）；三套设计语言都把 `ItemPressedBg` 派生为 selected 背景。文字颜色继续由按下前的普通 / hover 规则决定。
- 优先级低于真实 selected，高于 hover / 默认。
- 背景过渡使用 `StateTransitionDurationSlow`：hover 灰在按下后平滑进入按住背景，释放后才提交选择。
- 生命周期与事务一致：按下置位、拖出清除、移回恢复、提交或取消时结束。

### 6.2 不依赖捕获期间的原生 hover

捕获期间平台只在命中元素与捕获元素一致时保持 pointerover，命中标题内部子元素即清除 hover；因此事务用 `IsPointerHold` 显式维持按住视觉，不使用 `:pointerover`，也不写 keyboard active 或 selected 状态。捕获目标是项标题，按住期间保持手型指针。

视觉交接顺序是契约：按下时先置 `IsPointerHold` 再捕获，避免捕获改变 `:pointerover` 时短暂回落；结束时先解除 capture-lost 订阅并释放捕获，再清除 `IsPointerHold`，避免出现透明背景。

### 6.3 主题边界

pointer hold 不新增模板节点和公共语义区域；事务状态不写 `IsKeyboardActive`、`IsSelected`、`IsInSelectedPath`。替换 ControlTheme 的实现方需要保持按住视觉与已提交选择两套独立的状态输入。

## 7. 核心流程与生命周期

### 7.1 按下（Begin）

1. 只有主按钮按下、事件源位于本控件某个项的标题内时建立事务；其他任何按下（包括被其他控件处理的按下）都取消现有事务。
2. 取消旧事务。
3. 项未绑定节点或不可激活时不建立事务。
4. 记录待提交项与指针，订阅标题的 capture-lost，置 pointer hold，在标题上捕获指针。
5. 事务不移动焦点，也不改写键盘 active 节点。项与标题不可聚焦；Avalonia 的 `FocusManager` 在鼠标按下（触摸为释放）的隧道阶段把焦点交给事件源最近的可聚焦祖先，即控件自身这个唯一 Tab 停靠点。

不改变选择、不切换展开、不打开弹层、不执行命令、不派发事件。

### 7.2 释放（Commit 判定）

同时满足以下条件才提交：

- 是建立事务的同一个指针，释放的是主按钮。
- 项仍绑定节点，仍属于本控件且有效可用。
- 释放点命中待提交项标题的视觉子树。展开节点的子项位于父项容器内但不在父项标题内：按下父标题、在子标题上释放会取消。

命中判定使用释放点对标题的视觉命中，不使用捕获期间不可靠的 `IsPointerOver`。提交前先释放捕获并清理事务字段，命令删除节点、切换页面或重入控件时不会残留旧事务；pointer hold 保留到提交序列返回。

### 7.3 取消（Cancel）

以下路径取消事务，不产生选择变化、命令或事件：

- 释放点未命中待提交项标题（另一项或控件外）。
- 非主按钮释放。
- 当前事务指针的捕获丢失（含窗口失活等平台路径）；其他指针的 capture-lost 忽略。
- 任何新的按下，包括被其他控件处理的按下，以及按住期间按下的其他鼠标按键（平台把它报告为同一指针的移动）。
- 待提交项在按下后被移除、禁用或其容器被清理回收。
- 控件 detach。

捕获清理只释放仍由事务记录的标题持有的捕获；若平台已把捕获交给另一控件，旧事务只移除自己的字段、订阅和 pointer hold。

### 7.4 键盘提交

Enter / Space 对 active 节点执行同一提交序列，父动作按第 4 节矩阵。键盘提交不建立也不清理指针事务。

## 8. 资源、性能与 AOT 边界

capture-lost 订阅挂在实际捕获的标题上，只存在于按下到提交或取消之间。按住阶段的移动处理对待提交标题做一次 first-hit 视觉命中。提交路径复用选择状态与命令派发。设计不使用反射、动态发现或运行时注册；事务状态由 `NavPointerActivation` 的字段持有，随容器遗忘与控件 detach 释放。

## 9. 兼容性与定制边界

- `SelectedItem` 只表示已提交选择；按下阶段的任何行为都不改变它。
- 指针激活只有“合法释放提交”一种行为。
- 叶子与父节点的提交顺序（第 3.3 节）不得重排；`NodeSelected` 开始派发时 `SelectedItem` 必须是事件节点。
- 键盘、指针和弹层叶子必须共用同一提交序列。
- 程序化选择不得执行节点命令或派发 `ItemClick`。
- 同步改选必须使用 superseded 规则，不发布陈旧的选择事件，不继续原节点尚未发生的动作。
- 取消路径（第 7.3 节）是封闭集合；新增中断路径必须归入取消语义，不得产生部分提交。
- pointer hold 不得写入 `IsSelected`、`IsInSelectedPath` 或 `SelectedItem`，也不得覆盖文字颜色。

## 10. 验证要求

| 层次 | 验证内容 |
| --- | --- |
| 按下零副作用 | 已选中 A 时按下 B：`SelectedItem`、选中路径、展开、命令、`NodeSelected` 与 `ItemClick` 均不变。 |
| 提交 | 同项按下并释放：先更新选择，再派发 `NodeSelected`，命令执行时公共状态已是新值，`ItemClick` 一次。 |
| 同步重入 | `SelectedItem` 观察者或 `NodeSelected` 处理器改选其他节点：不发布原节点的陈旧事件，不执行原节点命令与 `ItemClick`。 |
| 重复提交 | 同一节点重复激活不重复派发 `NodeSelected`，`ItemClick` 每次派发。 |
| 取消路径 | 第 7.3 节每条路径零提交；其他指针 capture-lost 不误取消。 |
| 移回提交 | 按下 B、拖出、移回后释放：提交 B 且仅一次。 |
| 父节点 | 展开时切换一次展开；折叠时打开弹层；键盘只打开弹层；按下阶段不切换。 |
| 弹层 | 弹层叶子按同一顺序提交后关闭弹层；弹层父节点只打开子菜单。 |
| 视觉 | pointer hold 与 keyboard active 独立持有、分别投影；按住背景等于 selected 背景、文字颜色不变；两者低于真实 selected。 |
| Gallery 走查 | 按下阶段右侧内容不变，合法释放后切换一次；未执行走查时不得写成自动验证结果。 |

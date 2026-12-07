# NavMenu 角色拆分实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 用 `SideNav` 和 `TopNav` 两个控件取代 `NavMenu`，弹出层由 `MenuFlyout` 的导航外观呈现，最后删除 `NavMenu`。

**Architecture:** 两个控件共用同一套条目数据树。选中状态和展开状态按节点保存在控件内，容器生成时读取，不做回放。两个控件都不拥有 `Popup`：折叠态和顶部栏的子菜单经 `FlyoutHost` 打开一个内部的 `NavFlyout`，级联交互由 `Menu` 家族负责。

**Tech Stack:** .NET 10、Avalonia 12.2.1、AtomUI 设计令牌与主题生成器、xunit.v3、Avalonia.Headless.XUnit、Shouldly。

**Spec:** [NavMenu 角色拆分设计方案](../specs/2026-12-06-navmenu-role-split-design.md)。执行者需要同时阅读本计划和该方案。

## Global Constraints

- 在 worktree `.claude/worktrees/feature-nav-split` 的分支 `feature/nav-split` 上开发，基于 `release/6.0` 的 `26058128e`。用户于 2026 年 12 月 6 日在对话中许可创建这一个分支和 worktree。不创建其他分支或 worktree，不切换分支，不在主工作区改动任何文件。
- 用户于同日许可逐任务本地提交。每个任务审查通过后提交一次，只暂存该任务的源码与文档。不推送，不 amend，不 rebase。
- 提交前核对暂存内容的注释（`docs/engineering/development/code-comment-guidelines.md` 第 8 节），并通过 `python3 scripts/verification/test.py audit --staged`。不跳过 hook。
- 提交信息沿用仓库现有风格（`<类型>(<范围>): <英文祈使句>`），只有主题和可选正文，不带任何署名、归属或工具尾注。
- 全部任务完成后停在“待审查”状态。合并回 `release/6.0`、主线验证和清理 worktree 需要用户另行明确指示。
- 本计划的全部测试都是临时验收测试，放在 `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/nav-split/`，文件头注明“临时验证，功能完成后删除”。它们不暂存、不提交，在任务 11 删除。选这个工程是因为它是唯一已加载桌面控件主题的 Headless 宿主。
- 测试宿主窗口必须是 `AtomUI.Desktop.Controls.Window`。
- 红绿迭代用 `dotnet test tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj --filter "FullyQualifiedName~NavSplit"`。每个任务收尾用 `python3 scripts/verification/test.py run --scope iterate --path <本任务修改的模块路径>` 和 `git diff --check`。不运行全量回归。
- 不保留 `NavMenu` 的任何 API，不提供兼容层。不新建“纵向排列加侧向弹出”的导航控件。
- `SideNav` 和 `TopNav` 之间不得出现共享的控件基类，也不得出现按形态分支的代码。共享只限于 `Nav/` 目录下的数据模型、状态类和 `NavFlyout`。
- 两个控件都不创建 `Popup`，不订阅全局输入，不实现悬停延时。
- `SideNav` 不设置、不强制自己的 `Width` 和 `MinWidth`。
- 项激活事务原样保留：按下只准备，合法释放才提交；叶子项的顺序是提交选择、派发 `NodeSelected`、执行节点 `Command`、派发 `ItemClick`。
- 控件 C#、AXAML、令牌、语义部件遵循 `docs/engineering/development/control-development-guidelines.md`。新增语义部件前先读 `docs/architecture/systems/theming/semantic-parts.md`。
- `GeneratedFiles/` 下的文件由生成器产出，不手改。
- 三套设计语言（Ant Design、Shadcn、PrimeNG）的展开态外观必须与现有 `Inline` 模式一致。

## Review Focus

以下五种情况方案没有逐条写明，但使用者很可能遇到。每条都在所属任务中有对应测试。

1. **选中节点在未展开的深层分支里。** 给 `SelectedItem` 赋一个容器尚未生成的节点时，祖先项立即标记为选中路径；之后展开分支，该节点的容器显示为选中。（任务 3）
2. **运行时删除当前选中节点或其祖先。** `SelectedItem` 变为 `null`，不抛异常；被删节点的展开记录同时清除。（任务 3）
3. **选中事件的处理器改写选择。** `NodeSelected` 的处理器把 `SelectedItem` 改成另一个节点后，原节点的 `Command` 和 `ItemClick` 不再执行。（任务 3）
4. **弹出层打开时切回展开态。** 折叠态弹出层开着时把 `IsCollapsed` 设为假，弹出层关闭，焦点回到 `SideNav`，项容器实例不变。（任务 6）
5. **控件从可视树分离后重新附加。** Gallery 切换页面时会发生。选中和展开状态保留，分离期间没有残留打开的弹出层。（任务 6）

---

## 文件结构

新增与保留的源文件都在 `src/AtomUI.Desktop.Controls/` 下。

| 目录 | 文件 | 职责 |
| --- | --- | --- |
| `Nav/` | `INavEntry.cs`、`INavNode.cs`、`NavNode.cs`、`NavGroup.cs`、`NavDivider.cs`、`NavNodeKey.cs` | 条目数据模型，由 `NavMenu/` 迁入并改名 |
| `Nav/` | `NavEntryCollection.cs`、`NavNodeChildrenView.cs`、`NavEntryGraph.cs`、`NavEntryValidation.cs`、`NavEntryOwnershipCoordinator.cs` | 条目集合与归属校验，迁入并改名，逻辑不动 |
| `Nav/` | `NavSelectionState.cs` | 选中节点及其祖先集合 |
| `Nav/` | `NavExpansionState.cs` | 已展开节点集合 |
| `Nav/` | `NavEventArgs.cs` | `NavNodeSelectedEventArgs`、`NavItemClickEventArgs` |
| `Nav/Flyout/` | `NavFlyout.cs`、`NavFlyoutPresenter.cs`、`NavFlyoutItem.cs`、`NavFlyoutToken.cs`、`Themes/*.axaml` | `MenuFlyout` 的导航外观与节点适配 |
| `SideNav/` | `SideNav.cs`、`SideNav.SemanticParts.cs`、`SideNavItem.cs`、`SideNavItemHeader.cs`、`SideNavGroupItem.cs`、`SideNavDividerItem.cs`、`SideNavKeyboardNavigator.cs`、`SideNavActivation.cs`、`SideNavPseudoClass.cs`、`SideNavToken.cs`、`Themes/*.axaml` | 侧边导航 |
| `TopNav/` | `TopNav.cs`、`TopNav.SemanticParts.cs`、`TopNavItem.cs`、`TopNavPseudoClass.cs`、`TopNavToken.cs`、`Themes/*.axaml` | 顶部导航 |

每套设计语言在 `src/DesignLanguages/<语言>/AtomUI.Desktop.Controls.Themes.<语言>/` 下新增 `SideNav/SideNavTokenRule.cs`、`TopNav/TopNavTokenRule.cs`、`Nav/NavFlyoutTokenRule.cs`。

临时测试共用的条目树，下文各测试都用它：

```text
A            叶子
B ─ B1       叶子
  └ B2 ─ B2a 叶子
C ─ C1       叶子
```

---

### Task 1: 条目数据模型迁入 `Nav/` 并改名

行为不变的纯改名。完成后 `NavMenu` 仍然可用，只是引用新名字。

**Files:**
- Move: `src/AtomUI.Desktop.Controls/NavMenu/{NavMenuNode,NavMenuGroup,NavMenuEntry,NavNodeKey,NavMenuEntryCollection,NavMenuNodeChildrenView,NavMenuEntryGraph,NavMenuEntryValidation,NavMenuEntryOwnershipCoordinator}.cs` → `src/AtomUI.Desktop.Controls/Nav/`，文件名见“文件结构”
- Modify: `src/AtomUI.Desktop.Controls/NavMenu/` 下引用这些类型的其余文件
- Modify: `src/AtomUI.Toolkits.GalleryBase/Navigation/GalleryNavigationMenuAdapter.cs`、`GalleryNavigationViewModel.cs`
- Modify: `controlgallery/AtomUIGallery/ShowCases/Navigation/Menu/` 与 `Workspace/Views/CaseNavigation.axaml.cs`
- Modify: `tools/performances/AtomUI.Performance/Suites/NavMenu/*.cs`

**Interfaces:**
- Produces: `INavEntry`、`INavNode : ITreeNode<INavNode>, INavEntry`、`NavNode`、`NavGroup`、`NavDivider`。`INavNode` 的成员与现有 `INavMenuNode` 相同：`HeaderTemplate`、`Tooltip`、`IsTooltipEnabled`、`IsDanger`、`Command`、`CommandParameter`、`Entries`、`UpdateParentNode`。内部类型同样去掉 `Menu`：`NavEntryCollection`、`NavNodeChildrenView`、`NavEntryGraph`、`NavEntryValidation`、`NavEntryOwnershipCoordinator`、`NavEntryOwnership`。

- [ ] **Step 1: 记录改名前的基线**

Run: `tools/performances/README.md` 中“控件级 NavMenu 基准与状态验证”一节的 `--verify-navmenu-states` 命令。
Expected: 输出 `NavMenu state verification passed.`

- [ ] **Step 2: 移动文件并改名**

用 `git mv` 移动，再把类型名、文件名、XML 注释中的引用全部改成新名字。只改名字，不改任何逻辑。`NavNodeKey` 的名字已经符合，只移动。

- [ ] **Step 3: 构建全部消费方**

Run: `dotnet build controlgallery/AtomUIGallery/AtomUIGallery.csproj` 和 `dotnet build tools/performances/AtomUI.Performance/AtomUI.Performance.csproj`
Expected: 两者均 0 error。

- [ ] **Step 4: 确认行为不变**

Run: Step 1 的同一条命令。
Expected: `NavMenu state verification passed.`

- [ ] **Step 5: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Nav --path src/AtomUI.Desktop.Controls/NavMenu` 和 `git diff --check`
提交主题：`refactor(Controls): move the navigation entry model out of NavMenu`

---

### Task 2: `SideNav` 的结构、展开与手风琴

**Files:**
- Create: `src/AtomUI.Desktop.Controls/Nav/NavExpansionState.cs`
- Create: `src/AtomUI.Desktop.Controls/SideNav/` 下除 `SideNavKeyboardNavigator.cs`、`SideNavActivation.cs`、`SideNav.SemanticParts.cs` 以外的文件
- Create: 三套设计语言的 `SideNav/SideNavTokenRule.cs`
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/nav-split/NavSplitHost.cs`、`SideNavStructureTests.cs`

**Interfaces:**
- Consumes: 任务 1 的条目模型。
- Produces:
  - `public class SideNav : ItemsControl, IMotionAwareControl`，属性 `IsAccordion`（bool）、`DefaultExpandedPaths`（`IList<TreeNodePath>?`）、`Header`、`HeaderTemplate`、`Footer`、`FooterTemplate`、`ItemSpacing`（double）、`IsDarkStyle`、`IsItemBackgroundEnabled`、`IsMotionEnabled`。
  - `public bool IsNodeExpanded(INavNode node)`、`public void SetNodeExpanded(INavNode node, bool isExpanded)`。
  - `internal sealed class SideNavItem : HeaderedItemsControl`，`DataContext` 是它的 `INavNode`，标题部件名 `PART_Header`，属性 `IsExpanded`、`Level`、`HasChildren`。
  - 伪类：`SideNavItem` 上的 `:expanded`、`:toplevel`；`SideNav` 上的 `:dark`、`:light`。
  - `internal sealed class NavExpansionState`：`bool Contains(INavNode)`、`bool Set(INavNode, bool)`、`void Prune(Func<INavNode, bool> isAlive)`。
  - `SideNavToken`：从 `NavMenuToken` 复制 `Inline` 模式及其折叠态用到的令牌（含 `InlineCollapsedWidth`），名字不变。
  - 测试辅助 `NavSplitHost`：`Window Show(Control content, double width = 320, double height = 600)`、`Control ItemFor(Visual root, INavNode node)`、`void Click(Window, Control item)`、`void Press(Window, Control item)`、`void Release(Window, Control item)`、`void Key(Window, PhysicalKey)`、`NavTree Tree()`。`NavTree` 持有上文的条目树，字段 `A`、`B`、`B1`、`B2`、`B2a`、`C`、`C1` 的类型是 `NavNode`，`Roots` 是可增删的 `AvaloniaList<INavEntry>`。

- [ ] **Step 1: 写失败的测试**

```csharp
// 临时验证，功能完成后删除
[AvaloniaFact]
public void ClosedBranchRealizesNoChildContainers()
{
    var t = NavSplitHost.Tree();
    var nav = new SideNav { ItemsSource = t.Roots, IsMotionEnabled = false };
    var window = NavSplitHost.Show(nav);

    nav.IsNodeExpanded(t.B).ShouldBeFalse();
    nav.GetVisualDescendants().OfType<Control>().Any(c => c.DataContext == t.B1).ShouldBeFalse();
}

[AvaloniaFact]
public void ClickingParentTogglesExpansion()
{
    var t = NavSplitHost.Tree();
    var nav = new SideNav { ItemsSource = t.Roots, IsMotionEnabled = false };
    var window = NavSplitHost.Show(nav);
    var b = NavSplitHost.ItemFor(nav, t.B);

    NavSplitHost.Click(window, b);
    nav.IsNodeExpanded(t.B).ShouldBeTrue();
    b.Classes.Contains(":expanded").ShouldBeTrue();
    NavSplitHost.ItemFor(nav, t.B1).IsEffectivelyVisible.ShouldBeTrue();

    NavSplitHost.Click(window, b);
    nav.IsNodeExpanded(t.B).ShouldBeFalse();
}

[AvaloniaFact]
public void AccordionKeepsOneTopLevelBranchOpen()
{
    var t = NavSplitHost.Tree();
    var nav = new SideNav { ItemsSource = t.Roots, IsMotionEnabled = false, IsAccordion = true };
    NavSplitHost.Show(nav);

    nav.SetNodeExpanded(t.B, true);
    nav.SetNodeExpanded(t.C, true);

    nav.IsNodeExpanded(t.B).ShouldBeFalse();
    nav.IsNodeExpanded(t.C).ShouldBeTrue();
}

[AvaloniaFact]
public void DefaultExpandedPathsOpenNestedBranchOnLoad()
{
    var t = NavSplitHost.Tree();
    var nav = new SideNav
    {
        ItemsSource = t.Roots, IsMotionEnabled = false,
        DefaultExpandedPaths = [t.PathTo(t.B2)]
    };
    NavSplitHost.Show(nav);

    nav.IsNodeExpanded(t.B).ShouldBeTrue();
    nav.IsNodeExpanded(t.B2).ShouldBeTrue();
    NavSplitHost.ItemFor(nav, t.B2a).IsEffectivelyVisible.ShouldBeTrue();
}

[AvaloniaFact]
public void SideNavDoesNotConstrainItsOwnWidth()
{
    var nav = new SideNav { ItemsSource = NavSplitHost.Tree().Roots, Width = 240 };
    NavSplitHost.Show(nav);
    nav.Width.ShouldBe(240);
    nav.Bounds.Width.ShouldBe(240);
}
```

`NavTree.PathTo(INavNode)` 返回从根到该节点的 `TreeNodePath`，写在 `NavSplitHost.cs` 里。

- [ ] **Step 2: 确认测试失败**

Run: `dotnet test tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj --filter "FullyQualifiedName~NavSplit"`
Expected: 编译失败，`SideNav` 未定义。

- [ ] **Step 3: 实现 `NavExpansionState` 和 `SideNav` 的结构**

要点，其余由实现者决定：
- 展开状态只存在 `NavExpansionState` 里。`SideNavItem.IsExpanded` 在容器准备阶段从它读取，用户操作再写回它。不写任何路径回放代码：`DefaultExpandedPaths` 在首次加载时解析成节点并写入状态，路径上每一级祖先都要写入。
- 手风琴只约束顶层项，与现有 `IsAccordionMode` 的范围一致。
- 项模板只有一种：标题加原地展开视口，取自 `NavMenuItemTheme.axaml` 中 `^[Mode=Inline]` 的那一段。标题控件取自 `InlineNavMenuItemHeader` 及其主题。不带任何 `Popup`。
- 控件模板中的页眉、页脚和滚动区取自 `NavMenuTheme.axaml`，去掉按模式选择的样式。
- 分组和分割线容器取自 `NavMenuGroupItem`、`NavMenuDividerItem`，去掉模式属性。
- 容器创建与绑定取自 `NavMenuEntryContainerCoordinator` 和 `NavMenuItemContainerBinder`，去掉 `EffectiveMode` 和 `IsEffectiveInlineCollapsed` 的转发。
- 本任务中点击父项直接切换展开，不实现按下与释放的事务，那是任务 3 的内容。

- [ ] **Step 4: 为三套设计语言写 `SideNavTokenRule`**

从各自的 `NavMenu/NavMenuTokenRule.cs` 复制 `SideNavToken` 中存在的令牌的赋值，数值不变。PrimeNG 的 `Stages/PrimeNGNavMenuTokens.cs` 中对应的部分同样复制。

- [ ] **Step 5: 确认测试通过**

Run: Step 2 的命令。
Expected: 5 个测试全部通过。

- [ ] **Step 6: 对照外观**

在 Gallery 的 Menu 示例页临时并排放一个 `SideNav` 和一个 `Mode="Inline"` 的 `NavMenu`，用同一棵树，在三套设计语言、浅色与深色下逐一比较。记录“无差异”或具体差异。比较完撤销这处临时改动。

- [ ] **Step 7: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/SideNav --path src/AtomUI.Desktop.Controls/Nav` 和 `git diff --check`
提交主题：`feat(Controls): add SideNav with in-place expansion`

---

### Task 3: `SideNav` 的选中与项激活

**Files:**
- Create: `src/AtomUI.Desktop.Controls/Nav/NavSelectionState.cs`、`Nav/NavEventArgs.cs`、`SideNav/SideNavActivation.cs`
- Modify: `src/AtomUI.Desktop.Controls/SideNav/SideNav.cs`、`SideNavItem.cs`、`SideNavItemHeader.cs` 及主题
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/nav-split/SideNavSelectionTests.cs`

**Interfaces:**
- Consumes: 任务 2 的 `SideNav`、`SideNavItem`、`NavExpansionState`、`NavSplitHost`。
- Produces:
  - `SideNav.SelectedItem`（`INavNode?`，双向绑定）、`SideNav.DefaultSelectedPath`（`TreeNodePath?`）。
  - 路由事件 `SideNav.NodeSelected`（`NavNodeSelectedEventArgs`，属性 `Node`）、`SideNav.ItemClick`（`NavItemClickEventArgs`，属性 `Node`）。
  - 伪类：`SideNavItem` 上的 `:selected`、`:selected-path`。
  - `internal sealed class NavSelectionState`：`INavNode? Selected`、`bool IsSelected(INavNode)`、`bool IsInSelectedPath(INavNode)`、`bool Set(INavNode?)`（值变化时返回真）。
  - `internal sealed class SideNavActivation`：`void Begin(SideNavItem, IPointer)`、`void Commit(INavNode node)`、`void Cancel()`。`Commit` 以节点为参数，键盘激活和弹出层回传都直接调用它。

- [ ] **Step 1: 写失败的测试**

```csharp
// 临时验证，功能完成后删除
[AvaloniaFact]
public void PressAloneDoesNotSelect()
{
    var (t, nav, window) = Shown();
    NavSplitHost.Press(window, NavSplitHost.ItemFor(nav, t.A));
    nav.SelectedItem.ShouldBeNull();
}

[AvaloniaFact]
public void LeafActivationRunsInContractOrder()
{
    var (t, nav, window) = Shown();
    var log = new List<string>();
    t.A.Command = new RelayCommand(() => log.Add("command"));
    nav.NodeSelected += (_, e) => log.Add($"selected:{ReferenceEquals(nav.SelectedItem, e.Node)}");
    nav.ItemClick += (_, _) => log.Add("click");

    NavSplitHost.Click(window, NavSplitHost.ItemFor(nav, t.A));

    log.ShouldBe(["selected:True", "command", "click"]);
    NavSplitHost.ItemFor(nav, t.A).Classes.Contains(":selected").ShouldBeTrue();
}

[AvaloniaFact]
public void ActivatingParentDoesNotChangeSelection()
{
    var (t, nav, window) = Shown();
    nav.SelectedItem = t.A;
    NavSplitHost.Click(window, NavSplitHost.ItemFor(nav, t.B));
    nav.SelectedItem.ShouldBe(t.A);
}

// Review Focus 1
[AvaloniaFact]
public void SelectingUnrealizedDeepNodeMarksAncestorsNow()
{
    var (t, nav, _) = Shown();
    nav.SelectedItem = t.B2a;

    NavSplitHost.ItemFor(nav, t.B).Classes.Contains(":selected-path").ShouldBeTrue();
    nav.IsNodeExpanded(t.B).ShouldBeFalse();

    nav.SetNodeExpanded(t.B, true);
    nav.SetNodeExpanded(t.B2, true);
    NavSplitHost.ItemFor(nav, t.B2a).Classes.Contains(":selected").ShouldBeTrue();
}

// Review Focus 2
[AvaloniaFact]
public void RemovingAncestorOfSelectionClearsItAndItsExpansion()
{
    var (t, nav, _) = Shown();
    nav.SetNodeExpanded(t.B, true);
    nav.SelectedItem = t.B1;

    t.Roots.Remove(t.B);

    nav.SelectedItem.ShouldBeNull();
    nav.IsNodeExpanded(t.B).ShouldBeFalse();
}

// Review Focus 3
[AvaloniaFact]
public void ReselectingInsideNodeSelectedStopsTheOriginalActivation()
{
    var (t, nav, window) = Shown();
    var commandRan = false;
    var clicked = false;
    t.A.Command = new RelayCommand(() => commandRan = true);
    nav.ItemClick += (_, e) => clicked |= ReferenceEquals(e.Node, t.A);
    nav.NodeSelected += (_, e) => { if (ReferenceEquals(e.Node, t.A)) nav.SelectedItem = t.C1; };

    NavSplitHost.Click(window, NavSplitHost.ItemFor(nav, t.A));

    nav.SelectedItem.ShouldBe(t.C1);
    commandRan.ShouldBeFalse();
    clicked.ShouldBeFalse();
}

[AvaloniaFact]
public void NodeOwnedBySideNavCannotJoinASecondControl()
{
    var (t, nav, _) = Shown();
    var other = new SideNav();
    Should.Throw<InvalidOperationException>(() => other.Items.Add(t.A));
}

[AvaloniaFact]
public void DefaultSelectedPathSelectsOnLoad()
{
    var t = NavSplitHost.Tree();
    var nav = new SideNav { ItemsSource = t.Roots, DefaultSelectedPath = t.PathTo(t.C1) };
    NavSplitHost.Show(nav);
    nav.SelectedItem.ShouldBe(t.C1);
}
```

`Shown()` 是测试类里的私有辅助：建树、建 `IsMotionEnabled = false` 的 `SideNav`、显示窗口，返回三元组。任务 4 和任务 6 的测试类各写一个相同的辅助，任务 7 的版本创建 `TopNav`。`RelayCommand` 用测试工程里已有的任意 `ICommand` 实现，没有就在测试类里写一个三行的。最后一个测试断言的异常类型以现有 `EnsureCanAttachStructuralOwner` 实际抛出的类型为准。

- [ ] **Step 2: 确认测试失败**

Run: `dotnet test tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj --filter "FullyQualifiedName~SideNavSelectionTests"`
Expected: 编译失败，`SelectedItem` 未定义。

- [ ] **Step 3: 实现选中状态与激活事务**

要点：
- 行为契约照搬 `docs/controls/desktop/navigation/nav-menu/item-activation-design.md`，只取其中 `Inline` 模式的部分。合法释放的判据是释放点命中按下项标题的视觉子树。
- 选中状态只存在 `NavSelectionState` 里，容器在准备阶段读取。给 `SelectedItem` 赋值时不展开任何分支，不生成任何容器。
- 条目集合变化后，如果选中节点已不在树中，把 `SelectedItem` 置为 `null`，并调用 `NavExpansionState.Prune`。
- 重入保护：派发 `NodeSelected` 之后检查 `SelectedItem` 是否仍是本次节点，不是就停止。
- 可参考 `NavMenuSelectionCoordinator` 和 `NavMenuInteractionHandlerBase` 的指针部分，但不搬运其中按模式分支的代码。

- [ ] **Step 4: 确认测试通过**

Run: Step 2 的命令。
Expected: 8 个测试全部通过。

- [ ] **Step 5: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/SideNav --path src/AtomUI.Desktop.Controls/Nav` 和 `git diff --check`
提交主题：`feat(Controls): add selection and item activation to SideNav`

---

### Task 4: `SideNav` 的键盘、自动化与语义部件

**Files:**
- Create: `src/AtomUI.Desktop.Controls/SideNav/SideNavKeyboardNavigator.cs`、`SideNav.SemanticParts.cs`
- Modify: `src/AtomUI.Desktop.Controls/SideNav/SideNav.cs`、`SideNavItemHeader.cs` 及主题
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/nav-split/SideNavKeyboardTests.cs`

**Interfaces:**
- Consumes: 任务 3 的 `SideNavActivation.Commit`、`SideNav.SelectedItem`。
- Produces:
  - `internal sealed class SideNavKeyboardNavigator`：`bool HandleKey(Key key)`、`SideNavItem? ActiveItem`。
  - 伪类：`SideNavItem` 上的 `:keyboard-active`。
  - 语义部件键：`item`、`itemIcon`、`itemContent`、`itemTitle`、`list`、`subMenu.item`、`subMenu.itemIcon`、`subMenu.itemContent`、`subMenu.itemTitle`、`subMenu.list`。`popup.root` 在任务 6 添加。

- [ ] **Step 1: 写失败的测试**

```csharp
// 临时验证，功能完成后删除
[AvaloniaFact]
public void ArrowsWalkVisibleItemsAndExpandCollapse()
{
    var (t, nav, window) = Shown();
    nav.Focus();

    NavSplitHost.Key(window, PhysicalKey.ArrowDown);   // A
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);   // B
    Active(nav).ShouldBe(t.B);

    NavSplitHost.Key(window, PhysicalKey.ArrowRight);  // 展开 B
    nav.IsNodeExpanded(t.B).ShouldBeTrue();
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);   // B1
    Active(nav).ShouldBe(t.B1);

    NavSplitHost.Key(window, PhysicalKey.ArrowLeft);   // 回到父项 B
    Active(nav).ShouldBe(t.B);
    NavSplitHost.Key(window, PhysicalKey.ArrowLeft);   // 收起 B
    nav.IsNodeExpanded(t.B).ShouldBeFalse();
}

[AvaloniaFact]
public void EnterActivatesLeafAndTogglesParent()
{
    var (t, nav, window) = Shown();
    nav.Focus();
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);
    NavSplitHost.Key(window, PhysicalKey.Enter);
    nav.SelectedItem.ShouldBe(t.A);

    NavSplitHost.Key(window, PhysicalKey.ArrowDown);
    NavSplitHost.Key(window, PhysicalKey.Space);
    nav.IsNodeExpanded(t.B).ShouldBeTrue();
    nav.SelectedItem.ShouldBe(t.A);
}

[AvaloniaFact]
public void HomeEndAndDisabledItems()
{
    var (t, nav, window) = Shown();
    t.A.IsEnabled = false;
    nav.Focus();
    NavSplitHost.Key(window, PhysicalKey.Home);
    Active(nav).ShouldBe(t.B);
    NavSplitHost.Key(window, PhysicalKey.End);
    Active(nav).ShouldBe(t.C);
}

[AvaloniaFact]
public void SideNavIsOneTabStopAndNotAMenu()
{
    var (_, nav, _) = Shown();
    KeyboardNavigation.GetTabNavigation(nav).ShouldBe(KeyboardNavigationMode.Once);
    AutomationProperties.GetControlTypeOverride(nav).ShouldBe(AutomationControlType.List);
}
```

`Active(nav)` 返回带 `:keyboard-active` 伪类的那个项容器的 `DataContext`。

- [ ] **Step 2: 确认测试失败**

Run: `dotnet test tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj --filter "FullyQualifiedName~SideNavKeyboardTests"`
Expected: 4 个测试失败。

- [ ] **Step 3: 实现键盘导航**

按键表：上、下在全部可见项之间移动并跳过禁用项；右展开父项；左在已展开的父项上收起，否则移到父项；回车和空格调用 `SideNavActivation.Commit`；Home、End 跳到首尾可用项；Esc 不处理。键盘焦点外框沿用 `NavMenu` 的 `ManagedFocusOutline` 做法。

- [ ] **Step 4: 设置自动化类型并声明语义部件**

`AutomationControlType.List`。带子项的项提供展开与收起的自动化模式。语义部件从 `NavMenu.SemanticParts.cs` 迁移上面列出的键，路由改成 `SideNav` 的模板结构。

- [ ] **Step 5: 确认测试通过并构建 Gallery**

Run: Step 2 的命令，然后 `dotnet build controlgallery/AtomUIGallery/AtomUIGallery.csproj`
Expected: 4 个测试通过；构建 0 error，语义部件生成器没有路由未命中的诊断。

- [ ] **Step 6: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/SideNav` 和 `git diff --check`
提交主题：`feat(Controls): add keyboard navigation and semantic parts to SideNav`

---

### Task 5: `NavFlyout`，`MenuFlyout` 的导航外观

**Files:**
- Create: `src/AtomUI.Desktop.Controls/Nav/Flyout/NavFlyout.cs`、`NavFlyoutPresenter.cs`、`NavFlyoutItem.cs`、`NavFlyoutToken.cs`、`Themes/NavFlyoutPresenterTheme.axaml`、`Themes/NavFlyoutItemTheme.axaml`
- Create: 三套设计语言的 `Nav/NavFlyoutTokenRule.cs`

`NavFlyout` 是内部类型，测试工程访问不到，所以本任务没有独立测试。它的行为由任务 6 的折叠态测试和任务 7 的 `TopNav` 测试覆盖。本任务的验收是构建通过，并且不改动 `Menu/` 与 `Flyouts/` 下的任何现有文件。

**Interfaces:**
- Consumes: `INavNode`、`NavGroup`、`NavDivider`、`NavSelectionState`。
- Produces:
  - `internal sealed class NavFlyout : MenuFlyout`，属性 `INavNode? OwnerNode`（显示它的子条目）、`NavSelectionState? Selection`、`bool IsDarkStyle`；事件 `EventHandler<NavFlyoutItemInvokedEventArgs>? ItemInvoked`，参数带 `INavNode Node`，只对叶子节点派发。
  - `internal sealed class NavFlyoutPresenter : MenuFlyoutPresenter`。
  - `internal sealed class NavFlyoutItem : MenuItem`，`DataContext` 是它的 `INavNode`，伪类 `:selected`、`:selected-path`。
  - `NavFlyoutToken`：从 `NavMenuToken` 迁入 `MenuPopupBg`、`DarkMenuPopupBg`、`MenuPopupContentPadding`、`MenuPopupMinWidth`、`MenuPopupMaxWidth`、`MenuPopupMaxHeight`、`MenuPopupShadows`、`TopLevelItemPopupMarginToAnchor`、`SubMenuItemBorderRadius`，以及弹出层内的项用到的颜色和尺寸令牌。

- [ ] **Step 1: 实现适配**

`NavFlyoutPresenter` 重写容器创建与准备：`INavNode` 生成 `NavFlyoutItem`，`NavGroup` 生成 `MenuItemGroup`，`NavDivider` 生成 `MenuSeparator`。`NavFlyoutItem` 对自己的子条目做同样的映射。节点的 `Header`、`HeaderTemplate`、`Icon`、`IsEnabled`、`IsDanger` 映射到 `MenuItem` 的同名属性。不为节点创建 `IMenuItemData` 包装对象。

- [ ] **Step 2: 实现选中路径高亮与点击回传**

容器准备时从 `Selection` 读出 `:selected` 和 `:selected-path`。订阅 `MenuFlyoutPresenter` 已有的菜单项点击事件，点到叶子节点时派发 `ItemInvoked`。`NavFlyout` 自己不改写选择，不执行节点命令，这两件事由拥有它的控件按激活事务的顺序完成。

- [ ] **Step 3: 写导航外观主题与令牌规则**

外观取自 `NavMenuItemTheme.axaml` 中 `^[Mode=Horizontal],^[Mode=Vertical]` 对弹出框的设置，以及 `VerticalNavMenuItemHeaderTheme.axaml` 中非顶层项的样式。通过 `MenuFlyout.FlyoutPresenterTheme` 和 `ItemContainerTheme` 应用，不修改默认的 `MenuFlyoutPresenter` 与 `MenuItem` 主题。三套设计语言的规则从各自的 `NavMenuTokenRule` 复制对应赋值。

- [ ] **Step 4: 构建并确认没有碰现有菜单**

Run: `dotnet build src/AtomUI.Desktop.Controls/AtomUI.Desktop.Controls.csproj`，然后 `git status --short src/AtomUI.Desktop.Controls/Menu src/AtomUI.Desktop.Controls/Flyouts`
Expected: 构建 0 error；第二条命令无输出。

- [ ] **Step 5: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Nav` 和 `git diff --check`
提交主题：`feat(Controls): add a navigation appearance for MenuFlyout`

如果 Step 1 发现 `MenuFlyoutPresenter` 或 `MenuItem` 的容器创建无法在子类中重写，停止实施并向用户说明需要改动 `Menu` 家族的哪些成员，不要自行修改。

---

### Task 6: `SideNav` 的折叠态

**Files:**
- Modify: `src/AtomUI.Desktop.Controls/SideNav/SideNav.cs`、`SideNav.SemanticParts.cs`、`SideNavItem.cs`、`SideNavItemHeader.cs`、`SideNavGroupItem.cs`、`SideNavKeyboardNavigator.cs` 及主题
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/nav-split/SideNavCollapsedTests.cs`

**Interfaces:**
- Consumes: 任务 5 的 `NavFlyout`、`NavFlyout.ItemInvoked`；任务 3 的 `SideNavActivation.Commit`。
- Produces:
  - `SideNav.IsCollapsed`（bool）、`SideNav.IsCollapsedTooltipEnabled`（bool，默认真）、`SideNav.IsPopupPinnedOpen`（bool）。
  - 伪类：`SideNav` 上的 `:collapsed`。
  - 语义部件键 `popup.root`。
  - 测试辅助追加到 `NavSplitHost`：`IReadOnlyList<Control> OpenFlyoutItems(Window)`，返回当前打开的最深一层弹出菜单的项容器。

- [ ] **Step 1: 写失败的测试**

```csharp
// 临时验证，功能完成后删除
[AvaloniaFact]
public void CollapseKeepsContainersAndExpansion()
{
    var (t, nav, _) = Shown();
    nav.SetNodeExpanded(t.B, true);
    var before = NavSplitHost.ItemFor(nav, t.B);

    nav.IsCollapsed = true;
    nav.Classes.Contains(":collapsed").ShouldBeTrue();
    NavSplitHost.ItemFor(nav, t.B).ShouldBeSameAs(before);
    NavSplitHost.ItemFor(nav, t.B1).IsEffectivelyVisible.ShouldBeFalse();

    nav.IsCollapsed = false;
    nav.IsNodeExpanded(t.B).ShouldBeTrue();
    NavSplitHost.ItemFor(nav, t.B1).IsEffectivelyVisible.ShouldBeTrue();
}

[AvaloniaFact]
public void CollapsedParentOpensCascadingFlyoutAndSelectsThroughIt()
{
    var (t, nav, window) = Shown();
    nav.IsCollapsed = true;
    nav.SelectedItem = t.B2a;
    nav.Focus();
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);   // A
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);   // B
    NavSplitHost.Key(window, PhysicalKey.ArrowRight);  // 打开 B 的弹出层

    var level1 = NavSplitHost.OpenFlyoutItems(window);
    level1.Select(i => i.DataContext).ShouldBe([t.B1, t.B2]);
    level1[1].Classes.Contains(":selected-path").ShouldBeTrue();

    var log = new List<string>();
    t.B1.Command = new RelayCommand(() => log.Add("command"));
    nav.NodeSelected += (_, _) => log.Add("selected");
    nav.ItemClick += (_, _) => log.Add("click");
    NavSplitHost.Key(window, PhysicalKey.Enter);       // 焦点在 B1 上

    nav.SelectedItem.ShouldBe(t.B1);
    log.ShouldBe(["selected", "command", "click"]);
    NavSplitHost.OpenFlyoutItems(window).ShouldBeEmpty();
}

[AvaloniaFact]
public void CollapsedLeafShowsTooltipAndOpensNoFlyout()
{
    var (t, nav, window) = Shown();
    nav.IsCollapsed = true;
    var a = NavSplitHost.ItemFor(nav, t.A);
    ToolTip.GetTip(a.GetVisualDescendants().OfType<Control>().First(c => c.Name == "PART_Header"))
           .ShouldBe(t.A.Header);
    nav.Focus();
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);
    NavSplitHost.Key(window, PhysicalKey.ArrowRight);
    NavSplitHost.OpenFlyoutItems(window).ShouldBeEmpty();
}

// Review Focus 4
[AvaloniaFact]
public void ExpandingWhileFlyoutIsOpenClosesItAndKeepsContainers()
{
    var (t, nav, window) = Shown();
    nav.IsCollapsed = true;
    var before = NavSplitHost.ItemFor(nav, t.B);
    nav.Focus();
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);
    NavSplitHost.Key(window, PhysicalKey.ArrowRight);
    NavSplitHost.OpenFlyoutItems(window).ShouldNotBeEmpty();

    nav.IsCollapsed = false;
    Dispatcher.UIThread.RunJobs();

    NavSplitHost.OpenFlyoutItems(window).ShouldBeEmpty();
    nav.IsKeyboardFocusWithin.ShouldBeTrue();
    NavSplitHost.ItemFor(nav, t.B).ShouldBeSameAs(before);
}

// Review Focus 5
[AvaloniaFact]
public void DetachAndReattachKeepsStateAndLeavesNoOpenFlyout()
{
    var (t, nav, window) = Shown();
    nav.SetNodeExpanded(t.C, true);
    nav.SelectedItem = t.C1;
    nav.IsCollapsed = true;
    nav.Focus();
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);
    NavSplitHost.Key(window, PhysicalKey.ArrowRight);

    window.Content = null;
    Dispatcher.UIThread.RunJobs();
    NavSplitHost.OpenFlyoutItems(window).ShouldBeEmpty();

    window.Content = nav;
    nav.IsCollapsed = false;
    Dispatcher.UIThread.RunJobs();
    nav.SelectedItem.ShouldBe(t.C1);
    nav.IsNodeExpanded(t.C).ShouldBeTrue();
}
```

测试中的 `ToolTip` 指 `AtomUI.Desktop.Controls.ToolTip`。

- [ ] **Step 2: 确认测试失败**

Run: `dotnet test tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj --filter "FullyQualifiedName~SideNavCollapsedTests"`
Expected: 编译失败，`IsCollapsed` 未定义。

- [ ] **Step 3: 实现折叠样式**

`IsCollapsed` 只切换伪类和标题的显示方式：标题只显示图标，顶层项的子项视口隐藏，分组标题按现有折叠外观显示。不重建容器，不改写 `NavExpansionState`，不改写任何宽度属性。折叠外观取自现有主题中 `IsInlineCollapsed` 对应的样式。

- [ ] **Step 4: 接入 `FlyoutHost` 与 `NavFlyout`**

顶层项在折叠态下通过 `FlyoutHost` 悬停触发，向右侧打开 `NavFlyout`。`NavFlyout` 在首次打开时创建，不在容器生成时创建。`OwnerNode` 是该项的节点，`Selection` 是 `SideNav` 的选中状态，`IsDarkStyle` 跟随 `SideNav`。`ItemInvoked` 到达时调用 `SideNavActivation.Commit(node)`，保证事件顺序与展开态一致。`IsCollapsed` 变为假或控件从可视树分离时关闭弹出层。`IsPopupPinnedOpen` 转发给 `FlyoutHost` 的同名属性。

- [ ] **Step 5: 折叠态的键盘与提示**

右键、回车、空格在带子项的顶层项上打开弹出层并把焦点交给菜单。弹出层内的按键由 `Menu` 家族处理。Esc 关闭弹出层后焦点回到该顶层项。无子项的顶层项在标题上设置 `ToolTip.Tip`，内容是节点的 `Tooltip`，没有则用 `Header`；`IsCollapsedTooltipEnabled` 为假或节点的 `IsTooltipEnabled` 为假时不设置。

- [ ] **Step 6: 声明 `popup.root` 语义部件**

按 `semantic-parts.md` 第 9.2 节独立宿主弹层的方式声明：`CrossVisualRoot=true`、`RuntimeCreated=true`、以 `>>` 开头的 `SelectorRoute`。

- [ ] **Step 7: 确认测试通过**

Run: Step 2 的命令。
Expected: 5 个测试全部通过。

- [ ] **Step 8: 人工验收悬停体验**

在 Gallery 的 Menu 示例页临时放一个折叠的 `SideNav` 和一个 `IsInlineCollapsed` 的 `NavMenu`。检查三项并记录结果：指针从顶层项移入弹出层时弹出层不闪断；二级菜单的级联方向和间距与现有一致；三套设计语言浅色与深色下的弹出层外观与现有一致。验收完撤销临时改动。

- [ ] **Step 9: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/SideNav --path src/AtomUI.Desktop.Controls/Nav` 和 `git diff --check`
提交主题：`feat(Controls): add the collapsed state to SideNav`

---

### Task 7: `TopNav`

**Files:**
- Create: `src/AtomUI.Desktop.Controls/TopNav/` 下的全部文件
- Create: 三套设计语言的 `TopNav/TopNavTokenRule.cs`
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/nav-split/TopNavTests.cs`

**Interfaces:**
- Consumes: 任务 1 的条目模型；任务 3 的 `NavSelectionState`、`NavEventArgs`；任务 5 的 `NavFlyout`。不引用 `SideNav/` 下的任何类型。
- Produces:
  - `public class TopNav : ItemsControl, IMotionAwareControl`，属性 `SelectedItem`（`INavNode?`）、`DefaultSelectedPath`、`IsDarkStyle`、`IsMotionEnabled`、`IsPopupPinnedOpen`；事件 `NodeSelected`、`ItemClick`。
  - `internal sealed class TopNavItem : TemplatedControl`，`DataContext` 是它的 `INavNode`，标题部件名 `PART_Header`。
  - 伪类：`TopNavItem` 上的 `:selected`、`:selected-path`、`:keyboard-active`、`:open`；`TopNav` 上的 `:dark`、`:light`。
  - `TopNavToken`：从 `NavMenuToken` 复制 `Horizontal` 模式顶层项用到的令牌，包括 `ActiveBarHeight`、`ActiveBarScaleX`、`HorizontalItemHoverColor`。

- [ ] **Step 1: 写失败的测试**

```csharp
// 临时验证，功能完成后删除
[AvaloniaFact]
public void TopLevelItemsLayOutInARowAndRealizeNoChildren()
{
    var (t, nav, _) = Shown();
    var a = NavSplitHost.ItemFor(nav, t.A);
    var b = NavSplitHost.ItemFor(nav, t.B);
    b.Bounds.Left.ShouldBeGreaterThanOrEqualTo(a.Bounds.Right);
    b.Bounds.Top.ShouldBe(a.Bounds.Top);
    nav.GetVisualDescendants().OfType<Control>().Any(c => c.DataContext == t.B1).ShouldBeFalse();
}

[AvaloniaFact]
public void LeafActivationSelectsInContractOrder()
{
    var (t, nav, window) = Shown();
    var log = new List<string>();
    t.A.Command = new RelayCommand(() => log.Add("command"));
    nav.NodeSelected += (_, _) => log.Add("selected");
    nav.ItemClick += (_, _) => log.Add("click");

    NavSplitHost.Click(window, NavSplitHost.ItemFor(nav, t.A));

    nav.SelectedItem.ShouldBe(t.A);
    log.ShouldBe(["selected", "command", "click"]);
}

[AvaloniaFact]
public void DescendantSelectionMarksTheTopLevelItem()
{
    var (t, nav, _) = Shown();
    nav.SelectedItem = t.B2a;
    NavSplitHost.ItemFor(nav, t.B).Classes.Contains(":selected-path").ShouldBeTrue();
    NavSplitHost.ItemFor(nav, t.B).Classes.Contains(":selected").ShouldBeFalse();
}

[AvaloniaFact]
public void KeyboardOpensFlyoutBelowAndSelectsThroughIt()
{
    var (t, nav, window) = Shown();
    nav.Focus();
    NavSplitHost.Key(window, PhysicalKey.ArrowRight);  // A
    NavSplitHost.Key(window, PhysicalKey.ArrowRight);  // B
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);   // 打开 B 的弹出层

    NavSplitHost.OpenFlyoutItems(window).Select(i => i.DataContext).ShouldBe([t.B1, t.B2]);
    NavSplitHost.ItemFor(nav, t.B).Classes.Contains(":open").ShouldBeTrue();

    NavSplitHost.Key(window, PhysicalKey.Enter);
    nav.SelectedItem.ShouldBe(t.B1);
    NavSplitHost.OpenFlyoutItems(window).ShouldBeEmpty();
}

[AvaloniaFact]
public void EscapeClosesFlyoutAndReturnsFocus()
{
    var (t, nav, window) = Shown();
    nav.Focus();
    NavSplitHost.Key(window, PhysicalKey.ArrowRight);
    NavSplitHost.Key(window, PhysicalKey.ArrowRight);
    NavSplitHost.Key(window, PhysicalKey.ArrowDown);
    NavSplitHost.Key(window, PhysicalKey.Escape);

    NavSplitHost.OpenFlyoutItems(window).ShouldBeEmpty();
    nav.IsKeyboardFocusWithin.ShouldBeTrue();
    NavSplitHost.ItemFor(nav, t.B).Classes.Contains(":keyboard-active").ShouldBeTrue();
}
```

`NavSplitHost.ItemFor` 需要同时认得 `TopNavItem`：按“`DataContext` 是该节点且类型名以 `NavItem` 结尾”查找。

- [ ] **Step 2: 确认测试失败**

Run: `dotnet test tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj --filter "FullyQualifiedName~TopNavTests"`
Expected: 编译失败，`TopNav` 未定义。

- [ ] **Step 3: 实现 `TopNav`**

要点：
- 只为根条目生成 `TopNavItem`。分组在顶层不支持，分割线生成竖向分割线容器。
- 标题与指示条取自 `HorizontalNavMenuItemHeader` 及其主题。
- 带子项的顶层项经 `FlyoutHost` 悬停触发，在下方打开 `NavFlyout`，最小宽度不小于该顶层项的宽度。弹出层首次打开时创建。
- 指针激活沿用按下与释放的事务。带子项的顶层项被点击时只打开弹出层，不改写选择。
- 键盘：左、右在顶层项之间移动；下、回车、空格在带子项的项上打开弹出层并把焦点交给菜单；回车和空格在叶子项上激活；Esc 关闭弹出层并把焦点还给顶层项。
- 自动化类型为 `AutomationControlType.List`。整个控件是一个 Tab 停靠点。
- 不做溢出折叠。
- 激活事务在 `TopNav` 内单独实现，不抽出与 `SideNav` 共用的基类或辅助类。

- [ ] **Step 4: 写令牌规则、语义部件并确认测试通过**

语义部件键：`item`、`itemIcon`、`itemContent`、`itemTitle`、`list`、`popup.root`。
Run: Step 2 的命令，然后 `dotnet build controlgallery/AtomUIGallery/AtomUIGallery.csproj`
Expected: 5 个测试通过；构建 0 error。

- [ ] **Step 5: 对照外观**

在 Gallery 的 Menu 示例页临时并排放一个 `TopNav` 和一个 `Mode="Horizontal"` 的 `NavMenu`，在三套设计语言、浅色与深色下比较顶层项、指示条和弹出层。记录结果后撤销临时改动。

- [ ] **Step 6: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/TopNav --path src/AtomUI.Desktop.Controls/Nav` 和 `git diff --check`
提交主题：`feat(Controls): add TopNav`

---

### Task 8: Gallery 示例页迁移

**Files:**
- Modify: `controlgallery/AtomUIGallery/ShowCases/Navigation/Menu/Views/MenuShowCase.axaml`、`MenuShowCase.axaml.cs`、`ViewModels/MenuViewModel.cs`
- Modify: `controlgallery/AtomUIGallery/ShowCases/Navigation/Menu/Localization/*.xlf`、`MenuShowCaseLangResourceKind.cs`

**Interfaces:**
- Consumes: `SideNav`、`TopNav` 的公开 API。

先读 `docs/gallery/authoring/gallery-showcase-design-pattern.md`。

- [ ] **Step 1: 逐个替换示例**

`Mode="Inline"` 的 10 处换成 `SideNav`，`IsInlineCollapsed` 换成 `IsCollapsed`。`Mode="Horizontal"` 的 2 处换成 `TopNav`。`Mode="Vertical"` 的 3 处删除，连同它们的标题、说明文字和本地化键。演示折叠的示例把 `SideNav` 放进 `atom:SplitView`，由 `SplitView` 的 `IsPaneOpen` 驱动 `IsCollapsed`，展示宽度由容器负责的用法。

- [ ] **Step 2: 构建并人工走查**

Run: `dotnet build controlgallery/AtomUIGallery/AtomUIGallery.csproj`，然后启动 Gallery 打开该示例页。
Expected: 构建 0 error；每个示例可操作，语义部件预览能钉住并高亮弹出层。

- [ ] **Step 3: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path controlgallery/AtomUIGallery/ShowCases/Navigation/Menu` 和 `git diff --check`
提交主题：`docs(Gallery): show SideNav and TopNav in the menu showcase`

---

### Task 9: GalleryBase 外壳迁移

**Files:**
- Modify: `src/AtomUI.Toolkits.GalleryBase/Shell/GalleryShellView.cs`
- Rename: `src/AtomUI.Toolkits.GalleryBase/Shell/IGallerySidebarNavMenuHost.cs` → `IGallerySidebarNavHost.cs`
- Modify: `src/AtomUI.Toolkits.GalleryBase/Navigation/GalleryNavigationMenuAdapter.cs`、`GalleryNavigationViewModel.cs`
- Modify: `controlgallery/AtomUIGallery/Workspace/Views/CaseNavigation.axaml`、`CaseNavigation.axaml.cs`
- Test: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/nav-split/ShellSidebarTests.cs`

**Interfaces:**
- Consumes: `SideNav.IsCollapsed`、`SideNav.SelectedItem`。
- Produces: `IGallerySidebarNavHost`，成员 `SideNav? SidebarNav`。外壳的侧栏宽度由外壳自己持有：展开宽度是 `configuration.Shell.SidebarWidth`，折叠宽度是 `SideNavToken` 的 `InlineCollapsedWidth` 令牌值。

- [ ] **Step 1: 写失败的测试**

```csharp
// 临时验证，功能完成后删除
[AvaloniaFact]
public void ShellOwnsSidebarWidthAndDrivesCollapse()
{
    var (shell, nav) = CreateShellWithSidebar(sidebarWidth: 260);

    nav.IsSet(Layoutable.WidthProperty).ShouldBeFalse();
    SidebarOf(shell).Bounds.Width.ShouldBe(260);

    SetShellWidth(shell, 600);                 // 低于响应式折叠阈值
    nav.IsCollapsed.ShouldBeTrue();
    SidebarOf(shell).Bounds.Width.ShouldBeLessThan(260);
    nav.IsSet(Layoutable.WidthProperty).ShouldBeFalse();
}
```

`CreateShellWithSidebar`、`SidebarOf`、`SetShellWidth` 参照同目录上一级 `Shell/` 下现有测试构造外壳的方式编写。响应式阈值取 `GalleryShellView` 中现有的值。

- [ ] **Step 2: 确认测试失败**

Run: `dotnet test tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj --filter "FullyQualifiedName~ShellSidebarTests"`
Expected: 编译失败，`IGallerySidebarNavHost` 未定义。

- [ ] **Step 3: 反转宽度归属**

删除“侧栏宽度绑定到菜单宽度”和“给菜单设置宽度”的两处代码。侧栏改为放在 `atom:SplitView` 的面板里，`DisplayMode` 用 `CompactInline`，`OpenPaneLength` 和 `CompactPaneLength` 取上面两个宽度。外壳的响应式逻辑改为设置 `SplitView.IsPaneOpen`，`SideNav.IsCollapsed` 绑定到它的取反。`UpdatePresentation` 里对 `Mode` 和 `IsInlineCollapsed` 的判断改为读 `IsCollapsed`。

- [ ] **Step 4: 确认测试通过，并跑外壳现有测试**

Run: `dotnet test tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj --filter "FullyQualifiedName~Shell"`
Expected: 新测试和 `Shell/` 下的现有测试全部通过。

- [ ] **Step 5: 人工验收开合动画**

启动 Gallery，反复展开和收起侧栏，开合三层内联子菜单。与迁移前相比不应更卡顿。`docs/developments/progress/2026-10-28-nav-menu-layout-motion-investigation.md` 记录了这条路径在 Wayland 上的历史问题，有 Linux 环境时在 Wayland 下复查一次，没有就在交付记录中写明未复查。

- [ ] **Step 6: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Toolkits.GalleryBase --path controlgallery/AtomUIGallery/Workspace` 和 `git diff --check`
提交主题：`refactor(GalleryBase): let the shell own the sidebar width`

---

### Task 10: 性能套件迁移

**Files:**
- Move: `tools/performances/AtomUI.Performance/Suites/NavMenu/` → `Suites/SideNav/`
- Modify: `tools/performances/AtomUI.Performance/Program.cs`、`Core/PerfOptions.cs`、`Core/MarkdownRenderer.cs`、`Suites/Icon/*.cs` 中对 NavMenu 的引用
- Modify: `tools/performances/AtomUI.GalleryPerformance/NativeMotionScenarios.cs`、`NativeMotionProbe.cs`
- Modify: `tools/performances/README.md`

**Interfaces:**
- Consumes: `SideNav`、`TopNav` 的公开 API，以及 `InternalsVisibleTo` 给 `AtomUI.Performance` 的内部类型。
- Produces: 命令行选项 `--suite sidenav`、`--verify-sidenav-states`，取代 `--suite navmenu`、`--verify-navmenu-states`。

- [ ] **Step 1: 迁移场景与状态校验**

`Inline` 场景改用 `SideNav`。弹出场景改为折叠的 `SideNav` 打开 `NavFlyout`，保留“必须出现真实动画中间值”的断言。六项状态校验中，`VerifyNavMenuPopupTemplateState` 改为校验折叠态下 `NavFlyout` 首次打开才创建；`VerifyNavMenuInteractionSubscriptionsAreLazy` 改为校验 `SideNav` 附加后没有新增全局输入订阅；其余四项改名并改用新类型。`NativeMotionScenarios` 中驱动 `IsInlineCollapsed` 和 `IsSubMenuOpen` 的地方改用 `IsCollapsed` 和 `SetNodeExpanded`。

- [ ] **Step 2: 运行状态校验与基准**

Run: `tools/performances/README.md` 中改名后的 `--verify-sidenav-states` 命令，以及 `--suite sidenav --count 80` 基准命令。
Expected: 输出 `SideNav state verification passed.`；基准正常产出 Markdown 报告。把基准结果与 `Suites/NavMenu/Regression.md` 中的历史数值对比，记录差异，更新为 `Suites/SideNav/Regression.md`。

- [ ] **Step 3: 收尾与提交**

Run: `python3 scripts/verification/test.py run --scope iterate --path tools/performances` 和 `git diff --check`
提交主题：`test(Performance): move the NavMenu suite to SideNav`

---

### Task 11: 删除 `NavMenu`，更新文档，清理临时测试

**Files:**
- Delete: `src/AtomUI.Desktop.Controls/NavMenu/` 整个目录
- Delete: 三套设计语言的 `NavMenu/NavMenuTokenRule.cs`，以及 `PrimeNG/.../Stages/PrimeNGNavMenuTokens.cs`
- Modify: `tests/AtomUI.Generator.Tests/ThemeAssets/MigratedFamilyAnalyzerGateTests.cs`、`tests/AtomUI.DesignLanguages.Shadcn.Tests/TokenValues/ShadcnOverlayTests.cs`
- Delete: `docs/controls/desktop/navigation/nav-menu/`
- Create: `docs/controls/desktop/navigation/side-nav/{overview,implementation,item-activation-design,semantic-part,token,changelog}.md`、`docs/controls/desktop/navigation/top-nav/{overview,implementation,semantic-part,token,changelog}.md`
- Modify: `docs/controls/desktop/navigation/overview.md` 及其他引用 `NavMenu` 的控件文档
- Delete: `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/nav-split/`

- [ ] **Step 1: 确认没有残留引用后删除源码**

Run: `grep -rIl "NavMenu" src controlgallery tools --include='*.cs' --include='*.axaml' | grep -v "/NavMenu/\|/obj/\|/bin/\|GeneratedFiles"`
Expected: 只剩三套设计语言的 `NavMenuTokenRule.cs` 和 `PrimeNGNavMenuTokens.cs`。有其他输出就先迁移它们。然后删除上面列出的源码目录和文件。

- [ ] **Step 2: 更新两个常驻测试中的控件名单**

`MigratedFamilyAnalyzerGateTests.cs`：名单里的 `NavMenu`、`HorizontalNavMenuItemHeader`、`InlineNavMenuItemHeader` 换成新控件中实际注册了令牌归属的类型名，`ShouldNotContain` 的断言同样换成新的内部类型名。`ShadcnOverlayTests.cs` 第 326 行名单里的 `NavMenu` 换成 `NavFlyoutPresenter`。
Run: `dotnet test tests/AtomUI.Generator.Tests/AtomUI.Generator.Tests.csproj --filter "FullyQualifiedName~MigratedFamilyAnalyzerGateTests"` 和 `dotnet test tests/AtomUI.DesignLanguages.Shadcn.Tests/AtomUI.DesignLanguages.Shadcn.Tests.csproj --filter "FullyQualifiedName~ShadcnOverlayTests"`
Expected: 全部通过。

- [ ] **Step 3: 构建全部消费方**

Run: `dotnet build AtomUI.slnx`
Expected: 0 error。

- [ ] **Step 4: 写控件文档**

先读 `docs/engineering/contributing/control-documentation-guidelines.md`。新文档只描述最新设计状态。`side-nav/item-activation-design.md` 由原文档改写，去掉三种模式的表述。`side-nav/changelog.md` 和 `top-nav/changelog.md` 各记一条：由 `NavMenu` 拆分而来，并列出改名和删除的 API。其他控件文档中提到 `NavMenu` 的地方改为对应的新控件。`docs/developments/` 和 `docs/releases/` 下的历史记录不改。

- [ ] **Step 5: 删除临时测试**

删除 `tests/AtomUI.Toolkits.GalleryBase.Tests/Temporary/nav-split/` 整个目录。
Run: `git status --short tests`
Expected: 只有 Step 2 修改的两个文件。

- [ ] **Step 6: 验证最终工作树**

Run: `python3 scripts/verification/test.py plan`，按它列出的范围执行 `run --scope iterate --path ...`，路径包括 `src/AtomUI.Desktop.Controls/Nav`、`SideNav`、`TopNav`、`src/AtomUI.Toolkits.GalleryBase`、`src/DesignLanguages`。再运行 `git diff --check` 和 `grep -rIl "NavMenu" src controlgallery tools tests docs/controls | grep -v "/obj/\|/bin/\|GeneratedFiles"`。
Expected: 验证通过；最后一条命令无输出。

- [ ] **Step 7: 写交付记录并提交**

按 `docs/engineering/development/test-value-and-lifecycle.md` 第 8 节的格式写交付记录，列出每个任务的临时测试数量与结果、三次外观对照和两次人工验收的结论、临时测试已删除、最终模块验证的命令与结果，以及未完成的专项（例如 Wayland 复查、NativeAOT 发布验证）。
提交主题：`refactor(Controls)!: replace NavMenu with SideNav and TopNav`

---

## 方案中未进入本计划的内容

以下四项是方案的待定问题，本计划按默认处理，不含对应任务：`TopNav` 的溢出折叠、脱离 `SplitView` 时的折叠动画、`Vertical` 模式的替代、条目数据模型的简化。

# Window 从最大化切换全屏及退出恢复的修复方案

2026-12-21 · [AtomUI #580](https://github.com/AtomUI/AtomUI/issues/580) · 方案 A 已试验，未通过原生验收，已回退

> **实施结论**　Mutter 46.2 实际触发了第 5.3 节的反例。Weston 13 还暴露了另一种退出失败。按第 6.3 节撤回执行条件与相应的公开说明。以下保留原评审方案和判据，当前行为、后端对照及独立的标题栏宿主修复见[验收记录](../progress/2026-12-21-window-full-screen-toggle.md)。

## 1. 决策摘要

**允许支持全屏的窗口从最大化直接请求全屏。通过同一操作退出时，窗口应回到最大化。** 应用把 F11、Alt+Enter、菜单或内容区按钮接到现有的 `window.ToggleFullScreen()` 即可。快捷键归应用所有。

验收从一个位置和尺寸已知的普通窗口开始。窗口最大化后进入全屏，再退出全屏，最后点击还原。用户应先得到原来的最大化窗口，再得到原来的普通窗口。**只检查退出时的枚举值，会漏掉普通窗口位置或尺寸被覆盖的问题。**

| 决策 | 约束 |
|---|---|
| 操作 | 只改变平台支持全屏且当前为 `Maximized` 时的执行结果。公开方法和标题栏命令共用一次决策。 |
| 呈现 | 保留最大化时隐藏托管全屏按钮的明确约定。按钮请求显隐、标题栏模式和应用快捷键相互独立。 |
| 状态 | 复用 Avalonia `WindowState` 和每个窗口现有的恢复字段。一次调用最多向 Avalonia 写入一个目标状态。 |
| 平台 | Windows、macOS、X11、Wayland 采用同一策略。平台仍能拒绝请求，macOS 有 Owner 的窗口仍禁止进入。 |
| 兼容性 | 签名和主题契约不变。旧 XML 明确承诺最大化时无操作，须作为公开行为变更评审，不能按完全兼容的补丁直接放行。 |

## 2. 故障位置与证据

核对版本为 `v6.3.5`、`v6.4.0-preview.1`、Issue 指向的 `6c09f2f21` 及本地 `release/6.0` 的 `1bd49c40e`。四处都存在同一限制。`d4e3446b4e` 为按钮操作引入了这个条件，`a521941dba` 将该操作公开为 `ToggleFullScreen()` 并在 XML 中写明限制。它属于既有设计缺陷。

[Window.cs](../../../src/AtomUI.Desktop.Controls/Window/Window.cs) 的 `ToggleFullScreen` 和 `WindowCaptionButtonCommand.Execute` 都调用 `ExecuteCaptionButtonAction`。后者经 `CanExecuteCaptionButtonAction` 拒绝最大化请求，在写入 Avalonia 前就返回。命令的 `CanExecute` 也走同一判断。

[CaptionButtonGroup.cs](../../../src/AtomUI.Desktop.Controls/WindowTitleBar/CaptionButtonGroup.cs) 已按[按钮可见性矩阵](../../controls/desktop/window/window-title-bar/caption-button-configuration-design.md#41-effective-visibility-矩阵)独立隐藏最大化时的全屏按钮。[全屏标题栏契约](../../controls/desktop/window/window/full-screen-title-bar-design.md)要求公开方法退出时恢复进入前的状态。保留前一项呈现规则，同时解除操作层的限制，两个契约可以同时成立。

### 已完成的对照

在 macOS 上使用 .NET 10、Avalonia Headless 12.2.2、Ant Design 主题与已显示的 `AtomUI.Desktop.Controls.Window`。分别加载 6.3.5 NuGet 和工作区既有 6.4.0.0 Debug 程序集。每组都将 `IsFullScreenCaptionButtonVisible` 设为 false、true 各运行一次。第二次操作均调用公开方法。

| 初始状态 | 第一次操作 | 第一次之后 | 第二次之后 |
|---|---|---|---|
| Normal | 公开方法 | FullScreen | Normal |
| Maximized | 公开方法 | Maximized，未产生状态变更 | Maximized |
| Maximized | 直接赋值 FullScreen | FullScreen | Maximized |
| Maximized | 先赋值 Normal，再调用公开方法 | FullScreen | Normal |

另在工作区产物上用两个窗口交错运行。第一扇窗遍历四种标题栏模式、两种按钮显隐请求及 Maximized、Normal、Maximized 三次起点，第二扇窗取相反起点。**直接赋值进入、公开方法退出**的 24 轮全部按各自起点恢复。显式退出到 Normal 后再次往返仍恢复 Normal。有 Owner 的 macOS Headless 窗口经两种入口请求后均保持 Normal。

这组实验区分了执行条件、恢复逻辑和应用绕行的影响。没有运行修改后的代码，也未验证原生窗口几何、系统动画或窗口管理器的通知顺序。临时探针已清理。

## 3. 业界框架如何处理这项操作

| 参考 | 核实到的机制 | 对 AtomUI 的约束 |
|---|---|---|
| [Qt 6 QWindow](https://doc.qt.io/qt-6/qwindow.html#setWindowStates) | 可组合窗口状态。Qt 的 QWidget 测试断言全屏与最大化共存时显示全屏，清除全屏位后重新显示最大化。Windows 实现另存普通窗口几何。 | 保留恢复目标，并检查再次还原的几何。Avalonia 使用单值枚举，沿用本地恢复字段即可。Qt 的组合状态测试不代表任意调用 `showFullScreen()` 都自动保存最大化。 |
| [JavaFX 25 Stage](https://openjfx.io/javadoc/25/javafx.graphics/javafx/stage/Stage.html#fullScreenProperty()) | 同时请求多个模式时，全屏的优先级高于最大化，最小化的优先级又高于全屏。 | 最大化与全屏可以表达不同意图。AtomUI 仅采用保留最大化意图这一点，维持自己的最小化规则。 |
| [Windows App SDK AppWindow](https://learn.microsoft.com/en-us/windows/apps/develop/ui/manage-app-windows#the-default-presenter) | 提供全屏 presenter，系统保留窗口的默认 presenter 实例。 | 由窗口层管理模式和返回路径。恢复同一 presenter 不能单独证明恢复了原最大化状态。 |
| [GTK 4 进入](https://docs.gtk.org/gtk4/method.Window.fullscreen.html)与[退出全屏](https://docs.gtk.org/gtk4/method.Window.unfullscreen.html) | 退出请求以先前状态为目标。窗口管理器能拒绝或改变请求，调用者可观察实际状态。 | 说明恢复目标和平台执行边界，禁止以调用返回表示物理完成。 |
| [Electron BrowserWindow](https://www.electronjs.org/docs/latest/api/browser-window#winsetfullscreenflag) | 可显式设置全屏目标。macOS 的转换异步完成，相关操作需等待原生进入或退出事件。 | 应用发起请求与原生完成分开验证。无需在 AtomUI 复制 Electron 的事件体系。 |

本地源码取证位置如下。均按指定快照读取，Avalonia 使用依赖对应的 tag。

- `/Users/chinboy/Projects/ReferenceProjects/qtbase`，`4adcacbd0331`。见 `src/gui/kernel/qwindow.cpp:1510`、`tests/auto/widgets/kernel/qwidget/tst_qwidget.cpp:3231–3261`、`src/plugins/platforms/windows/qwindowswindow.cpp:2775–2865`。
- `/Users/chinboy/Projects/ReferenceProjects/winit`，`c4afadbfabf7`。`winit-win32/src/window.rs:890–947` 在平台层保存和恢复 WINDOWPLACEMENT，并处理全屏任务栏标记引发的尺寸消息。用于确定 Win32 验收范围。
- `/Users/chinboy/Projects/ReferenceProjects/Avalonia`，`12.2.2`，`544998eebf83`。下文涉及的依赖实现及测试均取自此快照。

## 4. 同一 F11 场景下的方案选择

三个方案都以已显示、支持全屏的 `AtomUI.Desktop.Controls.Window` 为例，`WindowState` 来自 `Avalonia.Controls`。用户从最大化按一次 F11，等窗口稳定后再按一次。事件分发已由应用处理。各方案都依赖平台实际接受请求。

### A · 修正现有操作的执行条件（推荐）

```csharp
void OnFullScreenShortcut(Window window)
{
    window.ToggleFullScreen();
}
```

使用现有方法，调用者无需读取起始状态、保存窗口大小或判断平台。命令、[Gallery 内容区按钮](../../../controlgallery/AtomUIGallery/ShowCases/General/Window/ShowCaseControls/FullScreenTitleBarDemoWindow.axaml.cs)和应用共用实现。第 2 节的直接进入实验验证了恢复路径，Qt 和 JavaFX 的状态模型支持保留最大化意图。代价是依赖旧无操作行为的应用会改变表现。适合允许修正既有公开行为的版本。

### B · 保持旧契约，由应用显式指定进入目标

```csharp
void OnFullScreenShortcut(Window window)
{
    if (window.WindowState == WindowState.Maximized)
    {
        window.WindowState = WindowState.FullScreen;
        return;
    }

    window.ToggleFullScreen();
}
```

这是当前可用的过渡写法，已由第 2 节的直接进入实验核实。它保留旧版本的调用行为，代价是应用必须了解最大化例外，直接赋值只走属性路径的能力校验，现有 Gallery 和命令仍各自受限。仅适用于必须维持旧契约的维护线，不作为 #580 已修复的依据。

### C · 另增明确设置全屏目标的方法（仅为设计示例）

```csharp
void OnFullScreenShortcut(Window window)
{
    window.SetFullScreen(window.WindowState != WindowState.FullScreen);
}
```

借鉴 Electron 的目标设置及 GTK 的进入、退出操作。显式设置适合多个来源重复要求同一目标，可由框架在请求的目标已经满足时直接返回。这里的 F11 调用仍需读取状态，异步确认前连续读取可能得到相同结果。新增方法还需定义与已有 `WindowState`、旧 `ToggleFullScreen()`、命令及恢复目标的关系。只有出现独立的目标设置需求且现有属性无法满足时才值得另案评审。

**选择 A。** 如果必须保留最大化时无操作的精确行为，采用 B 作为维护线说明，将 A 排入允许行为变更的版本。仅 Windows 放行会使同一操作跨平台分叉。新增布尔开关会让每个调用者承担兼容策略，现有证据没有显示同一窗口需要在两套语义间动态切换。

## 5. 推荐实现与不变量

### 5.1 改动范围

唯一拟改的生产文件是 [Window.cs](../../../src/AtomUI.Desktop.Controls/Window/Window.cs)。保留 `ToggleFullScreen() → ExecuteCaptionButtonAction → CanExecuteCaptionButtonAction`。只改全屏分支和对应的公开说明。

```diff
-            CaptionButtonAction.ToggleFullScreen => WindowState == WindowState.FullScreen ||
-                                                    (WindowState != WindowState.Maximized && IsFullScreenSupported),
+            CaptionButtonAction.ToggleFullScreen => WindowState == WindowState.FullScreen || IsFullScreenSupported,
```

原条件与新条件的差集恰好是 `WindowState == WindowState.Maximized && IsFullScreenSupported`。其中“已全屏”优先保证退出可达。禁止将条件简化为仅检查平台能力，也不引入 `CanMaximize`、`CanResize`、按钮可见性或 OS 分支。

评审时可用两个独立问题检查这处实现。窗口能否执行切换，由 `Window` 回答。托管按钮是否占用标题栏空间，由 `CaptionButtonGroup` 回答。最大化且支持全屏时，前者为真、后者为假，正是两个职责需要分开的场景。既有命令即可表达操作能力，无需再投影一份可变的 `CanToggleFullScreen` 状态。

建议将方法的 XML 更新为以下内容。

```csharp
/// <summary>
/// Requests full screen when supported, including from a maximized window.
/// When already full screen, requests the previous window state, or the normal
/// state if the window was minimized before entering full screen.
/// </summary>
/// <remarks>
/// The windowing system may complete the request asynchronously or decline it.
/// Hiding the full-screen caption button does not disable this method.
/// </remarks>
public void ToggleFullScreen()
{
    ExecuteCaptionButtonAction(CaptionButtonAction.ToggleFullScreen);
}
```

### 5.2 状态转换

下表适用于 UI 线程上的单次调用。当前状态取自调用时的 `WindowState`，退出目标指通过 AtomUI 全屏操作发出的请求。

| 当前状态 | 平台允许进入 | 本次目标 | 观察到直接进入全屏后的退出目标 |
|---|---|---|---|
| Normal | 是 | FullScreen | Normal |
| Maximized | 是 | FullScreen | Maximized |
| Minimized | 是 | FullScreen | Normal，延续现有最小化归一规则 |
| 任意非全屏 | 否 | 不写入 | 不改恢复记录 |
| FullScreen | 是或否 | 已记录的恢复目标，初始值为 Normal | 不重复记录 |

- **一次请求。** 执行器在入口重新判断能力，在状态变化后继续触发 `CanExecuteChanged`。不借助 Normal 中转，不在命令之前保存快照。命令查询和执行之间若状态改变，以执行时为准。
- **单一恢复记录。** 保持 `Window.OnPropertyChanged` 的既有顺序。先处理能力拒绝，仅当新值为 FullScreen 且旧值不同才记录旧值，Minimized 映射为 Normal。重复通知、模板重建和标题栏显隐都不能覆盖恢复记录。公开方法、直接属性赋值及平台主动进入都能触发这套记录。
- **尊重外部操作。** 系统手势、窗口管理器或应用直接指定退出状态时，以该路径结果为准。不得在监听到退出后再强制写入最大化。已有 Owner 变化引发的能力重算和强制退出保持原样。
- **呈现只消费状态。** [CaptionButtonGroup](../../../src/AtomUI.Desktop.Controls/WindowTitleBar/CaptionButtonGroup.cs) 保留 `requested && !isMaximized && (isFullScreen || supported)`。[全屏标题栏](../../../src/AtomUI.Desktop.Controls/Window/Window.FullScreenTitleBar.cs) 继续按 `WindowState` 分配标题栏实例、处理原生装饰和内容边距。保留原有 AXAML、模板部件、快捷键归属、默认值及四种标题栏模式。
- **复杂度边界。** 不新增公开成员、状态机、平台钩子、计时器、订阅、反射、动态绑定或每次调用的对象分配。判断仍为常量开销，不引入新的裁剪根或生命周期责任。

### 5.3 不能从 Headless 推出的结论

Avalonia `src/Avalonia.Controls/Window.cs:435–468,680–685` 存在两条通知路径。其 `tests/Avalonia.Controls.UnitTests/WindowTests.cs:1572–1658` 分别模拟最大化后接受和拒绝全屏请求，两者都符合底层接口。应区分操作决策、Avalonia 属性值和原生窗口最终结果。

| 后端 | 12.2.2 源码依据 | 需要辨别的风险 |
|---|---|---|
| Win32 | `src/Windows/Avalonia.Win32/WindowImpl.cs:217,291–325,1125–1208,1313–1357` 及 `WindowImpl.AppWndProc.cs:759–804` | 托管状态可能先更新。全屏保存原窗口样式和矩形，WM_SIZE 分支优先识别最大化消息。须检查原生尺寸变化、后续消息和再次还原，不能以首次属性通知判定成功。 |
| macOS | `src/Avalonia.Native/WindowImpl.cs:112–119`、`native/Avalonia.Native/src/OSX/WindowImpl.mm:436–547` | AppKit 的 zoom 与原生全屏是不同操作。需观察系统切换结束、恢复后的 zoom、原生按钮与 Owner 限制。 |
| X11 | `src/Avalonia.X11/X11Window.cs:881–972` | 进入时添加全屏并清除最大化标志，按窗口管理器回报计算实际状态。需核对通知序列及稳定结果。 |
| Wayland | `src/Avalonia.Wayland/WindowImpl.cs:47–68,195–231` | 最大化进入时先向协议层取消最大化再请求全屏，退出到最大化也有两个协议操作。状态由 configure 回报。需确认有无中间普通态。 |

**最关键的反例**是平台对一个全屏请求依次回报 `Maximized → Normal → FullScreen`。手工向 Headless 输入该序列后，现有实现会恢复 Normal。这证明恢复记录依赖相邻状态，尚无证据说明某个原生后端必然发出此序列。另有同值回报 `Maximized → Maximized`，它可能来自拒绝或异步等待，不能据此判定完成或清理待处理请求。

若在未受其他操作干扰的真实往返中观察到中间态并丢失恢复目标，**暂停放行单条件修复**。在相同环境用最小 Avalonia 窗口和 AtomUI 窗口分别直接设置相同目标，记录请求、状态、原生回报与几何。两者一致时定位后端协议或上游通知，只有 AtomUI 复现时追踪窗口属性、模板和平台管理器写入。任何需要记录待完成请求的扩展设计，都须先证明能辨别拒绝、后续独立操作、关闭及外部进入。不得靠固定延时、忽略所有 Normal、无期限保留上次最大化或二次强制写入掩盖问题。

## 6. 实施和验收

### 6.1 可自动化的行为检查

采用系统临时目录中的真实 AtomUI 窗口与项目版本对应的 Avalonia Headless。先在未修改版本执行 T1，断言第一次调用后为 FullScreen，确认因实际仍为 Maximized 而失败。实施后原样重跑。直接赋值仅作对照，不得代替 T1。

| 编号 | 操作 | 判据 |
|---|---|---|
| T1 | 显示窗口并置为 Maximized，按钮请求 true、false 分别调用两次公开方法 | 每步独立断言。同步 Headless 状态序列精确为 Maximized → FullScreen → Maximized，无 Normal 中转。 |
| T2 | 在支持托管按钮的平台检查真实模板中的命令和可见性，分别走公开方法与命令 | 最大化时按钮隐藏且命令可执行，退出后仍隐藏。请求显示且标题栏呈现时，全屏中显示 Exit，可点击回到最大化。默认隐藏不能禁用方法。 |
| T3 | 四种窗口状态分别交叉平台能力 true、false，再独立改变 `CanMaximize`、`CanResize` | 八种组合中只允许“最大化且支持”一格与旧实现不同。macOS 有 Owner 时方法不写入，直接属性赋值维持既有拒绝行为。执行时重新检查能力。 |
| T4 | 两个窗口不同起点交错进出，同一窗口轮换普通和最大化起点，直接赋值进入、公开方法退出，显式退出到 Normal 后再次往返 | 每个窗口仅恢复当前这一轮的起点。平台或应用显式退出后没有反向强制写回。 |
| T5 | 绑定 `WindowState`，跟踪通知和回写，覆盖延迟确认、拒绝、同值通知、切换中重复调用和关闭 | 允许后端同值通知。每次调用按当前可见状态决策，不承诺异步完成前连按两次抵消。没有递归写入、卡死、残留全屏宿主或下一轮误恢复。 |
| T6 | Hidden、AutoHide、Pinned、Docked，默认及自定义内容，重套模板、关闭并重开新窗 | 默认标题栏迁移时保持同一实例，两个 slot 不同时持有。附加内容保持可用，退出后 Dock 占位归零，旧宿主的订阅与原生装饰跟踪释放。 |

T5 的可控通知序列可以用测试宿主模拟，须将注入序列和原生采样分别标注。若某种能力组合在真实窗口上不可构造，记录为逻辑检查，不计为实机通过。

### 6.2 原生桌面签收

使用同一候选产物和同一显示配置，先做普通 → 最大化 → 还原的对照，再做普通 → 最大化 → 全屏 → 最大化 → 还原。另从普通状态直接全屏往返。使用应用绑定的 F11 或 Alt+Enter 与 Gallery 内容区按钮各走一次。每次等平台状态与几何稳定后再执行下一步，超时记录最后状态并判为未通过。快速连按另测，不和稳定往返混在一起。

| 目标 | 通过条件 |
|---|---|
| Windows 10 / 11 | 走 `ConfigureCsdStatus` 的 Windows CSD 路径，分别显示和隐藏默认标题栏，覆盖单屏及不同 DPI 的副屏。全屏覆盖目标显示器，任务栏与边框行为匹配直接全屏对照。退出后匹配最大化对照，再还原时普通窗口的位置、尺寸、显示器均与对照一致。检查激活、置顶、缩放和标题栏按钮。 |
| macOS | 无 Owner 的已最大化窗口完成原生全屏往返，系统动画结束后仍最大化，再还原几何正确。系统主动退出不被覆盖。有 Owner 的窗口仍不进入全屏。检查原生按钮和标题栏安全区。 |
| Linux X11 | 记录窗口管理器，检查全屏状态、工作区、退出后的两个最大化标志及普通态几何。 |
| Linux Wayland | 记录合成器及实际后端，跟踪 configure 与属性序列。核对稳定全屏、恢复最大化及普通态尺寸。绝对位置由合成器决定，不要求客户端读取全局坐标。 |

Windows 分别比较同一 DPI 上下文中的 [WINDOWPLACEMENT.rcNormalPosition](https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-windowplacement) 和[可见帧边界](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getwindowrect)。工作区坐标、屏幕物理像素和 DIP 分开记录。首次重复对照若不稳定，先解释噪声来源，不能用未校准的宽松容差掩盖漂移。

必查结果包括状态序列、实际覆盖区域、退出后最大化和再次还原的几何。任何一项不符均阻止宣称修复完成。平台拒绝时要求状态最终与平台一致，并区分明确不支持、环境限制和实现错误。未执行的目标单独列出。

### 6.3 交付边界

1. 评审通过后仅修改第 5.1 节的生产逻辑及说明。同步更新 [Window 概览](../../controls/desktop/window/window/overview.md)、[全屏标题栏设计](../../controls/desktop/window/window/full-screen-title-bar-design.md)、[按钮配置设计](../../controls/desktop/window/window-title-bar/caption-button-configuration-design.md)及 [Window 变更记录](../../controls/desktop/window/window/changelog.md)。现有按钮矩阵和 Gallery 示例无需改动。
2. 按[测试生命周期](../../engineering/development/test-value-and-lifecycle.md)保留失败与成功的文字证据，删除临时用例、进程与专用产物。清理后执行下列模块验证。当前 `plan` 预览只选中生成器测试项目的两个类，不能替代窗口行为和原生验收。

   ```bash
   python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Window/Window.cs
   git diff --check
   ```

3. 按[发布兼容性规则](../../engineering/workflows/release-preparation.md)将 `Window.ToggleFullScreen()` 的默认行为变化列入破坏性变更评审。按[版本规则](../../engineering/contributing/changelog-guidelines.md)，破坏性默认行为变更应随主版本安排，配套双语迁移说明、行为复核和发布记录。原来依赖最大化时不响应的应用可在调用前显式判断 `window.WindowState != WindowState.Maximized`。原来先恢复再切换的应用应去掉中转，检查是否有隐藏基类同名方法的封装。
4. 若验证不通过，撤回该执行条件与配套说明的变更，保持旧契约，保留定位结论。未完成原生验证前，不将本稿作为跨平台修复已生效的证明。

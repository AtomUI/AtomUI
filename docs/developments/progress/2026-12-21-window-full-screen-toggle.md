# Window 全屏切换与标题栏宿主验收

2026-12-21 · `release/6.0` · 基线 `1bd49c40e` · [AtomUI #580](https://github.com/AtomUI/AtomUI/issues/580) · [评审方案](../specs/2026-12-21-window-full-screen-toggle-design.md)

## 决定

**#580 属实，方案 A 未通过原生验收，已按第 6.3 节回退。** 最大化时旧执行条件确实拦截了公开方法和命令。只解除拦截可让窗口进入全屏，但在两个 Wayland 合成器上均无法可靠恢复最大化。工作区保留旧公开契约。另行确认的自定义全屏标题栏重建异常独立修复，不依赖该执行条件。

## 方案 A 的验证

候选仅改 [Window.cs](../../../src/AtomUI.Desktop.Controls/Window/Window.cs) 中的全屏执行条件及 XML，同步四份控件文档。使用 .NET 10、Avalonia 12.2.2 和工作区 Ant Design 主题。候选桌面控件程序集的 SHA-256 前 16 位为 `2dcddec8ff8badbb`。各平台使用同一程序集。以下结果均在独立宿主修复前取得。

| 验证 | 结果 |
| --- | --- |
| T1 公开方法 | 显示窗口并最大化，分别请求隐藏和显示按钮。两组修复前首次调用均仍为最大化，零次通知。候选两组均精确得到 `Maximized → FullScreen → Maximized`。撤回并重建后，两组恢复原有无操作行为。 |
| T2–T5 | Headless 下 12 组起始状态与缩放、最大化能力组合，两个窗口 24 轮交错，双向绑定和 20 组连续调用通过。macOS 有 Owner 时从三种非全屏状态经方法、命令和赋值均被拒绝。未能实际构造的能力组合仅作逻辑核对。 |
| macOS 27.2.1，单屏，2× | 用路由 F11 事件和调用同一方法的内容区按钮。AppKit 全屏标志、退出后 zoom、位置与大小均符合对照。普通窗口为 (140, 220) 680 × 420，最大化为 (0, 33) 1728 × 971，全屏为 (0, 33) 1728 × 1084。原生主动退出受尊重。按钮由自动化触发，未运行整个 Gallery。 |
| X11，Xvfb + Openbox 3.6.1 | 最大化时托管按钮隐藏、命令可执行。全屏中可用 Exit 返回。核对 `_NET_WM_STATE` 的全屏标志和两个最大化标志，恢复普通尺寸 680 × 420。退出期间曾先回报普通状态，最终稳定在最大化。 |
| Wayland，Mutter 46.2 与 Weston 13.0.0 | 在 Ubuntu 24.04 ARM64 容器的独立虚拟显示器运行真实 Wayland 后端。两者均进入 1440 × 900 全屏，退出均稳定在普通状态，原因见下节。 |
| Windows 10 / 11 | 本机没有可执行的 Windows 桌面环境。未验证报告中的 Win32 CSD、任务栏、多屏及跨 DPI 场景。 |

macOS 原生截图同态、横移 1 DIP、复位的差异为 0、224、0 像素。两轮最大化返回帧中看到纵向压缩，标记高度由 56 变为 49 像素，托管布局仍为 28 DIP。另两轮未见此现象。回退后直接赋值三轮均未复现该压缩，尚不能确定成因。未将几何符合对照当作视觉签收。

## Wayland 的两个失败机制

在同一合成器上分别跑候选方法、AtomUI 直接指定目标和最小 Avalonia 窗口直接指定目标。记录公开状态通知、`WAYLAND_DEBUG=client` 请求与 configure 回报、客户区尺寸。代码依据见 [Avalonia 12.2.2 读取配置](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Wayland/WindowImpl.cs#L47-L99)和[提交请求](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Wayland/WindowImpl.cs#L195-L231)。

| 合成器 | 从最大化进入全屏 | 再次切换 | 显式指定最大化的对照 |
| --- | --- | --- | --- |
| Mutter | 后端发送 `unset_maximized` 和 `set_fullscreen`。三个入口均收到 `Maximized → Normal → FullScreen`。 | AtomUI 根据相邻状态记录了 Normal，仅发出 `unset_fullscreen`。最后仍为 1440 × 900，状态却是 Normal。 | 两种窗口均收到 `FullScreen → Normal → Maximized`，成功恢复最大化。 |
| Weston | 同样的请求得到 `Maximized → FullScreen`。 | AtomUI 记录了 Maximized，确实发出 `unset_fullscreen` 和 `set_maximized`。合成器回报无状态标志，最终为 680 × 420。 | 两种窗口结果相同。仅修改 AtomUI 恢复字段无法解决这一项。 |

另在尚未收到进入回报时连续调用两次。第二次仍读到 Maximized。不能把同值通知当作拒绝，也不能无限期记住上一次最大化，否则会污染用户之后的独立操作。

### 源头修复方向与验证边界

[xdg-shell 的退出全屏语义](https://wayland.app/protocols/xdg-shell#xdg_toplevel:request:unset_fullscreen)允许合成器依据进入前状态及全屏期间的请求选择恢复状态。在临时实验中直接调用后端代理控制协议顺序，未修改 Avalonia 安装、依赖包或产品平台代码。

1. **进入时保留最大化。** 仅发送 `set_fullscreen`，两端都直接回报全屏，AtomUI 记录 Maximized，公开方法退出都恢复最大化。各自用新窗口复测两次。之后还原与相同轮数的无全屏对照一致。
2. **显式目标必须独立处理。** 只省略 `unset_maximized` 后，若应用从全屏明确指定 Normal，两个合成器都会先恢复最大化。仅调换请求顺序或收到托管状态通知就发后续请求，在 Weston 上仍会失败。
3. **在后端按实际帧的提交顺序处理。** 诊断程序观察退出配置对应的 serial、`ack_configure` 以及同一 `wl_surface` 的下一次 commit。仅当请求目标与退出回报不一致时，再完成该次显式目标。两种相反的显式目标在两个合成器各跑两次，8 次状态均符合要求。Mutter 上普通态尺寸仍可能漂移。仅做普通与最大化往返也得到 680 × 420、608 × 348、536 × 276 的递减序列。需另核对 CSD 阴影边距与还原尺寸。

建议由 Avalonia Wayland 后端关联请求、配置和帧提交。后续请求覆盖、平台主动切换、拒绝、关闭、断线重建时必须使过期目标失效。上述顺序实验只用于定位。生产代码不得依赖协议日志、私有代理、固定延时或窗口层强制重写状态。后端和几何通过后再重试方案 A，补齐 Windows 验收并复核公开行为兼容性。

## 独立修复 T6 · 全屏标题栏宿主

使用 `Pinned` 和应用持有的 `TextBlock`，从普通窗口直接设置 `WindowState.FullScreen`。清空并应用窗口模板，再装回原模板。6.3.5 及工作区旧实现均在新呈现器接管时抛出 `InvalidOperationException`。旧宿主仍是逻辑父级，其 `ContentPresenter` 仍是视觉父级。该故障不需要经过最大化或调用切换方法。

1. [WindowChromeLayer](../../../src/AtomUI.Desktop.Controls/Window/Utils/WindowChromeLayer.cs) 将动态插入的两层容器纳入窗口模板。Avalonia 的 [GetTemplateDescendants](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Templates/TemplateExtensions.cs) 得以遍历迁移后的宿主。窗口直接关闭时也解除宿主的模板归属。复用项目现有的固定成员访问边界，没有增加反射目标。
2. 第一版虽解决重复父级异常，保活应用控件时窗口仍未回收。堆快照显示 `TextBlock._templatedParent → Window`。新模板构建时过早填入控件，[Avalonia 将模板归属递归赋给逻辑子级](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/TemplatedControl.cs#L438-L452)。[Window.FullScreenTitleBar.cs](../../../src/AtomUI.Desktop.Controls/Window/Window.FullScreenTitleBar.cs) 现在在旧宿主丢失模板归属时解除订阅、清空内部插槽，待模板应用后重新投影。应用的内容与模板属性、主题绑定和公开 API 不变。

### 验收与测试处置

- 临时行为检查覆盖四种模式与默认标题栏、直接控件、数据模板三类来源。每组重建五次，包含直接替换与经过空模板两条路径。核对换源、旧宿主停止接收变更、未应用的模板切换、取消关闭、实际关闭等，393 项断言通过。关窗后同一控件成功装入另一窗口。
- [独立原生用例](../../../tests/AtomUI.ResourceLifecycle.Tests/OwnerCases.cs) `full-screen-title-bar-remount` 留在资源生命周期专项。先证实旧实现在交还控件时失败。修复后保活窗口与应用控件，旧宿主和呈现器都可回收。关窗后继续保活应用控件，新宿主、呈现器和窗口的四轮存活数均为 0。
- macOS Release、Avalonia 12.2.2、.NET 10。运行 `python3 scripts/verification/lifecycle.py owners --select Window --repeat 2`，AntDesign.Light.Normal 下三条路径共 6/6 通过。另单选新场景，PrimeNG.Aura.Dark.Compact 与 Shadcn.Vega.Light.Normal 各 1/1 通过。所有运行均通过强持有校准。未执行全主题或全库回归。
- 另有独立的 macOS 转场风险。约 180 ms 时关窗，纯 Avalonia 与 AtomUI 都出现 `Closed` 后的原生 Normal 回调，窗口重新进入 `MediaContext` 渲染表。约 1350 ms 时关窗，两者均未出现。专项在 macOS 观察到全屏状态、尺寸变化和内容加载后，额外留出一秒转场时间并等待渲染帧，验证稳定全屏中的操作。未改生产时序，未覆盖转场中关闭的上游问题。
- 临时工程、诊断容器、截图、堆转储和原始日志已清理。保留专项与本记录。控件规范扫描与改前相同，原有 4 条成员排列违规及 7 条建议。Window 和专项文件注释检查均为 0 违规。工作区 `test.py audit` 仍报告本次未改动的 Gallery 有 55 条 R1 注释违规。
- 清理后的模块验证选中两个生成器测试类，411 项通过。原生窗口行为与释放结论来自上述专项，不由生成器测试推断。复验命令如下。

  ```bash
  python3 scripts/verification/test.py run --scope iterate \
      --path src/AtomUI.Desktop.Controls/Window/Window.FullScreenTitleBar.cs \
      --path src/AtomUI.Desktop.Controls/Window/Utils/WindowChromeLayer.cs \
      --path tests/AtomUI.ResourceLifecycle.Tests/OwnerCases.cs
  git diff --check
  ```

# 框架私有成员与 AOT 整改

用户审查方案后授权在现有 `optimize/Menu` 上处理全部五类问题。工作位置、创建授权和原始 Menu 重构见
[Menu 优化记录](2026-12-14-menu-optimization.md)。本轮以该记录对应的未提交工作树为功能和成本基线。
本轮仅复用主线 `36ecd29a7` 中配对工具的属性名称映射、ListView 的三项配置及相应测试，没有切换或合并分支。

## 变更与约束

- 控件侧把 Popup 的安装、回调和关闭租约、列表部件释放、滚动指标、SnapPoints、段落行距、字形缓存、
  SplitView 订阅和 DataGrid 编辑副本交给固定成员适配器。必需成员缺失给出类型和成员诊断，平台可选能力沿用原策略。
- Core 统一创建 ItemCollection，保留原有 SetItemsSource 路径。移除 Controls 中同名且无调用者的事件包装。
  VisualLayerManager 的专用适配器移至 Core，保持原命名空间，复用于 Gallery 和控件，不扩大友元可见性。
- 构建工具只在应用本地副本中增加固定注册方法，先安装资源和刷新委托，再发布目标判断。
  Core 在功能开启时才绑定该方法。ListView 工具只修改已停止的两个框架时钟，保留原固定帧协议。
- 复用反射契约测试，补充构造函数、字段类型及失败语义。新增 Roslyn 源码检查，覆盖运行库、Gallery 和工具，
  由 `fixed-reflection-boundary` 关联 CI 选测。规则见[固定框架成员](../../engineering/development/aot-programming-guidelines.md#固定框架成员)。

## 实施前后证据

首次定向运行 `ReflectionBoundaryTests` 时，源码检查失败，检出 20 个直接访问器、9 处类别保留、
6 处散落的 NonPublic 标志和 1 个 Activator 构造点。另有 16 项源自已生成的图标工厂，
按文件、方法和 IL2063 限定其既有例外。完成后直接访问器由生产 19 处、性能工具 1 处均降到 0；
目标 9 处保留均收窄，两个 Flyout 共用一个构造入口。源码检查与两个负例通过。
原有公共兼容 API、运行时比较器、可选平台适配器按各自用途审核，未将动态数据模型入口作为控件默认路径。

临时驱动复用同一组公开控件操作，覆盖菜单、上下文菜单、两个 Flyout、ListBox、TreeView、ScrollViewer、
SplitView、文本选区和行距、DataGrid 编辑和取消。Menu 同时检查滚动限制、行左中右悬停、关闭取消和单次事件。

| 运行条件 | 证据 |
| --- | --- |
| .NET 10 Headless + Skia，局部主题开启 | 12 种样式 × 明暗 × 常规/紧凑。Ant Design 4、PrimeNG 12、Shadcn 32 组，48/48、共 1780 项通过。每组实际检查菜单栏、上下文和 Flyout 像素 |
| 局部主题关闭 | 原始 Avalonia.Base 运行两种密度，78 项通过 |
| 局部主题开关与失败对照 | 显式主题不被覆盖，清除后恢复深色隐式主题，再恢复浅色。引用程序集、重复注入均触发 ATOMUITHEME001。强制开启却提供原始程序集时准确报告缺失注册方法 |
| 释放 | 三次进入、卸载、模板替换及悬停中途关闭后，33 个弱引用存活 0 个 |
| 桌面原生 | macOS NSWindow 与 Linux arm64 的 Weston 无头合成器各 30 项。Wayland 另验独立 PopupRoot 与覆盖层关闭配置切换，34 项通过，协议记录两次 xdg_popup |
| Browser | 复用验证脚本的真实菜单入口。在 Chrome 中运行 Release 完整裁剪的解释执行与 AOT 产物，分别验证 RTL、LTR、跟随语言。AOT 编译 99 个输入，部署的原生 wasm 分别为 9638928 和 90099386 字节 |
| 发布与包消费 | 34 个本地包，产品含 net8.0、net10.0、net11.0。目录级布局对 6.3.4 和构建任务隔离通过。独立缓存中实际消费的 12 个 AtomUI 包与新包逐字节相同 |
| 冷消费实际执行 | macOS arm64 的 .NET 8 完整裁剪、.NET 10 JIT 和 .NET 10 NativeAOT 各 33 项通过，覆盖弹层动态注册、编辑绑定及布局访问。局部主题只在支持该能力的 .NET 10 宿主开启 |
| Desktop Gallery | Release osx-arm64 NativeAOT 产物校验、启动和主窗口复看通过，1300 × 900。ReactiveUI 及 ReactiveUI.Avalonia 各有 IL2104、IL3053，未压制。Chrome 另有显示链和 GPU 进程日志，两个交互脚本均收到成功结果 |

## 成本检查

相同 Debug/net10.0 宿主下，按 `AtomUI.Performance --suite <suite> --count 20 --json <file>` 运行。
6 组状态核验、61 个场景各 3 轮，逐项数量和视觉节点数相同。按每场景每轮分配量取中位数，
再将同组的每实例中位数相加。表中变化为（候选 − 基线）÷ 基线。初测和编译并行，
对耗时波动较大的三组另作无发布负载的交替采样。

| 场景组 | 初测分配变化 | 交替复核基线 KiB | 交替复核候选 KiB |
| --- | ---: | ---: | ---: |
| Menu | 约 0% | 6791.20 | 6781.73 |
| ScrollViewer | +0.02% | 6733.85 | 6733.78 |
| SplitView | +0.46% | 2762.46 | 2768.76 |
| TextBlock | −0.24% | — | — |
| ListBox | 约 0% | — | — |
| TreeView | 约 0% | — | — |

交替复核中 Menu、ScrollViewer、SplitView 每组各场景每实例耗时中位数之和分别为
43.37 → 43.13、40.16 → 38.22、15.78 → 15.97 ms。SplitView 仍有小幅增加。
这些观察仅用于检查本轮访问方式，不推断整页加速。
仓库登记的 Menu 和 ListView 专项另有各自历史基线，不能与本表混用。
ListView 首次还原旧输入时，引用 IsAutoScrollToSelectedItemProperty 的现有消费者无法编译。
定向应用主线已有的三项名称映射后，映射的正反例均通过，保留 9 个原始场景和分配预算。

## 验收边界

- 成员布局检查覆盖 38 个生产源码文件和 13 个控件。与基线按文件、规则、成员逐项对照，
  ListBox、TreeView 和 GalleryBrowserShellView 的 31 条既有组织问题无增减。本轮不重排无关的控件契约。
- 控件驱动、媒体、包消费工程及私有缓存按临时验收处理。永久测试只守护共享反射边界、CI 选测及基线输入规则。
- 定向验证使用 `scripts/verification/test.py run --scope iterate` 和明确模块路径。发布、平台、
  包布局和条件注册四项按运行证据单列，现有 CLI 没有为这四项提供可匹配的自动回执。
  未运行全仓回归。Wayland 证据来自 Weston，没有外推到其他合成器。

# FloatButton 系列优化与验收

2026-12-15，基线为本地 `release/6.0` 的 `883785c8b`。范围覆盖共享基类、桌面按钮及其宿主、组、回顶、浮动表面、主题和控件文档。未调整独立 Mobile 仓库、设计语言全局 Token 或 Gallery 示例内容。

## 授权与位置

| 对话请求 | 用户答复 | 实际操作（北京时间） |
| --- | --- | --- |
| `call_1052f6a9774e4723b7ee57e9e1f45fe6` | 我同意 | 16:23 从上述基线创建 `optimize/FloatButton`，按方案重构并移除无效的 `Href`。 |
| `call_397966bb26134a01ad893a6f5df5e0c8` | 我同意 | 主工作区被切换到其他任务后，16:36 将已有分支挂到 `/Users/chinboy/.codex/worktrees/optimize-FloatButton/AtomUI`。17 个文件迁移前后逐一比对，只从主工作区撤回了本次匹配的改动。 |

用户随后另行授权提交本次改动、线性合入 `release/6.0`，并在主线验证后清理本次分支和 worktree。迁移说明见[控件变更记录](../../controls/desktop/general/float-button/changelog.md)。

## 原始复现与复验

基线 `AtomUI.Performance --verify-floatbutton-states` 的 3 条失败均来自徽标切换。补充的临时驱动复用 Gallery 注册、AtomUI 窗口和真实按钮模板，先记录 23 条失败断言，再在同一操作顺序下复验。条数包含同一问题在两个按钮类型上的重复表现。

| 操作 | 改前 | 改后 |
| --- | --- | --- |
| 计数切圆点，再关闭、重套模板 | 两种徽标并存，旧徽标仍有父节点，关闭后仍有残留 | 启用时 1 个，关闭后 0 个，旧计数节点可回收 |
| 宽 40 DIP 的按钮，四边各 11 DIP 外边距，徽标横向偏移 −10 | 左坐标 52 | 左坐标 30，定位使用实际宽度 |
| 分组替换、移动、清空、重新套用模板和重新加入 | 替换项未跟随组，旧项仍受组控制，显式 Reset 抛异常 | 新项跟随组，移出恢复原绑定，面板顺序跟随公开集合 |
| 关闭或隐藏 Host 的祖先 | 覆盖层中的组仍可用或可见 | 表面跟随有效状态，恢复后仍遵循命令可用性 |
| 纵向切换到左侧菜单，打开时新增子项 | 宽 112 DIP 只左移 40 DIP，新增项覆盖触发按钮 | 左坐标 −112，新增项后向上菜单底边保持 0，LTR、RTL 的四向子项均可点击 |
| 滚动 420 DIP，范围 840 DIP，再改阈值、换目标或重新挂载 | 旧进度 50% 残留，隐式目标仍指向旧祖先 | 即时重算，切到顶部目标后为 0，重挂解析新祖先 |
| 回顶中换目标，重新写入旧容器 | 取消后 `Offset` 仍为 `Animation` 优先级，写入 600 无效 | 旧容器恢复普通写入，能设置为 600，默认 450 毫秒下重复激活回到 0 |

菜单由 `FloatButtonMenuPanel` 在正常布局中统一测量触发按钮和菜单。子项通过强制取值临时跟随组的形状和动效，保留原绑定。Host 分组转发共享单向属性，方向不同或带转换的绑定单独处理。回顶复用现有 `MotionFrameDriver`，仅更新纵向位置。没有增加框架私有成员访问。

## 主题与交互

临时驱动最终运行 979 条断言。菜单 13，集合与宿主 10，回顶 10，徽标 12，定位、交互、命令、绑定及动画 60，默认时长复验 8，主题 858，Gallery 8。所有场景均执行了非零断言。Headless 使用 Skia 和渲染时钟；输入通过 Avalonia 指针、键盘路径派发。150 毫秒快速回顶时，若松开前按钮因越过 400 DIP 阈值而消失，按实际命中取消本次点击。默认时长下另验两次点击均命中且旧驱动停止。

复用 `DesignLanguageVariants.All` 和 Gallery 的主题请求构造。48 个不同指纹的组合都实际切换、布局、绘制并断言图标、前景与底色、描边和阴影、形状、说明文字、提示、数字与圆点替换、菜单开合、动效定义及回顶进度。按当前主题尺寸判定，紧凑密度不预设必须变小。

| 设计语言 | 样式 | 亮色常规 / 紧凑，DIP | 暗色常规 / 紧凑，DIP | 通过 |
| --- | --- | ---: | ---: | ---: |
| AntDesign | Default | 40 / 35 | 40 / 35 | 4/4 |
| PrimeNG | Aura | 42 / 39 | 42 / 39 | 4/4 |
| PrimeNG | Lara | 46 / 44 | 46 / 44 | 4/4 |
| PrimeNG | Nora | 42 / 39 | 42 / 39 | 4/4 |
| Shadcn | Vega | 40 / 40 | 40 / 40 | 4/4 |
| Shadcn | Nova | 36 / 35 | 36 / 35 | 4/4 |
| Shadcn | Maia | 40 / 40 | 40 / 40 | 4/4 |
| Shadcn | Lyra | 36 / 35 | 36 / 35 | 4/4 |
| Shadcn | Mira | 32 / 30 | 32 / 30 | 4/4 |
| Shadcn | Luma | 40 / 40 | 40 / 40 | 4/4 |
| Shadcn | Sera | 44 / 45 | 44 / 45 | 4/4 |
| Shadcn | Rhea | 36 / 35 | 36 / 35 | 4/4 |

macOS arm64 原生窗口 540 × 370 DIP，2 倍缩放。使用系统按窗口截屏，预热后相同状态差异为 0，平移 1 DIP 检出 49,725 个差异像素，恢复后差异为 0。检查 AntDesign 亮色常规、Aura 暗色紧凑、Vega 亮色常规、Maia 暗色常规、Sera 亮色常规。主按钮填充像素容差为每通道 8，逐张复核图标、徽标、分隔线、菜单与进度环。最终截图时窗口处于非活动状态，未以此验证焦点外观。

Gallery 的 14 个示例均实际物化，共 13 个组宿主和 45 个按钮。验证受控开合、专用图标样式和离开后页面弱引用回收。没有修改 Gallery 示例。未执行 Windows、Linux、浏览器或移动端实机验证。

## 创建与首次布局

Release、net10.0，同一版 AtomUI.Performance 的 FloatButton 套件。每场景预热 5 个实例，测量 30 个实例，五轮独立进程按 AB、BA、AB、BA、AB 交替。表中为每实例中位数，分配为当前线程字节数除以 1024，未扣除窗口成本。视觉节点数在对应状态下保持一致。最后一行是性能工具的组合场景，不代表真实 Gallery 页面加载耗时。

| 场景 | 分配 KiB，前 → 后 | 节省 KiB | 降幅 | 耗时 ms，前 → 后 | 每根视觉节点 |
| --- | ---: | ---: | ---: | ---: | ---: |
| FloatButtonHost.Default | 209.62 → 201.56 | 8.07 | 3.8% | 1.134 → 1.014 | 13 |
| FloatButtonHost.PrimaryIcon | 213.30 → 204.04 | 9.27 | 4.3% | 1.112 → 1.343 | 13 |
| FloatButtonHost.SquareDescription | 256.87 → 249.03 | 7.84 | 3.1% | 2.199 → 1.855 | 16 |
| FloatButtonHost.DotBadge | 271.40 → 263.14 | 8.26 | 3.0% | 2.025 → 2.131 | 19 |
| FloatButtonGroupHost.DefaultCircle | 770.47 → 765.13 | 5.34 | 0.7% | 5.223 → 5.802 | 45 |
| FloatButtonGroupHost.DefaultSquare | 848.59 → 842.88 | 5.71 | 0.7% | 11.223 → 5.564 | 53 |
| FloatButtonGroupHost.TriggerClickClosed | 270.55 → 263.98 | 6.58 | 2.4% | 1.809 → 1.246 | 18 |
| FloatButtonGroupHost.TriggerHoverClosed | 269.96 → 264.15 | 5.81 | 2.2% | 1.509 → 1.379 | 18 |
| FloatButtonGroupHost.TriggerClickOpen | 653.65 → 646.15 | 7.50 | 1.1% | 4.356 → 4.066 | 42 |
| BackTopFloatButtonHost.Default | 395.48 → 375.60 | 19.88 | 5.0% | 1.440 → 1.988 | 30 |
| FloatButton.GalleryShape | 3574.52 → 3493.66 | 80.86 | 2.3% | 25.320 → 23.578 | 226 |

11 个场景的五对采样中，每对的分配值均低于基线。普通 Host 原有的 18 个共享单向属性转为一次订阅，组宿主的 12 个同向属性也合并为一次订阅。回顶的另外 6 个共享属性合并为一次订阅。说明内容映射、滚动目标解析、双向开关和浮层坐标仍有独立绑定。

同机存在其他编译任务，耗时波动明显。圆形组在整套采样中 4/5 对变慢，耗时中位数增加 0.579 ms。单独复用同一场景工厂、布局顺序与 30 个实例，关闭分层编译，在独立进程中预热 3 批、计 9 批，取每个进程的批次中位数。五对进程中 3 对更快、2 对更慢，每实例耗时中位数从 1.714 ms 到 1.577 ms，进程 CPU 时间从 1.651 ms 到 1.561 ms，每根均为 45 个视觉节点。两次测量条件不同，分别记录。无法确认普遍提速或稳定的圆形组退化。

## 发布与检查

- 在两个 FloatButton 源码目录运行成员布局检查，22 个文件、13 个控件，0 个问题。属性注册先于对应的静态转发表，按钮及宿主分别核对。源码注释检查为 0 个违规。
- Release 构建为 0 错误、0 警告。用 `--verify-floatbutton-states` 复验通过。原生窗口加载的控件程序集与工作区 Release 产物 SHA-256 一致。
- 通过 `PublishToLocal.ps1` 以 `osx-arm64`、Release、NativeAOT 发布。输出校验通过，启动 Mach-O arm64 可执行文件，确认 Gallery 首页在 1300 × 900 窗口中显示。ReactiveUI 23.2.28 与 ReactiveUI.Avalonia 12.0.3 各报告 IL2104、IL3053。48 组主题和交互验证使用 JIT 宿主，NativeAOT 覆盖发布与启动。
- 临时工程、用例、截图、基线副本、原始测量文件、发布副本与辅助脚本已清理，临时进程已停止。复用现有状态验证与内核测试，未新增常驻控件用例。
- 清理后执行下列命令，Debug、net10.0 共通过 419 项，耗时 97.876 秒。Controls 34 项，PrimeNG 3 项，Generator 382 项，其中包含主题迁移契约和反射边界。验证器对 FloatButton 没有精确的独立测试归属，使用所属模块映射，具体交互与主题由上述临时验收覆盖。未执行全仓回归。
- `git diff --check` 通过。上述测试结果记录提交前的控件验收。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Controls/FloatButton \
  --path src/AtomUI.Desktop.Controls/FloatButton \
  --include-test tests/AtomUI.Generator.Tests/BuildInfrastructure/ReflectionBoundaryTests.cs
```

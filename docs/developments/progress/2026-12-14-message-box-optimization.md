# MessageBox 重构与验收

2026-12-14 17:04（上海时间），用户在方案汇报后回复「我同意」，授权基于本地 `release/6.0` 的
`3d80c7860` 创建 `optimize/MessageBox` 和独立工作树
`/Users/chinboy/.codex/worktrees/optimize-MessageBox/AtomUI`。主工作区已由其他任务占用。
本次仅开发和验证，等待审查及提交授权。

## 范围和契约

[迁移表](../../controls/desktop/feedback/modal/changelog.md#messagebox-迁移)列出删除的别名、类型和默认行为变化。
[使用契约](../../controls/desktop/feedback/modal/overview.md#33-messagebox-契约)和
[实现说明](../../controls/desktop/feedback/modal/implementation.md)记录当前状态。

- 对照 Dialog、PopupConfirm、NotificationCard。保持 Dialog 对会话、输入、焦点和宿主的唯一所有权。
  不新增公共宿主、事件、语义部件、Token、计时器或并行的关闭流程。
- 主文件 668 → 552 行，未增加 partial。首次展示前延后正文与图标创建。移除两项确认和取消事件转发订阅。
  按钮与定位使用四条同实例属性绑定，首次打开接入一条图标绑定。源和目标共用实例生命周期，
  不需要新增可释放字段。模板只负责图标呈现、颜色和布局。复核属性注册与静态默认值初始化顺序。
- 本地 Avalonia 源码 `/Users/chinboy/Projects/ReferenceProjects/Avalonia`，读取标签 `12.2.1` 的
  `ValueStore.SetValue`、`GetOrCreateImmediateValueFrame`、`AvaloniaPropertyObservable` 和
  `ContentPresenter.ContentChanged`。旧路径在每次切换时新增模板优先级值，没有移除先前记录。

## 复现与复核

| 场景 | 原版或中间版本 | 最终结果 |
| --- | --- | --- |
| 打开确认框，交替切到错误与成功共 24 次，切到普通，保留实例并强制 GC | 24 个旧图标仍存活 | 0 个存活 |
| 设为普通外观，再按 Enter | 默认目标变为 NoButton | 默认仍为 OK，显式禁用与恢复有效 |
| 静态入口显式传空图标，动效开关省略 | 仍显示预设图标，动效为本地值 | 隐藏图标，动效来自样式 |
| 静态调用连续两次使用相同正文与图标 | 关闭后均仍有逻辑和视觉父级 | 两次均解除父级，取消路径也释放 |
| 按钮属性回调中将 Confirm 立即改为 Success | 中间版本仍保留取消按钮与 Esc 操作 | 仅 OK，Esc 无默认操作 |
| 真实 Gallery 倒计时及提前关闭 | 第六次计时才关闭，提前关闭后 5 → 4 | 第五次计时关闭，提前关闭后再等 1.2 秒仍为 5 |
| Shadcn 对照同一变体的对话框浮层配方 | Vega、Maia、Luma、Sera、Rhea 共 18 组描边或阴影不同 | 32 组均符合 |
| 关闭状态的 Grid 宿主 | 空 Panel 占 760 × 420 DIP | 声明控件为零尺寸，实际默认确认框仍为 410 × 172 DIP |

## 测试覆盖

macOS arm64，Debug，net10.0。临时 Probe 引用本工作树的控件及主题包，使用仓库
[变体清单](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs)。
原版与最终控件程序集 SHA-256 前缀分别为 `f0bddcaadebf`、`8472a17b3ee8`。逐组检查提交状态和实际语言、样式、明暗、密度。

| 设计语言 | 风格 | 变体 | 六种消息 | 原生确认框 |
| --- | --- | ---: | ---: | ---: |
| AntDesign | Default | 4 | 24 | 4 |
| PrimeNG | Aura、Lara、Nora | 12 | 72 | 12 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 192 | 32 |

- 每种风格组合 Light/Dark 和 Normal/Compact。Skia Headless 在每个打开的消息框中切换全部六种类型，
  检查图标、按钮、正文、遮罩、布局和关闭，共 1,568 项通过。原生窗口逐组使用默认动效展示 Confirm，
  48 组共 145 项通过。使用系统 `screencapture -l` 指定窗口 8960，760 × 460 DIP、2 倍缩放，
  同态、移动 1 DIP、复原差异分别为 0、1,929、0 像素。核对状态图标颜色和可见性，人工复核三套代表画面。
- AntDesign Light Normal、PrimeNG Lara Dark Compact、Shadcn Mira Dark Normal 交叉验证 Overlay / Window、
  模态 / 非模态。交互与生命周期 181 项通过，静态复用 2 项通过。含真实路由的按键和鼠标、焦点恢复、
  遮罩开关、异步否决、关闭重入、取消、重开、预取消泛型创建、跨线程调用、自定义结果、按钮语言切换、
  本地值清除、独立 PlacementTarget、换主题和离树。5 轮后消息框、正文、图标、按钮和表面共 25 个弱引用均释放。
- 80 行正文置于 110 DIP 高的可见滚动条容器，整框 450 × 320 DIP。Headless 检查命中与滚轮，
  macOS 独立窗口检查实际窗口、滚动偏移、模板重建与关闭。含异常清理、静态调用取消和禁用快捷键，
  分别 37 项和 33 项通过。
- 真实 Gallery 页面走查声明式示例、自定义页脚、倒计时、六个静态按钮及窗口切换。
  八个语义节点各命中一次。核对七个示例专用 Style、关键 Setter、32 DIP 正文内边距、8 DIP 圆角及遮罩颜色。
  四份 XLIFF 的 84 个键和源文一致，切换简中、繁中、葡语和英语核对六个静态入口。
- 更新现有 MessageBox 和 Dialog 性能工具，清除对旧隐藏对话框字段的假设。等待 Opened 与关闭任务时推进
  Headless 帧。两个状态验证通过，两个套件以 `--count 6` 跑通。原工具在 UI 线程同步等待关闭，
  控件前后对比使用同一临时驱动。

## 性能

控件基准采用相同 Avalonia.Base 和同一组操作，原版与新版按 AB、BA、AB 顺序各启动三个独立进程。
每进程预热 2 轮，测量 10 轮，每轮创建 300 个带正文的确认框、未打开时切换类型 60 个往返，
另测首次及重复 6 次开关。关闭动效仅用于这组控件计时。表内分配为当前线程均值，
比例按（原分配 − 新分配）÷ 原分配计算。耗时单位为 ms，依次列出均值、中位数和 P95。

| 操作 | 原耗时 | 新耗时 | 原分配 → 新分配，字节 | 分配降幅 |
| --- | --- | --- | ---: | ---: |
| 创建确认框 | 0.03342 / 0.02456 / 0.07946 | 0.02153 / 0.01923 / 0.04045 | 14,400 → 9,680 | 32.8% |
| 警告与确认往返一次 | 0.02275 / 0.00914 / 0.01858 | 0.00599 / 0.00541 / 0.00979 | 4,429 → 384 | 91.3% |
| 首次打开 | 19.13 / 12.61 / 53.94 | 18.19 / 13.98 / 44.54 | 1,457,438 → 1,472,366 | −1.02% |
| 首次完整开关 | 35.48 / 20.11 / 73.91 | 23.54 / 19.38 / 57.12 | 1,762,684 → 1,779,018 | −0.93% |
| 再次打开 | 21.68 / 12.31 / 63.24 | 17.12 / 14.11 / 40.04 | 1,385,328 → 1,385,023 | 0.02% |
| 重复完整开关 | 26.80 / 15.98 / 78.67 | 22.66 / 18.52 / 53.72 | 1,690,159 → 1,691,385 | −0.07% |

Gallery 使用 `AtomUI.GalleryPerformance --showcase modal --cold-iterations 10 --warmup 5 --iterations 30`，
窗口 1300 × 900。原版页面有 8 个声明式 MessageBox。新版补全普通消息静态入口，页面视觉节点 714 → 717。

| 导航 | 原耗时，ms | 新耗时，ms | 原分配 → 新分配，KB |
| --- | --- | --- | ---: |
| 独立进程首次 | 1,018.20 / 917.78 / 1,506.22 | 1,434.89 / 978.65 / 3,078.37 | 103,052.67 → 104,588.70 |
| 重复 | 240.27 / 233.24 / 282.57 | 265.19 / 253.64 / 359.58 | 101,814.60 → 103,344.64 |
| 反向复测重复 | 303.83 / 251.02 / 487.79 | 250.65 / 245.11 / 326.26 | 101,807.76 → 103,347.15 |

机器同时存在其他编译任务。控件重复开关的三对进程中位数为 27.34 → 25.75、16.40 → 12.60、
12.40 → 17.29 ms。两轮页面导航耗时的变化方向也不一致。可确认的收益集中在创建、切换和旧图标回收。
首次打开分配和 Gallery 额外约 1.5% 分配是实测成本，无法据此推断整页或开关提速。

## 构建和收尾

- Gallery 和性能工具的 Debug 构建均为零警告、零错误。两套性能工具状态验证覆盖对话框与消息框，
  测量场景通过独立进程运行。单次测量仅用于检查工具能否执行。
- SDK 10.0.403，`PublishToLocal.ps1 -runtime osx-arm64 -buildType Release -publishAot true`，
  ILCompiler 10.0.14。还原与 NativeAOT 产物检查通过。ReactiveUI 23.2.28 和 ReactiveUI.Avalonia 12.0.3
  各报告 IL2104、IL3053。第一次启动副本漏拷原生库，补齐发布包四个 dylib 后使用本工作树的启动脚本核对
  哈希前缀 `060208d656f7`、PID 59870 和 1300 × 900 窗口 9043，运行日志为空。
  NativeAOT 只验证发布及启动，交互和截图使用 Debug。未测其他操作系统、Browser 或移动端。
- 成员布局检查覆盖 MessageBox、Shadcn 取值、Modal 视图及两个性能目录，12 个 C# 文件、3 个控件，零问题。
  控件、主题规则和性能工具的注释检查无问题。Gallery 另外有 111 项既有 R6，集中在未调整的枚举成员、
  ViewModel 和子视图声明。此次新增或改名的成员已补注释。
- 临时用例、驱动、画面、发布目录与启动副本已清理，验证进程已退出。未新增常驻测试。
  本地定向入口为 `python3 scripts/verification/test.py run --scope iterate`，逐项传入以下模块。
  首轮 Shadcn 126 项和主题分析器 379 项通过，记录文件与验证并发写入导致输入指纹变化，
  该轮未用于最终判定。最终结果见本次交付说明。不执行全仓回归。

```text
src/AtomUI.Desktop.Controls/MessageBox
src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/MessageBox
controlgallery/AtomUIGallery/ShowCases/Feedback/Modal
tools/performances/AtomUI.Performance/Suites/MessageBox
tools/performances/AtomUI.Performance/Suites/Dialog
```

## 自动性能验收

原定向命令的 511 项测试均通过，但四个 Dialog 和 MessageBox 工具文件未登记对照，通用性能义务保持
`pending`。新增策略测试在原配置下复现了缺少专用命令和混合变更错误归类的问题。

[Dialog 和 MessageBox 性能对照](../../engineering/workflows/affected-verification.md#dialog-和-messagebox-性能对照)
登记重构前的控件、Ant Design 取值包和基线宿主。当前 Dialog 性能命令包含全部十个不同场景。
独立窗口检查实际表面、骨架、页脚、可见按钮和关闭清理。首次测量前核对了空面板移除带来的节点数变化。
回执测试逐项改变任意一侧的节点数，并验证基线也缺少面板时会拒绝结果。
按原目录入口复核时，`Dialog/Regression.md` 被单独判为未覆盖，尽管四个源码文件均已登记。
将该清单明确归到同一工作量并增加目录展开测试。其他未登记文件继续阻止自动核验。
专项通过表示对照有效，实际分配变化由核验器逐项列出。

### 共享核验器关联项

- LineEdit 对照首次构建在 `OtpLineEdit.cs` 引用 `ElementCount` 时失败。未参与文本输入测量的
  `OtpLineEdit` 使用当前版本，但基类来自旧版。将 `Input/AbstractOtpInput.cs` 登记为两侧共享的当前文件，
  保留文本编辑器、输入模板和语言资源的固定基线。27 个场景的顺序与 6 项分配限制保持不变。
- ListView.Empty 在两次原始三轮对照中均为每 12 份 5,166,608 字节，历史中位数为 5,136,968 字节。
  用户于 18:01（上海时间）允许在本工作树做最小修复。仅在 ListView 主题中按
  `IsShowSelectedIndicator` 启用标记对比色和间距的绑定，静态模板、选择和虚拟化代码保持不变。
  修复前，空列表及关闭指示后仍持有颜色。相同固定帧场景仅调整颜色时为 5,139,672 字节，
  加入间距后为 5,120,472 字节，均保持每根 24 个视觉节点、两批渲染和两次测量及排列。
  这组数字用于单变量定位，正式结果以原三轮核验为准。
- 临时驱动逐一切换 48 个设计语言变体，624 项检查通过。验证空列表、填充、选择、标记开关、
  背景覆盖与清除、改选、清空和恢复。标记开启时，两次实验的颜色、间距和布局边界逐组相同。
  `--verify-listview-states` 通过。临时驱动和采样文件已清理。

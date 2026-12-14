# QRCode 重构与验收

2026-12-14 上海时间 11:35，用户审阅方案后回复「我同意」授权按方案进行不兼容重构，创建分支和工作树。
请求 `call_388dd72555a9415fb76d14f292f90b1f`。从本地 `release/6.0` 的 `1f556d405` 创建
`optimize/QRCode`，工作树为 `/Users/chinboy/.codex/worktrees/optimize-QRCode/AtomUI`。
用户审查后授权提交本次全部改动、线性合入 `release/6.0` 并在主线复验后删除对应分支及工作树。
提交前将开发分支快进至主线 `a8ce38033`，核对 QRCode 改动内容未变。

## 范围与证据

[迁移说明](../../controls/desktop/data-display/qr-code/changelog.md)记录两个画刷改名及输入边界。
[控件设计](../../controls/desktop/data-display/qr-code/overview.md)和[实现原理](../../controls/desktop/data-display/qr-code/implementation.md)
说明业务状态、矢量路径和模板生命周期。对照本地 `/Users/chinboy/Projects/ReferenceProjects/ant-design` 的
`6.7.0` 和 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1`，比较 Result、Avatar 和 Spin。
保留单个模板内的静态遮罩。没有新增控件、拆分文件、引入动态视觉、持有外部图像所有权或添加运行时反射。

在 macOS arm64、.NET 10 Release 上使用同一临时驱动。初始 `AtomUI.Performance --verify-qrcode-states`
报 11 项失败，其中清空及卸下自定义子节点两项可以直接观察。另九项要求删除静态图标框或状态层，
与静态模板契约冲突。已有工具改查节点复用、有效可见性、图像源与裁剪释放，使用真实模板替换，移除反射读取位图。
修改后该工具通过。

| 操作 | 修改前 | 修改后 |
| --- | --- | --- |
| 有效值 → 空串或 null → 有效值 | 仍显示前一个码 | 码图及图标清除，恢复有效输入后正确显示 |
| 输入 3,200 个小写字母，纠错 M | 编码器抛出容量异常 | 不显示旧码，能恢复。L 下 7,089 位数字可编码，再加一位会清空 |
| 渐变画刷、边长为零 | 分别出现 InvalidCastException 和 NullReferenceException | 渐变可解码，边长归一到 1 |
| 自定义 Loading 退出后将同一子节点交给 Expired | 旧父节点仍在，重复挂载抛错 | 子节点可切换，退出状态后卸下。内容模板与内容同步切换 |
| 刷新及重套模板 | 隐藏按钮和已卸下的按钮能通过路由事件误发请求 | 仅可见、启用的默认过期按钮生效。鼠标和 Enter 各发一次，禁用不触发 |
| Gallery 缩小、放大、刷新 | 50 减到 40，298 加到 308。刷新无反馈 | 最小 48，最大 300，上下限禁用对应操作。默认和自定义示例都能更新值并恢复 Active |

单独运行基础及交互、页面、生命周期与主题专项。旧对象检测使用真实调度循环处理计时器后再回收。
六轮独立控件、子节点、路径和按钮存活 0/24。真实 Gallery 从概览进入、物化全部 9 张卡片并返回共 3 次，
页面及二维码存活 0/45。确认语义示例使用生成的 `QRCodeCoverStyle` 且两个实例均命中，未使用命名查找或挂载事件设置样式。
四份页面 XLIFF 各 34 个键与枚举一致，简中、繁中、英文和葡语的刷新按钮随语言切换。核对了源码抽屉的 9 个示例。
悬停打开浮层中的无边框码，移出后关闭。

## 设计语言与可读性

使用 [Gallery 变种表](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs) 实际切换请求，
核对提交结果、语言、样式、明暗、密度，交叉 Light、Dark 与标准、紧凑密度。每组验证四态、码点与遮罩合成色、间距、
圆角、按钮、内容互斥和路径复用。矩阵批次 817 项通过，另检查 192 帧的定位点及空白区像素，通道容差 8。

| 设计语言 | 样式 | 组合 | 四态 | 默认码解码 |
| --- | --- | ---: | ---: | ---: |
| Ant Design | Default | 4 | 16/16 | 4/4 |
| PrimeNG | Aura、Lara、Nora | 12 | 48/48 | 12/12 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 128/128 | 32/32 |

使用 OpenCV 读取 Skia 渲染帧。深色主题按明暗反转后解码。中文、L/M/Q/H、带图标、渐变、无边框、
奇数边长 1×、1.25×、1.5×、2× 共 12 张专项码全部读回原文。额外使用 Gallery 实际标志与 H，
160、300 DIP 在 1× 和 2× 均可识别，48 DIP 两档均未读出。160 DIP 使用最大图标时 H 可读，L 未读出。
白底近白画刷未读出。小尺寸、图标占比、对比度和解码器反色支持都影响结果，未测试手机摄像头。

对两项专属颜色和 ColorText、ColorSplit、BorderThickness、BorderRadiusLG、PaddingSM 分别做局部覆盖。
控件区变化 1.13% 至 97.35%，清除后与原图像素差异均为 0。绿底额外复核默认、Maia、Luma 三个遮罩态的圆角共 9 帧。
原生 AtomUI 窗口 PID 15165，窗口 3162，345 × 317 DIP，2×，桌面 DLL SHA-256 前缀 `fc7277a0824f` 与工作树一致。
同态、平移 1 DIP、复位的原生截屏差异为 0、9,468、0 像素。原生抽查 Ant Design 浅色与深色、
PrimeNG Lara 深色紧凑、Shadcn Maia 浅色紧凑和 Luma 深色标准，五组均解码成功，已目视复核关键帧。
祖先隐藏时停止加载动画，重新可见后恢复，切到 Scanned 后停止。原生验证 27 项通过。

## 性能

每个指标降幅按（基线 − 修改后）/ 基线计算。分配量为 UI 线程托管分配。Skia 实例创建每批 20 个，
预热一批后取五批中位数。属性变更用相同模板与状态顺序，每批 60 次，预热一批后取五批中位数。
为减少分层编译干扰，成对的属性与导航专项关闭分层编译。属性变化包含布局。

| 指标 | 原版 | 修改后 | 降幅 |
| --- | ---: | ---: | ---: |
| 默认每实例视觉节点 | 23 | 18 | 21.74% |
| 默认每实例分配 | 312,339 B | 277,438 B | 11.17% |
| 带图标每实例分配 | 313,602 B | 279,684 B | 10.82% |
| 单次换内容 | 4,144 B | 1,640 B | 60.42% |
| 单次换色 | 4,080 B | 264 B | 93.53% |
| 单次缩放 | 7,568 B | 3,336 B | 55.92% |
| Active 与 Scanned 单次切换 | 576 B | 456 B | 20.83% |

换色和缩放各 360 次，码图替换从各 360 次降到 0。切换状态的第一版用模板选择器替换自定义内容和模板绑定，
分配曾达 3,168 B。仅在有内容时启用后仍有额外开销，最终改为只读内容和模板输出配合固定 TemplateBinding。
同配置下切换一次的中位数从 3.5 微秒变为 3.2 微秒。

`AtomUI.Performance --suite qrcode --count 60` 的默认无头绘图替身上，基础实例 3.776 → 2.362 ms，
分配 309.5 → 312.0 KB，页面形状 418 → 358 个节点、5,936.8 → 6,003.0 KB。该后端以托管点列表记录路径。
Skia 与绘图替身的分配方向不同，分开报告。

真实页面标准工具使用 `--showcase qrcode --cold-iterations 10 --iterations 30 --warmup 5 --timeout-ms 30000`，
1300 × 900 无头窗口。以下为均值 / 中位数 / P95，单位 ms。

| 场景 | 原版 | 修改后 |
| --- | --- | --- |
| 首次 | 805.68 / 755.37 / 1042.45 | 1074.51 / 808.35 / 2087.93 |
| 重复 | 169.95 / 156.47 / 261.12 | 302.38 / 252.02 / 589.67 |

重复进入分配 71,417.38 → 72,515.14 KB，增加 1.54%。页面视觉节点 753 → 697。冷样本触发方式有差异。
测量期间系统负载变化很大，标准工具墙钟耗时上升。初次使用 Skia 导航命令测量的重复进入中位耗时也从 149.56 增至 161.37 ms。

为区分等待与实际计算，用相同 Skia 驱动交替执行修改后、原版、原版、修改后四个进程，每进程预热 5 次、测量 30 次。
每次从概览通过导航命令进入并处理布局。控件基线为主线 1f556d405 的 Release DLL，原 Gallery DLL 为 a7de2957d，
两提交之间只有 RadioButton 相关改动。下表为各轮均值 / 中位数 / P95，单位 ms。CPU 用 macOS 线程时钟采集。

| 执行顺序 | UI 线程 CPU | 墙钟 | 平均分配 KB |
| --- | --- | --- | ---: |
| 修改后 | 51.68 / 50.85 / 62.83 | 55.77 / 53.01 / 72.74 | 11,645 |
| 原版 | 89.69 / 91.18 / 103.09 | 126.42 / 107.46 / 329.20 | 12,104 |
| 原版 | 87.72 / 87.45 / 95.63 | 116.97 / 99.22 / 191.94 | 12,121 |
| 修改后 | 57.81 / 58.22 / 69.79 | 87.50 / 69.83 / 226.41 | 11,673 |

此项 Skia 重复导航的平均 UI 线程 CPU 从 88.705 降到 54.745 ms，减少 38.28%。平均分配减少 3.74%。
此结果包含 Gallery 示例改动，不能外推为首次进入或整体页面墙钟耗时的固定降幅。

## 发布、检查与清理

通过 `PublishToLocal.ps1 -runtime osx-arm64 -buildType Release -publishAot true` 的还原和 NativeAOT 产物检查。
ReactiveUI、ReactiveUI.Avalonia 各报告 IL2104、IL3053。首次启动脚本解析到另一处 JIT 入口，未计入原生发布证据。
按脚本实际路径重新核对，发布文件和运行文件的 SHA-256 前缀均为 `625ef0d8d277`，PID 71446 的窗口
3388 为 1300 × 900，已停止并恢复原入口。NativeAOT 只验证发布和启动，页面交互、解码、主题矩阵均在 JIT 上执行。

成员审查覆盖两个控件目录及 Gallery 页面后台，共 7 个 C# 文件，识别 1 个有直接注册的控件，问题 0。
修正了 EccLevel 和 Size 的包装属性顺序，静态注册和默认值不依赖后置初始化。
注释检查剩余 34 个已有 XML 注释缺项，全部在 Gallery 资源枚举中。未增加常驻控件单测。
临时验收驱动、截图、测量数据、测试用程序和临时发布目录已清理。未运行全仓回归或跨仓 Mobile 测试。

## 清理后的验证范围

```sh
ShouldUnsetParentConfigurationAndPlatform=false python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path src/AtomUI.Controls/QRCode \
  --path src/AtomUI.Desktop.Controls/QRCode \
  --path controlgallery/AtomUIGallery/ShowCases/DataDisplay/QRCode \
  --path tools/performances/AtomUI.Performance/Suites/QRCode
git diff --check
```

Release 模块验证用时 215.343 秒，其中还原及构建 153.368 秒。Controls 34、Generator 385、Gallery 42，共 461 项通过，
无失败，验证临时目录已删除。性能工具在此入口只构建，状态检查与实测见上文。`git diff --check` 通过。

验证器返回 `pending`（退出码 2），唯一剩余项是通用 `performance`。当前[策略](../../../scripts/verification/test-policy.json)
未为该项登记自动命令，[执行器](../../../scripts/verification/affected/runner.py)只接受已登记的完整命令。
已执行独立前后对照，未修改验证策略或生成替代凭据。模块验证后仅补录本段结论。

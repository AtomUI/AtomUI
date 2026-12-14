# FeedbackStack 重构与验收记录

2026-12-14，基线为 `release/6.0` 的 `0cd9b69df`。14:13（上海时间）用户明确同意创建
`optimize/FeedbackStack` 和 `/Users/chinboy/.codex/worktrees/optimize-FeedbackStack/AtomUI`。
本次授权覆盖重构及验证，提交和合并待审查。

## 实现范围

[共享行为契约](../../architecture/systems/control-infrastructure/feedback-stack.md)记录最终设计。
`FeedbackStack<TCard>` 统一管理队列、关闭批次、暂停和计时。`WindowFeedbackHost` 负责安装窗口反馈层和释放相关订阅。
两个管理器保留各自的公开 API、卡片创建和回调解绑。内联管理器不创建窗口宿主。

| 结构指标 | 改动前 | 改动后 | 减少比例 |
| --- | ---: | ---: | ---: |
| 每张卡片跟随管理器位置与动效的绑定 | 2 | 0 | 100% |
| 两个管理器在代码中创建的固定 presenter 绑定 | 8 | 0 | 100%，移入 AXAML |
| 展开布局每次完整测量和排列对卡片的全表遍历 | 4 | 2 | 50% |
| 两个管理器各自的限量与销毁算法 | 2 套 | 1 套 | 50% |

保留卡片和管理器的 107 条 public/protected 声明，清理共享内部类型中重复的属性和无消费者的状态。
复核静态初始化顺序，默认面板由 presenter 静态构造器设置，DirectProperty 的字段紧邻对应属性。
两套卡片主题用 `:stack-hidden` 维护透明度目标。没有新增模板类型、注册入口、反射或链接配置。

## 复现与结果

| 操作 | 修复前或中间版本的失败 | 当前结果 |
| --- | --- | --- |
| 真实指针停在卡片，关闭再开启悬停暂停 | 两种控件的卡片和列表均命中，计时仍在运行 | 重新暂停。堆叠开启时整组暂停，关闭后仅暂停命中卡片 |
| 关闭卡片后改变管理器位置 | 已移除的卡片仍收到位置更新，清除属性值也无法解除订阅 | 配置仅传递给当前队列，旧卡片位置不变 |
| 管理器移除再恢复模板 | 通知进度条丢失 | 保留原卡片，90 秒总时长和 45 秒剩余值恢复正确 |
| 有进度的旧通知被永久项遮住，再加一项 5 秒无进度通知，悬停展开且不暂停 | 中间版本在展开后仍等 5 秒 | 隐藏时等 5 秒，展开后按 80 毫秒刷新 |
| 默认动效下从展开切到折叠，约 45 毫秒后插入新项 | 三种代表样式各有 2 张正文快照在动画后未释放 | 捕获 2 张，稳定后均为 0。反向展开与禁用动效同样清零 |
| 以约 145 毫秒间隔新增 5 张宽度或高度不同的卡片 | 4 张旧消息和 2 张旧通知失去命中，透明度仍为 1 | 动效结束后旧项透明度为 0。新消息两侧不再露出旧正文，通知只显示 3 层 |

计时与交互验证保留原尺寸和内容。输入检查记录命中目标、逻辑与视觉祖先、边界、变换、裁剪以及层级。
关闭时先移除登记和卡片，再交还用户回调。验证了回调新增、递归销毁、抛异常、释放管理器、短暂重挂、持续离树、
`MaxItems` 批量淘汰和同窗 A/B/A 激活顺序。

## 设计语言、视觉与生命周期

- 使用仓库 `DesignLanguageVariants.All`。AntDesign，PrimeNG 的 Aura、Lara、Nora，Shadcn 的 Vega、Nova、Maia、
  Lyra、Mira、Luma、Sera、Rhea，分别组合 Light/Dark 与 Normal/Compact。每次核对活动语言、样式、外观、密度和主题提交结果。
- 48 个变体 × 2 种控件。无头输入与布局通过 96/96，独立 macOS 原生窗口默认动效通过 96/96。
  原生窗口每组检查 5 张卡片的折叠、展开、再次折叠、透明度、命中、快照和关闭回调。
- AntDesign Light Normal、PrimeNG Lara Dark Compact、Shadcn Mira Light Compact 补充六个位置、LTR/RTL、
  阈值 0 至 5、异高卡片、间隙左中右命中、宿主移动、计时切换及模板重挂。原生截图用 `screencapture -l`，
  930 × 710 DIP，缩放 2。先预热 1 DIP 位移和回退，随后同态差异 0 像素，偏移差异 10,480 像素，复原差异 0 像素。
  标题栏激活状态影响整窗像素，按卡片区域与状态核验，未声明整窗逐像素一致。
- ScreenCaptureKit 以 60 Hz 请求录制单窗口，7.218 秒共 415 帧，平均约 57.5 fps。两种控件的展开、折叠、
  关闭、到期和入场打断阶段采样间隔中位数均为 16.7 毫秒。最终录制关闭回调 14/14。
  早期两次录制在到期检查点只收到累计 11/12 个回调，当时未记录物理指针与暂停状态，原因未确定。
  加入状态记录的同脚本复测以及最终构建均按时关闭，不能据此给早期现象归因。
- macOS 原生标题栏按钮覆盖左上角消息的部分区域，基线和当前实现均有该现象。保留现有窗口、位置和边距契约，
  本次未改动窗口安全区策略。没有验证其他操作系统、Browser 或 NativeAOT。
- 8 次创建和销毁后，推进渲染队列并强制 GC，管理器、呈现器、卡片、调度器、计时器共 40 个弱引用全部释放。
  Gallery 的 Message 与 Notification 分别访问再离开 4 次，各有 0 个旧页面存活。

## 开销

macOS arm64，Debug，net10.0。复用 GalleryPerformance 的 `--feedback-stack --iterations 25 --warmup 5`。
每个样本使用 24 张永久卡片，关闭动效以隔离布局成本。表中时间顺序为均值 / 中位数 / P95，单位为毫秒。
耗时降幅按（基线中位数 − 当前中位数）÷ 基线中位数计算。分配为当前线程每批均值，单位为 KB。

| 操作 | 基线时间 | 当前时间 | 中位数降幅 | 基线分配 → 当前分配 |
| --- | ---: | ---: | ---: | ---: |
| Message 创建 24 张 | 19.68 / 15.38 / 38.95 | 12.11 / 9.63 / 25.36 | 37.4% | 4814.11 → 4812.87 |
| Message 折叠展开 20 轮 | 5.67 / 4.62 / 12.22 | 4.58 / 4.55 / 7.81 | 1.5% | 341.35 → 383.94 |
| Message 清空 24 张 | 3.16 / 2.41 / 7.03 | 2.54 / 2.39 / 4.58 | 0.8% | 540.52 → 546.81 |
| Notification 创建 24 张 | 52.74 / 48.56 / 81.74 | 32.88 / 27.70 / 59.74 | 43.0% | 10134.50 → 10136.94 |
| Notification 折叠展开 20 轮 | 9.85 / 7.85 / 20.51 | 7.51 / 7.14 / 11.92 | 9.0% | 632.19 → 664.29 |
| Notification 清空 24 张 | 6.75 / 6.38 / 11.06 | 5.08 / 4.96 / 8.01 | 22.3% | 860.68 → 869.35 |

同机存在其他构建任务，采样有波动，尤其是 0.8% 和 1.5% 的差异不足以证明稳定加速。
采用主题隐藏状态后，每 20 轮 Message 与 Notification 切换的分配比基线增加 42.59 KB 和 32.10 KB。
对应每轮约 2.13 KB 和 1.61 KB。保留此项成本以保证旧卡片在动画结束后持续隐藏。

两个 Gallery 页分别用 `--showcase message` 和 `--showcase notification` 从 Overview 导航。
各采集 10 个冷进程样本，指标是导航触发到页面视觉树和布局稳定的耗时。两个页面按需创建管理器，
页面计时没有执行卡片交互，因此只用于监测页面回归。沿用上表计算方法。

| 冷导航 | 基线时间 | 当前时间 | 中位数降幅 | 基线分配 → 当前分配 |
| --- | ---: | ---: | ---: | ---: |
| Message | 1436.79 / 1218.67 / 2565.71 | 1079.53 / 1128.64 / 1285.60 | 7.4% | 81799.87 → 81777.97 |
| Notification | 1895.71 / 1495.14 / 3990.01 | 1599.37 / 1350.63 / 2589.17 | 9.7% | 121238.01 → 121258.78 |

## 验证入口与处置

- `dotnet build src/AtomUI.Desktop.Controls --no-restore --no-dependencies` 完成，零警告、零错误。
- 临时控件验证引用当前工作区代码。原生驱动加载的控件程序集与工作区 Debug 产物的 SHA-256 一致。
  使用真正的 AtomUI Window、公开操作和框架输入路由，原生窗口的悬停通过指针路由事件驱动，无头窗口使用 MouseMove。
- `dotnet test tests/AtomUI.Controls.Tests/AtomUI.Controls.Tests.csproj --framework net10.0 --filter FullyQualifiedName~FeedbackTimeTests`
  验证可控时钟下的剩余时长、整组与单项暂停、隐藏进度、同批到期和重复释放，2/2 通过。
- `dotnet run --project tools/performances/AtomUI.GalleryPerformance --no-build -c Debug --` 后接表中的探针选项，
  导航使用 `--cold-iterations 10 --iterations 10 --warmup 3`，页面回收使用 `--audit --audit-showcases message,notification --leak-check 4`。
- 成员检查运行 `.agents/skills/atomui-control-optimization/scripts/check-member-layout.py`，
  传入共享目录、两个 manager 和两张 card 的实现文件。共 12 个 C# 文件、6 个控件，0 个未解决项。
- 具体验收用例和辅助程序为临时验证。已清理临时测试、驱动、截图、录屏和专用采样文件，没有增加常驻用例。
  未运行全仓回归。受影响范围验证的命令如下，检查范围为 PrimeNG、Shadcn、Generator 和 Gallery 的 8 个测试类。

```bash
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/Primitives/FeedbackStack \
  --path src/AtomUI.Desktop.Controls/Message \
  --path src/AtomUI.Desktop.Controls/Notifications
git diff --check
```

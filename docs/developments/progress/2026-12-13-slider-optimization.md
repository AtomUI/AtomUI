# Slider 桌面控件优化验收

2026-12-13，用户对方案回复“我同意”后，从 `release/6.0` 的 `250fa98ed` 创建
`optimize/Slider` 和 `/Users/chinboy/.codex/worktrees/optimize-Slider/AtomUI`。
本轮允许不兼容重构。原工作区的 SplitButton 和其他工作树未参与。验收后用户授权本地提交、合入 `release/6.0` 并删除本次分支和工作树。

## 范围与基线

- 共享数值模型和桌面 Slider，含模板、表单、自动化、Gallery 示例及四种本地化资源。
  API 迁移见[变更记录](../../controls/desktop/data-entry/slider/changelog.md)。
- 复用原 Gallery 页的 8 张示例卡片和语义预览，共 18 个 Slider 声明。保留原温度标记 0、26、37、100，
  横向和纵向共享同一组数据。以 macOS arm64、.NET 10、Avalonia 12.2.1 和 Release 配置复验。
  通过本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的对应标签核对 RangeBase、属性重算、
  指针捕获和自动化提供程序。没有切换参考仓库分支。
- 现有 `AtomUI.Performance --verify-slider-states` 的四个场景在修改前后都通过。补充驱动使用临时
  AtomUI Window、真实控件模板、Skia Headless 输入及 AXAML 编译绑定，基线和修复后均引用当前开发工作树。

## 功能复验

| 操作 | 原版或修复前 | 修复后 |
| --- | --- | --- |
| 点击 70% 后卸载并重挂同一模板，再点击 40% | 保持 69.91，提示文本丢失 | 点击与提示均恢复 |
| Range 模式无把手焦点时前进一格 | 单值从 13 变成 14 | 只移动首个可用把手 |
| 把 [20,50,80] 的上限改为 40 | 数组未变 | [20,40,40] |
| 操作非活动值或在终点重复按 End | 各产生一次额外表单通知 | 均无多余通知 |
| 拖动中禁用或切换模式、丢失捕获、卸载 | 存在拖动或提示控制状态残留 | 会话结束，重挂后可再次操作 |
| 横向和纵向控件共用刻度，字号和禁用状态不同 | 首控件帧与 record 哈希发生变化 | 两者稳定 |
| 拖动重叠把手，直接点击禁用把手 | 无法拉开，或移动了邻居 | 按方向拉开，禁用位置不改值 |
| 步长 10，拖动整体选区约 10% | [26.09,56.09,86.09] | [30,60,90] |
| 输入值偏离步长或标记时按右键 | 23 回退到 20，30 回退到 26 | 分别前进到 30、37 |
| 首次操作未赋值范围或最小值非零的单值 | 样式重算覆盖当前输入 | 选值跨悬停、释放保持 |
| 原地修改传入数组 | 数值或禁用状态可能与画面不符 | 赋值快照独立，重新赋值才更新 |
| 触发逐把手自动化查询 | 无区间提供程序 | 独立值、相邻上下限、禁用只读 |

最初 18 项中 12 项失败，补充 7 项中 5 项失败。最终两组及另外 60 项组合、19 项交互和校验检查全部通过。
附加检查包括八组方向组合、大小步进、吸附优先级、交换模板、Form 设值和清空后双向绑定、专用语义样式、
有效禁用状态、原生验证错误和回收。标签高度实测 21.75 至 38.45 DIP，y=40 命中轨道，y=30 命中标签。
以实际标签边界区分两种断言，保留两个输入位置。原始鼠标命中和完整祖先几何在改动前已检查。

## 主题与视觉

| 设计语言 | 风格 | 浅色、深色分别组合常规、紧凑 | 通过断言 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 60 |
| PrimeNG | Aura、Lara、Nora | 12 | 180 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 480 |

- 复用 `DesignLanguageVariants.All`，在同一窗口中应用并核对当前主题。48 组各 15 项，共 720 项全通过。
  每组用实际像素、轨道厚度、节点数量、画刷、禁用、反向纵轴、键盘、点击、拖动、整体平移与提示值交叉验证。
- 26 个生效的自有 Token 和三个共享颜色分别扰动，29 项均产生像素变化。另有 11 项覆盖作用域覆盖、
  清除回落和圆角等。两个 ReservedToken 未按生效项计数。
- macOS 原生 `screencapture` 复核 NSWindow 5034，550 × 614 DIP、2 倍缩放。临时宿主加载的控件 DLL 与当时
  Release 输出 SHA-256 一致。同状态、移动 1 DIP、复位的差异像素分别为 0、23,458、0。
  Ant Design 浅色常规、PrimeNG Lara 深色紧凑、Shadcn Nova 深色常规、回到 Ant Design，选区内像素均与
  有效画刷一致，9 项通过。48 组矩阵使用 Skia Headless。
- 实际 Gallery 正常延迟加载显示正确。工具的 `--audit-full` 强制提前物化在原版和本版均可看到
  示例数据未就绪、把手重叠、标签缺失。该诊断路径不作为交互证据，未改 GalleryBase。
  正常路径通过 `--audit --audit-showcases slider --snapshot-dir` 核查。
- `--audit --audit-showcases slider --leak-check 5` 显示旧页面存活 0/5。独立弱引用检查确认旧 Slider、
  Track、移除的把手和分段均可回收。

## 性能对照

同一工作树改动前后使用 `AtomUI.Performance --suite slider --count 60`，各运行十个独立进程，
统计每个实例的耗时和分配中位数。改善率为（基线 − 优化后）÷ 基线。控件示例组合与真实页面单独统计。

| 场景 | ms/实例 | 耗时降幅 | KiB/实例 | 分配降幅 |
| --- | ---: | ---: | ---: | ---: |
| Slider.Default | 0.467 → 0.416 | +11.0% | 99.51 → 95.98 | +3.6% |
| Slider.Range | 0.648 → 0.558 | +13.8% | 128.45 → 122.83 | +4.4% |
| Slider.Vertical.Default | 0.483 → 0.409 | +15.4% | 100.25 → 97.29 | +3.0% |
| Slider.Vertical.Range | 0.840 → 0.721 | +14.2% | 128.61 → 122.99 | +4.4% |
| Slider.WithMarks | 1.391 → 1.066 | +23.4% | 169.50 → 140.04 | +17.4% |
| Slider.RangeWithMarks | 1.422 → 1.147 | +19.4% | 195.79 → 165.76 | +15.3% |
| Slider.Disabled | 0.575 → 0.549 | +4.6% | 100.47 → 98.66 | +1.8% |
| Slider.GalleryShape.SliderShowCase | 13.403 → 11.644 | +13.1% | 1908.65 → 1688.40 | +11.5% |

| 三滑块带标记场景 | 每批中位耗时 ms | 耗时降幅 | 每次分配 B | 分配降幅 |
| --- | ---: | ---: | ---: | ---: |
| 512 次赋值并布局 | 20.245 → 10.108 | 50.1% | 2,568 → 1,000 | 61.1% |
| 64 次路由鼠标移动并处理布局 | 156.889 → 69.456 | 55.7% | 28,500.5 → 27,687 | 2.9% |

各预热一批后取十批中位数。拖动包含 Headless 输入与消息调度，环境噪声较大，不能推算实际帧率。
单值控件视觉节点仍为 7 个，范围控件 8 个。主要收益来自取消重复工作、复用排版和减少无效分配。

真实 Gallery 使用 `AtomUI.GalleryPerformance --showcase slider --cold-iterations 10 --iterations 30 --warmup 5 --timeout-ms 30000`。

| 导航 | 均值 ms | 中位数 ms | P95 ms | 平均分配 KiB |
| --- | ---: | ---: | ---: | ---: |
| 冷进程首次进入 | 793.39 → 803.16 | 780.74 → 808.91 | 866.79 → 822.74 | 102,262.23 → 99,960.88 |
| 重复进入 | 191.41 → 174.12 | 175.79 → 173.38 | 239.68 → 182.61 | 104,757.36 → 101,937.77 |

首次导航均值增加 9.77 ms。两组标准差分别为 45.38、21.12 ms，双侧均值置换检验 p≈0.614。
样本不足以确认首次导航有稳定变化。页面同步更新了示例与文案，统计到的视觉节点为 527 → 560，
页面数据包含外壳和示例开销。重复进入均值降低 9.0%，中位数降低 1.4%。

## 构建与交付

- Gallery Release、性能工具、临时驱动和桌面控件构建均为零错误。成员结构检查显式覆盖
  `src/AtomUI.Controls/Slider`、`src/AtomUI.Desktop.Controls/Slider`，11 个文件、5 个控件，问题 25 → 0。
  两个源码目录和 Gallery Slider 目录的注释检查均为 0。四份 XLF 每份 35 项，源文案一致。
- `PublishToLocal.ps1 -runtime osx-arm64 -buildType Release -publishAot true` 通过原生产物校验。
  Mach-O arm64 进程启动观察 9 秒后正常结束验证，标准输出和错误输出均为空。ReactiveUI 和 ReactiveUI.Avalonia
  各有一条 IL2104 和一条 IL3053，未发现 Slider 专属警告。原生发布仅做启动检查，交互矩阵在 JIT 下完成。

## 清理后模块验证

临时驱动、截图、原始采样、原生发布目录和专用进程已清理。控件验收用例未加入常驻测试，
原有性能及状态工具保留。仅运行三个指定目录的模块检查，未运行全量回归。

首次运行 Release 临时解决方案时，MSBuild 移除了未列入解决方案的项目引用的父级配置，
使依赖按 Debug 仅生成 .NET 10，.NET 8 目标出现 9 个引用错误。以下命令只在验证进程中保留父配置，
无需修改工程、工具或跳过任何目标。

```sh
ShouldUnsetParentConfigurationAndPlatform=false python3 scripts/verification/test.py run \
  --scope iterate --configuration Release \
  --path src/AtomUI.Controls/Slider \
  --path src/AtomUI.Desktop.Controls/Slider \
  --path controlgallery/AtomUIGallery/ShowCases/DataEntry/Slider
```

最终结果 `iteration-passed`，总计 109.973 秒。Release 生成 .NET 8、10、11 控件程序集。
.NET 10 执行 19 个测试类，Controls 34/34、Generator 385/385、Gallery 42/42，合计 461/461。
无剩余专项义务。验证临时目录已删除，7 份 Markdown 的 34 个相对链接及 `git diff --check` 通过。

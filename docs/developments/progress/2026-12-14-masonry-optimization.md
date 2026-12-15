# Masonry 布局、事件与动效验收

2026-12-14，桌面版。基线为本地 `release/6.0` 的 `98803871a`。用户审阅方案并同意创建 `optimize/Masonry` 及对应的独立工作区。范围包括控件、默认主题、Gallery 示例、四种界面语言及控件文档。未修改 GalleryBase 的布局算法、图片加载器、全局主题系统或验证框架。

## 行为和根因

本次保留 8 个布局属性、2 个附加属性、2 种布局策略和原有事件签名。`LayoutChanged` 现在会报告同列容器替换和顺序变化，合并派发前的多次排列，最终回到已通知状态时保持静默。依赖每次中间通知的使用方应改为消费最新快照。Gallery 删除了未被调用的 `RemoveDynamicMasonryItemCommand`，仍通过按钮和条目键删除。

使用临时驱动复用 Gallery 的真实启动流程和 AtomUI 窗口。以相同驱动、Skia 渲染和 Dispatcher 循环分别运行基线与候选版本的 `probe check skia`。基线失败 13 个断言，重构后 14 组场景全部通过。无界面动画使用实际调度循环，单独调用渲染计时器不能保证时钟前进。未把仅手动触发时钟的结果计入判定。

| 场景 | 基线证据 | 重构后 |
| --- | --- | --- |
| 单列两个控件换序、等量替换、数据容器替换 | 列号不变时漏报 | 按容器引用与顺序比较，分别通知一次 |
| 连续两次追加并排列，回调前再次修改集合 | 两个回调，旧索引可能覆盖新项目 | 只发送最终只读快照，原快照保持不变 |
| 卸载、重新应用模板、排列结果往返 | 离树后仍收到一次旧通知，返回初始状态时多发 | 面板取消待处理任务并核对最终状态 |
| 同一子控件在淡出时重加或跨 Masonry 移动 | 原控件逻辑父级为空，跨控件移动抛出已有视觉父级异常 | 准备容器时先取消淡出，恢复逻辑父级与视觉父级 |
| 移除和批量清空 | 无动效移除及淡出结束后残留语义标记 | 移除释放标记，200 项中仅 24 项进入动效范围，清空后 0 项留在托管层 |
| 断点、换宿主、历史宽度循环 | 40 个宽度相关子项，宽度 800.4、500.5 和无限宽度测量 | 保持收敛，原宿主的断点订阅归零 |
| Gallery 全量加载与普通导航 | 全量加载时前四组条目均为空，普通导航分别为 15、15、16、15 | 页面视图模型提供集合，两个模式条目数一致，放大基础示例和返回时均保留 15 项 |

核对本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签。非虚拟化容器生成器按移除、插入处理移动和替换。准备容器时可识别原离场宿主。先解除视觉托管可能同步完成动效并释放取消源，因此取消请求先于解除托管。

## 主题与视觉

按 Gallery 的 `DesignLanguageVariants.All` 逐一切换，核对菜单路径和主题解析器的指纹。每种样式覆盖 Light、Dark 与 Normal、Compact 的四种组合。

| 设计语言 | 样式 | 通过 | 离开后存活的旧页面 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4/4 | 0 |
| PrimeNG | Aura、Lara、Nora | 12/12 | 0 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32/32 | 0 |

48 个变种均生成完整 Skia 页面帧，宽 1,300 像素，高 5,175 至 5,433 像素。每次核对 9 个示例布局的条目数、列和间距、整行项、动态增删与回写、滑块改变高度后的分配、专用语义样式、7 项语义预览、动效资源及页面弱引用。另验证 PrimeNG Aura 的 Noir 主色和 Shadcn Nova 的 Stone 中性色。7 个展示项均为整行并启用延迟加载。两处专用样式及关键 Setter 通过检查。4 份 XLIFF 的 26 个源字段一致。

macOS arm64 原生窗口使用 620 × 430 DIP、2 倍缩放，按窗口号截图。窗口激活稳定后，基线与候选各自的同状态差异均为 0 像素，高度改变 1 DIP 时差异为 8,048 像素，恢复后为 0。初始、稳定列、实时重排和 RTL 的前后整帧差异均为 0。另检查了条目实际位置、颜色和离场释放。

## 控件性能

Release、1,000 项、4 列。按基线、候选、候选、基线的顺序启动独立进程，每进程两轮，每轮预热 20 次、采样 90 次。逐次测量 UI 线程托管分配，取各轮中位数的中位数。控件微测单独关闭动效，动效另做原生和 Skia 验收。下表降幅按（基线 − 候选）÷ 基线计算。

| 操作 | 基线 B/次 | 候选 B/次 | 降幅 |
| --- | ---: | ---: | ---: |
| 稳定列连续缩放 | 269,456 | 232,232 | 13.81% |
| 单项高度变化 | 69,640 | 32,416 | 53.45% |
| 模拟图片陆续加载 | 53,920 | 16,696 | 69.04% |
| 交替增删 | 72,472 | 5,776 | 92.03% |
| 实时重排连续缩放 | 269,456 | 232,232 | 13.81% |

首次布局另覆盖 100、1,000 和 3,000 项。常规采样的实时重排 CPU 中位数波动较大，首次汇总由 466 升至 541 微秒。为排除分层编译干扰，双方均设置 `DOTNET_TieredCompilation=0`，以相同顺序各测 6 轮，每轮预热 60 次、采样 240 次。用 `CLOCK_THREAD_CPUTIME_ID` 测得 UI 线程 CPU 中位数由 486.9 降至 462.3 微秒。机器同时有其他构建任务，时间数据仅描述本次运行。

## Gallery 导航

运行 `AtomUI.GalleryPerformance --showcase masonry --cold-iterations 10 --warmup 5 --iterations 30`，使用 Release 无界面宿主，窗口 1,300 × 900。时间从 Overview 稳定、触发导航起算，直到目标路由和布局稳定。导航包含整页示例成本。

| 指标 | 基线 | 候选 |
| --- | ---: | ---: |
| 首次导航平均 / 中位 / P95，毫秒 | 12,226 / 11,132 / 18,081 | 7,531 / 7,627 / 13,876 |
| 重复导航平均 / 中位 / P95，毫秒 | 2,148 / 1,598 / 5,550 | 1,076 / 1,054 / 1,805 |
| 首次导航平均分配，KiB | 85,551 | 100,228 |
| 重复导航平均分配，KiB | 84,707 | 99,543 |
| 首屏视觉节点 | 1,564 | 1,642 |

页面新增两张示例卡，重复导航分配量增加 17.5%。两轮系统负载和页面内容存在差异，不把导航耗时变化归因于控件算法。

为区分控件和示例成本，另以原 Gallery 程序集搭配新控件运行 5 次预热和 12 次重复导航。首屏仍为 1,564 个视觉节点，平均分配 84,356 KiB。新增开销集中在 Gallery 页面改动，控件微测的分配降幅不能直接套用到整页。

## 验证范围

- `dotnet build src/AtomUI.Desktop.Controls/AtomUI.Desktop.Controls.csproj -c Release -m:2 --no-restore` 覆盖 net8.0、net10.0、net11.0，零警告、零错误。最初跳过依赖时缺少 net8.0 和 net11.0 的引用程序集，带依赖构建后已排除。
- `dotnet build controlgallery/AtomUIGallery -c Release -f net10.0 --no-restore --no-dependencies` 通过，零警告、零错误。
- 控件内原有属性注册和静态构造顺序保持不变。移除面板未使用的离场时长属性及绑定。临时离场宿主独自持有取消源，取代外层的宿主列表。默认布局保留 AXAML 声明、原有模板层级及语义路径，未增加常驻子视觉节点。

仅新增或修改具体控件的行为不符合常驻内核测试准入条件。本次使用系统临时目录中的参数化驱动，复用 GalleryPerformance 的导航、主题切换和渲染入口。已删除临时驱动、专用程序集、对照副本和页面截图。没有在测试项目中新增常驻用例。

## 最终检查

- `python3 .agents/skills/atomui-control-optimization/scripts/check-member-layout.py --path src/AtomUI.Desktop.Controls/Masonry` 检查 7 个文件、2 个控件，问题从 6 项降至 0 项。`git diff --check` 通过。
- `pwsh -NoLogo -NoProfile -File controlgallery/AtomUIGallery.Desktop/scripts/PublishToLocal.ps1 -publishRootPath <临时目录> -runtime osx-arm64 -buildType Release -publishAot true` 通过。实际启动 arm64 可执行文件并核对 Overview 主窗口，随后停止进程。NativeAOT 启动检查覆盖主窗口，48 个变种使用 Release Skia 宿主。ReactiveUI 和 ReactiveUI.Avalonia 分别报告 IL2104、IL3053，未发现 Masonry 相关警告。

定向验证发现内部布尔属性命名不符合 BOOL001，改为 `IsLayoutChangedObserved` 并同步两处读取。此次只调整内部名称，沿用更名前的渲染、性能和 NativeAOT 证据。临时解决方案中的依赖默认回落到 Debug 后与 net8.0 目标不匹配，最终按仓库约定继承 Release 配置。

```bash
Configuration=Release ShouldUnsetParentConfigurationAndPlatform=false \
python3 scripts/verification/test.py run --configuration Release --scope iterate \
  --path src/AtomUI.Desktop.Controls/Masonry \
  --path controlgallery/AtomUIGallery/ShowCases/Layout/Masonry
```

清理后的定向验证返回 `iteration-passed`，耗时 123.286 秒。Generator 379 项、GalleryBase 5 项、Gallery 42 项，共 426 项通过。未运行全仓回归。NativeAOT 临时发布目录、启动检查脚本和截图均已清理。

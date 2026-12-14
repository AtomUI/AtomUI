# ScrollViewer 桌面控件优化验收

2026-12-14，用户审阅方案并回复“我同意”后，从 `release/6.0` 的 `8613a94d8` 创建
`optimize/ScrollViewer` 和 `/Users/chinboy/.codex/worktrees/optimize-ScrollViewer/AtomUI`。
本轮允许不兼容重构。主工作区的 Tour 改动未参与。

## 契约与迁移

- 移除 `AbstractScrollBar.UpdateIsExpandedState()`。派生类应移除对应的 override，通过
  `AllowAutoHide`、`ShowDelay`、`HideDelay` 配置原生展开行为。关闭自动隐藏时
  `ScrollBar.IsExpanded` 为真。Lite 滑块的粗细由悬停与按下状态决定，拖动期间离开视口仍显示滚动条。
- 保留 `ScrollViewer.IsLiteMode` 附加属性和 `IsMotionEnabled`。普通模式关闭自动隐藏时预留滚动条区域，
  其余组合内容铺满视口。两套主题保留外层浮层宿主和内层内容宿主。横纵轨道共用各自主题的模板，
  自定义样式应定位 `PART_Track`，不再依赖中间的 `Grid#RootLayout`。
- 删除对 Avalonia 滚动条计时器与展开状态的运行时反射，停止从 Thumb 双向回写展开态。
  每根滚动条独立持有拖动期间的属性值，释放、失捕、替换模板或卸载时撤销。Auto 的缩放订阅随挂载与可见性模式释放。
- 内容呈现器转发 `ContentTemplate`。空内容时，Avalonia 的排列路径会跳过视口与内容范围更新。
  内部 `ScrollViewportPresenter` 仅在没有子控件时通过两个静态 `UnsafeAccessor` 调用原有属性 setter，
  让视口、范围和滚动位置使用同一条通知路径。升级 Avalonia 时须复核这两个非公开签名与空内容行为。
  参考本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签。

## 原始场景与验收

使用同一工作树先后构建的 Release 产物、macOS arm64、.NET 10、AtomUI Window 与 Skia Headless。
`AtomUI.Performance --verify-scrollviewer-states` 原有三条断言读取了外层浮层宿主。
保留 260 × 120 容器、640 × 900 内容和双轴溢出，改查实际的 `PART_ScrollContentHost` 并核对视口和两根滚动条。
默认尺寸下占位视口为 252 × 112，覆盖视口为 260 × 120，外层浮层位置不随内容移动。

| 操作 | 基线 | 重构后 |
| --- | --- | --- |
| Lite 拖动中换 Viewer 或滚动条模板，再于外部松开 | 新模板仍显示滚动条 | 两种路径均恢复隐藏 |
| 纵向拖动时横向收到完成事件 | 纵向滚动条提前消失 | 纵向拖动结束后才隐藏 |
| 关闭自动隐藏 | 原生展开状态为假 | 展开状态为真，隐藏的 Lite 分隔角保持透明 |
| 点击透明分隔角 | Panel 拦截命中 | 交由下方内容处理 |
| 0.8 DIP 范围从 1× 移至 2× | 范围仍为 0 | 重新显示，回到 1× 后隐藏 |
| 显式 Visible、逻辑滚动只剩一项 | 有效范围被压为 0 | 分别保留 0.8 和 1 |
| 已有上限 3，随后写入 NaN | 上限变成 NaN | 保留 3 |
| 滚动 170 后清空 240 × 910 的内容 | 两套主题均残留 790 的纵向范围 | 两者的偏移与可滚动范围均归零 |
| 为字符串指定高 375 的内容模板 | 显示默认文本 | 使用指定模板，内容高度为 375 |

复核 1、1.25、1.5、5/3 和 2 倍缩放下一物理像素阈值。5/3 倍下保留历史窗口条件，
内容高 700、视口高 699.6 时隐藏，视口高 699 时显示。此项使用模拟缩放，未在 Wayland 实机运行。
行内左中右三个点命中内容，容器宽度 97% 处命中右侧翻页轨道。另测键盘定位、触控手势、惯性开关、
延迟拖动、双轴翻页、内外滚动链开关、局部 Token 覆盖与清除、动效开关、重挂和回收。
消费路径包括 ListBox、TreeView、ComboBox、TextArea、TabControl、DataGrid、IndicatorScrollViewer 和 FloatButton。

## 设计语言

复用 Gallery 的 `DesignLanguageVariants.All`，在同一窗口切换语言、风格、明暗与密度。
每个变体组合普通与 Lite、自动隐藏开关，检查视口、轨道间距、圆角、静止与交互颜色、滑块尺寸、
滚轮、拖动和释放，并核对实际生效的语言、风格与变体。

| 设计语言 | 风格 | 明暗 × 常规与紧凑 | 基础场景 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 16 |
| PrimeNG | Aura、Lara、Nora | 12 | 48 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 128 |

- 48 组共 192 个场景，2,016 项断言通过。逐组提取四个主视口静止时的渲染像素，与相同输入的基线比对，
  48 组摘要均相同。边界 16 项、扩展 83 项、Token 18 项在基线分别失败 9、4、1 项，最终均通过。
  八轮挂载、卸载与重挂后，32 个 Viewer、滚动条、滑块与浮层弱引用均已释放。
- 9 个自有 Token 分别覆盖和清除。Indicator 的 2 DIP 轨道原先裁剪了 8 DIP 宽的滑块，
  横向起点为 −3，1×、2× 下修改圆角均无像素差。滑块按轻量厚度取值后，起点为 0，宽度为 2，
  将圆角从 1 改为 0 时有 2 个像素变化。拖出 Indicator 的视口，透明度由原来的 0 改为 1，松开后回到 0。
- 2× macOS 原生窗口用 NSWindow 编号截图，核对运行时程序集 SHA-256 与工作树 Release 产物一致。
  首次抓取曾遇到标题栏从未激活切到激活，丢弃这组采样。窗口激活并预热后同态差 0 像素，
  水平位移 1 DIP 后差 26,701 像素，恢复后差 0。按 Ant Design 浅色、PrimeNG Aura 深色、
  Shadcn Vega 深色、Shadcn Rhea 深色紧凑、回到 Ant Design 浅色的顺序实测，
  五次滑块中心颜色与 Token 合成值的通道差均为 0。实窗共 11 项通过，已人工核对关键帧。
- `--verify-scrollviewer-states` 通过。补充运行 `--verify-floatbutton-states` 时浮层创建和清理未报错。
  其中独立的 FloatButton 徽标替换场景在原版和新版均有三项失败，涉及计数徽标转圆点时的数量、
  旧徽标视觉父级以及禁用徽标后的清理。该场景直接实例化 FloatButton，未改动其徽标实现或断言。

## 性能

同机比较 Release 产物。复用 `AtomUI.Performance --suite scrollviewer` 的十个场景。
每根已展开模板的滚动条减少一个单子项 Grid。桌面主模板在同一个 Token 过渡集合里控制滑块区域和分隔角的透明度。
两个滚动条模板分别复用横纵方向的结构。产品源码增加 315 行、删除 604 行，新增一个内部内容呈现器，
删除一个反射适配器，未增加公开类型或拆分 partial 文件。

控件初测在分层编译期间出现较大耗时波动，且无溢出时分配略增。将桌面分隔角的过渡并回 Viewer 后，
两侧统一使用 `DOTNET_TieredCompilation=0`、`--count 150`，每个场景预热 5 个实例，
五对独立进程交替先后顺序。下表按每个场景根节点取五轮中位数，批量场景分别含 8 个和 4 个 Viewer。
分配降幅按（基线 − 新版）÷ 基线计算，使用未取整的数据。

| 场景 | 毫秒 | 分配 KiB | 分配降幅 | 视觉节点 |
| --- | ---: | ---: | ---: | ---: |
| Default.NoOverflow | 0.541 → 0.301 | 130.1 → 129.2 | 0.7% | 10 → 10 |
| VerticalAuto.Overflow | 0.727 → 0.619 | 229.1 → 212.7 | 7.2% | 19 → 18 |
| BothAuto.Overflow | 1.402 → 0.710 | 326.7 → 286.9 | 12.2% | 28 → 26 |
| LiteAutoHide.Overflow | 1.536 → 0.792 | 320.6 → 286.3 | 10.7% | 28 → 26 |
| NormalNoAutoHide.GalleryPanel | 1.722 → 1.236 | 493.4 → 483.3 | 2.0% | 42 → 41 |
| HorizontalDisabled.VerticalAuto | 1.050 → 0.496 | 225.6 → 209.2 | 7.3% | 19 → 18 |
| BothDisabled | 0.347 → 0.276 | 131.0 → 130.0 | 0.8% | 10 → 10 |
| OverlayScope.Requested | 0.986 → 0.577 | 240.7 → 224.9 | 6.6% | 22 → 21 |
| Batch.TextBoxLike | 13.031 → 9.268 | 2627.8 → 2354.5 | 10.4% | 225 → 209 |
| Batch.PopupListLike | 5.920 → 3.958 | 1281.8 → 1153.4 | 10.0% | 113 → 105 |

两侧计时离散度较大，例如双轴溢出原版为 0.749～3.029 ms，新版为 0.572～1.193 ms。
十组分配和节点数的变化可复查，计时仅描述本机样本，不能据此推算滚动帧率或整页加速比例。

Gallery 采用包含 13 个 ScrollViewer 声明的 FloatButton 页，保留原有高度和溢出条件。
`AtomUI.GalleryPerformance --showcase floatbutton --cold-iterations 10 --warmup 5 --iterations 30 --timeout-ms 30000`
以默认 JIT 配置测量从 Overview 导航至页面布局稳定的耗时。

| 导航样本 | 均值 ms | 中位数 ms | P95 ms | 平均分配 KiB | 页面视觉节点 |
| --- | ---: | ---: | ---: | ---: | ---: |
| 原版首次进入，第一批 | 1,053.22 | 1,046.96 | 1,224.77 | 116,127.80 | 906 |
| 原版首次进入，复测 | 1,449.09 | 1,273.22 | 2,264.59 | 116,145.90 | 906 |
| 新版首次进入 | 1,052.70 | 1,055.52 | 1,194.91 | 115,994.69 | 899 |
| 原版重复进入，第一批 | 244.19 | 223.32 | 318.90 | 114,848.84 | 906 |
| 原版重复进入，复测 | 210.48 | 201.06 | 249.28 | 114,849.26 | 906 |
| 新版重复进入 | 226.18 | 210.98 | 333.21 | 114,729.16 | 899 |

新版重复进入平均分配减少约 120 KiB，视觉节点减少 7 个。重复进入均值和中位数在两批基线之间，
P95 高于两批基线。当前样本不足以判定整页耗时有稳定改善，长尾耗时是仍需注意的风险。

为复核长尾，固定同一套 Gallery 运行文件，只替换 `AtomUI.Controls.dll` 与 `AtomUI.Desktop.Controls.dll`，
将预热增至 15 次、重复导航增至 60 次。均值 212.04 → 210.77 ms，中位数 203.88 → 201.01 ms，
P95 255.73 → 261.83 ms。分配 114,841.25 → 114,713.58 KiB。P95 仍高 6.10 ms，
差距随批次变化，不宣称页面提速。

## 发布与清理

- Release 控件与性能工具构建 0 警告、0 错误。通过 `PublishToLocal.ps1 -runtime osx-arm64 -buildType Release -publishAot true`
  完成 Gallery NativeAOT 发布和产物校验。启动 Mach-O arm64 程序后看到 1300 × 900 主窗口，
  观察 10 秒后结束进程，运行日志为空。ReactiveUI 与 ReactiveUI.Avalonia 各报 IL2104、IL3053，
  没有 ScrollViewer 专属警告。原生发布验证启动，功能矩阵运行于 JIT。
- 对共享、桌面 ScrollViewer 和 IndicatorScrollViewer 三个目录执行成员审查，15 个 C# 文件、6 个识别出的控件，
  无问题。核对了属性注册和静态初始化顺序。相关源码、状态工具和反射审计文件注释检查无违规。
- 复用既有状态工具并校正检查对象。共享反射审计移除已删除适配器的路径，其他检查仍保留。
  未新增常驻控件测试，临时驱动、截图、原始采样、发布目录及专用进程在最终模块验证前清理。
  未执行全仓回归。

```sh
ShouldUnsetParentConfigurationAndPlatform=false python3 scripts/verification/test.py run \
  --scope iterate --configuration Release \
  --path src/AtomUI.Controls/ScrollViewer \
  --path src/AtomUI.Desktop.Controls/ScrollViewer \
  --path src/AtomUI.Desktop.Controls/Primitives/IndicatorScrollViewer \
  --path tests/AtomUI.Controls.Tests/FixedAvaloniaMemberRetentionTests.cs \
  --path tools/performances/AtomUI.Performance/Suites/ScrollViewer/ScrollViewerStateVerification.cs
```

清理后模块验证耗时 128.005 秒，Release 构建 0 警告、0 错误，8 个测试类共 474 项通过，
其中 Controls 34 项、Generator 440 项。状态为 `pending`，仅余 `performance` 的自动登记。
[测试策略](../../../scripts/verification/test-policy.json)未为此通用专项注册 verifier，
[执行器](../../../scripts/verification/affected/runner.py)要求与登记命令逐项匹配。
实际场景及同基线对比见上表，未改动策略或手写通过凭据。

验收后，用户授权提交本轮全部改动，合入 `release/6.0`，在主线复验后删除本次分支和工作树。

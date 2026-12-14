# ArrowDecoratedBox 重构与桌面验收

2026-12-14，用户审阅方案后回复“我同意，按上述方案创建分支和 worktree，开始优化重构，所有设计语言和相关变种都要验证，完成后通知我。”
上海时间 11:57 从本地 `release/6.0` 的 `1f556d405` 创建 `optimize/ArrowDecoratedBox` 与
`/Users/chinboy/.codex/worktrees/optimize-ArrowDecoratedBox/AtomUI`。用户在验收后另行授权本地提交、合回主线、验证和清理。

## 变更范围

布局和绘制由 [Popup 与箭头框的实现说明](../../controls/desktop/other/popup/implementation.md) 维护。
[范围日期](../../controls/desktop/data-entry/date-picker/implementation.md) 只提供候选偏移，最终排列统一应用显式锚点和圆角限制。
[箭头 Token](../../controls/desktop/data-display/info-flyout/token.md) 和
[专用样式](../../controls/desktop/data-display/info-flyout/semantic-part.md) 保持各自的定制入口。

- 公开控件、属性、12 个方向、9 个专属 Token、模板必需部件及 `:bordered` 保留。
  `GetMaskBounds()` 返回最近一次已排版的主体，首次布局前为空。需要新几何的调用方在布局后读取。
- 内部阴影协议只保留可空的 `GetArrowDecoratedBox()`。菜单、树形菜单、ToolTip 和 ColorPicker 直接提供当前框体。
  删除重复的几何转发、翻转标记和双月浮动开关。内部方向为只读状态。桌面 `ArrowPositionDecorator` 负责停靠占位，
  基类负责排列箭头，原有模板部件与语义样式仍可达。
- PrimeNG 三个预设的 `FlyoutHost.MarginToAnchor` 使用 `UniformlyMarginXXS`，默认 4 DIP，影响使用该默认值的宿主，
  包括没有箭头的 FlyoutHost。保留实例覆盖和 ToolTip 的独立间距。没有修改跨仓 Mobile 源码。
  核对了相邻 AtomUI.Mobile 的 Popover、Slider 气泡对共享类、属性、部件和定位求解器的依赖。

## 复现与结果

在 macOS arm64、net10.0、Release 下，使用系统临时目录中的同一参数化驱动和真实 AtomUI Window。
通过项目引用构建，保留基线运行程序集做前后对照，核对实际加载的桌面程序集散列。
检查了本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1 标签下布局、模板和弹层定位代码。

| 场景 | 基线 | 重构后 |
|---|---|---|
| 同帧 Bottom → Top → Bottom | 遮罩 Y 为 −6，主体为 0 | 两者均为 0 |
| 方向变化后读取顶点 | 框体从 (309, 202) 移至 (0, 0) | 位置不变 |
| 单箭头测量 | 创建填充、描边两条路径 | 仅计算轮廓参数 |
| Maia 带框 FlyoutHost | 专用样式命中，箭头仍为白色 | 箭头显示指定填色，保留一体描边 |
| 已打开时重套模板 | 旧容器弱引用存活，堆根指向模板选择器监听链 | 同一检查可回收，关闭后宿主、框体、箭头和容器弱引用均释放 |
| Maia 范围日期，起始→结束→起始 | 1× 起始箭头 x=12，侵入 26 DIP 圆角 | x=26，带时间与不带时间均通过 |
| 760 DIP 窗口右侧，双月面板横移 | 起止输入框 x=447、601，箭头 x=12、166 | 箭头 x=447、601。601 DIP 宽时间面板水平翻转后也跟随活动端 |
| 树形弹层与 DataGrid 树筛选 | 阴影比主体高 10 DIP，分别为 96/86、148/138 | 两者都按主体边界绘制 |
| PrimeNG 顶部弹层反复触碰翻转边界 | 1× 的上、下、上三次箭头间距均为 0 | 三次均为 4 DIP |

`dotnet Test.dll skia tests perf timing` 的相同断言在原版失败 9 项，重构后 147 项通过。
`skia edges` 独立复现双月面板滑动，原版失败 5 项，包含两个圆角断言和三次指向断言。
`skia extra hosts` 原版失败 5 项，分别为三次翻转间距与两处树形阴影。
旧版在 `skia timing matrix` 中有 12 项间距失败，对应 PrimeNG 的所有配置。
测试中改变最小高度 Token 后必须恢复默认主题，避免 96 DIP 的最小高度污染下一组 76 DIP 的几何断言。

## 主题与间距

按运行时请求核对语言、样式、命名主题、外观和密度。每个样式均交叉浅色、深色与标准、紧凑两种密度。

| 设计语言 | 样式或命名主题 | 配置数 | 方向样本 |
|---|---|---:|---:|
| Ant Design | Default、Daybreak Blue | 8 | 96 |
| PrimeNG | Aura、Lara、Nora | 12 | 144 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 384 |
| 合计 | 12 种样式及一个命名主题 | 52 | 624 |

用户标出的 Popover 和 Open 按钮保留 760 × 520 DIP 窗口、按钮坐标、顶部定位和默认动效。
在 PrimeNG Aura 浅色下，仅覆盖间距为 4 DIP 再清除，1× 实测箭尖净距为 1 → 4 → 1 DIP。
2× 原生窗口在修改后测得 PrimeNG 全部 12 组的箭尖布局净距为 4.5 DIP，主体间距为 14 DIP。
箭头底部与内容框重叠半个 DIP。另以 PopupRoot 验证上、下、左、右四个方向。

`dotnet Test.dll matrix` 以 `screencapture -l` 采集 2× 原生画面。同状态、平移 1 DIP、恢复的像素差分别为
0、1981、0。基线 13 次弹层不可见的检查单独记录，另一次观测到窗口失焦时触发关闭，未将失败帧用作弹层对照。
取消每次采样重复激活后，52 组非钉住弹层、隐藏箭头和 624 个位置的原生检查共 2148 项通过。
该轮在双月滑动修正前完成。滑动修正后复核三种 PrimeNG 浅色预设和四向原生 PopupRoot，
`dotnet Test.dll nativeGap matrix popup` 共 139 项通过。
基础箭头区域的原生前后对比有 30 个像素通道差超过 8，最大 17，集中在箭头斜边抗锯齿区域。隐藏箭头区域没有超过阈值的差异。

最终程序集 `8ad1f9cf2a98`（SHA-256 前缀）用 `dotnet Test.dll skia edges extra tests tokens hosts matrix`
完成 2584 项断言，无失败。Skia 在 1× 下的校准差为 0、843、0。52 组基础箭头区域与同环境基线逐像素相同，
隐藏状态也相同。Popover 区域按通道差超过 8 统计，只有 PrimeNG 的 12 组发生变化，主体净距均为 14 DIP，
箭头布局净距均为 4 DIP。另在 1.25× 和 1.5× 下用 Ant Design 浅色标准、PrimeNG Nora 浅色标准、
Shadcn Maia 深色紧凑各测 12 个位置，检查接缝与箭头命中。

- 逐个改写 9 个专属 Token，分别在无框或带框路径验证像素有变化。检查根背景改色复用几何、移除和恢复边框、
  重新指定锚点、短边居中、非对称圆角、非有限偏移、隐藏恢复、关闭中重开和语义样式实际填色。
- 26 个联动场景覆盖 DatePicker、RangeDatePicker、TimePicker、RangeTimePicker、两种 ColorPicker、ToolTip、Tour、
  PopupConfirm、DropdownButton、SplitButton、普通 Flyout、菜单和树形 Flyout、两种 DataGrid 筛选 Presenter、
  折叠 SideNav 和 TopNav，以及左右阅读方向各四个放置场景。检查可见性、主体和箭头命中、阴影边界及间距。
  DataGrid 使用真实筛选 Presenter 和弹层，未覆盖表格数据筛选业务。
- 窗口失焦与关闭动画会影响画面采样。首轮窗口失焦、临时驱动错误读取标题栏底色和最小高度未复原的结果不作为通过依据。
  在固定窗口、相同输入和有效采样区域复测，保留默认动效。

## 分配与耗时

使用同一 Release 驱动 `skia perf timing`，顺序为基线、重构、重构、基线。箭头测量、锚点移动、同位置重排和改色
预热 100 次后取七轮中位数。PrimeNG Aura 的真实 FlyoutHost 使用 11 个实例，分别计首次打开、关闭后再次打开、
每个实例连续 40 次锚点间距变化。耗时统计同步调用和布局，不包含动画等待。分配取 UI 线程计数。

| 场景 | 基线每次分配（B） | 重构每次分配（B） | 基线每次耗时（µs） | 重构每次耗时（µs） |
|---|---:|---:|---:|---:|
| 创建并测量箭头 | 2928 | 1648 | 11.64–15.21 | 6.01–7.67 |
| 移动锚点 | 952 | 824 | 16.19–28.68 | 14.59–15.14 |
| 同位置重排 | 0 | 0 | 5.50–11.22 | 5.80–5.85 |
| 背景改色 | 200 | 200 | 3.16–7.15 | 5.61–5.62 |
| 首开 | 213248–214088 | 206184–207416 | 2463–2747 | 2183–2915 |
| 重开 | 130240–130800 | 124976–125112 | 1569–2603 | 1344–1534 |
| 间距变化 | 1038–1102 | 1012 | 3.23–9.04 | 3.09–6.65 |

按（基线 − 重构）÷ 基线，创建并测量箭头的分配减少 43.7%，移动锚点减少 13.4%。
首开、间距变化、背景改色耗时波动较大，未据此推算页面加速比例。以上为双月横移修正前的配对测量。

最终程序集再次运行 `skia perf timing`，46 项状态检查通过。单次分配依次为 1648、824、0、200、207032、124976、
1012 B。该轮与 NativeAOT 构建并行，只用于核对分配和状态。

## 工程检查

- `dotnet build tools/performances/AtomUI.GalleryPerformance -c Release -f net10.0 --no-restore`
  成功，0 警告、0 错误。最后一次构建耗时 59.01 秒。
- 通过 `check-member-layout.py --path` 逐项检查全部改动后仍存在的 14 个 C# 文件，涉及 9 个控件，0 项问题。
  公共属性注册顺序和默认值保留，菜单事件移入事件区，不依赖后置静态字段。方向初始值对应 `ArrowPosition.Bottom`。
  仅新增内部停靠占位器、缩减后的内部接口文件与此验收记录，未新增公共类型、Token 或 Gallery 示例。
- `pwsh -NoLogo -NoProfile -File controlgallery/AtomUIGallery.Desktop/scripts/PublishToLocal.ps1 -publishRootPath <临时目录> -runtime osx-arm64 -buildType Release -publishAot true`
  通过还原和原生输出校验。Mach-O arm64 主程序 SHA-256 前缀 `18d9e4dd9c1d`，以发布目录为工作目录启动，
  确认 1300 × 900 的 Gallery 主窗口和概览页内容后停止。ReactiveUI、ReactiveUI.Avalonia 分别报告
  IL2104 和 IL3053。发布版只做启动检查，控件矩阵使用上述 Release 驱动。
- 临时验证仅针对本次控件改动，未增加常驻测试。驱动、专用构建产物、截图、差分基线、堆转储和发布临时目录均已清理，
  验收进程已退出。未运行全量回归，未验证其他平台的原生宿主。

清理后的模块验证使用以下命令。

```zsh
paths=(
 src/AtomUI.Controls/Primitives/ArrowDecoratedBox
 src/AtomUI.Controls/IArrowAwareShadowMaskInfoProvider.cs
 src/AtomUI.Controls/IShadowMaskInfoProvider.cs
 src/AtomUI.Desktop.Controls/Primitives/ArrowDecoratedBox
 src/AtomUI.Desktop.Controls/Primitives/ShadowsAwareContainer.cs
 src/AtomUI.Desktop.Controls/DatePicker/DualMonthArrowDecoratedBox.cs
 src/AtomUI.Desktop.Controls/DatePicker/Themes/RangeDatePickerTheme.axaml
 src/AtomUI.Desktop.Controls/Flyouts/MenuFlyoutPresenter.cs
 src/AtomUI.Desktop.Controls/Flyouts/TreeViewFlyoutPresenter.cs
 src/AtomUI.Desktop.Controls/Tooltip/ToolTip.cs
 src/AtomUI.Desktop.Controls/Popup/Popup.cs
 src/AtomUI.Desktop.Controls/Popup/PopupUtils.cs
 src/AtomUI.Desktop.Controls.ColorPicker/ColorPickerPopupRootFrame.cs
 src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Stages/PrimeNGOverlayTokens.cs
 src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Stages/PrimeNGToolTipTokens.cs
)
opts=()
for f in "${paths[@]}"; do opts+=(--path "$f");done
python3 scripts/verification/test.py run --scope iterate "${opts[@]}"
```

结果为 `iteration-passed`，耗时 104.696 秒。23 个输入映射到 5 个测试项目的 18 个测试类。
Controls 34、PrimeNG 32、Shadcn 30、Generator 451、GalleryBase 5，共 552 项通过。
共享基元和控件根目录没有更细的映射，执行器选择了相应的完整归属测试集。
`git diff --check` 和变更文档的相对路径检查通过。本记录对应提交前的验收结果。

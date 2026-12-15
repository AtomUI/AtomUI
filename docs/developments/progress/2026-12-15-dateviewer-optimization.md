# DateViewer 优化验收

以 `release/6.0` 的 `c5f9ed08a` 为基线。2026-12-15 19:12（上海时间）用户回复「我同意」，授权创建
`optimize/DateViewer` 和 `/Users/chinboy/.codex/worktrees/optimize-DateViewer/AtomUI`。
本次仅在该工作树内研发。公开表头属性的迁移见[控件变更记录](../../controls/desktop/data-entry/date-viewer/changelog.md)。

## 操作证据

使用当前源码构建的 Release net10.0、GalleryApplication 和 AtomUI 窗口。日期取自 Gallery 的 2026 年 10 月示例，
单值面板设 10 月 5 日至 11 月 20 日并禁用周末。原始回归用例有 11 项断言失败，扩展用例有 19 项失败，
其中含相同问题在不同选择单位的重复检查。

| 操作 | 原版 | 修订版 |
| --- | --- | --- |
| 10 月 15 日在下界向前翻页 | 可执行，跳至 9 月 | 命令禁用，直接执行仍在 10 月 15 日，0 次会话刷新 |
| 同一约束下向后翻页 | 3 次会话刷新 | 进入 11 月，1 次刷新 |
| 在当前日期悬停再选择 | 4 次刷新，未通知预览结束 | 1 次刷新，悬停值和空值各通知一次 |
| 周一起始的周模式，从周四 15 日按右键 | 一行 7 个焦点标记，实际回到 12 日 | 整周选中与单格焦点分离，实际到 16 日 |
| 10 月 31 日跨到 11 月 1 日 | 两个日期格标为焦点 | 只有 11 月面板所属日期格定位 |
| 只有结束日期时点选开始日期 | 丢失已有结束日期 | 补齐另一端，两个端点按当前单位规范化并排序 |
| 左键按下后翻月再松开 | 选中同位置的新日期 | 旧按压取消，选择保持为空 |
| 范围 Content，宽 880 DIP、间距 16 DIP | 两个正文各 372，标题各 288 | 正文、标题各 432，间距 16 |

## 主题切换与回收

中间版本采用 UniformGrid。PrimeNG Aura 从标准切换到紧凑密度时，列宽保持 252 DIP，间距由 16 改至 8 DIP，
表头宽 512 DIP，正文仍占 520 DIP。原版在相同历史下两处均为 512 DIP。Aura、Lara、Nora 合计 9 组对齐断言失败。
双列 Grid 将间距变化纳入重新测量。机制对照使用本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.1.6 源码，验收使用项目实际依赖 12.2.1。

单独重套模板、挂卸 4 轮后，控件、旧面板、会话和旧日期格均可回收。紧接 Picker 操作执行时，仅处理 Dispatcher
任务后仍有控件和会话存活。保持操作顺序，按 GalleryGuardProbe 推进渲染帧、处理队列并强制回收，4 个对象均释放。
独立运行 Gallery 路由 `--audit --audit-showcases dateviewer --leak-check 3`，旧页面存活 0/3。

## 性能对照

Release net10.0，Skia Headless，预热 40 次。每轮构造、悬停和范围预览各取 240 次，翻页和选择各取 100 次。
输入为同一日期面板会话的同步操作，耗时终点是操作返回，不含后续呈现和设备输入延迟。
原版和修订版交替运行 5 对。前三对测量会话重构，末两对使用修正间距的 Grid。各场景的每次分配量在五轮内一致。
单值和范围的默认视觉后代数分别为 562 和 1,088，包含 42 和 84 个日期格。

| 操作 | 原版 B/次 | 修订 B/次 | 减少 B/次 | 降幅 | 各轮中位耗时的中位数，μs，原版 → 修订 | 各轮 P95 的中位数，μs，原版 → 修订 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 单值构造 | 13,216 | 7,824 | 5,392 | 40.8% | 23.9 → 15.8 | 28.7 → 19.0 |
| 单值悬停 | 12,320 | 7,864 | 4,456 | 36.2% | 273.5 → 197.6 | 530.5 → 609.7 |
| 跨月范围预览 | 31,202 | 22,651 | 8,551 | 27.4% | 1,236.5 → 695.2 | 129,618.8 → 85,362.1 |
| 前后翻月 | 74,168 | 55,136 | 19,032 | 25.7% | 1,951.1 → 880.2 | 174,026.0 → 135,996.9 |
| 单值选择 | 59,728 | 19,864 | 39,864 | 66.7% | 844.7 → 385.0 | 120,132.3 → 85,504.8 |

机器同时运行多项构建，耗时尾部波动较大。单值悬停 P95 在 5 对中 4 对降低，但各轮 P95 的中位数升高，
修订版该项在 145.5 至 35,995.6 μs 间波动。只以稳定的分配量降幅和重复刷新次数为收益依据。

## 最终程序集与界面验证

工作树 Release net10.0 桌面控件与共享日期程序集和驱动实际加载文件分别一致，桌面程序集 SHA-256 前缀
`66833abc021fc97b`。产品构建 0 警告、0 错误。外部临时驱动直接引用 Gallery 产物，
C# 编译器提示 ReactiveUI.Avalonia 的 Avalonia.Controls 引用由 12.0.4 统一到项目的 12.2.1。

- 核心复现 11/11，操作、宿主、重挂回收及 Gallery 共 111/111。包括五种选择单位、闰日、跨年周、RTL、
  周号无障碍名称、左右边缘及中间命中、模板优先级、可变禁用委托、同值重选和事件顺序。
  英文、简中、繁中和巴西葡语分别核对有效周首及周选中行。
- Calendar 月末截断和范围条几何、LunarCalendar 内容、DatePicker 直接提交与待确认取消、
  RangeDatePicker 双面板预览及带时间单面板通过。Gallery 复用已有 8 个 ShowCaseItem，
  生成的单值和范围单元格 Style 命中 42、84 个格子，Bold 与 Tag 均有效。原示例未使用已改名的表头属性。
- 按 Gallery 的 DesignLanguageVariants.All 切换主题，每组验证实际设计语言、样式、明暗、密度、
  日期格状态、范围预览和恢复、标题对齐及 Content 宽度。Ant Design Default 4 组，PrimeNG Aura、Lara、
  Nora 共 12 组，Shadcn Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea 共 32 组。总计 528/528。
  PrimeNG Aura 紧凑模式头部与正文恢复为相同的 512 DIP。48 张 Skia Headless 的 Compact 布局帧中 46 张
  与原版 RGB 一致。Ant Design 紧凑密度的浅色、深色分别在右侧月份标题文字边缘出现 10、16 个像素差异，
  每通道最大相差 1 个色阶。
- macOS 原生 AtomUI 窗口，890 × 830 DIP，2 倍缩放。首轮有一帧尚未稳定，延长首次采样前的等待后重做完整校准。
  相同状态像素一致，1 DIP 扰动可检出，恢复后差异归零。用 NSWindow 编号采样 Ant Design、PrimeNG Lara 深色紧凑、
  Shadcn Maia 浅色标准和实际 DateViewerShowCase。四个样本均与原版一致。跨月悬停预览使用 Headless 注入与断言。
- 成员审计 `src/AtomUI.Desktop.Controls/DateViewer` 和 `src/AtomUI.Controls.Shared/Dates`，31 文件、6 控件、0 提示。
  原有 DateViewer 属性注册及 RangeDateViewer 的 AddOwner 顺序保留。控件自身构造时初始化会话，托管选择仍归宿主管理。

## 发布与清理

使用临时最小消费程序执行 `dotnet publish -c Release -r osx-arm64`，启用 PublishAot，引用工作树中的
Desktop 控件与 Ant Design 取值包。Grid 变更后停止旧版编译，重新发布最终版。启动 Mach-O arm64 可执行文件，
确认 `ControlRegistrationRuntime.IsTrimmed` 为 true。通过表头边界和翻页、单值及范围单元格创建、补全范围、
Calendar 和农历渲染、DatePicker 和 RangeDatePicker 打开检查。该发布验证使用 Headless 平台，原生窗口截图另由桌面宿主采集。

控件操作和渲染用例按临时验收处理，不新增常驻测试。已删除验收驱动、截图、专用测试程序集、AOT 工程和发布目录。

## 清理后的模块检查

`python3 scripts/verification/test.py run --scope iterate --configuration Debug` 显式指定
`src/AtomUI.Controls.Shared/Dates`、`src/AtomUI.Desktop.Controls/DateViewer` 和
`src/AtomUI.Desktop.Controls/DatePicker/Themes/DatePickerPresenterResources.axaml`，追加
`tests/AtomUI.Generator.Tests/BuildInfrastructure/ReflectionBoundaryTests.cs`。
结果为 `iteration-passed`，224.193 秒。共享日期目录缺少专用映射，按工具选择运行所属共享项目的 284 项测试。
生成器反射边界与主题检查 382 项通过，无剩余专项义务。对照实际改动文件的计划，复用 Debug net10.0 产物，
用精确筛选补跑 LocalizationGeneratorDeterminismTests 2 项、AtomUIGalleryModuleTests 3 项。共 671 项通过，
无失败或跳过。`git diff --check` 通过。未执行全仓回归。

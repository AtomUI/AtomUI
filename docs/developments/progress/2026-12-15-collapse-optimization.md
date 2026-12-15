# Collapse 桌面控件重构与验收

2026-12-15 用户审阅方案后回复「我同意」，授权从本地 `release/6.0` 的 `c5f9ed08a`
创建 `optimize/Collapse` 和 `/Users/chinboy/.codex/worktrees/optimize-Collapse/AtomUI`，上海时间 19:16 创建。
范围为共享层、桌面控件与主题、ColorPicker 直接消费路径、Gallery、文档及专项工具。
移动端仓库和共享动效实现不在本次修改范围内。

## 基线

对照本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1 标签，核对选择模型、非虚拟面板、
容器清理和自动化。对照 `/Users/chinboy/Projects/ReferenceProjects/ant-design` 的 6.7.0 标签核对面板契约。
原版 `--verify-collapse-states` 报告四项失败。正文呈现器位于内容框内，旧检查直接读取视口的 Content。
其余三条用 Border 查询 PixelAlignedBorder。专项改用实际类型、名称及模板归属。
原版成员布局检查覆盖八个文件、四个控件，报告十六处问题。

## 功能与回收

临时驱动直接引用此 worktree 的 Release 项目，SDK 10.0.403、net10.0，宿主为 AtomUI Window。
原版运行 `Driver.dll test life more sem` 的 50 项检查有 19 项未达到目标，其中含新 API 的预期差异。
旧版展开后重新套用模板并保留面板，再执行强制 GC，标题外框、箭头按钮、正文外框、正文呈现器、视口仍存活 5/5。
修改后同组部件存活 0/5。空模板期间旧按钮不再切换面板。

- 先展开第三项再展开第一项，启用手风琴时原版保留了第三项。现在按视觉索引保留第一项。
- 原版数据标题显示整条记录，禁用数据仍可操作。移除和替换时新条目的标题、可用性现在来自数据本身。
  移动和更换模板保留已做出的选择，新增项单独读取初始选择。ColorPicker 读取初始分组、点击色块及展开另一组均通过。
- 组与单项显式设置零间距时原版仍显示默认值。两级覆盖改用可空值，清除后回到当前组或主题。
- 自定义正文模板原先收到 TextBlock。现在收到原始字符串，自动化名称优先使用标题，展开操作可重复调用。
  触摸在标题内横向拖动 50 DIP 后释放不再切换面板。

## 输入几何

先保留原始嵌套面板、展开状态及标题栏复选框。无绘制的 Headless 后端对 102 × 24 DIP 复选框的中心
(51, 12) 命中标题底板，独立放置时同一横向位置同样不勾选，指示器可以勾选。
仅将绘制切换到 Skia 后，64 × 24 DIP 复选框中心 (32, 12) 命中 TextBlock，复选框独立与嵌入时均能勾选。
右侧 93% 位置 (59.52, 12) 在文字外，嵌入时命中标题底板并错误收起，独立放置时不操作。
此次修正由附加内容呈现器接住可聚焦控件未绘制的空隙，保持附加控件的输入范围。

## 视觉与动效

原生窗口使用 700 × 640 DIP、2 倍缩放。首次采样在系统负载较高时只得到未绘制的窗口，作废。
增加实际渲染帧确认与预热后，按 NSWindow 编号捕获。同状态、水平移动 1 DIP 和复位的差异为
0、11,144、0 像素。原生动效单独使用默认动效并核对 6 项，等高切换采到 7 个共存帧，
两视口合计均为 153.5 DIP。不等高反向切换时采到 64.5 与 113.5 DIP，反转、关闭动效与重挂终态均正确。

## 行为重构后的复验结果

运行 `Driver.dll skia test life more contracts sem palette matrix` 及相同参数的 osx-arm64 NativeAOT 产物。
JIT 与 NativeAOT 各通过 4,777 项。连续交互后在提交绘制前立即 GC，旧部件仍存活 5/5。
保留操作历史，执行一次 Headless 渲染时钟 tick 后 GC，旧部件存活 0/5。独立运行生命周期用例也通过。
JIT、发布输入、Gallery 的桌面控件程序集 SHA-256 前缀均为 `713d363e153f42da`。

| 主题入口 | JIT | NativeAOT | 原生截图 |
| --- | ---: | ---: | ---: |
| Ant Design 默认与 Daybreak Blue | 8/8 | 8/8 | 8/8 |
| PrimeNG Aura、Lara、Nora | 12/12 | 12/12 | 12/12 |
| Shadcn Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32/32 | 32/32 | 32/32 |

每个入口覆盖浅色、深色及各自紧凑模式。状态矩阵在同一窗口切换主题，检查生效的资源、四种尺寸、三种外观、
标题活动色、位置、单开多开、分隔线和圆角。另测品牌色和 Shadcn 中性色输入、局部 Lara 深色作用域。
四种专用语义部件样式用 AXAML 验证真实 Setter。原生窗口矩阵在附加内容命中修订前采集，检查不含附加操作的
三种外观、展开正文、标题接缝和禁用项，共 4,899 项通过。复看 Daybreak Blue 和 Lara 深色紧凑、Luma 浅色，
标题与正文相接处没有白色缺口。

命中修订后按相同位置复验。文字、指示器点击独立勾选，(59.52, 12) 的事件来源改为附加内容呈现器，
勾选和面板开合均不改变。指示器触摸和空格操作也不改变面板开合。
额外 `skia input` 的 9 项通过，含选择双向回写、方向键、正文输入、重套模板和笔轻击。
笔使用 Avalonia 的 Pen 指针和路由轻击事件，未使用实体笔。

Gallery 通过当前工作树的 `AtomUI.GalleryPerformance --audit --audit-showcases collapse` 走真实侧栏路由。
首次 Skia 快照发现标题截断，且首项状态与说明不符。修订后为 1300 × 2964，首项已展开且自定义间距标题完整。
13 张示例卡片，四种界面语言各 58 个资源键，英文源一致。截图底部只覆盖最后一张整行卡片的部分区域，
四个语义部件另有样式命中检查。未手动打开源码抽屉。切离三次，旧页面存活 0/3。

## 性能与间距样式复核

精简间距选择器前，交互采样使用同一临时驱动和相同依赖清单，比较保存的 `c5f9ed08a` 与本次构建，逐项核对共享控件、
桌面控件和 ColorPicker 程序集哈希。关闭动效隔离同步布局，3 个面板交替切换首项，
每个进程预热 120 次、测量 400 次，按 AB、BA、AB、BA、AB 交替运行。每次分配从 8,357.76 B 降至
7,997.76 B，五轮均减少 360 B（4.31%）。各轮耗时中位数的中位数 52.62 → 52.71 微秒，P95 的中位数
66.83 → 85.92 微秒。两侧 P95 各轮分别为 63.83–250.58 和 67.62–254.12 微秒，方向不一致。
该组不含 GPU 上屏时间，未确认提速或稳定的耗时退化。

首轮创建对照有 8 个场景的每根分配上升 0.06% 至 0.52%。标题和正文原先在每个尺寸分支重复判断是否覆盖，
并为每个面板创建两条间距模板绑定。把主题默认值合入现有样式，显式覆盖统一由两个条件 Setter 负责，
仅在实际覆盖时建立模板绑定。保持十组数据、模板结构、激活动效和视觉节点数量不变。
单轮复测三面板收起每根比原版少约 14 KiB。配对结果以工作区专项回执中的三轮数据为准。

精简后的桌面控件程序集 SHA-256 前缀为 `978efa1328a582dd`。补测覆盖三种外观、四种尺寸、组与单项覆盖、
零值、清除、主题默认值、四个专用样式及标题栏复选框。52 组配置在 JIT 下通过 3,329 项。
680 × 620 DIP 原生窗口按相同配置通过 3,433 项。重复拍摄、偏移 1 DIP 和复位差异依次为
0、23,348、0 像素。复看 Nora 深色紧凑与 Luma 浅色，标题接缝与附加操作位置正确。
Gallery 重新采样仍为 1300 × 2964，切离三次旧页面存活 0/3。
最终 osx-arm64 NativeAOT 发布输入与本轮 JIT 程序集哈希相同。发布产物运行 52 组配置，3,329 项检查全部通过。

## 清理与模块验证

临时控件验证、辅助工程、发布副本、原生帧和 Gallery 快照已清理，无新增常驻控件单测。
保留原有性能工具的等价场景与状态验证，以及用于校验专项映射的脚本测试。成员审查覆盖
`src/AtomUI.Controls/Collapse`、`src/AtomUI.Desktop.Controls/Collapse` 与
`src/AtomUI.Desktop.Controls.ColorPicker/ColorPickerCollapse.cs`，9 个文件、4 个控件，0 项问题。
选择模式默认值在静态构造时注册，实例构造后由选择模型响应集合变化。默认面板工厂先于元数据覆盖初始化。
源码注释和相对链接检查通过。没有拆分控件主文件。

在清理后的 Release 工作树执行下列入口。专项回执记录 10 个场景、每批 60 根、3 轮交替采样。
工作区 `.artifacts/verification/specialist.json` 保存对照与状态检查，`.artifacts/verification/latest.json` 保存模块结果。

```sh
export ShouldUnsetParentConfigurationAndPlatform=false
python3 scripts/verification/test.py check --id performance-collapse --configuration Release -- python3 scripts/verification/performance/verify_collapse.py
python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path src/AtomUI.Controls/Collapse \
  --path src/AtomUI.Desktop.Controls/Collapse \
  --path src/AtomUI.Desktop.Controls/Properties/AssemblyInfo.cs \
  --path src/AtomUI.Desktop.Controls.ColorPicker/ColorPickerCollapse.cs \
  --path src/AtomUI.Desktop.Controls.ColorPicker/Themes/ColorPickerPaletteGroupTheme.axaml \
  --path controlgallery/AtomUIGallery/ShowCases/DataDisplay/Collapse \
  --path tools/performances/AtomUI.Performance/Suites/Collapse \
  --path scripts/verification/test-policy.json \
  --path scripts/verification/performance/verify_collapse.py \
  --path scripts/verification/tests/test_policy_contracts.py \
  --include-test tests/AtomUI.Generator.Tests/BuildInfrastructure/ReflectionBoundaryTests.cs
```

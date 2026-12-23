# AtomUI 6.4.0 预览版与 release/6.0 实窗验收

2026-12-23 · Windows x64 · **最新分支视觉验收未通过**

## 最新分支复测

已在远端核对 `origin/release/6.0` 为 `a5cb9b5defc61b948dbe5e1c1b9cd9ae01ef10ed`，下称 C。与 `v6.4.0-preview.2`（A）相差 1 个提交。本轮按用户要求排除 Gallery，独立构建并运行 `AtomUI.Desktop.Controls.Window`。未修改工作区产品代码。

**更正**　初次评估检查了标签是否在控件范围内、选项值是否存在，查看截图时漏掉了字形底部被截断。97 条主窗口状态断言通过，只能证明被测状态与外框符合预期。用户标注的两行、三列全部复现文字下沉及底部裁切。对现有证据追加逐标签的笔画、对齐和留白检查后，C 在两轮独立采集均返回失败。

### 红框复现

AntDesign，150% 缩放，默认动效。每行分别在 Select、TreeSelect、Cascader 中放入 HHH 和 Ava。字号 14，标签使用的字体与同窗参考一致。下列数值以未缩放的原生帧为准，正数表示向下偏移。画面中 `24 (1,5)` 表示宿主高 24 DIP、上内边距 1 DIP、下内边距 5 DIP。

| 条件 | A 的字形高度 | C 的字形高度 | C 相对标签中心 | C 相对关闭图标中心 | 裁切结果 |
| --- | --- | --- | --- | --- | --- |
| 24 (1,5) | 15 px | 12 px | +4 px | +4.5 px | 18 / 18 个样本少 3 px |
| 24 (3,3) | 15 px | 14 px | +5 px | +5.5 px | 18 / 18 个样本少 1 px |
| 24 (0,0) | 15 px | 15 px | +3 px | +3 px | 笔画完整，仍偏下 |
| MaxHeight 22 或 Height 22 | 15 px | 15 px | +2.5 px | +2 px | 笔画完整 |
| Height 32 或 Middle | 15 px | 15 px | +3 px | +3 px | 笔画完整，仍偏下 |

红框两行共 3 个选择器 × 2 种内边距 × 2 个标签 × 亮、暗、恢复亮色 3 次取样，共 36 个样本。A 的 36 个样本字形中心偏下 1.5 px，均未裁掉笔画。此前截图中单个标签也能复现。第一张图 C 的第三排 HHH 高 12 px，第三张图 A 的对应文字高 15 px。不能把两版的不同程度偏移算成同样的裁切。

1. **行高与裁剪**　`SelectTagTheme.axaml` 在自定义高度下把自然行高改为 `ConstrainedSizeConverter.LineHeight`。两行都得到 16 DIP 行高。C 的 `SelectResultOptionsBox` 或 `SelectTagAwareTextBox` 实际裁剪高度在 (1,5) 时只有 14.67 DIP，比标签少 2 个物理像素，在 (3,3) 时是 16 DIP。对称内边距也会裁字，单改外框不足以修复。临时副本 N 只把自定义文字行高恢复为自然值，36 个样本全部恢复到 15 px，中心仍偏下 1.5 px。建议统一标签、文本行框与父级裁剪的有效高度，并校验字形和关闭图标的光学中心。
2. **水平留白**　A、C 在无前置图标时都把外层左右各 7 DIP 与文字左右各 4 DIP 叠加。首尾角色不同，文字左边有双层内边距，右侧关闭图标外仅有外层内边距。两版各 63 个 HHH 标签，左边至文字 18 px、文字至关闭图标 11 px、图标至右边 13 px。相邻标签间距均为 6 px。临时副本 H 在 N 的基础上仅去掉文字左侧附加的 4 DIP，三段距离变成 12、11、13 px，标签之间仍为 6 px。建议在 `TagBaseTheme.axaml` 的选择器用法中区分外侧留白与各元素间隔，复验有无前置图标、关闭按钮和 RTL。
3. **复核判据**　每端逐个比较 126 个标签的文字区域与同字同字号参考。浅色和深色分别按 RGB 均值小于 131、大于 134 提取笔画，并核对与实际背景合成后的前景色，通道容差 8。字形低于参考即判裁切。另以 2 px 作为本次对齐复核的告警线，超出即记录，非项目通用标准。C 两轮均检出 36 个裁切、90 个文字与图标偏差告警，63 个 HHH 左右留白差异，三类可重叠。N、H 仅用于定位，H 仍有 18 个 Middle 样本偏下，不能算完整修复。

### 其他原问题在 C 上的状态

| 旧编号 | 复测结果 | 证据与边界 |
| --- | --- | --- |
| A1 | 竖滚动条遮挡已修复 | 66、72 DIP 宽与 22、24 DIP 高交叉，三次主题状态共 12 组，HHH 都与参考一致，35×13 px，亮色 136 个笔画像素及 36 个强色像素，暗色 179 及 37。长文本可横向滚到末尾。 |
| A2、R2 | 已测开合行为通过 | 默认与仅有 PART_Popup 的自定义主体均可点击展开、再次点击收起，移出后释放或丢失捕获均取消。A 自定义主体首次点击失败。 |
| P1 | MaxHeight 外框越界修复，标签内部仍失败 | 仅设 MaxHeight=22 时标签高由 22 降至 20 DIP，底部由越界 1.33 DIP 变成剩余 0.67 DIP。内部裁字与偏移见上表。 |
| P2 | 无标签布局修复，框内文字仍偏下 | 子框高 22，标签为 null 或显式隐藏时，占满 240 DIP 宽。在 24、40 DIP 表单行内 Y 分别为 1.33、9.33 DIP。动态设置 ID 再清空后恢复。空字符串仍留 60 DIP 标签列，和 null 的行为不同。 |
| R1、R3、R4、R5、R6 | 选定场景通过 | 清空后焦点仍在、视口宽 4 DIP，可重输。22 DIP 的非编辑 ComboBox、Cascader、TextArea 均有 HHH。24 DIP DataGrid 的 Colour、Red、HHH 有效文本高度为 21.33 DIP，切换后仍显示。CompactSpaceAddOn 遵守 22 和 24 DIP。全屏标题栏挂载、更换模板、复用和关闭通过。未逐一重跑上一轮列表、候选项、所有主题及生命周期测试。 |
| R7、R8 | 源码对比，未在 C 上重跑包矩阵 | 葡萄牙语集成测试清单和 .NET 11 注册目标自 A 起没有变更，A 的短路径消费测试与发布结果见后文。 |

**另一个漏检点**　对照同窗独立 LineEdit 后发现，单独放置的 FormItem 将预设为 Custom 的输入框绑定成 Middle。`FormContentBinding.Bind` 透传尺寸，默认上下内边距从 0 变为 4 DIP。A、C 两端主窗口的 22 DIP 输入框内文字都偏下 6 px。C 单独对照 24 和 40 DIP 行高及两种主题，内嵌文字均偏下 6 px，同框高的独立输入为 0。只把上下内边距置零，偏移消失。复验应分别检查表单里的子控件和子控件中的字形，另补带 Form 宿主的尺寸继承路径。未将这项归因为本次提交引入。

### 复测证据范围

- 技能清单 A → C 共 19 项。1–8 为技能及历史记录，9、14–19 为三种选择器的共用尺寸和标签路径，10–11 为 ComboBox，12–13 为 FormItem。`summarize_evidence.py` 返回失败，确认 3 类问题。6 组通过、7 组失败，Linux 和 macOS 另记 2 组未运行。A → B 的统计独立保留在后文。
- 使用原生 WGC 按 HWND 取帧，客户区 766×550 DIP，帧 1153×827 像素，步长 4672 字节。所有采用轮的校准同态差 0、移动 1 DIP 差 30、标记外差 0、复位差 0。核对每帧标记、活动状态及 PID。第一次补测出现旧帧标记，已整轮丢弃并重采。初次行高实验加载了未更新的程序集，核对摘要后剔除，重新构建才计入。
- 主窗口 A 进程 31764、C 进程 34456，分别有 51 / 97、0 / 97 条状态断言告警。多标签 A 进程 35576、C 进程 40060 和 35512。补测及表单对照为 34992 和 33808。所有宿主均从对应临时源码的 `.artifacts/bin/Debug/Probe/net10.0` 加载，与同版编译目录逐个比较桌面控件、Core、DataGrid 和图标 DLL 的 SHA-256。桌面控件摘要前缀 A 为 `B31CA431A50EE`，C 为 `99332F48547AD`。行高实验 N 和内边距实验 H 分别为 `04FF1C726F78` 和 `C1DCD6191C59`，均与 C 分开记录。
- 问题结论只覆盖已比对的输入和画面。此前没有对所有控件内部逐像素验证，不能由挂载成功、状态断言、文件覆盖数推导其余视觉表现均通过。

## 原始标签区间验收

按请求从较新的 A 对照到较早的 B。共确认 **12 个独立问题**。其中 8 个仅 B 复现，2 个两端均有，2 个仅 A 复现。按实际发布顺序看，仅 A 复现的两个问题是升级到 preview.2 时应关注的 ComboBox 风险。仅 B 复现的项目包括一项测试清单问题。版本预期差异、临时探针错误及环境阻塞单列。

| 版本 | Git 标签与已解析提交 | 身份 |
| --- | --- | --- |
| A | `v6.4.0-preview.2` · `1cc9b5c2fcdcbbb977624b288064234fc1cca064` | 请求的基线，2026-12-22 |
| B | `v6.4.0-preview.1` · `30eb16d1bfcbda37ad285b98356d87fb1c86ced3` | 请求的目标，2026-12-20 |

B 是 A 的祖先。`git rev-list --count B..A` 为 10，反向为 0。按两棵树直接比较，A → B 共 1,293 个路径，1,074 个修改、219 个删除，含 128 个二进制文件。A 端存在 1,293 个，B 端存在 1,074 个。按 Git blob 内容复核，允许归档产生的 CRLF 差异，未发现错版。最新分支的复测独立记录在本文开头。

### 原始范围结果

| 证据 | 结果 |
| --- | --- |
| 变动清单 | 技能共列出 1,293 项。按要求排除 Gallery 的 208 项，保留 1,085 项。重新汇总 49 组记录，25 组通过、14 组失败、2 组受阻、5 组未运行、2 组不适用、1 组按要求排除。未映射项 0，返回 failed。 |
| 筛选测试 | 生成器、图标与 DataGrid 合计 A 709、B 708 通过。另有 A 的 Python API 检查 18 条、两端生命周期 26 条通过。原始葡萄牙语包集成测试各失败 1 条，A 短路径诊断副本通过。 |
| 原生窗口 | 采用 18 轮共 223 帧，含 72 帧校准。160 条宿主状态断言有 56 次原始告警，逐项归类见下。像素、包和脚本检查独立计数。 |
| 发布包 | 两端共 66 个本地 Release 包。Windows 每端验证 8 个部署组合。A 在最终路径下满足 8 个组合，B 的 .NET 11 完整裁剪与 NativeAOT 注册标志错误。 |
| 尚缺 | Visual Studio 内操作、Linux、macOS 均未实测。尤其未验证 macOS 跨刷新率显示器拖动缩放及 .NET 8 NativeAOT。 |

## 复现记录与修复建议

仅 B 指按请求退回 B 时会丢失的行为。仅 A 归入技能的基线已有问题。下表用相同输入比较两端，每个编号只统计一次。

| 编号 | 出现版本 | 问题与触发条件 | 对照证据 |
| --- | --- | --- | --- |
| R1 | 仅 B | **空输入框光标消失**。按内容定宽，清空后焦点保留。A 单行视口宽 4 DIP，B 为 0。 | LineEdit 的 7 帧闪烁差异 A 66 像素、B 0。#574 的页头、清除键和右侧图标按钮场景两轮删除后重输均复现。 |
| R2 | 仅 B | **默认 ComboBox 二次点击不收起，移出后释放误开**。非编辑态点击两次，A 开再关，B 始终开。移出后释放，A 取消，B 打开。 | 主体命中 AddOnDecoratedBoxContentFrame，丢失捕获两端都取消。 |
| R3 | 仅 B | **紧凑输入及选择器文字纵向裁切**。AntDesign 亮色 22 DIP，HHH 参考 35×13 像素，A 35×13，B 35×6。 | 同字号 112 对中 A 0、B 48 个高度不足。涉及 TextArea、编辑与非编辑 ComboBox、Cascader。 |
| R4 | 仅 B | **DataGrid 紧凑行和列头文字消失**。行和列头 24 DIP。A 的 Colour、Red、HHH 分别可见 16、16、15 像素，B 均为 0。 | 分组标题 Identity 两端都可见。32 DIP 时 B 正文 Red 仅 3 像素，48 时恢复 16。Large 切回 Custom 后重现。 |
| R5 | 仅 B | **列表项和紧凑附加项不遵守自定义高度**。列表和候选弹层均显式使用 Custom，项高 24 DIP。A 实高 24，B 32。 | ListBox、ListView 和两个 CandidateListItem 均复现。CompactSpaceAddOn 设 22 或 24 DIP，A 遵守，B 仍为 32。B 预设 MinHeight 为 32。 |
| R6 | 仅 B | **全屏标题栏内容无法复用**。挂载自定义标题栏后替换模板。A 内容父级清空，可再次挂载。B 替换及关闭后仍指向 FullScreenTitleBarHost。 | 观察内容的 Parent。A 独有的 remount 生命周期用例也通过。 |
| R7 | 仅 B | **葡萄牙语包集成测试清单过期**。B 在包内容断言处失败，实包多出 SearchEdit/pt-BR.xlf，A 已列入并新增 TabControl。 | OfficialPtBrLanguagePackTests 的 AssertOfficialPackageLayouts，B 第 258 行。 |
| R8 | 仅 B | **.NET 11 发布注册模式错误**。以 win-x64、SelfContained=true、TrimMode=full 发布。A 报告 trimmed=True，B 为 False。 | B 的完整版裁剪和 NativeAOT 均报告错误的注册标志。只提前注册步骤后，B 的完整裁剪模式恢复。 |
| P1 | 两版 | **只设 MaxHeight 时标签越界**。多选 Select 仅限高 22 DIP，A 标签高 22 DIP，起点偏下 1.33，B 偏下 5.33。 | A / B 内容可见 15 / 5 像素，A 显式 Height=22 时标签缩为 20，垂直中心偏差从 5 减到 2 像素。 |
| P2 | 两版 | **无标签表单保留空列且内容靠上**。宽 240、高 24 或 40 DIP，22 DIP 子输入框。两端 LabelText 为空仍留 60 DIP 空列。 | IsLabelVisible=false 时两端宽度恢复至 240，Y 仍为 0。40 DIP 对照应为 9。动态设置 ID 再清空后空列仍在。 |
| A1 | 仅 A | **紧凑 ComboBox 被竖向滚动条遮挡**。66×22 DIP 可编辑 ComboBox，A 默认 Auto 显示竖条，HHH 仅 27×13，B 无此条但文字纵向受裁。 | A 内容高 20，视口高 19.33 DIP。仅禁用竖向滚动后恢复 35×13。B 两种策略均 35×6。 |
| A2 | 仅 A | **替换模板首次点击不能展开**。用含 PART_Popup 和主体 TextBlock 的非编辑模板，A 首次点击未开，B 打开。 | 两端均命中 TextBlock。A 二次仍闭，B 二次仍开。B 的二次点击表现与 R2 相同。 |

### 责任位置与复验

| 编号 | 责任位置及原因 | 建议修改 | 相邻路径复验 |
| --- | --- | --- | --- |
| R1 | `InputLayoutValues、AbstractTextInput 和内嵌输入框主题`。B 清空后文本测量值归零，内部视口没有为光标保留空间。 | 在单行编辑器共用布局中预留最小光标宽度，保持自动定宽。 | LineEdit、SearchEdit、可编辑 ComboBox 和两种单行 AutoComplete 分别清空、重输、检查焦点及闪烁。 |
| R2 | `ComboBox 指针按下与释放处理`。B 仅在关闭时登记按下，释放时未按实际命中位置复核。 | 绑定同一主指针和主体命中，释放时重新命中，捕获丢失时取消。 | 连续两次点击、移出释放、丢失捕获、编辑态及附加项。 |
| R3 | `输入主题及 CustomizableSizeLayoutHelper`。B 使用预设高度和默认内边距，紧凑高度下实际裁剪链压缩了文本可见区。 | 按内容行高和可用高度收缩主题默认内边距，保留用户显式值。 | 三套主题、RTL、22/24/32/40 DIP，复查笔画、文本与图标中心。 |
| R4 | `DataGridCellTheme、列头主题及 DataGridContentPadding`。B 未按行高收缩默认垂直 Padding，24 DIP 时文字布局高度为零，A 为 21.33 DIP。 | 按单元格和表头实际可用高度设置默认 Padding，保留自定义值。 | 分组表头、行头、普通单元格、24/32/48 和运行时切换。 |
| R5 | `列表项、候选项及 CompactSpaceAddOn 的主题`。默认最小高度优先于显式项高。 | 在 Custom 模式解除预设下限，保持默认尺寸的最小高度。 | 专用项样式、CompactSpaceAddOn、默认尺寸、选中及键盘操作。 |
| R6 | `Window.FullScreenTitleBar、WindowChromeLayer`。B 旧标题宿主未在模板移除和关闭时解除内容所有权。 | 在模板失效和关闭入口清空旧宿主引用，保留可重挂载的内容。 | 依次更换模板、复用、关闭并确认 Parent 和弱引用释放。 |
| R7 | `本地化集成测试`。B 预期清单漏列已打包的 SearchEdit，消费测试未继续。 | 按官方包资源目录更新预期清单并保留精确集合比较。 | 先比较全部 XLF，再测试消费和语言切换。 |
| R8 | `AtomUI.Registration.targets 的 AtomUISetRegistrationPublishMode`。B 在 PrepareForILLink 前才设置开关，晚于 .NET 11 在 _PrepareTrimConfiguration 固化特性开关的时机。 | 在两个准备目标之前设置开关，保留 Mono 后端和工具链条件。 | 在 .NET 11 完整裁剪和 NativeAOT 中检查 trimmed=True，普通构建检查 False，同时复核 .NET 8/10。 |
| P1 | `SelectTagTheme、结果容器与自定义尺寸计算`。仅限高时标签使用的高度上限未扣除实际边框和内部空间。 | 把有效高度限制传给结果容器和标签，并扣除边框及显式内边距。 | Select、TreeSelect、Cascader 的 Height / MaxHeight、非对称 Padding 和换行。 |
| P2 | `FormItem.ConfigureLayout 和 FormItemTheme`。只判断标签可见标志，空文本变更未重算。纵向 StackPanel 和 Auto 行不分配剩余高度。 | 按标签真实存在性重算行列，让内容行占剩余空间，帮助和附加行按需测量。 | 空标签、显式隐藏、动态增删及帮助信息，检查占宽与居中。 |
| A1 | `ComboBoxTextBoxTheme`。A 单行编辑器继承竖向 Auto，内容比视口高约 0.67 DIP 时滚动条侵入末字。 | 在单行编辑器主题禁用竖向滚动，保留横向长文本滚动。 | 66×22、72×22、24 DIP、空文本及长文本末尾。 |
| A2 | `ComboBox.IsBodyHit`。A 只认可匹配弹层穿透元素的 AddOnDecoratedBoxContentFrame，自定义模板没有这个部件时返回假。 | 无装饰框时按所属控件的主体命中回退，排除输入框、清除键、箭头和附加项。 | 替换模板、恢复原模板、点击两次、移出与丢失捕获。 |

## 发布与包消费

通过 `git archive` 独立导出两端源码。桌面测试使用系统 SDK 10.0.300 和 .NET 10.0.8。使用临时 SDK 11.0.101 在独立发布目录执行两端的 `BuildNuGetPackages.ps1`。逐包检查标识、版本、ZIP 完整性和产品目标框架。身份依据为独立的源码归档、版本、还原来源和文件摘要。未把本机构建包当成官方已发布的二进制包。

A 的 `PackageDiagnostics` 是区间新增。两端都用该消费者、Avalonia 12.2.2、独立包源与缓存，并只改变 AtomUI 版本。使用 Windows x64 的还原、编译、发布和运行步骤，复用官方脚本的 `inventory` 和 `verify_restore` 检查包与还原依赖。每端 11 处生成器载荷摘要一致。每个组合检查 4 个工程的依赖来源、3 个类库的分析器和 API 输入、x64 PE 头、程序摘要、运行输出。普通编译的 .NET 8 和 10 单独用相应已安装运行时启动，避免 .NET 11 向上滚动影响版本判断。

| 目标 | 普通编译 A / B | 完整裁剪 A / B | NativeAOT A / B |
| --- | --- | --- | --- |
| .NET 8 | 符合 / 符合 | 短路径符合 / 符合 | 仅 macOS arm64 主机适用 |
| .NET 10 | 符合 / 符合 | 符合 / 符合 | 符合 / 符合 |
| .NET 11 | 符合 / 符合 | 符合 / R8 | 符合 / R8 |

表中“符合”仅指程序行为与部署标志。普通编译应为 `trimmed=False dynamic=True`，完整裁剪为 `True / True`，NativeAOT 为 `True / False`。各程序另检查 `CLOCK_PASS frames=1`、`GENERATED_API_PASS` 与 `THEME_PASS White -> #ff141414`。B 的两个 .NET 11 发布程序报告 `False / True` 和 `False / False`，均返回零。只在诊断副本把 B 的注册目标提前至 `_PrepareTrimConfiguration` 前，完全相同的 B 包重新裁剪后报告 `True / True`，三项行为仍通过。未对实验副本另跑 NativeAOT。

A 的最终构建未出现分析器警告。B 配合 A 新增的 PublicAPI 基线产生 RS0041、RS0016、RS0017，涉及注册方法和资源键返回签名。B 没有通过 A 的零警告要求。发布说明已列明该迁移，不重复记为缺陷。

包级 API 审查按发布规则从 B 到 A 执行。A 的 release.py 在临时归档中运行，将 HEAD 与基线解析固定到两端已核实的 SHA，源码差异查询显式使用 B 和 A。未生成或改写审查基线。33 对包布局相符，SDK 返回 0 条 CP 诊断。提取 B 250,812 条、A 251,007 条公开声明记录，审查 1,158 条变动事实。部署 9 条、生成 API 3 条、图标 845 条、布局 10 条、页签 291 条，五组规则和审查摘要一致，清单 SHA-256 为 907af6fae085882cbfce9560013e364392b266eee0f20c565601036e8b379327。

### 初测与复测分开记录

- A 原始 `OfficialPtBrLanguagePackTests` 在消费编译时报 ATOMUIREG014。长路径下 MSBuild 未加载长度达 268、274 字符的资源导入，文件实际存在。单独缩短包根目录后 `AtomUILanguage` 从 16 份增至 18 份，短缓存的完整消费测试通过。B 更早在包清单处遇到 R7，未把它归为翻译缺失。
- A 首次 .NET 8 完整裁剪报 ATOMUIREG007。保留相同包和参数，缩短工程路径后成功。原始路径失败仍保留。Windows 的 .NET 8 NativeAOT 由 ATOMUIREG008 明确限制，未绕过。
- 两端使用 `dotnet msbuild src/AtomUI.Core/AtomUI.Core.csproj -t:GenerateRestoreGraphFile` 分别生成 Debug 和 Release 还原图。A 在 SDK 10 下两种配置均含 net10.0、net8.0，SDK 11 下均再含 net11.0。B 的 Debug 配置仅含 net10.0，且多 DiagnosticsSupport 依赖。未假设实际 IDE 一定触发异常。

## 实窗方法与数据质量

Windows 10.0.26300，Win32，144 DPI，150% 缩放。每端同一套临时 `AtomUI.Desktop.Controls.Window` 探针，使用框架输入路由、原始动效和窗口内弹层。通过 HWND 和 PID 绑定 Windows Graphics Capture，读取 D3D BGRA8 原生帧。客户区 766×550 DIP 对应 1149×825 像素，帧 1153×827，行跨度 4672 字节。取样映射为 `x = 2 + 1.5 × DIP`、`y = 1.5 × DIP`，逐帧核对活动状态、三枚定位标和递增帧标。

每轮先做同态、水平移动 1 DIP、复位校准。采纳轮的像素差均为 0、30、0，标记区外差异为 0。A 的表单首次采样复位差 8024 像素，整轮剔除并重跑。下表只统计采用轮。`layout` 的 7 条是主题状态断言，独立像素复算见 R3。原始告警包括临时探针错误和重复条件。

| 版本 | 场景 | PID / HWND | 帧数 | 状态断言 | 原始告警 |
| --- | --- | --- | --- | --- | --- |
| A | layout | 28916 / 0x1108EE | 18 | 7 | 0 |
| A | actions | 35196 / 0x21096C | 13 | 36 | 7 |
| A | grid | 29968 / 0x400818 | 9 | 1 | 0 |
| A | extra | 2548 / 0x1E0808 | 16 | 5 | 1 |
| A | more | 10704 / 0x400968 | 19 | 3 | 1 |
| A | confirm | 8520 / 0x3F004E | 7 | 4 | 0 |
| A | dates | 36636 / 0x68087E | 6 | 14 | 0 |
| A | multi | 40376 / 0x13094C | 18 | 2 | 0 |
| A | forms | 34780 / 0x520226 | 7 | 12 | 10 |
| A | 合计 | 9 个进程 | 113 | 84 | 19 |
| B | layout | 26952 / 0x1307C8 | 18 | 7 | 0 |
| B | actions | 39820 / 0x14908B4 | 10 | 28 | 14 |
| B | grid | 32308 / 0x480986 | 9 | 1 | 0 |
| B | extra | 39572 / 0x5405CA | 16 | 5 | 3 |
| B | more | 14772 / 0x8F0818 | 19 | 3 | 3 |
| B | confirm | 40144 / 0x9008A0 | 7 | 4 | 3 |
| B | dates | 39712 / 0x240874 | 6 | 14 | 4 |
| B | multi | 38012 / 0x380882 | 18 | 2 | 0 |
| B | forms | 12140 / 0x2B0934 | 7 | 12 | 10 |
| B | 合计 | 9 个进程 | 110 | 76 | 37 |

每轮核对实际加载的 `{A 或 B}/.artifacts/bin/Debug/Probe/net10.0/*.dll` 与同版 `.artifacts/bin/Debug/net10.0/` 对应程序集 SHA-256。下表展示前 16 个十六进制字符。

| 版本 | Desktop.Controls | DataGrid | Core | Icons.AntDesign |
| --- | --- | --- | --- | --- |
| A | 311ADCC4D5D2BF12 | CDCF81A827A0E28B | 8623ECEE1B7F7D22 | D3F27E0A9585F01F |
| B | CF9CAF8055503813 | 6943394EF98A015C | A1545F1CBEDE1B79 | 86E8E7C1F79E0E71 |

- 每端 14 帧布局，覆盖 AntDesign、PrimeNG.Aura、Shadcn.Vega 明暗，PrimeNG 亮色取 RTL。22 DIP 默认内边距、24 DIP 零内边距，另有 AntDesign 亮色 32 和 40 DIP 对照。每帧 28 个控件加 2 种分页、参考文字及图标。对前 12 个输入按控件、实际文字节点和祖先裁剪区域求交。浅色取 RGB 均值小于 131、深色大于 134 的笔画，低于同字号参考高度超过 2 像素时告警。A 有 168 个同字号样本，B 有 112 个，余下 56 个因字号不同未计入配对。A1 的单变量试验以同一原生区域可见笔画宽度复核。
- 8 个输入均能键入 HHH。#574 使用 CardTabControl 页头、初值 Feie 1、清除按钮和保存图标，两轮各退格 6 次，中间重输 123456。TextArea、AutoCompleteTextArea 和 Mentions 的文字节点宽度为 0，视口仍约 14.67 DIP。每端分别采样三种控件的 7 帧，均观察到 2×33 像素的光标闪烁，排除这 6 条按零宽节点判定的误报。
- 初轮 ListView 输入类型错误及初轮 DataGrid 未绑定数据分别触发告警。重建有效列表项并给列绑定数据后，用已挂载的 Red、HHH、Colour 和 Identity 重新取证。首次候选项实验仅设置输入宿主为 Custom，弹层仍使用默认尺寸。正式对照显式设置弹层列表和专用项样式。初版可编辑框样本没有文本，改为挂载后设值并确认 HHH，再测遮挡。
- 生成器过滤组为 PublishBuildContractsTests、ControlTokenRuleRegistrationGeneratorTests、DesignLanguageRegistrationGeneratorTests、TokenResourceKeyGeneratorTests、MigratedFamilyAnalyzerGateTests、ThemeAssetConsumptionAnalyzerTests、ThemeResourceDictionaryTests。DataGrid 使用实际测试命名空间复跑，两端各 119 条，重复执行不累加。未运行全量回归。
- 生命周期两端各测 multiple-to-tags、group-reset、group-divider-switch（TopNav 和 SideNav）、filter-multiple-clear、column-group-teardown、cancel-close-reenter、password-reveal-detach、reject-then-close-active、overflow-mutate-reopen、tab-strip-selection、show-hide-reopen-close。A 加测 tab-menu-replace-reopen-detach 和 full-screen-title-bar-remount。常规窗口关闭测试与 R6 的更换模板后关闭路径分开统计。

## 逐变动索引

编号使用本次技能生成的 `change-N`，区间含两端。用上述 A、B 完整 SHA 及项目技能的 `collect_changes.py` 可再生成编号。多条记录可以引用同一个路径。共享表示仅核对静态事实，各系统的实际运行状态另列。显示检查覆盖所列输入与状态，未穷举所有交互、独立系统弹窗及外部网页。

| 场景 | change 编号 | 平台 | 状态 | 范围、操作及证据 |
| --- | --- | --- | --- | --- |
| docs | 1-17,230-307,311,1293 | 共享 | 通过 | 核对社区模板、双语指南、变更记录、开发记录、控件与发布文档。变动 Markdown A 91 份、B 71 份，提取的本地相对链接均找到对应文件。YAML 解析通过。未在线提交工单或触发工作流。 |
| build-files | 18-21,308-310,312-325,326-328,416-419,1264,1268-1271,1273-1289 | 共享 | 通过 | 比对 MSBuild、生成器、注册、测试策略与包契约。XML/JSON 解析、Python 编译，核对版本依赖与两份 API 评审规则。 |
| gallery-excluded | 22-229 | 共享 | 按要求排除 | Gallery 及其浏览器宿主共 208 项由用户排除。控件实测使用独立的 AtomUI 窗口。 |
| language | 395-398,1267,1272 | 共享 | 通过 | 检查页签菜单源文件与葡萄牙语资源。文件内 ID 唯一，配对的语言键集一致。消费端另见 R7 及短路径复测。 |
| icons | 419-1264 | 共享 | 通过 | 逐文件比较生成图标、入口与目录生成器。843 个图标的差异均为 #nullable enable，几何表达式逐一相同。 |
| ui-source | 329-415,1265-1266,1290-1292 | 共享 | 通过 | 复核控件、主题、平台实现和生命周期测试的变化。custom_sizing.py 两端各扫描 378 个 AXAML、391 个主题，A 0、B 40 个候选。仅作筛查。 |
| core-tests | 18-21,326-327,416-419,1264,1268-1271 | Windows | 通过 | A 589 + 1、B 588 + 1 条通过。生成器七组过滤测试和 Icons.Shared 的 IconCatalogGeneratorTests。 |
| grid-tests | 329-335 | Windows | 通过 | 两端各 119 条通过。DataGrid 测试工程，FullyQualifiedName~AtomUI.Desktop.Controls.Tests.DataGrid。 |
| review-tests | 309-320,322-324 | Windows | 通过 | A 新增的 API 审查脚本 18 项通过，状态检查 6 组模拟输入通过。unittest discover -s scripts/verification/tests -p test_api_breaks.py。Symbols.csproj 在 SDK 11 下编译成功。 |
| themes | 336-355,359,364-375,377-389,392,409-410 | Windows | 通过 | 两端各 14 帧布局，切换 AntDesign、PrimeNG.Aura、Shadcn.Vega 的亮暗状态，再回到初始主题。每端 7 次主题状态检查通过。布局、操作、补样、表格四组的可视挂载检查 A 587、B 582 次，未发现登记根节点空尺寸。 |
| other-inputs | 339-340,345,352,366-375,380-384,392 | Windows | 通过 | 核对日期及时间单值与区间、数字框、步进器、OTP、单选、分段、分页、图标按钮。布局帧与额外的纯文本及 SaveOutlined 按钮对照，确认挂载和内容。部分只做显示检查，见限制。 |
| menus | 360-365,390-391,393-409 | Windows | 通过 | A 生成 5 条页签菜单命令，固定项限制向左关闭。右键选择与取消、逐项否决生效。关闭其他项触发两次回调并移除 1 项，关闭全部移除 2 项。TabStrip 前后各移除 1 项。A 的 SideNav 弹层从默认 160 调到 312 DIP，实测 312。 |
| tab-contract | 393-408,1267 | Windows | 通过 | 宿主允许关闭时，显式禁止和未指定两项在 TabControl、TabStrip 中均为 A 假/真，B 真/真。两端各 4 个容器实查。A 的新菜单入口、权限契约和 B 缺少新属性属于版本预期差异。 |
| typing | 336-338,342-344,347-355,359,374-375 | Windows | 通过 | 8 种输入在两版均可键入。多行 TextArea 清空后仍有光标。每端连续观察 7 帧，TextArea 均有 2×33 像素的闪烁区，视口约 14.67 DIP。长文本横向滚动两端均到末尾，偏移约 386.8 DIP。 |
| selection | 336-338,356-358,376 | Windows | 通过 | 两端自动补全列表均有 2 个已挂载的候选项。Down、Enter 选中 One 并关闭，IsDropDownOpen 为假。 |
| lifetime | 329-335,341,347-351,356-358,360-365,385-415,1290-1293 | Windows | 通过 | Release 所有选定的 owners 路径通过，A 14 次、B 12 次。AntDesign.Light.Normal，每条路径 1 轮，含两条 A 专有路径。旧版未包含新标题栏路径。 |
| mac-resize | 327-328,411-415,1265-1266 | macOS | 未运行 | 需用不同刷新率的主副显示器测 macOS 拖动缩放、切屏与结束时的时钟恢复。当前只有 Windows 主机。已审阅时钟、窗口的原生回调及释放链。 |
| win-mac | 328,411,1265-1266 | Windows | 不适用 | macOS 原生拖动缩放不适用于 Windows。Win32 没有对应的 AppKit 分发链。 |
| linux-runtime | 18-21,308-327,329-410,412-1264,1267-1293 | Linux | 未运行 | 未在该系统运行桌面 A/B、构建及消费者验证。只有 Windows 运行环境。平台专用行为须在对应系统复核。 |
| macos-runtime | 18-21,308-327,329-410,412-1264,1267-1293 | macOS | 未运行 | 未在该系统运行桌面 A/B、构建及消费者验证。只有 Windows 运行环境。平台专用行为须在对应系统复核。 |
| native8 | 18,326-327,1273-1289 | Windows | 不适用 | Windows 未执行 .NET 8 NativeAOT 验收。A 两个路径均返回 ATOMUIREG008，Native8 仅支持 osx-arm64 主机构建 osx-arm64 或 osx-x64。 |
| mac-diag | 18,326-327,1273-1289 | macOS | 未运行 | 官方诊断脚本和 .NET 8 NativeAOT 的 IL2037 仍待验证。verify_package_diagnostics.py 要求 macOS arm64。 |
| check-R1 | 336-338,342-344,347-355,374-375 | Windows | 失败 | 见 R1 的对照数据及复验步骤。 |
| check-R2 | 342-344,374-375 | Windows | 失败 | 见 R2 的对照数据及复验步骤。 |
| check-R3 | 336-345,347-355,359,374-375,377-381,385-389,410 | Windows | 失败 | 见 R3 的对照数据及复验步骤。 |
| check-R4 | 329-335,377-379 | Windows | 失败 | 见 R4 的对照数据及复验步骤。 |
| check-R5 | 336-338,356-358,376-379 | Windows | 失败 | 见 R5 的对照数据及复验步骤。 |
| check-R6 | 412-415,1290-1292 | Windows | 失败 | 见 R6 的对照数据及复验步骤。 |
| check-R7 | 1267,1272 | Windows | 失败 | 见 R7 的对照数据及复验步骤。 |
| check-P1 | 385-389,410,341,377-379 | Windows | 失败 | 见 P1 的对照数据及复验步骤。 |
| check-P2 | 346,351,378 | Windows | 失败 | 见 P2 的对照数据及复验步骤。 |
| check-A1 | 342-344 | Windows | 失败 | 见 A1 的对照数据及复验步骤。 |
| check-A2 | 342-344,374-375 | Windows | 失败 | 见 A2 的对照数据及复验步骤。 |
| packages | 18-21,308,325-326,416-420,1264,1267 | Windows | 通过 | A、B 各 34 个 Release 构建步骤，分别输出 33 个包。核对 66 个 ZIP 完整性、nuspec 名称及版本、产品框架列表，并对消费工程各 11 个 AtomUI 缓存包逐包比对 SHA-256。 |
| restore-graph | 19-21,326,1268 | Windows | 通过 | A 的 AtomUI.Core 在 Debug 与 Release 的 frameworks 节点相同，B 不同。GenerateRestoreGraphFile 在 SDK 10、11 各执行两版两种配置。B Debug 只有 net10.0 并额外依赖 AvaloniaUI.DiagnosticsSupport。 |
| vs-ui | 19-20,326 | Windows | 未运行 | 还原图差异已确认，未在 Visual Studio 内切换配置验证缓存复用。本次使用 MSBuild 命令行。 |
| ptbr-path | 1267,1272 | Windows | 受阻 | A 原始葡语集成测试在 Windows 长路径下失败，未将原始命令记为通过。ATOMUIREG014 报 ButtonSpinner.Decrease、诊断副本报 ColorPicker.Cancel。相同资源改用短缓存后可见。 |
| ptbr-short | 1267,1272 | Windows | 通过 | A 独立副本在短缓存下通过 1 条完整消费测试。仅缩短诊断工程的缓存路径，保留消费断言。AtomUILanguage 输入由 16 份变为 18 份。 |
| trim-path | 18,1273-1289 | Windows | 受阻 | A 最初的 .NET 8 裁剪输出路径过长，原命令失败。ATOMUIREG007，待消费路径长 267 字符。移至短根目录，原包和相同断言通过。 |
| check-R8 | 18,326,1273-1289 | Windows | 失败 | 见 R8 的对照数据及复验步骤。 |
| net-publish-a | 18-21,326-327,416-418,1273-1289 | Windows | 通过 | A 的 8 个 Windows 可执行组合在最终路径下符合部署模式，未见分析器或发布警告。net8.0 编译和裁剪，net10.0、net11.0 编译、裁剪和 NativeAOT。检查生成器、分析器、API 文件、可执行文件及运行标记。 |
| api-baseline | 309-320,416-419,1264,1273-1289 | Windows | 通过 | B 使用 A 的新增可空签名基线时出现 RS0041、RS0016、RS0017。对照生成源和 PublicAPI.Unshipped.txt，差异涉及注册方法和资源键重写，属于发布指南列出的签名变更。此项只确认差异归属。 |
| range-values | 345,380-381 | Windows | 通过 | A、B 的日期区间 2026-12-20 到 22、时间区间 12 时 15 分到 14 时 30 分均保留两端值。明暗两种主题，22、24、32 DIP。各 6 次起止值检查通过，并与实际显示交叉核对。 |
| compact-addon | 377,392 | Windows | 失败 | 见 R5 的对照数据及复验步骤。 |
| release-aot-11 | 18,326-327,1273-1289 | Windows | 失败 | 见 R8 的对照数据及复验步骤。 |
| registration-control | 18,1273-1289 | Windows | 通过 | 在诊断副本单独改变 B 的注册时机，.NET 11 发布结果恢复正确。将 AtomUISetRegistrationPublishMode 提前到 _PrepareTrimConfiguration 前，trimmed 从 False 变为 True。 |
| net-publish-b | 18,326-327,416-418,1273-1289 | Windows | 通过 | B 的普通编译及 .NET 8/10 的适用裁剪、原生组合共 6 项部署标志符合。8 个组合均运行，所有包来源校验通过。分析器差异和 .NET 11 两项失败单列。 |
| multiline | 337,349,354-355,359 | Windows | 通过 | TextArea、AutoCompleteTextArea、Mentions 在 A 和 B 都可看见空文本光标。每种分别比较聚焦后的 7 帧，框内通道差值高于 25 的区域均为 2×33 像素。 |
| api-review | 308-320,325,416-419,1264 | Windows | 通过 | 33 个对照包布局验证和审核清单校验通过。release.py 对照 B → A，compare.py 获得 33 个校验标记，SDK 报 0 个 CP，1,158 条事实经规则核对。 |

## 工作区

本次仅保留这份文字验收记录。未改产品代码、未创建分支或工作树、未提交或推送。测试窗口已关闭，临时源码、诊断副本、独立 SDK、包缓存、采集帧和采集程序已清理。

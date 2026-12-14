# RadioButton 桌面控件优化验收

2026-12-14 09:59（上海），用户审阅方案并回复“我同意”后，从本地 `release/6.0` 的 `723934dab` 创建
`optimize/RadioButton` 与 `/Users/chinboy/.codex/worktrees/optimize-RadioButton/AtomUI`。
用户随后要求“一并修复禁用项边框”。选择与迁移规则见[控件文档](../../controls/desktop/data-entry/radio-button/overview.md#81-选择与当前项模型)，
禁用背景的绘制范围见[按钮组方向设计](../../controls/desktop/data-entry/radio-button/option-button-group-orientation-design.md)。

## 验证条件

macOS arm64、net10.0、Release。核对本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的
`12.2.1` 标签下的 ItemsControl、PanelContainerGenerator、RadioButton 与 ToggleButton。数据项容器由框架准备内容和模板，
自带按钮移出时不走生成容器清理回调。动效跟随逻辑父级，组只记录当前项的位置。

在系统临时目录建立一个引用当前工作树的参数化驱动。通过 `dotnet Test.dll test perf` 对照基线，
再用 `test extra`、`positions`、`matrix consumers` 和 `native` 分别验收。原始 39 项断言中有 23 项失败，
其中多项覆盖同一原因。修复后原有和增补的 55 项选择、交互、语义部件与生命周期断言全部通过。

| 场景 | 基线或修复前 | 最终结果 |
| --- | --- | --- |
| 单个按钮点击、再点、清空、写值 | 表单收到 0 次通知 | 分别累计 1、1、2、3 次 |
| 初始选择、清空、晚到数据、换源、重排、移除 | 预选可能覆盖组值，移除后残留旧值 | 显式组值优先，选择跟随移动，移除当前项清空 |
| 修改数据上下文、值类型、相等项、嵌套与已处理事件 | 数据与实际点击位置可能不一致 | 按直属容器定位，重复值按位置跟踪，回调中提交的新值优先 |
| 祖先禁用与单项禁用 | Ant Design 圆点直径分别为 6 和 8 DIP | 两者都为 8 DIP |
| 模板、动效、回收 | 原组动效绑定覆盖单项设置，容器移除后残留数据 | 移出组后解绑，弱引用检查中选项、组、容器和指示器均可回收 |

## 禁用按钮边框与主题

复现用户标出的 Shadcn Mira 浅色紧凑模式。Apple 选中，Pear 可用，Orange 禁用。先绘制组外框的模板在上层又绘制了
零内缩的禁用背景。只把 Orange 背景改为透明，Solid 和 Outline 的上、右、下边均从 `#F5F5F5` 恢复为 `#E5E5E5`。
恢复原背景可重现缺陷。最终在同一原生窗口下，三条边保持 `#E5E5E5`，内部仍为 `#F5F5F5`，按钮仍为 62 × 24 DIP。
20 项位置与交互检查覆盖横竖方向、首中末项、单项、组禁用、重新启用、动态边厚、标签尺寸及禁用点击。

- Skia Headless 使用 AtomUI Window，按已注册的 12 种桌面样式交叉浅色、深色、标准及紧凑密度。
  Ant Design 4 组、PrimeNG 12 组、Shadcn 32 组。比较实际圆点、背景、尺寸和悬停 Token，核对焦点及组选中状态。
  Nora 默认悬停与静止边框同色，单独覆盖悬停 Token 后有 92 个像素变化。
- 禁用末项上、下边检查同组直边，圆角侧边与同位置去底色的参考帧比较，避免把抗锯齿当作缺边。
  修复前 96 个样本均有覆盖或混色，最终 96 个样本全部通过。合计 162 项断言通过，含键盘、换行、主色切换、
  Menu、TreeView、TransferTreeView 与 DataGrid 的单选消费路径。

### 禁用末项全量原生视觉验收

2026-12-14 在 macOS arm64 上复用本工作树的 net10.0 Release 产物。核对控件程序集 SHA-256 后，
在同一个 565 × 390 DIP 的 AtomUI 窗口中按运行时注册表切换主题。各样式都交叉验证浅色、深色和标准、紧凑密度。
桌面端共 48 个样式组合，另覆盖 Ant Design 命名主题 Daybreak Blue 的 4 个组合。全部 52 次主题提交均成功。

| 设计语言 | 样式或命名主题 | 原生画面 | Solid、Outline 禁用末项 | 边框采样点 |
| --- | --- | ---: | ---: | ---: |
| Ant Design | Default、Daybreak Blue | 8/8 | 16/16 | 2,400 |
| PrimeNG | Aura、Lara、Nora | 12/12 | 24/24 | 3,120 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32/32 | 64/64 | 9,264 |
| 合计 | 12 种样式和 1 个命名主题 | 52/52 | 104/104 | 14,784 |

通过 `screencapture -l` 采集 2× 原生窗口。按用户截图保留 Apple 选中、Pear 可用和 Orange 禁用的横排顺序，
分别检查 Solid 和 Outline。按两排按钮的实际位置校准，同状态、偏移 1 DIP、恢复后的像素差在 Ant Design 默认浅色下为
0、7334、0，在 Mira 浅色紧凑模式下为 0、5899、0。窗口标题和焦点提示位于本次边框取样区外。

逐张查看原生截图中的两排按钮，检查共用分隔线、上下边、右侧轮廓、边角及禁用底色。
每组再采集只把 Orange 背景改为透明的同位置参考帧，恢复时核对布局和状态。14,784 个边框采样点与参考帧
均无差异，104 个底色取样均与实际主题值合成结果一致。未再发现底色遮住边框、断边或重复分隔线。

Shadcn 浅色的边框为 `#E5E5E5`，禁用底色为 `#F5F5F5`。深色下分别为 `#232323` 和 `#262626`，
两者接近，描边视觉较弱。边框和底色分别来自设计语言的 `Border` 与 `Muted`，此次未改动配色。
验收范围为桌面内置配置，未扩展到独立 Mobile 控件或自定义色板。临时驱动已退出，截图、对照帧和工具已清理。

## 性能与处置

通过 `AtomUI.Performance --suite radiobutton --count 60` 和 `--suite optionbuttongroup --count 60` 采样。
两套已有状态检查 `--verify-radiobutton-states` 和 `--verify-optionbuttongroup-states` 均通过。
使用 Release 输出目录，工具生成的控件报告标题内配置字样固定为 Debug。控件微基准计时随主机负载波动，
其中部分按钮组用例耗时上升，不能据此断言每种按钮都提速。两套共 19 个场景的单位分配均下降。

| 测量项 | 优化前 | 优化后 | 降幅 |
| --- | ---: | ---: | ---: |
| 普通未选中单项，视觉节点 | 7 | 6 | 14.3% |
| 普通未选中单项，KiB | 75.9 | 68.9 | 9.2% |
| 数据源四项组，KiB | 363.6 | 332.3 | 8.6% |
| 400 项组每次改选中位耗时，µs | 194.76 | 146.74 | 24.7% |
| Gallery 页面视觉节点 | 1074 | 1049 | 2.3% |
| Gallery 首次导航中位耗时，ms | 1438.69 | 1105.88 | 23.1% |
| Gallery 重复导航中位耗时，ms | 266.49 | 221.24 | 17.0% |
| Gallery 重复导航平均分配，KiB | 113666.15 | 113416.94 | 0.2% |

降幅按（优化前 − 优化后）÷ 优化前计算。大组在关闭动效的条件下每轮改选 300 次，预热一轮后取七轮中位数，
每次分配约 5.86 KB，基本持平。普通控件和 Gallery 均使用默认动效。Gallery 使用真实页面，
`AtomUI.GalleryPerformance --showcase radiobutton --cold-iterations 10 --warmup 5 --iterations 30`。
试验性说明文字增大了页面分配，最终保留原示例和文案。

临时驱动、像素文件和采样产物已删除，未新增常驻测试。成员布局检查覆盖 RadioButton 两个源码目录及
`OptionButtonThemeBindings.cs`，共 11 个文件、3 个带属性注册的控件，未发现问题。新增绑定在 AXAML 中编译，
没有新增反射发现、发布配置或链接器入口。未运行 NativeAOT 发布、其他操作系统和全仓回归。

## 清理后模块验证

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Controls/RadioButton \
  --path src/AtomUI.Desktop.Controls/RadioButton \
  --path src/AtomUI.Desktop.Controls/OptionButtonGroup/Themes
```

默认 Debug 验证通过 385 项，耗时 53.383 秒。Release 临时解决方案首次构建时，部分依赖回落到 Debug，
只提供 net10.0，无法供 net8.0 使用。按原路径加 `--configuration Release`，并在单次进程设置
`ShouldUnsetParentConfigurationAndPlatform=false` 保留父配置，Release 模块验证通过 385 项，耗时 75.05 秒。
未修改工程或全局环境。两种配置测试都是 net10.0 的同一组生成器契约，不重复累计。
独立 `dotnet test tests/AtomUI.Generator.Tests/AtomUI.Generator.Tests.csproj -c Release -f net10.0 --filter FullyQualifiedName~AtomUI.Generator.Tests.ThemeAssets.MigratedFamilyAnalyzerGateTests`
通过 385 项，零跳过。源码注释检查、文档相对链接和 `git diff --check` 通过。

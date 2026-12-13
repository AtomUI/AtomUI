# Select 优化与验收

## 基线和范围

2026-12-13，用户对创建方案回复“我同意”后，基于本地 `release/6.0` 的 `fc00e033e` 创建
`optimize/Select` 和 `/Users/chinboy/.codex/worktrees/optimize-Select/AtomUI`，并关联当前会话。
本次允许破坏性变更，迁移见 [Select 变更记录](../../controls/desktop/data-entry/select/changelog.md)。
主工作区在研发期间已前进，本工作树未切换基线。2026-12-14，用户授权本地提交、合入 `release/6.0`，
并在主线复验后删除本次分支及工作树。

本地 macOS arm64、.NET 10、Avalonia 12.2.1、Release。参考本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 对应标签的属性写入和 Headless 帧调度。
复用原 Select 页面、16 张示例卡和语义预览。页面从 39 处 Select 声明增至 41 处，新增两处下划线外观。
四种语言的 XLF 各 105 个键，源文案一致。控件公共声明、主要入口留在主文件，沿用原有选项和异步分工。

## 原始场景与功能

`AtomUI.Performance --verify-select-states` 基线和最终版均通过。移除旧开关抑制字段后，更新该工具的原有开关场景，
用 AtomUI 窗口和公开属性实际展开，等待关闭事件，保留原有断言。独立临时驱动使用同一组选项、真实模板、Skia Headless 与原生窗口。
下表的失败数包括新契约在旧版上尚未实现的情形。

| 操作 | 基线 | 最终版 |
| --- | --- | --- |
| 相同 124 项状态、输入、布局、资源和样式检查 | 97 通过，27 失败 | 124 通过 |
| 初始展开、回调关闭、取消、Alt+方向键和改宽 | 首次 Opening 触发两次，回调可被覆盖，打开后宽度不变 | 等待模板后一次展开，服从回调，跟随实际宽度 |
| 多选集合更新、替换与同键映射 | 重建标签并抢焦点，两个旧选项能重复映射到同一新项 | 保留编辑框、未变化的前后标签和原实例，按源顺序分配未占用条目 |
| 限选 1 个且已绑定禁用项，再打开 | 候选选择模型计数为 0，其他行仍启用 | 宿主计数为 1，已禁用项仍禁用，新出现的行遵守上限 |
| 标签宽度连间距共 157 DIP，面板可用 162 DIP | 提前预留折叠提示，隐藏第二枚 | 两枚均显示，提示占宽 0 |
| 可取消加载、失败重试、超时、切换上下文、卸载 | 内置加载未发出开始事件 | 开始回调可以取消，旧请求不能提交 |
| AXAML 专用语义样式 | 单选输入命中，多选编辑框漏掉 | 13 个部件全部命中，两个编辑框的测试不透明度均为 0.94 |

覆盖过滤、分组、增删改移、重置、选择回调重入、双向绑定、Form、原生校验、隐藏已选项、提交中文文本、换行、RTL、
三档尺寸及 Custom。中文输入检查通过路由文本事件提交，未操作系统输入法候选窗。90 行列表保留 4 行上限，
视口 296 × 128 DIP，内容高 2880 DIP。第二行 296 × 32 DIP，检查祖先、裁剪与实际命中，横向 2%、50%、98% 均可悬停，
滚轮和提交有效。弱引用检查覆盖旧 Select、列表、标签、弹层，均可回收。Gallery 的 `--audit --audit-showcases select --leak-check 5`
报告旧页面存活 0/5，另行用正常延迟加载生成并复核页面快照。

TreeSelect、Cascader 分别通过钉住、保持打开、解除、重开和卸载。额外的 `--verify-cascader-states` 在原版与新版本
均有 24 条相同失败，核对两份完整输出一致。涉及关闭态是否创建视图、编辑框、过滤列表、空状态及各部件卸载，
保留原有失败记录，不计入通过数。未修改 Cascader 的内容创建策略或此专项的断言。

## 设计语言与原生复核

在同一窗口按 `DesignLanguageVariants.All` 的顺序切换，逐组核对生效语言、风格、外观和密度。
每组展示 Single、Multiple、Tags 与四种外观的 12 个组合，检查区域像素、选值和字号。各模式再展开检查候选项、
禁用与关闭，并操作单选、过滤多选、创建标签。每组 51 项，切回起始主题另验 51 项。

| 设计语言 | 风格 | 浅色、深色分别测常规和紧凑 | 检查通过 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 204 |
| PrimeNG | Aura、Lara、Nora | 12 | 612 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 1,632 |

用户标注的截图为 PrimeNG Lara 深色紧凑，左侧单选展开，第二行是 Filled Multiple 和 Tags。
最初矩阵只检查文本与几何，未发现背景重合。补测 384 组常态和 48 组深色悬停、聚焦采样，原版 122 处标签与外框底色相同，
包括 40 处深色常态。加入 `FilledMultipleItemBg` 后 432 处同色数为 0，连同主题和文字可读性检查共 960 项通过。
启用文字最低对比度 6.97∶1。Ant Design 沿用半透明色，PrimeNG 使用更强的表面色，Shadcn 叠加 12% 的文字色。
另测三种语言中通用覆盖、特定覆盖、同级隔离、外观切换和清除后的稳定结果，27 项通过。

原生窗口 7371，780 × 620 DIP，2 倍缩放。运行库 SHA-256 与本次 Release 输出一致。
激活稳定后按窗口编号采样，同状态、偏移 1 DIP 和复位分别变化 0、29,978、0 个像素。三种语言及返回 Ant Design
共 33 项通过。肉眼复核左侧弹层和右侧两栏标签。Lara 深色紧凑字段保留 #27272A，标签改为 #52525B，文字对比度 7.73∶1。
Nova 深色常规字段保留 #262626，原生标签为 #3F3F3F，Skia 为 #404040。

另有一个与上述同色问题独立的绘制差异。在 Ant Design 浅色下连续切换 Filled、Outlined、Filled，
动画未完成时立即清除局部主题，原版和新版本的输入框底色均可能停在 #F6F6F6，重绘后恢复 #F5F5F5。
观测到标签画刷已经恢复 #0F000000，外框动画值与基值不同。等待过渡结束再清除时完全一致。
此次未改共享输入框动画，没有在控件内强制重绘。

## 性能

同配置运行 `AtomUI.Performance --suite select --count 60` 和 `--measure-select-interactions --count 1000`，
各取 5 个进程中位数，使用 Release 路径的 DLL。工具 Markdown 中的 Debug 为固定标签。降幅按（原值 − 新值）÷ 原值计算。
机器并发负载变化明显，耗时为观测结果。控件初次创建的大部分场景每个增加约 2 至 4 KiB，Tags 空值减少 7.6 KiB。

| 场景 | 毫秒/实例 | KiB/实例 |
| --- | ---: | ---: |
| Select.Default.Single.Closed | 16.634 → 8.021 | 994.3 → 997.3 |
| Select.Single.AllowClear.Empty | 14.678 → 8.201 | 976.2 → 979.3 |
| Select.Single.AllowClear.Selected | 8.395 → 6.655 | 986.8 → 989.9 |
| Select.Single.Filter.Closed | 13.209 → 4.513 | 972.9 → 976.1 |
| Select.Single.Filter.PopupMaterialized | 8.935 → 3.996 | 1033.9 → 1038.3 |
| Select.Multiple.Empty | 5.504 → 2.195 | 737.7 → 740.8 |
| Select.Multiple.Selected | 13.334 → 4.471 | 1156.5 → 1159.7 |
| Select.Tags.Empty | 9.861 → 3.36 | 1062.8 → 1055.2 |
| Select.MaxCountIndicator | 8.393 → 4.031 | 1170.2 → 1173.6 |
| Select.ContentRightAddOn | 15.667 → 3.442 | 985.0 → 988.6 |
| Select.AsyncLoading | 8.736 → 2.955 | 977.5 → 980.5 |
| TreeSelect.Default.Closed | 6.438 → 2.943 | 987.9 → 988.3 |
| TreeSelect.Filter.DefaultExpandAll | 10.006 → 3.219 | 985.5 → 985.7 |

| 手柄交互 | 微秒/更新 | 字节/更新 |
| --- | ---: | ---: |
| Select.HandleState.Empty | 190.78 → 106.39 | 4926.0 → 4893.2 |
| Select.HandleState.ClearableSelected | 438.35 → 116.89 | 5770.6 → 5646.3 |

真实 Gallery 使用 `--showcase select --cold-iterations 10 --iterations 30 --warmup 5 --timeout-ms 30000`。
首轮改后冷启动和重复进入均值偏慢，复测未得到一致方向的冷启动差异，重复进入仍有变慢风险。
示例页内容也有调整，不能据此声称页面加速。

| 导航 | 均值 ms | 中位数 ms | P95 ms | 平均分配 KiB |
| --- | ---: | ---: | ---: | ---: |
| 基线 冷启动 | 1559.78 | 1560.66 | 1875.25 | 154488.03 |
| 基线 重复进入 | 441.98 | 400.96 | 581.05 | 155335.65 |
| 改后 冷启动 | 1897.73 | 1701.29 | 2607.28 | 155110.59 |
| 改后 重复进入 | 451.71 | 428.52 | 614.15 | 155166.45 |
| 复核 冷启动 | 1537.29 | 1543.20 | 1696.16 | 153958.49 |
| 复核 重复进入 | 640.22 | 545.34 | 1178.99 | 155167.26 |

热点路径使用同一临时驱动的原版与新版程序集，按原版、新版、新版、原版的顺序交替运行。
每个进程预热一批后测五批，共各十批。计时包含键盘事件或标签增删后的布局，分配取当前线程。
同机有其他编译负载，以下耗时用于判断实际测试环境中的方向，不推断帧率。

| 操作 | 每批毫秒中位数 | 每批分配字节中位数 | 耗时降幅 | 分配降幅 |
| --- | ---: | ---: | ---: | ---: |
| 2,000 项列表按上下键 120 次 | 2211.06 → 1295.28 | 172,964,684 → 166,772,364 | 41.4% | 3.6% |
| 保留 12 枚标签，增删共 40 次 | 1592.38 → 69.51 | 118,187,032 → 5,317,564 | 95.6% | 95.5% |

候选导航按视图顺序查找首个可用项。仍需虚拟化容器准备和实际滚动。标签编辑复用未变化前后缀及搜索编辑框。
弹层钉住绑定从一个代码中继转为三个宿主模板的声明式绑定。删除一个开关抑制字段、一个绑定句柄和两个无消费的内部状态。
新增 Filled 标签底色、首项高亮、限选重算和编辑框协作入口。未增加生产类型或拆分控件。

## 构建、验收与清理

- 成员结构审查覆盖 `src/AtomUI.Desktop.Controls/Select` 全部 30 个 C# 文件和 12 个控件，发现项从 80 降到 0。
  调整注册字段位置后复核静态初始化，显式字号的默认回退覆盖独立候选列表。
  控件、Gallery、相关主题和性能工具的改动范围注释审查均为 0 项。
- 两套性能工具及 Gallery 的 Release 构建成功。使用 `PublishToLocal.ps1 -runtime osx-arm64 -buildType Release -publishAot true`
  完成 NativeAOT 发布，Mach-O arm64 产物校验通过。启动观察 9 秒，标准输出和错误输出均为空，随后停止测试进程。
  ReactiveUI 和 ReactiveUI.Avalonia 各有 IL2104、IL3053 一条。原生发布只验证启动，交互使用 JIT。
- 控件专项用例按项目规范临时使用，未新增常驻单元测试。保留原有 Select 性能工具的真实窗口验证改动。

临时驱动、截图、原始采样、临时发布目录及专用进程已清理。以下命令在清理后运行。

```sh
export DOTNET_PROCESSOR_COUNT=4
export MSBUILDDISABLENODEREUSE=1
export ShouldUnsetParentConfigurationAndPlatform=false
python3 scripts/verification/test.py run --configuration Release --scope iterate \
  --path src/AtomUI.Desktop.Controls/Select \
  --path src/AtomUI.Desktop.Controls/Cascader/Themes/CascaderTheme.axaml \
  --path src/AtomUI.Desktop.Controls/TreeSelect/Themes/TreeSelectTheme.axaml \
  --path controlgallery/AtomUIGallery/ShowCases/DataEntry/Select \
  --path src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/Select/SelectTokenRule.cs \
  --path src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Select/SelectTokenRule.cs \
  --path src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Select/SelectTokenRule.cs \
  --path tools/performances/AtomUI.Performance/Suites/Select/SelectStateVerification.cs
```

Release 模块验证耗时 258.702 秒，8 个测试项目、57 个类共 1,237/1,237 通过。
Core 6、设计语言一致性 3、PrimeNG 32、Shadcn 126、DataGrid 29、生成器 989、GalleryBase 生成器 10、Gallery 42。
最终构建后 `--verify-select-states` 通过。验证器临时目录已清理。没有运行全量回归。

统一命令退出码 2，状态 `pending`，唯一待登记项为 `performance`。性能工具下的 Select 验证场景改动会触发
该通用义务，当前策略未登记可用的 verifier。以上为独立对照结果，未修改验证策略，也未将其标为自动核验通过。
成员及源码注释检查、文档链接与 `git diff --check` 通过。

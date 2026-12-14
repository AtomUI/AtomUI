# 输入控件装饰框重构与验收

2026-12-14，用户同意从 `release/6.0` 的 `1f556d405` 在主工作目录创建 `optimize/AddOnDecoratedBox`。只创建该分支。范围为桌面输入表面、四个附加内容区域、相关模板和直接使用者。用户允许破坏性变更，正常画面必须逐像素一致。

## 实现与迁移

- 移除没有库内实现者的公开接口 `IAddOnDecoratedBox`。使用该接口的外部代码需要改为针对实际输入控件的属性编程。内部类及其模板没有提升为公共 API。
- `InputControlFrame` 继续负责输入状态和焦点。装饰框复用 `CompactSpace.CalculateEffectiveCornerRadius`，按当前方向、样式和实际外接内容推导边框及圆角。删除四个调度标志、渲染队列回调和搜索按钮的回写钩子。预设外的尺寸使用主题基础值。注册字段先于对应的属性读取，框架变量表仍在六个 DirectProperty 初始化之后构造。
- `AddOnContentPresenter` 观察实际子控件，替换和离树时解除观察。每个区域独立撤销 Template 优先级的状态色，嵌套前后缀更换时只重算对应区域。Avalonia 12.2.1 的 ContentPresenter 先更新 Child 再加入视觉树，直接读取新 Child 可消除等待挂载的事件订阅。
- TreeSelect 和 Cascader 的两套内部类和主题合并为 `HierarchicalSelectDecoratedBox`，从各自宿主读取有效 Token。Select 保留独立的多选标签内边距算法。源码及模板入口见 [LineEdit](../../controls/desktop/data-entry/line-edit/implementation.md)、[TreeSelect](../../controls/desktop/data-entry/tree-select/implementation.md) 和 [Cascader](../../controls/desktop/data-entry/cascader/implementation.md)。

## 脚本视觉验收

macOS arm64、.NET 10、Avalonia 12.2.1、Debug，使用真实 AtomUI 窗口和内置主题启动入口。窗口内容 924 × 602 DIP，2 倍缩放，原生截图 1848 × 1204。基础页原版和候选进程及 NSWindow 分别为 87694 / 3133、65350 / 3333，扩展页为 51641 / 3235、70941 / 3377。原版摘要前缀 `78f3e86cf519`，候选版 `d3320a60bd52`。原版用修改前的产物，额外场景以同一原版程序集重新生成匹配的应用启动映像。

使用 `AtomUI.GalleryPerformance --list-variants` 给出的顺序，逐一提交主题，验证控件实际可见、布局边界与着色像素。保留默认动效，激活窗口并等待稳定，使用 `screencapture -x -o -l` 按窗口采集。全帧、同坐标 RGBA 比较，零容差，不遮罩。两套场景的新旧版本均通过同状态重复、移动 1 DIP、复位检查，差异像素依次为 0、3993、0。每套各版本均得到 48 个不同的像素哈希。

| 设计语言 | 风格 | 浅色及深色 × 标准及紧凑 | 两套脚本的完整画面对照 | 差异像素 |
| --- | --- | ---: | ---: | ---: |
| Ant Design | Default，Daybreak Blue | 4 | 8 | 0 |
| PrimeNG | Aura、Lara、Nora | 12 | 24 | 0 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 64 | 0 |

每张画面 24 个示例位，共 2304 次示例位对照，包含两套场景复用的控件。基础页含 LineEdit、SearchEdit、TextArea、ButtonSpinner、NumericUpDown、ComboBox、Select、TreeSelect、Cascader、单值与范围日期和时间选择器、三种 AutoComplete、Mentions、OtpLineEdit、CompactSpace、RTL 和四种输入样式。扩展页含三类选择器多选、空选择、SimplePagination、四档尺寸、密码、计数、清除、只读、禁用与反馈状态。复核了浅色标准输入框、深色紧凑圆角、Nora 标签和两处缺陷的实际画面与差异图。

同实例从最后一组返回初始主题，再依次切换 Borderless、恢复描边、隐藏左侧内容、重新显示、替换、清空及重新添加。8 组里 6 组零差异。两处差异均有原始失败断言，坐标使用左闭右开物理像素区间。

| 操作 | 原版 | 修复后 | 差异范围 |
| --- | --- | --- | --- |
| 带双侧外接块的 Outlined 切到 Borderless | 仍保留左右厚度 (1,1,0,1) 和 (0,1,1,1)，出现两段悬空边框 | 两侧厚度归零，文字按无边框布局 | 4082 像素，x 28–592，y 28–88 |
| 隐藏内容为 unit 的左外接块 | 仍有 23 DIP 空块，正文左侧无圆角 | 不再占位，恢复正文圆角 | 3901 像素，x 1252–1400，y 1052–1112 |

## 功能与回收

在仓库外用一个参数化驱动重放相同操作。463 项检查，原版失败 9 项，候选版全部通过。覆盖样式往返、尺寸、RTL、边框接缝、模板单独供值、动态插拔、挂载和重套、状态色优先级、局部主题覆盖、搜索点击、Tab、文本滚动、组合布局、选择器及日期范围开关、分页。按 48 个组合装载 LineEdit 的五个专用语义 Style，检查实际 Setter 值及作用域外实例。三处输入点在合成帧提交后命中 ScrollViewportPresenter，经过正文边框，实际悬停和焦点正常。

- 原版外接图标移除后仍带警告画刷，渲染队列排空和 GC 后仍存活。候选版移除即撤销临时值，渲染完成后弱引用失效。原版动态替换的内嵌图标使用默认色 #E0000000，修复后得到有效错误色 #FFD3363D。
- 初查发现旧呈现器存活，堆根来自测试方法栈中持有的旧边框。将几何检查放入独立方法并在返回后重验，两个版本的旧呈现器均能回收。该项未算作产品修复。
- Gallery 用 `--audit --audit-showcases lineedit,select,treeselect,cascader,buttonspinner,combobox,datepicker,timepicker,pagination --leak-check 3`。9 页各导航 3 次，旧页面存活数均为零。
- `AtomUI.Performance --verify-addon-states` 原检查将警告色种子 #DE5022 当作渲染结果。作用域独立查到 #CA441C，与实际图标相同。校正工具后校验有效色确实发生变化、现有与新图标均命中，清除覆盖可恢复。AddOn、Space、Select、TimePicker 和 Input 专项通过。
- 扩展运行旧版工具的其他五套断言，在原版及候选程序集上输出完全相同的 52 条失败，分别是 ButtonSpinner 16、Cascader 24、ComboBox 4、DatePicker 1、NumericUpDown 7。包含按旧部件类型查找外接块、要求隐藏即销毁、已移除的 ComboBoxAccessoryHost 和范围弹层物化等检查。保留旧检查并单列，未将这些套件记为通过。未为满足历史断言修改无关的弹层和容器策略。

### 弹层专项

在 Ant Design 浅色标准、PrimeNG Nora 深色标准和 Shadcn Maia 浅色标准下，TreeSelect、Cascader、Select 逐一打开多选弹层并切换默认、警告、错误。覆盖 27 对窗口，边框色、几何尺寸及完整画面均一致。首次异步采样出现截图后弹层关闭，事件记录确认窗口失去激活后触发关闭。保留正常失焦关闭和默认动效，复测时在两个版本同样检查窗口和弹层已激活并同步采集，未固定弹层或忽略像素。复核 Nora 深色下 TreeSelect 的错误态、选中标签和弹层位置。

## 性能

`dotnet AtomUI.Performance.dll --suite addon --count 40` 在各版本上分别跑 3 个独立进程，每轮完整跑 16 个场景。下表为单份托管分配量中位数，降幅按（原版 − 新版）÷ 原版计算。每个场景各取一份合计 15353.56 → 15118.83 KiB，减少 1.53%。旧图标扫描计数是空实现，未用于计算收益。

| 场景 | 原版 KiB | 新版 KiB | 降幅 |
| --- | ---: | ---: | ---: |
| LineEdit.Default | 548.63 | 540.67 | 1.45% |
| LineEdit.AllowClear | 680.29 | 670.22 | 1.48% |
| LineEdit.Reveal | 702.63 | 696.58 | 0.86% |
| LineEdit.Count | 575.98 | 567.92 | 1.40% |
| LineEdit.InnerRight | 556.34 | 548.28 | 1.45% |
| LineEdit.FormFeedback | 593.19 | 585.13 | 1.36% |
| LineEdit.OuterAddOns | 583.08 | 575.85 | 1.24% |
| SearchEdit.Default | 847.21 | 835.43 | 1.39% |
| DatePicker.Default | 1029.32 | 1019.69 | 0.94% |
| RangeDatePicker.Default | 1593.21 | 1574.10 | 1.20% |
| Select.Default | 1196.70 | 1185.58 | 0.93% |
| TreeSelect.Default | 1207.96 | 1172.83 | 2.91% |
| Cascader.Default | 866.67 | 833.00 | 3.89% |
| ButtonSpinner.Default | 699.73 | 690.98 | 1.25% |
| CompactSpace.LineEdit.Horizontal | 1838.59 | 1811.47 | 1.48% |
| CompactSpace.LineEdit.Vertical | 1834.03 | 1811.10 | 1.25% |

Gallery 的 LineEdit 页使用 1300 × 900 Headless 窗口，通过侧栏实际导航。按相同触发方式从 Overview 进入，页面计数 57 个装饰框。每组时间均按均值、中位数、P95 排列，单位为 ms。第一批每侧独立进程首次导航 10 次，预热 3 次再重复 10 次。第二批首次导航交替顺序，重复进入按原、新、新、原分组，各侧 10 次。另以同目录、同驱动对照，按 macOS 线程时钟计量导航期间 UI 线程实际占用。保留高负载下的全部样本。

| 测量 | 原版 | 新版 |
| --- | ---: | ---: |
| 首次导航 | 2865.03 / 2271.69 / 5889.61 | 3800.04 / 3174.94 / 7898.91 |
| 重复导航 | 1142.63 / 886.33 / 2154.96 | 2638.02 / 2083.60 / 4104.19 |
| 交替首次导航 | 2587.9 / 2001.7 / 5444.5 | 2516.3 / 2481.1 / 3259.1 |
| 交替重复导航 | 1460.7 / 1213.9 / 2510.4 | 2432.5 / 2329.3 / 3454.9 |
| 发布期间，重复导航 12 次，实际等待 | 1010.2 / 823.2 / 2289.8 | 1631.5 / 1267.5 / 3382.2 |
| 发布期间，重复导航 12 次，UI 线程 CPU | 492.7 / 492.4 / 522.2 | 476.8 / 478.7 / 508.0 |
| 发布完成后，重复导航 12 次，实际等待 | 772.0 / 617.1 / 1389.8 | 658.2 / 608.1 / 933.9 |
| 发布完成后，重复导航 12 次，UI 线程 CPU | 475.2 / 473.2 / 517.8 | 486.8 / 486.0 / 529.4 |

各批次等待时间与 UI 线程 CPU 变化方向不一致。交替测量首次导航时新版等待中位数更高，发布后的重复导航等待中位数略低，UI 线程 CPU 中位数约高 2.7%。本次只确认托管分配下降，不作页面提速结论。

## 验证与处置

- `dotnet build tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -f net10.0` 和 GalleryPerformance 构建均为零警告、零错误。验证工具的通用性能义务用上述同场景基线和候选实测结果单列，不将停用的两个入口计入通过。
- `pwsh -NoLogo -NoProfile -File controlgallery/AtomUIGallery.Desktop/scripts/PublishToLocal.ps1 -publishRootPath <临时目录> -runtime osx-arm64 -buildType Release -publishAot true` 完成发布与产物校验。启动原生程序并连续三次确认主窗口 1300 × 900（进程 45881，NSWindow 3585），随后结束本次进程。ReactiveUI 和 ReactiveUI.Avalonia 各报告 IL2104 和 IL3053，未压制诊断。
- 成员布局检查覆盖 Primitives/AddOnDecoratedBox、Primitives/InputControlFrame.cs、Input/SearchEditDecoratedBox.cs 及 Select/HierarchicalSelectDecoratedBox.cs，共 8 个文件、4 个控件，0 项问题。`python3 scripts/verification/test.py audit` 通过。
- 临时驱动、场景和辅助代码均按具体控件验收处置，未新增常驻测试。完成关键截图及差异图审查后清理了 339 个取证文件，仓库二进制审计为 clean。已删除临时工程、堆快照、发布副本、对照产物和原始日志，本次应用进程均已退出。
- 清理后使用 `python3 scripts/verification/test.py run --scope iterate`，将本次 `src/AtomUI.Desktop.Controls` 下修改、删除及新增的 17 个文件逐个作为 `--path`。返回 `iteration-passed`，耗时 245.182 秒，5 个项目 19 个测试类共 822 项通过（PrimeNG 7、Shadcn 47、Generator 741、GalleryBase 13、Gallery 14）。Select 在该映射中仅构建，实际交互与画面由上述专项验证。未运行全仓回归。
- 清理后的 `dotnet .artifacts/bin/Debug/net10.0/AtomUI.Performance.dll --verify-addon-states` 通过。控件程序集 SHA-256 与原生画面对照中的候选版本一致。`git diff --check` 通过。交付时保留本地分支和未提交改动，待审查。

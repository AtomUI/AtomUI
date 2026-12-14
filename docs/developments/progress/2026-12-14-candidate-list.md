# CandidateList 重构与验收

2026-12-14，用户在方案汇报后明确回复“我同意”。本地 `release/6.0` 的 `0cd9b69df` 为基线，分支 `optimize/CandidateList`，工作树 `/Users/chinboy/.codex/worktrees/optimize-CandidateList/AtomUI`。用户随后授权提交全部改动、线性合入主线并清理本次分支和工作树。提交前已将开发分支快进至主线的 `40188c0c3`，核对工作区差异未变。复用本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 中 12.2.1 的容器、滚动和 Headless 源码。验证环境为 macOS arm64，.NET 10，Release。

## 状态、输入和回收

[候选交互契约](../../controls/desktop/data-entry/select/candidate-interaction-design.md)区分活动候选与正式选择。公共列表保留 ListBox 的槽位语义，Select 仍使用 ListView 的源索引和视图映射。两者都使用内置虚拟化面板和 `ScrollIntoView`。容器准备阶段恢复高亮，点击和方向键共用当前候选。

| 原场景 | 基线 | 重构后 |
| --- | --- | --- |
| 关闭导航后按方向键 | 仍移动并消费按键 | 候选不动，按键留给宿主 |
| 限选 1 个，外部选中第 0 项，活动项位于 2 | 不能再次激活 2，但高亮仍在 | 清除无效候选，切回单选恢复可用 |
| 未激活候选时按 Enter | 提交先前的选中项 | 无提交，保留原值 |
| 多选按 Escape | 清空已选项 | 保留选择，清除高亮 |
| 活动项通知内从索引 2 改到 3 | 旧操作再次发布索引，旧行高亮 | 仅第 3 行高亮，通知与当前值一致 |
| 提交回调换源并选中新源首项 | 回调返回后丢失新选择 | 新候选与选择均保留 |
| 重复引用 Move 后在前方插入 | 候选在 2，高亮在 3 | 候选和高亮均在 2 |
| 三种自动完成宿主实际展开、提交 | 每轮打开 2 次，关闭 3 次 | 每轮各 1 次，退出动效期间允许重开 |
| Mentions 设置数据源再挂载，尚未展开 | 枚举两次 | 枚举零次，首次填充再取数 |
| 独立列表 Ant Design 默认尺寸 | 行高 17 DIP | 32 DIP，弹层内由宿主提供行高 |
| 独立列表 PrimeNG Lara 深色紧凑选中行 | 白字配 #FAFAFA | #09090B 配 #FAFAFA |

同一临时驱动的基础和宿主场景在原版 51 项中失败 19 项。最终版 106 项通过，另有 10 项双向绑定、相等对象定位、全禁用和分组提交检查通过。覆盖直接容器、重套模板、重新挂载、增删改移和重置、异步成功和卸载取消、钉住和解除、Select 多选限选与隐藏已选项。AutoComplete 三种宿主及 Mentions 的 AXAML 专用 popup.list 和 popup.listItem 样式实测不透明度 0.94 和 0.83。输入 `@` 后跳过首个禁用项，按 Enter 插入 `@Alice `。

100 行，视口 320 × 164 DIP，内容高 3200 DIP。检查裁剪链、滚动条和实际命中，行宽 2%、50%、98% 均命中，鼠标、触摸轻点各提交一次，拖动不提交。默认到边界停止，开启滚动链后外层位移 50 DIP。保留列表时，移除的自带容器和原数据均可回收。五种宿主各自卸载后，宿主、列表和候选行共 15 个弱引用全部释放。

## 桌面主题

每种风格均测试 Light、Dark 与 Default、Compact 的四种组合。每组覆盖独立列表、AutoComplete、AutoCompleteSearchEdit、AutoCompleteTextArea、Mentions、Select。逐次核对实际语言、风格、明暗及密度，检查已选、禁用、高亮行的状态、位置、像素和方向键。首次仅调用 RunJobs 采样时有三帧处于过渡中，改用完整 DispatcherFrame 推进同样的时间，保留动效及全部断言。

| 语言 | 风格 | 变种 | 六个场景 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 24 |
| PrimeNG | Aura、Lara、Nora | 12 | 72 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 192 |

288 组加 6 次切回初始主题，Skia Headless 2,648 项通过。原生窗口 5548，530 × 355 DIP，2 倍缩放。先前样本因窗口切换激活状态作废。明确激活并避开指针后，同状态、偏移 1 DIP、复原的像素差分别为 0、6,352、0。按窗口编号采集原生帧，复核 Ant Design、PrimeNG Lara、Shadcn Vega 和 Mira、切回 Ant Design 以及四行高的 AutoComplete 弹层，22 项通过。临时驱动和工作树运行库 SHA-256 均为 `98f90d7c02bf68d5720bc04ac935f074d661bde401dab16c1f3886c995c482be`。

## 性能

两侧各 10 个独立进程。500 项，Large 行高 40 DIP，320 × 208 DIP 视口，实际 6 个容器。预热后每进程测改选 500 次、上下键 400 次、变更上限 200 次、切换过滤 100 次、跨视口跳转 40 次。列出进程内单次均值的均值、中位数和 P95。降幅按（基线中位数 − 新中位数）÷ 基线中位数计算。耗时受机器负载影响，滚动的 P95 有上升，不能据此保证稳定提速。

| 操作 | 均值 µs | 中位 µs | P95 µs | 中位耗时降幅 | 每次分配 B | 每次读取数据启用状态 |
| --- | --- | --- | --- | ---: | --- | --- |
| 无上限多选改选 | 428.78 → 333.20 | 360.64 → 322.80 | 1009.80 → 422.20 | 10.49% | 41611.6 → 41339.6 | 6 → 0 |
| 方向键导航 | 133.53 → 115.29 | 116.38 → 113.43 | 249.52 → 134.44 | 2.54% | 20662.3 → 20662.3 | 5 → 2 |
| 限选变化 | 119.92 → 91.03 | 97.47 → 91.04 | 296.97 → 94.45 | 6.60% | 6808.2 → 6808.2 | 8 → 7 |
| 过滤 | 120.66 → 108.68 | 112.01 → 107.75 | 179.02 → 117.52 | 3.81% | 3744.4 → 3744.4 | 0 → 0 |
| 跨视口跳转 | 6952.85 → 6163.38 | 7011.50 → 5842.47 | 8035.88 → 9262.62 | 16.67% | 439137.2 → 438307.0 | 13 → 12 |

`AtomUI.Performance --suite listbox --count 10` 的 CandidateList.Default.Items20 场景，10 进程均值 26.37 → 23.00 ms，中位数 25.69 → 24.22 ms，P95 35.42 → 27.38 ms。分配中位数 3175.5 → 2397.4 KiB。默认行高恢复后，固定窗口实现的视觉节点从 215 变为 161，因此 24.5% 的分配降幅仅适用于此视口，无法推导单行创建成本降幅。

## 现有专项与验证边界

`AtomUI.Performance` 的 `--verify-listbox-states`、`--verify-select-states` 在两侧都通过。`--verify-autocomplete-states` 从 12 条失败降到 9 条，`--verify-mentions-states` 从 8 条降到 6 条。两项命令仍返回失败，原断言保留。

- AutoComplete 剩余 6 条要求三种宿主首次打开前没有候选字段和 Popup 子项，3 条要求卸载时移除列表的模板父子关系并清空字段。
- Mentions 剩余 2 条要求展开前没有候选字段和 Popup 子项，3 条要求卸载时移除模板节点并清空列表字段，1 条读取旧的 `_loadingIndicator` 字段。当前 AXAML 声明候选列表和加载指示器。异步等待时实际 Spin 可见、列表隐藏，完成后恢复。未将这些运行时证据折算成旧断言通过。
- 未改变组合控件共享的弹层尺寸资源，未改动 ComboBox、TreeSelect、Cascader。未运行全仓回归或跨平台发布。

桌面控件包在 Release/net10.0 开启 Trim、AOT、SingleFile 分析器构建，0 警告，0 错误。未执行 NativeAOT 发布。成员检查覆盖 Primitives/CandidateList、AbstractAutoComplete.cs、Mentions.cs、SelectCandidateList.cs，共 9 个文件、5 个控件，11 处基础目录问题已清零。注释检查无违规。已修改的控件文档中 101 个本地链接均可解析。

## 清理后验证

控件场景使用临时驱动，验收后删除工程、二进制副本、原生截图和专用日志，没有新增常驻用例。执行 `python3 scripts/verification/test.py run --scope iterate`，以独立 `--path` 指定桌面控件包下的 Primitives/CandidateList、AbstractAutoComplete.cs、三个 AutoComplete 宿主主题、Mentions.cs、MentionsTheme.axaml、SelectCandidateList.cs。结果为 `iteration-passed`，PrimeNG 4 项、Shadcn 48 项、DataGrid 29 项、生成器 988 项、Gallery 2 项，共 1,071 项通过。此范围独立于上述两项仍报失败的历史专项。主线期间前进到 `1014db897`，新增的 ProgressBar 提交与本次改动无同路径文件。

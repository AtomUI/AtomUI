# Tag 重构与脚本验收记录

2026-12-13，基线 `release/6.0` 的 `9e0c6c4d7`。本次范围为共享 Tag 基类、桌面 Tag 家族、Gallery 页面和[控件文档](../../controls/desktop/data-display/tag/overview.md)。
11:08（上海时间）用户回复「我同意」，授权创建 `optimize/Tag` 和工作树 `/Users/chinboy/.codex/worktrees/optimize-Tag/AtomUI`。提交、合并与推送不在本次授权内。

## 可观察变化

- `CloseIcon` 的空值留在绑定上。默认图标由模板读取，清空模板立即解除旧按钮。样式设置的边框厚度从错误的 1 DIP 恢复为 3 DIP。
- 预设色直接复用快照色板，状态色使用控件作用域的 Token。去掉重复颜色表、重复解析和无需使用的相邻色阶。三套设计语言沿用各自的取值包。
- Group 保存当前模式及按业务值去重的有序快照，内部宿主由 `SelectingItemsControl` 改为 `ItemsControl`。单项更改保留无关容器，重置和不可验证的通知重新校验整个源。
- 多选 A、B、C 切到单选保留 A，原来为空的移除列表现在返回 B、C。双向绑定写回后才发布选择事件。原先在事件中从 C 改到 A 可触发递归写回和栈溢出，现可完成二次选择。
- Gallery 基础示例演示处理关闭请求、恢复和自定义图标，外观示例补全透明描边及状态别名。四份 XLIFF 各 73 项，键、英文源文和译文检查通过。

## 脚本视觉验收

同一临时驱动在 macOS arm64 使用真实 AtomUI Window 和生产主题入口，860 × 650 DIP，缩放 2，按 NSWindow 编号执行 `screencapture -x -o -l`。窗口激活后等待 825 ms，布局完成后采集完整 RGBA，保持默认动效。两次采集使用同一套交互步骤和校验，逐组核对实际提交的语言、风格、明暗和密度。

| 设计语言 | 风格 | 明暗与密度组合数 |
| --- | --- | ---: |
| Ant Design | Default，Daybreak Blue | 4 |
| PrimeNG | Aura、Lara、Nora | 12 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 |

每种风格均覆盖 Light、Dark 与 Default、Compact。每组交叉 Filled、Solid、Outlined、Outline 与默认、blue、success、#c23b87，合计 768 格。另含图标、关闭、二态选择、单选、多选和作用域内的专用 Style。脚本记录实际尺寸、可见性、伪类和画刷，按部件几何检查填充、文字和边框像素，通道误差上限 8。跨版本整窗比较使用零容差。

| 验收点 | 前后证据与结果 |
| --- | --- |
| 采样可判定性 | 早期试采曾受窗口激活变化影响，弃用该轮。记录激活条件后，新旧两端同状态差异均 0，1 DIP 扰动检出 8,714 像素，复位及 48 组往返均为 0。 |
| 语义样式比例 | 用户指出的测试标签在只指定宽度时，搜索和关闭图标实测为 18×12 和 16×10 DIP。专用 Style 补齐高度后为 18×18 和 16×16。单独将临时示例的 Black 字重换成 Gallery 使用的 SemiBold 后，文字正常，测量与布局均 96×20 DIP。两次单变量对照的差异都在该标签内。 |
| 设计语言与布局 | 原生脚本新版本 6,614 项断言通过。逐帧复核了默认、深色实底和紧凑直角等关键帧。48 对完整窗口均有 1,452 个差异像素，全部位于系统窗口按钮区域（x 32–135，y 28–51）。控件区域无差异。 |
| 离树启用关闭 | 旧版重挂后缺少关闭图标，重新开关才出现，76 个像素变化。新版重挂即显示，开关前后全窗差异 0。旧版原生脚本对应 2 项失败。 |
| 真实输入路径 | Skia Headless 6,012 项断言通过，逐组点击关闭、独立标签、单选与多选，验证状态往返。无绘制占位后端的文本宽度偏大，不用它判断像素。 |

旧版窗口 12754，桌面程序集 SHA-256 前缀 `e4deaefd0bad`。新版窗口 12834，前缀 `e92420c429f8`，与工作树 Debug 产物一致。原生采样在最后的异常集合恢复校验之前完成，后者只改变集合增量校验路径。

## 交互、资源与清理

- 复用临时 TagProbe 的 `basic edges extra chips`，116 项断言通过。覆盖默认值、别名、无效色、局部主题、双向绑定、键盘、禁用、表单、重入、替换模板与集合、旧容器回收，以及 Select、TreeSelect、Cascader 的标签布局和移除。
- `gallery` 通过 8 项断言，实际物化全部 7 张示例卡，验证关闭与恢复、透明描边、专用 Style 命中及旧页面可回收。检查生成 Style 和 Setter 后确认无 Loaded 或 Unloaded 回退。
- 补充恢复验证使用同一组 A、B。首位插入重复 A 被拒绝后撤销，曾只剩 B。最终实现先校验变更后数量，首、中、尾三个位置撤销后均显示 A、B 且选中 A。另检验添加、移除、替换、移动、清空、重置、切换模式、移除再加入选中项、替换选中项。
- 专用测试与截图仅用于本次控件验收。临时驱动、试采图、对照图、专用二进制及采样数据清理，未新增常驻测试。证据工具的仓库媒体审计无发现。

## 性能

以下为本机 Debug、net10.0 的对照。降幅按（基线值 − 候选值）÷ 基线值计算。分配按托管线程计量，不代表进程常驻内存。

| 场景 | 基线 | 候选 | 降幅 |
| --- | ---: | ---: | ---: |
| 60 项组勾选单项 | 57.80 μs | 20.15 μs | 65.14% |
| 每次勾选分配 | 19,312 B | 7,304 B | 62.18% |
| 60 项组替换末项并完成布局 | 34.740 ms | 0.958 ms | 97.24% |
| 每次替换分配 | 11,975,189 B | 213,699 B | 98.22% |
| 单次切换预设色与自定义色分配 | 4,128 B | 3,872 B | 6.20% |
| 8 个常规场景每种各一个的 UI 线程 CPU 时间之和 | 2.6305 ms | 2.2529 ms | 14.35% |

- 组基准使用 60 项、20 项初始选中、关闭组过渡，预热后勾选每组 100 次、替换每组 10 次，五组取中位数。按旧、新、新、旧独立进程执行，取每版两次中位数的平均值。数据取自最终异常恢复数量校验前，最后的单项替换增加一次集合数量核对。
- `AtomUI.Performance --suite tag --count 60` 与 300 项复测的墙钟时间受并行负载影响，部分场景变慢。补充采样复用 8 个原场景、相同宿主和布局流程，关闭分层编译，按旧、新、新、旧交错，每场景预热 10 个、每轮 60 个、每版共 14 轮，使用 macOS 线程 CPU 时钟取中位数。连续换色耗时方向不稳定，只确认分配下降。
- `AtomUI.GalleryPerformance --showcase tag --cold-iterations 10 --warmup 5 --iterations 30 --timeout-ms 30000` 首轮新旧页面冷导航中位数从 1,052.62 升至 1,215.54 ms，重复导航从 281.98 升至 320.16 ms。统一为更新后的同一页面，交错各 10 个冷进程，冷导航中位数为 1,249.86 → 1,257.97 ms。预热 5 次后各 30 次重复导航中位数为 308.17 → 320.56 ms，均值为 412.92 → 337.62 ms。未证明整页导航加速。

## 清理后的交付验证

首轮验证期间修改了异常集合的数量检查，因此弃用该轮结果。移除临时用例后，以下命令在最终源码上通过。

```bash
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls/Tag --path src/AtomUI.Desktop.Controls/Tag --path controlgallery/AtomUIGallery/ShowCases/DataDisplay/Tag
python3 .agents/skills/atomui-control-optimization/scripts/check-member-layout.py --path src/AtomUI.Controls/Tag --path src/AtomUI.Desktop.Controls/Tag
python3 scripts/verification/comments.py check --path src/AtomUI.Controls/Tag --path src/AtomUI.Desktop.Controls/Tag --path controlgallery/AtomUIGallery/ShowCases/DataDisplay/Tag
pwsh -NoLogo -NoProfile -File controlgallery/AtomUIGallery.Desktop/scripts/PublishToLocal.ps1 -publishRootPath "$T/publish" -runtime osx-arm64 -buildType Release -publishAot true
git diff --check
```

- 模块验证结果 `iteration-passed`，132.584 秒。Controls 34、PrimeNG 4、Generator 642、GalleryBase 1、Gallery 42，共 723 项。未执行全仓回归。
- 成员布局检查覆盖 22 个 C# 文件和 5 个控件，0 项问题。注释检查无违规，7 份 Markdown 链接有效。
- `$T` 为本次独立临时目录。macOS arm64 Gallery NativeAOT 发布及产物检查通过。ReactiveUI 与 ReactiveUI.Avalonia 各报告 IL2104 和 IL3053，未见指向 Tag 的诊断。此处验证发布与原生产物格式，脚本视觉验收使用 Debug 构建。
- 本次只验收内置桌面设计语言。独立 Mobile 仓库、其他操作系统及浏览器未纳入。工作树留待审查，未提交、合并或推送。

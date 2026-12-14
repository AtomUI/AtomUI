# Segmented 桌面控件优化与验收

2026-12-14。基线为本地 `release/6.0` 的 `8613a94d8`。方案汇报后用户回复「我同意」，
授权创建 `optimize/Segmented` 和 `/Users/chinboy/.codex/worktrees/optimize-Segmented/AtomUI`。
原工作区在 `optimize/Tour`，两处改动分开。用户允许不保留旧契约。迁移方式见
[控件变更记录](../../controls/desktop/data-display/segmented/changelog.md#2026-12-14)。
本记录覆盖开发和验证阶段。

## 改前证据与实际结果

参考同包的 OptionButtonGroup、RadioButtonGroup 和 TabStrip。核对本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签。
`ItemsControl.ContainerFromItem` 经 IndexOf 查找同值的首个索引，容器内容和选择的准备已有框架入口。

| 触发路径 | 改前或中间验证 | 本次结果 |
| --- | --- | --- |
| 第 2 项声明预选，或组指定第 3 项且第 2 项预选 | 首次选择通知 3 次，冲突时选中第 2 项 | 仅一次通知，冲突时保留组选择 |
| 初始绑定为 -1，空集合延后追加，表单清空后移除再恢复模板 | 空绑定被改为 0，延迟选项不首选，清空后又首选 | 空绑定保留，无选择输入的首批数据选中第一项，清空后保持空 |
| 第 1、3 项同为 repeat，选择第 3 项 | 横坐标 2 DIP，预期 140 DIP | 首次和往返切换都按索引落位 |
| 420 × 200 窗口，宽 320、4 项等分，隐藏第 4 项再隐藏选中项 | 非选中项隐藏能重分配，但隐藏当前项后仍显示旧滑块 | 等分保留，当前项隐藏时撤去滑块，恢复后对齐 |
| 4 项选中第 2 项，Ant Design 至 Maia、Maia 与 Nova 往返 | 历史回归场景在本次基线已通过 | 每次切换检查 12 个采样点和最终位置，没有拉满整条轨道 |
| 鼠标、触控、笔、空格键 | 鼠标移出释放仍选中，触控、笔与空格没有提交 | 主输入在选项内释放时提交，支持空格、Enter、循环方向键和横向 RTL |
| 捕获后释放到选项内坐标 (3,3) | 中间版本仅判断矩形，12 组圆角外释放误选 | 按顶层实际命中限制。逐组检查内外圆弧和中线左中右，无误选 |
| 自定义滑块圆角 9 DIP，局部 Style 设为 7 再撤销 | 默认主题使滑块停在 4，撤销仍为 4 | 实测 9 → 7 → 9。常规尺寸的组圆角覆盖和恢复也已验证 |
| 保留被移除的选项、保留清空模板的组 | 选项仍跟随旧尺寸，旧组和旧滑块的弱引用均存活 | 已移除项不再响应旧组。JIT 和 NativeAOT 下两个弱引用均失效，普通重挂和下一次切换通过 |
| Shadcn 浅色 8 种风格 × 两档密度 | 普通文本对比度 4.349∶1 | 按生效的 Muted 轨道取色，内置组合最低 4.542∶1 |

堆引用链包括选项边框的合成缓存、组保留的 ItemsPresenter 到旧面板，以及内联 ItemsPanelTemplate
捕获的旧名称作用域。单独解除面板关系仍有引用。复用已有边框兼容入口，在 Unloaded 释放脱离的合成缓存，
并在废弃模板退出时断开旧呈现器。面板模板改为组主题 Setter。

## 运行时与视觉验收

临时参数化宿主直接引用工作树项目，使用 AtomUI 桌面窗口和仓库 `DesignLanguageVariants.All`。
.NET 10 SDK 10.0.403，Debug，macOS arm64。以已构建的项目依赖执行
`dotnet publish Driver.csproj -c Debug -r osx-arm64 -p:PublishAot=true -p:BuildProjectReferences=false`。
运行 Mach-O arm64 产物，确认不支持动态代码。专项宿主覆盖共享控件和三套取值包，未发布整个 Gallery。

每个风格交叉 Light、Dark 与 Normal、Compact。每组验证主题身份、选择和通知、普通与选中文字对比度、
悬停、按下、退出、禁用、图标和文字、三档尺寸、Custom、胶囊、横竖向、等分、生成容器、专用 Style、
命中和局部作用域。每组 40 项，大圆角的 12 组另查捕获后移出圆弧释放。

| 设计语言 | 风格 | 组合数 | 每个运行时的通过数 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 160 |
| PrimeNG | Aura、Lara、Nora | 12 | 480 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 1,292 |
| 附加主题 | DaybreakBlue、Vega 加 BaseColor、Aura，均覆盖品牌色 | 3 | 120 |

两个运行时各通过 2,145 项，含表外 93 项。附加配色最低 4.50047∶1。
扩展检查还覆盖增删、移动、替换、重置、数据源替换、三种动效、中途关停与反向、无界约束、清除外观、
重挂、自动化选择和作用域撤销。笔与触控使用框架路由事件，未进行物理设备测试。

按窗口编号用 macOS 原生截图，540 × 580 DIP，缩放 2。弃用失活帧。改前和最终的稳定帧、1 DIP 扰动、
复位差异均为 0、34,743、0 像素。最终 87 项通过，复核 Ant Design 浅色常规、PrimeNG Nora 与
Shadcn Maia、Lyra 深色紧凑的实际画面、焦点和中间帧。四组滑块采样色与主题一致。
相对合并圆角计算前，四组静态画面及焦点帧逐字节相同。

## Gallery 与性能

Gallery 保留延迟加载。首页渲染和全部卡片实例化分别检查。通过标准入口呈现剩余卡片后，Segmented
有 10 张示例卡、18 个示例组。Form 有 1 组，FlexPanel 有 13 组。检查初始中档、选中大、小、中、
动态选项 3 → 5 且不重复添加、语义样式、Custom 与消费页面选择。两次离开页面后旧页存活数均为 0。
四个本地化文件各 47 项，与目录键一致。

控件使用 `AtomUI.Performance --suite segmented --count 60`。同一 Debug 工具、相同场景，改前控件程序集取自
首次构建的桌面宿主输出，SHA-256 与改前驱动记录一致。每侧三个独立进程，分三轮交换先后次序，取每个场景三轮的中位数。
计时含创建、模板和布局。变化按（改前 − 改后）÷ 改前计算，正值为减少。

| 场景 | 耗时 ms/组 | 耗时变化 | 分配 KiB/组 | 分配变化 |
| --- | ---: | ---: | ---: | ---: |
| TextOnly5 | 4.588 → 5.090 | -10.9% | 567.0 → 557.7 | 1.6% |
| IconOnly2 | 2.297 → 1.974 | 14.1% | 372.2 → 361.9 | 2.8% |
| IconAndText3 | 4.901 → 3.821 | 22.0% | 557.8 → 545.3 | 2.2% |
| DisabledMixed5 | 3.898 → 3.793 | 2.7% | 571.3 → 550.5 | 3.6% |
| Expanding3 | 2.115 → 2.261 | -6.9% | 397.6 → 385.0 | 3.2% |
| ItemsSource4 | 2.458 → 2.231 | 9.2% | 478.7 → 461.4 | 3.6% |
| HiddenMixed5 | 2.032 → 1.932 | 4.9% | 433.9 → 423.4 | 2.4% |
| GalleryShape.SegmentedShowCase | 37.950 → 21.912 | 42.3% | 5,744.4 → 5,510.5 | 4.1% |
| Batch.FlexPanelControls | 5.070 → 4.483 | 11.6% | 1,922.1 → 1,859.1 | 3.3% |

所有场景的分配中位数降低。首次批量采样时，纯文本和横向扩展两项的耗时中位数升高。
复用性能工具原有的 RunWarmup 和 MeasureScenario 诊断这两项，改前、改后、改后、改前依次运行，
每个进程按场景预热 60 组，再执行 12 批，每批 60 组。每侧各 24 批的单组中位数分别为
2.152 → 1.492 ms 和 1.895 → 0.904 ms。未复现稳定变慢。不同进程间耗时波动较大，
不把这两项的热态差异外推为页面收益。

实际 Gallery 使用 `AtomUI.GalleryPerformance --showcase segmented --cold-iterations 10 --iterations 30 --warmup 5 --timeout-ms 30000`。
窗口 1300 × 900，分别在 10 个独立进程中首次进入，重复进入预热 5 次、测量 30 次。以下为最终页面与改前程序集的同配置对照。

| 导航 | 平均 ms | 中位数 ms | P95 ms | 平均分配 KiB |
| --- | ---: | ---: | ---: | ---: |
| 首次进入 | 687.03 → 829.70 | 683.79 → 710.66 | 722.73 → 1348.38 | 85537.27 → 85494.30 |
| 重复进入 | 198.19 → 197.66 | 196.52 → 194.78 | 208.87 → 215.55 | 87888.50 → 87499.23 |

改前冷启动由 NavigateToCommand 10 次（中位数 683.78 ms）触发。
改后冷启动由 NavigateToCommand 9 次（中位数 707.68 ms）、SideNavLeafClick 1 次（中位数 799.00 ms）触发。

首次进入的改后样本有一次耗时 1,726.89 ms，整批均值与 P95 升高。重复进入中位数减少 1.74 ms，
平均分配减少约 389 KiB，P95 增加 6.68 ms。改前改后均为 801 个视觉节点。
为控制测试先后顺序的影响，另用同一工具的 `--cold-child` 入口交替启动 10 对进程，
奇数轮先测改前，偶数轮先测改后。下表单列交替样本，保留上面的原始结果。

| 版本 | 入口 | 平均 ms | 中位数 ms | P95 ms | 平均分配 KiB |
| --- | --- | ---: | ---: | ---: | ---: |
| 改前 | NavigateToCommand × 9, SideNavLeafClick × 1 | 777.45 | 725.97 | 1060.35 | 85,895.75 |
| 改后 | NavigateToCommand × 10 | 701.03 | 694.41 | 769.56 | 85,123.32 |

交替启动后冷启动中位数从 725.97 降至 694.41 ms，两侧各有一轮出现较慢样本。
同机还在进行其他构建和原生编译。两次对照的冷启动变化方向不同，不能确认稳定的整页速度收益。
较稳定的收益是选项创建和重复进入的分配量下降。保留全部示例和默认动效。

## 结构和验证范围

- `AbstractSegmented` 从 924 行减到 690 行。`Segmented.cs` 从 177 行减到 27 行。两个主题合计减少 84 行。
  去除一组手动 Token 订阅、每个实例的滑块计时器、选择事件订阅和面板延迟回调。图文共享前景过渡，
  每个选项不再单独绑定 Shape。保留首次选择的生命周期状态和伸展起点。新增边框类型处理模板退出，
  内嵌自动化节点复用框架单选提供程序。未拆分主体，未增加常驻测试项目。
- 成员检查使用 `check-member-layout.py` 指定 `src/AtomUI.Controls/Segmented` 和
  `src/AtomUI.Desktop.Controls/Segmented`，改前 10 个文件识别 5 个控件、17 项问题。改后 11 个文件
  识别 4 个含属性注册的声明、0 项问题。桌面 Segmented 不再自行注册属性。核对了静态注册顺序，
  水平方向和中档尺寸默认值没有改变。五个改动源码路径的注释审计为 0。
- 控件、Gallery 和图像检查按临时验收处理。移除临时驱动、注入的测试入口、堆转储、原生截图、
  临时发布目录及原始测量结果。性能工具保留针对静态图标槽位的既有状态检查修正。
- 清理后执行以下定向命令，未运行全量回归。通用 `performance` 在
  [验证策略](../../../scripts/verification/test-policy.json) 中没有注册 verifier。
  [执行器](../../../scripts/verification/affected/runner.py) 要求精确匹配已注册命令。
  以上实测证据单独记录，不伪造自动凭据，不更改验证策略。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Controls/Segmented \
  --path src/AtomUI.Desktop.Controls/Segmented \
  --path src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Segmented \
  --path controlgallery/AtomUIGallery/ShowCases/DataDisplay/Segmented \
  --path tools/performances/AtomUI.Performance/Suites/Segmented
.artifacts/bin/Debug/net10.0/AtomUI.Performance --verify-segmented-states
git diff --check
```

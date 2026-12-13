# Space 与 CompactSpace 优化验收

2026-12-13 方案汇报后，用户明确回复「我同意」。上海时间 18:49 从 `release/6.0` 的 `250fa98ed`
创建 `optimize/Space` 和 `/Users/chinboy/.codex/worktrees/optimize-Space/AtomUI`。本次授权限于本方案、分支和工作树。
保留主工作区的 SplitButton 改动。验收和尺寸别名复核后，用户授权提交 Space 改动、合入 `release/6.0` 并清理对应分支与工作树。

## 改动与复现

在 macOS arm64、.NET 10、Avalonia 12.2.1 上复核[既有验收](2026-12-11-space-layout-and-lifetime.md)覆盖的路径。
本地参照 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签，核对 `GridLength`、
集合移动、布局约束和焦点属性。[迁移说明](../../controls/desktop/layout/space/changelog.md)记录
`CompactSpace.ItemSize` 改为 `GridLength` 的 C# 调整。保留 AXAML 单位写法，不保留旧类型。

临时驱动在真实 AtomUI Window 中运行。原版 30 项检查有 11 项失败，修复后同一组检查 30 项通过。
尺寸构造在两侧分别使用原尺寸类型和 `GridLength`，输入数值和操作相同。

| 操作 | 基线 | 最终 |
| --- | --- | --- |
| 3 个 40 × 20 DIP 项，6 × 6 分隔符，项距 2，行距 7，宽度 90 | 第二行从分隔符开始，第三项 X 为 8 | 第二行第三项 X 为 0，首行一个分隔符 |
| 同一组宽度改为 49 | 前两行尾各留一个分隔符 | 三行均无分隔符 |
| 宽度 180，隐藏中间项，再隐藏首项 | 两次都显示两个分隔符 | 依次显示一个、零个，恢复后两个 |
| 输入框获焦、指针移出组、再将焦点移到外部按钮 | 旧槽位层级仍为 1000 | 保持焦点期间为 1000，失焦后为 0 |
| 普通按钮在组内改为主按钮 | 未抬高 | 立即为 1000，恢复普通后为 0 |
| 隐藏输入项；400 DIP 主轴上隐藏 52 DIP 固定项，剩余权重为 3 和 5 | 包装仍可见，横竖两个方向的 3 星轨道均为 130 | 隐藏槽无占位，两方向均为 150 |
| 附加内容切换到下划线；模板优先级设置 19 DIP 内边距后切到 Custom | 左侧圆角仍为 9，水平内边距为 12 | 圆角为 0，水平内边距为 19，切回描边时恢复圆角 |
| 用公开的 `SpaceTokens.Identity` 在本地资源字典更新 Small 间距 | 字典为 17，控件仍为 4，写入 21 也未生效 | 两轴跟随 17、21，移除覆盖后重挂恢复预设 |

分隔控件参与分行前与后一项一起判断。空槽不能压缩有固定尺寸的模板根，故只对不入行的分隔符临时裁剪，
恢复入行或退出投影时释放裁剪。紧凑布局由 Grid 统一管理尺寸，按可见业务序号计算接缝。
槽位复用现有属性通知观察悬停、内部焦点和按钮类型，删除每项三条路由事件订阅和一条类集合监听。
`CompactSpaceAddOn` 把 Custom 的基准移到普通 Setter，变体变化参与有效圆角更新。

## 功能、主题与画面

- `AtomUI.Performance --verify-space-states` 前后均通过。专项已由反射调用改成鼠标移动、实际悬停和焦点检查。
- 布局驱动共 784 项断言通过，包含原 30 项。横竖 × 6 种 Justify × 3 种对齐 × 换行开关 × 固定尺寸开关共 144 组。
  20 个子项追加后执行 150 次区间移动，分隔符累计只构造 19 次，每次核对业务顺序、逻辑树和视觉树。
  另验收模板异常恢复、裁剪还原、同帧还原模板、脱树重挂、填充项导航和用户尺寸优先级。
- Headless 连续更换窗口内容后，在新帧提交前两个方向都命中了原窗口的全尺寸 Panel。
  提交渲染帧后同一坐标命中目标 Border。产品未加入等待或主动刷新。
- 回收检查保持宿主或移出的输入存活。堆中检查到旧合成树经仍持有的 Space 子项保留同一帧中的其他槽位。
  在宿主仍挂载时提交移除结果，并实际移出旧组，再推进渲染和三轮 GC。
  旧输入、包装、模板 Grid、旧组和分隔符共 6 个弱引用前后均为 0 存活。
- Gallery 实际加载 10 张卡片，含 24 个紧凑组和 93 个紧凑子项。21 项检查通过。
  延迟模板内直接绑定曾覆盖预设，改为显式 `Priority=Template` 后，Small/Middle/Large 为 8/16/24，
  Custom 跟随 0、37、43，回到 Small 为 8，再切 Custom 为 43。核对专用 `SpaceItemStyle` 和
  `SpaceSeparatorStyle` 的实际背景、内边距、前景、字重以及根虚线边框。示例未通过取节点写值定制语义部件。

按[仓库变种清单](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs)，
每种风格分别组合 Light/Dark 和 Normal/Compact。原 30 项、48 组状态与资源检查、局部覆盖和重挂合计 1,185 项断言通过。
每次核对主题请求状态、语言、风格、明暗与密度、三个档位的真实间距和 AddOn 内边距、Custom 回退、
分隔换行、横竖紧凑布局、错误、警告、禁用和下划线状态，并取得 Skia 渲染帧。

| 语言 | 风格 | 通过 |
| --- | --- | ---: |
| AntDesign | Default | 4/4 |
| PrimeNG | Aura、Lara、Nora | 12/12 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32/32 |

Shadcn 的启用和禁用背景可同色，改用控件有效 Token 分别核对启用背景、禁用背景和禁用前景。
例如 Vega 浅色的两种背景皆为 WhiteSmoke，禁用文字为 `#ffb9b9b9`。未为测试更换配色。

macOS 原生窗口使用 `screencapture -x -o -l`，客户端 580 × 350 DIP，2 倍缩放。验收进程与工作树
Desktop 控件程序集 SHA-256 一致，均为 `69a177429f7a189e7368c8ab065d907b170d09647696fc05371b916170de4af0`。
12 项原生断言通过。同状态两帧逐像素相同，90 → 89 → 90 DIP 时红色分隔符像素数为 144 → 0 → 144，
恢复帧与首帧相同。隐藏中项为 144，重新显示后 PrimeNG Aura 浅色紧凑和 Shadcn Vega 深色普通均为 288。
已复核关键帧。原生抽查与 48 组无头渲染分开统计。

## 性能

两侧各启动 10 个 Debug 进程，`AtomUI.Performance --suite space --count 12`。时间含创建、模板应用和首次布局，
按单份控件统计。各组时间列依次为均值、中位数和最近秩 P95，分配与视觉节点取中位数。
降幅为（基线 − 最终）÷ 基线。机器上有并发构建，时间有波动，不能据此推断所有场景提速。

| 场景 | 基线 ms | 最终 ms | 线程分配 KiB | 分配降幅 | 视觉节点 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Space.Horizontal.Button3 | 4.20 / 4.08 / 5.59 | 4.32 / 4.11 / 5.45 | 779.8 → 779.8 | 0.00% | 31 → 31 |
| Space.Wrap.Button15 | 25.96 / 25.36 / 33.11 | 24.93 / 24.98 / 27.67 | 3,920.8 → 3,920.8 | 0.00% | 151 → 151 |
| Space.Split.Link3 | 1.46 / 1.46 / 1.64 | 1.79 / 1.40 / 4.51 | 265.3 → 265.3 | 0.00% | 17 → 17 |
| CompactSpace.LineEdit3 | 11.10 / 11.24 / 12.40 | 11.66 / 11.23 / 14.29 | 1,689.0 → 1,684.5 | 0.27% | 86 → 86 |
| CompactSpace.LineEdit3.Vertical | 11.18 / 10.93 / 13.14 | 12.01 / 11.06 / 18.78 | 1,707.8 → 1,703.4 | 0.26% | 86 → 86 |
| CompactSpace.ButtonGroup | 10.31 / 10.22 / 13.32 | 14.52 / 10.09 / 46.60 | 1,556.3 → 1,547.8 | 0.55% | 57 → 57 |
| CompactSpace.MixedForm | 23.02 / 23.03 / 28.63 | 23.04 / 22.76 / 28.43 | 3,155.3 → 3,150.6 | 0.15% | 142 → 142 |
| CompactSpace.SingleChild | 4.60 / 4.03 / 9.54 | 5.60 / 3.83 / 15.48 | 583.2 → 581.7 | 0.26% | 30 → 30 |
| CompactSpace.WithFiller | 6.91 / 5.51 / 18.89 | 7.16 / 5.54 / 22.52 | 858.2 → 855.2 | 0.35% | 42 → 42 |

18 个按钮的紧凑组挂载后，使用同一驱动、两侧各 3 个进程，每进程 5 轮。每种操作先预热 20 次。
每轮移动 300 次，尾部移除再加入 100 次，替换 100 次，修改轨道长度 200 次。每轮结束后推进布局。
数据衡量单次输入或变更调用的开销，未测量屏幕刷新率。

| 操作 | 基线 µs | 最终 µs | 线程分配 B | 分配降幅 |
| --- | ---: | ---: | ---: | ---: |
| 跨按钮移动指针 | 2649.19 / 2165.14 / 7102.96 | 1944.32 / 1827.99 / 3381.70 | 39,599.4 → 38,927.7 | 1.70% |
| 末项移除并重新加入 | 1395.03 / 1353.94 / 2834.64 | 616.59 / 643.68 / 857.12 | 83,473.5 → 82,233.5 | 1.49% |
| 替换末项 | 1045.53 / 917.41 / 3290.45 | 408.62 / 396.65 / 522.68 | 62,745.5 → 61,505.5 | 1.98% |
| 修改末项轨道长度 | 4.23 / 2.10 / 17.52 | 2.27 / 1.58 / 6.96 | 457.2 → 377.2 | 17.50% |

`AtomUI.GalleryPerformance --showcase space --iterations 10 --warmup 1 --cold-iterations 1`，
1300 × 900 无头窗口。重复导航均值 289.80 → 220.86 ms，中位数 205.17 → 203.23 ms，
P95 651.86 → 272.23 ms，平均分配 87,008.16 → 87,017.92 KiB，视觉节点 653 → 653。
单次冷导航 740.64 → 700.47 ms，只作冒烟。单独将页头基类文本从 Control 改为 AbstractSpace 时，
平均分配升至 87,396.76 KiB，恢复原文字后减少 378.84 KiB。文档列出直接基类，保留原有页头。
页面分配较原版微增 9.76 KiB，不宣称页面整体性能提升。

## 验证边界

独立的 `--verify-addon-states` 前后均有两条相同失败。`AddOnDecoratedBox` 的原图标和动态右图标
期望 `#ffde5022`，实际 `#ffca441c`。该场景没有实例化 Space 或 CompactSpaceAddOn。未改动输入外壳或放宽原断言。
涉及紧凑布局、拉伸、重复通知及变换复用的断言未报错。

`dotnet build controlgallery/AtomUIGallery.Desktop -c Release -f net10.0` 通过，0 警告、0 错误。
使用编译绑定、现有类型与生成的资源标识，不增加动态发现路径。没有 NativeAOT 发布、全仓回归或跨平台验证。
成员审计覆盖 `src/AtomUI.Controls/Space` 和 `src/AtomUI.Desktop.Controls/Space`，12 个文件、
6 个控件、0 项问题。静态初始化顺序已复核。控件目录、Gallery 示例视图与 Space 性能目录的注释检查为 0 项。

## 清理和最终定向验证

控件临时验收不进入常驻单元测试。外部临时工程、原生截图、堆转储、采样记录及专用产物均已清理，
驱动和窗口已退出。仓库仅更新既有 Space 专项的输入验证方式。清理后执行以下命令。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Controls/Space \
  --path src/AtomUI.Desktop.Controls/Space \
  --path controlgallery/AtomUIGallery/ShowCases/Layout/Space \
  --path tools/performances/AtomUI.Performance/Suites/Space
```

最终定向运行耗时 40.829 秒，Controls 34、Generator 385、Gallery 42，共 461 项通过。
统一入口返回 `pending`（退出码 2），唯一待登记项为 `performance`。
[验证策略](../../../scripts/verification/test-policy.json)没有为该通用项提供可注册的验收命令。
依据[专项验证规则](../../engineering/workflows/affected-verification.md)单独列出上面的性能基线与实测，
未调整策略。`git diff --check` 通过，控件文档和本记录的相对链接已核对。

## 尺寸类型别名复核

按用户要求在 `CompactSpace.cs` 内用 `CompactSpaceSize` 和 `CompactSpaceUnitType` 分别指代
`Avalonia.Controls.GridLength` 和 `Avalonia.Controls.GridUnitType`。隐藏轨道显式取零像素。
别名仅在该文件生效。用 ILSpy 对比此次命名调整前后的 Debug 程序集，`ItemSizeProperty`、
`GetItemSize` 和 `SetItemSize` 的公开签名均保持 `GridLength`。未恢复旧公开类型。

Desktop 控件构建零警告、零错误，`--verify-space-states` 通过。成员与注释检查均为零问题。
`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Space`
返回 `iteration-passed`，385 项通过，耗时 75.653 秒。别名未改变 AXAML 或布局语义，沿用前述主题矩阵结果。

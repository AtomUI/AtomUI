# SplitButton 重构与验收记录

2026-12-13，完整方案汇报后用户回复「我同意」（请求 `call_7f1f456fc2d54f11bfd0424d2c937d45`）。
上海时间 17:05:42 从本地 `release/6.0` 的 `250fa98ed` 创建 `optimize/SplitButton`。
使用原工作区 `/Users/chinboy/Projects/dotnet/AtomUI`，未新增 worktree。验收汇报后，用户授权提交本次变更、
合入本地 `release/6.0` 并清理本次开发分支。没有独立的 SplitButton worktree 需要移除。

## 设计与复现

[公共契约](../../controls/desktop/general/split-button/overview.md)与[迁移说明](../../controls/desktop/general/split-button/changelog.md)
记录了 `ButtonType`、快捷键和组合宽度的变更。主文件从 1,355 行减至 1,088 行。
新增 68 行内部面板负责一次排列两段按钮及接缝。按需创建的私有快捷键绑定负责路由和窗口解绑。
模板负责静态视觉与分隔 Token，删除未消费的悬停状态、恒假选中态、位置变化的无效订阅和手工尺寸覆盖。
11 条 Flyout 中继从挂载时移至首次实际打开前，同一宿主重复打开可复用。
[实现原理](../../controls/desktop/general/split-button/implementation.md)记录状态及释放边界。

原版和重构版使用同一临时 net10.0 驱动、AtomUI Window 和真实输入路由。参考本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1 标签（`f82550b9c`）。

| 操作 | 原版或中间版本复现的失败 | 最终结果 |
| --- | --- | --- |
| 主按钮聚焦后按一次 Enter | 原版两次 Click、两次命令 | 各一次，处理事件可取消命令 |
| 首次设置快捷键，卸载后改键 | 原版首次挂载清空手势。中间版本的子按钮还原旧键 | Ctrl+K 只在变更前触发，重挂后只有 Ctrl+J 触发 |
| 命令不可执行，卸载后移除命令再挂载 | 原版仍禁用 | 重新计算启用状态 |
| 保留 Gallery 的 44 DIP 高度、18 DIP 水平内边距和 15 字号 | 原版自然宽 129，副段到 128。设宽 220 时主段起点 −110，两段各宽 220。最小宽 200 导致总宽 400 | 自然宽仍为 129，副段到达末端。设宽 220 时主段为 0 至 170，副段为 169 至 220。最小宽 200 时组合宽 200 |
| 两个控件共享菜单，间距为 13 和 27，打开首个后移除或替换另一个 | 原版间距取 27，非当前控件会关闭弹层 | 间距为 13，未错误关闭。反复切换锚点后只跟随当前宿主 |
| 取消打开后卸载 | 原版仍保留定位目标 | Flyout 清除父级和目标，待恢复的钉住请求保留 |
| 从 Default 切换到 Text | 中间版本保留 1 DIP 重合 | 类型和边框变更使面板排列失效，文字按钮直接相接 |
| 配置回调中替换菜单 | 中间版本把原手势交给新菜单 | FlyoutStateHelper 核对原锚点和弹层，两个菜单都未打开 |

原版专项工具有 4 项失败，检查仍要求脱离后保留事件处理器，实测为零。现有
`--verify-splitbutton-states` 改用真实窗口和菜单，检查打开、替换、关闭、重开与卸载，移除反射模拟。
原版临时驱动 74 项中 15 项失败，包含两个采样时机问题。最终 74 项与扩展 129 项均通过，覆盖取消关闭、
钉住与隐藏恢复、触发延时、换模板、紧凑组合、动态类型、样式恢复、快捷键、命令和七个语义部件专用 Style。

- RTL 切换后立即采样，原版和重构版均能在新坐标命中旧按钮。检查镜像、坐标、裁剪、层级和实际输入后，
  在同一位置等渲染帧提交，命中正确。该结果只证明提交后的状态。产品没有为切换瞬间增加延时。
- 外部保留菜单和命令，卸载后命令订阅数为零。首次只推进作业队列，手势计时器仍持有图标及其模板父级。
  两次转储未产出有效文件，改用临时驱动追踪到 DispatcherTimer 的长按回调。在同一输入后运行调度器主循环
  800 毫秒，强制回收后旧控件弱引用失效。Gallery 整页进出 3 次后旧页面存活数为 0。

## 设计语言与渲染

按[变种清单](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs)逐个切换风格。
每种风格各测 Light、Dark 与 Normal、Compact 的四种组合。原版 768 个状态、3,936 项检查通过。
最终每组为五种按钮类型 × 四档尺寸 × 两种危险状态，另查禁用、主题身份、分隔、悬停前后几何及主副操作。

| 设计语言 | 风格 | 变种 | 最终状态数 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 160 |
| PrimeNG | Aura、Lara、Nora | 12 | 480 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 1,280 |

48 组 1,920 个状态共 8,832 项检查通过。Skia Headless 帧中，左侧默认主操作区域（x 14–64，y 48–459）
有 47 对逐像素相同，AntDesign Dark Compact 有 2,643 个像素不同，最大通道差 8。该比较限于共同区域，
新增按钮和接缝区域另行检查。macOS 原生窗口为 850 × 510 DIP，缩放 2，最终 NSWindow 4127。
最初手动驱动的窗口只能回退到 RenderTargetBitmap，个别单点取色落在文字上。最终使用桌面主循环和
`screencapture -l`，填充色按实际内容区众数核对，通道容差 8。相同状态、移动 1 DIP、还原的差异分别为
0、95,116、0。AntDesign 浅色普通、PrimeNG Lara 深色紧凑、Shadcn Vega 浅色普通、Maia 深色普通和
Lyra 深色紧凑共 233 项通过。已人工复核三套语言的关键帧。

Gallery 增加整行按钮类型卡和 Focus 触发，四份 XLIFF 的 49 个键与英文源文一致。共 7 张示例卡，
含语义预览在内有 24 个控件声明。AntDesign 浅色普通、PrimeNG Nora 浅色紧凑、Shadcn Lyra 深色紧凑
整页快照分别为 1300 × 1506、1300 × 1484、1300 × 1352。

## 性能对照

`AtomUI.Performance --suite splitbutton --count 60`，前后各三个进程，取创建、套模板和首次布局的中位数。
按整组计，分配为当前线程托管分配，降幅为（原值 − 新值）÷ 原值。首次后测与原生编译重叠，
另在编译结束后按同配置独立复测。下表采用独立复测值。

| 场景 | 毫秒/组，原 → 新 | KiB/组，原 → 新 | 分配降幅 | 视觉节点，原 → 新 |
| --- | ---: | ---: | ---: | ---: |
| Default.Closed | 3.832 → 3.925 | 698.7 → 661.2 | 5.4% | 26 → 24 |
| Primary.Icon.Closed | 4.795 → 4.423 | 766.1 → 727.9 | 5.0% | 27 → 25 |
| NoFlyout.Closed | 4.440 → 4.044 | 677.8 → 648.9 | 4.3% | 26 → 24 |
| Hover.Closed | 4.419 → 3.862 | 698.4 → 661.0 | 5.4% | 26 → 24 |
| Small.Danger.Closed | 4.437 → 3.446 | 708.8 → 672.6 | 5.1% | 26 → 24 |
| CompactSpace.Pair | 9.970 → 6.675 | 1498.1 → 1421.0 | 5.1% | 57 → 53 |
| Batch6.Closed | 14.886 → 15.212 | 4326.0 → 4096.7 | 5.3% | 158 → 146 |

默认和六实例的耗时中位数分别增加 0.093 和 0.326 毫秒，约 2.4% 与 2.2%。其余五项下降。
七项分配均下降。未据此推断整页加载速度。开合路径验证了行为和资源释放，未获取独立的前后开合耗时。

## NativeAOT

默认 SDK 首次发布在生成原生代码阶段退出，未给出具体错误。临时工程单独选择 .NET SDK 10.0.403、
Xcode macOS 26.5 SDK，限制构建并发，使用相同控件程序集（SHA-256 前缀 `aa95135fddf4`）。
`dotnet publish -c Debug -r osx-arm64 -p:PublishAot=true` 成功，临时采样代码有一条位图保存 API 弃用警告。
实际运行 Mach-O arm64，74 + 129 项均通过。覆盖范围为 SplitButton 验收宿主，未执行整套 Gallery 发布。

## 清理与最终验证

已关闭临时宿主，清理本次临时工程、复现用例、截图、采样、诊断与 NativeAOT 产物。未增加常驻单测。
保留现有性能场景及其真实菜单检查。成员结构检查覆盖 `src/AtomUI.Desktop.Controls/SplitButton`、
`Flyouts/Flyout.cs` 与 `Flyouts/FlyoutStateHelper.cs`，6 个 C# 文件、4 个识别出的控件声明，0 项问题。
已核对 ButtonType 注册、HotKey 注册与面板静态初始化。按 HEAD 比较无新增源码注释问题，
Gallery 目录仍有 55 项既有 XML 注释缺失。控件文档相对链接与 `git diff --check` 通过。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/SplitButton \
  --path src/AtomUI.Desktop.Controls/Buttons/Themes/SplitButtonTheme.axaml \
  --path src/AtomUI.Desktop.Controls/Flyouts/Flyout.cs \
  --path src/AtomUI.Desktop.Controls/Flyouts/FlyoutStateHelper.cs \
  --path controlgallery/AtomUIGallery/ShowCases/General/SplitButton \
  --path tools/performances/AtomUI.Performance/Suites/SplitButton \
  --path tools/performances/AtomUI.Performance/Suites/Button/ButtonScenarios.cs
.artifacts/bin/Debug/net10.0/AtomUI.Performance --verify-splitbutton-states
```

清理后运行耗时 102.676 秒，构建成功，PrimeNG 3 项、Shadcn 30 项、生成器 390 项、Gallery 42 项，
共 465 项通过。控件程序集哈希与专项一致，开合专项通过。没有执行全仓回归。
统一验证返回 `pending`（退出码 2），错误列表为空。唯一未登记项为 `performance`。
[策略](../../../scripts/verification/test-policy.json)的通用性能项没有注册核验命令，
[执行器](../../../scripts/verification/affected/runner.py)只接受已注册的完整命令。七个场景的前后实测见上表。

## 实心分隔线的脚本视觉复验（第一轮，线宽已由末节更新）

用户指出 Size 四档蓝色按钮的分隔线不可见，随后提供 Submit 参考图。已确认 2× 屏幕也只占一个物理像素
（请求 `call_cf44a786ed454ac0a492f43937bd6abb`）。本节为分隔线修正后的结果，前文的性能和
NativeAOT 数值对应修正前的程序集。

本地 `/Users/chinboy/Projects/ReferenceProjects/ant-design` 6.7.2（`dfe2d557a8`）中，
`components/dropdown/demo/loading.tsx` 第三组是两个 Primary 按钮组合的 Space.Compact。
`components/button/style/compact.ts` 中第二个实心按钮的 `::before` 使用 `width: lineWidth`，
`components/theme/themes/seed.ts` 默认值为 1，单位为 CSS px，副按钮悬停时隐藏。
参考图的 x=515 和 516 两列从 y=375 到 438 均为 #3F96FF，底色为 #1777FF。
对照图提供约 1.37∶1 的明暗关系，AtomUI 按本次确认使用更细的单列线宽。

### 原场景和单变量对照

临时驱动使用实际 GalleryApplication、WorkspaceWindow 和 SplitButtonShowCase，调用导航命令进入页面。
窗口 1300 × 900 DIP，macOS 渲染倍率 2，视口 1011 × 859 DIP，向下滚动 56 DIP，保留默认动效。
通过 `zsh compare.sh` 依次加载修正前和修正后的控件及 Ant Design 取值包，使用 `screencapture -l`
采集窗口。只读检查有效画刷、布局、裁剪、叠放、命中和像素。两版对 Large 都执行移动 1 DIP、复位、
公开画刷改成洋红色的相同操作。

原始模板的接缝背景实际跟随主按钮，设置分隔画刷没有改变像素。底色和线条分开后，
洋红色覆盖已能命中一列，但默认画刷 #2072E9 与填充 #126BEE 只有约 1.06∶1。
仅调整 Ant Design 取值规则中的默认线色后，正常线为 #4388ED，危险线为 #E15E63。
保留显式画刷和悬停色。面板将线条排在接缝靠副按钮一侧，原有两段尺寸不变。

| 样例 | 物理列 x | 起止行 y，含端点 | 修正前可辨列数 | 修正后可辨列数 |
| --- | ---: | --- | ---: | ---: |
| Large | 1789 | 784–863 | 0 | 1 |
| Middle | 2040 | 800–863 | 0 | 1 |
| Small | 2227 | 816–863 | 0 | 1 |
| Custom | 2122 | 904–991 | 0 | 1 |
| Danger | 1076 | 1086–1149 | 0 | 1 |
| 自定义图标 | 2047 | 1413–1476 | 0 | 1 |

第一轮校准受外部指针、标题栏激活和按钮阴影影响，分别观察到 13,082、4,348 和 16 个像素的差异。
最后用独立原生窗口验证采样，两版相同帧、移动 1 DIP、复位的差异均为 0、240、0。
主窗口继续保留原始按钮移动与复位。NSWindow 4448 和 4462 的同状态两帧差异均为零，
按钮移动后分别变化 3,130 和 3,132 个像素，复位均为零。前版 21 项中 8 项失败，后版 29 项通过。
逐行检查六组按钮的接缝和相邻列，共 408 行，每行只有一列改变。两版整窗另有 47,692 个像素差异，
全部在标题栏和导航栏内。已人工查看关键帧，主色和危险色按钮均能看到连续细线。

### 变种和交互

同一驱动用 `bin/Debug/net10.0/Seam head` 在 Skia Headless 下切换 48 个变种，每组核对四档尺寸和危险实心，
并验证 Ant Design 在 1×、1.25×、1.5×、2× 的线宽。PrimeNG 保持实心同色，Shadcn 保持上下内缩。
代表变种还执行副按钮悬停、移开、主按钮点击和菜单开关。共 1,588 项检查通过。
控件和 Ant Design 取值包 SHA-256 前缀分别为 `31bd7a02ce5d`、`98dfe0af05b3`。

### 本次分隔线验证收尾

取证全窗 2600 × 1800 像素。修正前后对比，六条分隔线以外的 47,692 个不同像素全部在标题栏和左侧导航栏，
组件示例内容区没有其他差异。已关闭本次进程并删除驱动、临时用例和 57 个登记的取证文件，
脚本对仓库的二进制审计无异常。控件与 Ant Design 取值包成员审查共 5 个文件、2 个控件声明、0 项问题，
本次控件、模板、取值规则注释检查无违规。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/SplitButton \
  --path src/AtomUI.Desktop.Controls/Buttons/Themes/SplitButtonTheme.axaml \
  --path src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/SplitButton
```

清理后分隔线相关模块验证返回 `iteration-passed`，用时 83.219 秒。Core 6 项、设计语言一致性 3 项、
PrimeNG 3 项和生成器 390 项，合计 402 项通过。本次范围没有修改性能工具，未重复运行全仓测试或 AOT 发布。


## 最终线宽按 Ant Design 采用 1 DIP

用户在核对 Ant Design 源码后明确将线宽调整为 1 DIP，取代上一轮固定单列的要求。
普通贯通线读取接缝背景取整前的宽度，默认来自 `LineWidth`。仅贯通线关闭布局取整，保留原有按钮和接缝槽尺寸。
Shadcn 的内嵌线沿用原来的一个物理像素，PrimeNG 保持实心同色。本轮只调整线宽，沿用上一轮的画刷和悬停规则。

### 原生窗口前后对照

沿用上一轮 Gallery 宿主、1300 × 900 DIP 窗口、2× 缩放和 56 DIP 滚动偏移。
临时程序通过 `zsh run.zsh red` 和 `zsh run.zsh green` 运行。程序集 SHA-256 前缀从 `31bd7a02ce5d`
变为 `7d35bcce86c0`。校准窗口先关闭时观察到标题栏 4,348 个像素变化和按钮阴影 30 个像素的单通道微差，
因此把独立窗口校准放在主窗口取证之后，完整重放两版。前后 NSWindow 为 4611、4625。
Gallery 同状态帧差均为零。Large 平移 1 DIP 后差异分别为 3,132、3,133 个像素，复位均为零。
独立采样校准均为 0、240、0。44 项断言中，旧版有 16 项线宽或像素列断言失败，调整后全部通过。

| 样例 | 旧版物理列 | 最终物理列 | 连续高度，物理像素 |
| --- | ---: | ---: | ---: |
| Large | 1789 | 1788–1789 | 80 |
| Middle | 2040 | 2039–2040 | 64 |
| Small | 2227 | 2226–2227 | 48 |
| Custom | 2122 | 2121–2122 | 88 |
| Danger | 1076 | 1075–1076 | 64 |
| 自定义图标 | 2047 | 2046–2047 | 64 |

已查看两版原生截图。贯通线连续、清晰，画刷仍为 #4388ED 和 #E15E63。逐行检查两列和相邻像素，
整幅 2600 × 1800 图仅有左侧新增的一列发生变化，总计 408 个像素。另测公开分隔画刷的洋红色覆盖。

### 变种、缩放与输入

`zsh run.zsh head` 复用同一个 Gallery 页面，切换 48 个内置变种，每组核对四档尺寸与危险实心。
代表变种脚本覆盖真实悬停、移开、主操作、菜单开关和类型切换。Ant Design 在 1×、1.25×、1.5×、
2× 的线条 Bounds 均为 1 DIP。1× 核对一列、2× 核对两列贯通分隔色。非整数缩放核对逻辑宽度和物理边界，
不要求非整数宽度恰好填满整数列。初次直接比较浮点坐标有 4 处不相等，复查差值为
7.1 × 10⁻¹⁵ 至 1.42 × 10⁻¹⁴ DIP。保留原始差值记录，按相同缩放换算后像素边界完全重合。
最终脚本 1,100 项通过。PrimeNG 的同色接缝和 Shadcn 的内嵌线通过。

### 清理与定向检查

本轮未新增常驻测试、公开属性、绑定订阅或计时器，静态初始化顺序不变。已删除临时工具与 37 个登记文件，
取证审计未发现仓库内新增二进制。成员布局检查覆盖 SplitButton 目录 4 个 C# 文件、2 个控件声明，
未发现问题。控件与模板注释检查、文档链接和 `git diff --check` 通过。

首次并发构建未刷新 Gallery 输出，单进程构建 `AtomUIGallery.Desktop` 成功，零警告、零错误。
Gallery 的桌面控件程序集与验收程序 SHA-256 一致。现有 `--verify-splitbutton-states` 通过。
清理后执行以下定向命令，41.61 秒，PrimeNG 3 项、生成器 390 项，共 393 项通过，
状态为 `iteration-passed`。本轮不涉及工具链、注册和直接运行时反射，未重新发布 NativeAOT。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/SplitButton \
  --path src/AtomUI.Desktop.Controls/Buttons/Themes/SplitButtonTheme.axaml
```

## 按设计语言复核副按钮悬停

本轮针对用户提供的 Large 实心按钮悬停截图。保留 1 DIP 贯通线、控件原宽高、动作分区和触发时机。
使用 Gallery 的原始 SplitButtonShowCase、1300 × 900 DIP 窗口、2× Skia Headless、
1011 × 859 DIP 视口和 56 DIP 滚动偏移。输入经 Avalonia Headless 路由，未移动系统指针。
Ant Design 的副按钮为 39 × 40 DIP，中心 (914.5, 412) 命中省略号图标，主段与副段的左、中、右命中正确。
检查了模板父级、裁剪、变换、层级、有效可见性和指针命中。使用默认动画。此前原生截图验证了静态线宽，
本轮悬停与按下的取证后端为 Skia Headless。

| 依据与场景 | 修正前 | 修正后 |
| --- | --- | --- |
| Ant Design 6.7.2，本地 `/Users/chinboy/Projects/ReferenceProjects/ant-design`，`components/button/style/compact.ts` 和 `variant.ts` | 浅色普通主段 #126BEE，静止线 #4388ED，悬停副段 #2072E9，接缝仍是主段底色 | 副段及其接缝同为 #4388ED，主段颜色不变。深色副段与接缝同为 #3C83E3。移开后恢复 1 DIP 线 |
| [PrimeUIX 的 SplitButton 样式](https://raw.githubusercontent.com/primefaces/primeuix/main/packages/styles/src/splitbutton/index.ts)，Aura 浅色普通 | 常态 #020617，悬停副段 #1E293B，接缝停在 #020617 | 接缝跟随副段变为 #1E293B，按住时随副段使用按压色。危险色取当前预设的按钮色阶 |
| [Shadcn 的分组分隔线](https://ui.shadcn.com/docs/components/base/button-group#separator)，Vega 浅色普通 | 主段 #171717，副段悬停 #454545，内嵌线 #3F3F3F | 静止、悬停、按压和移开四帧均与修改前逐像素相同，菜单展开保持副段高亮 |

贯通接缝底色取自副按钮，内嵌接缝取自主按钮。命名部件的编译绑定放在同一模板的面板样式内。
Ant Design 在 SplitButton 的取值作用域内推导默认分隔和触发高亮，未改动共享 Button。
显式全局和控件级悬停色 #136DEE 均保留，单独覆盖分隔线时副按钮仍用 #4388ED。
默认亮暗主色和危险色下，白色图标与悬停底色的最低对比度约为 3.49∶1。
中间版本在退出悬停时一起卸载了 ThemeFill，PrimeNG Aura 约 210 毫秒时画刷为空。
稳定提供该画刷、仅在悬停时应用后，约 210 毫秒恢复原色。另一处深色接缝与副按钮相差最多 7 个通道值，
只调整接缝与阴影叠放顺序后差值归零。未加延时或额外事件处理器。

### 验收与性能

临时驱动以 `Hover short red` 和 `Hover short green` 驱动三套语言的同一组悬停、按下、移开、主操作和菜单流程。
原版 182 项中 15 项失败，增加菜单展开态颜色检查后 185 项通过。同状态、移动 1 DIP、复位的全帧差值
为 0、2,966、0。已查看三套语言的关键帧。三组匹配场景的常态和移开帧均与原版相同。
Ant Design 的悬停差异仅在副段及接缝，PrimeNG 的悬停和按下都只改变了两列接缝像素。

`Hover all final` 逐个切换 48 组，覆盖每组的实心主色与危险色，代表变种另查四档尺寸、禁用、画刷覆盖、按压、
菜单开关和返回原语言。1,319 项通过。Gallery 重新构建后 Shadcn 包的文件哈希改变，使用交付包再测全部
32 个 Shadcn 变种，759 项通过，计数不与前面相加。最终控件程序集哈希前缀 `25c7365e8329`，
Ant Design、PrimeNG、Shadcn 取值包依次为 `7f3f5ff8381b`、`badde421e6e2`、`f5b256ed6e18`。
Gallery Debug 构建零警告、零错误。`--verify-splitbutton-states` 通过。

最后按 `--suite splitbutton --count 60` 重测三个进程。默认单实例视觉节点仍为 24。
默认、主图标、无弹层、悬停、小号危险、紧凑双实例、六实例的分配中位数分别为
684.7、753.6、672.3、684.1、695.9、1,470.4、4,250.6 KiB。均低于最初重构前的对应值，
高于前文第一次重构后的数据。默认实例相对最初 698.7 KiB 减少 2.0%，相对 661.2 KiB 增加 3.6%。
本轮同序耗时为 5.636、5.409、4.991、5.122、4.407、9.002、16.691 毫秒，环境负载不同，无法证明提速。

本轮未增加公开 API、C# 绑定、定时器或常驻测试。已停止临时宿主并清理脚本、工程和 101 个登记文件，
二进制审计无发现。4 个取值规则文件的结构检查无问题，模板和取值规则注释检查、文档链接和
`git diff --check` 均通过。清理后以下命令返回 `iteration-passed`，557 项通过，耗时 53.045 秒，
无错误或剩余专项。本轮没有重跑全仓回归和 NativeAOT 发布。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/Buttons/Themes/SplitButtonTheme.axaml \
  --path src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/SplitButton/SplitButtonTokenRule.cs \
  --path src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/SplitButton/SplitButtonTokenRule.cs \
  --path src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Stages/PrimeNGSplitButtonTokens.cs \
  --path src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/SplitButton/SplitButtonTokenRule.cs
```

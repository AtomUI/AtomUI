# ButtonSpinner 附加图标重构与验收

2026-12-14 14:23（上海时间），方案汇报后用户回复「我同意」（请求 `call_ccb1f5a3dc9b47149ee1b48b54a27e96`）。
从本地 `release/6.0` 的 `1014db897` 创建 `optimize/SizeTypeAwareIconPresenter`，工作区位于
`/Users/chinboy/.codex/worktrees/optimize-SizeTypeAwareIconPresenter/AtomUI`。用户在验收后授权提交本次全部改动、线性合并到主线并删除该分支及工作区。
迁移说明见 [ButtonSpinner 变更记录](../../controls/desktop/navigation/button-spinner/changelog.md#2026-12-14)。

## 复现与根因

对照同库的 `IconPresenter`、`AddOnContentPresenter` 和 `SpinIndicatorTheme`，核对本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签中 `ContentPresenter` 的子元素管理逻辑。
原版在应用模板和任一槽位变化时扫描四个属性，将内部呈现器写回宿主。旧图标在离树后仍是内层呈现器的子元素。
新实现保留内容绑定，使用已有的槽位呈现器管理父子关系，按宿主的有效 Token 绑定直接子图标的默认宽高。
`SpinnerHandleWidth` 的注册和包装移动至公共属性区，仍使用原有注册类型和默认值。保留公共 `StdPseudoClass.Empty` 常量。

临时 `Probe` 引用本工作区项目，运行 `MODE=measure` 记录基线，`MODE=all` 执行完整矩阵。
核对实际载入的桌面程序集 SHA-256 前缀，原版为 `9904ed1ec7b2`，交付版为 `e9af461fab82`。
最终以同一个驱动运行 `MODE=quick`，仅更换原版与交付版程序集。原版有 29 项失败断言（退出码 2），包含同一问题在不同槽位和示例上的重复触发。交付版全部通过（退出码 0）。

| 场景 | 原版 | 交付版 |
| --- | --- | --- |
| 逐槽绑定设置图标 → 时钟图标 → 文字 → 空值，离树后恢复首个图标并重新挂载 | 初值通知两次，换图失效，四槽均触发已有视觉父级异常 | 初值通知一次，六次变更对应六次通知，清空后逻辑和视觉父级均为空 |
| 保持宿主存活，替换图标，等待布局后回收 | 旧图标弱引用仍存活 | 旧图标已回收 |
| 直接图标、自定义数据模板、嵌套内容 | 自定义模板收到内部包装对象 | 模板收到原始值，模板根和嵌套图标保留各自尺寸，局部 23 × 19 DIP 保持有效 |
| `NumericUpDown` 外侧图标切换 | 动态换图失败 | 换图、Input 与 Spinner 切换、隐藏按钮后均只有一个目标图标 |
| 状态色 | 初始警告、错误图标使用普通色，运行时改变状态后才生效 | 首次显示即使用状态色，四种边框、禁用、显式画刷均已核对 |

`MODE=input` 通过 Avalonia Headless 指针路由进入并离开浮动手柄所在输入框。右侧图标横坐标为
394 → 375.5 → 394 DIP，左侧为 32 → 50.5 → 32 DIP。两种位置点击增减按钮均各触发一次对应的 `Spin`。
在 AXAML 中使用生成的左右内侧 Semantic Part Style，分别命中 0.75 和 0.84 的透明度。

## 原生窗口与主题

macOS arm64、.NET 10、Avalonia 12.2.1。使用 `atom:Window`，客户区 520 × 660 DIP，缩放 2 倍。
取自 Gallery 两个页面的原始 400 DIP 示例保留文字、画刷和状态。按 NSWindow 编号执行 `screencapture`。
同状态重复采样、移动 1 DIP 和还原后的差异依次为 0、17,513、0 像素。原始示例中 711 个变化像素限于三个时钟图标的状态色。
`UserOutlined` 的绘制指令读取 Stroke 通道，验收按实际通道比较像素，并单独断言显式 Fill 值。

| 设计语言 | 样式 | 桌面主题数 | 主题与尺寸组合数 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 16 |
| PrimeNG | Aura、Lara、Nora | 12 | 48 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 128 |

每种样式覆盖浅色、深色及默认、紧凑密度，每组同时显示四种尺寸的四槽 ButtonSpinner 和两种模式的 NumericUpDown。
逐项核对主题提交、图标有效宽高、可见性与实际着色。常规矩阵 48 组客户区无像素差异，整窗有差异的 15 组仅涉及系统标题栏。
单独覆盖 ButtonSpinner 与 NumericUpDown 的三档图标尺寸，再恢复默认值。Ant Design 另有 4 组 Mobile 参数在桌面窗口中通过，未做移动设备验证。

临时宿主发布使用 `dotnet publish Probe.csproj -c Release -f net10.0 -r osx-arm64 -p:PublishAot=true -p:EnableTrimAnalyzer=true -p:EnableAotAnalyzer=true -p:RuntimeFrameworkVersion=10.0.14 --self-contained true`。
外部工程补齐构建任务程序集路径和应用端源生成器，生成启动注册信息后，原生程序启动、原始示例和 52 组主题状态检查均通过，发布零警告。

## 成本对照

单控件使用同一 Debug 驱动，按原版、候选、候选、原版顺序独立启动。两次运行分别预热 2 批、测量 9 批。
每批创建并布局 20 次，或换图、切换尺寸 40 次。按 `GC.GetAllocatedBytesForCurrentThread` 差值除以操作数，
取两次运行的平均值，单位为字节。变化为（候选 − 原版）÷ 原版。候选与交付版使用相同的尺寸绑定和模板判断。

| 每次操作 | 原版 | 候选 | 变化 |
| --- | ---: | ---: | ---: |
| 创建带一个齿轮图标的 ButtonSpinner | 857,530 | 822,274 | −4.1% |
| 更换右侧图标 | 98,017 | 40,614 | −58.6% |
| 同一实例连续换图 440 次后切换大小 | 1,162,540 | 27,790 | −97.6% |
| 创建无附加图标的 ButtonSpinner | 758,934 | 779,014 | +2.6% |
| 未设置附加图标时切换大小 | 25,415 | 26,826 | +5.5% |

四个槽位同时使用图标的视觉后代从 40 个降至 32 个。连续换图数据仅代表保留同一宿主的压力场景。
无图标时仍有尺寸资源和四个模板判断的成本。单独移除模板判断可减少每次创建约 7.6 KB 分配，但会把样式扩展到自定义模板生成的根图标。
为保证模板能决定自身内容的尺寸，保留了此判断。

Gallery 使用 `AtomUI.GalleryPerformance` 的 `--showcase buttonspinner --cold-iterations 10 --warmup 5 --iterations 30 --timeout-ms 30000`。
Debug、Headless、1300 × 900，通过侧栏点击导航。每次运行都使用对应的完整构建。页面保留 79 个图标，视觉节点
1,176 → 1,158，`IconPresenter` 81 → 72，与 9 个附加图标各移除两层包装一致。

| 页面耗时（毫秒） | 原版均值 / 中位数 / P95 | 交付版均值 / 中位数 / P95 |
| --- | --- | --- |
| 首次进入 | 1439.25 / 1035.21 / 3099.43 | 857.22 / 853.73 / 889.09 |
| 重复进入 | 263.64 / 251.53 / 325.25 | 232.10 / 231.84 / 249.52 |

交付版首次采样与原生编译重叠，重复导航中位数为 426.86 ms。另一次混用旧控件程序集和新 Gallery 启动信息，
在启动错误处理处等待，未产生页面样本。表中取无并发编译时的完整构建结果。原版冷启动波动较大，未据此推算整页提速比例。

## 清理与最终检查

临时驱动、工程、快照、发布文件、二进制对照样本和日志已从系统临时目录移除，相关进程已停止。
没有增加常驻控件测试。成员布局检查覆盖 `ButtonSpinner.cs` 与 `StdPseudoClass.cs`，共两个文件、一个控件，零问题。
两份源文件和两份现行主题的注释检查无违规，修改的控件文档相对链接和 `git diff --check` 通过。

清理后执行以下命令。耗时 101.12 秒，结果为 `iteration-passed`。
Core 635 项、Generator 383 项全部通过。已删除的桌面基元由构建验证，行为证据来自前述临时驱动。未运行全仓回归。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/ButtonSpinner \
  --path src/AtomUI.Desktop.Controls/Primitives/SizeTypeAwareIconPresenter/SizeTypeAwareIconPresenter.cs \
  --path src/AtomUI.Core/StdPseudoClass.cs
```

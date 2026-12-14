# InfoPickerInput 重构与验收

2026-12-14 上海时间 14:24，用户审阅方案并回复“我同意”后，从本地 `release/6.0` 的 `1014db897`
创建 `optimize/InfoPickerInput` 和 `/Users/chinboy/.codex/worktrees/optimize-InfoPickerInput/AtomUI`。
改动覆盖共享输入、日期与时间的单值和区间选择器、对应模板、文档及日期专项工具。用户审查后授权提交全部改动、线性合入 `release/6.0` 并清理分支与工作树。提交前将开发分支快进至 `22e12e743`，核对原有差异不变。

[迁移表](../../controls/desktop/data-entry/date-picker/changelog.md#infopickerinput-迁移)列出公开和受保护成员变化。
[日期实现](../../controls/desktop/data-entry/date-picker/implementation.md)和[时间实现](../../controls/desktop/data-entry/time-picker/implementation.md)分别记录业务规则。
四种选择器的值类型、语义样式路由和日期时间算法不变。间距 Token 由范围时间专用改为四个选择器各自的 `PopupMarginToAnchor`。

## 功能与视觉

macOS arm64，.NET SDK 11.0.100，net10.0 Release。临时驱动引用工作树源码、三种取值包和仓库的
`DesignLanguageVariants.All`。自动化通过 AtomUI 窗口、Avalonia Headless 和 Skia 执行。对同一模板的回挂用例同时核对了编辑器引用未变。

| 检查组 | 证据 |
| --- | --- |
| 原始 43 项 | 原版 25 项未达到目标，包含替换活跃 Presenter 结束编辑的新契约。新版 43 项通过。焦点内切换只读、程序清空、重挂清除、日期半选、附加内容模板、预先打开和重新挂载默认值均已覆盖。 |
| 区间几何 3 项 | 输入宽度从 430 增至 540 DIP，原结束端指示条起点和宽度停在 258 和 142，新值与输入框同为 313 和 197。双月箭头从前缀之后的起点切换到终点再返回，偏移为 69.2、281.2、69.2 DIP。 |
| 主题 1,488 项 | Ant Design Default、PrimeNG Aura/Lara/Nora、Shadcn Vega/Nova/Maia/Lyra/Mira/Luma/Sera/Rhea 各自交叉浅色、深色和默认、紧凑密度。48 组核对激活的设计语言、样式、外观和密度。四个控件共 192 组检查编辑器、无焦点打开的激活态、关闭恢复、点击打开、Escape、清除和适用的区间指示。此组关闭动效以同步断言。 |
| 交互 188 + 24 项 | 四档尺寸、四种输入外观、RTL、CompactSpace、错误与 Form 反馈、运行中切主题、模板替换、固定打开、重挂、日期部分确认、时间跨夜、清除后绑定、Tab 往返、外点关闭、禁用和动效中快速重开。专用 AXAML Style 命中时间范围前缀、双编辑器和弹层根。输入取消通过真实键盘文本事件复验，直接给模板编辑器的 Text 赋值会覆盖绑定。 |
| 生命周期 20 项 | 四个控件卸载后自建内容已清空。排空渲染并强制 GC 后，控件、输入框、Popup、Presenter 共 16 个弱引用存活 0 个。Gallery 两页各进出三次，旧页面存活 0/6。 |
| 原生窗口 26 项 | 验证实际程序集哈希，按 NSWindow 编号原生截图。仅取激活状态一致的样本。同态、偏移 1 DIP、恢复的不同像素数分别为 0、12,122、0。默认动效下复核 Ant Design 浅色标准和紧凑、PrimeNG Lara 深色紧凑、Shadcn Vega 深色标准。时间范围结束端指示条颜色命中 1,456/1,472、1,520/1,536、1,528/1,544 和 1,456/1,472。窗口失活订阅随弹层开关建立和释放。 |

## 弹层与输入框

- 原生窗口的 2 倍缩放画面按窗口号连续取样，先保留原脚本的移出焦点、移回结束框、打开弹层，再单独去掉移出焦点。Lara 深色下前者的边框从 `#FAFAFA` 回到 `#52525B`，光晕消失，约 230 毫秒后恢复。后者没有发生颜色回退。核对本地 Avalonia 12.2.1（`f82550b9`）的 `Animatable.OnPropertyChangedCore`，焦点在失焦首帧前返回时，反向过渡使用上一次尚未到达的目标作为起点。输入框现在对照实际显示值和样式目标，仅在边框、背景、阴影三者均已到达目标时结束多余的往返。正常首次聚焦仍有渐变。弹层本身也向输入框提供激活状态，指针进入面板不使外框失活。
- 四种选择器快速返回焦点时的描边回归在改前全部失败。改后原生三次重开均未出现回退。单独检查下划线外观时，原始整组逐点完全相等断言有 3 项差异。边框和内侧像素都不变，差异只在下边框外 1 DIP 的弹层阴影，通道值由 255 到 254。仅将弹层间距改为 40 DIP 做隔离时差异消失，产品未使用该值。动态切换填充外观时有一组 Headless 初始帧仍在过渡，未用它作为静态基线，原生窗口确认背景最终为 `#0A000000`。
- 结束端关闭时，旧的区间时间样式随活动端清空而改对齐方向，Ant Design 和 PrimeNG Lara 分别横移 2、25 DIP。现按实际锚点保持方向，Enter 从结束框重开也留在该端。三种设计语言的四个控件在固定窗口下未见退出横移，显式定位仍生效。原生四轮记录共 263 个可见帧，每轮只有一个宿主坐标。首帧布局时的原点坐标对应 `PopupSurface.Opacity=0`，不计为可见位移。
- 同一 Lara 深色紧凑窗口依次试过 4、6、7、9 DIP 间距。最终边框间距 7 DIP，扣除 3 DIP 光晕后净空 4 DIP。截图中输入框下沿为 558 px，弹层上沿从 566 移到 572 px。按内置主题稳定光晕外扩量加 `UniformlyMarginXXS` 计算，保留箭头圆角补偿。48 组间距实测 242 项从 126 项不达目标变为全部通过，覆盖局部覆盖和清除回退。PrimeNG Aura、Lara、Nora 的边框间距分别为 4、7、5 DIP，净空同为 4 DIP。带箭头时光晕至箭头布局边界约 4–6 DIP。时间列维持居中选项与原八行视口，首尾部分行提示可继续滚动。

## 性能专项

旧日期工具按过期的类型名判断范围 Presenter，且只调用创建方法，脱离编辑会话测量时在原版和新版均出现 `Open the editor first`。
改为使用实际范围类型，并通过选择器打开会话后单独测量 Presenter。状态检查改读当前窗口订阅并验证实际的内容槽。
修正检查后，原版关闭时仍订阅窗口失活，新版关闭时不订阅。新版的 `--verify-datepicker-states`、`--verify-timepicker-states` 均通过。

日期与时间合用的 Presenter 在独立挂载时也需要 Token owner。检查中发现仅在宿主挂载后转发会让独立时间列从 42 个单元退至 0 个。修正后独立挂载恢复 42 个，正常弹层在预先打开和挂载后打开时均为 39 个，6 项通过。

### 实测数据

`AtomUI.Performance --suite datepicker --count 20` 对照原版与最终版。11 个场景的单实例视觉节点数逐项相同。
下表中分配单位为 KiB，减少比例按（原版 − 新版）÷ 原版计算。耗时随同机并发负载变化，不宣称整体提速。

| 场景 | 原版 | 新版 | 结论 |
| --- | ---: | ---: | --- |
| 关闭的默认日期框 | 829.08 | 831.99 | 增加 0.35% |
| 关闭的默认日期范围框 | 1280.74 | 1288.90 | 增加 0.64% |
| 带时间的日期面板 | 14514.22 | 14511.81 | 减少 0.02% |
| 带时间的日期范围面板 | 14338.06 | 14339.33 | 增加 0.01% |

过程中另做 3 轮同宿主对照，按轮次调换先后顺序。以下为各轮的分配均值中位数，记录结构调整阶段的数据。
时间范围和输入框视觉修正后另按上表复测日期专项。

| 操作 | 原版 KiB | 重构阶段 KiB |
| --- | ---: | ---: |
| 同时创建四个控件 | 4181.65 | 4202.85 |
| 首次打开 | 10246.35 | 10241.08 |
| 关闭 | 1994.28 | 1999.23 |
| 再开 | 3362.81 | 3360.97 |
| 切换范围端点 | 216.21 | 208.61 |
| 四个控件切换主题 | 7743.85 | 7738.61 |
| 四个控件重套模板 | 12559.09 | 12255.96 |

Gallery 两页分别做 10 个独立冷进程、4 次预热、20 次重复导航。日期页冷启动中位数 2123 → 2535 ms，
时间页 1294 → 2653 ms。同机负载变化较大，追加 3 轮交替对照，每轮 2 次预热、8 次重复导航。
各轮重复导航中位数的中位数为日期页 404 → 413 ms、时间页 285 → 366 ms。单轮方向不一致，
耗时数据不足以排除性能回退。两页视觉节点数各为 1809、1015，前后不变。

## 验证边界

- 结构审计覆盖 `Primitives/InfoPickerInput`、`Primitives/InputControlFrame.cs`、四个具体控件、`AbstractTimeViewToken.cs` 和 `RangeTimePickerToken.cs`，共 16 个 C# 文件、9 个控件，原审计的 56 项问题已清零。复核属性注册、初始化顺序和事件配对。变更范围的源码注释检查通过。
- 生成的 Token 资源通过强类型 AXAML 消费。变更没有新增动态发现或反射绑定。未执行 NativeAOT 发布或全仓回归。
- 收尾前清理了临时工程、测试、截图、逐帧采样、对照二进制和进程。没有新增常驻控件测试。保留现有日期性能工具的修正。对同一构建运行 AddOn、Input、Select、日期、时间的状态专项均通过。主题 Token 变更后重建性能宿主，以匹配更新的启动映像。
- 清理后按下方显式路径运行聚焦验证。首次指定 Release 时，临时解决方案中未直接列入的项目引用按 Debug 构建，仅声明 net10.0，导致 net8.0 引用失败。为当次进程保留父项目配置后通过，未改仓库配置。Debug 用时 91.382 秒，Release 用时 138.721 秒。两次各通过同一组 638 项测试，Core 6、设计语言对照 3、PrimeNG 32、Shadcn 126、生成器 471。
- 两次均返回 `pending`（退出码 2），仅剩通用 `performance`。修改日期专项工具会触发[该项策略](../../../scripts/verification/test-policy.json)，策略未注册自动核验命令。[验证器](../../../scripts/verification/affected/runner.py)不接受未登记的命令。前文记录了实际对照结果，未更改策略或伪造通过回执。`test.py audit` 和 `git diff --check` 通过。

```bash
paths=(
  --path src/AtomUI.Desktop.Controls/Primitives/InfoPickerInput
  --path src/AtomUI.Desktop.Controls/Primitives/InputControlFrame.cs
  --path src/AtomUI.Desktop.Controls/DatePicker/DatePicker.cs
  --path src/AtomUI.Desktop.Controls/DatePicker/RangeDatePicker.cs
  --path src/AtomUI.Desktop.Controls/DatePicker/Themes/DatePickerTheme.axaml
  --path src/AtomUI.Desktop.Controls/DatePicker/Themes/RangeDatePickerTheme.axaml
  --path src/AtomUI.Desktop.Controls/TimePicker/TimePicker.cs
  --path src/AtomUI.Desktop.Controls/TimePicker/RangeTimePicker.cs
  --path src/AtomUI.Desktop.Controls/TimePicker/AbstractTimeViewToken.cs
  --path src/AtomUI.Desktop.Controls/TimePicker/RangeTimePickerToken.cs
  --path src/AtomUI.Desktop.Controls/TimePicker/Themes/TimePickerTheme.axaml
  --path src/AtomUI.Desktop.Controls/TimePicker/Themes/RangeTimePickerTheme.axaml
  --path tools/performances/AtomUI.Performance/Suites/DatePicker
)
for language in AntDesign PrimeNG Shadcn
do
  dir="src/DesignLanguages/$language/AtomUI.Desktop.Controls.Themes.$language/TimePicker"
  paths+=(--path "$dir/TimeViewTokenCalculator.cs" --path "$dir/RangeTimePickerTokenRule.cs")
done
python3 scripts/verification/test.py run --scope iterate "${paths[@]}"
Configuration=Release ShouldUnsetParentConfigurationAndPlatform=false \
  python3 scripts/verification/test.py run --scope iterate --configuration Release "${paths[@]}"
```

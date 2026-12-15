# Calendar 桌面控件优化验收

2026-12-15，基线为 `release/6.0` 的 `c5f9ed08a`，候选为 `optimize/Calendar` 工作区。macOS arm64，.NET 10 Release。
用户批准在该分支和对应工作区开发，改动交付审查后另行决定提交。

## 原场景与结果

| 检查 | 修改前 | 修改后 |
| --- | --- | --- |
| 自定义表头在农历上限重选越界日期 | 选中 2100-12-31 时请求 2110-01-01，三个事件都报告 2110 年 | 只触发 Selected，值为 2100-12-31 |
| 由上限请求 1800-01-01 | 三个事件报告 1800 年 | 依次触发 PanelChanged、ValueChanged、Selected，均为 1900-01-01 |
| 普通日期赋值 2024-02-09 04:00 | 先通知零点，再通知 04:00 | 只通知一次零点。双向绑定可继续双向写入 |
| 外部持有 RangeBars 集合 | 从未挂载和脱离窗口两种情况下均留住原控件 | 两个弱引用均已释放 |
| 跨周范围条高度分别为 23、10 DIP | 首段纵坐标 161、173，重叠 11 DIP | 首段纵坐标 161、186，间距 2 DIP，跨周的第二段间距相同 |
| 清空和替换集合 | 隐藏面板中仍有旧条段 | 两种操作后旧节点均清空，重挂时可重建 |

这些情况合计 8 个修复前失败的断言，在同一临时驱动中复验通过。另检查了同值选择、程序赋值静默、1 月 31 日切换到闰年 2 月、键盘跳过禁用日期、周号跨月、下拉展开时调整范围再关闭、模板优先级和重套模板。简体中文、繁体中文与英语切换不触发选择事件。农历节假日数据在同月选择时复用，显式刷新只多查询一次。

动态资源换色、范围条点击穿透、重复引用条目的移除与重新挂载通过。覆盖 Calendar 的 MiniContentHeight 后日期面板由 256 变为 293 DIP，清除覆盖后恢复。限制在 74 DIP 的内层滚动区域滚到末尾后，关闭滚动链时外层位移为 0，开启后为 50 DIP。Gallery 连续进入和离开 Calendar 3 次，强制回收后旧页面存活 0 个。

## 设计语言与视觉验收

使用 Gallery 的变体表及主题请求，逐项核对主题提交结果、日期格数量和尺寸、选中、禁用、月份选择器可见性、范围条、农历次级内容及无障碍名称。每种风格覆盖 Light、Dark 与 Normal、Compact 的四种组合。每组检查 Calendar 和 LunarCalendar 的 Month、Year 及全屏、迷你布局。

| 设计语言 | 风格 | 主题组合通过 | 基础状态通过 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4/4 | 32/32 |
| PrimeNG | Aura、Lara、Nora | 12/12 | 96/96 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32/32 | 256/256 |

另用 AXAML 声明根样式和五个生成的语义部件样式，检查两个控件的月、年视图命中数量。两者均命中 root、header、body、content，item 和 itemContent 各命中 42 或 12 个。

在 2× macOS 原生 AtomUI 窗口中，按 Gallery 的 2024 年 2 月节假日数据，选择 8 日，悬停 7 日，再连续选择 7、6 日。Ant Design 浅色、PrimeNG Nora 深色、Shadcn Luma 浅色和 Rhea 深色紧凑密度各检查全屏与迷你布局。8 个场景均只选中 6 日，日期格位置稳定，旧选中格的底色采样恢复到普通底色，新选中格与原选中底色相同。首次采样早于画面稳定，已丢弃该轮。等待窗口渲染帧后，原生截图复拍与复位均为 0 像素差异，平移 1 DIP 检出 3,498 个变化像素。检查覆盖操作前后稳定画面，未逐帧统计过渡动画。

Gallery 默认延迟加载下，Shadcn Luma 浅色页面显示 2026 年 1 月跨日事件和 2024 年 2 月农历。强制整页一次加载的审计模式显示当前月和 1900 年，基线与候选整页 PNG 的 SHA-256 相同。该模式未用于判定示例数据正确性。原有导航计时工具仍检查旧日期格类型，未采用其耗时。

## 性能对照

同一临时驱动，Headless AtomUI 窗口 1000 × 820，2024 年 2 月 8 日起，分别交替换日、换月、改范围条颜色，另测显式刷新节假日数据。每项预热 12 次，测 60 次，计至同步布局返回。按基线与候选 AB、BA、AB 启动 6 个独立进程。下表取各侧三轮的每操作当前线程分配中位数，单位为字节。

| 操作 | 基线 | 候选 | 降幅 |
| --- | ---: | ---: | ---: |
| Calendar 同月换日 | 20,025 | 14,753 | 26.3% |
| Calendar 换月 | 3,957,494 | 3,952,246 | 0.1% |
| Calendar 范围条换色 | 60,419 | 46,188 | 23.6% |
| LunarCalendar 同月换日 | 418,677 | 355,417 | 15.1% |
| LunarCalendar 换月 | 8,526,156 | 8,421,795 | 1.2% |
| LunarCalendar 刷新节假日 | 163,212 | 52,376 | 67.9% |
| LunarCalendar 范围条换色 | 60,380 | 46,227 | 23.4% |

机器同时承担多个构建任务，耗时与尾延迟波动明显。普通日历换日的前三轮中位数由 0.253 ms 升至 0.310 ms。
用同一基线提交的主工作区 Release 产物做单项复核，另外两轮各 60 次，基线与候选分别为 0.339/0.228 ms、0.345/0.323 ms。
延长至每批 300 次后，基线各批中位数为 0.188–0.280 ms，候选为 0.171–0.220 ms。各轮耗时方向不一致，不宣称稳定提速。
分配量在补测中保持每次少 5,272 字节。

## 验证范围

仅修改桌面 Calendar 家族与控件文档。产品项目 Release/net10.0 构建 0 警告、0 错误。
结构检查 `python3 .agents/skills/atomui-control-optimization/scripts/check-member-layout.py --path src/AtomUI.Desktop.Controls/Calendar` 覆盖 44 个文件、7 个控件，120 项问题降至 0。
未引入框架私有成员访问、动态注册、反射绑定或平台改动。临时用例、驱动与截图验收后清理，没有新增常驻控件测试。

`python3 scripts/verification/test.py plan --scope iterate --path src/AtomUI.Desktop.Controls/Calendar` 选中主题资源检查，无额外发布义务。
清理后的 `python3 scripts/verification/test.py run --scope iterate --configuration Release --path src/AtomUI.Desktop.Controls/Calendar` 构建了 .NET 10 控件库。临时解决方案只为引用项目选择了 .NET 10，.NET 8 控件项目因此无法引用这些依赖。该步骤失败后停止剩余的 .NET 11 编译，未修改项目目标框架。

按仓库允许的精确筛选方式，在同一工作区使用已构建的依赖验证最终源码。以下命令通过，382 项通过、0 失败、0 跳过。覆盖主题资源检查和框架反射边界。未运行全仓回归或 NativeAOT 发布。未将 .NET 8 和 .NET 11 计为通过。

```sh
dotnet build tests/AtomUI.Generator.Tests/AtomUI.Generator.Tests.csproj -c Release -f net10.0 --no-restore --no-dependencies -m:1 -p:UseSharedCompilation=false
dotnet test tests/AtomUI.Generator.Tests/AtomUI.Generator.Tests.csproj --framework net10.0 --configuration Release --no-build --no-restore --filter 'FullyQualifiedName~MigratedFamilyAnalyzerGateTests|FullyQualifiedName~ReflectionBoundaryTests'
git diff --check
```

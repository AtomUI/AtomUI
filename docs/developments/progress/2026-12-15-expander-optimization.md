# Expander 桌面控件重构与验收

2026-12-15 上海时间。方案汇报后，用户回复「我同意」，授权从本地 `release/6.0` 的 `883785c8b`
创建 `optimize/Expander` 和 `/Users/chinboy/.codex/worktrees/optimize-Expander/AtomUI`，16:24 创建。
范围包含桌面面板、模板、Gallery、四种界面语言、控件文档和原有专项。
[迁移说明](../../controls/desktop/data-display/expander/changelog.md)记录外观、图标、正文与布局契约的变化。
保留三套取值规则、13 个组件 Token 和共享 Motion。未改动 Collapse 和 DataGrid。

## 原始失败与复验

在 macOS arm64 上用 SDK 10.0.403、Release、net10.0 运行临时参数化驱动。参考本地
`/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1 标签核对基类事件、自动化和模板退役逻辑。
`Driver.dll test life` 在原版的 28 项检查里有 9 项失败，其中包含新图标语义的预期差异。
改后同组 28 项通过。清空后旧按钮状态和装回后状态的两条断言属于同一故障序列。

| 输入或操作 | 原版 | 重构后 |
| --- | --- | --- |
| 初始空图标、绑定替换后再清空 | 控件将默认箭头写回属性 | 属性为 null，按钮显示默认箭头，后续绑定继续生效 |
| 字符串加自定义模板 | 模板接收 TextBlock | 模板接收原始字符串，无模板时自动换行 |
| 正文水平、垂直对齐 | 呈现器未接收显式对齐 | 两轴同步，边框画刷、圆角和不等厚分隔线也按输入生效 |
| 标题触摸与自动化 | 轻触无响应，面板名称为空 | 轻击切换，拖动不切换。字符串标题提供默认名称 |
| 清空模板后触发旧按钮 | 旧按钮仍切换面板 | 仅当前名称作用域的按钮可触发 |
| 重套后保留面板并回收旧部件 | 旧标题容器、图标按钮、外框、正文、视口存活 5/5 | 存活 0/5 |

单独清空模板并保留宿主时，基类持有最后登记的标题和正文呈现器。断开旧布局后上表五个节点仅正文呈现器仍在，
再次注册后可释放。临时脱离和重挂复用现有部件。事件按当前来源判断，未添加逐实例按钮委托。

一次附加按钮轻触命中标题。保留相同位置和尺寸，测得无主题的 Avalonia 按钮自身呈现器没有背景，
单独放进窗口点击中心同样收到 0 次。单独补充可命中表面后收到 1 次，AtomUI 按钮也收到 1 次，面板均未切换。
未改写用户控件的绘制或输入。另测 Gallery 复选框鼠标、触摸、键盘，双向绑定回写、Tab 停靠和重挂等 13 项通过。

## 设计语言与渲染

每个条目分别运行浅色、深色及两者的紧凑模式。复用 Gallery 的 48 组定义，另加 Daybreak Blue 四组。

| 语言及条目 | JIT | NativeAOT | 原生窗口 |
| --- | ---: | ---: | ---: |
| AntDesign 默认、Daybreak Blue | 8/8 | 8/8 | 8/8 |
| PrimeNG Aura、Lara、Nora | 12/12 | 12/12 | 12/12 |
| Shadcn Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32/32 | 32/32 | 32/32 |

`test life more matrix sem` 在 JIT 和 osx-arm64 NativeAOT 各通过 4,913 项断言。
同一宿主切换主题并检查提交结果、样式、密度、三种外观、四种尺寸和实际生效的主题资源。
另核对三种语言的品牌色和 Shadcn 中性色输入。AXAML 使用四个专用语义样式并断言着色、图标尺寸和正文间距。
固定 300 DIP 高度测试四方向、LTR 和 RTL，检查标题起点、中点、末端的鼠标触发及自定义内边距恢复。

发布复用工作区 Release 产物，`dotnet publish Driver.csproj -c Release -r osx-arm64 -p:PublishAot=true -p:BuildProjectReferences=false`
使用本机 Command Line Tools SDK。工作区、JIT 及发布输入的桌面控件程序集 SHA-256 前缀同为 `182c6836f35868e6`。
临时驱动的原生截图分支有生命周期类型转换提示和单文件下 Assembly.Location 诊断。
NativeAOT 运行状态与资源检查，截图由 JIT 原生窗口单独完成。

原生 AtomUI 窗口为 620 × 610 DIP，2×。按 NSWindow 编号采集，同状态、移动 1 DIP、复位的差异依次为
0、35,161、0 个像素。2,352 项检查通过，复看 Lara 深色紧凑、Vega 浅色紧凑及向左展开画面。
上下展开的视口中间高度分别为 22.5 和 9 DIP，最终为 101 DIP，正文文字宽度均保持 416 DIP。
左右展开时视口宽度由采样时的 99 和 82 DIP 到 409 DIP，文字宽度保持 376 DIP。四方向反转、收起均到达目标状态。

Gallery 使用侧栏进入 Expander，Headless Skia 快照为 1300 × 2556，11 个示例保留原有布局。
自定义间距卡片的英文标题缩短后完整显示。四份 XLIFF 各有 57 个键，源文一致。离开页面 3 次，旧页面存活 0/3。
未手动操作源码抽屉。临时工程、快照、专用二进制、辅助代码均已删除，没有新增常驻控件单测。

## 性能和专项

原始 `--verify-expander-states` 有 23 条失败，包含要求移除静态部件、以 Border 查找 PixelAlignedBorder、
读取已删除字段、将视口同名呈现器当成正文以及仅关闭窗口而未解除内容等问题。
专项改为验证实际布局、正文所属模板、图标和附加内容的替换、隐藏与复用。工具修订独立于产品修复。

`performance-expander` 使用同一场景源码，每批 60 个根，按 AB、BA、AB 交替测量。
仅历史宿主以旧外观开关表达同一场景。第一组 Release 配对的 UI 线程分配中位数如下。
完整测量在工作区的专项回执中，时间受机器负载影响，未据此认定提速。

| 场景 | 分配 B/根，原版 → 重构后 | 降幅 | 视觉节点/根 |
| --- | ---: | ---: | ---: |
| 普通收起 | 242,366 → 233,262 | 3.8% | 14 → 14 |
| 隐藏箭头 | 183,647 → 174,414 | 5.0% | 11 → 11 |
| 附加内容 | 276,240 → 266,987 | 3.3% | 15 → 15 |
| 普通展开 | 356,723 → 344,761 | 3.4% | 18 → 17 |
| 向左收起 | 243,410 → 234,309 | 3.7% | 14 → 14 |
| 模拟 Gallery 组合 | 4,668,094 → 4,516,048 | 3.3% | 260 → 259 |

另在同一临时驱动中关闭动效以隔离状态与同步布局，每个进程预热 120 次，测量 400 次，独立进程交替五轮。
两侧每次平均分配的中位数约为 6.7 KB。耗时中位数由 105.7 变为 102.5 微秒，
各轮 P95 中位数由 213.8 变为 140.3 微秒，尾部波动明显。该组数据不代表 GPU 上屏延迟。

成员布局审查覆盖 Expander 目录 4 个 C# 文件、1 个控件，未发现问题。属性注册先于类处理器，
派生间距和分隔线由属性变化驱动，无新静态资源初始化依赖。源码注释检查零违规。

## 清理后的模块验证入口

首次 Release 定向验证中，验证工具的 205 项自测通过，随后临时解决方案丢失引用项目的 Release 配置。
桌面项目的 net8.0 目标收到六个仅提供 net10.0 的依赖。按仓库已有的多目标解决方案验证方式，
在同一进程环境中保留父配置，重新生成专项回执并验证各模块。未修改项目构建属性。
最终状态和逐项统计分别由工作区的 `.artifacts/verification/specialist.json` 与 `.artifacts/verification/latest.json` 记录。

```sh
export ShouldUnsetParentConfigurationAndPlatform=false
python3 scripts/verification/test.py check --id performance-expander --configuration Release -- python3 scripts/verification/performance/verify_expander.py
python3 scripts/verification/test.py run --scope iterate --configuration Release \
  --path src/AtomUI.Desktop.Controls/Expander \
  --path controlgallery/AtomUIGallery/ShowCases/DataDisplay/Expander \
  --path tools/performances/AtomUI.Performance/Suites/Expander \
  --path scripts/verification/test-policy.json \
  --path scripts/verification/performance/verify_expander.py \
  --path scripts/verification/tests/test_policy_contracts.py \
  --include-test tests/AtomUI.Generator.Tests/BuildInfrastructure/ReflectionBoundaryTests.cs
```

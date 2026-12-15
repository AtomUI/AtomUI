# 按场景测量与验收

## 选对工具

从仓库根目录执行。先找与目标、输入及配置相符的已有结果。单控件、真实页面、原生交互分别取证，
只跑能回答当前问题的项目。工具详细参数见 [性能工具说明](../../../../tools/performances/README.md)。

| 问题 | 优先入口 | 读数及限制 |
| --- | --- | --- |
| 单实例创建或批量挂载 | `AtomUI.Performance --suite`，默认态普查用 `AtomUI.ControlBaseline --filter` | 每实例耗时、当前线程分配及每根视觉节点。标明是否扣除空窗口成本 |
| 筛选、选择、输入、开关弹层 | 对应交互探针，如 `--measure-select-interactions`，或复用原场景临时驱动 | 每次操作延迟与分配。说明终点是同步返回、布局稳定还是画面更新 |
| 页面首次或重复导航 | `AtomUI.GalleryPerformance --showcase` | 真实路由和 XAML，默认 Headless。记录就绪条件、可见内容、均值、中位数和 P95 |
| 跨页面筛查 | `--audit --audit-showcases` 限定范围 | 同进程首次访问受顺序影响。`--audit-full` 改变物化范围，不与普通导航混比 |
| 时间轴、动画、滚动帧 | [原生动效采样](../../../../tools/performances/README.md#原生-gallery-动效采样) 或匹配的原生驱动 | 帧间隔分布、超预算帧、CPU、每帧分配。固定时钟另测同一工作量 |
| 应用启动 | [启动采样脚本](../../../../tools/performances/AtomUI.StartupPerformance/README.md#采样脚本) | 独立进程交错运行，启动、首帧、可交互分开 |
| 生命周期、外观 | [定向释放与视觉验证](lifecycle-review.md) | 存活对象、重复订阅、关键状态与实际交互，不用其运行时间判断速度 |

**先核对入口，再核对输出。** 控件工具按 [选项解析](../../../../tools/performances/AtomUI.Performance/Core/PerfOptions.cs)
和 [场景分派](../../../../tools/performances/AtomUI.Performance/Program.cs) 查实际键。
未知参数可能被忽略，未知套件可能回落到 AddOn。检查命令确实执行了目标场景、数量、状态断言和失败统计。
例如 Icon 有 `--verify-icon-hidden-slots` 和 `--verify-icon-provider-cache`，不能拼出 `--verify-icon-states`。
只打印 disabled、未命中或零场景都属于未验证。状态检查和采样分开运行。

[常规批量计时](../../../../tools/performances/AtomUI.Performance/Core/PerfRunner.cs) 使用 Stopwatch 和当前线程分配计数。
`--count` 指一批的实例数，不能按独立进程样本计数。列表、交互和组合场景先核对每根所含控件与操作数。
Gallery 键和就绪判据查 [ShowCases](../../../../tools/performances/AtomUI.GalleryPerformance/Program.cs)，
示例源在 `controlgallery/AtomUIGallery/ShowCases/` 下，桌面项目负责启动。
核对默认延迟挂载、实际物化内容和触发方式。说明是否包含真实输入、原生窗口或 GPU 上屏。

下列命令分别展示一次控件采样、状态检查和一次页面测量。根据问题单独选择，示例使用 Button。
先确认选定配置产物匹配，如需构建只构建对应项目。正式对照须保留独立的基线和候选产物，不能让后一次构建覆盖基线。

```sh
dotnet build tools/performances/AtomUI.Performance/AtomUI.Performance.csproj -c Release -f net10.0
dotnet .artifacts/bin/Release/net10.0/AtomUI.Performance.dll --suite button --count 60
dotnet .artifacts/bin/Release/net10.0/AtomUI.Performance.dll --verify-button-states
```

```sh
dotnet build tools/performances/AtomUI.GalleryPerformance/AtomUI.GalleryPerformance.csproj -c Release -f net10.0
dotnet .artifacts/bin/Release/net10.0/AtomUI.GalleryPerformance.dll \
  --showcase button --label baseline --cold-iterations 10 --warmup 5 --iterations 30 --timeout-ms 30000
```

## 配对与波动判定

1. **先锁定口径。** A 为基线、B 为候选。记录两侧构建身份、运行时、配置、主题、窗口、数据、操作历史、
   样本单位、计时边界、预热、迭代次数和主统计量。两侧使用同一测量代码。确认处理相同数据并达到相同可见状态。
   结构本身是优化目标时说明预期差异。工具要求节点数相同时仍须遵守其可比性规则。
2. **先确认场景有效。** 单次冒烟只能说明场景可执行。避免并发构建、调试器和其他采样干扰。
   发生失焦、未就绪、漏帧采集、读取错误产物等情况时记录原因，保留失败事实。不得挑掉慢样本或换统计量。
3. **默认三轮配对。** 每轮两侧各一次独立运行，顺序 AB、BA、AB。对每个场景、每项指标分别比较。
   每轮得到一个同口径的值，如每操作耗时中位数、每实例字节数或预先指定的 P95。
   以 A 各轮值的中位数和 B 各轮值的中位数计算降幅，同时记录每对的差值。方向只按配对比较，持平不计改善。
4. **检查稳定性。** 三对全改善且中位数差超过同口径波动，才按 [收益分档](../SKILL.md#3-预先确定指标和保留条件) 判断。
   方向混杂、部分持平或疑似受噪声影响时，若会改变决策，保留前三对再补 BA、AB。
   五对至少四对改善且差异超出波动才认定稳定。全部持平无需加测。仍无定论就标为“收益未证实”，停止追加同类样本。
   对确定的结构计数，直接按同状态前后计数与契约验收，无需重复计时。
5. **明确波动来源。** 优先用相同环境、相同统计量的同构建 A/A 差值估计可分辨范围。
   缺少 A/A 时可用两侧各轮值的中位数绝对偏差 `median(|x − median(x)|)` 中较大者作粗筛，说明局限。
   样本太少、计时分辨率不足或负载漂移明显时仅报告观察值。方向一致不代表统计显著。
6. **单独看退化。** 按相同方法检查变慢、分配上升和长尾。收益分档不提供退化容忍额度。
   复验能重现的关键指标退化要修复、拆开或撤回。未解释的关键风险单列，不宣称无回归。

冷首次导航和启动的对照每侧至少 10 个独立进程。可交替运行时按相邻 A/B 配对，已有更多配对时使用全部，
至少 80% 同向并超过波动才认定稳定。工具一次批量跑完一侧时不得事后伪造配对，应检查批次顺序与独立复测。
不用为三轮常规对照机械重复三批冷启动。重复导航默认每侧每轮预热 5 次、测 30 次，分别报告冷、热分布和样本数。
注明 P95 的统计对象与算法。Gallery 常规报告使用线性插值，专项可能从原始样本按最近秩重算。
十个样本的最近秩 P95 就是最大值。不要跨算法比较，也不要用一个批次总耗时推算 P95。

## 专项回执

仓库的 [受影响验证](../../../../docs/engineering/workflows/affected-verification.md#通用性能对照)
和 [当前策略](../../../../scripts/verification/test-policy.json) 决定哪些路径需要专项、配置和固定基线。
**回执是否有效、性能是否改善分开判定。** 通过可比性核验仍可能存在分配上升。要求分配不增加的专项继续按原规则执行。

- 修改性能宿主、套件或验证脚本前，可用 `python3 scripts/verification/test.py plan --scope iterate --path …`
  预览影响。实际改动后看 `plan` 和最终模块验证列出的全部义务，混合改动逐项核对。
- 复用匹配输入和配置的有效回执。否则按对应专项登记的命令执行 `check`，再对同一配置和全部改动模块执行
  `run --scope iterate`。某些专项只登记默认配置，不能自行切换成 Release 或替换验证器。
- 注册核验的轮次、判据和输出由工具控制。补充调查可以复用有效原始轮次，但独立采样不能改写或代替回执。
  未登记路径、输入变化或 `pending` 如实列出，继续其他可验项目。不要为让某次优化通过而扩大覆盖清单。

以下只是命中 DatePicker 套件时的默认配置示例，有产品改动时追加其模块路径。

```sh
python3 scripts/verification/test.py check --id performance -- python3 scripts/verification/performance/verify_performance.py
python3 scripts/verification/test.py run --scope iterate --path tools/performances/AtomUI.Performance/Suites/DatePicker
```

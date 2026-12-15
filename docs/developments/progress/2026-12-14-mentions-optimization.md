# Mentions 重构与验收

2026-12-14，macOS arm64，.NET 10，Release。用户在方案汇报后对本次分支、工作树和破坏性改造明确回复“我同意”。基于本地 `release/6.0` 的 `98803871a` 创建 `optimize/Mentions`，位置为 `/Users/chinboy/.codex/worktrees/optimize-Mentions/AtomUI`。开发时主工作区保留在 `optimize/OptionButtonGroup`。

2026-12-15，用户授权提交全部 Mentions 改动、线性合入 `release/6.0` 并删除对应分支和工作树。提交前将开发分支快进至 `fa517fbff`，主线新增的 5 个提交与本次改动没有同路径文件。未授权推送。

## 范围

- 修改 Mentions、内部文本区、候选事件与默认主题，更新示例、四份翻译和[控件文档](../../controls/desktop/data-entry/mentions/overview.md)。API 迁移见[控件变更记录](../../controls/desktop/data-entry/mentions/changelog.md)。
- 复用 TextArea、CandidateList 和现有异步查询协调器。未修改其他输入控件、共享列表或设计语言实现。没有新增 partial 或独立的请求框架。输入区间使用不可变值，手动填充使用事件参数标识请求。
- 本地参考源码为 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签。查阅文本编辑和窗口激活顺序，未切换该仓库。
- 原版专项依赖不存在的私有字段与 `EnsurePopupContent`，原命令复现 6 条失败。改为验证首次枚举、真实打开、加载指示、事件与卸载。性能宿主增加可选的窗口工厂，Mentions 弹层场景使用 AtomUI 窗口，其他场景沿用原默认宿主。

## 输入、查询与回收

最初的测试通过公开属性、文本输入与键盘路由驱动真实控件。原版出现 19 项断言失败，随后在禁用状态下请求展开抛出 `ArgumentNullException`，打开时订阅的即时回调已经关闭弹层并清空订阅容器。修正后同一批 41 项通过。手动完成、重挂载、样式与弱引用等扩展后共 63 项通过，另有指针和布局 10 项、表单等集成 22 项通过。

| 操作 | 原版 | 重构后 |
| --- | --- | --- |
| 输入 @、a、b | 加载器只收到一次 null | 依次按空串、a、ab 查询，较早请求取消，只接受最新结果 |
| 载入中更换加载器、关闭回调、超时后仍成功返回 | 加载状态未退出或旧结果覆盖本地源，超时报成功 | 旧请求失效，超时返回 Timeout，本地绑定保留 |
| 输入 @@Al、Hi ::Al、行首或行内的自定义分隔符 | 只识别单字符，分隔符重复或多插空格 | 同一末端取最长前缀，保留前后文与已有分隔符，撤销和重做正确 |
| 自定义空态和运行期替换过滤取值器 | 空态配置未投射，当前列表未更新 | 指示内容与开关生效，实例内边距 7 DIP 生效，清除覆盖后回落，筛选立即刷新 |
| 已打开时追加候选、钉住和切只读 | 活动候选跳回首项，穿透目标未变，只读仍展开 | 保留有效活动项，钉住时清空穿透目标，只读强制关闭 |

100 行、4 行限高，候选行 116 × 32 DIP，视口 116 × 128 DIP，内容高度 3200 DIP。记录祖先边界、裁剪、层级和实际命中，行内 2%、50%、94% 均命中并高亮。滚轮、鼠标点击、触摸轻点、清除和两种弹层宿主通过。自动高度按自然测量值从 32 增至 76 DIP，窗口拉伸分配的 520 DIP 保持不变。中文使用文本输入事件，未驱动系统输入法的预编辑窗口。

卸载后控件、列表、弹层、数据和候选行的 5 个弱引用均释放。真实 Gallery 两次进入 Mentions，每次找到 15 个已挂载实例并打开一个弹层，返回概览后两页及两控件共 4 个弱引用全部释放。

## 内置设计语言

每种风格覆盖 Light、Dark 与 Default、Compact 四个组合。每组检查实际生效的语言、风格、明暗和密度，结合 Outlined、Filled、Borderless、Underlined 四种外观轮换四种尺寸，核对焦点、候选行、禁用、视口、渲染像素、导航和提交。另行验证 8 个生成的专用 Style 与根节点样式。

| 设计语言 | 风格 | 主题组合 | 外观组合 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 16 |
| PrimeNG | Aura、Lara、Nora | 12 | 48 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 128 |

Skia Headless 合计 192 个外观组合，含切回默认主题共 1,202 项断言通过。尺寸采用轮换覆盖，没有声称独立的四维全排列。

原生窗口编号 11777，PID 38790，客户区 560 × 560 DIP，2 倍缩放，按窗口编号采集。排除失活帧，校准同状态、1 DIP 位移、复原的像素差分别为 0、10,341、0。复核 Ant Design 默认、PrimeNG Nora 深色紧凑、Shadcn Mira 浅色紧凑和切回 Ant Design。首次分析错误地直接比较了半透明文字的 RGB，Ant Design 两帧报错。对相同原始帧按文字透明度和实测底色合成，单通道容差仍为 8。Ant Design 的 #E0000000 叠加到 #E6F4FF 后为 #1C1E1F。四帧活动项文字命中像素依次为 303、303、197、303，均对应第一个可用项 Alice，回车提交成功。

## 性能

原版与新版使用相同的临时驱动、同机同配置，各 10 个独立进程。桌面控件 DLL 的 SHA-256 前缀分别为 `361222042db3`、`f942c23a472c`，输入驱动和 Gallery 对照两侧分别一致。500 条 Alice 加序号的候选，测首次输入 @、预热后 30 次开关、60 次光标切换筛选（A 和 Al 均命中全部候选）。普通输入在另一个实例上预热后输入 120 个字符。另用真实 Gallery 侧栏导航测冷启动首次进入。每个进程按操作求均值，再统计进程间均值、中位数和 P95。降幅按（原中位数 − 新中位数）÷ 原中位数计算。

| 操作 | 均值 ms | 中位数 ms | P95 ms | 中位耗时降幅 | 每次分配中位数 B | 分配降幅 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 首次展开 | 2246.54 → 1474.89 | 2308.17 → 1355.51 | 3280.01 → 2429.95 | 41.27% | 2794004 → 2714568 | 2.84% |
| 关闭并重开 | 222.71 → 149.60 | 224.26 → 146.93 | 369.99 → 257.63 | 34.48% | 1159366.5 → 962217 | 17.00% |
| 全量命中的筛选 | 108.01 → 6.77 | 108.65 → 6.32 | 164.60 → 11.12 | 94.19% | 796746.5 → 13803.5 | 98.27% |
| 普通输入 | 13.47 → 12.76 | 10.04 → 9.80 | 32.47 → 30.39 | 2.38% | 33929 → 34149.5 | −0.65% |
| Gallery 首次进入 | 10826.06 → 8432.33 | 10781.75 → 7206.90 | 14520.57 → 17891.32 | 33.16% | 103640848 → 100974184 | 2.57% |

机器并发负载较大。筛选数据反映命中集合不变时复用视图的收益，不能外推到所有查询。普通输入分配增加 220.5 B，Gallery P95 上升约 23.2%，没有证据保证页面稳定加速。原版弹层性能入口反射空调用，未将该值用于前后对照。

## 最终验证

- 原版与工作树的状态专项均使用 `dotnet .artifacts/bin/Release/net10.0/AtomUI.Performance.dll --suite mentions --verify-mentions-states`。原版 6 条失败，改后 0 条失败，清理后又确认同一结果。`--suite mentions --count 2` 的 8 个场景全部执行。该命令仅用于确认工具能运行。
- 桌面控件和 Gallery 均通过 Release/net10.0 构建。桌面控件开启 EnableAotAnalyzer、EnableTrimAnalyzer 和 EnableSingleFileAnalyzer 构建通过，0 警告、0 错误。没有执行 NativeAOT 发布、全仓回归或其他平台验证。
- 清理临时验收工程、注入的 Gallery 路由探针、专用二进制、截图及日志。未新增常驻控件用例，保留修订后的性能工具。成员布局检查 `--path src/AtomUI.Desktop.Controls/Mentions` 检查 13 个文件、2 个控件，原 8 处成员分区问题归零。未调整已有公开属性注册的初始化次序。控件注释检查、四份 XLF、33 个本地文档链接和 `git diff --check` 通过。
- 第一次给 iterate 附加 `--configuration Release` 时，生成的临时解决方案将桌面项目的 net8.0 目标与只构建了 net10.0 的引用混用，导致构建失败。恢复仓库默认 Debug/net10.0，模块范围未变。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/Mentions \
  --path controlgallery/AtomUIGallery/ShowCases/DataEntry/Mentions \
  --path tools/performances/AtomUI.Performance/Suites/Mentions \
  --path tools/performances/AtomUI.Performance/Core/PerfModels.cs \
  --path tools/performances/AtomUI.Performance/Core/PerfRunner.cs
```

构建成功。Shadcn 47 项、生成器 379 项、Gallery 42 项，共 468 项通过。最终状态 **pending**（退出码 2）。唯一未完成的自动凭证是 `performance`。当前规则没有登记上述 4 个性能工具文件的可比基线校验器，既有日期选择器校验器不能签发 Mentions 的凭证。没有改变验证策略或将自行采样折算为该凭证。

# PopupConfirm 桌面端重构与验收

2026-12-14 15:39（上海时间），用户审阅方案后回复“我同意”，批准从本地 `release/6.0` 的
`22e12e743` 创建 `optimize/PopupConfirm` 分支和
`/Users/chinboy/.codex/worktrees/optimize-PopupConfirm/AtomUI` 工作树，执行 API 迁移和验收。
验收后，用户授权提交本次改动、线性合入 `release/6.0` 并清理对应的分支与工作树。[迁移说明](../../controls/desktop/feedback/popup-confirm/changelog.md)记录三项改名。
`Title`、`OkText`、`CancelText` 的可空注解反映未赋值的状态。调用方保留 `Content` 作为锚点。

## 依据与复现

验证环境为 macOS arm64、.NET SDK 11.0.100、目标 net10.0、Release。
本地 `/Users/chinboy/Projects/ReferenceProjects/ant-design` 的 `6.7.0` 标签
（`c811baa979`）用于核对 Popconfirm 的标题、正文、操作间距和字重。
本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 对应项目依赖。
核对了 PopupFlyoutBase、StyledElement、ContentPresenter 和 ValueStore 的打开、离树、数据上下文与属性回退路径。

原版工具的状态检查通过，但它直接构造内部容器。临时驱动用真实 `atom:Window`、触发按钮、宿主和弹层复测。
第一组 16 项断言中原版失败 7 项，修复后全部通过。

| 操作 | 原始结果 | 最终结果 |
| --- | --- | --- |
| Ant Design 标准浅色，读取标题到正文、正文到操作区的间距 | 8、16 DIP | 4、8 DIP |
| 清除正文，随后改为空标题及非空正文 | 标题仍加粗，空标题占位 | 仅标题为常规字重，空标题隐藏 |
| 在 Confirmed 中换 Flyout 并打开，再触发旧按钮 | 新弹层被关闭，旧按钮再次提交 | 新弹层保持打开，旧按钮无效 |
| 保留旧 Flyout，关闭、移除 owner、强制回收 | 正文对象仍被 ContentPresenter.DataContext 引用 | owner 和正文均可回收 |
| 默认图标、自定义图标、清空、再次设置 | 通过 | 通过，默认图标改为模板回退 |
| 禁用 owner 后向操作按钮发出 Click | 仍发出业务事件 | 无提交 |
| 回调内先关闭再重开同一实例 | 只比较打开次数时，退出动效被取消后误关 | 检查关闭请求序号，动效开启与关闭均保留重开结果 |

把 owner 绑定在逻辑祖先上时，正文 Content 已清空而 DataContext 仍指向旧对象。改为在容器逻辑离树时先释放 owner，
同一路径下两个引用都已释放。保留父级数据上下文，未清空 Gallery 的 DataContext。
重开测试最初因前一个事件处理器设置 Handled，第二个处理器没有执行。独立验证已处理事件的顺序，
再单独确认重开处理器执行，默认动效路径验证了单靠 Opened 次数无法识别反向重开。

## 覆盖

| 设计语言 | 样式 | Skia Headless | macOS 原生窗口 |
| --- | --- | ---: | ---: |
| Ant Design | Default 与命名主题 DaybreakBlue | 8/8 | 8/8 |
| PrimeNG | Aura、Lara、Nora | 12/12 | 12/12 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32/32 | 32/32 |

- 按 Gallery 的 DesignLanguageVariants 创建 48 组请求，另加 4 组命名主题。每组交叉明暗和标准、紧凑密度。
  Headless 的 1,157 项断言通过，检查主题提交、实际部件、尺寸间距、三种状态色、仅标题与双按钮、确认、重开和取消。
- 原生窗口的 899 项断言通过。使用默认动效，按窗口号采集 2 倍分辨率画面，程序集 SHA-256 与当前工作树 Release 输出一致。
  同状态、移动 1 DIP、恢复的 RGBA 差异依次为 0、27,811、0 像素。按实际部件边界采样，通道容差 8，
  52 组的图标、标题与目标合成色匹配像素分别至少 411、1,101 个。正文与两枚按钮均有可见内容。
  另在 macOS 验证 `ShouldUseOverlayPopup=False` 实际创建独立 PopupRoot 并完成取消。
- 输入和模板专项 69 项断言通过。覆盖 Click、Hover、Focus、键盘确认、Esc、外点、钉住打开、12 个方位与箭头中心、
  数据模板、开着弹层切换主题、简体中文、繁体中文、英文及显式文案回落、重复点击与反向重开。
- Gallery 45 项断言通过。覆盖 5 张卡片中的 17 个触发器、专用语义 Style、钉住预览、Space 示例和 DataGrid 的 Editable Rows。
  取消删除仍为 30 行，确认删除后为 29 行。
- 样式优先级和回收专项 156 项断言通过。50 次打开期间切换主题及重开，事件无重复。三个已离开的 PopupConfirmShowCase 全部可回收。
- `AtomUI.Performance --verify-popupconfirm-states --verify-flyout-states` 通过。共享检查漏传了当前 Flyout 参数，
  补齐后原先的延迟创建断言暴露出更改外点关闭属性会读取惰性 Popup。改为仅更新已存在的实例，首次创建时沿用原配置流程。

## 性能和复杂度

`AtomUI.GalleryPerformance --showcase popupconfirm --cold-iterations 10 --warmup 5 --iterations 30 --timeout-ms 30000`，
1300 × 900，侧栏进入真实 Gallery 页面。首开与重开的单控件测量使用同一参数化驱动，
每轮新建控件，首次打开、关闭、再次打开，关闭动效以隔离同步布局，预热 5 轮后测 30 轮。
下表的降幅为（原值 − 现值）÷ 原值。

| 指标 | 原版 | 重构后 | 中位数降幅 |
| --- | ---: | ---: | ---: |
| 控件首次打开，均值 / 中位 / P95，ms | 10.396 / 8.911 / 18.560 | 7.102 / 5.599 / 17.529 | 37.17% |
| 控件再次打开，均值 / 中位 / P95，ms | 5.544 / 4.969 / 8.076 | 3.984 / 3.680 / 6.915 | 25.94% |
| 首开分配中位数，KiB | 790.98 | 785.13 | 0.74% |
| 重开分配中位数，KiB | 263.33 | 283.78 | −7.77% |
| Gallery 首次导航，均值 / 中位 / P95，ms | 1570.18 / 988.77 / 4398.73 | 549.96 / 542.55 / 598.46 | 45.13% |
| Gallery 重复导航，均值 / 中位 / P95，ms | 172.38 / 140.92 / 351.00 | 142.12 / 114.93 / 255.08 | 18.44% |

重开多分配约 20.45 KiB，关闭时释放旧数据，重开重新建立有效值。Gallery 重复导航平均分配从 57,557.23 增至
57,560.33 KiB，视觉节点均为 434。原版冷导航最慢为 6,798.50 ms，同机负载波动明显。表中耗时是本轮观测，不推断稳定提速。

`AtomUI.Performance --suite popupconfirm --count 60` 的八个场景均可运行。关闭态基本实例从 273.1 降至 272.7 KiB，
重复构造的模拟 Gallery 组合由 16.121 变为 20.339 ms/组，候选复采为 16.225、24.023、40.855 ms/组，未能证明该组合改善。
三个容器场景现在包含逻辑宿主，改名为 HostedContainer，不与原先手填属性的裸容器直接比较。

控件目录 C# 净减少 111 行，AXAML 净增加 4 行。局部手写 RelayBind 调用从 10 处降至 0，包含一处重复宿主转发。
保留容器的只读 Owner、两项模板状态与一次关闭请求序号，无新类、计时器或延时回调。属性注册顺序已核对，默认状态为 Warning，
确定按钮为 Primary，取消按钮默认可见。

## 发布和处置

使用 `PublishToLocal.ps1 -runtime osx-arm64 -buildType Release -publishAot true` 完成 NativeAOT 发布与产物校验。
启动实际产物，确认 Overview 主窗口渲染并停止进程。ReactiveUI 与 ReactiveUI.Avalonia 各有 IL2104、IL3053 汇总警告。
主题矩阵使用 Release JIT。未执行其他操作系统、Browser、Mobile 或全仓回归。

原有性能与状态工具随 API 迁移。具体控件的复现、交互、视觉和回收用例均为临时验证，未增加常驻测试。
临时工程、脚本、截图、日志和专用发布目录已删除，无遗留验收进程。

## 模块验证

清理后执行以下限定路径的检查。六个项目分别执行 Core 6、语言一致性 3、PrimeNG 32、Shadcn 126、
Generator 381、Gallery 42 项。第一轮写入本记录改变了仓库输入，结果作废。稳定输入下复验 590/590 通过，无错误。
统一入口返回 `pending`（退出码 2）。唯一待登记项为通用 `performance`，当前[验证策略](../../../scripts/verification/test-policy.json)
没有为其注册 verifier。上文给出独立性能对照，另执行 `AtomUI.Performance --suite flyouts --count 60` 检查共享消费场景。
未改动验证策略，未运行全仓回归。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/PopupConfirm \
  --path src/AtomUI.Desktop.Controls/Flyouts/Flyout.cs \
  --path src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/PopupConfirm \
  --path src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/PopupConfirm \
  --path src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/PopupConfirm \
  --path controlgallery/AtomUIGallery/ShowCases/Feedback/PopupConfirm/Views/PopupConfirmShowCase.axaml \
  --path controlgallery/AtomUIGallery/ShowCases/Layout/Space/Views/SpaceShowCase.axaml \
  --path tools/performances/AtomUI.Performance/Suites/PopupConfirm \
  --path tools/performances/AtomUI.Performance/Suites/Flyouts
```

成员审计覆盖 `src/AtomUI.Desktop.Controls/PopupConfirm` 与 `src/AtomUI.Desktop.Controls/Flyouts/Flyout.cs`，
7 个文件、3 个控件，零项遗留。控件文档相对链接、现行 API 引用、控件目录注释检查和 `git diff --check` 通过。

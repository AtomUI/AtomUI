# Skeleton 桌面控件优化与验收

2026-12-13，基线 `release/6.0` 的 `fc00e033e`。用户在方案审阅后回复「我同意」，
授权创建 `optimize/Skeleton` 与 `/Users/chinboy/.codex/worktrees/optimize-Skeleton/AtomUI`，
允许按方案变更契约。2026-12-14，用户授权本地提交、合入 `release/6.0` 并在主线复验后删除本次分支与工作树。
变更说明见 [Skeleton 迁移记录](../../controls/desktop/feedback/skeleton/changelog.md#2026-12-13)。

## 复现与修复

| 原始场景 | 改动前 | 最终验收 |
| --- | --- | --- |
| 中档头像指定 Size=67，Custom 下 51 再设 NaN | 前者仍为 32，后者仍为 51 | 显式尺寸优先，清除回到当前预设，Custom 默认 32 |
| 420 DIP 容器切换按钮 Circle → Block → Round，输入框进入 Block | 圆形宿主变宽，圆头背景只有 32，输入框只绘制 160 且遗留 MinWidth | 圆形保留直径，圆头和输入框填满，显式宽度可覆盖和清除 |
| 自定义节点宽 160 高 96 | 背景只绘制 96 × 96 | 背景填满 160 × 96，内容保持居中 |
| 水平 StackPanel 给予无界宽度 | 中间版本的块级按钮、输入框和固定行测到 0 | 同场景分别为 64、160、65 DIP，窄容器块级输入可缩至 60 DIP |
| 行宽输入负值、NaN 和正无穷 | 接受无效行宽 | 拒绝无效单值，列表内无效条目按缺失回退 |
| 段落 4 行改 5 行，逐行宽度原地修改 | 重建所有行，普通列表没有变更通知 | 只新增尾行。可通知列表支持插入、移动、删除、替换、清空和重挂，普通列表须替换属性 |
| 静止的头像、按钮、输入、段落挂在同一活动源 | 4 个活动订阅 | 0 个。激活后隐藏祖先、切后台、周期归零、恢复、分离均按预期 |
| 持有原宿主和宽度列表，反复切换加载、清除和恢复模板 | 清空模板后仍持有旧场景，刷新合成帧并 GC 后原占位、段落、行仍存活 | 清理父主题和模板父级，旧占位、段落、行、合成视觉、被替换内容、已分离段落及移除行共 7 个弱引用均失效 |
| 活动段落的祖先移动、行平移且不执行布局 | 只改变 RenderTransform 时场景未跟随 | 位置、可变平移、圆角与行数变更均更新，旧对象停止监听 |
| Shadcn 各风格激活 | 32 组的底色和高光相同，另一个自定义底色场景同样失败 | 默认同色时用 20% MutedForeground 合成，显式覆盖保留，原生帧可见移动 |
| 图片与语义预览 | ImageFilled 的图形越过自身视框右缘，预览强制根宽度 | 使用 PictureOutlined，检查原生画面四边完整。元素预览使用真实尺寸 |

相邻控件核对了 Spin 的活动源管理、Avatar 的尺寸配置、CompactSpace 的模板恢复。
保留单一合成宿主、按需占位和内容区独立播放。共享层、桌面层和主题边界不变，没有新增常驻框架。
清除占位时只解除本宿主拥有的模板关系。实例样式、微光颜色和定时均继续服从原有作用域和属性优先级。

## 设计语言与实际渲染

同一个临时驱动引用工作树项目，复用 `DesignLanguageVariants.All`。每个风格交叉 Light、Dark 与
Normal、Compact。JIT 和 NativeAOT 各独立执行下表。每组 25 项，包含主题身份、尺寸、静态块、颜色、
间距、十个专用部件 Style、加载与恢复、共享场景和周期。按注入的不同透明度验证专用 AXAML Setter 命中。

| 设计语言 | 风格 | 组数 | 每个运行时的通过数 |
| --- | --- | ---: | ---: |
| Ant Design | Default | 4 | 100 |
| PrimeNG | Aura、Lara、Nora | 12 | 300 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 800 |
| 额外主题 | DaybreakBlue 加品牌色、Shadcn Vega 加品牌色及 BaseColor | 2 | 50 |

PrimeNG 紧凑档存在小数 DIP，比例按取整前的尺寸计算；最终边界另查像素对齐。
两种运行时各通过 1,250 项矩阵断言与 104 项扩展断言。扩展项包括作用域颜色、标题与段落独立高度、
间距、周期、清除后的恢复、保持激活跨 12 种风格换肤及 Card、Statistic、TimerStatistic、
Dialog、MessageBox、ImagePreviewer 的实际加载与恢复。原生发布使用 SDK 10.0.403，临时专项宿主执行
`dotnet publish -c Debug -r osx-arm64 -p:PublishAot=true -p:BuildProjectReferences=false`，
链接已构建依赖，实际运行 Mach-O arm64。未发布整套 Gallery。

原生视觉单独使用 macOS 的 AtomUI Window，PID 97131，NSWindow 6563，480 × 520 DIP，缩放 2。
JIT 驱动与工作树 Controls、Desktop.Controls 程序集 SHA-256 分别以 `14cd1dc1`、`7d0652d3` 开头且完全一致。
窗口截图同态、1 DIP 扰动、恢复分别相差 0、82、0 像素。Ant Design、PrimeNG Aura、Shadcn Vega 浅色常规，
PrimeNG Nora、Shadcn Lyra、Rhea 深色紧凑各取静止、8 个活动帧及恢复帧。底色合成最大通道误差 0.12，
每组相对静帧的最大变化至少 69,740 像素，停用后与静帧相同，25 项通过。复看图片图标、节点边界、
明暗色和移动亮带。该采样只验证动画存在与恢复，不估算帧率。

## 性能

Debug/net10.0，`AtomUI.Performance --suite skeleton --count 60`。每版 3 个进程取中位数。
时间含创建、模板和初次布局，分配按单个场景根统计。降幅统一按（原值 − 新值）÷ 原值计算。
基线进程间耗时波动大，例如基本场景 106.97 至 367.62 毫秒，时间仅列观察值，主要依据分配与节点数。

| 场景 | 毫秒 / 60 个 | KiB / 根 | 分配降幅 | 视觉节点 / 根 |
| --- | ---: | ---: | ---: | ---: |
| 默认加载 | 123.44 → 74.31 | 282.5 → 268.3 | 5.0% | 22 → 18 |
| 头像及四行 | 169.78 → 89.78 | 340.4 → 306.2 | 10.0% | 27 → 21 |
| 活动骨架 | 141.50 → 96.21 | 284.2 → 267.5 | 5.9% | 22 → 18 |
| 内容就绪 | 69.53 → 54.43 | 118.4 → 116.1 | 1.9% | 7 → 7 |
| 四行段落 | 71.21 → 49.69 | 152.7 → 138.4 | 9.4% | 14 → 10 |
| 独立元素组合 | 217.53 → 89.47 | 282.7 → 209.8 | 25.8% | 20 → 15 |

- 活动段落在 4 与 5 行之间切换 100 个来回并执行布局，当前线程分配 36,042,160 → 4,691,560 字节，
  降低 87.0%。同一操作创建的行从 900 个降至 100 个。
- 单变量几何试验用 20 行活动段落和同级无关控件，后者切换宽度 1,000 次。
  改几何跟踪前的同一驱动四轮为 38.07 至 39.82 毫秒，最终为 11.12 至 11.64 毫秒。
- 主题评估去掉未被合成层读取的三份画刷，Ant Design 与 Shadcn 各少构造 3 个，PrimeNG 少 6 个。
  这项计数来自取值规则，不作为导航速度的证明。

## Gallery

Gallery 使用标准 ShowCasePanel 和六张整行示例卡。原组合示例仍显示头像和四行文字。
独立元素区域增加可切换 2、4、6 行与圆头的段落。选择器的数值直接绑定到行数，
不经过页面回写。关闭延迟加载时，原先的中间实现曾在选中 4 时渲染 2 行；
修正后按相同顺序点击 6、2、4，逐次断言实际行数和首行身份。

- 默认与关闭延迟加载两种方式各通过 11 项页面检查，包括 GalleryBase 延迟占位及内容接管、
  初始值、行数、圆角、尺寸、按钮及头像形状、模拟请求和离页取消。单独的页面驱动只注册 en-US。
  en-US、zh-CN、zh-TW、pt-BR 同步更新，完整 Gallery 编译校验资源。
- Gallery 真实导航后取 Ant Design 浅色常规、PrimeNG Nora 和 Shadcn Lyra 深色紧凑的整页 Skia 快照，
  核对六张示例卡。连续离开页面 3 次，旧页面存活 0。
- 性能工具 `AtomUI.GalleryPerformance --showcase skeleton --cold-iterations 10 --iterations 30 --warmup 5 --timeout-ms 30000`，
  1300 × 900。下表按原版 → 交付版记录。两侧首开触发均为 NavigateToCommand，重复进入均为 SideNavLeafClick。

| 操作 | 平均 ms | 中位数 ms | P95 ms | 平均分配 KiB |
| --- | ---: | ---: | ---: | ---: |
| 首开 | 556.53 → 595.87 | 556.89 → 590.91 | 567.75 → 636.71 | 58,125.79 → 61,312.91 |
| 重复进入 | 130.32 → 160.28 | 127.45 → 138.05 | 146.44 → 271.19 | 59,330.35 → 62,549.66 |

**整页性能目标未达成。** 当前页面视觉节点 472 → 487，重复进入的分配增加 5.4%，
中位数增加 8.3%。首开和重复进入均受同机其他 .NET 任务影响，尤其是尾延迟，不能只归因于控件本体。
在组合示例中使用独立选项组和简化按钮的中间版，重复进入平均分配分别为 61,753 和 62,124 KiB。
保留能直接选择行数并展示独立段落的版本。未以缩减示例或放宽采样条件换取通过。
这部分开销与控件独立用例的实测收益分别报告。

## 清理与定向验证

现有 `--verify-skeleton-states` 改为验证扩行复用、缩行分离和当前块数。临时测试驱动、
专用 AXAML、截图、临时发布、原始采样和日志均按控件测试生命周期清理，未新增常驻单测。
保留本记录及维护文档。成员检查覆盖两个 Skeleton 源码目录共 28 个文件、10 个识别出的控件声明，
由 17 项降至 0。核对了附加属性注册、静态构造与默认样条依赖，注册不依赖后移的运行时字段。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Controls/Skeleton \
  --path src/AtomUI.Desktop.Controls/Skeleton \
  --path controlgallery/AtomUIGallery/ShowCases/Feedback/Skeleton \
  --path tools/performances/AtomUI.Performance/Suites/Skeleton \
  --path src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/Skeleton \
  --path src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Skeleton \
  --path src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Skeleton
.artifacts/bin/Debug/net10.0/AtomUI.Performance --verify-skeleton-states
```

首轮定向测试共 608 项通过，Core 6、语言一致性 3、PrimeNG 32、Shadcn 126、Generator 399、
Gallery 42。因运行期间补写本记录，执行器判定输入变动，该轮不作为当前工作树凭据。
冻结本记录后使用相同命令复验，608 项全部通过。执行器状态为 `pending`，唯一待登记项为下文所列的性能专项。
专项状态工具通过，注释检查 0 项违规，六份文档 26 个相对链接和四种语言各 41 个资源项已校验。
未执行全仓回归。

[验证策略](../../../scripts/verification/test-policy.json)中的通用 `performance` 要求未注册自动核验命令。
[执行器](../../../scripts/verification/affected/runner.py)只接受精确登记的命令，本记录单列实测证据，
不改动仓库验证策略或手写通过凭据。

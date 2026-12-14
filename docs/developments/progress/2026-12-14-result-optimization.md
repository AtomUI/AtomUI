# Result 优化与验收

2026-12-14，用户在收到方案后回复「我同意」（`call_f977fb6695b344e2bb1d6393ddeb6a17`），授权调整 Result 布局和实现，并从本地 `release/6.0` 的 `723934dab` 创建 `optimize/Result`，工作树位于 `/Users/chinboy/.codex/worktrees/optimize-Result/AtomUI`。审查后，用户授权本地提交、合回主线，并在主线验证通过后清理该分支和工作树。

## 设计和复现

参考本地 `/Users/chinboy/Projects/ReferenceProjects/ant-design` 的 `6.7.0` 标签（`components/result` 与本地 6.7.2 无差异），以及 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签（对应 NuGet 提交 `f82550b9`）。对照 Empty、Alert、Statistic 的图像、样式和内容投影。具体契约见 [Result 实现原理](../../controls/desktop/feedback/result/implementation.md)。

在 macOS arm64、.NET 10、Debug 的 AtomUI 窗口内，使用工作树源码和编译 AXAML 运行同一个临时驱动。原版基础复现 16 项中 7 项失败。完整基础矩阵含复现共 1,746 项检查，459 项未满足目标，包括新的间距要求。修复后相同检查全部通过。

| 触发操作 | 原版 | 最终结果 |
| --- | --- | --- |
| Success 移出窗口，改为 Warning 后挂回原实例 | 复用 presenter 后仍显示 `CheckCircleFilled` | 显示 `WarningFilled` |
| 脱离时替换自定义图标，或将 404 改成 500 | 保留原图标或插画 | 重挂使用最新图像 |
| 自定义图标 → 404 → 清除 Icon → Success | 旧子节点或 SVG 源残留 | 隐藏目标为空，两个静态语义节点复用 |
| 移除模板再清空自定义图标，Result 保持存活 | 首轮重构仍持有图标 | 对象可回收，恢复模板后出现正确的默认图标 |
| 清除 Extra | 空区域仍有外距 | 隐藏整个操作区 |
| 默认 Ant Design 浅色标准 | 外框左右 48、上下 32，图像下距和操作区上距 16 DIP | 左右 32、上下 48，两个间距均为 24 DIP |

根因是图像更新受视觉树挂接限制，同一模板重挂可以跳过 `OnApplyTemplate`。共享层根据最新状态更新两项只读输出，模板绑定内容及可见性。桌面层仅对普通图标的实际子节点订阅两项资源，换色无需重设宽高。字号和比例由主题提供。没有引入新控件类型、延迟刷新、反射绑定或兼容开关。保留图标工厂，未拆文件。默认值注册不依赖后置静态初始化。使用旧内部模板的消费者需迁移 SVG 源绑定，未在独立 Mobile 仓库验证。

## 主题、交互与资源

复用 [Gallery 内置变种表](../../../tools/performances/AtomUI.GalleryPerformance/DesignLanguageVariants.cs)。每个风格分别使用 Light、Dark 和 Normal、Compact 组合，核对实际生效的语言、风格、明暗、密度，再验证五种普通状态和三种错误码。最终驱动共 1,803 项检查通过，含下表和生命周期、交互、原生渲染等检查。

| 语言 | 风格 | 变种 | 状态场景 |
| --- | --- | ---: | ---: |
| Ant Design | 默认 | 4 | 32/32 |
| PrimeNG | Aura、Lara、Nora | 12 | 96/96 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 | 256/256 |

- 校验图标类型、宽高和画刷、三份不同插画源、文字行高、正文底色、间距、空内容、窄宽换行及五个专用 Style 的实际命中。自定义图标换色触发宽高变更 0 次，图标本地覆盖保留。局部作用域将尺寸改为 52、成功色改为 `#A83275`、标题字号改为 27、行高比例改为 2，实测标题行高 54，清除后恢复。
- 测试按钮焦点和 Enter 激活。真实 Gallery 路由进入、物化全部卡片、返回概览共 3 次。每次首批 4 个 Result，全部物化后 10 张卡片、11 个 Result，覆盖 8 种状态。每次鼠标点击首个操作按钮触发一次 Click。旧页面和控件存活 0/9，独立循环的旧图标、呈现器和 Result 存活 0/12。四份 XLIFF 各 52 个键，与枚举一致。
- 窗口 620 × 720 DIP、缩放 2，桌面控件 DLL 摘要前缀 `a1ee91e076e8` 与工作树一致。原生窗口截屏同状态、平移 1 DIP、复位依次相差 0、9,712、0 像素。三种设计语言共 9 个关键帧，覆盖八种状态并返回首态。文字与图标按实际底色合成，单通道容差 8。实心图标背景取图标边界外的相邻底色，图标内众数可能是前景。
- 另对 15 个专属 Token 及 5 个直接消费的全局 Token 逐项做局部配置前后像素对比。初测警告色整页差异 0.441%，低于 0.5% 的整页线。以相同输入重测四种图标和两种文字的实际着色区域，警告色改变 7,441/20,736 像素（35.884%），六个区域均命中目标色。全页比例与区域检查分别记录。

## 性能

同机 Debug。原有 `--verify-result-states` 的六个失败涉及已废弃的布局名称和动态移除节点假设。按静态双目标契约校正检查，并验证内容释放、目标复用和 Waiting。原有导航工具等待 10 个按钮而超时，首批实测只有 4 个示例和 5 个操作按钮。基线、候选统一采用首批就绪条件与连续稳定布局检查。

| 测项 | `723934dab` | 最终 | 变化 |
| --- | ---: | ---: | ---: |
| 每次 Info ↔ Success 切换及布局，UI 线程分配 | 48,779 B | 37,243 B | −23.65% |
| 同一切换的批次中位耗时 | 0.3433 ms | 0.2518 ms | −26.65%，单进程观察 |
| 固定八例组合的分配 | 6,707.9 KB | 6,719.4 KB | +0.17% |
| Gallery 冷导航均值 / 中位数 / P95 | 591.71 / 585.34 / 684.44 ms | 506.13 / 500.10 / 530.39 ms | 触发路径组成不同 |
| Gallery 重复导航均值 / 中位数 / P95 | 152.38 / 147.64 / 181.93 ms | 154.65 / 150.44 / 181.43 ms | 均值 +1.49%，标准差分别 15.09 / 13.65 ms |
| Gallery 重复导航平均分配 | 65,814.95 KB | 68,664.58 KB | +4.33% |

变化按 `(最终值 − 基线值) / 基线值` 计算。切换测量每轮 120 次，预热一轮后取五轮中位数。独立模板绑定图标尺寸和状态色时，每次切换分配约 46 KB，状态替换时还会短暂套用上一个状态色。改用当前图标的两项资源并在子节点更换时一起选择资源键。将固定样式移入模板节点的实验增加了创建分配，已撤回。控件组合运行 `--suite result --count 60`，前后均为 203 个视觉节点。真实页面新增一张 Waiting 卡片，首批视觉节点由 480 增至 519。导航运行 `--showcase result --cold-iterations 10 --iterations 30 --warmup 5 --timeout-ms 30000`。冷样本基线包含一次侧栏点击，最终均为导航命令。重复样本均为侧栏点击。没有据此认定整页加载提速。

## 发布和交付检查

`PublishToLocal.ps1 -runtime osx-arm64 -buildType Release -publishAot true` 通过还原、编译及产物检查。ReactiveUI 和 ReactiveUI.Avalonia 各有 IL2104、IL3053 警告。工作树 Release 入口和发布文件 SHA-256 前缀均为 `7d088f62a113`，本地启动脚本验证 PID 70508 的完整路径，窗口 1758 为 1300 × 900。自动化按完整路径连接返回 `Invalid app`，依照本地调试规范停止发布版页面自动化。NativeAOT 证据限于发布及窗口启动，页面、矩阵和像素验证使用 Debug。发布后仅补充了四条 Gallery 资源枚举 XML 注释和文字记录。

控件临时驱动、截图、临时发布目录与启动副本已清理，相关进程已停止。保留现有性能工具内的场景及契约校正，未新增常驻单元测试。成员布局扫描 `src/AtomUI.Controls/Result`、`src/AtomUI.Desktop.Controls/Result` 和 Gallery 页面后台，共 9 个文件、2 个控件、0 个问题。按 HEAD 比对本次 9 份 C#/AXAML 变更，新增注释违规 0；Gallery 资源枚举有 49 条原有 XML 注释缺项。相对链接检查通过。

## 最终模块验证

在清理后的工作树执行下列命令。首轮 677 项通过，期间新增本记录触发输入快照失效，未采用该轮凭据。文件稳定后重新执行，耗时 64.984 秒，8 个项目、26 个测试类、677 项通过，错误及映射缺口均为零。其后只补录本节结果。未执行全仓回归。

```bash
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Controls/Result \
  --path src/AtomUI.Desktop.Controls/Result \
  --path src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/Result \
  --path src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Result \
  --path src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Result \
  --path controlgallery/AtomUIGallery/ShowCases/Feedback/Result \
  --path tools/performances/AtomUI.Performance/Suites/Result \
  --path tools/performances/AtomUI.GalleryPerformance/Program.cs
git diff --check
```

Controls 34、Core 6、设计语言一致性 3、PrimeNG 32、Shadcn 126、DataGrid 18、Generator 451、Gallery 7。两个性能工具在统一入口只有构建证据。最终 CLI 为 `pending`（退出码 2），唯一待登记项 `performance` 在[验证策略](../../../scripts/verification/test-policy.json)中没有注册 verifier。按[专项义务](../../engineering/workflows/affected-verification.md#专项义务)独立执行上面的控件和 Gallery 对照，状态检查通过，保留实际测量结果与未自动登记的区别。`git diff --check` 通过。

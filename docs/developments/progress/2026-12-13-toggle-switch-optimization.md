# ToggleSwitch 重构与验收记录

2026-12-13，用户在方案汇报后回复「我同意」。按该授权于上海时间 14:25:59 从 `release/6.0` 的 `0d803846d` 创建 `optimize/ToggleSwitch` 和工作树 `/Users/chinboy/.codex/worktrees/optimize-ToggleSwitch/AtomUI`。未切换 TabControl 工作区。提交和合并另待审查授权。

[控件设计](../../controls/desktop/data-entry/toggle-switch/overview.md)与[迁移说明](../../controls/desktop/data-entry/toggle-switch/changelog.md)记录最终契约。验证针对 macOS arm64、.NET 10 和 Avalonia 12.2.1。通过本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 `12.2.1` 标签核对输入、布局和属性优先级，其提交与 NuGet 包记录一致。

## 交互、布局与资源

同一临时驱动使用 Skia Headless、AtomUI 窗口和实际桌面主题。56 项专项断言中，原版有 15 项失败，重构后全部通过。以下为有代表性的操作和前后差异。

| 操作 | 基线 | 重构后 |
| --- | --- | --- |
| 正常按空格一次，进入加载再按空格、调用辅助功能切换 | 点击和命令累计各执行 3 次 | 均只执行最初的 1 次，恢复后可再次切换 |
| 按住，进入并退出加载，再释放 | 触发额外点击，按压状态未及时清除 | 按压取消，无额外点击。祖先禁用时命中测试也返回 false |
| 表单写入后清空 | 轨道填充为空 | 仍返回 null，使用关闭配色。双向绑定和加载期间的程序写入正常 |
| 传入 26 × 27 DIP 红色图标，再替换 | 变为 16 × 16 DIP 白色，移除后宽度丢失 | 保留本地宽高与颜色。未设置的图标随主题和尺寸更新 |
| 标签由 10 DIP 增至 17 DIP，仍窄于 18 DIP 把手 | 开关宽度保持 44 DIP | 自然宽度增加。根面板只传播标签需求，把手按独立尺寸排列 |
| 32 DIP 宽轨道切换长短内容 | 关闭状态仍可能露出开启标签 | 非当前标签完整移出裁剪区 |
| 更换把手阴影，保留开关并强制回收 | 旧效果仍被属性值持有 | 旧效果可回收，当前效果正确。专用样式仍可覆盖默认效果 |

实际 Gallery 页面共 6 张卡片、15 个开关。84 项检查覆盖延迟创建、加载绑定、图标、专用样式类型与 Setter、跨语言切换和离页回收。旧页面、旧图标、把手及开关的弱引用均可释放。另检查示例没有按名称取节点或加载事件设置样式的回退。四份 XLIFF 各 27 个单元，键与英文源文一致。

## 设计语言与视觉

复用 `DesignLanguageVariants.All`，每款覆盖 Light、Dark 与标准、紧凑两种密度。逐组核对主题提交、实际生效的语言和样式、四档尺寸、Token、空值、开关配色、禁用和加载。普通档额外检查指针悬停、按住和释放。共 48 组、4,704 项断言通过。

| 设计语言 | 样式 | 通过组数 |
| --- | --- | ---: |
| Ant Design | 默认 | 4 |
| PrimeNG | Aura、Lara、Nora | 12 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 32 |

Lara 小号把手的上下间距从 3 和 5 DIP 变为各 4 DIP。Sera 标准密度的小号轨道高度从 20 DIP 调整为约 16.86 DIP，低于普通档的 18.86 DIP。Nora 的悬停轨道按配色规则保持原色，实际画刷与悬停 Token 一致。

原生验证单独使用 580 × 310 DIP 的 AtomUI 窗口，缩放 2，按 NSWindow 编号采集。基线和最终窗口编号为 902、1024，桌面程序集 SHA-256 前缀分别为 `d3e64ca63ee8`、`23ea0b22e081`，均与对应的 Debug 构建一致。同状态两次采样和复位后差异均为零，1 DIP 位移可检出。原生脚本 133 项检查通过。Ant Design 浅色标准、深色紧凑，PrimeNG Lara 浅色标准、Nora 深色紧凑，Shadcn Sera 浅色标准、Nova 深色标准及返回初始主题共核对 70 个区域，轨道、把手和中心位置均通过，颜色单通道容差 8。

关闭状态过渡后，原生窗口中加载角度仍从 258° 前进到 343°。隐藏祖先时维持 0°，恢复后从 37° 前进到 124°。换模板后旧把手停止，新把手从 85° 前进到 170°。无窗口测试改用正常 Dispatcher 消息循环，排除轮询休眠导致的时钟停滞。

## 性能对照

同机 Debug、Skia Headless。每版预热一次，随后交替启动 10 个独立进程，采用中位数。页面计时包含创建、挂载和物化全部卡片。状态切换在预热后关闭动效，程序直接更新 `IsChecked`，不含绘制等待。重复测量在标签不变时使开关测量失效并重新测量。分配量使用当前线程计数。降幅按（基线 − 新值）÷ 基线计算。

| 场景 | 耗时中位数 ms | 耗时 P95 ms | 分配中位数 B | 结论 |
| --- | --- | --- | --- | --- |
| 创建一次 Gallery 页面 | 451.84 → 448.15 | 468.69 → 464.49 | 13,060,504 → 12,977,876 | 时间差不足 1%，不据此声称加速 |
| 1,000 次状态切换 | 53.07 → 52.61 | 54.12 → 53.27 | 8,460,000 → 7,644,000 | 分配减少 9.65% |
| 250 次重复测量 | 2.340 → 0.585 | 2.383 → 0.612 | 472,960 → 6,832 | 耗时降低 75.01%，分配减少 98.56% |

## 清理与模块验证

具体控件测试按临时验收处理。临时驱动、基线副本、截图与采样数据已清理，无新增常驻测试。成员检查覆盖 `src/AtomUI.Controls/Switch`、`src/AtomUI.Desktop.Controls/Switch` 和 Shadcn 桌面主题包的 `Switch`，共 10 个 C# 文件，工具识别 5 个属性控件，结构与注释检查均为零问题。复查了控件属性注册和 AddOwner 顺序。新增的内部布局面板替换原模板根 Panel，不增加视觉层级。

```sh
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls/Switch --path src/AtomUI.Desktop.Controls/Switch --path src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Switch --path controlgallery/AtomUIGallery/ShowCases/DataEntry/ToggleSwitch
```

清理后的模块验证通过，共 553 项。Shadcn 126 项，生成器 385 项，Gallery 42 项。未运行全库回归。五份控件文档的 20 个本地链接有效，`git diff --check` 通过。

## NativeAOT 发布与启动

`PublishToLocal.ps1` 以 `osx-arm64`、Release、`publishAot=true` 发布 Gallery。还原和发布产物校验通过。`ReactiveUI` 与 `ReactiveUI.Avalonia` 各报告 IL2104 和 IL3053，未发现指向开关的发布诊断。

通过 SHA-256 比对发布文件与本工作树启动目录中的临时副本，前缀为 `3fd200ed9891`。使用本地 Gallery 启动脚本以 Release 和 `--no-build` 启动，确认 PID 51325 对应完整可执行路径。窗口 1091 已显示 Gallery 首页。自动化接口以该路径连接返回 `Invalid app`。按 `atomui-gallery-local-debug` 的进程识别规则停止自动化，未操作同名应用。NativeAOT 证据只覆盖发布与首页启动，开关页面和 48 组主题验收使用前述 Debug 产物。已结束本次启动的进程，清理发布副本和临时目录。

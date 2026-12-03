# 弹层装饰层轻量关闭与指针定位验证

工作树基线为 `release/6.0` 的 `6ee56d9dd`（#556 的 ContextMenu 修复）。环境为 Windows 11 Pro 26300、显示缩放 1.5、.NET SDK 10.0.300、目标 `net10.0`、Avalonia 12.2.0。`atom:Window` 在 Windows 上启用 CSD，标题栏位于绘制的窗口装饰层。正式契约见 [Popup 实现原理](../../controls/desktop/other/popup/implementation.md)。

## 可失败的场景

| 入口 | 修改前的观察 | 验收判据 |
| --- | --- | --- |
| 装饰层按下 | 只有 ContextMenu 订阅了装饰层按下。ComboBox 下拉和 Flyout 打开时按标题栏空白处，弹层保持打开，随窗口移动。 | 所有启用轻量关闭的弹层在装饰层按下时关闭，内容区按下的关闭行为不变。 |
| 装饰层穿透 | 修改前装饰层按下不经过任何关闭路径，无从检验穿透规则。 | `OverlayInputPassThroughElement` 指向标题栏按钮时，按该按钮不关闭，按标题栏空白处关闭。 |
| 原生窗口指针定位 | `ShouldUseOverlayPopup=false` 的右键菜单固定偏出指针 (114, 86) px，即 (76, 57) DIP，等于偏移 4 DIP 加两倍左、上阴影。偏移在不同内容点上相同。 | 原生与覆盖层弹层的菜单本体都在指针右下一个偏移处打开。 |
| 翻转后的间距 | 窗口贴屏幕右下角时菜单翻转到指针左上，但 `HorizontalOffset`/`VerticalOffset` 保持正值，菜单覆盖指针约 4 DIP。原生路径纵向又受上下阴影不对称影响，偏差 -20 px。 | 翻转后菜单本体右下角在指针左上一个偏移处，原生与覆盖层一致。 |

## 根因

- 绘制的窗口装饰位于 TopLevel 角色层管理器之外，`LightDismissOverlayLayer` 收不到其按下。Windows 上 AtomUI 标题栏内容的装饰角色为 `User`，按下按客户区输入处理，不产生 `NonClientLeftButtonDown`，Avalonia 自带的非客户区关闭不生效。
- `PopupUtils.ApplyCustomPlacement` 的 Pointer 分支在原生路径上加上左、上阴影。原生弹窗的阴影在窗口内，内容本已内缩一个阴影厚度，正确做法是减去。翻转后 Avalonia 不改 offset，间距和阴影边也未按生长方向切换。

## 实现

- `PopupLightDismissRegistration` 在所属 `Window` 的呈现根上以 Tunnel 订阅 `PointerPressed`。按下源不在 TopLevel 角色层管理器内、也不在穿透元素上时，以不播放退出动效的方式关闭。订阅随 lease 释放。
- ContextMenu 删除自己的装饰层按下处理，只保留窗口移动或缩放时关闭指针菜单的规则。
- Pointer 定位按翻转后的生长方向决定间距符号和需要扣除的阴影边。

## 专项结果

临时程序以 `atom:Window` 为宿主，经 `ITopLevelImpl.Input` 注入原始指针输入，用 GDI 屏幕截图（含分层弹窗）采样。每次运行先做有效性门禁：同状态两帧差异为 0，标记块偏移 1 DIP 可检出（120 px），恢复后为 0。修改前程序由 `6ee56d9dd` 导出的源码构建，修改后程序由工作树构建，各在覆盖层与原生弹窗两种模式下运行。

| 场景 | 修改前（覆盖层 / 原生） | 修改后（覆盖层 / 原生） |
| --- | --- | --- |
| #556 回归：右键打开、按标题栏关闭、移动后无残留、缩放关闭、再次右键 | 原生模式开点偏 (114, 86) px，其余通过 | 全部通过 |
| ComboBox 下拉，按标题栏空白处 | 保持打开 / 保持打开 | 关闭 / 关闭 |
| Flyout，按标题栏空白处 | 保持打开 / 保持打开 | 关闭 / 关闭 |
| 对照：ComboBox 下拉，按内容区空白处 | 关闭 / 关闭 | 关闭 / 关闭 |
| 穿透按钮按下后，再按标题栏空白处 | 打开、仍打开 | 打开、关闭 |
| 右键开点相对指针 | (6, 6) / (114, 86) px | (6, 6) / (6, 5) px |
| 屏幕右下角翻转，菜单右下角相对指针 | (8, 7) / (7, -20) px | (-4, -5) / (-5, -5) px |

窗口移动以设置 `Position` 模拟系统拖动的结束状态，与系统移动走同一 `PositionChanged` 路径。系统模态移动循环本身、RTL、Linux 与 macOS 未在本次验证。

## 标题栏中的弹层无法打开

验收中发现，标题栏 `RightAddOn` 中的点击型 `FlyoutHost` 打开后 `IsOpen=True`，但内容没有挂入可视树，覆盖层与原生弹窗模式下都看不到弹层。`6ee56d9dd` 上表现相同。

诊断显示，按钮的视觉链止于 `TopLevelHost`，`TopLevel.GetTopLevel(按钮)` 为 `null`。Avalonia 12.2.0 与上游 main 的 `Popup.Open()` 都按这个结果解析宿主，取不到时只置 `_isOpenRequested=True` 并返回，不创建 host。标题栏菜单能打开，是因为 `MenuItem` 自行把 `PlacementTarget` 改为宿主窗口，并用 `PlacementRect` 定位。项目文档也说明了这类补偿只覆盖部分场景。`TransformTrackingHelper` 同样按视觉祖先找 `TopLevel`，标题栏锚点得到空变换后会被判为不可见。

修复把宿主补偿移入共享 Popup：

- Core 新增 `GetOwningTopLevel`。视觉祖先中没有 `TopLevel` 时，取呈现根直接承载的 TopLevel。`TransformTrackingHelper` 改用它。
- Popup 在 `IsOpen` 变为 true 时，若锚点位于绘制装饰中，在本次会话内把 `PlacementTarget` 改为所属 TopLevel，并把锚点边界写入 `PlacementRect`。关闭或打开失败时恢复原值。定位跟踪、箭头居中、动效锚点和常驻打开校验使用真实锚点。
- `MenuItem` 删除自己的改向和跟踪，Menu 的点击转发、单选分组与外点关闭保留。

临时程序以 `atom:Window` 为宿主，标题栏放置点击型 `FlyoutHost` 与 Menu，内容区放置对照 `FlyoutHost`。修改前程序由 `6ee56d9dd` 导出的源码构建。

| 场景 | 修改前 | 修改后 |
| --- | --- | --- |
| 内容区 FlyoutHost（原生 / 覆盖层） | 在按钮下方打开 | 在按钮下方打开 |
| 标题栏 FlyoutHost（原生 / 覆盖层） | `IsOpen=True`，内容未挂入可视树 | 在按钮正下方显示，箭头居中，中心水平差 -1 / 0 px |
| 再点按钮、重开后按标题栏空白处 | 再点后仍报告打开，无法重开 | 再点关闭，`PlacementTarget` 恢复为 `null`；重开后按空白处关闭 |
| 标题栏 Menu 顶级项 | 子菜单在其下方打开 | 子菜单在其下方打开 |

两个版本都输出既有的 `PopupSurface` `MotionMargin` 绑定警告，与本次改动无关。标题栏中的 ToolTip 未在本次验证。

## 用例去留与清理

`desktop-control` 区域没有常驻测试，Popup 定位与轻量关闭属于控件验收，本次不新增常驻测试。临时程序、导出的基线源码和构建产物已删除。截图与结果表只留在会话临时目录。`AtomUI.Desktop.Controls`、`AtomUI.Desktop.Controls.Themes.AntDesign` 与 `AtomUIGallery.Desktop` 的 Debug 构建无警告，`git diff --check` 通过。Core 的改动按模块运行 `AtomUI.Core.Tests`：605 项通过，3 项失败。失败的 3 项属于 `UserDirectoryThemeDefinitionResolverTests`，都在创建符号链接时报 Windows 权限不足，与本次改动无关。`scripts/verification/test.py audit --staged` 使用临时解压的官方 Python 3.15.2 嵌入包运行，结果通过。

## 标题栏 ToolTip 与 RTL 补充验证

临时程序增加标题栏 ToolTip、RTL 窗口和屏幕角落翻转场景，修改前程序仍由 `6ee56d9dd` 导出的源码构建。每个版本在 LTR、RTL 与覆盖层、原生弹窗的四种组合下各运行一次。修改前，标题栏 ToolTip、标题栏 Flyout、标题栏轻量关闭和翻转间距在所有组合下失败。原生弹窗的开点偏移、RTL 未翻转时覆盖指针的问题，也只在修改前出现。

RTL 首轮发现标题栏 ToolTip 与 Flyout 水平偏出 146 px，恰为一个按钮宽度。原因是 `AnchorRedirect` 以锚点局部原点为左上角，而 RTL 锚点的局部原点是可视右上角。`MenuItem` 原先的同类补偿存在同一问题。改为按锚点到宿主的变换映射整个边界、取外接矩形后，修改后的四种组合全部通过：

| 场景 | LTR（覆盖层 / 原生） | RTL（覆盖层 / 原生） |
| --- | --- | --- |
| 内容区按钮 ToolTip | 水平居中 | 水平居中 |
| 标题栏按钮 ToolTip | 水平居中，0 px | 水平居中，0 px |
| 右键菜单开点 | 菜单在指针右下 6 / 6、6 / 5 px | 菜单在指针左下 4 / 6、5 / 5 px |
| 屏幕角落翻转 | 菜单在指针左上 4 / 5、5 / 5 px | 菜单在指针右上 6 / 5、6 / 5 px |
| 标题栏 Flyout | 在按钮正下方，中心差 1 / 0 px | 在按钮正下方，中心差 1 / 0 px |
| ComboBox 下拉时按标题栏空白处 | 关闭 | 关闭 |

本机没有 WSL 和 macOS 环境，Linux 客户端绘制标题栏与 macOS 未验证，待换机按下一节清单验证。

## 换机验证清单（Linux / macOS，待执行）

以 `6ee56d9dd` 为修改前基线，以包含本记录全部改动的提交为修改后版本，在两个版本上执行相同场景。宿主必须是 `atom:Window`，窗口标题栏的 `RightAddOn` 中放一个带 ToolTip 的按钮和一个点击型 `FlyoutHost`，`LeftAddOn` 中放一个 Menu。内容区放置挂 ContextMenu 的区域、ComboBox 和对照按钮。弹层分别以覆盖层和原生弹窗（`ShouldUseOverlayPopup=false`）各跑一遍，并分别在 LTR 与 RTL 下运行。先记录窗口实际采用的标题栏形态（`IsCsdEnabled`），因为补偿只在绘制装饰时生效。

| 编号 | 操作 | 期望 |
| --- | --- | --- |
| L1 | 内容区右键 | 菜单本体在指针右下（RTL 为左下）一个 `ContextMenuOffset` 处打开，原生弹窗不额外偏出阴影厚度 |
| L2 | 窗口贴屏幕右下角（RTL 为左下角）后在角落右键 | 菜单翻转，本体角点在指针外一个偏移处，不覆盖指针 |
| L3 | ContextMenu、ComboBox 下拉、点击型 Flyout 打开时按标题栏空白处 | 弹层立即关闭 |
| L4 | 悬停标题栏按钮 | ToolTip 显示并与按钮水平居中 |
| L5 | 点击标题栏 `FlyoutHost` 按钮，再点一次，重开后按标题栏空白处 | 在按钮正下方显示；再点关闭；按空白处关闭 |
| L6 | 打开标题栏 Menu 顶级项 | 子菜单在顶级项下方，点击菜单项正常执行并关闭 |
| L7 | 右键菜单打开后拖动标题栏移动窗口、拖边缩放 | 菜单关闭，不留在标题栏上；结束后第一次右键即可打开 |

平台重点：

- **Linux Wayland**：Gallery 在有 `WAYLAND_DISPLAY` 时默认使用 Wayland。原生弹窗由合成器按 xdg_positioner 约束翻转，AtomUI 的翻转预测可能与合成器结果不一致，L2 需重点核对。Wayland 下 `Position` 没有全局语义，L7 主要依靠装饰层按下关闭；拖动结束后的首次右键由 `WaylandPointerFocus` 负责。
- **Linux X11**：用 `--windowing-platform x11` 启动 Gallery。是否启用 CSD 取决于 `NeedsManagedDecorations`。非 CSD 时标题栏位于 Window 模板内，补偿不应触发，L3–L6 走内容区路径。缩放手柄位于 `WindowResizer` 中，L3 中按缩放边同样应关闭弹层。
- **macOS**：`IsCsdEnabled=false`，标题栏位于 Window 模板内，宿主补偿不应触发，L4–L6 用于确认没有回归。按系统标题栏和交通灯按钮走 `NonClientLeftButtonDown`，L3 用它核对。翻转预测在 macOS 上使用逻辑点（`DesktopScaling=1`），L1、L2 需核对间距。

结果按本记录的表格格式补入本节，截图和临时程序不入库。

# SplitButton 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.SplitButton` 将常用命令和相关操作放在同一组按钮中。主按钮执行命令，副按钮打开
`Flyout`。只需一个菜单入口时可使用 [DropdownButton](../../navigation/dropdown-button/overview.md)。

控件位于 `AtomUI.Desktop.Controls` 包，AXAML 命名空间为 `https://atomui.net`。
[Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/General/SplitButton/Views/SplitButtonShowCase.axaml)
展示尺寸、类型、危险色、指示图标、三种触发方式和语义样式。

## 2. 设计语言

三套内置设计语言共用同一套操作和模板。实心按钮的接缝服从所在主题的 [SplitButton Token](token.md)。

| 设计语言 | 风格 | Primary 的接缝 |
| --- | --- | --- |
| Ant Design | Default | 主色和危险色的分隔线默认宽 1 DIP。悬停时竖线隐藏，副按钮使用默认分隔色高亮。移开后竖线恢复 |
| PrimeNG | Aura、Lara、Nora | 两段实心按钮直接相接。接缝随副按钮的常态、悬停和按下背景变化 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 内嵌线宽一个物理像素，上下各留 1 DIP。悬停和展开时保留内嵌线，菜单打开后副按钮保持高亮 |

## 3. API 与契约模型

```xml
<atom:SplitButton ButtonType="Primary" Content="保存" Command="{Binding SaveCommand}">
    <atom:SplitButton.Flyout>
        <atom:MenuFlyout>
            <atom:MenuItem Header="另存为" Command="{Binding SaveAsCommand}" />
        </atom:MenuFlyout>
    </atom:SplitButton.Flyout>
</atom:SplitButton>
```

- 主按钮显示 `Content`、`ContentTemplate` 和 `Icon`。副按钮显示 `OpenIndicator`，初始化时未指定图标则使用省略号。
- `ButtonType` 同时设置两段的类型，默认 `Default`，可选 `Primary`、`Dashed`、`Text`、`Link`。`IsDanger` 在未提供 `Color` 时启用危险色。
- `Color`、`Variant` 默认均为 `null`，分别覆盖预设颜色与变体。清除任一值即恢复当前预设的对应维度。例如 `Color="Success" Variant="Filled"` 让两段共用成功色浅填充。
- `Width` 指整个组合的宽度。`HotKey` 仅触发主操作。
- `SizeType` 默认 `Middle`，另有 `Small`、`Large` 和 `Custom`。`Width`、`MinWidth` 约束整个组合。
  `Custom` 下可在组合上设置高度、内边距和字号，两段共用内边距与字号。
- `ControlTheme` 以 `SplitButton` 类型为键。自定义模板应提供 `Button` 类型的 `PART_PrimaryButton` 和
  `PART_SecondaryButton`，分别承接主操作与弹层锚点。默认模板的布局面板和分隔元素属于内部结构。

## 4. 行为与状态模型

| 操作 | 结果 |
| --- | --- |
| 激活主按钮或按下 `HotKey` | 先冒泡 `Click`。事件未被处理且当前命令允许执行时，以 `CommandParameter` 调用一次 `Command` |
| 主命令不可执行 | 主按钮和快捷键不可用，副按钮仍可聚焦、展开菜单并执行独立操作 |
| 宿主或祖先被禁用 | 两段都不可交互 |
| 在有焦点的按钮上按 Enter 或 Space | 由该按钮处理按键。副按钮不会代替主按钮提交命令 |
| `TriggerType="Click"`（默认） | 副按钮点击切换弹层，外部点击关闭 |
| `TriggerType="Hover"` | 移入副按钮后等待 `MouseEnterDelay`，离开副按钮和弹层后等待 `MouseLeaveDelay`，两者默认均为 200 毫秒 |
| `TriggerType="Focus"` | 副按钮获得焦点时打开，焦点离开按钮和弹层后关闭 |
| Alt+↓ 或 F4，Esc | 前两者立即打开关联弹层，Esc 请求关闭当前弹层 |

`:flyout-open` 只反映当前副按钮所锚定的弹层。`:pressed` 表示组合自身接收的键盘按压。
按压和焦点反馈由 Button 主题提供。实心副按钮的悬停与展开配色遵循上表的设计语言规则。

## 5. 视觉与主题模型

普通和虚线外框共用一条边。实心类型可用 `SplitSeparatorBrush` 覆盖分隔线颜色。
文字和链接类型不占用分隔槽。
`IsMotionEnabled` 控制动效，`IsVisualFeedbackEnabled` 控制按钮交互反馈。弹层的
`OpenMotion`、`CloseMotion` 默认来自主题的 Dropdown 动效，显式设为 `null` 可关闭相应方向，清除本地值后恢复主题值。

## 6. 控件家族或集成关系

`CompactSpace` 决定组合外侧需要保留哪些圆角。菜单分组、菜单项和子菜单由 `MenuFlyout` 与菜单控件管理。
定制两段按钮、弹层根、分组标题、菜单项及其内容和图标时，使用 [Semantic Part 专用样式](semantic-part.md)。

## 7. 兼容性不变量

切换主题、尺寸或危险色不应改变命令执行次数。悬停不得移动副按钮。替换 Flyout、重建模板或卸载控件时，
只清理本实例所拥有的弹层、绑定与输入订阅。快捷键以当前属性为准。

## 8. 专项模型

弹层默认相对副按钮右下对齐，`PlacementAnchor` 和 `PlacementGravity` 可细化方向。
`IsArrowVisible` 默认为假，`IsPointAtCenter` 在显示箭头时调整指向。`GutterToFlyout` 以 DIP 表示间距。
`PopupHostMode` 默认使用 `Overlay`。请求 `Native` 时若平台不支持独立弹窗，仍使用窗口覆盖层。

`IsPopupPinnedOpen` 供语义预览和诊断使用。设为真会在锚点可用时请求打开，设回假只解除关闭拦截。
生命周期关闭与普通关闭的区别见 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。

## 9. 文档导航与验证策略

维护时按 [实现原理](implementation.md) 验证键盘与指针、命令取消、共享菜单交接和回收。
对照 [Token 设计](token.md) 在每个内置风格的浅色、深色和普通、紧凑密度下核对尺寸、圆角与接缝。
模板和菜单变化还需验证七个 [语义部件](semantic-part.md) 的命中。迁移见 [变更记录](changelog.md)。

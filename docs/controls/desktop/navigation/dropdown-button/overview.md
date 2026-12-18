# DropdownButton 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.DropdownButton` 用一个按钮打开命令菜单。点击按钮本身沿用
[Button](../../general/button/overview.md) 的点击与命令语义。需要把主操作和展开菜单分成两个可操作区域时，使用
[SplitButton](../../general/split-button/overview.md)。

## 2. 设计语言

AntDesign、PrimeNG 与 Shadcn 共用同一套触发、菜单和事件契约。按钮外观读取当前作用域的
`DropdownButton` 颜色、几何和行为值，菜单表面及菜单项读取各自的主题。切换语言、明暗或密度时无需替换菜单。

## 3. API 与契约模型

`DropdownFlyout` 接受 `MenuFlyout`，默认为空。可直接声明菜单项、分组和子菜单，也可以在菜单上设置
`ItemsSource` 与 `ItemTemplate`。菜单项被点击时，按钮冒泡一次 `MenuItemClicked`，事件参数的
`Item` 指向被点击的菜单项。按钮不保存菜单选择。

```xml
<atom:DropdownButton ButtonType="Dashed" Content="导出" PopupWidth="AtLeastButtonWidth">
    <atom:DropdownButton.DropdownFlyout>
        <atom:MenuFlyout>
            <atom:MenuItem Header="导出为 CSV" />
            <atom:MenuItem Header="导出为 PDF" />
        </atom:MenuFlyout>
    </atom:DropdownButton.DropdownFlyout>
</atom:DropdownButton>
```

| 入口 | 可观察行为 |
| --- | --- |
| `IsOpenIndicatorVisible`、`OpenIndicator` | 默认在按钮尾端显示向下图标。隐藏时收回空间。清除自定义图标的本地值后恢复主题默认值。 |
| `IsArrowVisible`、`IsPointAtCenter` | 弹层尖角默认隐藏。定位允许显示尖角时，可选择指向按钮中心。 |
| `PopupWidth` | 类型为 `DropdownButtonPopupWidth`。`Auto`（默认）按内容测量，`AtLeastButtonWidth` 以按钮宽度作下限，`MatchButton` 请求等宽。固定宽度用 `PopupWidth="240"` 或 `new DropdownButtonPopupWidth(240)`，数值须有限且非负。菜单自身尺寸与可用空间仍约束最终宽度。 |
| `PopupHostMode` | 默认 `Overlay`。设为 `Native` 请求独立弹窗，平台不支持时回退至覆盖层。 |
| `Placement`、`PlacementAnchor`、`PlacementGravity`、`MarginToAnchor` | 默认在下方沿阅读起始边对齐。显式左右边表示物理边。间距单位为 DIP。 |

## 4. 行为与状态模型

| `TriggerType` | 打开与关闭 |
| --- | --- |
| `Click`（默认） | 鼠标、Enter、空格通过按钮点击切换菜单。支持外点和 Esc 关闭。 |
| `Hover` | 悬停达到 `MouseEnterDelay` 后打开。指针离开按钮与菜单后按 `MouseLeaveDelay` 关闭。两个延迟默认均为 200 毫秒，0 表示立即执行。 |
| `Focus` | 聚焦按钮时打开。菜单关闭时按下按钮也可打开。焦点在按钮与菜单内移动时保持打开，离开两者或按下外部区域时关闭。 |

禁用按钮不能触发新菜单。`IsLoading` 切换加载外观，按钮仍可交互。需要阻止重复命令时应通过
`IsEnabled` 或命令的可执行条件控制。

## 5. 视觉与主题模型

`ButtonType` 提供预设外观，显式 `Color` 和 `Variant` 分别覆盖对应的预设值。所有外观共享
`DropdownButtonTheme` 的触发器模板。虚线仅随有效变体切换描边。大小档为 Large、Middle、Small 和
Custom。Custom 接受实例或样式指定的尺寸，未指定的基础尺寸由主题提供。

`IconWidth` 与 `IconHeight` 同时约束按钮图标和加载槽，支持非正方形尺寸。进入 `:loading` 时优先显示继承的 `LoadingIcon`。
清空后恢复 `LoadingIndicatorTemplate`，默认显示旋转图标。显式空模板保留空槽。尾端指示器和弹层尖角分别由 `IsOpenIndicatorVisible` 与 `IsArrowVisible` 控制。
`OpenMotion` 与 `CloseMotion` 控制菜单根弹层，嵌套菜单保留自己的动效。

## 6. 控件家族或集成关系

多个触发器可共享一个菜单。发起打开操作的触发器接管定位、尖角、动效、宿主配置和菜单事件。
卸载其他按钮不会关闭当前菜单。替换当前按钮的菜单或卸载当前按钮时，旧宿主关闭，相关绑定解除。

## 7. 兼容性不变量

应用通过 [五个弹层语义部件](semantic-part.md) 定制弹层根、分组标题、菜单项、内容和图标。
按钮模板的内部节点名称不作为菜单样式入口。切换变体、重套模板和复用菜单均应保持内容、命令及事件归属。

## 8. 专项模型

`IsPopupPinnedOpen` 用于语义预览等需要常开的场景。开启后，在按钮有效可见且可用时请求打开。
普通关闭请求受拦截。隐藏页面会关闭物理宿主，恢复可见时重新请求打开。取消钉住只解除拦截并取消待执行的打开请求。
详见[弹层钉住契约](../../other/popup/popup-pinned-open-design.md)。

## 9. 文档导航与验证策略

验收应覆盖两个虚线入口、尺寸覆盖和清除、菜单换主、焦点移入移出、钉住预览往返，以及每种内置样式的明暗与密度组合。
Gallery 的 Navigation / DropdownButton 和 Layout / Space 分别展示菜单用法和紧凑组合。

- [实现原理](implementation.md)
- [Token 设计](token.md)
- [Semantic Part 契约](semantic-part.md)
- [变更记录](changelog.md)

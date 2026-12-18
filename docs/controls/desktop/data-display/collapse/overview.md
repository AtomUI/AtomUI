# Collapse 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls` 中的 `Collapse` 用于展示一组可以分别开合的面板。
每个面板都有标题、可选箭头、可选的标题栏附加内容和正文。组内既可以允许多项展开，也可以采用手风琴模式。
AXAML 使用 `https://atomui.net` 命名空间。只需要一个独立面板时可使用 [Expander](../expander/overview.md)。

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 共用控件、状态模型、模板和语义部件。
默认外观由当前主题的颜色、字重、间距和圆角决定。PrimeNG 的三个预设分别控制标题颜色、字重和正文间距。
切换设计语言、明暗或密度会更新主题默认值，保留面板的展开状态、实例属性、绑定和应用样式。

## 3. API 与契约模型

| 对象 | 输入 | 语义 |
| --- | --- | --- |
| `Collapse` | `Items`、`ItemsSource`、`ItemTemplate` | 可直接放入面板，也可提供数据。模板显示正文。 |
| `Collapse` | `IsAccordion` | 默认关闭。启用时最多展开一项，也允许全部收起。 |
| `Collapse` | `StyleVariant` | 默认为 `Outlined`，另有 `Borderless`、`Ghost`。 |
| `Collapse` | `TriggerType`、`ExpandIconPosition` | 默认整行标题触发，箭头在阅读顺序起点。可分别切换到 `Icon` 与 `End`。 |
| `Collapse` | `SizeType`、`ItemHeaderPadding`、`ItemContentPadding` | 默认为 `Middle`。组间距为 null 时由主题提供。 |
| `Collapse` | `IsMotionEnabled` | 默认取主题设置，关闭时立即到达目标状态。 |
| `CollapseItem` | `IsSelected` | 当前展开状态，可绑定。组的选择变化通过继承的 `SelectionChanged` 通知。 |
| `CollapseItem` | `Header`、`Content`、`AddOnContent` 及各自的模板 | 标题、正文和附加操作分别呈现。正文模板收到原始数据，包括字符串。 |
| `CollapseItem` | `IsExpandIconVisible`、`ExpandIcon` | 默认显示箭头。图标值为 null 时，按钮使用模板默认图标。 |
| `CollapseItem` | `HeaderPadding`、`ContentPadding` | 覆盖组间距。null 恢复组设置，零表示无内边距。 |

```xml
<atom:Collapse IsAccordion="True" StyleVariant="Borderless" ExpandIconPosition="End">
    <atom:CollapseItem Header="基本信息" IsSelected="True">填写姓名和联系方式。</atom:CollapseItem>
    <atom:CollapseItem Header="通知设置" ContentPadding="0">
        <atom:CheckBox Content="接收提醒" />
    </atom:CollapseItem>
</atom:Collapse>
```

## 4. 行为与状态模型

数据项可实现 `AtomUI.Controls.ICollapseItemData`。桌面包提供不可变的 `CollapseItemData`。
`Header`、`IsEnabled` 和 `IsExpandIconVisible` 决定生成面板的标题、可用性和箭头。
`IsSelected` 提供入集合时的初始值。需要持续双向控制时直接绑定 `CollapseItem.IsSelected`。
移动项时展开状态随项移动。换模板、重挂或改外观不会重放初始值。替换条目时新数据提供自己的初始值。

从多开切换到手风琴时，保留当前显示顺序中最靠前的展开项。再次触发已展开的面板可以将它关闭。
切回多开模式保留当时的状态。键盘导航移动焦点，Enter 和空格触发聚焦的标题或箭头按钮。
每项有一个折叠操作的 Tab 停靠点。正文、标题内的交互控件与嵌套面板独立处理输入。
`Icon` 模式应保留可见箭头。禁用面板保留已有展开状态。
自动化客户端可查询选中状态，也可以通过展开和折叠操作设置目标状态。可用 `AutomationProperties.Name` 指定名称。

## 5. 视觉与主题模型

| 外观 | 外框 | 面板间分隔线 | 标题与正文分隔线 | 填充 |
| --- | --- | --- | --- | --- |
| Outlined | 有 | 有 | 有 | 标题和正文各自的背景 |
| Borderless | 无 | 有 | 无 | 统一使用标题背景 |
| Ghost | 无 | 无 | 无 | 透明 |

分隔线使用 `BorderThickness.Bottom`。首项承接顶部圆角，末项由当前可见的标题或正文承接底部圆角。
内容使用自然尺寸，动画期间仅裁剪视口并调整透明度。`Small`、`Middle`、`Large` 采用预设排版。
`Custom` 允许应用接管字号和行高，未指定的间距使用基础主题值。

根表面使用控件公开属性。标题栏、箭头、标题内容和正文使用生成的 `CollapseHeaderStyle`、
`CollapseIconStyle`、`CollapseTitleStyle`、`CollapseBodyStyle`。见 [语义部件](semantic-part.md)。

## 6. 控件家族与集成

`ColorPickerCollapse` 在调色板分组中使用 Ghost、Small 和独立的正文模板。组名来自调色板，
初次展开取自 `ColorPickerPalette.IsOpen`。Gallery 的 Collapse 页展示动态增删、标题栏操作与语义样式。

## 7. 维护与验证

修改状态流时覆盖逆序展开、集合变动、模板切换、选中项移动与禁用项。修改主题时验证三种外观、
四种尺寸、左右阅读顺序、局部资源覆盖及主题切换。动效应覆盖手风琴切换、反转和末项圆角。

- [实现原理和模板映射](implementation.md)
- [组件 Token](token.md)
- [变更及迁移](changelog.md)
- [内容展开与收起动效](../../../../architecture/systems/control-infrastructure/content-expansion.md)


## 外框与展开图标

`Collapse` 和 `Expander` 的 `StyleVariant` 可绑定同一个 `FrameStyleVariant`。
默认 `Outlined` 绘制外框与标题分隔线。`Borderless` 去掉外框和标题分隔线，折叠组保留面板间的分隔线。
`Ghost` 使用透明背景并去掉分隔线。单个面板通过 `IsExpandIconVisible` 控制箭头，默认显示。
`ExpandIcon` 为空时模板绘制默认箭头。隐藏期间图标及其绑定继续保留，再次显示时使用最新值。
`ExpandIconPosition` 的 `Start` 和 `End` 指定图标在标题行的阅读顺序起点或终点。

## 从数据生成面板

仅引用 `AtomUI.Controls` 即可创建 `CollapseItemData`。初始状态由 `IsItemInitiallyExpanded(object? item)`
在数据项加入时读取，重建容器会保留用户的展开选择。桌面派生类可重写 `CreateCollapseItem()` 并返回
`CollapseItem` 或其子类。默认配置完成后调用一次 `OnCollapseItemPrepared(CollapseItem container, object? item, int index)`，
其中索引从零开始。重写此回调无需调用基类方法来恢复默认配置。

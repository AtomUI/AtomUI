# GroupBox 桌面版架构设计

本文档定义 `AtomUI.Desktop.Controls.GroupBox` 桌面版的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [GroupBox 桌面版实现原理](implementation.md)，Semantic Part 契约见 [GroupBox Semantic Part 契约](semantic-part.md)，GroupBox Token 的专项设计见 [GroupBox Token 设计](token.md)，设计和契约变化记录见 [GroupBox Changelog](changelog.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataDisplay/GroupBox` |
| 控件状态 | Stable |

GroupBox 是桌面端数据展示类分组容器，用于在一块有边框的区域中展示一组相关内容，并通过 Header 标题、图标和标题位置表达分组语义。

GroupBox 的职责是组织和标注内容区域，不负责内容项布局、折叠展开、表单校验、数据绑定集合管理或异步加载。需要折叠行为时应使用 Collapse/Expander 类控件；需要卡片信息组织时应使用 Card。

## 2. 设计语言

GroupBox 的视觉语义接近 fieldset：边框提供分组边界，Header 嵌入在边框上方的视觉通道中，内容区域在边框内部保持稳定留白。

Header 可以位于左侧、居中或右侧，但标题本身始终是分组名称，不应承担操作入口或复杂工具栏职责。Header 图标用于强化分组主题，不改变 GroupBox 的交互模型。

## 3. API 与契约模型

`GroupBox` 继承 `ContentControl`，支持 `Content`、`ContentTemplate` 和两轴内容对齐。未指定高度时，
标题、边框、内容内边距和子控件的期望高度共同决定分组高度。`Margin` 只在分组外生效。

| 属性 | 类型 | 内置主题行为 |
| --- | --- | --- |
| `HeaderTitle` | `string?` | 默认空。空白文本隐藏标题。完整标题也用作分组的默认无障碍名称。 |
| `HeaderIcon` | `PathIcon?` | 默认空。可与标题并列，也可单独显示。 |
| `HeaderTitleTemplate` | `IDataTemplate?` | 模板直接接收标题字符串，默认空。清除后恢复内置文字。 |
| `HeaderTitlePosition` | `GroupBoxTitlePosition` | 默认 `Left`。`Left` 与 `Right` 表示物理边，`Center` 居中。 |
| `HeaderTitleColor` | `IBrush?` | 默认取 `ColorText`，只影响文字。 |
| `HeaderFontSize` | `double` | 以 DIP 表示，默认取 `FontSize`。 |
| `HeaderFontStyle` | `FontStyle` | 默认 `Normal`。 |
| `HeaderFontWeight` | `FontWeight` | 取当前设计语言的 `HeaderFontWeight`。 |

```xml
<atom:GroupBox HeaderTitle="网络设置" HeaderTitlePosition="Center" Padding="16">
    <StackPanel Spacing="8">
        <TextBlock Text="代理服务器" />
        <TextBox />
    </StackPanel>
</atom:GroupBox>
```

根控件公开 `Background`、`BackgroundSizing`、`BorderBrush`、`BorderThickness`、`CornerRadius` 和 `Padding`。
应用可通过以下专用 Style 定制内置模板。每个部件在同一个模板内恰有一个节点，隐藏时仍可匹配。

| 语义区域 | 节点 | 定制入口 |
| --- | --- | --- |
| `root` | `GroupBox` | 控件属性或普通 Style |
| `header` | `Border#PART_HeaderContent` | `GroupBoxHeaderStyle` |
| `icon` | `IconPresenter#PART_HeaderIconPresenter` | `GroupBoxIconStyle` |
| `title` | `TextBlock#PART_HeaderPresenter` | `GroupBoxTitleStyle` |
| `content` | `ContentPresenter#PART_ContentPresenter` | `GroupBoxContentStyle` |

完整自定义模板可把 `PART_HeaderContent` 命名在任意 `Control` 上。边框缺口使用它的实际布局范围。
隐藏该部件时上边框闭合，省略时由模板自行绘制外框和背景。内置 `GroupBoxHeaderStyle` 仍以 `Border` 为目标。
`GroupBoxTitleStyle` 与标题字体只定制默认文字。自定义模板自行处理排版、样式与截断，空白标题不会创建模板内容。
`GroupBoxContentStyle.Padding` 覆盖正文总内边距，移除样式后重新跟随控件的 `Padding`。

## 4. 行为与状态模型

| 标题 | 图标 | 标题行和边框 |
| --- | --- | --- |
| 有 | 有 | 图标在文字之前，保留图文间距，缺口覆盖两者。 |
| 有 | 无 | 只为标题和标题内边距留缺口。 |
| 无 | 有 | 图标独占标题行，省去图文间距。 |
| 无 | 无 | 收起整行和外边距，上边框连续。 |

`:has-title` 表示有非空白标题，`:has-icon` 表示存在图标。标题、图标、方向和位置都支持运行时切换。
分组没有点击、选择或折叠动作。子控件按自身规则处理键盘和指针。禁用分组会使其内容一同禁用。
辅助技术读取 `Group` 角色。显式名称或关联标签优先于标题。只有图标或省略标题时，建议提供 `AutomationProperties.Name`。

## 5. 视觉与主题模型

三种语言共用 `GroupBoxTheme.axaml`。Ant Design 和 Shadcn 从各自的全局 Token 派生留白和颜色。
PrimeNG 的 Aura、Lara、Nora 使用各自的 fieldset 留白、字重和底色。显式设置优先于主题默认值，清除后恢复当前主题值。

标题行可用宽度受容器约束。图标优先获取尺寸，余下空间展示单行标题，超出部分用省略号表示。
内容区支持自动增长和显式高度。默认背景绘制到边框内缘，也可设置 `BackgroundSizing` 覆盖到中线或外缘。

## 6. 控件家族或集成关系

GroupBox 是独立桌面控件。内容由应用布局，嵌套 GroupBox 各自拥有自己的标题和语义部件。
Gallery 提供基础、自动高度、标题位置、标题样式、标题组合和语义样式示例。

## 7. 兼容性不变量

- 改变流向会镜像图文顺序，标题的物理对齐位置仍符合 `HeaderTitlePosition`。
- 没有图标时不预留图标宽度。没有标题行时内容仍保留 `Padding`。
- `PART_HeaderContent` 的实际边界决定缺口。背景透明、半透明或不透明时均不会出现穿过标题的边框线。
- 自定义模板省略此部件时自行绘制外框。替换模板不应让旧标题继续响应属性变化。

## 8. 专项模型

标题行可见时，分组背景和上边框从标题块的垂直中点开始。边框从外轮廓中扣除内轮廓，
再扣除标题矩形。仅移动标题时更新缺口，不需要改变分组尺寸。空标题行隐藏时，边框从控件顶端开始。

## 9. 文档导航与验证策略

- [实现原理](implementation.md)说明模板、布局、重绘与回收。验证自动高度、尺寸约束和等宽移动。
- [Semantic Part 契约](semantic-part.md)给出专用 Style 用法。验证数量、覆盖优先级和模板重套。
- [Token 设计](token.md)列出各设计语言的映射。验证明暗、密度及样式切换。
- [变更记录](changelog.md)列出模板和间距迁移事项。

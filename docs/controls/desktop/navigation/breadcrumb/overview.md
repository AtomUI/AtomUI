# Breadcrumb 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.Breadcrumb` 在一行内展示当前位置与上级路径。应用可以提供导航上下文或 URI，自行管理路径数据、历史记录和路由。

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 共用一套条目、事件和分隔符契约。每个语言包提供自己的颜色与间距。控件通过前景、背景和图标反馈导航能力，末项表示当前位置。具体取值职责见 [Token 设计](token.md)。

## 3. API 与契约模型

| 场景 | 用法 |
| --- | --- |
| 静态路径 | 在 `Items` 中直接声明 `BreadcrumbItem`，设置内容、图标与导航目标。纯图标项应提供可访问名称。 |
| 数据路径 | 将 `ItemsSource` 绑定到集合。普通对象按内容显示，`IBreadcrumbItemData` 可以另外提供图标、导航目标、分隔内容和模板。`BreadcrumbItemData` 是该接口的默认实现。 |
| 条目模板 | `ItemTemplate` 接收原始数据对象。直接条目自己的 `ContentTemplate` 优先。 |
| 分隔符 | `Separator` 默认是 `/`，`SeparatorTemplate` 默认为空。逐项设置作用于该项之后的间隙，两者可独立覆盖。 |
| 导航 | `NavigateContext` 传递业务目标，`NavigateUri` 指定系统启动目标。`NavigateRequest` 的参数通过 `BreadcrumbItem` 提供被激活的条目。 |

直接条目可以单独指定模板，也可以跟随父级。条目自己的 `ContentTemplate` 非空时，由原生呈现器处理该模板，即使类型不匹配也不再尝试父级模板。未设置、显式设置为 `null` 或绑定返回 `null` 时，匹配当前内容的父级 `ItemTemplate` 生效。控件、空内容和纯图标条目跳过这一步。如果没有选中模板，保留框架的资源模板查找与默认呈现。

```xml
<atom:Breadcrumb ItemTemplate="{StaticResource PathTemplate}">
    <atom:BreadcrumbItem Content="首页" ContentTemplate="{StaticResource HomeTemplate}" />
    <atom:BreadcrumbItem Content="项目" ContentTemplate="{Binding ProjectTemplate}" />
    <atom:BreadcrumbItem><TextBlock Text="配置" /></atom:BreadcrumbItem>
</atom:Breadcrumb>
```

示例中的 `ProjectTemplate` 返回空值时，“项目”使用匹配字符串的 `PathTemplate`。最后一项直接显示传入的文字控件。

数据对象上的空分隔值使用父级配置。直接条目显式设置空值会清空分隔内容或模板，清除本地值后重新使用默认配置。没有后继的条目不显示分隔符。

## 4. 行为与状态模型

条目沿用按钮的鼠标、键盘和命令语义。禁用条目不响应输入。存在任一导航目标时，激活条目先执行按钮点击流程，随后由仍拥有该项的 Breadcrumb 发出一次 `NavigateRequest`。事件不提供取消参数。URI 启动前再次核对条目归属与目标。没有导航目标时只执行按钮逻辑。

`:has-icon` 表示存在图标，`:is-last` 标识末项。更新集合或重新生成容器时，位置状态随实际顺序变化。末项如果有导航目标，仍表现为链接。

## 5. 视觉与主题模型

根控件默认横向拉伸，继承的 `Background`、`BorderBrush`、`BorderThickness`、`CornerRadius` 和 `Padding` 控制根框。条目主题按是否有图标选择内容结构。链接颜色直接作用在内容呈现器上，条目级前景定制不替换链接颜色。分隔符独立于按钮命中范围。

## 6. 控件家族或集成关系

`Breadcrumb` 继承 `ItemsControl`，`BreadcrumbItem` 继承 Avalonia 的 `Button`。集合通知驱动条目增删、移动、替换和重置。数据对象的普通 CLR 属性由容器准备流程读取，应用需要动态更新时可替换数据项或使用模板绑定。

## 7. 兼容性不变量

空路径不产生分隔符。非空路径只有一个末项，相邻项之间恰好一个分隔符。重用直接条目时保留条目本身的配置，释放旧父级提供的默认值。自定义样式使用根样式与生成的 `BreadcrumbItemStyle`、`BreadcrumbSeparatorStyle`。详见[语义部件契约](semantic-part.md)。

## 8. 专项模型

`IsMotionEnabled` 默认读取主题的 `EnableMotion`。初次模板应用与重新挂载时抑制初始化过渡，后续颜色变化使用当前作用域的过渡时长。显式设置的动效开关在不同设计语言下含义相同。

## 9. 文档导航与验证策略

在 Gallery 的 Navigation → Breadcrumb 页面检查基础路径、图标、带参导航、全局分隔符、逐项分隔符、数据模板和语义样式，并核对语义预览。切换设计语言、外观和密度后复核条目位置、链接输入及样式生效情况。内部流程见[实现原理](implementation.md)，历史变化见[控件变更记录](changelog.md)。

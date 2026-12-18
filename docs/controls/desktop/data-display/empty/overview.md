# Empty 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.Empty` 用插画、描述和可选的操作区表达空状态。它位于 `AtomUI.Desktop.Controls` 包，继承
`AtomUI.Controls.Commons.AbstractEmpty`。业务页面或列表宿主决定何时显示空状态，并负责加载、重试和数据更新。

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 共用模板与属性语义。每种语言按当前样式、明暗和密度提供尺寸与间距。
预设插画使用当前 Empty 作用域的颜色。自定义图片保留调用方提供的内容和配色。

## 3. API 与契约模型

| 用途 | 属性与默认行为 |
| --- | --- |
| 插画 | 桌面默认 `PresetImage=Default`，可选 `Simple`。显式设为 `null` 可去掉插画。 |
| SVG | `SvgPath` 接受资源或文件路径，`SvgMarkup` 接受内联 SVG 字符串。 |
| 自定义图片 | `Image` 接受控件或数据，`ImageTemplate` 指定数据模板。 |
| 标题 | `Title` 和 `TitleTemplate` 均默认为 `null`，供自定义模板和派生控件使用。桌面默认模板不显示标题。 |
| 描述 | `Description` 默认显示本地化的无数据文案。可传入字符串、控件或数据。`IsDescriptionVisible` 默认为 `true`。 |
| 后续操作 | `Footer` 默认为 `null`，可放置按钮或其他内容。`FooterTemplate` 指定数据模板。 |
| 尺寸与边框 | 桌面默认 `SizeType=Middle`，也支持 `Large` 和 `Small`。`StrokeDashArray` 控制边框虚线，空集合或 `null` 表示实线。 |

`PresetEmptyImage` 位于 `AtomUI.Controls`。图片输入的优先级见[图片来源模型](#81-图片来源模型)。
控件没有专属事件、命令或公开伪类。自定义模板通过 `PART_SvgImage` 接入 SVG 渲染。

## 4. 行为与状态模型

```xml
<StackPanel xmlns="https://github.com/avaloniaui"
            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
            xmlns:atom="https://atomui.net">
    <atom:Empty />
    <atom:Empty PresetImage="Simple" SizeType="Small" />
    <atom:Empty PresetImage="{x:Null}" Description="No matching projects" />
    <atom:Empty Description="No projects yet">
        <atom:Empty.Footer>
            <atom:Button Content="Create project" ButtonType="Primary" />
        </atom:Empty.Footer>
    </atom:Empty>
</StackPanel>
```

清除本地属性值会重新应用当前样式或默认值。例如 `ClearValue(Empty.PresetImageProperty)` 恢复预设；
`PresetImage = null` 明确关闭预设。切换来源时可保留其他输入。

## 5. 视觉与主题模型

默认模板按插画、描述、页脚的顺序纵向居中排列。描述可换行。没有插画时去掉描述的默认上边距。
根控件通过 `Background`、`BorderBrush`、`BorderThickness`、`CornerRadius`、`Padding` 和 `StrokeDashArray` 定制外框。
`image`、`description`、`footer` 使用[专用语义样式](semantic-part.md)。尺寸和间距见 [Empty Token](token.md)。

## 6. 控件家族或集成关系

ListBox、ListView、TreeView、CascaderView 和 ComboBox 默认使用小号 Simple；DataGrid 使用中号 Simple。
宿主管理筛选结果、可见性、空态替换与弹层。Empty 只呈现当前内容。独立 Mobile 包也派生自共享基类，桌面默认值仅在桌面类型上注册。

## 7. 兼容性不变量

同一实例离开再挂回时读取最新的来源与资源。同一模板内切换图片不替换呈现节点。
更换模板后旧节点停止接收更新。应用样式可以覆盖默认尺寸和间距。变更与迁移见[控件变更记录](changelog.md)。

## 8. 专项模型

### 8.1 图片来源模型

`IsImageVisible` 默认为 true。设为 false 可隐藏整个图片区域，保留输入和绑定，恢复后解析最新值。依次选取非空 `Image`、非空白 `SvgMarkup`、非空白 `SvgPath`、非空 `PresetImage`。清空高优先级输入会恢复下一个可用来源。仅设置 `ImageTemplate` 不显示图片。只有当前生效的 SVG 来源会被加载，文件缺失或标记错误由渲染器报告。
预设所需资源暂缺时保留上一次的 SVG，恢复后重新着色；所有来源明确清空时立即收起图片区域。

### 8.2 描述与 Footer 模型

未设置描述时，主题提供随界面语言更新的文案。null、空串和纯空白默认不占空间。`IsDescriptionSpaceReserved=true` 时为这些值保留一行，换行数量不影响占位高度。`IsDescriptionVisible=false` 始终收起说明及其间距。隐藏描述不影响页脚。只有 `Footer` 非空时才呈现页脚，按钮自行处理焦点、键盘和指针事件。

## 9. 文档导航与验证策略

[实现原理](implementation.md)说明状态转换和订阅释放。[语义部件](semantic-part.md)说明样式命中和数量。
[Token 设计](token.md)说明尺寸、间距、配色及覆盖范围。
[Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Empty/Views/EmptyShowCase.axaml)
覆盖默认显示、三档尺寸、自定义 SVG、无描述、纯文字和语义定制。验收还应覆盖四种图片来源切换、主题切换、宿主空态、重套模板及回收。

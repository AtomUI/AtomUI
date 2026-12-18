# Carousel 语义部件

默认主题公开以下稳定区域。所有声明均为单个部件。导航开关只改变按钮的显示状态。
分页位置改变时，分页区域及其内部指示点一起旋转。

| 路径 | 合约类型 | 类选择器 | 专用样式 |
| --- | --- | --- | --- |
| root | Carousel | 宿主自身 | 普通 Carousel Style |
| viewport | Border | `.semantic-viewport` | CarouselViewportStyle |
| previousButton | CarouselNavButton | `.semantic-previous-button` | CarouselPreviousButtonStyle |
| nextButton | CarouselNavButton | `.semantic-next-button` | CarouselNextButtonStyle |
| pagination | LayoutTransformControl | `.semantic-pagination` | CarouselPaginationStyle |

应用在宿主 Style 下嵌套生成的专用样式。下面的定制只改变指定轮播的视口圆角和前进箭头。

```xml
<Style Selector="atom|Carousel.featured">
    <atom:CarouselViewportStyle x:SetterTargetType="Border">
        <Setter Property="CornerRadius" Value="16" />
    </atom:CarouselViewportStyle>
    <atom:CarouselNextButtonStyle x:SetterTargetType="atom:CarouselNavButton">
        <Setter Property="IconWidth" Value="22" />
        <Setter Property="IconHeight" Value="22" />
    </atom:CarouselNextButtonStyle>
</Style>
```

分页样式作用于整条指示区。单个指示点宽度、间距和箭头基础尺寸由[控件 Token](token.md)定义。
页面内容通过 `CarouselPage` 或 `ItemTemplate` 提供。自定义完整模板时需自行保留各区域标记及选择路径。

验收时核对每个专用样式命中的类型、数量和 Setter 实际值，并检查垂直布局、重套模板与运行时切换主题。


完整模板可声明命名为 `PART_PreviousButton` 和 `PART_NextButton` 的导航按钮。默认主题提供图标、自动化名称、方向、边距和显隐，模板本地值可替换图标。只读 `IsPreviousButtonVisible` 和 `IsNextButtonVisible` 包含导航开关，供模板或外部界面绑定。

使用空的 `LayoutTransformControl` 并命名为 `PART_PaginationHost` 可复用内置分页。已指定的子控件保留，省略宿主时不创建分页。自定义模板沿用 `semantic-previous-button`、`semantic-next-button`、`semantic-pagination` 与 `semantic-viewport` 标记以支持相应专用样式。

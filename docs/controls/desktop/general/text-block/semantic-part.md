# TextBlock 语义部件契约

## 1. 结构与数量

| Owner | Part | 目标 | 数量 | Route |
| --- | --- | --- | --- | --- |
| TextBlock、HighlightableTextBlock、SelectableTextBlock、HyperLinkTextBlock | root | 对应控件实例 | 每实例 1 个 | 直接设置控件样式 |
| HyperLinkTextBlock | text | AtomUI.Desktop.Controls.TextBlock | 默认模板 1 个 | `/template/ .semantic-text` |

普通、高亮和可选文本的根即绘制目标。没有独立的选区或命中范围视觉元素。根使用控件自身的样式。
链接的 PART_Text 负责默认字符串和排版，模板内容由独立的 PART_ContentPresenter 呈现，模板声明 semantic-text 标记。正文与根在同一视觉树。

## 2. 定制入口

```xml
<Style Selector="atom|HyperLinkTextBlock.emphasis">
    <atom:HyperLinkTextBlockTextStyle x:SetterTargetType="atom:TextBlock">
        <Setter Property="TextDecorations" Value="Underline" />
    </atom:HyperLinkTextBlockTextStyle>
</Style>
```

链接命令、禁用状态及焦点属于根。状态配色由[主题](token.md)提供。
替换链接模板要保留正文角色和路由。验证专用 Setter 命中目标，不影响相邻链接或模板外的普通文本。

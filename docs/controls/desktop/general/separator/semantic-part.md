# Separator Semantic Part 契约

本文档定义 Separator 家族公开的 Semantic Part、选择器、类型约束、数量语义和定制边界。Separator 的整体设计见
[Separator 桌面版架构设计](overview.md)，真实模板与生命周期见 [Separator 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

Separator 主控件公开 `root`、`rail` 与 `content` 三个职责区域，与上游稳定 Semantic DOM（`root` / `rail` /
`content`）对齐。`rail` 对应连接线（背景条）区域，由模板中的 `SeparatorRail` 节点承载；`content` 对应带标题分隔线中的文本区域。

`VerticalSeparator` 是 `Separator` 的便捷子类，仅覆盖 `Orientation` 默认值并通过 `StyleKeyOverride` 复用
`SeparatorTheme`，不持有独立 descriptor，其 Semantic Part 契约与 `Separator` 完全一致。

| Part | Selector | ContractType | Cardinality | Customization | CrossVisualRoot | RuntimeCreated |
| --- | --- | --- | --- | --- | --- | --- |
| `root` | owner | `Separator` | `Single` | `Root` | `false` | `false` |
| `rail` | `.semantic-rail` | `SeparatorRail` | `Multiple` | `Selector` | `false` | `false` |
| `content` | `.semantic-content` | `TextBlock` | `Single` | `Selector` | `false` | `false` |

`root` 是控件自身，承载方向、尺寸、线型、标题位置等 public API、主题入口和状态归一，不声明 `.semantic-root`
marker。`rail` 是模板中的连接线节点 `PART_RailStart` / `PART_RailEnd`，以 `Multiple` 基数表示带标题水平分隔线的
左右两段；无标题水平分隔线只保留一段可见 rail，垂直分隔线只保留一段可见 rail，另一段尺寸归零，仍能被专用样式命中。`content` 是模板文本节点 `PART_Title`，承载 `Title` 文本内容，对应公共 API
`Title` / `TitleColor` / `TitlePosition` / `IsPlain`。

## 2. Selector 用法

应用侧只使用 owner-scoped selector 和生成的 Style 类型，不复制 `/template/` 路径：

```xml
<Style Selector="atom|Separator.semantic-style-demo">
    <atom:SeparatorRailStyle x:SetterTargetType="atomc:SeparatorRail">
        <Setter Property="LineColor" Value="#7cb305" />
    </atom:SeparatorRailStyle>
    <atom:SeparatorContentStyle x:SetterTargetType="atom:TextBlock">
        <Setter Property="FontStyle" Value="Italic" />
    </atom:SeparatorContentStyle>
</Style>
```

其中 `atom` 映射 `https://atomui.net`，`atomc` 映射 `https://atomui.net/common-controls`（`SeparatorRail` 所在
命名空间 `AtomUI.Controls.Commons`）。

Semantic Style 只覆盖 `rail` 连接线节点与 `content` 文本节点的视觉属性，不改变 `Orientation`、`Variant`、
`SizeType` 分支、标题 position 计算或分隔线绘制路径。连接线的颜色、宽度和线型既可通过 `SeparatorRailStyle`
以 Semantic Style 定制，也仍可通过 `LineColor`、`LineWidth`、`Variant` 公共 API 设置。

## 3. 模板与状态边界

桌面模板的内部面板按起始线段、标题、结束线段的顺序排列节点。两个线段静态声明
`Classes.semantic-rail="True"`，标题静态声明 `Classes.semantic-content="True"`。
尺寸归零和可见性变化都保留标记与节点数量。

- 有标题的水平线按 `TitlePosition` 分配两段线。`IsTitleEdgeLineVisible="False"` 使靠边标题近侧线段归零，保留 `TitleEdgeDistance`。
  RTL 下起始线段位于物理右侧，标题位置仍按物理边解释。
- 无标题的水平线用起始线段贯穿可用宽度。竖线用起始线段承载上下内缩后的高度。
  两种情况下均隐藏标题，并将结束线段归零。
- 重套模板后，新模板重新提供上述语义区域。组合结构与计算规则见[实现原理](implementation.md)。

## 4. 尺寸与布局基线

标题的字号和字重由 `IsPlain` 与当前[主题取值](token.md)决定。
`SeparatorContentStyle` 可在同一文字节点上设置字号、字重、字体样式和前景色。
`SeparatorRailStyle` 的线色、线宽和线型分别作用于两个线段。若某个变体需要单独改变线色，
请在该变体中使用专用线段样式覆盖通用线段样式。

水平外距由 `SizeType` 控制，只有带标题的大号使用专属外距。`Custom` 允许宿主接管外距。
竖线忽略水平尺寸档，按 `TopInset` 和 `BottomInset` 独立决定内缩。

## 5. 验证不变量

- `Separator` descriptor 包含 `root/rail/content`；`rail` 为 `Multiple` 静态 marker target，`content` 为单个
  静态 marker target。
- `VerticalSeparator` 不持有独立 descriptor，复用 `Separator` 的 `SeparatorTheme` 与契约。
- Desktop 叶子 Separator 主题（`SeparatorTheme.axaml`）声明静态 `Classes.semantic-rail="True"` 与
  `Classes.semantic-content="True"`，不使用 Binding 或 `False` marker。
- 默认主题不消费 `.semantic-*` selector；Semantic Part 只增加静态 class、descriptor 和生成 Style。
- `rail` 与上游 `rail` 语义对齐；连接线定制可走 Semantic Style 或
  `LineColor` / `LineWidth` / `Variant` 公共 API。
- Gallery 语义预览延迟创建。示例应验证专用样式实际命中两段线和文字，且不影响作用域外实例。

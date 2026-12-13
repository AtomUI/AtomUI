# Space Semantic Part 契约

本文档定义 `Space` 对应用公开的 Semantic Part、Selector、类型约束、数量语义和定制边界。`Space` 的整体设计见
[Space 桌面版架构设计](overview.md)，实现与生命周期见 [Space 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

`Space` 的公开语义结构与 Ant Design 6 的 Semantic DOM 结构对齐：`root`、`item`、`separator`。其中 `root` 是隐式
owner，`item` 表示每个直接子项，`separator` 表示位于子项之间的分隔元素。

## 1. Semantic Parts

| Part | AtomUI 节点 | Selector | ContractType | Cardinality | Customization | CrossVisualRoot | RuntimeCreated |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `root` | `Space` owner | owner | `Space` | `Single` | `Root` | `false` | `false` |
| `item` | 直接子项 | `> .semantic-item` | `Control` | `Multiple` | `Selector` | `false` | `true` |
| `separator` | 直接分隔项 | `> .semantic-separator` | `Control` | `Multiple` | `Selector` | `false` | `true` |

## 2. Part 说明

- `root` 是 `Space` 本身，承载背景、边框和内边距，没有独立标记或生成的根样式类型。
- `item` 是 `Children` 中的直接业务项。可设置透明度，或在明确控件类型后设置内边距、背景等属性。
  具有布局影响的设置会改变换行位置。
- `separator` 是 `SplitTemplate` 创建的控件根。可按模板实际类型设置前景、字重或尺寸。
  语义选择器不跨入业务项或分隔控件的内部模板。

## 3. Selector 用法

应用侧使用 owner-scoped selector 和生成的 Style 类型，不手写 `/template/` 路径：

```xml
<Style Selector="atom|Space.semantic-demo">
    <atom:SpaceItemStyle x:SetterTargetType="Control">
        <Setter Property="Opacity" Value="0.85" />
    </atom:SpaceItemStyle>
    <atom:SpaceSeparatorStyle x:SetterTargetType="Control">
        <Setter Property="Opacity" Value="0.5" />
    </atom:SpaceSeparatorStyle>
</Style>
```

`SpaceItemStyle` 和 `SpaceSeparatorStyle` 位于 `AtomUI.Theme.Styling` 命名空间，由语义生成器根据 `Space.SemanticParts.cs`
生成。`ContractType` 只给出 Setter 所需的最低稳定类型，不参与 selector 匹配；如果分隔符模板是更具体的 control，应用
可以在自己的样式里把 `x:SetterTargetType` 收窄到更具体的公开类型。

## 4. 状态与数量语义

每个业务子项都有一个 `item` 标记。`SplitTemplate` 为空时没有分隔控件。模板成功应用后有
`max(0, Children.Count - 1)` 个 `separator` 标记。业务项和分隔控件是直接子节点，隐藏和换行不会改变标记数。

只有同一行相邻可见项之间的分隔符参与排列。首个可见项之前、隐藏项之前和换行位置的分隔符不绘制。
例如三个业务项单行排列时有两个分隔符，隐藏中间项后仍有两个模板实例，但只显示一个。
调整容器宽度后可再次显示同一实例。替换或清空模板只更新间隙，不替换业务项。

## 5. 定制边界

`root` 的定制直接作用于 `Space` owner 自身。`Space` 作为 `Control` 派生类没有 Avalonia 的 `Background` / `Border*` /
`Padding` 基础属性，因此 `Space` 注册了自身的 root frame 样式属性，用于对齐 Ant Design 对 root 的边框、背景与内边距
定制（对应 antd `styles.root` 的 `borderWidth`、`borderStyle`、`backgroundColor`、`borderColor`、`padding`）：

| 属性 | 类型 | 作用 |
| --- | --- | --- |
| `Background` | `IBrush?` | root 背景填充。 |
| `BorderBrush` | `IBrush?` | root 边框画笔。 |
| `BorderThickness` | `Thickness` | root 边框厚度。 |
| `CornerRadius` | `CornerRadius` | root 圆角。 |
| `Padding` | `Thickness` | root 内边距。 |
| `BorderDashArray` | `IReadOnlyList<double>?` | root 边框虚线阵列，与 `BorderThickness` 配合表达虚线边框。 |
| `BorderDashOffset` | `double` | root 边框虚线偏移。 |

边界约定：

- `SpaceTheme.axaml` 提供间距 Setter。根外观由 `Space.Render` 绘制，语义标记由运行时投影维护。
- `Padding + BorderThickness` 构成 frame inset：`MeasureOverride` 先用 inset 收缩测量约束，`ArrangeOverride` 再用 inset
  收缩排布区域。内容的自然尺寸加上这部分内缩量得到测量请求。关闭换行或单项超宽时仍允许溢出。
- 这些属性只影响 root 外观与布局边界，不改变 `item` / `separator` 的语义契约；`item` / `separator` 的样式仍通过
  `SpaceItemStyle` / `SpaceSeparatorStyle` 表达。

## 6. 兼容性与验证

- `Space` descriptor 公开 `root`、`item`、`separator`，其中 `item` 和 `separator` 都是 `Multiple`。
- `root` 仍然是隐式 owner，不存在 `.semantic-root` marker。
- 内置代码和主题文件不使用 `Classes.semantic-*="True"` 静态 marker。
- 运行时 marker 数量与实际 children / separators 数量一致。
- `SplitTemplate` 的设置顺序不会改变最终语义：先加 children 再设 `SplitTemplate`，或先设 `SplitTemplate` 再加 children，结果都应稳定。
- root frame 属性只参与 root 外观与 frame inset 布局，不改变 `item` / `separator` 的语义契约。
- 控件临时验收覆盖语义部件和 root frame 外观与布局。

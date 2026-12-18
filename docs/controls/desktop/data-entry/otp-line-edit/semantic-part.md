# OtpLineEdit Semantic Part 契约

本页与 [控件概览](overview.md)、[实现原理](implementation.md) 和 [Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md) 配套。各设计语言共享同一组语义部件。

## 1. Semantic Parts

### 1.1 `OtpLineEdit`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `OtpLineEdit` |
| Part | `root` |
| Selector | `OtpLineEdit` |
| SelectorRoute | 不适用 |
| Style Type | 不适用 |
| ContractType | `OtpLineEdit` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 根控件 |
| 职责 | 承载逻辑值、焦点、校验及整组布局 |
| 相关 API | Text、Length、SizeType、StyleVariant |
| 相关 Token | CellGap、JoinCells |
| 稳定性 | 自 6.2.0 起稳定 |

#### `cellList`

| 字段 | 值 |
| --- | --- |
| Owner | `OtpLineEdit` |
| Part | `cellList` |
| Selector | `.semantic-cell-list` |
| SelectorRoute | `/template/ .semantic-cell-list` |
| Style Type | `OtpLineEditCellListStyle` |
| ContractType | `ItemsControl` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | PART_CellsHost |
| 职责 | 排列所有字符格与分隔区 |
| 相关 API | Length、Separator |
| 相关 Token | CellGap、JoinCells |
| 稳定性 | 自 6.2.0 起稳定 |

#### `cell`

| 字段 | 值 |
| --- | --- |
| Owner | `OtpLineEdit` |
| Part | `cell` |
| Selector | `.semantic-cell` |
| SelectorRoute | `/template/ .semantic-cell-list >> .semantic-scope-cell > .semantic-cell` |
| Style Type | `OtpLineEditCellStyle` |
| ContractType | `ContentControl` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 字符格 |
| 职责 | 显示字符、占位符、边框与编辑位置 |
| 相关 API | CellWidth、CellBorderBrush、CellTemplate、Status、IsMasked |
| 相关 Token | CellWidth、CellWidthSM、CellWidthLG、ControlHeight |
| 稳定性 | 自 6.2.0 起稳定 |

`OtpLineEditCellStyle.CellIndex` 不设置时匹配所有格子，设置后仅匹配从零开始的逻辑位置。切换到 RTL 时仍跟随同一字符。
`CellTemplate` 的只读上下文提供 `CellIndex`、`VisualIndex`、`DisplayText`、`PlaceholderText`、`IsActive` 和 `IsInputTarget`。掩码打开时 `DisplayText` 仅提供掩码。外框、光标和分隔符仍由控件维护。

#### `separator`

| 字段 | 值 |
| --- | --- |
| Owner | `OtpLineEdit` |
| Part | `separator` |
| Selector | `.semantic-separator` |
| SelectorRoute | `/template/ .semantic-cell-list >> .semantic-scope-cell > .semantic-separator` |
| Style Type | `OtpLineEditSeparatorStyle` |
| ContractType | `Border` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 分隔符外框 |
| 职责 | 承载格间分隔内容 |
| 相关 API | Separator、SeparatorTemplate |
| 相关 Token | CellGap |
| 稳定性 | 自 6.2.0 起稳定 |

## 2. 部件说明

- `root` 接受整组宽高、对齐和透明度。根背景不覆盖格子背景。
- `cellList` 表示完整列表。设置外边距时给首尾焦点轮廓留出空间，列表之外的清除按钮和表单反馈不属于此区域。
- `cell` 可以定制边框和文字。先决定尺寸档，调整格宽优先使用 `CellWidth`。字符、光标和连排接缝是格子内部实现。
- `separator` 适合定制外框和透明度，分隔内容本身由 `SeparatorTemplate` 提供。增加内边距会改变整组期望宽度。

## 3. Selector 用法

在应用样式中嵌套生成的专用 Style。列表和每项作用域之间存在运行时容器，生成器按上表的完整路径匹配。

```xml
<Style Selector="atom|OtpLineEdit.verify">
    <Setter Property="SizeType" Value="Middle" />
    <atom:OtpLineEditCellListStyle x:SetterTargetType="ItemsControl">
        <Setter Property="Opacity" Value="0.92" />
    </atom:OtpLineEditCellListStyle>
    <atom:OtpLineEditCellStyle x:SetterTargetType="ContentControl">
        <Setter Property="BorderBrush" Value="#6E8CFB" />
    </atom:OtpLineEditCellStyle>
    <atom:OtpLineEditCellStyle CellIndex="1" x:SetterTargetType="ContentControl">
        <Setter Property="Opacity" Value="0.8" />
    </atom:OtpLineEditCellStyle>
    <atom:OtpLineEditSeparatorStyle x:SetterTargetType="Border">
        <Setter Property="Opacity" Value="0.91" />
    </atom:OtpLineEditSeparatorStyle>
</Style>
```

## 4. 状态与数量语义

根和列表各一处。默认模板按长度创建相同数量的字符格和分隔区。显式提供分隔符后，只有末格之前的分隔区可见。焦点、只读、错误、警告和禁用不改变节点数量。

## 5. 定制边界

专用 Style 作用于真实部件。应用不依赖内部呈现器类型、布局面板或模板名称。设置固定画刷会覆盖对应状态色，需要检查校验视觉和明暗主题对比度。连排主题下应同时检查首尾圆角、单线接缝及活动格的层级。

## 6. 兼容性与验证

模板替换应保留标记、作用域、类型、数量与路径。删除、改名、收窄类型或改变数量均影响公共契约。验证时在真实 AXAML 里声明专用 Style，检查各格及分隔区的有效值，并在切换长度、分隔符和设计语言后复核。

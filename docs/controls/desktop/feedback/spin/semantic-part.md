# Spin Semantic Part 契约

本文档定义 Spin 家族公开的 Semantic Part、选择器、类型约束、数量语义和定制边界。Spin 的整体设计见
[Spin 桌面版架构设计](overview.md)，真实模板与生命周期见 [Spin 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

`Spin` 和 `SpinIndicator` 分别提供自己的根与模板部件。下列选择器相对各自的 owner 解析。

### `Spin`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `Spin` |
| Part | `root` |
| Selector | `owner` |
| SelectorRoute | 不适用 |
| ContractType | `Spin` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 控件本身 |
| 职责 | 承载内容与加载反馈 |
| 相关 API | IsSpinning、SizeType |
| 相关 Token | EnableMotion |
| 稳定性 | 自 6.2.0 起稳定 |

#### `container`

| 字段 | 值 |
| --- | --- |
| Owner | `Spin` |
| Part | `container` |
| Selector | `.semantic-container` |
| SelectorRoute | `/template/ .semantic-container` |
| ContractType | `ContentPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 内容呈现器 |
| 职责 | 承载加载时变暗或模糊的内容 |
| 相关 API | Content、ContentTemplate、IsMaskBlurEnabled |
| 相关 Token | StateTransitionDuration |
| 稳定性 | 自 6.2.0 起稳定 |

#### `mask`

| 字段 | 值 |
| --- | --- |
| Owner | `Spin` |
| Part | `mask` |
| Selector | `.semantic-mask` |
| SelectorRoute | `/template/ .semantic-mask` |
| ContractType | `Border` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 遮罩背景 |
| 职责 | 覆盖内容并参与指针命中 |
| 相关 API | IsSpinning、IsMaskBackgroundEnabled |
| 相关 Token | ColorBgMask |
| 稳定性 | 自 6.2.0 起稳定 |

#### `section`

| 字段 | 值 |
| --- | --- |
| Owner | `Spin` |
| Part | `section` |
| Selector | `.semantic-section` |
| SelectorRoute | `/template/ .semantic-section` |
| ContractType | `StackPanel` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 居中的垂直布局 |
| 职责 | 排列指示器与提示 |
| 相关 API | IsSpinning、IsTipVisible |
| 相关 Token | SpacingXXS |
| 稳定性 | 自 6.2.0 起稳定 |

#### `indicator`

| 字段 | 值 |
| --- | --- |
| Owner | `Spin` |
| Part | `indicator` |
| Selector | `.semantic-indicator` |
| SelectorRoute | `/template/ .semantic-indicator` |
| ContractType | `SpinIndicator` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 内嵌指示器 |
| 职责 | 显示当前加载图形 |
| 相关 API | SizeType、CustomIndicator、MotionDuration |
| 相关 Token | IndicatorSize、DotSize、IndicatorDuration 及尺寸变体 |
| 稳定性 | 自 6.2.0 起稳定 |

#### `description`

| 字段 | 值 |
| --- | --- |
| Owner | `Spin` |
| Part | `description` |
| Selector | `.semantic-description` |
| SelectorRoute | `/template/ .semantic-description` |
| ContractType | `TextBlock` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 提示文本 |
| 职责 | 显示指示器下方的提示 |
| 相关 API | Tip、IsTipVisible |
| 相关 Token | ColorPrimary |
| 稳定性 | 自 6.2.0 起稳定 |

### `SpinIndicator`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `SpinIndicator` |
| Part | `root` |
| Selector | `owner` |
| SelectorRoute | 不适用 |
| ContractType | `SpinIndicator` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 独立或内嵌的指示器 |
| 职责 | 提供尺寸及动画入口 |
| 相关 API | SizeType、IndicatorSize、DotSize、AnimationMode |
| 相关 Token | IndicatorSize、DotSize、IndicatorDuration 及尺寸变体 |
| 稳定性 | 自 6.2.0 起稳定 |

#### `content`

| 字段 | 值 |
| --- | --- |
| Owner | `SpinIndicator` |
| Part | `content` |
| Selector | `.semantic-content` |
| SelectorRoute | `/template/ .semantic-content` |
| ContractType | `Control` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 四点面板和自定义内容呈现器 |
| 职责 | 为两种加载图形提供同一入口 |
| 相关 API | CustomIndicator、CustomIndicatorTemplate、IndicatorSize |
| 相关 Token | IndicatorSize 及尺寸变体 |
| 稳定性 | 自 6.2.0 起稳定 |

## 2. 部件说明

- `Spin.root` 设置整体对齐及尺寸。嵌入列表时检查内容的可用区域。
- `Spin.container` 使用 `SpinContainerStyle` 定制内边距。保留主题的透明度和模糊效果，检查内容与遮罩边界。
- `Spin.mask` 使用 `SpinMaskStyle` 定制圆角或背景。透明时仍需参与命中。
- `Spin.section` 使用 `SpinSectionStyle` 设置间距。检查提示隐藏后无额外间隙，显示后整体仍居中。
- `Spin.indicator` 使用 `SpinIndicatorStyle` 设置 `DotBgBrush`。该部件的边界止于子控件本身。
- `Spin.description` 使用 `SpinDescriptionStyle` 定制字号或前景。检查长提示在宿主约束内的布局。
- `SpinIndicator.root` 在控件上设置尺寸与动画属性。使用 `Custom` 时分别核对未指定尺寸的回落值。
- `SpinIndicator.content` 使用 `SpinIndicatorContentStyle` 对两者设置相同的外边距。切换时核对边界与旋转中心。

## 3. Selector 用法

使用生成的专用 Style，类型上下文由 `x:SetterTargetType` 指定。

```xml
<Style Selector="atom|Spin.semantic-style-demo">
    <atom:SpinSectionStyle x:SetterTargetType="StackPanel">
        <Setter Property="Spacing" Value="12" />
    </atom:SpinSectionStyle>
    <atom:SpinIndicatorStyle x:SetterTargetType="atom:SpinIndicator">
        <Setter Property="DotBgBrush" Value="#00d4ff" />
    </atom:SpinIndicatorStyle>
    <atom:SpinDescriptionStyle x:SetterTargetType="TextBlock">
        <Setter Property="FontSize" Value="14" />
    </atom:SpinDescriptionStyle>
</Style>
```

## 4. 状态与数量语义

两个根均不附加 `.semantic-root`。`IsSpinning` 控制遮罩组和内嵌指示器的可见性，
`IsTipVisible` 控制文字。切换这些状态不增删模板部件。
`SpinIndicator.content` 的两个节点始终带有标记。`CustomIndicator` 非空时显示自定义呈现器，
其余情况显示四点。专用样式同时命中两者，预览只高亮当前可见节点。

## 5. 定制边界

四个圆点、合成动画、用户内容子树和内部名称不单独公开。替换模板需维持上述标记、类型和数量。
`Spin` 仅公开内嵌指示器，操作其内容区域请使用 `SpinIndicator` 的专用样式。

## 6. 兼容性与验证

重命名部件、变更路由、收窄类型或改变数量会影响应用样式。换模板后检查新目标命中及旧目标释放。
Gallery 的示例与语义预览分别验证可见结果和两套描述符。四档尺寸均需检查提示、遮罩、排列和裁剪。

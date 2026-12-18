# ScrollBar Semantic Part 契约

`ScrollBar` 为独立滚动条与 Viewer 模板内的两轴提供相同样式。参见[架构设计](overview.md)、
[实现原理](implementation.md)及[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

### 1.1 `ScrollBar`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `ScrollBar` |
| Part | `root` |
| Selector | 滚动条自身 |
| SelectorRoute | 不适用 |
| Style Type | 不适用 |
| ContractType | `ScrollBar` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 滚动条本身 |
| 职责 | 确定方向与滚动范围 |
| 相关 API | Orientation、AllowAutoHide、ShowDelay、HideDelay |
| 相关 Token | EnableMotion |
| 稳定性 | stable since 6.4.0 |

#### `track`

| 字段 | 值 |
| --- | --- |
| Owner | `ScrollBar` |
| Part | `track` |
| Selector | `.semantic-track` |
| SelectorRoute | `/template/ .semantic-track` |
| Style Type | `ScrollBarTrackStyle` |
| ContractType | `Border` |
| Cardinality | `Optional` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 轨道背景 Border |
| 职责 | 绘制滑块和翻页区域下方的背景 |
| 相关 API | Orientation |
| 相关 Token | ScrollBarContentHPadding、ScrollBarContentVPadding |
| 稳定性 | stable since 6.4.0 |

#### `thumb`

| 字段 | 值 |
| --- | --- |
| Owner | `ScrollBar` |
| Part | `thumb` |
| Selector | `.semantic-thumb` |
| SelectorRoute | `/template/ .semantic-thumb` |
| Style Type | `ScrollBarThumbStyle` |
| ContractType | `ScrollBarThumb` |
| Cardinality | `Optional` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 滑块控件 |
| 职责 | 显示位置与可见比例，接收拖动 |
| 相关 API | IsLiteMode、IsMotionEnabled、Orientation |
| 相关 Token | ThumbBg、ThumbHoverBg、ThumbActiveBg、ThumbCornerRadius、LiteModeThumbThickness、NormalModeThumbThickness |
| 稳定性 | stable since 6.4.0 |

## 2. Part 说明

- `root` 直接使用普通样式。可在这里指定展开和收起时间、按方向筛选实例。
- `track` 对应承载 `Track` 的外层背景。为其设置 `Background` 可绘制整条轨道。范围计算、
  拖动和翻页分别由内部 `Track`、滑块和两个透明按钮处理。更改边距会影响可用行程。
- `thumb` 对应可拖动的滑块本身。设置 `CornerRadius` 不改变其命中区域。
  直接覆盖宽度或高度可能妨碍 Lite 模式的粗细切换，需分别检查两种方向的测量、裁剪与命中。

## 3. Selector 用法

在页面的 Styles 中声明以下样式，使用 `xmlns:atom="https://atomui.net"`。
限定到 `orders` 的模板后，该 Viewer 的两轴共享轨道底色与滑块圆角，内容中的嵌套 Viewer 保留自身主题。
滑块的静止色只在指针未悬停且未按下时生效。若希望完全沿用局部主题的滑块颜色，可省略内层 Style。

```xml
<Style Selector="atom|ScrollViewer.orders /template/ atom|ScrollBar">
    <atom:ScrollBarTrackStyle x:SetterTargetType="Border">
        <Setter Property="Background" Value="#DBEAFE" />
    </atom:ScrollBarTrackStyle>
    <atom:ScrollBarThumbStyle x:SetterTargetType="atom:ScrollBarThumb">
        <Setter Property="CornerRadius" Value="3" />
        <Style Selector="^:not(:pointerover):not(:pressed)">
            <Setter Property="Background" Value="#2563EB" />
        </Style>
    </atom:ScrollBarThumbStyle>
</Style>
```

只设置纵向滚动条时，把外层选择器末尾改为 `atom|ScrollBar:vertical`。对带 `outside` 类的独立滚动条，
可以直接从该滚动条选择两个区域。

```xml
<Style Selector="atom|ScrollBar.outside">
    <atom:ScrollBarTrackStyle x:SetterTargetType="Border">
        <Setter Property="Background" Value="#61EF92" />
    </atom:ScrollBarTrackStyle>
    <atom:ScrollBarThumbStyle x:SetterTargetType="atom:ScrollBarThumb">
        <Setter Property="CornerRadius" Value="5" />
    </atom:ScrollBarThumbStyle>
</Style>
```

## 4. 状态与数量语义

每根桌面滚动条的默认模板各有一个轨道背景和一个滑块。方向切换、悬停、按下、自动隐藏和拖动
都不增删标记。内部指示条复用滚动条控件，但它的局部模板不提供这两个区域，因此两个描述符均为
`Optional`，每个模板最多各有一个目标。

## 5. 定制边界

专用样式从滚动条出发跨越一次模板边界，使用上表中的完整路径。原生 Avalonia 滚动条、内部指示条的
普通滑块、翻页按钮与内容子树均在该路径之外。统一修改区域内的滑块颜色与粗细可使用
[ScrollViewerToken](token.md)。若给滑块无条件设置背景，应同时检查设置是否覆盖了悬停和按下颜色。

## 6. 兼容性与验证

修改部件名称、目标类型、路径或数量前需评估使用现有专用样式的应用。替换模板后，应编译 AXAML，
验证两轴和独立滚动条实际命中、嵌套与兄弟实例保持原样。移除再加回样式类、切换局部主题并重套模板后，
再次检查轨道翻页、滑块拖动、悬停按下颜色与 Lite 自动隐藏。保留原生和内部指示条各自的主题边界。

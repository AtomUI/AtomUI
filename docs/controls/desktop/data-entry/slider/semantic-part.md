# Slider Semantic Part 契约

本文档定义 `AtomUI.Desktop.Controls.Slider` 对应用公开的 Semantic Part、Selector、类型约束、数量语义和定制边界。
Slider 的整体设计见 [Slider 桌面版架构设计](overview.md)，多 handle 专项模型见 [Slider 多 Handle 设计](multi-handle-design.md)，
descriptor 与真实模板/运行时节点映射见 [Slider 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

## 1. Owner 边界

`Slider` 是唯一声明语义部件的控件。根节点提供数值和交互契约，`SliderTrack` 负责排列。
`rail` 与 `tracks` 是模板中固定的两个 Border。`track` 随相邻值的数量创建，`handle` 随滑块数量创建。
绘制次序从下至上为背景轨道、整体选区、分段、刻度及标签、滑块。刻度与提示框不提供独立语义部件。

## 2. Semantic Parts

### 2.1 `root`

| 字段 | 值 |
| --- | --- |
| Owner | `Slider` |
| Part | `root` |
| Selector | Slider 本身 |
| SelectorRoute | 不适用 |
| Style Type | 不适用（root 不生成 Style） |
| ContractType | `Slider` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | Slider owner |
| 职责 | 数值选择控件根：承载 `Minimum` / `Maximum` / `Value` / `RangeValues` 值状态、方向、轨道与 mark 配置、键盘与 pointer 交互会话、Tooltip 与 Form 集成；作为全部 Part 的 owner-scoped Selector 作用域边界。对应上游 `.ant-slider`。 |
| 相关 API | `Orientation`、`IsDirectionReversed`、`IsSnapToTickEnabled`、`TickFrequency`、`IsRangeMode`、`RangeValues`、`DisabledHandleIndices`、`IsRangeDragEnabled`、`SegmentBrush`、`SelectionBackground`、`Marks`、`IsIncluded`、`ValueFormatTemplate`、`IsMotionEnabled` |
| 相关 Token | `SliderPaddingHorizontal`、`SliderPaddingVertical`、SharedToken |
| 稳定性 | stable since 6.2.0 |

### 2.2 `rail`

| 字段 | 值 |
| --- | --- |
| Owner | `Slider` |
| Part | `rail` |
| Selector | `.semantic-rail` |
| SelectorRoute | `/template/ .semantic-rail` |
| Style Type | `SliderRailStyle` |
| ContractType | `Border` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `SliderTheme` 声明的 `Border#PART_Rail`（几何 = `GetRailRect`，胶囊圆角，背景 = `RailBrush`） |
| 职责 | 统一表示背景轨道区域：rail 画刷、胶囊圆角与过渡；对应上游 `.ant-slider-rail`。 |
| 相关 API | `IsEnabled`、`Orientation` |
| 相关 Token | `RailBg`、`RailHoverBg`、`RailSize` |
| 稳定性 | stable since 6.2.0 |

### 2.3 `tracks`

| 字段 | 值 |
| --- | --- |
| Owner | `Slider` |
| Part | `tracks` |
| Selector | `.semantic-tracks` |
| SelectorRoute | `/template/ .semantic-tracks` |
| Style Type | `SliderTracksStyle` |
| ContractType | `Border` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `SliderTheme` 声明的 `Border#PART_Tracks`（Range 模式首值→末值；单值模式 `Minimum → Value`；背景 = `SelectionBackground`） |
| 职责 | 统一表示整体活动范围容器：Range 模式覆盖首尾 handle 之间的整段跨度，单值模式覆盖最小到当前值的跨度；对应上游 `.ant-slider-tracks`。 |
| 相关 API | `SelectionBackground`、`IsRangeMode`、`IsIncluded`、`IsRangeDragEnabled` |
| 相关 Token | 无专属 Token（默认画刷为 null） |
| 稳定性 | stable since 6.2.0 |

### 2.4 `track`

| 字段 | 值 |
| --- | --- |
| Owner | `Slider` |
| Part | `track` |
| Selector | `.semantic-track` |
| SelectorRoute | `/template/ .semantic-track` |
| Style Type | `SliderTrackStyle` |
| ContractType | `Border` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `SliderTrack` 内代码创建的活动 segment `Border` 元素（单值模式 1 个：`Minimum → Value`；Range 模式每对相邻值 1 个；背景 = `SegmentBrush`） |
| 职责 | 统一表示相邻 handle 之间的活动轨道段：segment 画刷、胶囊圆角与过渡；对应上游 `.ant-slider-track`。 |
| 相关 API | `SegmentBrush`、`RangeValues`、`IsIncluded`、`IsRangeDragEnabled` |
| 相关 Token | `TrackBg`、`TrackHoverBg`、`TrackBgDisabled`、`RailSize` |
| 稳定性 | stable since 6.2.0 |

### 2.5 `handle`

| 字段 | 值 |
| --- | --- |
| Owner | `Slider` |
| Part | `handle` |
| Selector | `.semantic-handle` |
| SelectorRoute | `/template/ .semantic-handle` |
| Style Type | `SliderHandleStyle` |
| ContractType | `SliderThumb` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 每个动态 `SliderThumb` 节点 |
| 职责 | 统一表示滑块控制点：圆点背景、边框、outline、hover / focus / pressed / disabled 视觉与 Tooltip 宿主；对应上游 `.ant-slider-handle`。 |
| 相关 API | `SliderThumb.OutlineBrush`、`SliderThumb.OutlineThickness`、`SliderThumb.ThumbCircleSize`、`DisabledHandleIndices`、`ValueFormatTemplate` |
| 相关 Token | `ThumbSize`、`ThumbCircleSize`、`ThumbCircleSizeHover`、`ThumbCircleBorderColor`、`ThumbCircleBorderActiveColor`、`ThumbCircleBorderColorDisabled`、`ThumbCircleBorderThickness`、`ThumbCircleBorderThicknessHover`、`ThumbOutlineColor`、`ThumbOutlineThickness`、`ThumbHoverOutlineThickness`、`ThumbBg`、`ThumbCornerRadius` |
| 稳定性 | stable since 6.2.0 |

### 2.6 marker 放置与路由

`root` 由控件本身表示。`SliderTheme.axaml` 在两个固定 Border 上分别声明
`Classes.semantic-rail="True"` 和 `Classes.semantic-tracks="True"`。
`SliderTrack` 创建分段和滑块时使用生成的 class 常量，把 `TemplatedParent` 指向 `Slider`。
四个非根部件都使用 `/template/ .semantic-*` 路由。专用样式由应用在 AXAML 中声明。

## 3. Part 说明

### 3.1 root

`Slider.root` 是 Slider owner 本身，每个 Slider 实例恰好一个。它承载值状态归一（`Value` / `RangeValues` 的
coerce、裁剪与排序）、方向与 tick 语义、交互会话（pointer / keyboard）、Tooltip 同步与 Form 集成；轨道默认视觉由
`SliderTheme` 模板与 token 表达。适合通过 root 定制整体 `Width` / `Height` / `Margin`、`Cursor` 与
字体排版；`IsDirectionReversed`、`IsRangeMode`、`IsIncluded` 等状态通过公开属性与伪类表达。

root 不表示模板中的 `SliderTrack#PART_Track`、任何 rail / tracks / track / mark 元素或动态 thumb；这些节点的名称、
数量与层级由各自的 Part 契约定义。

### 3.2 rail

`rail` 表示背景轨道区域，每个 Slider 恰好一个，恒存在。`SliderTrack` 计算几何与胶囊圆角，
`SliderTheme` 提供背景画刷；`Orientation`、`IsDirectionReversed`、thumb 尺寸与 padding
只改变几何与画刷，不增删节点。适合定制 `Background`（语义样式可覆盖默认 `RailBg` / hover `RailHoverBg`）与
`Opacity`。几何与胶囊 `CornerRadius` 由控件按布局写入（Template 优先级），用户 Semantic Style 可以覆盖
`CornerRadius`，但覆盖后不再保证胶囊形状。

### 3.3 tracks

`tracks` 表示整体活动范围容器，每个 Slider 恰好一个，恒存在。Range 模式覆盖首值到末值、单值模式覆盖
`Minimum` 到当前值；默认 `SelectionBackground` 为 null 时元素透明。`IsIncluded=false` 时元素隐藏但 marker 仍在（与上游
移除节点不同，AtomUI 保持 marker 恒在约定）。适合定制 `Background`、`Opacity`；与 `track` 并列渲染，`track`
位于其上，二者同时设置背景时 `track` 覆盖 `tracks`（与上游 DOM 顺序一致）。

### 3.4 track

`track` 表示相邻 handle 之间的活动轨道段。单值模式恒 1 个（`Minimum → Value`）；Range 模式每对相邻值 1 个
（N 个 handle 产生 N-1 个 segment）。`RangeValues` 快照变化、`IsRangeMode` 切换时元素随数量增删；`IsIncluded=false`
时全部隐藏但 marker 仍在。适合定制 `Background`（默认 `TrackBg` / hover `TrackHoverBg` / disabled
`TrackBgDisabled`）与 `Opacity`。

### 3.5 handle

`handle` 表示滑块控制点，数量与 handle 一致（单值 1 个、Range N 个）。每个 `SliderThumb` 自绘圆点
（`Background` + `BorderBrush`）与轮廓环（`OutlineBrush` + `OutlineThickness`）。悬停和聚焦时的大小与轮廓随设计语言变化，禁用时采用对应的边框色。`DisabledHandleIndices` 中的索引只改变对应 thumb 的 `IsEnabled`，不增删节点或 marker。
适合定制 `BorderBrush`、`Background`、`OutlineBrush`、`OutlineThickness`、`ThumbCircleSize`；与上游
`styles.handle` 的 `boxShadow` 对应的是 AtomUI 的 outline 环（`OutlineBrush` / `OutlineThickness`）。

### 3.6 轨道元素与状态的关系

- `IsIncluded=false`：`tracks` 与全部 `track` 元素隐藏（marker 仍在），`rail`、`handle` 不受影响，值计算不变。
- `IsRangeDragEnabled=true`：只影响整体活动范围拖动入口与 thumb 拖动的值计算，不增删任何 Part 节点。
- `Orientation` / `IsDirectionReversed`：只改变几何与伪类，不增删节点或 marker。
- `DisabledHandleIndices`：只改变对应 thumb 的 `IsEnabled` 与整体拖动可用性，不增删节点或 marker。
- `Marks`：mark 点 / 标签不是 Semantic Part，其增删不影响五个 Part 的数量与 marker。

## 4. Selector 用法

应用级样式先限定 owner，再通过生成的 Semantic Style 进入 Part。生成类型已经封装 owner 类型保护与
`SelectorRoute`，用户不需要复制模板路径：

```xml
<Application.Styles>
    <Style Selector="atom|Slider">
        <atom:SliderRailStyle x:SetterTargetType="Border">
            <Setter Property="Background" Value="#F0F0F0" />
        </atom:SliderRailStyle>
        <atom:SliderTracksStyle x:SetterTargetType="Border">
            <Setter Property="Opacity" Value="0.5" />
        </atom:SliderTracksStyle>
        <atom:SliderTrackStyle x:SetterTargetType="Border">
            <Setter Property="Background" Value="#1677FF" />
        </atom:SliderTrackStyle>
        <atom:SliderHandleStyle x:SetterTargetType="atom:SliderThumb">
            <Setter Property="BorderBrush" Value="#1677FF" />
            <Setter Property="OutlineBrush" Value="#401677FF" />
            <Setter Property="OutlineThickness" Value="3" />
        </atom:SliderHandleStyle>
    </Style>
</Application.Styles>
```

对特定 class 或状态定制时，把 class、属性或伪类放在 owner 一侧：

```xml
<Style Selector="atom|Slider.semantic-custom:pointerover">
    <atom:SliderTrackStyle x:SetterTargetType="Border">
        <Setter Property="Background" Value="#91CAFF" />
    </atom:SliderTrackStyle>
</Style>
```

不得把 `ContractType` 写入 Part Selector。以下写法不属于公共契约：

- `atom|Slider.semantic-rail`、`Border.semantic-rail` 或 `:is(Border).semantic-rail` 等类型变体。
- 直接复制 `/template/ .semantic-*` route 作为用户主路径；route 只属于 descriptor 与生成 Style 的实现元数据。
- 依赖 `PART_Track`、布局和绘制类型（`SliderTrack`、`SliderMarksElement`）、Name 或视觉祖先顺序。

## 5. 状态与数量语义

数量契约以已实例化的内置节点为边界。五个 Part 中 root / rail / tracks 为 `Single`，track / handle 为 `Multiple`；
其中 track 和 handle 的 marker 随动态节点实例存在。

| 场景 | root | rail | tracks | track | handle | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| 单值默认 | 1 | 1 | 1 | 1 | 1 | tracks 默认透明，span 为 `Minimum → Value`。 |
| Range N 个值 | 1 | 1 | 1 | N-1 | N | 每个 segment 相邻值成对，tracks 覆盖首尾。 |
| `IsIncluded=false` | 1 | 1 | 1（隐藏） | N-1（隐藏） | N | 节点与 marker 恒在，只切换可见性。 |
| `RangeValues` 快照增删 | 1 | 1 | 1 | 随 N-1 | 随 N | 节点随数量增删，marker 随实例。 |
| `IsRangeMode` 切换 | 1 | 1 | 1 | 随模式 | 随模式 | 单值 1 个 track / handle，Range 按 N。 |
| `DisabledHandleIndices` | 1 | 1 | 1 | N-1 | N | 只改变 thumb `IsEnabled`。 |
| `Orientation` / reverse 切换 | 1 | 1 | 1 | N-1 | N | 只改变几何与伪类。 |
| Range 模式下 `RangeValues=null` | 1 | 1 | 1 | 1 | 2 | Range 回退 `[Minimum, Minimum]`。 |
| `Marks` 增删 | 1 | 1 | 1 | N-1 | N | mark 不属于 Semantic Part。 |

## 6. 尺寸基线

Slider 没有 `SizeType` 分档，视觉基线由 `SliderToken` 与全局 token 常量表达：

- rail 厚度 `RailSize`，thumb 尺寸 `ThumbSize` / 圆点 `ThumbCircleSize`，mark 点 `MarkSize`。
- 活动轨道厚度与 `RailSize` 一致；水平 padding `SliderPaddingHorizontal`，垂直 padding `SliderPaddingVertical`。
- 轨道画刷默认 `RailBg` / `RailHoverBg`，segment 画刷默认 `TrackBg` / `TrackHoverBg` / `TrackBgDisabled`。
- thumb 边框 `ThumbCircleBorderThickness` / hover `ThumbCircleBorderThicknessHover`，outline
  `ThumbOutlineThickness`，hover / focus 圆点放大 `ThumbCircleSizeHover`。

rail / tracks / track 的几何（Bounds）与胶囊 `CornerRadius` 由 `SliderTrack` 按布局计算写入；Semantic Style 覆盖
`Background` / `Opacity` 时不影响几何。布局型固定 `Width` / `Height` / `Margin` / Min/Max Setter 不作为
rail / tracks / track 的公共定制路径：轨道几何由值比例与 rail 尺寸驱动，固定几何会绕过值布局。`handle` 的
`Width` / `Height` 同理（thumb 尺寸由 `ThumbSize` 驱动），推荐定制 `ThumbCircleSize`、边框与 outline。

## 7. 定制边界

以下区域明确不属于 Slider Semantic Part：

- mark 点与 mark 标签（`SliderMarksElement` 自绘，`Marks` / `SliderMark` 数据）。
- thumb 的 Tooltip（`ToolTip` 宿主文本与 placement）与 `ValueFormatTemplate` 格式化。
- `SliderTrack#PART_Track`（布局模板部件，几何 / 交互 / 动态节点 owner）。
- Form 集成（`IFormItemAware`）与数据校验错误（`DataValidationErrors`）。
- `SliderRangeMath`、automation peers 等内部协作类型。
- `PART_*` 名称、internal 类型、Name 与模板层级。

Semantic Style 服从 Avalonia 原生属性优先级。Part Setter 命中只证明目标属性已生效；如果最终视觉仍被
`IsIncluded` 可见性、`IsRangeDragEnabled` 拖动几何、thumb 尺寸或 mark 布局约束，应按跨节点布局约束排查，不能把它
解释为 Semantic Style 优先级失效。

## 8. 兼容性与验证

删除或重命名 Part、修改 selector class、收窄 `ContractType`、改变 cardinality，或者让任一内置节点缺少 marker，均
属于公共主题契约变更。

验证应检查以下契约。

- 五个部件的 descriptor 与表格一致。只有 `track` 和 `handle` 标为 `RuntimeCreated=true`。
- `SliderTrack`、`SliderThumb`、`SliderMarksElement` 不持有独立 descriptor。
- 单值模式 marker：rail / tracks / track / handle 各 1；Range N 值：rail / tracks 各 1、track N-1、handle N；
  `IsRangeMode` 切换与 `RangeValues` 快照增删同步节点数量，marker 随实例增删。
- 模板包含且仅包含两个静态 marker，刻度层不携带 marker。
- `IsIncluded=false`、`DisabledHandleIndices`、`Orientation` / reverse、`IsRangeDragEnabled`、`Marks` 增删只改变有效视觉
  属性、可见性与伪类，不增删 rail / tracks 节点，track / handle 数量只随值数量变化。
- 背景、选区和分段使用同一坐标映射，胶囊圆角等于 rail 厚度一半，画刷与绘制顺序（rail → tracks → track → mark → thumb）不变。
- 单值模式下 `SelectionBackground` 覆盖从 `Minimum` 到 `Value` 的区间。
- owner-scoped Semantic Style（生成的 Style 类型）与 `x:SetterTargetType` 可以编译并命中对应最低 public 类型。
- 默认主题不消费 `.semantic-*`，未声明用户 Semantic Style 时不增加 selector activator。
- Generator 静态输出和 NativeAOT 路径不依赖反射或运行时扫描。

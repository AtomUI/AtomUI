# Slider 桌面版架构设计

本文档定义 `AtomUI.Desktop.Controls.Slider` 桌面版的设计定位、公共契约、状态模型、视觉主题关系和维护边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，多 handle 专项模型见 [Slider 多 Handle 设计](multi-handle-design.md)，Semantic Part 契约见 [Slider Semantic Part 契约](semantic-part.md)，内部实现原理见 [Slider 桌面版实现原理](implementation.md)，Token 语义见 [Slider Token 设计](token.md)，变化记录见 [Slider Changelog](changelog.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataEntry/Slider` |
| 控件状态 | Stable |

Slider 是桌面数据录入体系中的连续或离散数值选择控件。它支持单值模式和任意数量 handle 的 Range 模式，并通过轨道、thumb、mark、键盘和 Tooltip 表达数值选择。

Slider 通过 `AtomUI.Controls.AbstractSlider` 继承 Avalonia `RangeBase` 的数值模型，共用范围归一化、步进及比例换算。Range 模式通过 `RangeValues` 维护有序的多值集合，桌面控件管理方向、轨道拖动和数值提示。

## 2. 设计语言

| 维度 | 含义 | 典型表达 |
| --- | --- | --- |
| 数值范围 | 用户在有限区间中选择值。 | `Minimum`、`Maximum`、`Value`。 |
| 多点范围 | 多个 thumb 表达多个边界和活动 segment。 | `IsRangeMode`、`RangeValues`。 |
| Handle 状态 | 每个 thumb 可独立 disabled、聚焦和拖动。 | `DisabledHandleIndices`。 |
| 整体平移 | 首尾 handle 之间的范围整体移动。 | `IsRangeDragEnabled`。 |
| 操作方向 | 数值沿水平或垂直轨道变化。 | `Orientation`。 |
| 方向语义 | 视觉方向与数值增长方向可反转。 | `IsDirectionReversed`。 |
| 离散步进 | 数值吸附到固定 tick。 | `IsSnapToTickEnabled`、`TickFrequency`。 |
| 轨道语义 | 局部 segment 和整体活动范围可独立绘制。 | `SegmentBrush`、`SelectionBackground`。 |
| 刻度说明 | mark 展示关键点和标签。 | `Marks`、`SliderMark`、`IsIncluded`。 |
| 反馈展示 | 每个 handle 的 Tooltip 展示当前值。 | `ValueFormatTemplate`。 |

## 3. API 与契约模型

### RangeBase 数值 API

| API | 类型 | 语义 |
| --- | --- | --- |
| `Minimum` | `double` | 允许的最小值。 |
| `Maximum` | `double` | 允许的最大值。 |
| `Value` | `double` | 单值模式的当前值。 |
| `SmallChange` | `double` | 方向键单次调整量。 |
| `LargeChange` | `double` | PageUp / PageDown 单次调整量。 |

### Slider API

| API | 类型 | 语义 |
| --- | --- | --- |
| `Orientation` | `Orientation` | 轨道方向，默认 `Horizontal`。 |
| `IsDirectionReversed` | `bool` | 反转数值增长方向。 |
| `IsSnapToTickEnabled` | `bool` | 是否把指针和键盘输入吸附到 tick。 |
| `TickFrequency` | `double` | 固定步长。量化在可表示范围内使用十进制数运算。 |
| `IsDotsVisible` | `bool` | 沿轨道按固定步长显示刻度点，默认关闭。 |
| `IsSnapToMarksOnly` | `bool` | 有可用的 `Marks` 时吸附到标记值，默认关闭。 |
| `IsRangeMode` | `bool` | 是否使用 `RangeValues` 和多 handle 视觉。 |
| `RangeValues` | `IReadOnlyList<double>?` | Range 模式下所有 handle 的当前值，至少两个值。 |
| `DisabledHandleIndices` | `IReadOnlyList<int>?` | 锁定按数值升序排列的零基索引。替换列表更新快照。 |
| `IsRangeDragEnabled` | `bool` | 是否允许整体活动范围平移。 |
| `RailBrush` | `IBrush?` | 整条底轨的画刷。 |
| `DragValueUpdateMode` | `DragValueUpdateMode` | 拖动时写值的时机，默认为 `Continuous`。 |
| `SegmentBrush` | `IBrush?` | 相邻 handle 之间局部轨道的画刷。 |
| `SelectionBackground` | `IBrush?` | 首个到最后一个 handle 的整体轨道画刷。 |
| `Marks` | `List<SliderMark>?` | 刻度点和标签集合。 |
| `ValueFormatTemplate` | `string` | Tooltip 文本格式，默认 `{0:0}`。 |
| `IsIncluded` | `bool` | 是否绘制活动轨道和 mark 激活态。 |
| `IsMotionEnabled` | `bool` | 动效总开关，控制状态过渡和额外视觉反馈。 |
| `IsVisualFeedbackEnabled` | `bool` | 允许应用或设计语言定义的额外拖动反馈。默认跟随 `EnableInteractionEffect`，不影响焦点和悬停等基础状态。 |

### 选择写值时机

`SliderTrack` 是可独立使用的面板。作为 `Slider` 的模板部件时，事件与写值由宿主统一提供。
独立使用时在轨道自身订阅相同事件、设置画刷并绑定数值。要更换整个模板，请定制宿主的 `ControlTemplate`。
`RailBrush` 绘制整条底轨，`SelectionBackground` 绘制选区底层，`SegmentBrush` 绘制相邻手柄间的分段。
设置 `IsIncluded="False"` 可隐藏后两层。

| `DragValueUpdateMode` | 移动时 | 正常松手 | 取消时 |
| --- | --- | --- | --- |
| `Continuous` | 每次候选发生变化时写值 | 保留最后一次写入 | 保留已发布值 |
| `OnRelease` | 只更新预览 | 先写入最终候选，再通知结束 | 丢弃预览 |
| `Manual` | 只更新预览 | 将最终候选交给调用方 | 丢弃预览 |

程序赋值和键盘调值不触发拖动事件。手柄、选区整体和空白轨道起拖均先触发一次 `DragStarted`，
仅在吸附与边界裁剪后的候选变化时触发 `DragPreviewChanged`。松手或中断各触发一次 `DragCompleted`。
派生类可以重写对应的 `OnDragStarted`、`OnDragPreviewChanged`、`OnDragCompleted`，调用基类以发布事件。
手柄原有的位移事件只描述原始指针运动。以下写法在拖动结束后应用范围。

```csharp
slider.DragValueUpdateMode = DragValueUpdateMode.Manual;
slider.DragCompleted += (_, e) =>
{
    if (!e.IsCanceled && e.RangeValues is { } values)
    {
        slider.SetCurrentValue(Slider.RangeValuesProperty, values);
    }
};
```

事件中的 `HandleIndex` 在单值时为 0，整段拖动时为 `null`，其他情况与 `DisabledHandleIndices`
一致，按数值升序从零计数，方向反转不改变索引。单值读 `Value`，范围读只读快照 `RangeValues`。
两个列表都通过整体替换更新，原地修改不会改变当前快照。禁用索引自动去重，空集合与 `null`
都表示不禁用，越界项在对应手柄出现前不生效。任何有效禁用项均阻止整体平移。
更换模板、丢失捕获或禁用正在拖动的手柄会取消此次拖动。

### 绑定范围

将 `RangeValues` 绑定到 `IReadOnlyList<double>` 属性即可双向更新。以下示例中，视图模型的
`Selection` 初值为 `[20, 50, 80]`，每次拖动整体区间时以第一个滑块为吸附基准。

```xml
<atom:Slider IsRangeMode="True" RangeValues="{Binding Selection}"
             IsRangeDragEnabled="True" IsSnapToTickEnabled="True" TickFrequency="5" />
```

控件保存不可变的有序快照，允许相等的值。设置时会裁剪越界值，遇到非有限值保留上次的有效集合。
少于两个值时按两个位于 `Minimum` 的滑块显示。调用方通过替换集合提交变化。

### 模板部件与伪类

| Template Part | 类型 | 职责 |
| --- | --- | --- |
| `PART_Track` | `SliderTrack` | 滑块和分段的布局、输入几何。 |
| `PART_Rail` | `Border` | 背景轨道。 |
| `PART_Tracks` | `Border` | 整体选区底层。 |
| `PART_Marks` | `SliderMarksElement` | 内置模板的刻度和标签绘制层。 |

| 伪类 | 语义 |
| --- | --- |
| `:horizontal` | 当前为水平布局。 |
| `:vertical` | 当前为垂直布局。 |
| `:pressed` | Slider 处于 pressed 状态。 |

SliderThumb 是 SliderTrack 管理的动态视觉节点，不作为固定数量的公共 Template Part 暴露。

`Slider` 提供 `root`、`rail`、`tracks`、`track`、`handle` 五个语义部件。模板声明固定的背景轨道和
整体选区，轨道按值数量生成分段和滑块。标记及提示框的配置通过控件属性完成。见
[Slider Semantic Part 契约](semantic-part.md)。

## 4. 行为与状态模型

`Slider` 将当前模式的值传给轨道。布局、提示框、表单和辅助功能读取同一组值。

单值模式：

```text
IsRangeMode=false
  Value → 一个 enabled handle
```

Range 模式：

```text
IsRangeMode=true
  RangeValues[0] → handle[0]
  RangeValues[1] → handle[1]
  RangeValues[n] → handle[n]
```

范围模式行为：

- 每两个相邻 handle 之间形成一个活动轨道段。
- 首个 handle 到最后一个 handle 形成整体活动范围。
- 点击轨道时选择最近的 enabled handle。
- disabled handle 不响应 pointer、keyboard 和 focus。
- disabled handle 作为 enabled handle 的固定边界。
- `IsRangeDragEnabled=true` 时可从可见选区内部平移所有滑块，保持间距。
- 任意 handle disabled 时整体轨道拖动关闭。

键盘行为：

- `Left`、`Right`、`Up`、`Down` 使用 `SmallChange`。横向 Slider 的左右键沿屏幕方向移动手柄，RTL 和 `IsDirectionReversed` 共同决定数值增减。纵向 Slider 的上下键沿竖轴移动手柄。
- `PageUp`、`PageDown` 使用 `LargeChange`。
- `Home`、`End` 移动当前焦点滑块到有效边界。范围模式下焦点落在控件本身时，操作第一个可用滑块。
- `IsDirectionReversed` 影响 pointer 和 keyboard 的数值方向。

Form 集成：

- 单值模式 Form 值为 `double`。
- Range 模式 Form 值为 `IReadOnlyList<double>`。
- Form 设置值、pointer 写值和 keyboard 写值共用同一套归一化路径。

指针默认连续选值。`IsSnapToMarksOnly` 优先吸附到范围内的有效标记。没有可用标记时，
`IsSnapToTickEnabled` 决定是否按步长吸附。键盘步进不会因为舍入而反向移动。程序直接赋值保留非刻度值。

## 5. 视觉与主题模型

Slider 的默认视觉由三层主题组成：

| 主题 | 职责 |
| --- | --- |
| `SliderTheme.axaml` | 根模板、轨道画刷与过渡、标记绘制层、提示位置和方向状态。 |
| `SliderTrackTheme.axaml` | 轨道尺寸、背景轨道厚度和标签画刷。 |
| `SliderThumbTheme.axaml` | thumb 尺寸、圆点、边框、outline、focus、hover 和 disabled。 |

视觉模型：

- `SliderTrack` 管理 rail、整体活动范围、相邻 segment 与 mark 的**元素**节点并计算其几何：rail 元素（
  `RailBrush`）、tracks 元素（`SelectionBackground`）、segment 元素（`SegmentBrush`）按值比例排列，mark 点与文本
  由 internal `SliderMarksElement` 自绘；各层共用同一条数轴。
- `SliderThumb` 绘制圆点、边框和 focus / hover outline。
- `SegmentBrush` 只表达相邻 handle 之间的 segment。
- `SelectionBackground` 只表达整体活动范围（Range 模式首尾 handle 之间；单值模式 `Minimum → Value`）。
- `IsIncluded=false` 时不绘制两种活动轨道和 mark 激活态。
- disabled handle 使用对应 thumb disabled token，不改变其他 handle 的颜色。
- 所有滑块单独禁用时均不可移动。控件整体的禁用视觉由 `IsEnabled` 控制。
- 水平布局使用 `SliderPaddingHorizontal`，垂直布局使用 `SliderPaddingVertical`。

`SegmentBrush` 和 `SelectionBackground` 是实例级画刷，不属于 SliderToken。SliderToken 只提供默认视觉值。

## 6. 控件家族或集成关系

- `RangeBase`：提供基础数值、步进和自动化语义。
- `SliderTrack`：承载动态 handle、轨道、mark、范围布局和拖动几何。
- `SliderThumb`：承载单个 handle 的 pointer capture、drag、focus 和绘制。
- `IFormItemAware`：允许 Form 读取、设置和监听 Slider 值。
- `IMotionAwareControl`：统一动效开关。
- `SliderToken`：提供组件级尺寸、颜色、padding 和 outline token。

## 7. 兼容性不变量

- Range 模式唯一值源是 `RangeValues`，不建立起止 handle 特殊状态。
- `RangeValues` 必须经过有限性校验、范围裁剪和升序归一化。
- Range 模式至少保留两个 handle。
- disabled handle 不能被 pointer 或 keyboard 修改。
- 任意 disabled handle 存在时，整体活动范围不可拖动。
- `IsRangeDragEnabled` 平移所有 handle，并保持 handle 相对距离。
- `SegmentBrush` 和 `SelectionBackground` 的职责不能互换。
- `IsIncluded=false` 隐藏活动轨道和标记激活态，同时关闭从隐藏选区起始的整体拖动。
- SliderTrack 负责动态 thumb 的创建、复用、回收和事件解绑。
- 模板重建必须释放旧事件订阅和拖动状态。
- SliderTrack detach 必须释放全局输入订阅。
- Tooltip 只展示格式化值，不改变 Form 值。
- Token 不承载 Value、RangeValues、DisabledHandleIndices 或拖动状态。

## 8. 专项模型

Slider 的多 handle 专项模型由 [Slider 多 Handle 设计](multi-handle-design.md) 定义，覆盖有序值集合、按索引禁用、动态 thumb、相邻 segment、整体活动范围拖动、坐标算法和定制边界。

该专项模型不支持运行时通过交互增删 handle，也不提供 `editable`、`minCount` 或 `maxCount`。handle 数量完全由调用方重新赋值的 `RangeValues` 快照决定。

## 9. 文档导航与验证策略

关联文档：

- [Slider 多 Handle 设计](multi-handle-design.md)
- [Slider Semantic Part 契约](semantic-part.md)
- [Slider 桌面版实现原理](implementation.md)
- [Slider Token 设计](token.md)
- [Slider Changelog](changelog.md)

稳定 Gallery 示例包括：

- 多点组合。
- 禁用指定滑块。

验证重点：

| 层次 | 验证内容 |
| --- | --- |
| Public API | 检查 `RangeValues`、`DisabledHandleIndices`、`IsRangeDragEnabled` 和画刷属性。 |
| 行为状态 | 验证多 handle、disabled handle、整体拖动、键盘、Tooltip、Form 和 tick。 |
| AXAML | 验证 `PART_Track`、动态 thumb、horizontal / vertical 和 disabled 样式。 |
| Token | 验证默认轨道、rail、thumb、mark、outline 和方向 padding。 |
| Gallery | 验证 Slider 页面的延迟示例、双向绑定、整段拖动及语义样式。 |
| 文档 | 检查相对链接、命名一致性并运行 `git diff --check`。 |

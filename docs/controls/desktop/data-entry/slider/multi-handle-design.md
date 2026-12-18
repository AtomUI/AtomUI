# Slider 多 Handle 设计

本文档定义 Slider 的多 handle 范围模型、指定 handle 禁用、整体活动范围拖动、轨道语义和动态视觉节点结构。Slider 控件定位见 [Slider 桌面版架构设计](overview.md)，内部职责和生命周期见 [Slider 桌面版实现原理](implementation.md)，Token 语义见 [Slider Token 设计](token.md)。

## 1. 设计定位

Slider Range 模式使用一个有序数值集合表达任意数量的 handle。每个 handle 都拥有独立的值、索引、焦点、Tooltip、拖动和 disabled 状态；相邻 handle 之间形成独立轨道段，首个 handle 到最后一个 handle 形成整体活动范围。

该模型覆盖：

- 两个或更多 handle 的范围选择。
- 按索引禁用指定 handle。
- 在没有 disabled handle 时整体平移活动范围。
- 多段轨道和整体轨道的独立绘制。
- 水平、垂直和反向坐标下的统一交互。

动态增删 handle、`editable`、`minCount` 和 `maxCount` 不属于该模型。

## 2. 设计原则

- `RangeValues` 是 Range 模式唯一值源，不为起止 handle 建立特殊字段。
- 单值模式使用 `RangeBase.Value`，Range 模式使用 `RangeValues`。
- handle 的索引是值集合归一化后的稳定位置。
- disabled handle 是固定交互锚点，不参与拖动和键盘编辑。
- 存在任意 disabled handle 时，整体活动范围不可拖动。
- `SegmentBrush` 表达相邻 handle 之间的轨道段，`SelectionBackground` 表达首尾 handle 之间的整体区域。
- handle 数量变化只改变动态视觉节点数量，不改变 Slider 的公共模板结构。
- 状态由 Slider 持有，SliderTrack 负责布局、绘制和输入几何，SliderThumb 负责单个 handle 的视觉与输入事件。

## 3. 模型与 Public API

### 3.1 值模型

```csharp
public IReadOnlyList<double>? RangeValues { get; set; }
```

`IsRangeMode=true` 时，`RangeValues` 至少包含两个值。控件接收值后依次执行：

1. 拒绝 `NaN` 和无穷值。
2. 裁剪到 `[Minimum, Maximum]`。
3. 按数值升序归一化。
4. 保留重复值和 handle 数量。

RangeValues 少于两个值时使用 `[Minimum, Minimum]`，避免 Range 模式生成无效视觉结构。集合属性使用快照语义，调用方通过重新赋值触发更新，不依赖集合内部变更通知。

### 3.2 Handle 状态

```csharp
public IReadOnlyList<int>? DisabledHandleIndices { get; set; }
```

`DisabledHandleIndices` 包含归一化后的零基索引。重复项合并，越界项在对应手柄出现前不生效。

单个 handle disabled 时：

- thumb 不响应 pointer drag。
- thumb 不可获得键盘焦点。
- thumb 不响应键盘值修改。
- thumb 使用 disabled 视觉。
- 其值作为相邻 enabled handle 的固定边界。

### 3.3 轨道行为和视觉

```csharp
public IBrush? RailBrush { get; set; }
public DragValueUpdateMode DragValueUpdateMode { get; set; }
public bool IsRangeDragEnabled { get; set; }
public IBrush? SegmentBrush { get; set; }
public IBrush? SelectionBackground { get; set; }
```

`IsRangeDragEnabled=true` 仅在 Range 模式、handle 数量不少于两个且没有 disabled handle 时生效。拖动时所有 handle 平移相同数值并保持相对间距。

`SegmentBrush` 绘制每个相邻 handle 之间的 segment；`SelectionBackground` 绘制首个 handle 到最后一个 handle 的整体范围。两种画刷都受 `IsIncluded` 控制。

## 4. 架构与职责

### Slider

Slider 是公共状态 owner，负责：

- `Value`、`RangeValues`、`DisabledHandleIndices` 和行为属性。
- 把模板绑定的数据传递给 SliderTrack。
- 将指针、键盘及自动化输入转换为新值并提交。
- Tooltip 文本、Form 值和数据校验。
- 单值与 Range 模式切换。

### SliderTrack

SliderTrack 负责：

- 根据 handle 数量创建和回收 SliderThumb。
- 计算所有 handle 的中心点。
- 计算 segment rect 和整体 tracks rect。
- 绘制 rail、整体活动范围、局部轨道段和 marks。
- 将 pointer 坐标转换为 handle 或整体拖动请求。
- 维护动态 thumb、渲染几何和全局 focus 处理订阅的生命周期。

### SliderThumb

SliderThumb 负责：

- 单个 handle 的圆点和 outline 绘制。
- pointer capture 和 drag routed event。
- focus、pressed、disabled 状态。
- 暴露内部 `HandleIndex`，不直接维护业务值。

### 内部状态

滑块索引对应有序快照的下标。拖动时轨道保存初始位置和候选快照，布局优先采用预览值。相同数量的更新复用滑块和分段，
数量变化时仅增删尾部节点。改变模式、数量、方向或禁用当前拖动目标时取消拖动。等效的集合更新不会中断拖动。

## 5. Template 与主题集成

`SliderTheme` 将当前模式、值、禁用表、方向和刻度传给 `SliderTrack#PART_Track`。
`PART_Rail`、`PART_Tracks`、`PART_Marks` 固定存在。模板绑定为单向，写入动作由 Slider 完成。
独立轨道自行创建底轨和选区底层，复用同一套候选计算并独立报告事件，详见[写值时机](overview.md#选择写值时机)。
生成的语义样式覆盖轨道画刷和滑块外观，详见 [语义部件契约](semantic-part.md)。

## 6. 核心算法

### 6.1 Handle 布局

输入：

- `Minimum`、`Maximum`。
- 归一化后的 handle values。
- `Orientation`。
- `IsDirectionReversed`。
- SliderTrack 实际可用尺寸。
- thumb 尺寸。

输出：

- 每个 handle 的中心点。
- 每个相邻 handle 之间的 segment rect。
- 首个 handle 到最后一个 handle 的 tracks rect。

值到坐标的计算先扣除 thumb 半径，再把 `[Minimum, Maximum]` 映射到可用轨道长度。垂直模式反转 Y 轴；`IsDirectionReversed` 在最终坐标映射中反转数值方向。

### 6.2 单 Handle 移动

直接命中的可用滑块优先。点击禁用滑块的区域不会移动邻居。点击空白轨道选择距离最近的可用滑块。
重叠时按移动方向选择能离开重叠位置的最外侧滑块，拖动过程中碰到邻居会停住。
目标值先按输入规则吸附，再裁剪到相邻值形成的闭区间。数值没有变化时保留原快照。

### 6.3 整体轨道拖动

从可见选区内部按下时，若所有滑块均可用且启用了 `IsRangeDragEnabled`，记录初始快照和按下位置。
每次移动以首值为基准计算同一个偏移。

```text
delta = valueAt(pointer) - valueAt(press)
offset = snap(initial[0] + delta) - initial[0]
offset = clamp(offset, Minimum - initial[0], Maximum - initial[last])
next[i] = initial[i] + offset
```

只吸附首值，避免各滑块分别取整改变区间宽度。到达边界时优先保持间距。

### 6.4 Range Form 值

表单读写活动模式对应的值。清空和赋值均保留绑定。自动化客户端在范围模式下通过每个滑块的
`IRangeValueProvider` 读写受相邻值约束的数值，禁用滑块只读。

## 7. 生命周期、性能与 AOT

- 轨道在获得焦点时订阅外部点击，失焦和卸载时释放。
- 移除分段时释放模板优先级的画刷绑定，移除滑块时解除父级关系。
- 松手、捕获丢失、禁用、卸载和换模板均清理会话与提示框控制权。
- 数值变化只更新必要的提示文本和几何，保持动态节点、标签排版和绘制列表可复用。
- 集合更新使用重新赋值。模板和动态节点均通过静态类型引用，不使用反射发现。

## 8. 定制边界

- `SegmentBrush` 和 `SelectionBackground` 是实例级画刷，不属于 SliderToken。
- SliderToken 只提供默认轨道、rail、thumb、mark 和 outline 视觉值。
- 外部可以替换 SliderTheme，但必须继续提供 `PART_Track`。
- 外部不能依赖固定的 StartThumb 或 EndThumb；handle 数量由 RangeValues 决定。
- disabled handle 的交互保护由控件逻辑负责，主题只负责视觉表达。
- Gallery 的渐变颜色计算属于示例 ViewModel，不进入 Slider 控件内部。

## 9. 验证要求

### 纯逻辑

- 值有限性、裁剪、排序和重复值处理。
- disabled handle 索引映射。
- 最近 enabled handle 选择。
- disabled 边界计算。
- 整体拖动 offset 和边界限制。

### 控件行为

- 两个、三个和更多 handle 的创建、回收和复用。
- pointer、keyboard、focus、Tooltip 和 Form。
- 部分 disabled 与全部 disabled。
- 整体活动范围拖动和相对距离保持。
- Horizontal、Vertical、Reversed 和 tick 吸附。

### 主题和 Gallery

- `PART_Track` 模板结构。
- SliderThumb disabled 样式不被 hover/focus 覆盖。
- SegmentBrush、SelectionBackground 和 IsIncluded 的绘制关系。
- 多点组合和禁用指定滑块 Showcase。
- Light / Dark 主题和 Gallery 页面结构。

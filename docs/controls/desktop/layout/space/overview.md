# Space 桌面版架构设计

本文档定义 `Space` 桌面版的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，Semantic Part 契约见 [Space Semantic Part 契约](semantic-part.md)，内部实现原理见 [Space 桌面版实现原理](implementation.md)，Space Token 的专项设计见 [Space Token 设计](token.md)，设计和契约变化记录见 [Space Changelog](changelog.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/Layout/Space` |
| 控件状态 | Stable |

Space 是 AtomUI 桌面控件体系中的间距布局控件，用于在一组子元素之间提供一致的水平、垂直或紧凑间距。

Space 不负责复杂响应式排版、滚动容器或数据虚拟化列表。这些职责应由业务层、组合控件或更专用的 AtomUI 控件承担。

Space 的公开语义区域使用 `root`、`item` 和 `separator` 三个 Semantic Part；完整契约见 [Space Semantic Part 契约](semantic-part.md)。

主要源码入口：

- `src/AtomUI.Desktop.Controls/Space`
- `src/AtomUI.Controls/Space`（共享基类 `AbstractSpace` 与枚举）

## 2. 设计语言

`Space` 让同一组操作保持间距。`CompactSpace` 把关联输入、附加内容和按钮连接成一行或一列。
AntDesign、PrimeNG 和 Shadcn 共用布局和输入行为。间距、附加内容的背景与内边距取自当前设计语言、风格和密度的有效 Token。

## 3. API 与契约模型

| 入口 | 作用 |
| --- | --- |
| `Space.Children` | 直接承载控件。`SplitTemplate` 为相邻位置创建分隔控件，分隔控件不进入业务集合。 |
| `Space.Orientation`、`IsWrap` | 默认横向且允许换行。竖向按高度换列，关闭换行后内容可沿主轴溢出。 |
| `ItemSpacing`、`LineSpacing` | 同行相邻元素之间和相邻行之间的间距。`SizeType` 默认 `Small`，每个轴都可以用本地值单独覆盖。 |
| `ItemWidth`、`ItemHeight` | 固定布局槽的物理宽、高，默认 `NaN` 表示使用所需尺寸，换方向时宽高含义不互换。 |
| `ItemsAlignment`、`Justify` | 前者控制行内交叉轴对齐，后者逐行分配主轴剩余空间，默认均为 `Start`。枚举位于 `AtomUI.Controls`。 |
| `CompactSpace.Children` | 容纳支持紧凑拼接的控件，以及最多一个位于末尾的 `CompactSpaceFiller`。 |
| `CompactSpace.ItemSize` | 附加在直接子项上的 `Avalonia.Controls.GridLength`。横排控制宽度，竖排控制高度，默认 `Auto`。C# 使用 `GetItemSize`、`SetItemSize`。 |

`Space` 继承 `AtomUI.Controls.Commons.AbstractSpace`，`CompactSpace` 继承 `TemplatedControl`。
两者提供子项索引和方向导航，均未定义专属公开事件。

## 4. 行为与状态模型

- `Children` 决定子项顺序。分隔控件和末尾填充项不进入方向导航。主轴首尾是否回绕由导航请求决定。
- 隐藏的子项不占空间。只有同一行内相邻的可见业务项之间显示分隔符，换行时不会将分隔符留在行首或行尾。
- 紧凑组按可见业务项确定首尾。单个可见项保留四角。鼠标悬停、内部键盘焦点和主按钮的常驻策略独立决定层级。
  指针移开后若仍有焦点，接缝处保留焦点边框。焦点和指针都离开后，普通项恢复正常层级。
- `CompactSpace.SizeType` 默认 `Middle`，在模板优先级传给支持尺寸的子项。子项本地尺寸优先，移出后解除组的尺寸和拉伸设置。

## 5. 视觉与主题模型

`SpaceTheme.axaml` 为两个间距属性提供默认值和预设样式。`Space` 自行绘制背景、边框、圆角与虚线，
在 `Padding` 和 `BorderThickness` 合成的内框中布局。`root` 对应控件本身，`item` 和 `separator` 分别对应直接子项与分隔控件。

`CompactSpaceTheme.axaml` 提供 `Grid` 类型的 `PART_ContentLayout`。`CompactSpaceAddOnTheme.axaml`
根据 `SizeType`、`StyleVariant`、`Status` 和禁用状态设置外观。`Underlined` 的有效圆角为零。
`Custom` 可通过样式、模板绑定和本地值接管字号、圆角、内边距和最小高度。

## 6. 控件家族或集成关系

`CompactSpace` 支持组合按钮、输入框、选择器和拾取器等具备紧凑组协议的控件。`CompactSpaceAddOn`
可在组内承载前缀或后缀，调用方负责把样式变体和校验状态与相邻输入同步。普通内容布局使用 `Space`。

## 7. 兼容性不变量

保留业务子项的身份、索引和本地值。切换模板、增删子项或调整可用宽高时，分隔样式仍作用于模板根。
紧凑组按方向切换轨道，隐藏或移出的项不影响剩余项的宽高分配。非法填充项位置会在建立布局时抛出
`InvalidSpaceFillerUsageException`。

## 8. 专项模型

`CompactSpace.ItemSize` 可混合固定长度、内容自适应和星号权重。下例将剩余宽度的五分之二分配给区号，
五分之三分配给号码。若需保留末尾空白，可在末尾加入设置了星号权重的 `CompactSpaceFiller`。

```xml
<atom:CompactSpace>
    <atom:LineEdit Text="0571" atom:CompactSpace.ItemSize="2*" />
    <atom:LineEdit Text="26888888" atom:CompactSpace.ItemSize="3*" />
    <atom:Button Content="查询" atom:CompactSpace.ItemSize="80" />
</atom:CompactSpace>
```

## 9. 文档导航与验证策略

[实现原理](implementation.md)说明分行与槽位生命周期，[语义部件](semantic-part.md)说明专用样式入口，
[Token 设计](token.md)说明局部覆盖和尺寸优先级。[变更记录](changelog.md)包含 C# 迁移方式。
验收应覆盖横竖布局、换行临界宽度、动态集合、紧凑组焦点与命中、模板重挂，以及各内置风格的明暗和密度切换。

## 同行拉伸

设置 `ItemsAlignment="Stretch"`，水平流中自动高度的子项占满所在行高度，垂直流中自动宽度的子项占满所在列宽度。换行后分别计算。子项自身的显式尺寸、对齐和约束继续生效，默认仍为 `Start`。

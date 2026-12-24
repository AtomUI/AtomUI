# Space 桌面版实现原理

本文档描述 Space 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [Space 桌面版架构设计](overview.md)，Semantic Part 契约见 [Space Semantic Part 契约](semantic-part.md)，变化记录见 [Space Changelog](changelog.md)。涉及控件 Token 的实现应同时阅读 [Space Token 设计](token.md)。

## 1. 实现定位

普通布局使用 `AbstractSpace` 的分行算法，桌面 `Space` 提供分隔模板、间距资源和边框。
紧凑布局由 `CompactSpace` 管理轨道和拼接位置，沿用 Avalonia Grid 的尺寸计算。

## 2. 源码文件结构

| 位置 | 职责 |
| --- | --- |
| [共享布局](../../../../../src/AtomUI.Controls/Space/AbstractSpace.cs) | 布局属性、集合投影、索引、导航、测量与排列。`SpaceEnums.cs` 定义对齐和分布枚举。 |
| [Space](../../../../../src/AtomUI.Desktop.Controls/Space/Space.cs) | 交替排列的子项和分隔符、语义标记、间距与绘制。`Space.SemanticParts.cs` 声明生成器输入。 |
| [CompactSpace](../../../../../src/AtomUI.Desktop.Controls/Space/CompactSpace.cs) | 模板接入、增量维护轨道、方向与组内位置。 |
| [CompactSpaceItem](../../../../../src/AtomUI.Desktop.Controls/Space/CompactSpaceItem.cs) | 管理单个子项的拉伸、尺寸绑定、接缝偏移和层级。 |
| [CompactSpaceAddOn](../../../../../src/AtomUI.Desktop.Controls/Space/CompactSpaceAddOn.cs) | 连接位置和变体决定有效圆角。颜色、字号、内边距与最小高度来自[主题](../../../../../src/AtomUI.Desktop.Controls/Space/Themes/CompactSpaceAddOnTheme.axaml)。 |

## 3. 核心类职责

`Children` 是业务顺序的唯一来源。`Space` 直接使用子控件。启用分隔模板后，视觉树的偶数槽是业务项，
奇数槽是模板生成的分隔项。`CompactSpace` 把普通项放进 `CompactSpaceItem`，填充项直接进入 Grid。
内部 `ICompactSpaceAware` 协议传递方向、首中末位置、边框厚度与层级策略。

## 4. 状态与数据流

`Space` 在增删、替换和移动时只修改受影响的子项和间隙。模板变更时保留业务项，构建失败时先恢复纯业务树再抛出异常。
模板必须为每个间隙提供独立、尚未挂接的控件。`semantic-item` 和 `semantic-separator` 位于直接子控件上，
由生成的专用样式命中。移除子项时保留调用方预先添加的标记。

`CompactSpace` 中，Grid 坐标按集合位置确定。隐藏项对应零长度轨道，末尾填充项可分配空间，两者均不计入可见业务序号。
可见序号决定首尾圆角和拼接偏移。单项同时具有首、尾标志。

## 5. 生命周期与模板接入

| 建立 | 释放或恢复 |
| --- | --- |
| `Space` 挂载时建立单个间距 Token 监听 | 换档时切换资源键，脱树时释放监听并重置解析值。 |
| 缺少同一行前项时，为分隔符临时施加空裁剪 | 恢复入行、替换或移除时释放临时值，恢复调用方的裁剪。 |
| `CompactSpace` 从模板获取 `PART_ContentLayout`，为每个子项订阅属性变化 | 删除、替换、清空和换模板时解除订阅、模板父级、尺寸与对齐投影，并释放包装中的内容。 |
| 重新应用模板时重建槽位 | 同一轮布局内还原原模板时，若框架复用了模板树，则在测量时接回仍有效的 Grid。 |

## 6. 交互与事件处理

方向导航按业务集合查找，不遍历分隔符或包装层。`CompactSpace` 复用子项的属性通知，响应
`IsPointerOver`、`IsKeyboardFocusWithin` 和按钮类型的变化。对应槽位查询当前子项的层级策略，
激活层级为 1000，普通层级为 0。焦点在输入框内部切换时由整个子树的焦点状态决定。
`CompactSpaceAddOn` 忽略普通悬停，切换下划线变体时重算有效圆角。

## 7. 内部算法与关键流程

### 普通布局

测量与排列都先从可用尺寸扣除边框和内边距。主轴按方向选择宽或高，交叉轴使用另一维。
固定槽尺寸始终按物理宽高解释。首个可见项即使超长也直接开行，不产生空行。

启用分隔时，布局先计算后一个业务项和其前置分隔符一起所需的长度。两者都放得下时，
分隔符两侧各有一次 `ItemSpacing`，分隔符本身也参与行高、对齐和剩余空间分配。
需要换行时只把业务项放在新行。隐藏项及其前置分隔符都不计入行长。
省略的分隔符仍须能测量，才能在容器变宽后重新判断是否放得下。排列时分配空槽并临时裁剪，
防止有固定宽高的模板根在空槽外绘制。

每行的剩余长度 `R` 至少为零。设本行参与排列的元素数为 `n`，`Start`、`Center`、`End`
的起点偏移分别为 0、`R/2` 和 `R`。`Between` 在多项时将 `R` 分到 `n-1` 个间隙。
`Around` 的额外间隔为 `R/n`，首尾各取一半。`Evenly` 的首尾和内部额外间隔均为 `R/(n+1)`。
交叉轴对齐以当前行起点和行高计算。仅在行与行之间加入 `LineSpacing`。

### 紧凑布局

`GridLength` 直接写入列宽或行高。单项长度变化只更新对应轨道。集合或可见性变化从受影响位置的
前一个可见项开始，沿用它的可见序号，更新后续的坐标、轨道和首尾状态。换轴时清空旧方向的轨道。
包装层按子项实际边框和渲染缩放计算接缝偏移，复用已有平移变换，首项清除偏移。

## 8. 资源、性能与 AOT 边界

`SpaceTheme.axaml` 通过编译绑定将同一间距值投射到两个轴。常规布局不创建分隔符或裁剪字典。
紧凑组只给运行时加入的子项附加模板优先级的拉伸和尺寸，主题模板无法直接引用这些业务对象。
GridLength 解析、语义样式和 Gallery 尺寸示例使用强类型入口，不按私有方法名反射调用。

## 9. 维护不变量

业务顺序、逻辑树、视觉树和索引通知应一致。换行和隐藏不重建分隔模板。紧凑项被移出后，
不再响应原宿主的尺寸变化。模板和局部值拥有各自的优先级，清除局部值后按当前主题重新求值。

## 10. 测试与验证

使用 [Space 专项](../../../../../tools/performances/AtomUI.Performance/Suites/Space/SpaceStateVerification.cs)检查间距优先级、
紧凑位置、指针与焦点、填充项约束和移除行为。按改动补充临时验收，覆盖换行临界值、固定尺寸分隔符、
可见性、模板工厂异常、批量移动、弱引用回收和各设计语言的渲染。Gallery 需实际加载延迟内容并操作尺寸档与滑块。

## 交叉轴分配

`FinishLine` 在 Stretch 下使用当前行的最大交叉轴长度分配排列槽，主轴间隙、测量、换行和分隔符可见性不变。直接由 Avalonia 在槽内应用子项尺寸与对齐，避免写回子项属性。

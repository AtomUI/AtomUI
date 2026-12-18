# Descriptions 桌面版实现原理

本文档描述 Descriptions 桌面版的数据物化、媒体断点订阅、生成视觉子项、Semantic Part 节点映射、Grid 布局算法、边框状态同步和维护边界。公共设计与 API 契约见 [Descriptions 桌面版架构设计](overview.md)，完整 Semantic Part 公共契约见 [Descriptions Semantic Part 契约](semantic-part.md)，Token 语义见 [Descriptions Token 设计](token.md)，变化记录见 [Descriptions Changelog](changelog.md)。

## 1. 实现定位

Descriptions 的实现重点是把 `DescriptionItem` 集合转换为一组内部控件，并根据响应式列数、布局方向、边框模式、span 和填充规则写入 `PART_GridLayout` 的 row、column 和 column span。

本文档只描述 Descriptions 相关实现结构，不重新说明 `Grid`、`ResponsiveInt`、`TemplatedControl` 或 Token 系统的通用机制。

## 2. 源码文件结构

实现位于 `src/AtomUI.Desktop.Controls/Descriptions/`。

| 源码 | 职责 |
| --- | --- |
| `src/AtomUI.Desktop.Controls/Descriptions/Descriptions.cs` | 公开属性、当前集合、资源宿主、断点和网格布局 |
| `src/AtomUI.Desktop.Controls/Descriptions/DescriptionItem.cs` | 非视觉描述对象和本地集合 |
| `src/AtomUI.Desktop.Controls/Descriptions/DescriptionCell.cs` | 继承的模板输入、行高及边线计算 |
| `DescriptionDefaultItem.cs`、`DescriptionBorderedItemLabel.cs`、`DescriptionBorderedItemContent.cs` | 三类单元格的主题入口 |
| `Descriptions.SemanticParts.cs`、`DescriptionsToken.cs` | 语义部件定义和控件 Token |
| `src/AtomUI.Desktop.Controls/Descriptions/Themes/DescriptionsTheme.axaml` | 根表面、标题栏、内容框及网格 |
| `src/AtomUI.Desktop.Controls/Descriptions/Themes/DescriptionDefaultItemTheme.axaml` | 普通水平、普通纵向及带框纵向模板 |
| `src/AtomUI.Desktop.Controls/Descriptions/Themes/DescriptionBorderedItemLabelTheme.axaml` | 水平带框标签 |
| `src/AtomUI.Desktop.Controls/Descriptions/Themes/DescriptionBorderedItemContentTheme.axaml` | 水平带框内容 |

## 3. 核心类职责

`Descriptions` 根据当前数据源和布局维护网格。`DescriptionItem` 只承载标签、内容、跨度与填充状态，
不保存生成的视觉节点。`DescriptionCell` 统一处理行高和边线。`DescriptionDefaultItem` 还接收布局方向，
其余两个派生类型分别为水平带框的标签和值选择主题。

## 4. 状态与数据流

`ItemsSource ?? Items` 是唯一生效的序列。可观察且实现 `IReadOnlyList<DescriptionItem>` 的集合可以直接按索引读取。
其他序列在建立视图时生成有序条目列表。带位置的通知增量修改该列表，通知不提供位置或收到 Reset 时重新读取当前序列。
原生描述项保留原实例。普通对象按引用共享一份映射，两个绑定求值器分别以原始对象为数据上下文。
同一对象的最后一次引用移除时释放表达式，布局调整和条目移动保留表达式。

| 变更 | 响应 |
| --- | --- |
| Add / Remove / Replace | 只增删涉及位置的单元格，同时更新对应条目的资源宿主引用计数 |
| Move | 整块移动一个或多个条目的单元格，保留原实例及资源订阅 |
| 换源 | 释放原集合及其条目，再根据当前源建立视图 |
| `Label` / `Content` | 按引用找到所有出现位置，只更新改变的内容，不重建容器 |
| `Span` / `IsFilled`、断点或列数 | 重新计算位置和跨列，不重新枚举源 |
| `Layout` 或水平边框开关 | 重建不同形态的单元格，复用条目订阅 |
| 纵向边框、尺寸或冒号开关 | 由网格上的模板绑定传播至单元格，主题负责切换 |

## 5. 组合结构模型

### 控件角色图

```text
Descriptions
  PixelAlignedBorder#RootFrame
    StackPanel
      DockPanel#HeaderLayout
        ContentPresenter#ExtraPresenter
        ContentPresenter#HeaderPresenter
      PixelAlignedBorder#ContentFrame
        Grid#PART_GridLayout
          普通水平及两种纵向布局 → DescriptionDefaultItem
          水平带框布局 → DescriptionBorderedItemLabel + DescriptionBorderedItemContent

DescriptionDefaultItem (水平)
  DockPanel
    ContentPresenter#Label
    TextBlock#Colon
    ContentPresenter#Content

DescriptionDefaultItem (纵向无框)
  DockPanel
    StackPanel
      ContentPresenter#Label
      TextBlock#Colon
    ContentPresenter#Content

DescriptionDefaultItem (纵向带框)
  PixelAlignedBorder
    DockPanel
      ContentPresenter#Label
      PixelAlignedBorder#Separator
      ContentPresenter#Content

DescriptionBorderedItemLabel / DescriptionBorderedItemContent
  PixelAlignedBorder
    ContentPresenter#ContentPresenter
```

### 协作节点

| 节点 | 类型 | 来源 | 生命周期 owner | 影响的 public API | 稳定性 | 使用边界 |
| --- | --- | --- | --- | --- | --- | --- |
| 描述项 | `DescriptionItem` | 本地集合或数据源 | 调用方 | `Items`、`ItemsSource` | public | 同一条目可重复出现，控件型内容须独占父节点 |
| 标题栏 | `DockPanel` | 根模板 | `Descriptions` | `Header`、`Extra` | template-stable | 使用生成的标题栏、标题和附加区样式 |
| 数据网格 | `Grid` | 根模板 | `Descriptions` | `ColumnInfo`、`Span` | template-stable | 根模板保留 `PART_GridLayout`，子项由控件管理 |
| 单元格 | `DescriptionCell` 的派生类型 | 按位置生成 | `Descriptions` | `Layout`、`IsBordered`、`SizeType` | internal-observable | 通过语义样式定制标签和值，不直接引用内部类型 |

### 语义部件映射

`Descriptions` descriptor 包含 `root`、`header`、`title`、`extra`、`label` 和 `content`。root 由生成器隐式加入；其余 Part
使用 `SemanticPartAttribute` 声明。

静态根模板映射：

| Part | Marker 节点 | ContractType | 创建方式 |
| --- | --- | --- | --- |
| `header` | `HeaderLayout` | `DockPanel` | 根 ControlTemplate 静态创建。 |
| `title` | `HeaderPresenter` | `ContentPresenter` | 根 ControlTemplate 静态创建。 |
| `extra` | `ExtraPresenter` | `ContentPresenter` | 根 ControlTemplate 静态创建。 |

这些节点使用 `Classes.semantic-*="True"` 静态 marker。Header/Extra 为空只改变 `HeaderLayout.IsVisible` 或 presenter 内容，不
删除节点，因此三者均为 `Single + RuntimeCreated=false`。

运行时 item 映射：

| 模式 | `label` marker | `content` marker |
| --- | --- | --- |
| Horizontal + non-bordered | `DescriptionDefaultItem` 模板的 Label presenter | `DescriptionDefaultItem` 模板的 Content presenter |
| Horizontal + bordered | label cell 模板的 ContentPresenter | content cell 模板的 ContentPresenter |
| Vertical + non-bordered | `DescriptionDefaultItem` 模板的 Label presenter | `DescriptionDefaultItem` 模板的 Content presenter |
| Vertical + bordered | `DescriptionDefaultItem` 模板的 Label presenter | `DescriptionDefaultItem` 模板的 Content presenter |

四种模式的 target 类型统一为 `ContentPresenter`。水平 bordered 的 `DescriptionBorderedItemLabel` 和
`DescriptionBorderedItemContent` 仍负责 cell 的有效边框厚度，`Padding`、标签背景、前景色和行高
通过 `TemplateBinding` 传给内部 ContentPresenter，字号、字族、字重和字形沿视觉层级继承；外层 `PixelAlignedBorder` 只绘制边框。这样默认基线和用户
Semantic Setter 作用于同一个目标节点，`Padding` 是覆盖预设 cell padding，而不是在外层 padding 内再次叠加。

每个内部单元格在构造时添加 `semantic-scope-item`。各模板在 presenter 上静态声明
`Classes.semantic-label="True"` 和 `Classes.semantic-content="True"`。条目由集合动态生成，
因此这两个 Part 的数量都等于当前视图的条目数。嵌套的 Descriptions 拥有自己的网格作用域。

Selector 边界由 Avalonia 12 的真实模板关系决定：

- header/title/extra 的直接 `TemplatedParent` 是 `Descriptions`；对应生成 Style 封装单段 `/template/ .semantic-*` route，
  用户只在 Descriptions owner Style 中嵌套 `DescriptionsHeaderStyle`、`DescriptionsTitleStyle` 或 `DescriptionsExtraStyle`。
- `PART_GridLayout` 增加 `.semantic-scope-items`；每个直接生成的 item host 增加 `.semantic-scope-item`。两者只承担稳定 route，
  不进入 descriptor，也不表示额外公共 Part。
- label/content 的完整 route 为
  `/template/ .semantic-scope-items > .semantic-scope-item /template/ .semantic-label|content`。
- Avalonia 12 的普通 Style 支持多个 `/template/`；每段分别按直接 `TemplatedParent` 匹配。只有 ControlTheme 内嵌 Style 拒绝
  多个 template selector，本 route 不进入默认 ControlTheme Style。
- 不得使用 logical descendant。它会沿全部 LogicalParent 祖先匹配，并穿透 Extra 的 Button 或 content 中嵌套的同类型
  Descriptions。也不能使用内部类型 selector，或给 `.semantic-*` 添加 `ContractType` 类型前缀。

Semantic marker 只在 descriptor 声明和目标节点创建处出现。默认主题不能使用 `.semantic-*` 驱动 AtomUI 基线视觉，避免未
声明用户 Semantic Style 时引入额外动态 class selector activator。

## 6. 生命周期与模板接入

控件挂入视觉树后订阅最近的 `IMediaBreakAwareControl`。挂载和网格就绪两个条件都满足后才订阅集合、关联条目和建立单元格。
离开视觉树时解除媒体宿主订阅，释放集合及条目。重新挂载按最新数据和新宿主的断点恢复，不沿用上次断点。

模板失效时立即释放旧网格中的内容和订阅，即使新模板为空。重新应用模板后用新的名称作用域寻找网格。
如果测量前恢复同一模板，Avalonia 可以复用旧模板树而不触发 `TemplateApplied`。此时从仍然有效的模板树接回网格。

控件型内容必须先从旧单元格释放，再交给新单元格。已脱树的 `ContentPresenter` 可能将子节点保留到下一次模板更新，
只有确认该 presenter 仍由旧单元格拥有且子节点匹配时才清理它。

## 7. 交互与事件处理

标题和附加内容至少一个非空时显示标题栏。按钮、输入和焦点行为由嵌入的控件提供。
`Descriptions` 本身没有选择、编辑或弹层状态。

## 8. 内部算法与关键流程

1. 读取当前媒体宿主的断点。无宿主时取 `xxl`。默认列数在 `xs` 为 1、`sm` 为 2、`xxxl` 为 4，其余为 3。
   `ColumnInfo` 按该断点解析后至少取 1。
2. 以逻辑列为单位计算行内剩余空间。末项或 `IsFilled` 项取全部剩余空间，其他项的 `Span` 限制在 1 至剩余列数之间。
3. 普通项和纵向项的物理列与逻辑列相同。水平带框项从逻辑列 `c` 开始跨 `s` 列时，标签占物理列 `2c`，
   内容自 `2c + 1` 起跨 `2s - 1` 列。先限制逻辑跨度再换算，保证标签和值始终同排。
4. 移动时按每项的单元格数换算索引。`AvaloniaList.MoveRange` 向后移动时使用目标区间的末位，
   普通集合通知给出移动后的首位。标签和值必须作为连续区间一起移动。
5. 仅写入发生改变的行、列和跨度。行满后换行，末行一定填满。按尾部增删星号列与自动高度行，保留已有定义。
   末列不绘制右侧内边线，末行不绘制底部内边线，外轮廓由 `ContentFrame` 绘制。

## 9. 资源、性能与 AOT 边界

`DescriptionItem` 通过 `GenerateScopedResourceHost` 获得作用域资源宿主。按对象引用记录出现次数，
首次关联时取得资源令牌并订阅属性变化，最后一次移除时先退订再释放令牌。资源查找先访问当前控件，再回退至应用。
卸载后旧宿主的消息不能继续更新条目。

单次排版线性遍历条目和单元格。局部文本更新同样按引用扫描，以支持重复条目，避免为每个位置建立额外的常驻索引。
`SizeType`、`IsBordered` 和 `IsShowColon` 通过根模板的三个 `TemplateBinding` 传到网格，内部单元格继承这些值。
内层 Descriptions 的网格重新指定三项输入，隔离外层设置。资源使用生成的 Token 键，数据源只读取强类型描述项。

### Semantic Part 尺寸基线

Descriptions 实现 `ISizeTypeAware`，默认 `SizeType=Large`，只支持 `Large`、`Middle`、`Small`。它不实现
`ICustomizableSizeTypeAware`，也没有 `Custom` 尺寸分支或固定根 `Height` / `MinHeight`。

尺寸映射：

| 模式 | Large | Middle | Small |
| --- | --- | --- | --- |
| 非 bordered 根 Grid | `Spacing` RowSpacing | `SpacingSM` RowSpacing | `SpacingXS` RowSpacing |
| bordered label/content presenter | `ItemPaddingLG` | `ItemPadding` | `ItemPaddingSM` |

三档尺寸来自同一控件实例。验证时检查网格行距、带框 presenter 的有效内边距以及语义样式覆盖后的布局，
避免在外层单元格和内部 presenter 上重复增加内边距。

## 10. 维护不变量

- 单元格只属于当前模板和当前生效的源。按集合位置定位，按对象引用管理订阅。
- 每个已物化条目提供一对标签和值。水平带框布局的单元格数量为条目数的两倍，其余布局等于条目数。
- 标题栏隐藏时保留模板节点。`RootFrame` 覆盖标题及内容区，`ContentFrame` 只负责内容边框和裁剪。
- 内部类型及作用域标记不成为额外的公开部件。默认视觉和语义样式作用于相同的 presenter。

## 11. 测试与验证

按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)检查本地与外部集合的切换、
成组移动、重复引用、模板恢复、控件内容复用、资源更新和卸载回收。验证七档断点、四种布局、三档尺寸和六个语义部件，
包括嵌套控件隔离。Gallery 检查动态数据源、尺寸切换与响应式示例。修改主题或模板时覆盖内置设计语言的明暗和密度变种，
按发布风险验证 NativeAOT。

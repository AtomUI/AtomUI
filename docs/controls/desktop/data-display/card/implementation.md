# Card 桌面版实现原理

本文档描述 Card 桌面版的内容类型识别、Actions 同步、Grid 内容容器生命周期、Tabs 内容桥接、Semantic Part 节点映射、主题状态同步和维护边界。公共设计与 API 契约见 [Card 桌面版架构设计](overview.md)，完整 Semantic Part 公共契约见 [Card Semantic Part 契约](semantic-part.md)，Token 语义见 [Card Token 设计](token.md)，变化记录见 [Card Changelog](changelog.md)。

## 1. 实现定位

Card 的实现重点是把 Header/Extra/Cover/Content/Actions 组合成一个稳定面板，并根据直接内容类型选择不同 body 视觉。Card 自身不维护业务数据模型，也不管理 tab 选择、grid item 业务状态或 action 命令执行。

本文档只描述 Card 相关实现结构，不重新说明 `HeaderedContentControl`、`ItemsControl`、`TabControl`、`Skeleton`、Avalonia Grid 或 Token 系统的通用机制。

## 2. 源码文件结构

共享层 `src/AtomUI.Controls/Card/AbstractCard.cs` 定义内容槽、操作集合、加载指示器和无标题状态。
桌面实现位于 `src/AtomUI.Desktop.Controls/Card/`。根控件、操作区、元信息、网格和标签页各自维护对应的主题。
`Card.SemanticParts.cs` 和 `CardMetaContent.SemanticParts.cs` 声明公开样式入口。`CardToken.cs` 定义专属 Token，
取值规则由各设计语言包维护。

## 3. 核心类职责

| 类型 | 职责 |
| --- | --- |
| `Card` | 区分直接内容、传递尺寸和动效默认值、计算外框圆角、创建加载占位 |
| `CardActionPanel` | 将操作集合映射到等宽列，绘制背景和分隔线 |
| `CardGridContent`、`CardGridItem` | 生成或接收容器，管理容器准备期间建立的绑定 |
| `CardGridPanel` | 排列单元格，根据实际边界生成分隔线和悬停裁剪区 |
| `CardTabsContent` | 在外部数据源与声明集合之间选择一个来源 |
| `CardMetaContent`、`CardActionButton` | 分别提供元信息和操作按钮的主题边界 |

## 4. 状态与数据流

`ContentType` 从直接传入的内容推导。普通内容和 Meta 使用根主题的正文内边距，Grid 和 Tabs 各自处理三档尺寸。
内容替换时释放旧的尺寸、动效绑定。新内容如为 Grid 或 Tabs，使用模板优先级传递默认值，保留调用方本地值。
动态目标在模板应用前就可能存在，且同一内容下的嵌套控件不应收到这些默认值，因此绑定由 Card 管理，重套模板时不重建。

`Card.Actions` 是操作项的唯一来源。基类根据数量控制可见性。操作面板将增删、替换和移动事件直接应用到
`PART_GridPanel.Children`，遇到 Reset 则从当前集合重建，列数始终跟随项数。

`CardTabsContent.EffectiveItems` 返回 `TabItemsSource ?? Items`。模板将它绑定到 `PART_TabControl.ItemsSource`，
由 TabControl 观察集合变化、管理选择和生成内容。外部空集合仍是有效来源。

基类根据标题和附加内容统一更新标题可见性及无标题伪类。Card 在统一的尺寸分支选择标题高度、字体、内边距和正文内边距。Grid 与 Tabs 将外层正文内边距置零。
操作面板只在可见时启用配色、尺寸和文字过渡。模板绑定读取标题、正文和封面圆角。卡片与单格的悬停过渡由各自的主题管理。
条件样式的监听器应与所修饰的节点同寿命，避免旧模板通过持有者的属性或样式类订阅继续存活。

## 5. 生命周期与模板接入

- 标题与附加内容任一入口变化或套用模板时重新判断 `:headerless`。
- `PART_LoadingHost` 同时容纳正文呈现器和按需创建的 Skeleton。加载时隐藏正文，结束时移除 Skeleton。
  宿主失去模板父级时解除订阅并移除占位。仅暂时离树且模板仍有效时，保留模板关系。
- 操作面板按模板父级订阅与解除 `Actions.CollectionChanged`。更换面板模板时先从旧网格移除子项，避免重复挂载。
- 网格面板挂入逻辑树后同步行列定义，并观察原集合变化。更换集合或离树时释放订阅。每个面板使用自己的行列集合，
  共享定义对象，确保各面板独立初始化测量状态，定义宽高绑定仍然有效。
- 网格项准备、回收和离开原逻辑父级时释放旧状态。应用直接提供的容器在移除时可能跳过框架的容器清理回调。

## 6. Semantic Part 实现映射

Card 家族只为 `Card` 和 `CardMetaContent` 生成独立 descriptor。两个 owner 的 root 由生成器隐式加入；其余 Part 使用
`SemanticPartAttribute` 声明，并由内置 ControlTemplate 在模板初始化阶段静态设置 marker。

### 6.1 Card 映射

| Part | Selector class | ContractType | 真实节点 | 创建方式 | 数量与生命周期 |
| --- | --- | --- | --- | --- | --- |
| `root` | 无 | `Card` | Card owner | 用户或框架创建 | owner 生命周期内始终一个。 |
| `header` | `semantic-header` | `DashedBorder` | `HeaderFrame` PixelAlignedBorder | Card 根模板静态创建 | 模板实例内一个；headerless 只隐藏。 |
| `title` | `semantic-title` | `ContentPresenter` | `TitlePresenter` | Card 根模板静态创建 | 模板实例内一个；Header 为空时保留。 |
| `extra` | `semantic-extra` | `ContentPresenter` | `HeaderExtra` | Card 根模板静态创建 | 模板实例内一个；Extra 为空时保留。 |
| `cover` | `semantic-cover` | `Border` | `CoverFrame` | Card 根模板静态创建 | 模板实例内一个；Cover 为空时保留。 |
| `body` | `semantic-body` | `Border` | `CardContent` | Card 根模板静态创建 | 模板实例内一个；Loading 与 ContentType 切换不替换。 |
| `actions` | `semantic-actions` | `TemplatedControl` | `PART_ActionPanel` CardActionPanel owner 节点 | Card 根模板静态创建 | 模板实例内一个；Actions 为空时只隐藏。 |

`actions` marker 停留在 Card 根模板中的 action panel owner 节点。实现不得为了定制背景或分隔线连续进入
`CardActionPanel` 的第二个 ControlTemplate；默认 action panel theme 应把可公开视觉值投影到 marker owner 可以覆盖的属性。

### 6.2 CardMetaContent 映射

| Part | Selector class | ContractType | 真实节点 | 创建方式 | 数量与生命周期 |
| --- | --- | --- | --- | --- | --- |
| `root` | 无 | `CardMetaContent` | CardMetaContent owner | 用户或框架创建 | owner 生命周期内始终一个。 |
| `section` | `semantic-section` | `Control` | 标题与描述外层 DockPanel | Meta 根模板静态创建 | 模板实例内一个；内容为空时保留。 |
| `avatar` | `semantic-avatar` | `ContentPresenter` | `AvatarContentPresenter` | Meta 根模板静态创建 | 模板实例内一个；Avatar 为空时保留。 |
| `title` | `semantic-title` | `ContentPresenter` | `TitleContentPresenter` | Meta 根模板静态创建 | 模板实例内一个；Header 为空时保留。 |
| `description` | `semantic-description` | `ContentPresenter` | `DescriptionContentPresenter` | Meta 根模板静态创建 | 模板实例内一个；Content 为空时保留。 |

Card 与 CardMetaContent 的同名 `semantic-title` 通过 descriptor owner 和 owner-scoped Selector 隔离。marker 不传播到用户
`HeaderTemplate`、`ContentTemplate`、Avatar 控件模板或其他内容子树。

### 6.3 非 owner 边界

`CardGridContent`、`CardGridItem`、`CardTabsContent` 和 `CardActionButton` 不声明 Card 家族 descriptor：

- Card body marker 只表示主体 frame，不把运行时 ItemsControl container 或 TabControl 子树纳入 Card owner。
- Card actions marker 只表示操作组整体，不把单个 action 或 CardActionButton 模板纳入 Card owner。
- 这些 public 类型的 API、Theme 和生命周期保持独立；不能因为它们位于 Card 视觉树中就自动获得 Part identity。

所有 marker 使用静态 `Classes.semantic-*="True"`。默认 Card Themes 不以 `.semantic-*` 作为内部样式 selector，因此未声明
用户 Semantic Style 时不增加 selector activator、Binding、订阅或运行时 VisualTree 查询。

## 7. 交互与事件处理

Card 自身不处理 keyboard、focus、pointer capture、drag/drop 或 popup 事件。

交互路径主要由主题和内部控件负责：

- `IsHoverable` 通过 selector 设置光标、悬停阴影和外边框画笔。悬停时以卡面背景作为外边框画笔，保留边框厚度和原有绘制路径。启用动效时，画笔与阴影共用 `StateTransitionDurationFast`。
- `CardGridPanel` 从已排布的格子边界生成内部行列分隔线。相邻格子贡献的边界组成一条非零填充路径，共用一次填充，外围由 Card 画外框，标题由 `HeaderFrame` 画下分隔线。分隔线显示在网格内容上方。Grid item 的悬停层在网格范围内改变不透明度。
- `CardActionPanel` pointer over 改变 Foreground。
- `CardActionButton` pointer over 改变 IconBrush。
- Tab 选择由内部 `TabControl` 处理。
- Loading 状态由 `AbstractCard` 创建并持有的加载指示器（Desktop 为 `Skeleton`）处理。

网格和单格的悬停开关共同控制装饰层。悬停层与分隔线均不参与命中测试。集合变更不执行业务命令。

## 8. 内部算法与关键流程

### 8.1 ContentType 配置

内容类型配置必须先释放旧内容状态绑定，再按当前直接内容设置内部状态：

```text
CardMetaContent -> Meta
CardTabsContent -> Tabs + bind state
CardGridContent -> Grid + bind state
others/null -> Default
```

`Default` 回退是必要状态，防止从 Grid/Tabs/Meta 切回普通内容后主题仍保留旧 padding、border 或 corner radius 分支。

### 8.2 Header 边框和内容圆角

外框直接绑定 `BorderThickness`，无边框主题将其默认值设为零。标题分隔线只取下边厚度，网格卡也保留标题分隔线。
网格内容将下圆角置零，其他内容使用完整圆角。外框、操作栏和 BorderBeam 共用有效圆角，厚度或有效圆角变化时通知宿主。

### 8.3 Headerless 伪类

Headerless 条件：

```text
Header == null
&& HeaderTemplate == null
&& Extra == null
&& ExtraTemplate == null
```

该伪类只表示 Header 区域是否有可展示入口，不受 Cover、Content、Actions 或 Loading 影响。

### 8.4 Grid item 准备和清理

生成项由 ItemsControl 处理内容和模板。显式容器使用自身内容，允许网格提供默认模板。每格用模板优先级接收尺寸和动效，
禁用状态遵循 Avalonia 的有效启用状态。`PrepareCardGridItem` 可以把扩展订阅加入该格持有的 `CompositeDisposable`。
`Row`、`Column` 和两个跨度属性通过 `AddOwner` 复用 Grid 附加属性，切换读写入口只产生一次实际变更。
行列定义变化时，面板通知 Grid 重新计算已有子项的有效位置和跨度，保留绑定里的原始请求。
分隔线和悬停裁剪都按本次排列后的边界计算。

### 8.5 Actions 渲染

`CardActionPanel` 使用 `UniformGrid` 均分 action。Render 阶段用当前网格子项的 bounds 绘制：

- 顶部横线。
- 每个非最后 action 右侧纵向分隔线。

分隔线颜色和粗细来自 `BorderBrush` 和 `BorderThickness.Left`。

## 9. 资源、性能与 AOT 边界

Card 不依赖运行时反射发现模板结构。模板协作通过固定 part 名称、强类型控件和 Avalonia property binding 完成。

资源与生命周期边界：

- `CardToken` 通过 token generator 注册，Theme 通过 `CardTokenResource` 使用。
- `CardActionButton`、`CardGridItem`、`CardMetaContent` 等是 Visual 控件，Token resource 由主题和视觉树生命周期管理。
- 动态内容的绑定由 Card 在替换时释放，容器的绑定与扩展订阅由对应单元格一起释放。
- 不在 layout hot path 中读取全局资源或创建反射路径。
- Semantic descriptor 由 Generator 静态生成，marker 随模板节点一次性初始化；Control 包运行时不查询 registry，也不扫描
  VisualTree。
- Card 和 CardMetaContent 的 marker 都位于既有静态节点，不创建额外 Visual、Binding、订阅或跨 VisualRoot host。
- Frame 作为既有边框节点直接承载内容，不新增视觉节点；该结构同时避免内部 Header/Actions 分隔线覆盖外框。
- 加载指示器只在 `IsLoading` 为真且模板已应用时创建，加载结束或重新应用模板时移除并丢弃；不加载的 Card 在 body 内只有 `PART_LoadingHost` 与内容呈现器两个节点。

AOT 边界：

- 不新增字符串 path binding、`ReflectionBinding`、assembly scan、`Activator.CreateInstance(Type)` 或动态成员访问。
- API 与 Token 契约由控件文档、源码 public surface、Token 类型或生成数据维护。
- Card 的动态内容同步只使用 `AvaloniaProperty` 强类型绑定。

## 10. 维护不变量

内部重构必须保持以下不变量：

- `ContentType` 必须覆盖 Meta、Grid、Tabs 和 Default 四个分支。
- 重新配置内容类型前必须释放旧内容状态绑定。
- `CardGridContent` 的行列定义 wrapper 必须读写 `ColumnDefinitionsProperty` 和 `RowDefinitionsProperty`。
- `PrepareCardGridItem` 传入的 `CompositeDisposable` 必须有清理路径。
- `CardActionPanel` 换模板时必须清空旧 panel children，避免 action visual 同时挂到多个父级。
- 标签页只绑定一份有效数据，页签切换和容器生成由内层 TabControl 负责。
- 清空操作或标签集合后不能保留旧项。使用外部源时保留声明集合以便恢复。
- 空实现或薄实现的主题语义类型不能随意删除。
- `Card` descriptor 必须只包含 `root/header/title/extra/cover/body/actions`，`CardMetaContent` descriptor 必须只包含
  `root/section/avatar/title/description`。
- Card 与 CardMetaContent 的同名 title marker 必须由 owner Selector 隔离，不能使用类型前缀编码 Part identity。
- headerless、空 Cover、空 Actions、Loading 和 ContentType 切换只能改变内容或可见性，不能改变静态 Part cardinality。
- 加载指示器只能在 `IsLoading` 为真期间存在，默认 Card 的视觉树不得出现 Skeleton；`IsContentVisible` 恒等于 `!IsLoading`。
- 根 Frame 必须承载 Card 内部 DockPanel，使 Header 与 Actions 分隔线从外框内缘开始；不得恢复为同级覆盖绘制。
- Borderless 的零边框必须保留为 Theme 默认值，不能在 C# 派生状态中阻止 owner-scoped root style 覆盖 `BorderThickness`。
- Card actions marker 不能进入 internal CardActionPanel 的第二个模板边界；Grid、Tabs 和 action child 不得被 Card owner 穿透。
- 默认 Card Themes 不得消费 `.semantic-*`，避免为未使用该能力的 Card 增加动态 selector 成本。
- 布局型 Semantic Style 必须建立在一套完整的 `SizeType` 分支上；未覆盖属性继续使用该分支的 Token 基线，不得在示例中
  局部拼接不同尺寸档位的 Header `MinHeight`、字体与 Padding。

## 11. 测试与验证

验证范围：

- 临时验收覆盖 CardGridContent 行列定义 wrapper、ContentType 回退、旧内容 SizeType 绑定释放、GridItem container disposable 释放。
- 临时验收覆盖 Frame 内缘布局、Borderless 默认无边框，以及 owner-scoped root style 可恢复 Borderless 外框。
- 临时验收覆盖 Skeleton 仅在加载期间存在、加载切换后内容恢复、Actions 同步与面板可见性、Headerless 随 Header/Extra 变化，以及默认 Card 不含 Skeleton 视觉元素。
- 临时验收共享基类的加载指示器按需创建与移除、快速切换无残留、重新应用模板、缺少宿主时不创建、Actions 钩子与可见性、Headerless 判定。
- 临时验收覆盖  `Card` 与 `CardMetaContent` descriptor、静态 marker、真实模板 cardinality、Headerless、Loading、Meta/Grid/Tabs、动态 Actions 和同名 title owner 隔离。
- Gallery Card 示例：Basic、NoBorder、Simple、CustomizedContent、CardInColumn、GridCard、InnerCard、LoadingCard、WithTabs、MoreContentConfiguration 和 `v6.1.3` Semantic Part 样例。
- 临时验收 Card ShowCase 页面结构、本地化、源码片段和语义样例尺寸基线。
- 修改运行时代码时按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)验收相关行为。
- Gallery 示例或源码片段变更临时验收对应页面。
- Semantic Part 验证覆盖两个 descriptor、静态 marker、空区域、Loading、Meta/Grid/Tabs、动态 Actions、owner 隔离和未声明
  owner 排除边界。
- 文档改动运行 `git diff --check`，并检查相对链接存在。

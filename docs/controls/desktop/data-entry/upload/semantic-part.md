# Upload Semantic Part 契约

本文档定义 `Upload` 对应用公开的 Semantic Part、Selector、类型约束、数量语义和定制边界。整体设计见
[Upload 桌面版架构设计](overview.md)，真实模板与容器生命周期见
[Upload 桌面版实现原理](implementation.md)，系统级规则见
[AtomUI Semantic Part 系统设计](../../../../architecture/systems/theming/semantic-parts.md)。

Ant Design 6 的 Upload Semantic DOM 包含 `root`、`list`、`item` 和 `trigger`。AtomUI 的 `Upload` 公开其中能够由
同一 owner-relative route 稳定表达的 `root`、`list` 与 `item`。触发入口不作为 Part 公开：Text/Picture 的触发入口位于
list 之外，PictureCard/PictureCircle 的触发入口作为 list 换行流的尾随元素位于 list 之内，两类位置不能由同一个稳定
`SelectorRoute` 表达。触发入口通过 public `UploadTrigger` 自身定制，不使用宽泛 descendant selector，也不穿透用户提供的
`TriggerContent` 子树。

## 1. Semantic Parts

### 1.1 `Upload`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `Upload` |
| Part | `root` |
| Selector | owner，不添加 `.semantic-root` |
| SelectorRoute | 不适用 |
| ContractType | `Upload` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `Upload` 控件本身 |
| 职责 | 文件列表、触发区、输入管线、上传调度、Form 值投影和生命周期的 owner，也是 `list` 与 `item` 生成 Style 的 owner scope。 |
| 相关 API | `Files`、`TriggerContent`、`ListType`、`IsListVisible`、`ItemTemplate`、`ItemActions` |
| 相关 Token | 无专属根 Token；根模板间距使用 SharedToken `SpacingXS` |
| 稳定性 | stable since 6.2.0 |

#### `list`

| 字段 | 值 |
| --- | --- |
| Owner | `Upload` |
| Part | `list` |
| Selector | `.semantic-list` |
| SelectorRoute | `/template/ .semantic-list` |
| ContractType | `ItemsControl` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | `UploadTheme.axaml` 两套根模板（Text/Picture 与图片墙）中的 `UploadList#PART_UploadList`（internal） |
| 职责 | 当前 `ListType` 的唯一文件列表，内部拥有滚动边界。 |
| 相关 API | `ListType`、`IsListVisible`、`ListMaxHeight`、`ListScrollBarVisibility`、`ItemTemplate`、`ItemActions` |
| 相关 Token | 条目尺寸与间距 Token，见 [Upload Token 设计](token.md) |
| 稳定性 | stable since 6.2.0 |

#### `item`

| 字段 | 值 |
| --- | --- |
| Owner | `Upload` |
| Part | `item` |
| Selector | `.semantic-item` |
| SelectorRoute | `/template/ .semantic-list > .semantic-item` |
| ContractType | `TemplatedControl` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | `UploadListItem`（internal，派生自 `ContentControl`），由 `UploadList` 为每个文件创建 |
| 职责 | 一个 `UploadFile` 的条目容器，`DataContext` 为该文件；承载默认条目内容或 `ItemTemplate`。 |
| 相关 API | `Files`、`ItemTemplate`、`ItemActions`、`UploadFile.Status` |
| 相关 Token | `TextListItemMargin`、`TextListItemPadding`、`PictureListItemMargin`、`PictureListPreviewerSize`、`PictureCardSize` 等 |
| 稳定性 | stable since 6.2.0 |

## 2. Part 说明

### 2.1 `root`

每个 Upload 实例恰好一个 root。root 定制直接使用 `Upload` 的 public 控件契约，例如尺寸、对齐、透明度、裁剪、Classes 和
实例 Styles。内置模板不把 `Background`、`BorderBrush`、`BorderThickness`、`CornerRadius` 或 `Padding` 投影为独立根
frame，这些属性不构成 root 的表面绘制保证。应用需要完整替换根表面时，提供自己的 ControlTheme，并同时实现本文定义的
`list` 和 `item` marker 契约。

### 2.2 `list`

四种 `ListType` 都由同一个 internal `UploadList` 实现，公共 `ContractType` 使用最低稳定 public 类型 `ItemsControl`。
应用可以稳定设置 `Background`、`Padding`、`Margin`、尺寸、对齐、透明度等 `ItemsControl`/`TemplatedControl` 属性，
不得依赖 `UploadList`、`PART_UploadList`、`PART_ItemsPresenter` 或内部 `ScrollViewer` 的具体类型与名称。

每个内置 Upload 模板恰好实例化一个 list 节点。`IsListVisible=false` 在四种 `ListType` 下都只隐藏 item 容器，list 节点
保持存在且 marker 不移除；Text/Picture 中隐藏后触发区之后不留列表间距，图片墙中 list 继续承载尾随触发入口。cardinality 始终为 `Single`。在 Text/Picture
与 PictureCard/PictureCircle 之间切换 `ListType` 会重新选择根 ControlTemplate，新模板继续提供相同的 `semantic-list` 契约；
在同一组内切换只改变条目容器主题。布局型 Setter（`Padding`、`MaxHeight`
等）作用于 list 自身，滚动边界仍在 list 内部；Text/Picture 的触发区不随列表滚动，图片墙的尾随入口与卡片同在 list 的换行流中。

### 2.3 `item`

`item` 表示每个真实 `UploadFile` 对应的条目容器。四种 `ListType` 使用同一个容器类型 `UploadListItem`，按 `ListType`
选择不同的带 key 容器主题（`UploadTextListItemTheme`、`UploadPictureListItemTheme`、`UploadPictureCardListItemTheme`、
`UploadPictureCircleListItemTheme`）；`ItemTemplate` 不为空时容器显示该模板并设置 `:custom-content`，marker 不变。

item marker 在 `UploadList.CreateContainerForItemOverride` 创建容器时通过生成的 `UploadSemanticParts.ItemClass` 一次性
添加。文件状态变化只切换容器伪类和内部内容，不替换容器，因此 marker、route 和应用 Semantic Style 在状态变化期间保持
稳定。

`item` 明确不包含以下节点：

- 任何触发入口，包括 PictureCard/PictureCircle 位于 list 换行流末尾的尾随入口；它由 `UploadPictureWrapPanel` 自有的
  presenter 承载，不在面板 `Children` 中，不进入 `Files`。
- 条目内部的缩略图、文件名、状态文本、进度条和动作按钮；这些节点不构成公共 Part。
- 用户 `TriggerContent` 或 `ItemTemplate` 生成的子树。

## 3. Selector 用法

应用侧先限定 Upload owner，再使用生成的 Style 类型进入 Part，不手写模板路径：

```xml
<Style Selector="atom|Upload.semantic-demo">
    <Setter Property="MaxWidth" Value="560" />
    <Setter Property="Opacity" Value="0.94" />

    <atom:UploadListStyle x:SetterTargetType="ItemsControl">
        <Setter Property="Background" Value="#08000000" />
        <Setter Property="Padding" Value="8" />
    </atom:UploadListStyle>

    <atom:UploadItemStyle x:SetterTargetType="TemplatedControl">
        <Setter Property="Opacity" Value="0.72" />
    </atom:UploadItemStyle>
</Style>
```

`UploadListStyle` 与 `UploadItemStyle` 位于 `AtomUI.Theme.Styling`，由生成器根据 `Upload.SemanticParts.cs` 静态生成。
`x:SetterTargetType` 只提供 Setter 的 AXAML 编译期类型上下文，不参与 `.semantic-*` 匹配；类型必须分别兼容
`ItemsControl` 与 `TemplatedControl`。

owner selector 可以继续包含业务 class、属性或伪类。例如只在 PictureCard 模式下设置 list padding：

```xml
<Style Selector="atom|Upload[ListType=PictureCard].semantic-demo">
    <atom:UploadListStyle x:SetterTargetType="ItemsControl">
        <Setter Property="Padding" Value="12" />
    </atom:UploadListStyle>
</Style>
```

## 4. 状态与数量语义

| ListType | list | item 容器主题 | 触发入口位置 | 尺寸基线 |
| --- | --- | --- | --- | --- |
| `Text` | `UploadList`，`StackPanel` 纵向排列 | `UploadTextListItemTheme` | list 外 | 内容高度、Text 条目 Token 与 Shared spacing |
| `Picture` | `UploadList`，`StackPanel` 纵向排列 | `UploadPictureListItemTheme` | list 外 | `PictureListPreviewerSize` 与 `PictureListItemMargin` |
| `PictureCard` | `UploadList`，`UploadPictureWrapPanel` 换行排列 | `UploadPictureCardListItemTheme` | list 换行流的尾随元素 | `PictureCardSize`、`SpacingXS` 间距 |
| `PictureCircle` | `UploadList`，`UploadPictureWrapPanel` 换行排列 | `UploadPictureCircleListItemTheme` | list 换行流的尾随元素 | `PictureCardSize`、按尺寸计算的圆形圆角 |

Upload 不实现 `SizeType`。Semantic Style 总是在当前 `ListType` 已选定的完整 Token/模板尺寸基线上叠加 Setter；应用不得
把 PictureCard/PictureCircle 的固定卡片尺寸假定为 Text/Picture 的默认尺寸，也不得通过 Semantic Part 绕过 `ListType`
的条目主题选择。

| 文件状态 | item marker | 容器伪类 |
| --- | --- | --- |
| `Ready` | 保留 | `:ready` |
| `Queued` | 保留 | `:queued` |
| `Uploading` | 保留 | `:uploading` |
| `Succeeded` | 保留 | `:succeeded` |
| `Failed` | 保留 | `:failed` |
| `Cancelled` | 保留 | `:cancelled` |
| `Rejected` | 保留 | `:rejected` |

图片文件另有 `:image`，显示 `ItemTemplate` 时有 `:custom-content`。这些伪类是 internal 容器的主题实现细节，应用通过
`UploadItemStyle` 定制 item 时不依赖它们的名称。

数量：空列表允许零个 item；非空列表中每个 `UploadFile`（含 `Rejected` 文件）恰好一个 marker，`semantic-item` 的数量
等于 `Files.Count`，不含触发入口。

## 5. 定制边界

- `UploadTheme.axaml` 的两套根模板都必须在实际 list 控件上静态声明 `Classes.semantic-list="True"`。
- `item` marker 只由容器创建路径添加，不在 prepare/clear 或状态变化时反复增删。
- 触发入口不能获得 `semantic-item` marker，否则会被错误计入 item cardinality。
- AtomUI 内置主题不使用 `.semantic-list` 或 `.semantic-item` 实现默认视觉；marker 只服务应用 Semantic Style、Gallery
  Preview 和构建期契约验证。
- 应用替换 Upload ControlTheme 时，负责在每个模板变体中实现相同 marker、route、ContractType 和 cardinality。
- `ItemTemplate` 只替换条目内容，不替换 item 容器；应用不需要也不应在自定义模板中添加 `semantic-item`。
- `UploadTrigger`、`UploadDropZone` 与 `UploadDefaultDropArea` 是独立 public 控件；应用通过这些控件自身的 API/Style
  定制触发与拖放表面，不把它们当作 Upload 的模板内部 Part。

## 6. 兼容性与验证

兼容性：删除或重命名 Part、修改 route、收窄 ContractType、把触发入口纳入 item 或改变 cardinality，都属于公共主题 API 的
破坏性变更。

资源、性能与 AOT：Semantic Part 不增加反射、运行时 descriptor 扫描、订阅、timer、DynamicResource 或 C# binding。
descriptor、Style 类型、class 常量和注册信息由 Source Generator 静态生成；`list` 是一个静态 AXAML marker；`item` 只在
容器创建时追加一个 class，不在 measure、arrange、render、进度更新或状态变化热路径分配对象；route 只跨一个 `/template/`
边界和一个直接 logical child 边界。AOT 注册遵循 [TypeMap 注册管线](../../../../architecture/foundations/aot-typemap-registration.md)。

验证要求：

- descriptor 测试验证 `root`、`list`、`item` 的名称、route、ContractType、cardinality、RuntimeCreated、StyleType 和
  `Since`。
- 主题测试验证两套 Upload 根模板都使用静态 `Classes.semantic-list="True"`，且不存在字面量 semantic class。
- 控件测试覆盖 Text、Picture、PictureCard、PictureCircle：每个模式恰好一个 list，`semantic-item` 数量等于
  `Files.Count`，触发入口没有 item marker。
- 生成 Style 测试验证 `UploadListStyle` 与 `UploadItemStyle` 通过完整 route 命中真实运行时节点。
- Gallery 高亮验证 root/list/item 的 adorner 数量，并验证离开 Semantic Parts 页签后释放高亮会话。
- 具体控件按[单元测试与验收规范](../../../../engineering/development/test-value-and-lifecycle.md)临时验收。

# Gallery ShowCase Design Pattern

本文档约定 AtomUI Gallery 控件 ShowCase 页面的稳定结构。标准控件页面面向示例浏览，直接展示 `ExamplesContent`；API 和 Design Token 表不再由 Gallery 收集或保留，相关契约回到控件文档、源码 public surface、Token 类型和生成数据维护。

采用 Semantic Part 的页面通过独立 `Semantic Parts` Tab 展示公共视觉契约。该 Tab 是公共视觉契约的交互式检查工具，
不属于 API/Design Token sidecar，也不能恢复页面私有场景 controller。完整设计见
[Semantic Part Gallery Preview](semantic-part-preview.md)。

## 页面模型

> **已更新**　以已验收的 [Button](../../../controlgallery/AtomUIGallery/ShowCases/General/Button/Views/ButtonShowCase.axaml) 为桌面样板。设计依据见 AtomUI.GalleryKit 仓库 `docs/architecture/gallery-standard/showcase.md`。本页记录 AtomUI 产品层的接法，[逐页记录](../../developments/progress/2026-12-23-gallery-showcase.md) 汇总迁移差异和验证结果。

```text
ShowCase UserControl
  ExamplePage
    GalleryShowCaseHost 或 GalleryStickyTabsHost
      Header → GalleryShowCaseHeader
      ExamplesContent 或 Content → ExampleReader
        ShowCasePanel Name="ExamplesContent"
          ShowCaseItem → DeferredContentTemplate
```

按 [GalleryKit 接入说明](../overview.md#接入-gallerykit) 声明 `gallery` 和 `product`，用 `xmlns:v="using:AtomUIGallery.Workspace.Views"` 引入产品层布局。[ExamplePage](../../../controlgallery/AtomUIGallery/Workspace/Views/ExamplePage.axaml) 是 Grid。这样示例与页面之间没有额外的 UserControl，源码查询仍能取得原视图全名。它集中提供页头、阅读工具、外层滚动和卡片主题。示例自己的 TabStrip 不继承页面工具。

仅含示例的页面使用一个带操作区的“示例”页签。以下结构节选自 Window，省略业务演示和其余卡片。

```xml
<v:ExamplePage Classes="examples">
    <gallery:GalleryStickyTabsHost StickyContentPadding="28,0,28,0">
        <gallery:GalleryStickyTabsHost.Header>
            <gallery:GalleryShowCaseHeader
                Title="Window"
                Category="{product:WindowShowCaseLangResource ComponentCategory}"
                Status="{product:WindowShowCaseLangResource ComponentStatusStable}"
                Subtitle="{product:CaseNavigationLangResource General_Window}"
                Description="{product:WindowShowCaseLangResource PageDescription}"
                Namespace="AtomUI.Desktop.Controls"
                Package="AtomUI.Desktop.Controls"
                BaseClass="Window" />
        </gallery:GalleryStickyTabsHost.Header>
        <gallery:GalleryStickyTabsHost.StickyContent>
            <atom:TabStrip SelectedIndex="0">
                <atom:TabStripItem Content="{gallery:SemanticPartPreviewLangResource ExamplesTabLabel}" />
            </atom:TabStrip>
        </gallery:GalleryStickyTabsHost.StickyContent>
        <v:ExampleReader>
            <gallery:ShowCasePanel Name="ExamplesContent"
                                   LayoutMode="Rows" MaxColumns="2" MinItemWidth="320" ColumnGap="16" RowGap="16"
                                   IsScrollEnabled="False" ContentMargin="0" IsDeferredLoadingEnabled="True"
                                   InitialDeferredLoadItemCount="1" DeferredLoadBatchSize="2" DeferredLoadViewportBuffer="24">
                <gallery:ShowCaseItem Classes="lead" Span="Full" HorizontalContentAlignment="Center"
                                      Title="{product:WindowShowCaseLangResource BasicTitle}"
                                      Description="{product:WindowShowCaseLangResource BasicDescription}"
                                      IsDeferredContentEnabled="True">
                    <gallery:ShowCaseItem.DeferredContentTemplate>
                        <DataTemplate x:DataType="vm:WindowViewModel">
                            <!-- Window demo -->
                        </DataTemplate>
                    </gallery:ShowCaseItem.DeferredContentTemplate>
                </gallery:ShowCaseItem>
            </gallery:ShowCasePanel>
        </v:ExampleReader>
    </gallery:GalleryStickyTabsHost>
</v:ExamplePage>
```

提供语义部件时改用 `GalleryShowCaseHost`，由宿主生成两个页签。阅读器和面板保持不变。标准内容页不创建 `ScenarioTabs`、`ScenarioContentHost`、场景控制器或 API 与 Design Token 页签。

Icon 与 Palette 只使用 `ExamplePage` 的页头和主题，保留各自的场景切换。Icon 给虚拟化图标区分配有限高度，Palette 由吸顶宿主滚动色阶。两个页面均不创建示例目录或阅读切换。

## 编排与阅读

- 首项标记 `Classes="lead" Span="Full"`。首项先预览再说明，后续卡片按声明顺序从左到右配对。依赖容器宽度的控件使用 `Span="Full"`，仅需更宽槽位的卡片设置 `MinColumnWidth`。所有卡片通栏时用 `MaxColumns="1"`。阅读器只在当前宽度能容纳相邻两张可配对卡片时提供分栏切换。
- 首卡、普通卡、专注阅读和放大预览共用主题的中性灰底 `GuideCode`。示例默认不加额外背景或渐变。只有幽灵按钮、透明度、背景刷等依赖底色才能说明效果的用法，才在演示内部提供局部背景。
- 小型独立演示可在卡片上设 `HorizontalContentAlignment="Center"`。单个输入控件可给卡片增加 `field` 类，将演示承载区限宽到 420 DIP。保留控件的真实尺寸、主题与响应式行为。
- 阅读器默认给预览保留 520 DIP。表格或宽画布按需设置 `MinPreviewWidth="760"`。右栏从该宽度开始增长至 200 DIP，44 DIP 起显示序号，112 DIP 起加入短标题，168 DIP 起显示完整目录并收起吸顶栏中的重复入口。
- 目录和源码使用同一张卡片。条件示例用 `v:ExampleReader.IsAvailable` 表达可用性，参见 ImagePreviewer。可见序号连续重排，源码始终使用原视图全名、面板名、声明下标和原 SourceKey。不要将目录序号写入源码键。
- 浏览时操作卡片会选中该示例。只切换模式时保持仍有效的偏移，专注内容过短时暂时收敛，返回浏览后恢复。主动换项后返回浏览应露出目标卡片。保留已加载的演示和输入，目录标题一次测量，源码查看器按需加载。

## 放大布局策略

`ShowCaseItem.ZoomContentLayout` 使用 `ShowCaseZoomContentLayout`，默认值为 `Natural`，保留自然尺寸居中的展示行为。

- `Natural`：以舞台宽度和无界高度测量，按不超过舞台的期望尺寸分配居中的排列槽。按测量约束铺满宽度的内容仍重新布局铺满。
- `Stretch`：使用舞台的可用宽高测量，并提供完整舞台排列槽。内容自身的 Width/Height、Min/Max、Margin 和对齐继续生效；不修改尺寸属性或添加 RenderTransform 缩放。

需要有效展示面积的空画布、水印区域或受限滚动内容，应在示例卡片声明策略，而不是根据控件类型、对齐属性赋值来源或旧卡片宽度推断：

```xml
<gallery:ShowCaseItem ZoomContentLayout="Stretch" IsDeferredContentEnabled="True">
    <gallery:ShowCaseItem.DeferredContentTemplate>
        <DataTemplate x:DataType="x:Object">
            <Border Height="300" HorizontalAlignment="Stretch" />
        </DataTemplate>
    </gallery:ShowCaseItem.DeferredContentTemplate>
</gallery:ShowCaseItem>
```

放大期间修改策略会重新测量和排列同一内容实例。舞台通过编译型 AXAML 绑定读取源卡片策略，关闭后清除源引用并归还内容。
重新应用 Overlay 模板时，必须先清除旧舞台的视觉子级，再将同一内容实例交给新舞台；内容的逻辑挂载仍遵循源卡片的资源作用域。

## Semantic Parts Tab 范式

Semantic Part 接入页面迁移到 GalleryKit 统一提供的 `GalleryShowCaseHost`，由页面提供原 Examples 内容和
`SemanticPartsContentTemplate`：

```text
GalleryShowCaseHost
  GalleryStickyTabsHost
    Header
      GalleryShowCaseHeader
    StickyContent
      TabStrip
        Examples
        Semantic Parts
    Content
      当前 Tab 内容
```

页面编写只承担以下契约：

- Examples 保持默认 Tab，原有 `ShowCasePanel` 和 deferred item 不变。
- 只有页面提供 `SemanticPartsContentTemplate` 时才显示 Semantic Parts Tab。
- 没有 Semantic 内容的页面不创建空 TabStrip 或 sticky 行。
- 页面不得直接创建 Preview、高亮会话或 Adorner，也不得手写 Tab 切换 code-behind。

Button 是首个完整接入样例，但不拥有 Tab、Preview、descriptor 读取或 Adorner 架构。

真延迟创建、owner-scoped 目标解析、Popup、Adorner 释放、性能预算和完整验证矩阵统一由
[Semantic Part Gallery Preview](semantic-part-preview.md) 定义。

## Header 范式

Examples-only 页面在 `GalleryStickyTabsHost.Header` 中使用 `GalleryShowCaseHeader`；启用 Semantic Parts 的页面在
`GalleryShowCaseHost.Header` 中使用同一个 Header 控件。页面不再手写 `StackPanel + Tag + metadata` 页头结构。

推荐内容：

- 控件名。
- 控件类别，例如 `General`、`Data Entry`、`Data Display`。
- 稳定性或状态，例如 `Stable`、`Preview`。
- 与导航一致的本地化短名，和技术名相同则省略。
- 一段 description。
- `Namespace`、`Package`、`BaseClass` 等紧凑 metadata。

Header 不应放大量营销文案、复杂交互示例、可替代 Examples 的演示内容，或会让首屏过高的长篇说明。

## Examples 范式

Examples 使用 `ShowCasePanel + ShowCaseItem`。标准页面中 `ShowCasePanel` 关闭内部滚动，把滚动权交给 `GalleryStickyTabsHost`：

```xml
<gallery:ShowCasePanel IsScrollEnabled="False"
                       IsDeferredLoadingEnabled="True"
                       InitialDeferredLoadItemCount="1"
                       DeferredLoadBatchSize="2">
```

延迟加载是 ShowCase 创建规范的一部分，不是可选优化：

- `IsDeferredLoadingEnabled` 必须为 `True`。
- `InitialDeferredLoadItemCount` 使用 `1`，`DeferredLoadViewportBuffer` 使用 `24`。视口内卡片会继续按批加载。
- `DeferredLoadBatchSize` 默认使用 `2`。
- 每个有演示内容的 `ShowCaseItem` 必须设置 `IsDeferredContentEnabled="True"`。
- 演示控件必须放入 `ShowCaseItem.DeferredContentTemplate`。
- `DeferredContentTemplate` 必须声明 `x:DataType`，通常使用当前 ShowCase 的 ViewModel 类型。
- 已 materialize 的内容不回收，避免破坏状态、焦点、Popup/Flyout 生命周期。

硬边界：

- 移入 `DeferredContentTemplate` 只能改变创建时机，不能改变演示控件树。
- 不允许把演示控件直接写成 `ShowCaseItem.Content`。
- 改造页面结构时不顺手调整示例控件数量、层级、默认值、文案或视觉布局。
- 迁移前后对比演示结构和源码键，按验收规范清理临时用例和专用快照。
- 普通示例不得依赖控件内部 `PART_*`、具体模板节点或自行推测模板边界。演示已发布 Semantic Part 时，必须使用
  “owner-scoped Control Selector + 生成 Semantic Style”结构，并通过 `x:SetterTargetType` 声明 Setter 类型上下文；
  复杂 `SelectorRoute` 由生成 Style 封装，只保留在 descriptor 技术元数据中，不能复制成用户主路径。

## API 与 Design Token

标准 Gallery 页面不展示、实例化或保留 API / Design Token 表格。不得新增或恢复以下旧结构：

- `*ApiDataGrid.axaml`、`*ApiDataGrid.axaml.cs`
- `*DesignTokenDataGrid.axaml`、`*DesignTokenDataGrid.axaml.cs`
- ViewModel 中的 `ApiRows`、`DesignTokenRows`、`EnsureApiRows()`、`EnsureDesignTokenRows()`
- `*ApiRow`、`*DesignTokenRow` record 或只服务旧表格的本地化资源

API 和 Token 契约的维护入口是控件文档、源码 public surface、Token 类型和生成数据；Gallery 只作为稳定示例与源码片段来源。

## Sticky Host

页面只有一个纵向滚动宿主。滚动视口铺满可用宽度，内部阅读列最大宽度 1048 DIP。吸顶栏使用同一套可交互控件，关闭镜像，页签条绘制唯一的分隔线。正文内的目录、代码、长表格仅处理各自的局部滚动。

## Spacing

页头、吸顶工具和阅读区左右各留 28 DIP。阅读器上边距为 17 DIP，下边距为 30 DIP。面板 `ContentMargin="0"`，行列间距均为 16 DIP。相关组件在最后一行卡片实际底边之后，延迟内容改变高度时应同步更新页面滚动范围。

## Code-Behind

标准页面 code-behind 只保留当前控件自己的运行时逻辑，例如：

- 示例事件 handler。
- ViewModel 初始化或语言切换数据刷新。
- 示例控件 materialize 后的数据源补接。
- detach 时清理示例数据源或订阅。

标准页面不得保留标准 API/Token 场景切换逻辑：

- 不声明 `ApiScenario` / `DesignTokenScenario`。
- 不持有 `GalleryShowCaseScenarioController`。
- 不在 attach/detach/DataContextChanged 中调用 `_scenarioController`。
- 不声明 `CreateScenarioContent`。

`IconShowCase`、`PaletteShowCase` 等特殊分组页面可以继续使用 `GalleryShowCaseScenarioController` 管理自己的示例分组 lazy content。

## 测试范式

每个标准 ShowCase 至少覆盖两类测试。

以下结构测试适用于当前 Examples-only 页面。采用 `GalleryShowCaseHost` 的页面除保护原 Examples 内容外，还必须执行
[Semantic Part Gallery Preview](semantic-part-preview.md#15-验证要求) 的延迟创建与生命周期验证。

结构测试：

- Examples-only 页面使用 `GalleryStickyTabsHost`；Semantic Part 页面使用 `GalleryShowCaseHost`。
- Header 使用 `GalleryShowCaseHeader`。
- 主页面不存在 `ScenarioTabs`、`ScenarioContentHost`、`Tag="Api"`、`Tag="DesignToken"`。
- `ExampleReader` 内直接声明具名面板 `ExamplesContent`。
- `ExamplesContent` 设置 `IsScrollEnabled="False"`。
- `ExamplesContent` 设置 `IsDeferredLoadingEnabled="True"`。
- 每个有演示内容的 `ShowCaseItem` 设置 `IsDeferredContentEnabled="True"`。
- `ShowCaseItem` 数量与 `DeferredContentTemplate` 数量一致。
- 深模板样式门禁只接受 Gallery 自有 ControlTheme、Gallery 自有控件的实例 Styles，或符合公共 Semantic Part 结构的
  owner-scoped 单边界 selector；普通 class、`PART_*` 和多重模板边界必须被拒绝。

演示内容保护测试：

- 从第一个 `ShowCaseItem` 到 `ShowCasePanel` 结束提取示例内容。
- 与 approved snapshot 比较。
- snapshot normalize 可以剥离 deferred wrapper，但不得掩盖真实演示控件变化。

## 迁移检查清单

迁移或新增标准 ShowCase 时按以下顺序处理：

1. 保留原 `ShowCaseItem` 内容，先建立或确认 snapshot。
2. 使用 `GalleryShowCaseHeader`。
3. Examples-only 页面用 `GalleryStickyTabsHost` 包裹页面主体；需要 Semantic Parts 时改用 `GalleryShowCaseHost`。
4. 删除标准 `Examples/API/Design Token` Tab。
5. 以 `ExamplePage` 包裹宿主，将原面板放入 `ExampleReader`，保留每个示例的声明顺序和源码键。
6. 保持 `ShowCasePanel IsScrollEnabled=False`。
7. 开启 panel 级延迟加载：`IsDeferredLoadingEnabled=True`、`InitialDeferredLoadItemCount=1`、`DeferredLoadBatchSize=2`。
8. 每个有演示内容的 `ShowCaseItem` 使用 `IsDeferredContentEnabled=True` 和 `DeferredContentTemplate`。
9. 删除 API/Design Token sidecar DataGrid 文件、ViewModel rows、row record 和旧表格本地化资源。
10. 从 code-behind 删除标准场景 controller 和 `CreateScenarioContent`。
11. 跑结构、延迟创建、源码、视觉脚本和 Gallery 模块测试。实窗首开、窄窗、深色、专注换项、放大返回和滚动至末项分别记录。

## 不做事项

- 不新增或恢复 API/Token DataGrid sidecar 文件。
- 不把 API/Token 表格改写进主 ShowCase。
- 不在 ViewModel 中维护只服务旧 API/Token 表的 metadata rows。
- 不把演示控件直接写在 `ShowCaseItem` 内容区。
- 不为标准页面保留 `Examples/API/Design Token` 一级 Tab。
- 不在每个页面私有一套标准场景 lazy cache。
- 不让 Header 和 Examples 拥有不同滚动上下文。
- 不为 sticky tabs 复制一份可交互 TabStrip。

## 推广结果

标准控件 ShowCase 已共享页面布局与阅读器。API/Design Token sidecar 文件和 ViewModel metadata rows 已从 Gallery 清除；`GalleryShowCaseScenarioController` 只服务 Icon、Palette 这类真实需要示例分组 lazy content 的特殊页面。

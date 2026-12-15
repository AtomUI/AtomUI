# Descriptions Changelog

本文档记录 Descriptions 控件级设计、API、主题契约、Token 和实现结构的变化。
它不替代仓库根目录 CHANGELOG.md，也不作为正式版本发布说明。

## 2026-12-15

- **破坏性变更**。`ItemsSource` 类型收紧为 `IEnumerable<DescriptionItem>?`，赋值后不再改写 `Items`。
  原先传入混合集合时，请显式使用 `source.OfType<DescriptionItem>()` 生成只读展示序列。
  需要跟踪成员增删时，直接绑定 `ObservableCollection<DescriptionItem>` 并修改该集合。
  `ItemsSource = null` 恢复本地条目。如需显示空列表，请清空外部集合或设置空序列。
- 当前集合支持移动、替换和重置。按逻辑列统一处理两种方向和边框模式，非正列数按一列布局，保留未改变的网格定义。
- 模板失效或脱树时释放单元格、集合订阅与资源宿主。尺寸和边框状态由网格传给单元格，语义标记由 AXAML 模板声明。
- Gallery 增加动态集合示例，尺寸切换直接绑定页面视图模型。

## 2026-12-01

- 切换布局或边框模式时，旧单元格先释放控件型内容，新单元格可以继续使用原控件。替换集合、删除项和卸载沿用同一释放路径。

## 2026-11-10

- Theme
  - 标题、普通条目及带边框单元格统一读取 Descriptions 的有效全局 Token；纵向带边框分隔线以 LineWidth 高度填充 ColorSplit。

## 2026-08-13

- Semantic Part
  - 为 `Descriptions` 建立 `root`、`header`、`title`、`extra`、`label` 和 `content` 公共契约。
  - 为运行时物化的 label/content 发布完整 owner-scoped `SelectorRoute`，通过 scope marker 跨越 Descriptions 根模板和内部 item 模板，同时隔离嵌套 Semantic owner。
  - 将默认尺寸、Padding 和 Background 基线投影到公开 presenter，使合法 Semantic Setter 按 Avalonia 原生样式优先级生效。
  - 通过根模板 `RootFrame` 投影 owner 的标准背景、边框、圆角和 Padding，使 root Semantic Part 能定制包含 Header 与内容区的完整表面。
- Gallery
  - 增加延迟创建的 Descriptions Semantic Parts Preview，以及 Small/默认 Large 两个同数据实例的 root/label 样式对照示例。
- Tests
  - 覆盖 descriptor、四种布局、三档尺寸、item 墠改重建、布局属性覆盖、嵌套 owner 隔离和 Gallery route 门禁。

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Descriptions`.
  - Align generated output paths with `controls/descriptions/index-cn.md` and `controls/descriptions/semantic-cn.md`.

## 2026-06-22

- Docs
  - 建立 Descriptions 控件文档目录，补齐 `overview.md`、`implementation.md`、`token.md` 和 `changelog.md`。
  - 记录 Descriptions 的公共契约、响应式列数、span、边框模式、Header/Extra、主题结构、Token 分类和验证策略。
  - 在 Data Display 分类入口中登记 Descriptions 文档。
  - 将 `DescriptionItem` 文档契约更新为非视觉 `AvaloniaObject` 描述对象，明确 item 属性作为 Avalonia binding target、生成视觉仍由 `Descriptions` 管理。
  - 补充 `DescriptionItem` 资源泄露风险和防范要求，包括 item 属性订阅、binding 转接、generated control 映射、`DynamicResource` scoped host 和 WeakReference 生命周期验证。
- API
  - 将 `DescriptionItem` 从普通数据 record 调整为非视觉 `AvaloniaObject`，并暴露 `Label`、`Content`、`IsFilled`、`Span` 对应 Avalonia 属性。
- Implementation
  - `DescriptionItem` 实现 scoped `IResourceHost` / `IThemeVariantHost`，避免非视觉 item 上的 `DynamicResource` 通过 `Application.ResourcesChanged` 保留旧页面。
  - `Descriptions` 增加 item attach/detach 生命周期管理，在 item 属性变化时同步 generated control 或重新布局，并在 remove/reset/Items 替换/detach 时释放订阅和资源宿主。

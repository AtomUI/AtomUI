# ListView Changelog

本文档记录 ListView 控件级设计、API、主题契约、Token 和实现结构的变化。
它不替代仓库根目录 CHANGELOG.md，也不作为正式版本发布说明。

## 2026-12-23

- 模板移除或替换时，释放旧的吸顶组头与滚动视口引用，重新套用模板后恢复分组定位。
- 增加可选吸顶组头和按键定位当前页分组的 ScrollToGroup 方法。

## 2026-12-22

- Fixed
  - 修复自定义行高被预设最小高度撑开的问题，保留行专用样式的内边距。

## 2026-12-18

- 增加 `Selection.Toggle(i)`。用 `SelectionAccess` 决定用户、程序和绑定的选择权限。`IsInitialScrollEnabled` 与 `IsFocusWrapEnabled` 分别控制首次定位和键盘焦点循环。
- 行事件由 `ListViewItem.IsSelectedChanged` 公开。公开 `TryGetSourceIndex` 的两个重载及 `TryGetViewIndex`。派生列表通过 `OnItemPrepared` 和 `OnItemClearing` 处理容器。
- 增加 `CreateListCollectionView` 扩展方法，接受强类型工厂或局部描述器。自动推断不再由接口顺序或首条记录决定新增类型。

## 2026-12-15

- 默认行在选中、换选和前景过渡时复用文字画刷。短单行文本能放下勾标时复用已有测量，长文本和换行内容保留停靠布局。
- **选择语义变更**。`Selection.Select(i)` 与 `SelectedIndex=i` 重复执行仍选中该项。需要反选时按 `IsSelected(i)` 调用 `Deselect(i)` 或 `Select(i)`。单选模式限制全选与范围选择，切换模式立即收敛选区。`IsSelectable=false` 同时阻止程序选择和必选回退。
- **派生类迁移**。用 `TryGetSourceIndexFromViewIndex`、`TryGetViewIndexFromSourceIndex`、`TryGetSourceIndexFromContainer` 替代 `GlobalIndex`、`GlobalIndexLocalIndex`、`SelectionIndexFromItemIndex`、`ItemIndexFromSelectionIndex`、`SelectionIndexFromContainer`。使用 `SelectionMode` 检查必选标志。改用 `OnKeyDown`、`OnTextInput` 和 `PrepareListViewItem` 扩展键盘、文本和容器准备，移除 `AlwaysSelected`、两项 `MoveSelection` 重载、`OnTextInputForSelecting` 和 `NotifyContainerForItemCreated`。
- 行选中事件跟随框架的 `SelectingItemsControl.IsSelectedChangedEvent`。容器回收先移除身份。批量选择按需生成快照。初次滚动按执行时的锚点定位，增量搜索支持字段绑定及内容回退。
- 行外观改由主题读取，选中标记按需提供图标。普通行保留有效的显示模板，组标题模板清空后回到行模板。Transfer 的行复选框可用状态由行主题读取。

## 2026-12-14

- ListView 的选中项滚动和循环导航开关统一采用 `Is` 前缀。`AutoScrollToSelectedItem` → `IsAutoScrollToSelectedItem`、`WrapSelection` → `IsWrapSelection`。

## Unreleased

- 集合视图将源身份、有序记录、组成员和分页投影分开维护，ListView 独立处理可见行。多组归属按成员分页，跨组选择按源身份去重。
- `IListCollectionView` 增加编辑、分页、释放和属性通知契约，公开源数、过滤数、页数和动态分组规则。外部选择映射通过 `IListCollectionEntryView` 实现，枚举源工厂通过 `IListCollectionViewFactory.CreateView()` 接入。
- 过滤条件集合改用 `ObservableCollection<object>`，同一描述内任一条件匹配即可，多条描述和外部过滤谓词需要同时满足。非通知集合在显式刷新时同步结构变化。
- 普通和分组编辑按槽位提交，修复同值删除、草稿取消、排序及翻页错位。延迟刷新只发布最终结果，退役分组与规则集合可独立于视图释放。

- 分组规则使用独立弱事件，翻页和刷新复用根规则订阅，行内距采用 Avalonia 属性通知，消除分组预热后禁用行的共享绑定表重建。
- 设置页大小并成功换页时复用已发布的条目映射，取消换页时仍按新页大小更新当前页。

- 修复分组折叠和翻页后行启用状态串到其他记录的问题。移除按显示下标保存状态的 `NotifySaveVirtualizingContext` 和 `NotifyRestoreVirtualizingContext`，派生列表在准备容器时根据当前行计算附加状态。
- 分组描述使用弱订阅，刷新后旧分组可释放。分组顺序可供翻页复用，单个连续组折叠时仅更新该组区间。
- 修复分组视图 `AddNew` 将组头计入插入下标导致的越界。满页新增时在页尾为草稿预留一个业务行位置，折叠末组时草稿仍可见。

- 外部视图保留已有配置并支持多列表共享，离树列表可回收。清空数据源会同步清空选择、总数与分页器。
- 换源和 Reset 按唯一非空键恢复选择；显式范围选择以传入的起点为锚点。选择投影复用只读快照。
- `PageIndex` 改为只读、从 0 起算，无当前页时为 -1。

- 新增 `IsGroupExpansionEnabled`。启用后可用鼠标或键盘展开和收起组标题，组状态随原组键保留。
- 分组分页按数据行计数。换页同步源条目映射，收起组后页码和业务选中保持一致。

## 2026-11-21

- Token：`ListViewToken` 新增 `ItemSelectedIndicatorColor`（选中项勾选图标颜色，默认 `ColorPrimary`），经 `ListView` 传给条目，
  不再直接读宿主的 `ColorPrimary`。Ant Design、Shadcn 外观不变。PrimeNG 取选中文字色（`highlight.color`）：默认 noir 主色下
  选中背景是实心主色，与主色勾选图标同色，勾选此前完全看不见。

## 2026-11-20

- Performance
  - 去掉 `GroupHeaderItem` 的 13 个可继承主题输入。ListView（及 TransferListView 覆盖）在根部把 Own Token 赋给列表的普通属性，
    列表在准备容器时把项目值直接绑定到容器，项目主题用编译绑定读取自身属性。渲染不变，单个列表分配约少 4%–7%。

## 2026-11-14

- Design
  - 确立独立 ListView 的键盘焦点模型（overview §8.5），与 ListBox 共用焦点模型和提交策略：条目是焦点目标，列表是一个 Tab
    停靠点；单选时选择跟随焦点，多选时方向键只移动焦点、Space / Enter 切换、`Shift` 范围选择。
- Fixed
  - 默认主题下 ListView 无法获得键盘焦点：`ListViewItemTheme` 设置了 `Focusable=False`。条目恢复可聚焦，组标题和 Select
    候选列表条目改为显式 `Focusable=False`；ListView 设为 `TabNavigation=Once`。
  - 多选（含 Transfer 的 `Multiple | Toggle`）时方向键会逐项切换选择；改为只移动焦点。
  - 没有选择时组标题被设为 Tab-once 目标，Tab 无法进入分组列表。
- Theme
  - `ListViewItemTheme` 的 `Frame` 成为模板焦点目标并内侧绘制焦点描边。
- Docs
  - `overview.md` 新增 §8.5 键盘焦点模型并更新 §4、§5；`implementation.md` 重写 keyboard navigation 流程。

## 2026-11-10

- API
  - 新增共享抽象 `AtomUI.Controls.Commons.AbstractListItem : ContentControl`，承载 List.Item.Meta 与 extra 语义：`Prefix`、`Title`、`Description`、`Extra`（均为 `StyledProperty<object?>`，默认 `null`）。
  - 四个区域的值非 `null` 时分别置位伪类 `:has-prefix`、`:has-title`、`:has-description`、`:has-extra`（常量 `HasPrefixPseudoClass` 等），各项独立；值为 `ILogical` 时加入逻辑子元素，替换或清除时移出。
- Desktop 影响
  - 共享层新增，Desktop `ListView`、`ListViewItem` 暂不采用，没有 Desktop 影响。
- Tests
  - 新增 `AbstractListItemTests`（`AtomUI.Controls.Tests`）：默认值为 `null`、伪类常量、伪类随值独立变化、控件值成为逻辑子元素、非控件值不进入逻辑树。

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。

## 2026-11-08

- Changed
  - 主题改读控件有效 Token：`ListViewTheme` / `ListViewItemTheme` / `GroupHeaderItemTheme` 以 `OwnerTokenResource` 读取全局 Token（TransferListView
    与 Select 候选列表复用这些主题，各自跟随自己的 owner）；`ListViewItem` 标为 Token owner 透明条目容器，`Controls[ListView]` 作用于条目及其
    过渡时长。
  - `ItemDisabledColor` 接通 disabled 条目文字色（默认 `ColorTextDisabled`，渲染不变）。
  - 条目分割线改为 internal `SplitLineWidth`（读取 `LineWidth`）只画底边，取代 `BorderThickness="0,0,0,1"` 字面量；应用或 Semantic Part 样式
    设置的 `BorderThickness` 仍整体替换分割线。

## 2026-10-20

- Fixed
  - `ListViewItem` 在构造阶段抑制过渡，覆盖 owner 准备容器时写入的初始选中外观；加载后恢复最新集合。父控件在清理容器之前复位会话，避免离树前的清理写入启动过渡。

## 2026-08-18

- Design
  - 确立 root 外框与条目分割线统一使用 `ColorSplit` 的视觉基线，root 外框承担列表闭合线。
  - 条目表面保持直角，`ContentPadding` / `ItemMargin` 归零，条目直接贴合 root 外框内边缘。
  - 定义条目分割线状态机：无 `BottomPagination` 时最后一项分割线由 root 外框下边缘闭合，`BottomPagination` 或
    `IsBorderless` 时保留；集合与分页配置变化后重新同步所有已实现容器。
  - root `Frame` 开启 `ClipContentToCornerRadius` 内容裁剪（DashedBorder 按外框内边缘构建圆角裁剪几何），条目
    hover / selected 背景不溢出圆角内边缘；外框环由 `Frame` 自身一次绘制，无叠加节点。
- Token
  - `ContentPadding` 与 `ItemMargin` 默认值改为 `Thickness(0)`；`ItemPaddingSM` / `ItemPadding` / `ItemPaddingLG`
    改为仅水平 padding。
- Docs
  - 新增 [ListView Semantic Part 契约](semantic-part.md)，定义 `root` / `item` / `groupHeader` 的 Selector、类型、
    数量、分割线基线与验证契约。

## 2026-07-22

- Design
  - 定义 source entry / EntryId 选择模型，统一 source index、view projection、选择状态和容器状态的映射契约。
  - 明确 Reset 与 ItemsSource 替换仅通过唯一 item key 恢复选择，item equality 不参与源条目标识。
  - 只有具备 internal entry bridge 的 collection view 可以直接接入 ListView，其他 view 从 `SourceCollection` 重新归一。
- API
  - 将 `Selection` 定义为 ListView 持有的选择状态 owner；`SelectedItem`、`SelectedItems` 和 `SelectedValue` 为只读投影。
  - 选择索引统一使用 source index，并增加 `SelectedIndexes` 与 `ItemKeySelector` 契约。
  - `IListItemData` 不再承载运行时 `IsSelected`；`ListItemData` 与 `GroupListItemData` 使用可变 class 实体语义。

## 2026-07-06

- API
  - 将 `SelectedItems` 明确为默认 `TwoWay` 的受控选择集合，并接入 Avalonia data validation。
- Gallery
  - 增加 `SelectedItems` 默认双向绑定示例，标记为 `v6.0.8`。

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `ListView`.
  - Align generated output paths with `controls/list-view/index-cn.md` and `controls/list-view/semantic-cn.md`.

## 2026-06-20

- Docs
  - 新增 ListView 桌面版架构设计文档，记录控件定位、公共契约、行为状态模型、视觉主题模型、兼容性不变量和专项模型。
  - 新增 ListView 桌面版实现原理文档，记录源码职责、ItemsSource 归一、collection view 协作、选择、分页、分组、过滤、虚拟化上下文和主题接入。
  - 新增 ListView Token 设计文档，记录 root 结构、条目文字、条目背景、条目间距、分页、分组和选中标记 Token 边界。
  - 补充分组设计说明，明确 group key、`GroupListItemData`、`GroupItemTemplate`、selection source、分页组合和虚拟化清理边界。
  - 在 Data Display 分类入口中登记 ListView 文档。

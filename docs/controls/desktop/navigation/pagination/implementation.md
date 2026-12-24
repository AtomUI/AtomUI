# Pagination 桌面版实现原理

## 1. 实现定位

`AbstractPagination` 统一计算页数、有效页码和可见性，两个终端按同一份结果更新自己的部件。
业务数据、请求和分页后的集合由宿主管理。公共语义见[架构设计](overview.md)。

## 2. 源码文件结构

`src/AtomUI.Desktop.Controls/Pagination/` 下的文件按职责组织。

| 文件 | 职责 |
| --- | --- |
| `AbstractPagination.cs`、`Pagination.cs`、`SimplePagination.cs` | 共享状态、完整导航、简洁导航 |
| `PaginationNavigationModel.cs`、`PaginationNav.cs`、`PaginationNavItem.cs` | 计算显示区间、持有固定容器、处理单项输入 |
| `QuickJumpEdit.cs`、`PageSizeComboBoxItem.cs`、`PaginationSizeChangerContext.cs` | 数字提交、默认候选、自定义模板的数据桥接 |
| `Themes/` | 两种分页模板、导航条和导航项的 ControlTheme |
| `Pagination.SemanticParts.cs`、`SimplePagination.SemanticParts.cs` | 专用 Style 的生成输入，详见[语义部件](semantic-part.md) |
| `AbstractPaginationToken.cs`、`PaginationToken.cs`、`SimplePaginationToken.cs` | [公共视觉变量和终端 Token](token.md) |
| `Localization/` | 分页文本、自动化名称与内置翻译资源 |

## 3. 核心类职责

`Pagination` 保存模板提供的导航条，负责把有效页码范围映射到导航项和总数文本。
`PaginationNav` 持有导航项，`PaginationNavItem` 记录目标页和呈现角色。选中状态由当前页投影。
`AbstractPagination.OnPageStateChanged()` 默认留空。重写时可以读到校正后的页码和页数。
`SimplePagination` 在状态变化和模板加载时共用显示刷新方法，模板加载不会额外调用状态回调。两种输入框复用 `QuickJumpEdit`。

## 4. 状态与数据流

1. `Total`、`PageSize` 或 `CurrentPage` 改变时计算页数。允许先提供初始页码，初始化完成后再按全部输入限制范围。
2. 校正页码使用 `SetCurrentValue`，保留双向绑定。需要校正时，新的属性值触发最终计算。
3. 先更新只读 `PageCount` 与内容可见性，再调用 `OnPageStateChanged` 更新终端。
4. 同步回调可能再次改变页码。基类重新读取实际页码和有效条数，仅当它们与上次发布的组合不同才发出
   `CurrentPageChanged`。事件直接携带最终页数，重套模板时只刷新显示。

## 5. 组合结构模型

### 控件角色图

```text
Pagination
  DashedBorder
    StackPanel#PART_RootLayout
      TextBlock#PART_TotalInfoPresenter
      PaginationNav#PART_Nav
        Border#PART_Frame
          ItemsPresenter
            StackPanel
              PaginationNavItem × 9
      ContentPresenter#PART_SizeChangerPresenter
        ComboBox 或 SizeChangerTemplate 生成的控件
      ContentPresenter#PART_QuickJumperBarPresenter
        StackPanel
          TextBlock
          QuickJumpEdit#PART_PageLineEdit
          TextBlock

SimplePagination
  DashedBorder
    StackPanel#PART_RootLayoutPart
      PaginationNavItem#PART_PreviousNavItem
      ContentPresenter#PART_QuickJumperPresenter
        QuickJumpEdit#PART_QuickJumper
      TextBlock#PART_InfoIndicator
      PaginationNavItem#PART_NextNavItem
```

### 协作节点

| 节点 | 类型 | 来源 | 生命周期 owner | 影响的 public API | 稳定性 | 使用边界 |
| --- | --- | --- | --- | --- | --- | --- |
| `PART_Nav` | `PaginationNav` | 完整版模板 | `Pagination` | `CurrentPage`、跳转模式 | template-stable | 应用通过 `PaginationItemStyle` 定制导航项 |
| 页大小上下文 | `PaginationSizeChangerContext` | 完整版控件 | 当前模板内容 | `SizeChangerTemplate` | public | 输入正整数，读取尺寸 |
| `PART_SizeChangerPresenter` | `ContentPresenter` | 完整版模板 | `Pagination` | `IsShowSizeChanger` | template-stable | 承载默认选择器或自定义模板 |
| 两个编辑框 | `QuickJumpEdit` | 受状态控制的 DataTemplate | 对应的 ContentPresenter | `IsShowQuickJumper`、`IsReadOnly` | internal-observable | 只在可编辑时实例化 |
| `PART_InfoIndicator` | `TextBlock` | 简洁版模板 | `SimplePagination` | `IsReadOnly` | template-stable | 应用使用 `SimplePaginationInfoStyle` |

## 6. 生命周期与模板接入

完整分页器挂载时订阅语言切换，脱离时向原管理器取消订阅。重挂时刷新名称。
导航条第一次套用模板时建立固定容器，随后只转发发生变化的尺寸、颜色、间距和动效输入。
这些逻辑子项在模板外，通过同一组属性注册接收有效值，各项无需持有一组上游绑定。

默认选择器在启用时创建。切换模板或关闭功能时解除旧选择器的 `SelectionChanged`。
更新候选列表时暂停选择回调，在 `finally` 中恢复。自定义模板只持有弱引用上下文，
只有仍是宿主当前内容的上下文可以请求写回。编辑框直接处理自身键盘输入，无需重挂时重建按键订阅。

## 7. 交互与事件处理

页码按钮在释放时核对真实命中，失焦、失去捕获和脱离时清除按下状态。
Enter 和空格与点击使用同一目标页。编辑框在输入时限制数字，按 Enter 时重新校验完整文本，
包含粘贴和程序赋值。空数据不接受导航。只读切换更新信息文本，简洁版编辑框单向显示已提交页码。

ListView 将新的每页条数交给数据视图，仅在分页已启用且有数据时将页码减一移动视图。DataGrid 根据每页条数与从零开始的页索引计算请求起点。
宿主向分页器同步视图状态时，避免将自身的回放作为新请求。

## 8. 内部算法与关键流程

- 每页条数 `s` 默认为 10。条数或总数 `n` 为零时页数为零，否则为 `1 + (n - 1) / s`，使用整数除法。
  页码为 `p` 时范围从 `(p - 1) × s + 1` 到 `min(p × s, n)`，乘积用 64 位计算。
- 导航条首尾始终留给前后按钮。中间最多 7 个位置保存页码和跨页按钮。
  常规模式在总页数不超过 7 时显示全部页码，精简模式阈值为 5。较长区间保留首页和末页，
  当前页靠近边界时扩大另一侧的可见范围。精简模式在两侧都出现跨页按钮时也可使用 7 个位置。
- 跳转步长为 5 或 3。上界加法使用 64 位中间值，枚举相对偏移量以覆盖 `int.MaxValue` 末页。
  每次只给角色或页码发生变化的位置更新内容、图标和自动化名称，选中态独立更新。
- 页码项使用文本模板，前后按钮使用单图标模板，跨页项使用双图标模板。跨页项移除 `semantic-item`，
  重新显示数字时恢复。鼠标悬停或键盘焦点使省略号切换为双箭头，禁用时保留省略号。

### 导航项尺寸

主题根据 `SizeType` 提供初始高度。`PaginationNavItem` 先测量文本或图标，再应用实例、样式和布局约束。
宽度为自动时，取内容所需宽度和约束后高度的较大值。只改变 `Height` 时，单个数字的按钮随高度等比增宽，
较长的数字仍可展开。显式 `Width`、`MaxWidth` 和父级可用空间仍会限制最终尺寸。
页码文字不参与命中测试，同一按钮内的文字和两侧空白共用导航行为。

## 9. 资源、性能与 AOT 边界

页码窗口用固定长度的栈上缓冲区。数字变化直接更新文本，保持文本节点身份。
输入框的显示条件、宽度、尺寸及动效在 AXAML 中声明，使用编译绑定。
`PaginationNavItem` 通过[过渡初始化会话](../../../../architecture/systems/control-infrastructure/transition-initialization.md)
抑制初次建立状态时的过渡，模板变化和脱离时重置。过渡在主题 Setter 中声明。

## 10. 维护不变量

- 页码、箭头可用状态、总数范围和事件参数必须对应相同的分页结果。
- 同一页大小选择器只保留一条有效的回写路径。换肤、重挂和更换输入模板不产生翻页通知。
- 仅跨页项需要两套图标。页码文本和前后按钮不能依赖跨页项的模板或过渡。
- 大号内置选择器、跳转框和导航项使用相同的 `ControlHeightLG`。自定义模板自行决定外观。

## 11. 测试与验证

`AtomUI.Performance` 的 `--verify-pagination-states` 验证可选编辑框、选择器和导航槽位；
`--suite pagination` 覆盖完整、简洁和 Gallery 组合。行为验收还应覆盖双向绑定、同步重入、
空数据恢复、最后一页、显示选项、键盘与指针、语言切换、专用 Style、模板替换、控件回收和宿主请求。
在实际发布的 NativeAOT 程序中检查模板、输入、切换主题和生成 Style。

## 换页长

`AbstractPagination` 用上次通知的页码和每页条数计算首项的零基索引，使用 `long` 相乘后按新页长整除并加一。只有页长属性变化入口应用可选策略，页码回写用 `SetCurrentValue`，嵌套通知以最新一对值去重。

# Breadcrumb 桌面版实现原理

## 1. 实现定位

`Breadcrumb` 将一组路径项排成一行。每两个相邻条目之间有一个独立的分隔符。条目的索引、命中区域和焦点顺序只由路径项决定。对外用法见[控件概述](overview.md)。

## 2. 源码文件结构

实现位于 `src/AtomUI.Desktop.Controls/Breadcrumb/`。

| 文件 | 职责 |
| --- | --- |
| `Breadcrumb.cs` | 容器准备、父级默认值、导航通知和根框布局 |
| `BreadcrumbItem.cs`、`BreadcrumbPseudoClass.cs` | 按钮输入、末项和图标状态、逐项覆盖 |
| `IBreadcrumbItemData.cs`、`BreadcrumbItemData.cs`、`BreadcrumbNavigateEventArgs.cs` | 数据输入与导航事件参数 |
| `BreadcrumbItemsPanel.cs`、`BreadcrumbSeparator.cs` | 相邻关系、分隔符创建与释放、交错布局 |
| `Breadcrumb.SemanticParts.cs`、`BreadcrumbToken.cs`、`Themes/` | 语义路由、设计值声明、控件和条目主题 |

## 3. 核心类职责

`ItemsControl` 负责容器生成与索引。直接加入的 `BreadcrumbItem` 自己充当容器，其他对象使用生成容器。面板在 `Children` 变更后确定末项。每个有后继的条目关联一个 `BreadcrumbSeparator`，后者持有呈现器和两项资源绑定。

## 4. 状态与数据流

- 有 `ItemTemplate` 或 `DisplayMemberBinding` 时，生成容器保留原始数据供模板消费。没有这两种配置时，`IBreadcrumbItemData.Content` 提供显示内容。其余数据在准备时读取，修改普通 CLR 数据后应替换集合中的对应项。
- 直接条目在容器准备时保存当前父级的 `ItemTemplate` 作为候选。父级更换模板时，由框架的容器刷新流程更新候选，移除条目时清空候选。
- 两套 AXAML 模板都读取内部只读属性 `EffectiveContentTemplate`。内容或条目模板变化时，先取条目自身经属性优先级解析的模板。只有它为空、内容非空且不是控件，并且父级模板的 `Match` 成功时，才选用父级模板。结果不写入 `ContentTemplate`，避免覆盖绑定、影响样式恢复或留下旧模板。
- 条目显式设置的分隔内容和模板分别覆盖父级。数据对象上的空值表示使用父级默认值。直接条目的本地空值会清空相应内容或模板，调用 `ClearValue` 才恢复默认值。
- 导航状态来自 `NavigateUri` 或 `NavigateContext`。末项也可以有导航目标，链接文字颜色由内容呈现器决定。

## 5. 组合结构模型

```text
Breadcrumb
└─ ItemsPresenter
   └─ BreadcrumbItemsPanel
      ├─ BreadcrumbItem
      │  └─ ContentPresenter#Content
      ├─ ContentPresenter (separator)
      └─ BreadcrumbItem (with icon)
         └─ Border → StackPanel → IconPresenter + ContentPresenter#Content
```

图中按布局顺序排列。分隔符的逻辑父级是 `Breadcrumb`，视觉父级是面板。面板的 `Children` 只存放条目，额外的视觉子级用于分隔符。公开定制范围见[语义部件契约](semantic-part.md)。两个主题都没有要求应用提供的命名 `PART_*`。

## 6. 生命周期与模板接入

容器准备时添加语义标记并应用父级默认值。直接条目移出时框架可以跳过容器清理，因而在逻辑父级解除时释放父级提供的值、末项状态和语义标记。生成容器清理时额外清除图标、导航和分隔数据，内容与内容模板由基类清除。

面板挂载时为已有相邻项建立分隔符，卸载时移除逻辑和视觉子级并释放绑定。重套模板后由新的面板接管。条目通过 `TransitionInitializationSession` 抑制初始化过渡，在模板应用或加载完成时恢复，换模板与卸载时复位。

## 7. 交互与事件处理

指针和键盘沿用按钮激活流程。先执行基类点击逻辑，随后向仍拥有该条目的控件发送一次 `NavigateRequest`。排队启动 URI 前后核对所属控件和目标，避免在已移除或被复用的条目上启动错误链接。分隔符关闭命中测试。

## 8. 内部算法与关键流程

面板以实际末项引用判断位置变化。追加时原末项获得分隔符，删除末项时新末项失去分隔符。插入、移除及替换只处理变更项与新旧末项。集合重置由框架移除并重新插入实际容器。父级分隔配置或动效发生变化时，仅向当前容器转发变化的属性。

根框按 `Padding + BorderThickness` 收缩布局空间。面板沿水平方向依次测量条目和分隔符，宽度求和、高度取最大值。排列时每个槽位使用测量宽度，`DesiredSize` 已包含外边距。

## 9. 资源、性能与 AOT 边界

两个条目模板均由 AXAML 编译。无图标条目直接以内容呈现器承载背景、内边距与内容。有图标时由 `:has-icon` 选择图文模板。分隔符跨越两套模板，面板按宿主共享一组颜色与间距资源观察，最后一个分隔符离开时释放。资源与语义标记均使用生成的键，详见 [Token 设计](token.md)。

## 10. 维护不变量

- 空路径没有末项。非空路径恰有一个末项。挂载后分隔符数量为 `max(0, N - 1)`，其中 N 是已生成条目数。
- 分隔符使用前一项的有效配置，不能改变容器索引、点击范围或焦点。
- 调整模板时保持两条语义路由、内容着色、根框内缩和按钮输入。重复挂载不应增加订阅或保留旧宿主。

## 11. 测试与验证

运行 `AtomUI.Performance --verify-breadcrumb-states` 与 `--suite breadcrumb`，核对删尾、分隔覆盖、模板和七个工作负载。通过 Gallery 的 Breadcrumb 页面检查七个示例、语义预览与主题切换。涉及所有权的改动需额外覆盖换源、重套、跨父级复用和旧对象回收。变更历史见[控件变更记录](changelog.md)。

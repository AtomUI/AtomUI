# Tour 桌面版架构设计

本文档定义 `Tour` 桌面版的最新设计定位、公共契约、状态模型、视觉主题关系和兼容边界。通用控件研发约束见 [控件研发标准](../../../../engineering/development/control-development-guidelines.md)，内部实现原理见 [Tour 桌面版实现原理](implementation.md)，Tour Token 的专项设计见 [Tour Token 设计](token.md)，Semantic Part 契约见 [Tour Semantic Part 契约](semantic-part.md)，设计和契约变化记录见 [Tour Changelog](changelog.md)。

语义预览可用 `IsPopupPinnedOpen` 保持弹层打开。解除钉住后可正常关闭。卸载、目标失效或模板替换时仍会释放旧宿主，详见 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。

## 1. 控件定位

| 项 | 值 |
| --- | --- |
| NuGet 包 | `AtomUI.Desktop.Controls` |
| .NET 命名空间 | `AtomUI.Desktop.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| Gallery 页面 | `controlgallery/AtomUIGallery/ShowCases/DataDisplay/Tour` |
| 控件状态 | Stable |

Tour 是 AtomUI 桌面控件体系中的漫游引导控件，用于按步骤高亮界面目标并展示说明。

Tour 不负责路由系统、教学内容管理或通用 Dialog。这些职责应由业务层、组合控件或更专用的 AtomUI 控件承担。

主要源码入口：

- `src/AtomUI.Desktop.Controls/Tour`

## 2. 设计语言

Tour 的设计语言围绕控件职责、可观察状态和主题契约组织，而不是围绕模板节点组织。

| 维度 | 含义 | Tour 中的表达 |
| --- | --- | --- |
| 产品语义 | 控件在界面中承担的稳定职责。 | Tour 是 AtomUI 桌面控件体系中的漫游引导控件，用于按步骤高亮界面目标并展示说明。 |
| 内容承载 | 用户数据、展示内容、集合项或操作入口如何进入控件。 | `CloseIconTemplate`、`Cover`、`CoverTemplate`、`Description`、`DescriptionTemplate`、`Title`、`TitleTemplate`。 |
| 状态反馈 | public API、内部状态和伪类如何形成用户可感知反馈。 | selection/checked/active、open/close、motion、visual option。 |
| 主题语义 | ControlTheme、SharedToken、控件 Token 和模板绑定如何表达视觉。 | Tour Token + ControlTheme。 |

## 3. 步骤与导航

直接在 `Steps` 中声明 `TourStep`，或者把实现 `ITourStepOption` 的数据集合赋给 `StepsSource`。
指定数据源后，`Steps` 只读。清除数据源后可以重新添加步骤。可观察列表支持运行时增删、移动和替换。
`ITourStepOption` 只要求实现只读的 `Title` 和 `Description`，其他选项默认返回 `null`。
`TourStepOption` 提供可写属性并通知属性变化。自定义数据项要在显示期间更新内容或目标，需实现 `INotifyPropertyChanged`。

数据步骤默认显示标题、封面和说明。指定 `Tour.DescriptionTemplate` 后，说明区模板接收原始数据项。
清除模板会恢复数据项的 `Description` 和 `DescriptionTemplate`。标题、封面和导航按钮各自独立。
直接声明的 `TourStep` 仍使用自己的内容模板。步骤的可空配置优先于 Tour 的配置，清除局部值即可恢复继承。
同一份数据可供多个 Tour 使用，继承的选项不会写回数据项。步骤的 `CloseIconTemplate` 为空时采用 Tour 提供的模板。
每个步骤从模板创建独立图标。封面可直接提供 `Cover` 或配合 `CoverTemplate` 呈现数据。

```csharp
public sealed record HelpStep(object? Title, object? Description) : ITourStepOption;
```

```xml
<atom:Tour Gap="4,8,12,16" GapRadius="2,8,12,4" IsInteractive="True">
    <atom:TourStep Target="{Binding #SaveButton}" Title="保存" Description="保存当前文件。" />
    <atom:TourStep Title="完成" Description="没有目标的步骤居中显示。" />
</atom:Tour>
```

| 入口 | 行为 |
| --- | --- |
| `IsOpen`、`ShowTour()` | 在模板加载且存在步骤时显示，允许提前请求打开。 |
| `CurrentIndex`、`StepCount` | 索引从 0 开始，空集合为 -1，超出范围时取最近的有效索引。总数只读。 |
| `HideTour()`、`ResetState()` | 关闭已显示的引导并回到第一步。钉住时忽略普通关闭，重置仍回到第一步。 |
| `StepChanged` | 打开期间导航或程序修改索引后触发，`TourStepChangedEventArgs` 提供 `OldIndex`、`NewIndex`。打开与关闭复位不触发。 |
| `Finished`、`Closed` | 点击完成时先触发 `Finished`，关闭并复位后触发 `Closed`。`TourClosedEventArgs.LastIndex` 是复位前的索引，直接关闭最后一步时 `IsFinished` 仍为 `false`。 |

`IsOpen` 和 `CurrentIndex` 默认双向绑定。编辑集合时优先保留当前对象，移除该对象后使用原位置的后继，末项被移除时回到新末项。清空正在展示的集合会关闭引导。

## 4. 目标、输入与遮罩

- `Placement` 默认为下方。无目标时卡片居中且隐藏箭头。`IsPointAtCenter` 控制边缘对齐时的箭头指向。
- `IsAutoScrollEnabled` 默认为真，打开或切换目标时请求将目标滚入视口。
- `IsMaskVisible` 和 `IsInteractive` 默认为真。后者控制指针能否穿过遮罩开孔。关闭遮罩时页面仍能交互。
- `Gap` 使用 `Thickness`，四边默认各为 6 DIP。`GapRadius` 使用 `CornerRadius`，四角默认各为 2 DIP。所有分量须有限且非负。弹层翻转后按实际方向选择间距。
- 自定义控件按 `CustomActions` 中的顺序显示在内置按钮前。普通控件可直接加入。
  `ITourAction` 实现通过 `NotifyAttached(Tour)` 取得 Tour，在 `NotifyDetached()` 中释放引用。
  需要跟随当前步骤的操作可实现 `NotifyStateChanged(int currentIndex, int stepCount, TourStyleType styleType)`，接收初始状态和后续变化。
- Tab 在卡片内切换焦点，Enter 和空格激活聚焦按钮，Escape 关闭未钉住的引导。

## 5. 视觉与主题模型

Tour 的视觉模型由控件模板、ControlTheme、SharedToken 和必要的控件 Token 共同构成。

| 主题文件 | 职责 |
| --- | --- |
| `DefaultTourIndicatorTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `TextTourIndicatorTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `TourStepTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `TourStepsViewTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |
| `TourTheme.axaml` | 提供控件模板、selector、资源绑定和状态视觉。 |

Tour 使用 `TourToken` 作为控件 Token scope。Token 只表达组件视觉语义，不承载 selection/checked/active、open/close、motion、visual option 运行时状态。

主题维护规则：

- 不删除或重命名已经稳定的 ControlTheme key、template part、伪类和资源 key。
- 不把可由 AXAML 表达的模板状态迁移为 C# 动态创建视觉。
- 不把 hover、pressed、selected、expanded、loading、filter、popup open 等运行时状态写入 Token。
- Browser 或平台特化主题必须保持同一 API 的语义一致。

## 6. 定制与验证

`DefaultTourIndicator` 显示圆点，`TextTourIndicator` 显示当前序号和总数。单步骤只显示完成按钮，隐藏指示器。
默认样式与 `Primary` 可以逐步切换，卡片、按钮与指示器使用同一步骤的有效样式。
卡片和遮罩的定制入口见 [Semantic Part 契约](semantic-part.md)。颜色、间距和圆角见 [Tour Token 设计](token.md)。

Gallery 的 Tour 页面提供数据模板、受控导航、滚动、目标交互和自定义操作等示例。
维护时应覆盖首次打开、集合编辑、模板重建、跨实例切换、明暗与密度切换，以及实际遮罩命中。
迁移旧调用方时请查阅[变更记录](changelog.md)。

# AtomUI 横向布局方向设计：LTR、RTL 与局部覆盖

2026-11-30 · 设计提案，供评审。方案基于 AtomUI `release/6.0` 的 `f1fe32ec4` 和 Avalonia `12.2.0`，适用于横排桌面控件的布局、文字、输入与弹出层。竖排书写、新语言包、Mobile 产品验收和全库主题改版各有独立范围。[AtomUI 依赖版本](../../../build/Versions.props)

## 1. 建议采用的架构

控件读取当前元素的有效 `Visual.FlowDirection`。应用的初始策略为跟随语言，也可以在启动时或运行中固定整个应用的方向，窗口和子树可以显式覆盖。先交付全局设置、多窗口传播和已打开弹层的原地更新，再按控件处理键盘、图形与坐标。Select、Slider、Pagination 是首批已有复现的控件。

横排 LTR 是兼容基线。首项位于左侧，起始间距在左，默认下拉沿触发器左边对齐，横向普通 Slider 的右键使手柄向右、数值增加。RTL 将阅读起点放在右侧；列表中的第一项仍是同一个数据项，上一页仍使页号减一。组件自身的反向数轴、调用方指定的物理边以及内容段落方向分别按各自契约处理。

### 1.1 全局切换的公开契约

在 `AtomUI.Core` 的 `AtomUI` 命名空间提供以下 API。每个已初始化的 Avalonia `Application` 拥有一份设置。启动选项和运行时操作读写同一项偏好，窗口、弹层和控件继续使用 Avalonia 的标准方向属性。

| API | 契约 |
| --- | --- |
| `FlowDirectionMode` | `FollowLanguage = 0`、`LeftToRight = 1`、`RightToLeft = 2`。默认跟随语言。 |
| `IAtomUIBuilder.WithInitialFlowDirection(FlowDirectionMode mode)` | 启动扩展方法，返回原 builder。同一配置中最后一次有效设置生效。复用启动配置的冻结检查，在 `LoadPackages` 中调用时拒绝修改。 |
| `Application.GetFlowDirectionSettings()` | 扩展方法，返回应用作用域持有的同一个 `FlowDirectionSettings`。与 `GetAtomUI()` 一样，尚未初始化时抛出 `InvalidOperationException`。 |
| `FlowDirectionSettings.Mode { get; set; }` | 用户选择的三态偏好。供设置页双向绑定；应用负责持久化这一项。 |
| `FlowDirectionSettings.EffectiveDirection { get; }` | 此应用给普通根窗口的默认 `Avalonia.Media.FlowDirection`。控件、窗口的实际值通过自身的 `FlowDirection` 读取。 |

设置对象为 `sealed` 类型，由框架创建，实现 `INotifyPropertyChanged`。扩展方法保持现有 `IAtomUI`、`IAtomUIBuilder` 及 `ILanguageManager` 接口形状。启动和设置页分别通过以下入口配置方向。

```csharp
// 启动时应用已保存的偏好。首次启动可省略该设置。
appBuilder.UseAtomUI(builder =>
{
    builder.WithInitialFlowDirection(FlowDirectionMode.FollowLanguage);
    // 其余控件包、主题和语言沿用应用现有配置。
});

// 设置页在 UI 线程传入用户刚选中的模式。
void OnDirectionSelected(FlowDirectionMode selectedMode)
{
    Application.Current!.GetFlowDirectionSettings().Mode = selectedMode;
}
```

| 当前模式 | 中文、英文等 LTR 语言 | 阿拉伯语等 RTL 语言 | 用户切换语言时 |
| --- | --- | --- | --- |
| 跟随语言 | LTR | RTL | 从已提交的 `LanguageState.TextDirection` 取得方向，与语言资源使用同一 revision。 |
| 固定 LTR | LTR | LTR | 文案和格式化文化按语言变化。布局持续采用 LTR。 |
| 固定 RTL | RTL | RTL | 文案和格式化文化按语言变化。布局持续采用 RTL。 |

例如，英文下固定 LTR，随后切换到阿拉伯语，再选择跟随语言，此时布局立即变为 RTL。恢复操作读取当下的语言状态。仅改布局时，语言标签、翻译、格式化文化及语言 revision 均保留。切换已配置的语言使用 `GetLanguageManager()!.ChangeLanguage(...)`。[现有应用访问入口](../../../src/AtomUI.Core/ApplicationExtensions.cs) · [语言提交顺序](../../../src/AtomUI.Localization/Services/LanguageManager.cs)

### 1.2 Core 的实现与生命周期

1. **启动和所有权。** `AtomUIBuilder` 记录初始模式，调用 `ControlRegistrationState.ThrowIfInitialConfigurationUnavailable()`。由 `StartupCommit` 在本地化宿主构建完成后将模式交给 `ApplicationScope`，在根 Style 挂载前配置好覆盖值。运行时通过现有 `ApplicationScopeRegistry` 获取设置。已提交后的主窗口首帧即使用保存的偏好。可选的预提交 Splash 有独立时序；若产品要求它的第一帧也遵循保存值，应在 Splash 展示前传入初始方向并单独验收。[启动提交](../../../src/AtomUI.Core/Startup/StartupCommit.cs) · [Splash 时序](../../../src/AtomUI.Core/Startup/StartupRun.cs) · [启动配置边界](../../../src/AtomUI.Core/Registration/ControlRegistrationState.cs)
2. **应用根只绑定一次。** 沿用根 Style 现有的 `DynamicResource(LanguageResourceKeys.FlowDirection)`。Core 在 `Application.Styles.Resources.MergedDictionaries` 中增加一个应用独占的内部 Provider。框架段按数组索引依次是主题资源、原语言 Provider、方向覆盖 Provider，再接应用原有字典。Avalonia 倒序查询。覆盖 Provider 仅对既有的私有方向键生效：固定模式返回对应方向；跟随语言时返回 miss，由原语言 Provider 读取同一语言 revision。其余键始终 miss。这样固定 RTL 可以用于纯中文应用，应用自己的资源与局部样式仍遵守既有优先级。[应用作用域](../../../src/AtomUI.Core/ApplicationScope.cs) · [公共资源宿主契约](../../architecture/systems/theming/application-resource-host.md) · [语言 Provider](../../../src/AtomUI.Localization/Resources/LanguageResourceProvider.cs)
3. **一次写入的语义。** 读写设置和属性通知均在 UI 线程。先校验枚举、作用域和线程，再提交模式；重复设置相同模式直接返回。设置对象持有唯一模式字段，覆盖 Provider 从该字段读取；`EffectiveDirection` 从模式和当前语言推导。当有效方向改变时，发布一次资源失效，然后通知设置页；模式变化但有效值相同，仅通知 `Mode`。语言切换沿用 `LanguageManager` 已有的资源发布，在其 `LanguageChanged` 后按需通知设置页的 `EffectiveDirection`。设置页通知在应用级集中一次，控件继续通过属性继承得到变化。一次写入返回时可读到新模式；布局和弹层几何在下一次 UI 布局及定位完成后验收。
4. **释放和异常。** Provider 与根 Style 在该应用内稳定复用。初始化回滚或释放时，撤销 `LanguageChanged` 订阅，移除实际宿主中的 Style 和自有 Provider，并对已设置的 owner 做对称清理。关闭过程中保留外部资源字典。设置句柄随 scope 失效；释放后对旧句柄写入抛出 `ObjectDisposedException`。模式切换不触发主题事务、语言包加载或窗口枚举。应用层持久化三态模式，缺失或未知的保存值按 `FollowLanguage` 启动。[现有回滚与释放](../../../src/AtomUI.Core/ApplicationScope.cs) · [作用域登记](../../../src/AtomUI.Core/ApplicationScopeRegistry.cs)

### 1.3 窗口、局部覆盖与显示中的 Popup

**应用默认值只注入独立根。** 将现有方向 Style 的选择器由 `s.Is<TopLevel>()` 收窄为 `s.Is<TopLevel>().Not(x => x.Is<PopupRoot>())`。普通窗口包括后创建的窗口，均走同一条根 Style。普通窗口、面板或输入框显式设置的 `FlowDirection` 保持 Avalonia 属性优先级；清除局部值后立即取得当前适用值。根窗口通过动态资源获得应用默认方向，视觉子树始终读自身的有效属性。

**有发起者的弹层延续局部方向。** Avalonia 为弹出宿主设置 Popup 作为逻辑父级；排除 PopupRoot 后，局部 RTL 区域中的菜单能在全局 LTR 窗口内保持 RTL。OverlayPopupHost 原本就不是 TopLevel。代码创建的 Popup 若仅有 `PlacementTarget` 且缺少逻辑 owner，应在打开期间从锚点桥接默认值，保留显式 Popup 或内容根方向；换锚点、关闭或卸载时解除。具有独立窗口语义的设置窗和普通 Dialog 窗口仍接受窗口根规则，明确要求跟随调用区的宿主应传递该 owner 的方向。[Avalonia 打开时建立逻辑父级](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/src/Avalonia.Controls/Primitives/Popup.cs#L457-L464)

**显示中的弹层要重新定位。** AtomUI Desktop Popup 在已打开期间观察定位所用的有效方向。方向变化后，在继承和布局完成时合并为一次 `HandlePositionChange()`，复用项目已有的位置更新入口和当前 Popup 的碰撞、箭头几何逻辑。执行前核对仍是同一次打开、同一锚点和当前宿主；关闭、卸载或换锚点后取消旧回调。保留原宿主、焦点、选择和开合状态。设置 API 的传播契约也适用于正常继承的第三方控件；第三方自有浮窗的定位由其宿主实现负责。[Desktop Popup 位置更新](../../../src/AtomUI.Desktop.Controls/Popup/Popup.cs) · [现有重定位适配](../../../src/AtomUI.Desktop.Controls/Popup/PopupReflectionExtensions.cs)

### 1.4 原型证据和全局切换的发布门槛

2026-11-30 使用临时 Headless 驱动，将上述覆盖 Provider 接入现有 AtomUI 根 Style 和语言 Provider，使用 Avalonia 12.2.0、net10.0。分别运行 AtomUI Desktop Window 的 Overlay 路径，以及启用 Headless 独立弹出窗口的 PopupRoot 路径。原型仅注入候选机制，未加入产品程序集。临时驱动和专用产物已清理。

| 操作 | 原型实测 |
| --- | --- |
| 两扇窗口打开后固定 RTL，再打开第三扇；给第二扇窗口及一个子元素固定 LTR | 现有窗口和新窗口均收到全局方向。第二扇窗口的局部值跨全局切换生效，清除后立即恢复当前全局方向；子元素的显式 LTR 保留。只改方向时语言 revision 未变。 |
| 固定 LTR，从 en-US 切至 ar-SA，再恢复跟随语言 | 固定期间窗口保持 LTR，恢复后立即变为 RTL，再切回 en-US 恢复 LTR。另在 Desktop 宿主上验证 en-US 与 zh-CN 的切换。 |
| LTR 窗口中的 RTL 区域打开 Popup | 原根 Style 匹配所有 TopLevel 时，独立 Popup 的触发器和 Popup 为 RTL，PopupRoot 与内容却为 LTR。只收窄根选择器后，PopupRoot 和内容均为 RTL。Overlay 与修正后的 PopupRoot 在打开期间切换，宿主实例保持同一个。 |
| 锚点宽 80、内容宽 120，测量内容左边缘减锚点左边缘 | 两种宿主结果一致：从 LTR 切到 RTL，只更新方向时仍为 0；在同一宿主调用既有重定位入口后变为 −40，与重新打开的 RTL 对照一致。反向切换从 −40 恢复到 0。 |

**发布门槛。** Core 常驻测试覆盖三态解析、同向模式变更的通知、语言 revision、多窗口与局部覆盖、启动失败回滚及释放。Desktop 临时验收沿用上表的 80/120 不等宽锚点，覆盖打开中连续切换与关闭前排队的回调，再用真实桌面窗口核对原生 PopupRoot 与 Overlay 的焦点、命中和最终边缘。Gallery 在全局设置中提供“跟随语言／从左到右／从右到左”单选，另列界面语言选项，从同一个设置对象读取当前模式。上表记录的是原型。正式实现、启动偏好、生命周期和实机验收的当前结果见[逐项任务记录](../plans/2026-11-30-bidirectional-control-refactoring.md)。[Gallery 设置入口](../../../src/AtomUI.Toolkits.GalleryBase/Shell/GalleryWorkspaceViewModel.cs)

## 2. 控件如何解释方向

| 控件契约 | LTR 与 RTL 下的行为 |
| --- | --- |
| 阅读起点与终点 | 横排布局的 Start 在 LTR 下位于左侧，在 RTL 下位于右侧。CompactSpace 的第一项始终对应集合首项，组合外侧的圆角随阅读起点换边。 |
| 物理边与弹层位置 | 显式指定物理左边或右边时，按指定边定位。沿起始边对齐时，读取锚点的有效方向。碰撞避让后，箭头和动效使用实际位置。 |
| 导航与数值 | Pagination 的“上一页”始终使页码减一，箭头指向该方向下的上一页。横向 Slider 的物理右键使聚焦手柄向屏幕右侧移动，数值增减取决于数轴方向及反向设置。 |
| 验收 | 在窗口坐标中测量最终边缘和图标朝向，发送实际按键或指针操作，核对页码、数值或焦点变化。 |

## 3. AtomUI 已有的方向基础

| 已有机制 | 本方案中的职责 |
| --- | --- |
| `LanguageDefinition.TextDirection → LanguageState.TextDirection → LanguageResourceProvider → ApplicationScope → TopLevel.FlowDirection` | 语言 revision 与方向资源同步。应用已有的根 Style 使用 DynamicResource；局部控件按 Avalonia 优先级覆盖。切换无需重新生成 Token、重新注册设计语言或逐控件订阅语言服务。[语言资源投影](../../../src/AtomUI.Localization/Resources/LanguageResourceProvider.cs) · [根 Style](../../../src/AtomUI.Core/ApplicationScope.cs) |
| Avalonia 的 `FlowDirection` 是可继承属性。Visual 比较自身和视觉父级是否应镜像，二者不同才在边界设置 `HasMirrorTransform`。坐标变换也包含该矩阵。 | 普通面板可以按同一套局部坐标排列；RTL 子树中的 LTR 子树可以恢复原有方向。某个子元素的 `HasMirrorTransform == false` 只说明该节点无需追加镜像。判断最终朝向要看变换到窗口后的结果。[Visual](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/src/Avalonia.Base/Visual.cs#L841-L862) · [坐标变换](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/src/Avalonia.Base/VisualExtensions.cs#L106-L114) |
| Avalonia TextBlock 用段落方向排版并绕过通用视觉镜像；Image 默认也绕过。AtomUI 的 AbstractEllipsis 把方向传入 TextLayout，自己定位省略操作；TreeView 用方向解释左右键。 | 复用这些已分清职责的路径。文本存储和剪贴板使用逻辑字符顺序；混合阿拉伯文、数字、括号与英文由文本布局处理。通过光标、选区和复制验证文字契约。[TextBlock](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/src/Avalonia.Controls/TextBlock.cs#L399) · [Ellipsis](../../../src/AtomUI.Controls/Ellipsis/AbstractEllipsis.cs) · [TreeView](../../../src/AtomUI.Desktop.Controls/TreeView/TreeView.KeyboardNavigation.cs) · [Unicode 双向算法](https://www.unicode.org/reports/tr9/) |

应用可以直接表达作用域。以下示例假定窗口的 FlowDirection 已由 AtomUI 启动链提供。

```xml
<StackPanel FlowDirection="RightToLeft">
    <TextBlock Text="البريد الإلكتروني" />
    <TextBox FlowDirection="LeftToRight" Text="support@example.com" />
</StackPanel>
```

改变 StackPanel 的值只影响这棵子树。编辑器保留自己的显式方向。对于代码设置的局部值，可用 `ClearValue(Visual.FlowDirectionProperty)` 恢复继承；绑定或样式自有的覆盖由其原所有者解除。

## 4. 已经复核的三个控件问题

使用现有 Gallery 测试宿主、AtomUI 的 `AntDesignLanguage`、Debug/net10.0 产物和真实控件模板，在临时 Headless 驱动中测试。窗口为 LTR，分别将内部 StackPanel 设为 LTR 和 RTL。表中坐标是该次用例的观测值，不作为实现常量。临时驱动及其专用产物已清理。另用当前源码重跑 `Scope_Projects_FlowDirection_Through_The_Same_Language_Provider`，1 项通过，验证阿拉伯语窗口切换至英语并复用同一 Provider。[现有根方向测试](../../../tests/AtomUI.Core.Tests/Localization/ApplicationScopeTests.cs) · [Gallery Headless 入口](../../../tests/AtomUIGallery.Tests/AvaloniaTestApp.cs)

| 用例 | 观察 | 首选改动 |
| --- | --- | --- |
| Select 显式 `TopEdgeAlignedRight` | 两个方向下 `PART_Popup.RequestedPlacement` 均为 `BottomEdgeAlignedLeft`。AtomUI Window 中锚点顶边 Y=168、高 32，弹层顶边 Y=204、高 36，确实出现在下方；上下均有空间。局部 RTL 时 Popup、OverlayPopupHost、内容方向都为 RTL。 | 先让 Select 默认主题绑定已有 `PopupPlacement`。TreeSelect 已采用该接法。用上下布局排除左右镜像和等宽下拉带来的误判，再验显式左右对齐。[Select 模板](../../../src/AtomUI.Desktop.Controls/Select/Themes/SelectTheme.axaml) · [选择器映射](../../../src/AtomUI.Desktop.Controls/Select/AbstractSelect.cs) · [TreeSelect 模板](../../../src/AtomUI.Desktop.Controls/TreeSelect/Themes/TreeSelectTheme.axaml) |
| 横向 Slider，焦点在实际滑块上，初值 40，步长 5，按物理右键 | 四组数值都从 40 到 45。LTR 普通和 RTL 反向时，中心 X 增加约 10.6 DIP。RTL 普通时 X 从 341.1 降到 330.6；LTR 反向时也向左。视觉数轴已经随布局和反向设置变化，键盘增量固定。 | 在掌握 Orientation 与 IsDirectionReversed 的层把物理箭头换算成值变化，保留既有聚焦手柄、量化、双向绑定与可访问性逻辑。拖动使用轨道本地坐标，无需再反转一次。[键盘处理](../../../src/AtomUI.Controls/Slider/AbstractSlider.cs) · [桌面手柄](../../../src/AtomUI.Desktop.Controls/Slider/Slider.cs) · [轨道坐标](../../../src/AtomUI.Desktop.Controls/Slider/SliderTrack.cs) |
| 普通与简版 Pagination，当前第 5 页 | RTL 上一页按钮位于右边。普通版选择 `RightOutlined`，其局部横向单位映射到窗口为 −1，箭头因此朝左；简版保留 `LeftOutlined`，同样的 −1 使箭头朝右。两个版本的业务动作相同。 | 默认导航字形统一使用 LTR 基准，在当前可镜像的图标槽只由框架镜像一次。核对普通、简版和跳页项。用最终朝向、点击后的页码和无障碍名称验收；用户提供的品牌或内容图形独立处理。[普通分页](../../../src/AtomUI.Desktop.Controls/Pagination/Pagination.cs) · [简版模板](../../../src/AtomUI.Desktop.Controls/Pagination/Themes/SimplePaginationTheme.axaml) · [Icon 绘制](../../../src/AtomUI.Core/Controls/Icon/Icon.cs) |

## 5. 实现边界与兼容性决定

### 模板、逻辑边与图形

- 公共契约中用 Start/End 表示阅读起止，用 Left/Right 表示已承诺的物理边；Horizontal/Vertical 只描述轴向。旧成员逐个核对其文档和可观察行为。保留已有枚举值、序列化、绑定及第三方模板语义。
- 普通 Grid、StackPanel、CompactSpace 保持声明顺序。先用不对称首尾间距、第一项与末项的外圆角检查镜像。只在绘制者绕过镜像，或计算已进入窗口物理坐标时显式换边。用局部坐标计算尺寸与非对称边距的控件也要验证嵌套相反方向的子树。[CompactSpace 首尾项](../../../src/AtomUI.Desktop.Controls/Space/CompactSpaceItem.cs)
- 视觉默认值放既有控件的 AXAML ControlTheme，按现有设计语言和控件主题装载入口生效；替换模板仍经属性契约消费方向。能够由主题表达的字形选择与样式优先声明。方向属于实例状态；现有间距与半径 Token 继续表达数值。Semantic PART 的起始/结束含义要能跨方向，应用定制沿用生成的专用 Style。[AtomUI 桌面主题注册入口](../../../src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/AntDesignDesktopControlsExtensions.cs) · [Semantic PART](../../architecture/systems/theming/semantic-parts.md)
- 先使 Pagination 自有的语义箭头一致。品牌、商标、照片、地理方向属于内容，其朝向应保真；上一页、下一页、进入子级属于阅读导航。自定义图标遵守其槽位的契约。如果确实需要固定内容方向，把边界放在图形本身，让它仍可随布局移动。公共 Icon 基类默认值影响整个图标库，首批保持现有行为。

### Popup 的定位流水线

1. **确定来源。** 内容默认继承发起控件作用域，允许内容根显式覆盖。对齐起始边由锚点的有效方向决定，平台位置由实际宿主坐标决定。例如 RTL 菜单可以打开内容为 LTR 的代码提示，定位仍由菜单决定。有明确 owner 的非模态服务采用该 owner；没有局部 owner 才取窗口默认。已测的 Select Overlay 已正确取得局部方向，优先保留现有继承链。
2. **形成请求。** 区分默认的“下方起始边”、用户指名的物理边和屏幕避让后的实际边。建议为 Select 的既有枚举**追加** `BottomEdgeAlignedStart`（提议名称），使“随方向”和“物理左边”在绑定中可区分。先修模板接线。将默认值从 `BottomEdgeAlignedLeft` 改为新值会改变默认 getter、序列化默认比较及部分样式选择器，单独评审并记录迁移；在获准版本边界前保留现行属性默认值。现有 Drawer.Left/Right 与 Select 公开枚举的物理边遵循各自文档。[Select 公共枚举](../../../src/AtomUI.Desktop.Controls/Select/SelectPopupPlacement.cs) · [Drawer 公共枚举](../../../src/AtomUI.Desktop.Controls/Drawer/DrawerPlacement.cs)
3. **把请求换算到宿主。** 普通 PopupRoot 与 OverlayPopupHost 都将宿主方向传给 Avalonia positioner。12.2.0 在 Custom 回调返回**之后**才为 RTL 交换水平 Anchor/Gravity；该步骤保留 Offset。以 RTL 宿主上的物理右边为例，留给框架交换的路径应编码为交换前的左锚点；业务控件只声明要右边。AtomUI 还有两条不同路径：有客户区装饰阴影的 Overlay 可直接提交已约束矩形及 `None/None`，独立浮层求解器会自行执行 `MirrorPlacement`。三者分别测试，方向转换只由实际拥有坐标的层做一次。[Avalonia 回调与换边](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/src/Avalonia.Controls/Primitives/PopupPositioning/IPopupPositioner.cs#L490-L569) · [AtomUI Popup](../../../src/AtomUI.Desktop.Controls/Popup/Popup.cs) · [客户区约束](../../../src/AtomUI.Desktop.Controls/Popup/PopupUtils.cs) · [独立求解器](../../../src/AtomUI.Controls/Primitives/ArrowDecoratedBox/OverlayPlacementSolver.cs)
4. **共享最终几何。** 在同一坐标系内完成避让，用已解析的定位边、碰撞翻转及锚点/内容矩形驱动箭头和 `PlacementMotionContext`。菜单保留现有独立子菜单与 Dropdown 内嵌子菜单的原点规则。宿主方向继承和打开中的重定位遵循第 1.3 节。实机验证同时记录请求边、宿主方向、实际边和避让标记，并核对焦点、选择和开合状态。[动效上下文](../../../src/AtomUI.Core/Animations/Motion/PlacementMotionContext.cs) · [菜单原点](../../../src/AtomUI.Desktop.Controls/Popup/PopupMotion.cs) · [视觉宿主归属](../../architecture/systems/rendering/visual-layers.md)

### 键盘、指针、数据与辅助技术

- **Slider。** 对横向物理 Right，建议数值步进符号为 `(RTL XOR IsDirectionReversed) ? -1 : +1`，Left 相反。这个式子只解释物理横向按键；在已经镜像的轨道上再次用于布局或指针会重复翻转。纵向的上下键按实际数轴和反向设置判断，单独核实既有辅助按键的数值语义。Home/End 仍到最小/最大，范围滑块移动当前聚焦的手柄。LTR 下显式反向的键盘行为也会改变，需列为可观察的交互修正。
- **TreeView、Cascader 与表格。** 展开/退回以逻辑前进/后退解释，物理左右键随阅读方向映射；表格左右移动按屏幕相邻的可见列，编辑态先遵守编辑器的光标契约。保持源集合、页号、选择键和列标识稳定。DataGrid 键盘源文件保留 FlowDirection TODO，列重排、冻结列、横向滚动和虚拟化应由独立包按实测结论处理。[Cascader](../../../src/AtomUI.Desktop.Controls/Cascader/CascaderView.cs) · [DataGrid 键盘](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Keyboard.cs)
- **指针与自绘。** `GetPosition(target)` 返回目标本地坐标，屏幕边与本地零点在 RTL 下可能位于相反侧。拖动、半星命中、裁剪、滚动条和范围选区先核对实际坐标来源。抽样 Rate 半星、Ellipsis 混合文本、Tab 指示器各一个原场景；以视觉位置、命中元素、提交值和复制结果判断。切换方向保留焦点及业务值；分页的 AutomationName 仍为“上一页/下一页”。[指针坐标](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/src/Avalonia.Base/Input/PointerEventArgs.cs#L106) · [Rate](../../../src/AtomUI.Controls/Rate/AbstractRate.cs) · [Tab 指示器](../../../src/AtomUI.Controls/TabControl/AbstractTabControl.cs)

### 运行中切换的成本

沿用可继承属性通知，只让缓存了方向相关结果的对象使相应缓存失效。影响字形排版和换行时重测文字，影响指示器位置时重排指示器，只有绘制发生变化时仅重绘。方向切换不重建 ItemsSource，不全量重建可回收容器。若跨宿主确需订阅，订阅由打开实例持有，变更锚点先解除旧订阅，关闭和重套模板时释放。Gallery 验证用已打开的弹层、保留焦点的输入框、已选分页项观察切换前后状态。

## 6. 实施顺序与完成条件

各阶段的控件清单、实现入口、前置依赖和逐项验收条件统一维护在[全控件 LTR／RTL 重构任务与验收计划](../plans/2026-11-30-bidirectional-control-refactoring.md)。

| 批次 | 修改所有者 | 退出条件 |
| --- | --- | --- |
| 0 · 全局切换 | Core 的启动与应用设置、Desktop Popup、Gallery 全局设置。 | 第 1.4 节的全局门槛通过，含局部方向、打开中弹层的位置和真实桌面窗口核验。 |
| 1 · 三项已证实的行为 | Desktop Select 自有 AXAML；Desktop Pagination 与简版模板；Controls 的 Slider 键盘入口及 Desktop 对轴、反向、焦点手柄的解释。优先在现有文件内完成。 | 以第 4 节原用例得到修改前失败、修改后通过。Select 在上下均可用时按指定边展开；不等宽内容能区分左右。Slider 四组方向组合中物理左右键与最终位移一致。两个分页版本在同一方向给出相同导航朝向，实际页号和读屏名称正确。 |
| 2 · 跨宿主定位 | Desktop Popup / PopupUtils、受影响的选择器或菜单、Controls 中独立定位求解器。仅在确认调用者需要的地方提取内部纯几何函数。 | 同一个局部 RTL 触发器分别使用 Overlay 与真实原生 PopupRoot；窗口其余区域 LTR。验证默认起始边、显式物理边、贴屏碰撞、非零横向 offset，以及显示中 RTL→LTR：内容、箭头、动效起点和命中位置一致。客户区装饰分支单独记录。对新增默认枚举另作兼容性决策。 |
| 3 · 全控件验收 | 各控件族、可选包及 Gallery 按任务清单分别验收，公共部件通过实际消费控件验证。 | 每个控件族均有可核查的结果。控件特有目标包括紧凑组首尾圆角、混排选区、半星点击、菜单展开键和标签指示器。DataGrid 分别记录冻结边、虚拟滚动、编辑导航、行操作和列筛选的结果。 |

首批沿用现有 AOT 注册和 `Visual.FlowDirection`，应用设置页通过作用域内的设置对象接收通知。既有框架内核契约复用常驻测试；具体控件用临时用例与必要的真实窗口验证，清理后再运行改动模块的定向检查。尚待实机验证的项目是原生 PopupRoot、带客户区装饰的定位、平台辅助技术和 DataGrid 交互。本次 Headless 结果限于第 1.4 节和第 4 节所列场景。[测试与验收规范](../../engineering/development/test-value-and-lifecycle.md)

# Skeleton 桌面版架构设计

## 1. 控件定位

`Skeleton` 在数据就绪前用头像、标题和段落模拟内容布局。应用负责启动请求、处理错误并更新
`IsLoading`。只有一块占位区域时，可以直接使用头像、按钮、输入框、图片、节点、标题、行或段落。

桌面控件由 `AtomUI.Desktop.Controls` 包提供，CLR 命名空间同名，AXAML 使用 `https://atomui.net`。
共享逻辑位于 `AtomUI.Controls` 包。

```xml
<atom:Skeleton IsLoading="{Binding IsLoading}" IsShimmerEnabled="True"
               IsShowAvatar="True" ParagraphRows="4" TitleWidth="45%">
    <ContentPresenter Content="{Binding Profile}" />
</atom:Skeleton>
```

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 使用同一套属性和模板。切换风格、明暗或密度时，间距、尺寸、
底色和高光由当前作用域的资源决定。各语言的微光配色和周期见 [Token 设计](token.md)。

## 3. API 与契约模型

| 场景 | 属性 | 默认值与边界 |
| --- | --- | --- |
| 内容切换 | `IsLoading`、`Content`、`ContentTemplate` | 初始显示真实内容。水平和垂直内容对齐仅作用于真实内容 |
| 头像 | `IsShowAvatar`、`AvatarSizeType`、`AvatarSize`、`AvatarShape` | 默认隐藏。组合主题选用 Large。显示标题且不显示段落时默认方形，其余默认圆形 |
| 标题 | `IsShowTitle`、`TitleWidth` | 默认显示。隐藏头像且显示段落时宽 38%，其余默认 50% |
| 段落 | `IsShowParagraph`、`ParagraphRows`、`ParagraphLastLineWidth`、`ParagraphLineWidths` | 默认显示。行宽列表非空时按列表长度显示。列表为空时，隐藏头像且显示标题时 3 行，其余默认 2 行。末行默认 61% |
| 线条 | `LineWidth`、`IsRound` | 独立行默认满宽，标题默认半宽。圆头默认关闭 |
| 微光 | `IsShimmerEnabled`、`MotionDuration`、`MotionEasingCurve` | 默认静止。周期非正时停止。曲线为空时使用默认三次贝塞尔曲线 |

这些默认组合允许实例赋值和绑定覆盖。行数必须大于等于 1。使用 `Dimension` 指定 0 至 100 的百分比
或有限非负 DIP 长度。百分比相对于该行实际可用宽度，绘制宽度不会超出分配区域。

未指定行数时，两个示例均显示三行，打开头像也会保留第三行。若只想覆盖第一行，可指定 `Rows="3" LineWidths="80%"`。
显式行数、绑定和应用样式按 Avalonia 优先级覆盖主题推导。清除覆盖后恢复按当前列表推导的行数。

```xml
<atom:SkeletonParagraph LineWidths="80%,160,60%" />
<atom:Skeleton IsLoading="True" IsShowAvatar="True" ParagraphLineWidths="80%,160,60%" />
```

独立段落使用 `Rows`、`LastLineWidth`、`LineWidths`，默认 2 行且末行满宽。逐行列表按从上到下的
顺序取值。有效条目优先，缺失或无效条目在末行使用末行宽度，在其余行使用默认宽度。多余条目留待行数增加时使用。

```csharp
var widths = new ObservableCollection<Dimension>
{
    new Dimension(80, DimensionUnitType.Percentage),
    new Dimension(160)
};
var paragraph = new SkeletonParagraph { Rows = 3, LineWidths = widths };
widths[1] = new Dimension(120);
```

两个逐行属性均接受 `IReadOnlyList<Dimension>?`。要在原集合上修改内容，请使用
`INotifyCollectionChanged` 集合，例如 `ObservableCollection<Dimension>`。使用数组或普通列表时，
请替换属性值。赋值为 `null` 恢复全部默认宽度。

## 4. 行为与状态模型

| IsLoading | IsShimmerEnabled | 组合骨架的显示结果 |
| --- | --- | --- |
| false | 任意 | 显示内容，不保留占位树。内容里的其他骨架可独立播放 |
| true | false | 显示静态占位块 |
| true | true | 满足有效可见、前台活动和正周期条件时，共享一条微光带 |

派生类可调用 `protected void UpdateShimmerState()` 重评所属宿主的运行条件。该方法保持绑定值和当前进度，脱离视觉树后调用无效果。

独立元素只需设置 `IsShimmerEnabled`。占位树内的子骨架由最外层宿主统一控制，隐藏祖先或切至后台会暂停，
恢复时重新开始。全局 `EnableMotion` 不控制该持续加载反馈。自定义缓动曲线须可在渲染线程安全求值。

## 5. 视觉与主题模型

- `SkeletonAvatar` 默认 Middle。设置有限非负 `Size` 可覆盖预设，清除或设回 `NaN` 时恢复当前尺寸档。
- `SkeletonButton` 的方形和圆头形自然宽度为高度的两倍，圆形的宽度等于高度。
  `SkeletonInput` 的自然宽度为高度的五倍。两者均支持 `IsBlock`，圆形按钮保留直径。
  有限空间按可用宽度伸展，无界水平布局保留自然宽度。
- 上述三个控件支持 Small、Middle、Large 和 Custom。Custom 未明确指定的尺寸以中档为基线。
- `SkeletonImage` 默认显示居中的图片图标，`SkeletonNode` 使用自定义内容及模板。两者默认正方形，
  独立设定宽高后背景填满实际内容盒。

## 6. 控件家族与集成关系

Card、Dialog、MessageBox、Statistic、TimerStatistic 和 Gallery 延迟示例在内容加载时使用组合骨架。
ImagePreviewer 使用图片占位。组合骨架对 Token owner 透明，真实内容继续继承宿主的资源作用域。
按钮和输入框骨架仅表达外形，无点击、编辑或表单提交行为。

## 7. 兼容性不变量

同一骨架的静态块和活动块共享内容层。停止动画后恢复原背景，包括用户样式。替换内容时解除旧逻辑子级关系。
换肤后显式尺寸及逐行宽度继续生效。自定义外观使用 [Semantic Part 专用样式](semantic-part.md)。

## 8. 专项模型

段落只增删尾部行，保留其余行的实例。组合骨架仅在加载、模板可用且已挂载时构建占位树。
微光宿主在坐标变换后按块内侧圆角裁剪，渲染过程见 [实现原理](implementation.md)。

## 9. 文档导航与验证策略

在 Gallery 的 Skeleton 页面检查行数、圆角、形状和内容切换。跨风格验收同时核对实际加载的主题、
几何尺寸、静帧和微光。定制入口见 [Semantic Part](semantic-part.md)，配色见 [Token](token.md)，
迁移说明见 [变更记录](changelog.md)。

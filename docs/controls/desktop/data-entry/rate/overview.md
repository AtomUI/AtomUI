# Rate 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.Rate` 用一排星形、图标或文字收集单个评分。应用负责评分文案、统计和持久化。
使用 `AtomUI.Desktop.Controls` 包，AXAML 命名空间为 `https://atomui.net`。

```xml
<atom:Rate Value="{Binding Rating}" IsAllowHalf="True" />
<atom:Rate DefaultValue="3.5" IsAllowHalf="True" IsReadOnly="True" />
```

## 2. 设计语言

所有内置设计语言共用评分规则、键盘方向和事件单位。AntDesign、PrimeNG 与 Shadcn 通过
[Rate Token](token.md) 决定颜色、尺寸和悬停缩放。切换外观或密度不改动已提交评分。

## 3. API 与契约模型

| 入口 | 默认值 | 语义 |
| --- | --- | --- |
| `Count` | 5 | 星数及评分上限。负数按零处理 |
| `Value` | null | 以星为单位的 `double?`，null 表示未评分，0 表示零分，默认双向绑定，支持 Avalonia 数据验证 |
| `DefaultValue` | null | 只在首次初始化且没有任何评分值或绑定时采用。显式 null、0、样式和暂未就绪的绑定优先 |
| `DisplayValue` | null | 只读，悬停时显示预览星数，其他时间显示已提交值 |
| `IsAllowHalf` | false | 开启后步长为 0.5，关闭时为 1 |
| `IsAllowClear` | true | 再次点击已选分值时清为 null |
| `IsReadOnly` | false | 阻止用户打分，允许代码、绑定和表单改值 |
| `IsHoverPreviewEnabled` | true | 控制指针预览，关闭后仍可点击 |
| `IsKeyboardEnabled` | true | 控制左右方向键和星项键盘焦点标记 |

`ValueChanged` 通知已提交评分的变化。`HoverValueChanged` 只报告预览星数。进入和退出同分值也分别通知，未预览时为 null。
两者的 `RateValueChangedEventArgs.OldValue` 和 `NewValue` 均为只读的 `double?`。清空会写回 null，双向绑定请选择可空源或显式映射。需要星项下标时，
正分取 `(int)Math.Ceiling(value) - 1`，零分没有选中项。

## 4. 行为与状态模型

评分先限制在零到 `Count`，再按当前步长就近取值，中点向上。非数值 `NaN` 和负无穷取零，正无穷取上限。
例如输入 2.5，整星模式显示 3，半星模式显示 2.5。改变上限或步长时重新计算有效值。
若属性源仍保留原始输入，恢复限制前的配置可重新显示该输入。绑定源收到回写后的值以绑定源为准。

- 悬停只预览。离开、移到星间空隙或关闭预览会恢复已提交值。没有预览时，程序赋值只发出评分通知。
- 同一指针在同一颗星按下和释放才提交，半星取释放位置。移到另一颗星、被遮挡或释放在控件外都会取消。
- 控件获得焦点且没有预览时，左右方向键沿屏幕上的星序调整一步。在从右向左的布局中，左键增加评分。
- 只读状态保持正常配色。禁用状态遵循自身及祖先的有效启用状态。两种状态均不接受指针或键盘评分。

## 5. 视觉与主题模型

`Character` 默认为空，显示实心星。可传入 `Icon`、字符或字符串，字符串取首个文本元素。
赋回 `null` 恢复星形。文字跟随当前字体族、字重与字形样式，字号随星项尺寸变化。
`StarColor` 控制选中部分及键盘焦点框，`StarBgColor` 控制底色。清除本地画刷后恢复当前主题。
`SizeType` 支持 Small、Middle、Large，默认 Middle。`IsMotionEnabled` 控制缩放过渡，关闭时直接到达目标比例。

## 6. 控件家族或集成关系

`AbstractRate` 提供评分、输入及 `IFormItemAware`。表单读写 `double?`，清空或写入空值恢复为未评分。
预览不会回写表单或 ViewModel。桌面 `Rate.ToolTips` 接受按星序排列的字符串列表，
缺失或空引用条目不显示提示。列表内容改变后应替换列表实例。

## 7. 兼容性不变量

所有输入路径共用同一评分范围和步长。重复提交相同有效值不会再次通知评分变化。
主题通过 `PART_RateItems` 提供 `ItemsControl`，星项、画刷和布局节点是内部实现。
公开用法依赖 Rate 本身的属性、事件与 Token。迁移要点见[变更记录](changelog.md)。

## 8. 专项模型

半星以评分起始方向为准。第一颗星在左侧时左半边代表 0.5，第一颗星在右侧时右半边代表 0.5。
焦点虚线跟随当前评分所在的星，零分时指向第一颗，零星时没有焦点框。焦点、预览和已提交值分别维护。

## 9. 文档导航与验证策略

[实现原理](implementation.md) 说明模板、输入和资源所有权，[Token 设计](token.md) 说明各设计语言的取值。
验收同时核对数值、星项着色、焦点、事件和表单回写。通过
[Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/DataEntry/Rate/Views/RateShowCase.axaml)
核对双向绑定、提示翻译、只读与禁用、自定义字符及源码展示。

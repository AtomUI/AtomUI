# TextBlock Token 设计

## 1. 作用域

文本继承排版属性。普通 TextBlock 与 HighlightableTextBlock 不创建独立 Token 集。
链接和选择分别通过 Controls[HyperLinkTextBlock] 与 Controls[SelectableTextBlock] 读取有效共享资源。
设计语言提供颜色、动效与字体值，局部覆盖只影响对应范围。

## 2. 颜色与状态

| 对象 | 资源与行为 |
| --- | --- |
| 普通文本 | 继承 Foreground 与字体属性，显式本地值优先 |
| 高亮范围 | 默认继承原前景并加粗。应用或宿主提供高亮前景与底色。纯色底按 LabelOnFill 规则求可读文字颜色 |
| 选择 | SelectionBackground、SelectionForeground，默认 IBeam 光标 |
| 链接 | ColorLink、ColorLinkHover、ColorLinkActive、ColorTextDisabled。EnableMotion 与 StateTransitionDuration 控制过渡 |

高亮显式应用前景优先于对比度修正。透明或无法求色的画刷保留原有前景。
可变画刷的颜色与透明度变化应刷新。链接默认透明，调用方 Background 由正文绘制。
切换主题不能改变控件数据或选区。主题只在 AXAML 的样式 Setter 声明 Transitions。

## 3. 验证

检查独立 Token 身份、局部与应用覆盖、明暗切换、显式画刷保留及卸载回收。
验证可见像素和交互状态。选择与高亮不因主题引入额外视觉子树。参见[实现原理](implementation.md)。

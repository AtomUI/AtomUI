# TextBlock 实现原理

HyperLinkTextBlock 的 PART_Text 投射根 FontSize、FontStyle、FontWeight、Text 与 Background。默认不设置容器背景 Token，保留父级表面；显式根 Background 通过现有绑定绘制。链接前景由启用、悬停、按下和禁用状态决定。SelectableTextBlock 在文字选区绘制独立背景及前景。绑定由 ControlTheme 管理，重新套模板由 Avalonia 清理，不增加订阅。

按[主题生效测试规范](../../../../engineering/development/theme-effect-tests.md)验收受影响的显示效果、资源作用域和生命周期。

## 配色与对比度

`HighlightableTextBlock.HighlightBackground` 只来自应用。高亮片段的文字（`HighlightForeground`，未设置时为 `Foreground`）按 `LabelOnFill` 在该底色上求值；应用设置的 `HighlightForeground`（本地值或应用样式）视为显式值，原样保留；模板从所属控件 Token 绑定的值按主题值求值。继承的 `Foreground` 变化只重新着色高亮片段，不重建文本。存在高亮底色时控件以 `InstanceSurfaceTracker` 跟随主题，并订阅可变画刷的颜色变化；卸载时两者都释放。[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)

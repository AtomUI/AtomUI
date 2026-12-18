# ScrollViewer Token 设计

## 1. 定位

[ScrollViewerToken](../../../../../src/AtomUI.Desktop.Controls/ScrollViewer/ScrollViewerToken.cs)
为两个方向提供一致的视觉尺寸和颜色。基础规则见[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 用途 | 令牌 | 生效范围 |
| --- | --- | --- |
| 滑块粗细 | `LiteModeThumbThickness`、`NormalModeThumbThickness` | 垂直方向控制宽度，水平方向控制高度 |
| 圆角 | `ThumbCornerRadius`、`IndicatorThumbCornerRadius` | 普通滑块及内部指示滑块各自使用一项 |
| 交互颜色 | `ThumbBg`、`ThumbHoverBg`、`ThumbActiveBg` | 静止、悬停、按下 |
| 轨道内距 | `ScrollBarContentHPadding`、`ScrollBarContentVPadding` | 水平、垂直轨道的可用长度 |

## 3. 模式与令牌

Lite 滑块静止时使用较细尺寸，悬停和按下时使用普通尺寸。即使仍在延迟收起阶段，
移出并松开后也恢复细条。自动隐藏策略、展开时间和收起时间由控件属性决定。

## 4. 控件家族影响

桌面滚动条与滑块透明转发令牌归属。局部 `ThemeConfigProvider` 下的嵌套 Viewer
共享覆盖值。原生适配主题也会读取轨道内距，内部指示条使用细条宽度与独立圆角。
轨道背景可通过[专用样式](semantic-part.md)设置，区域令牌不提供这一入口。

## 5. 兼容性要求

变更厚度时同时检查常规留位布局与覆盖布局。增大轨道内距会缩短滑块行程和翻页区域。
仅修改静止色时要给悬停和按下的主题选择器保留作用范围。

## 6. 验证策略

在三种设计语言下比较两轴的静止、悬停和按下颜色。切换局部主题后检查外层样式保留、内层取新值、
兄弟实例未受影响，以及移除专用样式后的回退。参见[架构设计](overview.md)、[实现原理](implementation.md)和[变更记录](changelog.md)。

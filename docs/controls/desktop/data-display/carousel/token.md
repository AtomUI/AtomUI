# Carousel 主题取值

[CarouselToken](../../../../../src/AtomUI.Desktop.Controls/Carousel/CarouselToken.cs) 包含八个轮播专属值。
几何值以 DIP 计，透明度为 0 到 1 的比例。页码、翻页方向和播放状态由控件维护。

| 区域 | 取值 | 使用方式 |
| --- | --- | --- |
| 指示点 | IndicatorWidth、IndicatorActiveWidth、IndicatorHeight | 选中只切换宽度。垂直位置由分页区域整体旋转 |
| 分页条 | IndicatorGap、PaginationOffset | 相邻指示点的间距及分页条距所在边缘的距离 |
| 导航 | ArrowSize、ArrowOffset、ArrowOpacity | 图标宽高、与对应边缘的距离及静止透明度，悬停时完全不透明 |

Ant Design 和 Shadcn 的默认指示点为 16 × 3，选中为 24 × 3，间隔取有效全局间距。
PrimeNG Aura 和 Nora 为 28 × 8，Lara 为 14 × 14，三者激活前后同宽，间隔为 8。
默认箭头图标为 16，静止透明度为 0.2，箭头偏移来自 SpacingXS。分页边距为 12。
局部覆盖和当前设计语言规则决定最终取值。

模板通过 Carousel 的有效资源获取 EnableMotion 和 MotionDurationSlow。
PrimeNG 在轮播作用域将后者设为 500 毫秒。清除本地覆盖后应恢复当前主题值。
指示点和箭头覆盖在页面内容上，分别读取 Carousel 和 CarouselNavButton 作用域中的 ColorWhite。
轮播页面可能包含图片或独立的填色，选用适合深色媒体表面的前景，不用宿主背景推断图片颜色。
CarouselPage 对 Token 所有者透明。使用图片或自定义底色时应核对浅色和深色主题下的对比度。

变更任一取值后核对三套语言、明暗和密度切换，尤其是左右分页的旋转、箭头边距与局部覆盖的恢复。
参见[公共契约](overview.md)与[语义部件](semantic-part.md)。

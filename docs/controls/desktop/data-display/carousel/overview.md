# Carousel 走马灯

`AtomUI.Desktop.Controls.Carousel` 在一个视口中展示一页内容。它继承
`AtomUI.Controls.Commons.AbstractCarousel`，使用 Avalonia 单选模型。轮播使用
`AtomUI.Desktop.Controls` 包和 `https://atomui.net` 命名空间。

## 页面和选择

可以直接提供 `CarouselPage`、任意控件，或将 `ItemsSource` 与 `ItemTemplate` 配合使用。
数据模板接收原始数据。选中项由 `SelectedItem` 和从零开始的 `SelectedIndex` 表达，
空集合的索引是 -1。移动当前项时选中位置跟随该项。监听继承的 `SelectionChanged` 获取选择变化。

```xml
<atom:Carousel Height="160" Background="#364D79" Foreground="White"
               IsShowNavButtons="True" IsAutoPlay="True"
               IsShowTransitionProgress="True" IsSwipeEnabled="True">
    <atom:CarouselPage HorizontalContentAlignment="Center"
                       VerticalContentAlignment="Center">1</atom:CarouselPage>
    <atom:CarouselPage HorizontalContentAlignment="Center"
                       VerticalContentAlignment="Center">2</atom:CarouselPage>
</atom:Carousel>
```

## 导航

- `Next()`、`Previous()` 各移动一页，空集合不执行操作。`IsInfinite` 默认开启，关闭后停在首末页。
- `IsShowNavButtons` 默认关闭。开启后只显示可用的方向，少于两页时隐藏两个箭头。
- `IsShowPagination` 默认开启。`PaginationPosition` 默认为 Bottom。Top 和 Bottom 对应水平翻页，
  Left 和 Right 对应垂直翻页。隐藏指示器仍保留翻页方向。
- 聚焦指示点后可用 Enter 或空格选页，沿轮播轴使用方向键翻页，Home 和 End 定位首末页。
  页面内的输入控件保留自己的键盘处理。
- `IsSwipeEnabled` 默认关闭。启用后，在页面区域按下并沿主轴移动至少 30 DIP，且主轴位移超过
  另一轴，松开时翻一页。导航按钮、分页区域、取消捕获和未达到阈值的拖动不触发滑动翻页。

## 自动播放与动画

`IsAutoPlay` 默认关闭，`AutoPlaySpeed` 默认三秒，非正值停止计时。自动播放需要至少两页、
宿主可用、控件挂树且有效可见、启用、应用处于活动状态。滑动期间暂停，恢复后重新计时。
关闭循环时，到达末页停止计时，返回前页或新增下一页可恢复。`IsShowTransitionProgress`
默认关闭，开启时指示当前播放周期。

`IsMotionEnabled` 默认跟随主题，关闭后立即换页，自动播放仍可运行。
内置 `TransitionEffect` 默认为 Scroll，也可选 Fade。时长来自 `PageTransitionDuration`，
进入和退出缓动分别为 `PageInEasing` 和 `PageOutEasing`。显式提供的 `PageTransitionOverride`
优先于内置效果，自行决定时长和缓动，并须响应取消。置空后下次换页使用当前内置配置。

## 定制与维护

- [语义部件](semantic-part.md)覆盖视口、前后按钮和分页区域。
- [主题取值](token.md)解释三套设计语言下的尺寸、间距与透明度。
- [实现原理](implementation.md)说明容器、计时和动画的所有权。编译绑定和生成式样式支持 NativeAOT。
- [迁移记录](changelog.md)列出外部模板和调用方需要调整的契约。
- [Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/DataDisplay/Carousel/Views/CarouselShowCase.axaml)
  展示动态数据、四方向、有限播放、进度和样式定制。

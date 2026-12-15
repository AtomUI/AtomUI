# AdornerLayer 装饰层

## 控件定位

键盘焦点框使用 Avalonia 自带的 `AdornerLayer`，由 AtomUI 提供默认主题。
水印等随内容移动的装饰使用 `AtomUI.Controls.Primitives.ScopeAwareAdornerLayer`。
两者都把装饰放在目标上方，宿主和附加属性各自独立。

## 设计语言

Ant Design、PrimeNG 和 Shadcn 共用焦点模板。画刷、线宽和间距由当前语言和有效作用域决定。
切换主题保留现有焦点与装饰目标。

## API 与契约模型

- 为单个目标设置装饰时，调用 `ScopeAwareAdornerLayer.SetAdorner(target, control)`。新值替换旧值，传入 `null` 移除。
- 手动管理图层子项时，使用 `GetLayer(visual)` 取得就近宿主的图层。它可能按需创建图层，找不到宿主时返回 `null`。
  调用方自己维护子项和 `SetAdornedElement(adorner, visual)` 的对应关系。
- `LayerHost` 表示作用域宿主。目标是 `Visual`，装饰是 `Control`。两种管理方式应分别使用。

## 行为与状态模型

通过附加属性设置的装饰在目标挂载时显示，离树时退出图层，重新挂载时重新选层。
装饰的逻辑父级为目标，视觉父级为图层。键盘导航的活动项可以显示焦点框，同时由导航控件保持实际焦点。

## 视觉与主题模型

默认焦点框不参与命中，可跟随圆角、边框与祖先裁剪。卡片标签和部分列表项使用内描边。
应用可以替换 `DefaultFocusAdorner`。自定义模板自行决定绘制方式与资源。

## 控件家族与集成

徽标与焦点框位于所在表面的装饰层。水印和 Gallery 吸顶栏使用内容覆盖层。
局部抽屉随内容滚动，指定滚动区域的对话框固定在视口，窗口抽屉使用顶层宿主。

## 兼容性不变量

装饰不增加宿主的期望尺寸。内置滚动呈现器保持内容、数据模板和滚动范围。
装饰不应替换业务控件的绑定。单纯展示的自定义装饰应设置 `IsHitTestVisible="False"`。

## 专项模型

层级顺序和嵌套表面的归属见[视觉层规范](../../../../architecture/systems/rendering/visual-layers.md)。

## 文档导航与验证策略

[实现原理](implementation.md)说明装饰如何定位和退出。[Token 设计](token.md)说明焦点覆盖优先级。
[变更记录](changelog.md)列出类型迁移。验证时同时检查目标位置、实际命中、滚动传递、换肤与旧对象释放。

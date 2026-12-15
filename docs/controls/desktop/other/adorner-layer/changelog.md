# AdornerLayer Changelog

## 2026-12-15

- `ScopeAwareAdornerLayer.AdornedElementProperty` 的类型从 `AttachedProperty<Control?>` 改为
  `AttachedProperty<Visual?>`，与原有访问器一致。直接保存该字段的代码改用新泛型类型并重新编译。
- 内置滚动呈现器独立承载装饰，保留内容模板。目标或祖先移动、变换和替换时同步更新排列，
  不再把位置写入装饰的 `RenderTransform`。
- 托管焦点框随目标离树退出。默认焦点框在内外描边切换时重绘，移除内部模板的资源启用开关。

## 2026-11-18

- 默认焦点描边在原装饰层作用域成组读取画刷、线宽与偏移。

## 2026-11-10

- Theme
  - 默认焦点 Border 改读 AdornerLayer 有效全局 Token，保留 FocusVisualMargin 消费。

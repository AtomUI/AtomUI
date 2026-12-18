# TextBlock Changelog

## 2026-12-18

- 使用 `HighlightText` 和 `IsCaseSensitive` 匹配字面量。新增 `HighlightRanges` 指定完整字素区间，`HighlightFontWeight` 可以指定字重或保留各段原样。

## 2026-12-15

- 段落行距通过缓存委托写入，文本运行缓存由 TextBlock 的专用兼容入口读取并在首次需要时建立。

## 2026-12-14

- HighlightableTextBlock 的匹配状态及 SelectableTextBlock 的选区状态统一采用 `Is` 前缀。`HasMatch` → `IsMatchFound`、`HasSelection` → `IsTextSelected`。

## 2026-12-13

- 将 HighlightWords 改为 HighlightQuery。用 TextHighlightMode 和 IsHighlightBoldEnabled 取代 TextBlockHighlightStrategy。新增 HighlightComparison、HasMatch 与 MatchCount。高亮保留源 Inlines。
- ListBox 单独使用 IsUnmatchedItemHidden 控制过滤。ListBox 与 Cascader 的样式选项迁移为 FilterHighlightMode 和 IsFilterHighlightBoldEnabled。
- SelectableTextBlock 基于 Avalonia 的可选文本实现，保留 Form 和异步复制入口，新增 Select、HasSelection 和 SelectionLength。
- HyperLinkTextBlock 基于 Avalonia Button，使用框架命令和 Click 路由，正文公开 text 语义部件。重新编译使用上述类型的 AXAML。

## 2026-12-01

- 修复 SelectableTextBlock 在 RTL 段落中拖动选区时的命中位置，保持混排文本复制后的原始字符顺序。

## 2026-11-10

- Theme
  - 将链接与选区资源改读对应有效全局 Token；HyperLinkTextBlock 保持透明默认背景，用户显式 Background 绘制在已有 PART_Text 上；不再声明默认 ColorBgContainer 消费，避免遮挡 DataGrid 行底色。

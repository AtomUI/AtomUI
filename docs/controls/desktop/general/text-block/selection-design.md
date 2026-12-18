# TextBlock 选择与复制设计

[控件契约](overview.md)与[实现原理](implementation.md)定义了只读文本及 Form 的职责。

## 1. 选区模型

SelectableTextBlock 使用与 Avalonia 文本源一致的 UTF-16 坐标。SelectionStart、SelectionEnd 保留方向。
读取范围按两端的较小值和较大值构成左闭右开区间，SelectionLength 为两者之差，
IsTextSelected 和 CanCopy 反映有效非空选区。空选区的 SelectedText 为空字符串。

## 2. 操作、内容变化与命中

Select(start, length) 使用起点和非负长度，起点与终点约束到当前文本，计算处理整数溢出。
还可以调用 `Select(0..5)` 或 `Select(^5..)`。区间基于当前字符串或内联文本长度，越界或倒序时抛出 `ArgumentOutOfRangeException`。
SelectAll 覆盖全部文本，ClearSelection 将终点收回起点。直接修改两端、绑定写入、
替换文本和修改 Inline 内容均重新约束索引。选中内容按原始顺序复制，包括 RTL 段落。
单击设锚点，拖动或 Shift 扩展，双击选词，三击全选。右键在选区内保留范围，
在选区外定位。菜单打开期间保留选择，普通失焦清除选择。

## 3. 布局与复制

选择保留字体变体、行距、换行及各 Run 原始字形样式。选区前景只改变绘制颜色。
选区背景依据 TextLayout 的范围矩形。绘制与命中使用同一文本原点，考虑 Padding 和缩放。
平台快捷键沿用系统配置。应用可等待 `Task<bool> CopyAsync()`。成功写入后返回 `true`。复制时先取快照，再路由 CopyingToClipboard。
事件被处理、选区为空或剪贴板不可用时返回 `false`。写入异常传递给调用方。菜单使用当前 CanCopy。

## 4. 边界与验证

选区由控件持有，内容更新不能保留旧集合。验证反向选择、越界、文本缩短、组合字符、
多行混排、右键菜单、捕获丢失与异步复制期间卸载。配色见 [Token 设计](token.md)。

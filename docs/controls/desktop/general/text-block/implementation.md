# TextBlock 桌面版实现原理

## 1. 实现定位与源码

[公开契约](overview.md)由 `src/AtomUI.Desktop.Controls/TextBlock` 实现。TextBlock.cs、HighlightableTextBlock.cs、
SelectableTextBlock.cs 和 HyperLinkTextBlock.cs 分别拥有表单接入、高亮、选区和操作链接。
TextRangeSource.cs 在原始字形段与样式范围的交集处切段，InlineTextObserver.cs 跟踪嵌套的 Run 与 Span。
Themes 下的 ControlTheme 管理资源、状态和链接正文。列表过滤属于 ListBox 与 Cascader。
Gallery 示例位于 `controlgallery/AtomUIGallery/ShowCases/General/TextBlock`。

## 2. 核心职责与状态流

普通文本沿用 Avalonia TextBlock 的文本源、测量及绘制。Form 在有效 Text 更改后收到值通知。
高亮控件保留原始文本，按命中区间派生布局样式。查询和文本决定位置，画刷决定颜色。
可选文本复用 Avalonia SelectableTextBlock 的内容监听、选区及输入行为。链接复用 Avalonia Button 的
命令生命周期、指针捕获和按键处理。AtomUI 提供桌面主题和操作入口。

## 3. 组合结构

| 节点 | 稳定性 | 职责 |
| --- | --- | --- |
| 四种文本根 | public | 对外 API 与主题选择 |
| HyperLinkTextBlock → PART_Text | template-stable | 显示链接文字，接收主题和语义样式 |
| TextLayout 与文本范围 | internal | 排版与绘制，使用 UTF-16 索引 |

普通、高亮和可选文本直接绘制，不为每个字符或匹配实例增设视觉控件。
[语义部件](semantic-part.md)说明公开定制位置。

## 4. 生命周期与算法

- [高亮](highlight-design.md)在查询或文本变化时重算匹配。集合替换解除原集合监听。主题和画刷观察限于有效宿主。
- [选择](selection-design.md)沿用框架内容失效路径。选区属性由索引派生，剪贴板使用当前 TopLevel。
- [链接](hyperlink-design.md)只由框架按钮持有命令订阅。替换模板后，旧部件退出模板树。
- 主题只决定外观，不向 Text、查询、选区或命令写回状态。运行时不扫描模型成员。

## 5. 资源、性能与验证

普通文本和无匹配的高亮文本使用框架布局。带样式范围的布局沿用 Avalonia 12.2.1 的段落行距与宿主字形缓存。
TextRangeSource 以两个静态类型签名的 UnsafeAccessor 访问 TextParagraphProperties.set_LineSpacing 和 TextBlock._textRunCache。
框架升级时必须核对成员签名，复测分数缩放、同一文本反复改色、选择后重排和 NativeAOT。
缓存与宿主同寿命，避免静态保存控件、文本或外部命令。
验证按基础呈现、布局、交互、资源回收和真实消费页面分层。覆盖三种设计语言的明暗和密度、
局部 Token、RTL、分数缩放与桌面 NativeAOT。主题规则见 [Token 设计](token.md)。

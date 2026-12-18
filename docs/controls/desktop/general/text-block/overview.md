# TextBlock 桌面版设计

## 1. 控件定位

普通展示使用 `TextBlock`。搜索结果使用 `HighlightableTextBlock`。需要复制的只读内容使用
`SelectableTextBlock`。触发应用命令的行内操作使用 `HyperLinkTextBlock`。四者位于
`AtomUI.Desktop.Controls`，AXAML 命名空间为 `https://atomui.net`。

## 2. 设计语言

字号、字体族、文字颜色和行距遵循宿主排版。选择与链接使用各设计语言的有效颜色，普通文本允许字形伸出布局框。
各控件的定制范围见 [Token 设计](token.md)和[语义部件](semantic-part.md)。

## 3. 公共契约

| 类型 | 输入 | 默认与输出 |
| --- | --- | --- |
| TextBlock | Text 或 Inlines | FontStyle 为 Normal，ClipToBounds 为 false。Form 读写 Text |
| HighlightableTextBlock | HighlightText、HighlightRanges、IsCaseSensitive、HighlightMode、HighlightFontWeight、HighlightForeground、HighlightBackground | 默认 Match、OrdinalIgnoreCase、加粗。IsMatchFound 与 MatchCount 报告实际命中 |
| SelectableTextBlock | SelectionStart、SelectionEnd、Select、SelectAll、ClearSelection | 初始空选区。通过 SelectedText、IsTextSelected、SelectionLength 和 CanCopy 读取结果 |
| HyperLinkTextBlock | Content、ContentTemplate、Command、CommandParameter、ClickMode | 默认释放激活，支持 Tab。Click 已处理时跳过命令 |

## 4. 行为与状态

文本与高亮样式独立。查询变化只影响命中显示，过滤结果的可见性由列表决定。
选择索引随内容变化约束到有效区间。复制前触发可拦截的 CopyingToClipboard。
链接能否操作由父级、自身及当前命令共同决定。控件本身不打开外部地址。

## 5. 组合与集成

普通、高亮及可选文本向 Form 暴露字符串值。写入和清空采用当前值，保留绑定。Form 只读写 Text，
富文本的组织由应用负责。ListBox、Cascader 传递查询与高亮选项。Upload 与 DataGrid 以链接作为操作入口。
GalleryKit 的复制菜单读取 CanCopy。使用示例见 Gallery 的 General / TextBlock。

## 6. 示例

```xml
<atom:HighlightableTextBlock Text="AtomUI Desktop Controls"
                            HighlightText="atomui"
                            HighlightMode="Match"
                            HighlightFontWeight="SemiBold" />
```

使用已知位置时，可以在视图模型中公开只读区间列表，绑定到 `HighlightRanges`。例如，
`new Range[] { 0..6, ^8.. }` 在上例中分别标出 AtomUI 和 Controls。空集合清除所有命中，
赋 `null` 恢复按 `HighlightText` 匹配。要区分大小写，设置 `IsCaseSensitive="True"`。
区间以合并文本的 UTF-16 索引表示，校验、合并和计数规则见[高亮设计](highlight-design.md)。

## 7. 定制与维护

按类型选择根样式，链接正文使用生成的 HyperLinkTextBlockTextStyle。原策略枚举的替代方式见[变更记录](changelog.md)。
布局与生命周期见[实现原理](implementation.md)。专项契约包括[高亮](highlight-design.md)、
[选择与复制](selection-design.md)和[链接](hyperlink-design.md)。

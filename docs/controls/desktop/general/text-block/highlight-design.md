# TextBlock 高亮设计

[控件契约](overview.md)与[实现原理](implementation.md)规定了高亮显示和过滤可见性的职责边界。

## 1. 匹配模型

HighlightableTextBlock 保留原始 Text 与 Inlines。HighlightRanges 为 null 时以 HighlightText 为单个字面量查询。
IsCaseSensitive 默认 false，此时按 OrdinalIgnoreCase 匹配，开启后改用 Ordinal。比较长度固定，文化相关的可变长度等价比较不在契约内。
空文本、空查询和未命中都产生零个区间。非空空白串按字面量匹配。

指定 HighlightRanges 后，按合并后的原文解释每个 System.Range。索引以 UTF-16 代码单元计数，
包含起点，不含终点，支持从末尾倒数。空集合表示无匹配。丢弃越界、空、反向或切开字素的区间，
再按起点排序并合并重叠区间。相邻区间分别计数。绑定需替换整个列表，重新赋 null 恢复字面量查询。

| HighlightMode | 呈现 |
| --- | --- |
| None | 显示原文，MatchCount 仍报告命中数 |
| Match | 按先后顺序标出所有非重叠的命中 |
| WholeText | 至少一次命中时标出全文 |

IsMatchFound 等价于 MatchCount 大于零。全文模式下 MatchCount 记录实际次数。HighlightFontWeight
默认 Bold，可用 SemiBold 等字重覆盖各段原值，设为 null 则保留每段原字重。HighlightForeground 与 HighlightBackground 的优先级见 [Token 设计](token.md)。

## 2. 数据流与布局

文本或查询改变后，按 UTF-16 源位置搜索。匹配必须完整覆盖所涉及的字素，跳过切开代理对、
组合字符或 Emoji 序列的候选。命中后从区间末端继续。区间按起点有序，终点不含在内。
富文本按文本源位置与原始样式段求交，保留字体、字号、倾斜、装饰及非文本内容。
仅颜色变化时复用已有范围。没有样式覆盖时走基础布局。文本变化使旧范围失效。

## 3. 宿主与主题

ListBox 的 IsUnmatchedItemHidden 默认开启，过滤函数决定哪些项匹配。HighlightMode、
HighlightFontWeight、HighlightForeground、HighlightBackground 只控制显示。Cascader 与 CascaderView 将相同显示选项传给路径文本。
查询无权修改源集合。样式不依赖查找生成的 Run。旧 InlineCollection、可变画刷以及主题观察均有解绑路径。

## 4. 验证

覆盖无命中、相邻命中、跨 Run、连续输入、用户显式前景、画刷替换、同一实例切换主题及重挂。
同时检查文字和底色像素。断言清空查询后原始 Inline 引用和格式保持不变。

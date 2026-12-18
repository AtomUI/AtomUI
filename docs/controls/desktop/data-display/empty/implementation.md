# Empty 桌面版实现原理

## 1. 实现定位

[Empty](overview.md) 的图片输入和 SVG 更新由共享层处理。桌面层决定默认值、调色板和内容布局。
[语义部件](semantic-part.md)与 [Token 设计](token.md)分别记录样式入口和资源映射。

## 2. 源码文件结构

| 文件 | 职责 |
| --- | --- |
| [AbstractEmpty.cs](../../../../../src/AtomUI.Controls/Empty/AbstractEmpty.cs) | 属性注册、来源校验、图片呈现状态和 SVG 模板接入 |
| [PresetEmptyImage.cs](../../../../../src/AtomUI.Controls/Empty/PresetEmptyImage.cs)、[BuiltInImageBuilder.cs](../../../../../src/AtomUI.Controls/Empty/BuiltInImageBuilder.cs) | 预设枚举、合色和 SVG 字符串缓存 |
| [Empty.cs](../../../../../src/AtomUI.Desktop.Controls/Empty/Empty.cs) | 桌面默认值、主题变量和按需调色板订阅 |
| [EmptyTheme.axaml](../../../../../src/AtomUI.Desktop.Controls/Empty/Themes/EmptyTheme.axaml) | 模板、尺寸、可见性和资源绑定 |
| [Empty.SemanticParts.cs](../../../../../src/AtomUI.Desktop.Controls/Empty/Empty.SemanticParts.cs)、[EmptyToken.cs](../../../../../src/AtomUI.Desktop.Controls/Empty/EmptyToken.cs) | 语义部件和尺寸、间距契约 |

## 3. 核心类职责

`AbstractEmpty` 继承 `TemplatedControl`，实现 `ISizeTypeAware`。它接受四种图片输入并维护一个只读的内部
`ImageKind`。桌面 `Empty` 只覆写预设插画的元数据，沿用共享尺寸默认值 `Middle`，并用 `OwnerTokenSet` 集中读取配色。
`BuiltInImageBuilder` 只接收预设和颜色值，不持有控件。

## 4. 状态与数据流

| 输入 | ImageKind | 可见节点 |
| --- | --- | --- |
| 已解析的预设、文件路径或内联 SVG | `Svg` | `PART_SvgImage` |
| 自定义内容 | `Content` | `ImageContent` |
| 无图片，或首次预设暂时没有可用配色 | `None` | 两个图片节点都隐藏 |

`Title` 与 `TitleTemplate` 是共享基类的可样式化属性，任一变化都会使测量失效。自定义模板可以绑定这两个属性，桌面默认模板没有标题区域。

模板绑定内部说明结果、`Footer` 和各自的可见性条件。Empty 不复制描述值，不管理列表的集合、筛选或选择状态。

## 5. 组合结构模型

```text
Empty
└─ DashedBorder
   └─ StackPanel
      ├─ Svg PART_SvgImage                   image
      ├─ ContentPresenter ImageContent       image
      ├─ ContentPresenter Description        description
      └─ ContentPresenter Footer             footer
```

每个尺寸分支在 Empty 上设置一次 `ImageHeight` 和 `DescriptionMargin`。两个图片节点通过 `TemplateBinding`
共享高度，描述节点读取外距。无图时描述外距归零。约束宽度下，字符串按描述节点的对齐和换行设置排版。

## 6. 生命周期与模板接入

- `OnTemplateChanged` 放开旧 SVG，桌面层释放旧调色板。模板为空时不再写旧节点。
- `OnApplyTemplate` 获取新 `PART_SvgImage` 并应用当前输入。缺少此部件的模板仍可通过内容呈现器显示 `Image`。
- `OnAttachedToVisualTree` 重新同步离树期间的输入和作用域。同一模板实例可能直接重用，不能仅依赖套用模板的回调。
- 预设首次解析按需订阅颜色。改用自定义内容、路径或内联 SVG，清空预设、关闭预设配色、更换模板或离开逻辑树时释放订阅。

## 7. 交互与事件处理

自定义内容与页脚保留自身的输入、焦点和命令行为。Empty 不转发点击。ComboBox 的弹层开闭和列表的空态切换由各宿主负责。

## 8. 内部算法与关键流程

### 8.1 图片计算与结果提交

1. 先判断 IsImageVisible，再按 Image、SvgMarkup、SvgPath、PresetImage 取首个有效值。退出自定义内容模式时先清除呈现模板，防止对空数据构造视觉节点。
2. 预设使用当前作用域的一组颜色。显式内部画刷优先。配色不完整时保留原 SVG，整组恢复后重新生成。
3. 路径模式先清除旧 `Source`，内联或预设模式先清除旧 `Path`。两个属性共享同一渲染器，独立绑定不能保证清除顺序。
   只写变化的值，避免重挂时先清空再解析。无图或自定义内容模式清空两者。
4. `ImageKind` 控制两个静态图片节点。用模板绑定读取类型，避免旧部件上的条件样式继续订阅仍存活的 Empty 实例。

### 8.2 其他模板状态

主题用 `CommonLangResource NoData` 提供未设置的描述。内部 PresentedDescription 只在允许显示时提供内容。空白默认折叠，预留时用一个不换行空格按 FontHeight 测量。EmptyDescriptionStyle 可覆盖 LineHeight，原始值与绑定保持不变。页脚内容和模板分别绑定 `Footer` 与 `FooterTemplate`。

## 9. 资源、性能与 AOT 边界

预设 SVG 以预设和五个颜色值为键，缓存上限为 32 项，达到容量后下次未命中清空重建。缓存不引用呈现器。
内容、可见性和尺寸由模板更新，颜色变化无需统一使所有内容重新测量。Token 身份、语义样式和 AXAML 绑定由编译期生成，
无需运行时反射或遍历视觉树。

## 10. 维护不变量

空输入、暂缺资源和明确的自定义内容有不同的结果。保留预设默认值与显式赋值的区别。单次主题发布使用同一组颜色，
单次图片切换至多显示一个图片节点。更换模板后旧节点与用户内容应可回收。

## 11. 测试与验证

覆盖图片来源共存、逐层回退、离树更新、资源暂缺与恢复、重挂幂等、模板更换和旧对象回收。
在每种设计语言的明暗、密度和样式组合下检查两种预设、三档尺寸、用户样式和局部资源覆盖。
通过真实 Gallery 页面与列表、树、级联、下拉框和表格检查默认空态、自定义空态、页脚输入及切页回收。迁移记录见 [Changelog](changelog.md)。

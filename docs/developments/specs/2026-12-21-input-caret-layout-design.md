# 自适应输入框的空文本测量与光标可见性

**2026-12-21 · 设计与验证** · 基线 `release/6.0`（`6fc94b872`）· [Issue #574](https://github.com/AtomUI/AtomUI/issues/574)

## 1. 设计决定

**当宿主允许输入框按内容决定宽度时，删掉最后一个字符后，编辑区仍应有足够空间显示插入光标。**
文本、装饰和附件相同时，获得焦点、失去焦点和光标闪烁都不应改变期望宽度。

`LineEdit`、`SearchEdit` 和可编辑 `ComboBox` 的内部 `ComboBoxTextBox` 共用 4 DIP 的文本呈现器最小宽度。
常量只定义一次，由三个模板引用。控件仍按内容确定宽度，空文本和排版后不足 4 DIP 的短文本会获得额外空间。
沿用 Avalonia 的 `TextPresenter`，不新增公开 Token。
这个约束补偿的是 Avalonia 原生测量的缺口。根因在上游，第 6 节记录跟进方式和移除条件。

## 2. 证据与问题边界

在 `CardTabControl` 中，把标签的 `Header` 从字符串切换为带清除按钮和右侧保存按钮的 `LineEdit`。
逐字删空 `Feie 1`，点击空白输入区，输入 `123456`，再按六次退格。
[对比录像及操作说明](https://github.com/AtomUI/AtomUI/issues/574#issuecomment-7904097147)记录了同一位置的点击和相同的按键序列。

| 观察点 | 6.3.5 | 已含焦点修复的本地构建，加宽度约束 |
| --- | --- | --- |
| 首次删空 | 焦点仍在 `LineEdit`，文本视口为 0 DIP，光标不可见 | 文本视口为 4 DIP，光标闪烁 |
| 点击空白处 | 焦点移到 `AddOnDecoratedBox` | 焦点留在 `LineEdit` |
| 输入数字后再退格 | 仍为 `123456` | 再次删空，光标可见 |

两列之间有两项独立变化。装饰容器接管键盘焦点的问题已由
[7b572cb434](https://github.com/AtomUI/AtomUI/commit/7b572cb43468a8b965de4feacc4f5281f307d170)
通过 `Focusable="False"` 修复，包含在 `6.4.0-preview.1`。本次只处理文本视口收缩。
标签的高度由标题内容与内边距共同决定，保持标签等高属于宿主布局需求。

### 为什么删空后看不见光标

依据仓库[依赖版本](../../../build/Versions.props)指定的 Avalonia `12.2.2`（`544998eebf83`），
`src/Avalonia.Controls/Presenters/TextPresenter.cs` 中的四个细节决定了缺陷和修复位置。

1. `MeasureOverride` 返回 `TextLayout.WidthIncludingTrailingWhitespace` 和行高。空文本的自然宽度为零。
2. `CursorRectangle` 记录插入位置和高度，其宽度按定义为零。直接读取它的宽度无法得到光标所需空间。
3. `GetCaretPoints` 把光标画成 1 DIP 的笔画，位置取整到 `[floor(X), floor(X)+1)`。
   插入点在行尾且 X 大于零时，笔画再左移 1 DIP。
4. `ArrangeOverride` 在最终宽度与测量约束不一致时，按 `ceil(最终宽度)` 重建排版并重算插入点。

按内容定宽、没有占位文字和水平留白时，滚动视口可能随呈现器一起缩到零宽，裁掉整条光标。
占位文字可以撑开视口，但呈现器独立参与布局。即使视口有宽度，也要区分呈现器本身的宽度与实际排版宽度。
例如在 125% 缩放、右对齐、占位文字为 `Feie 1` 时，实测视口宽 39.2 DIP，排版宽 40 DIP。
空文本的光标落在 39 至 40 DIP，只有 0.2 DIP 可见。加上 4 DIP 下限前后结果相同。这属于第 3 节的分数宽度裁剪问题。

单测读到正确的 `CaretIndex` 或键盘焦点，只能证明编辑状态正确。还要核对最终视口和光标实际渲染的像素。

### 同源模板

呈现器不为自己绘制的光标保留测量空间，是所有直接承载它的模板共有的条件。
按 [Bug 修复纪律](../../engineering/contributing/agent-guidelines.md)排查了同类实现。

| 模板 | 呈现器的水平留白 | 结论 |
| --- | --- | --- |
| [LineEdit](../../../src/AtomUI.Desktop.Controls/Input/Themes/LineEditTheme.axaml)、[SearchEdit](../../../src/AtomUI.Desktop.Controls/Input/Themes/SearchEditTheme.axaml) | 无 | #574 已复现 |
| [ComboBoxTextBox](../../../src/AtomUI.Desktop.Controls/ComboBox/Themes/ComboBoxTextBoxTheme.axaml) | 无 | 已复现。可编辑、无占位文字和选中项、按内容定宽时，退格删掉 `q` 后焦点仍在编辑器，视口为 0 DIP。加约束后视口为 4 DIP，光标可见 |
| [TextBox](../../../src/AtomUI.Desktop.Controls/Input/Themes/TextBoxTheme.axaml)、[TextArea](../../../src/AtomUI.Desktop.Controls/Input/Themes/TextAreaTheme.axaml) | 默认模板左右各 2 DIP 的 `Margin` | 实测删空后视口仍有宽度，光标可见 |
| [EmbeddedTextBox](../../../src/AtomUI.Desktop.Controls/Input/Themes/EmbeddedTextBoxTheme.axaml) 及其派生主题 | 经 `BasedOn` 继承 `TextBox` 的留白样式 | 不受影响。[NumericUpDown](../../../src/AtomUI.Desktop.Controls/NumericUpDown/Themes/NumericUpDownTheme.axaml) 的编辑器替换了模板，留白样式仍按部件名命中 |

## 3. 方案选择与成本

| 方案 | 对布局的影响 | 判断 |
| --- | --- | --- |
| 模板上的 `MinWidth`，取值共享 | 呈现器至少请求 4 DIP。实际增量取决于文本、对齐方式、像素取整和宿主约束 | 采用 |
| 沿用 `TextBox` 的左右 `Margin` | 有文字时仍占用水平空间，改变文本起点和可滚动宽度 | 不采用，保留现有控件各自的视觉间距 |
| 内部呈现器，仅在自然宽度为零时补足 | 与 `MinWidth` 只在自然宽度处于 0 到 4 DIP 之间时不同 | 不采用，理由见下 |
| 控件级最小编辑宽度或公开 Token | 改变所有按内容定宽的输入框的可观察尺寸 | 本次不采用，见第 6 节 |

### 不引入内部呈现器的理由

仅在自然宽度为零时补足空间，会让输入框在键入很窄的字符后反而变窄。`MinWidth` 保持相同的下限。
在 100% 缩放下用 10 DIP 字号右对齐显示 `i`，实测自然宽度为 2.68 DIP。呈现器从 3 DIP 增至 4 DIP，
文字起点从 0.32 DIP 移至 1.32 DIP，右边缘仍然对齐。居中时相应移动 0.5 DIP，左对齐时起点不动。
新类型需要沿用 `typeof(TextPresenter)` 的样式键才能保持[输入部件的公开契约](../../controls/desktop/data-entry/line-edit/semantic-part.md)，
这部分兼容性成本换不来可观察的收益。

规则无法用一个常量表达时，再评估内部类型。届时它应作为全部输入模板共用的呈现器，
规则取 `max(自然宽度, 所需宽度)`。

### 取值依据

以下由 `12.2.2` 源码推导，并用 Headless + Skia 对照验证。设空文本时呈现器与视口等宽，最终宽度为 W。
在本次按内容定宽的场景中，最终宽度与测量约束不一致，排版按 `ceil(W)` 重建。

| `TextAlignment` | 笔画位置 | 可见条件 |
| --- | --- | --- |
| 左 | `[0, 1]` | W 不小于 1 |
| 居中 | 插入点 X 为 `ceil(W) / 2` | `ceil(W)` 不小于 2。W 为 1 时笔画落在 `[-1, 0]` |
| 右 | `[ceil(W) - 1, ceil(W)]` | W 为整数 DIP。否则笔画右侧被视口裁掉 |

布局取整会把期望宽度向上对齐到设备像素。125% 缩放下 3 DIP 变为 3.2 DIP，右对齐的笔画落在 `[3, 4]`，只剩 0.2 DIP 可见。
4 DIP 是满足居中光标要求，且在 100%、125%、150%、175% 和 200% 缩放下都对应整数个物理像素的最小正整数 DIP 值。

4 DIP 仅约束最小宽度。其他缩放比例下，或占位文字、实际文本、宿主将视口撑到非整数 DIP 时，
右对齐的行尾光标仍可能被部分裁剪。这个问题涉及 Avalonia 重建排版时的向上取整，增大最小宽度无法覆盖所有实际宽度。

### 模板与主题边界

- [InputLayoutValues](../../../src/AtomUI.Desktop.Controls/Input/InputLayoutValues.cs) 定义 `MinimumCaretWidth` 并说明取值依据。
  模板通过 `x:Static` 引用，做法与 [ButtonStyleValues](../../../src/AtomUI.Desktop.Controls/Buttons/ButtonStyleValues.cs) 一致。
- `LineEdit` 和 `SearchEdit` 的模板在 `PART_TextPresenter` 上设置 `MinWidth`，保留 `semantic-input`、`VisualLayerManager` 和原有模板绑定。
- `ComboBoxTextBox` 在内部 `PART_TextPresenter` 上引用同一常量，保留编辑框的双向文本绑定和下拉交互。
- `TextBox`、`TextArea`、`EmbeddedTextBox` 及其派生主题保持不变，
  [TextViewportMetrics](../../../src/AtomUI.Desktop.Controls/Input/TextViewportMetrics.cs) 的计算方式也不变。
- 宿主显式给出零宽、隐藏编辑器或裁剪整个控件时，继续尊重宿主约束。

## 4. 设计语言与 Token

Ant Design、PrimeNG、Shadcn 共用光标可见性要求。即使用户把视觉内边距调到零，输入也应可用。
颜色、字号和内容间距继续由现有主题和 Token 控制。光标绘制所需空间由布局实现负责。
设计语言可以改变文本与边框的距离，功能下限不随主题密度改变。

按[控件 Token 设计规范](../../engineering/development/control-token-guidelines.md)，仅当设计确实需要在内容内边距不变时
单独调整光标与边缘的留白，才考虑 `CaretHorizontalSpacing`。届时先验证已有 Token 是否可表达，再决定是否引入控件专属 Token。
只有多个控件共享语义和取值规则时，才评估抽象 Token 基类。当前无需为此修改三套语言的取值包。

## 5. 验收与退出条件

以下列出验收条件。已有录像只覆盖 `LineEdit` 在标签内的场景。
在同一源码基线上比较未加宽度约束的原模板和加约束的模板，保持窗口、字体、输入顺序和焦点逻辑一致，每次只改变一个因素。

| 维度 | 通过条件 |
| --- | --- |
| #574 与独立宿主 | 标签内和独立自适应容器中均可删空、点击、输入和再次退格。记录实际焦点对象、视口与文本，验证光标亮起帧 |
| 取值推导 | 125% 缩放、`TextAlignment` 为右时，3 DIP 的光标被裁剪，4 DIP 的完整。100% 缩放、居中时，1 DIP 不可见，2 DIP 可见。结果与推导不符时，先修正第 3 节的依据再定值 |
| 布局边界 | 左、中、右对齐及 LTR、RTL，100%、125%、150%、175%、200% 缩放下，无占位文字且由最小宽度定宽时，空文本的光标笔画完整。固定附件可见性后，聚焦、失焦与闪烁期间宽度稳定 |
| 正宽度文本 | 窄文本保持对齐语义，按新增排版空间核对文字起点。左对齐不移，居中移动一半，右对齐移动全部。另测空格和普通文本，未触发下限时尺寸、文字起点、行高和滚动范围保持不变 |
| 同源模板 | 可编辑 `ComboBox` 在无占位文字、无选中项、按内容定宽时删空，光标可见，下拉与输入法行为不变 |
| 输入路径 | 中文预编辑、提交与取消、密码显示切换、选区及撤销正常。零宽字符和真正空串分别验证 |
| 主题与兼容性 | 三种设计语言下检查明暗主题、零内边距、左右附件、搜索按钮及专用 Semantic PART Style。确认模板重套用和溢出提示正常 |
| 相邻控件 | 抽查 `TextBox`、`TextArea`、`NumericUpDown` 和其他使用 `EmbeddedTextBox` 的输入宿主，空文本光标可见，现有文本位置与尺寸不变 |

占位文字或非空文本撑出分数宽度时，单独对比右对齐光标的裁剪情况，确保未引入额外裁剪。
推导与实测不符且无法用一个常量满足布局边界时，回到第 3 节重新评估内部呈现器。

### 本地验证结果

临时工程使用 AtomUI 窗口、Avalonia Headless 和 Skia，通过 `RenderTargetBitmap` 比较光标显示与隐藏时的渲染帧。
对照组与修复组共用焦点逻辑。三个控件在原模板上删空后均保有焦点，视口为 0 DIP，未检出光标笔画。
使用共享常量后，三者在无占位文字的自适应宿主中均获得 4 DIP 视口。

- **540 组布局验证通过。** 三个控件分别覆盖三套设计语言、明暗两种主题、五档缩放、三种文本对齐和两种书写方向。
  每组均通过退格删空，核对焦点、视口与光标笔画。组合框的对齐条件施加在其内部编辑器上。
- **交互验证通过。** 包括标签就地重命名、组合框下拉与选中、通过 Avalonia 输入法客户端模拟预编辑与取消、中文输入、
  密码显隐、撤销、模板重套用和三个输入部件专用样式。另抽查了 `TextBox`、`TextArea`、`NumericUpDown` 和 `DatePicker`。
- **已知边界复核。** 第 2 节的右对齐占位文字样本在同一主题下前后可见笔画均约为 0.2 DIP。第 3 节的窄字符按对齐方式移动，
  普通文本 `ABC` 的期望宽度、行高、起点和水平滚动范围保持不变。

实现说明见 [LineEdit](../../controls/desktop/data-entry/line-edit/implementation.md)、
[SearchEdit](../../controls/desktop/data-entry/search-edit/implementation.md) 和 [ComboBox](../../controls/desktop/navigation/combo-box/implementation.md)。
临时用例和专用产物按[单元测试与验收规范](../../engineering/development/test-value-and-lifecycle.md)清理，最终定向验证覆盖 Input 与 ComboBox。

## 6. 上游跟进与待决事项

### 上游

向 Avalonia 反馈时，最小复现应分别展示两个问题。

1. `TextPresenter` 绘制 1 DIP 的光标，测量时没有为它保留空间。空文本在按内容定宽的宿主中宽度为零。
2. `ArrangeOverride` 按向上取整的宽度重建排版。分数缩放下，右对齐的行尾光标可能落到呈现器边界之外。

Avalonia 的 Fluent 主题在 `TextBox` 控件上设置了最小宽度，零宽场景不会在其默认主题中出现。issue 中需要说明这一点。
包含修复的版本进入[依赖版本](../../../build/Versions.props)后，去掉约束复测第 5 节的布局边界。通过后删除常量和各模板的引用。

### 待决定：是否提供控件级的最小编辑宽度

本次只处理零宽导致的光标消失。#574 的标签删空后，清除按钮隐藏，右侧保存按钮保留，文本视口收缩到 4 DIP。
这个尺寸描述的是文本视口，装饰框的内边距和命中区域另由模板决定。
让编辑区保有可用的最小宽度，会改变所有按内容定宽的输入框的可观察尺寸，按[控件研发约束](../../engineering/contributing/agent-guidelines.md)需要明确授权。
建议本次不做。需要更宽编辑区的宿主可以在输入框上设置 `MinWidth`。

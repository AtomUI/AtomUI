# AdaptiveLayout 桌面版架构设计

## 1. 控件定位

`AdaptiveLayout` 在同一行内分配宽度。侧栏按容器可用宽度依次增长，主区接收余量。适合编辑器、带帮助栏的表单，以及同一窗口内需要各自适应宽度的嵌套区域。

| 项 | 值 |
| --- | --- |
| 包与命名空间 | `AtomUI.Controls` |
| AXAML 命名空间 | `https://atomui.net` |
| 父子类型 | `AdaptiveLayout : Panel` 和 `AdaptivePane : ContentControl` |
| Gallery | [Layout / AdaptiveLayout](../../../../../controlgallery/AtomUIGallery/ShowCases/Layout/AdaptiveLayout/Views/AdaptiveLayoutShowCase.axaml) |

## 2. 设计语言

各设计语言共用布局和内容呈现契约。父面板没有装饰，区域可使用当前主题的背景、边框和内容样式。颜色、间距和字体由使用场景决定。控件不监听窗口尺寸或原生拖动消息。

## 3. API 与契约模型

直接把区域放入 `Children`。空面板合法，非空面板必须且只能有一个未设置增长区间的主区。辅助区数量没有固定上限。主区可以在任意位置。声明顺序决定排列顺序，区间起点决定增长顺序。

| 组合 | 主区 | 辅助区 |
| --- | --- | --- |
| 单栏 | 阅读区 | 无，主区占满整行 |
| 两栏 | 设置表单 | 帮助 |
| 三栏 | 文档 | 导航、详情 |
| 四栏 | 编辑器 | 项目、目录、检查器 |

例如按顺序放置区间为 `500,600`、`300,400` 的两个辅助区、主区和区间为 `200,300` 的第三个辅助区。容器宽 550 DIP 时四栏分得 `50 / 100 / 300 / 100`，宽 325 DIP 时分得 `0 / 25 / 200 / 100`。

| AdaptivePane 属性 | 默认值 | 含义 |
| --- | --- | --- |
| `GrowthRange` | `null` | 主区取余量。辅助区用 `PaneGrowthRange` 指定开始和停止增长时的容器宽度 |
| `RevealWidth` | 0 | 完整内容需要的最小宽度，含内边距和边框 |
| `CompactRevealWidth` | `null` | 紧凑内容的最低可用宽度。不设置时仅开放完整内容 |
| `CompactContent`、`CompactContentTemplate` | `null` | 可选的紧凑视图及其数据模板。未提供独立内容时沿用原控件 |
| `ContentState` | `Collapsed` | 只读，上一次排列确定的 `AdaptivePaneState`。用 `IsContentVisible` 判断呈现器是否开放 |
| `RestoreDelta` | 0 | 自动收起后恢复所需的额外宽度 |
| `FocusFallback` | `null` | 本区关闭时优先接收键盘焦点的可用控件 |
| `IsContentVisible` | `false` | 只读，上一次排列是否开放内容。祖先遮挡或滚动出视口不改变此值 |

`PaneGrowthRange` 是按端点比较的只读值类型，接受满足 `0 ≤ Start < End` 的有限 DIP 数值。AXAML 用逗号分隔两个数，小数点使用英文句点。各阈值必须有限且非负。`CompactRevealWidth` 不得高于 `RevealWidth`，辅助区的 `RevealWidth + RestoreDelta` 不得超过区间长度。即使区域当前隐藏，区间也只能相接，不能重叠。无效结构会在布局前抛出 `InvalidOperationException`。动态更新多个区间时，应在一次 UI 调度内完成整组更改。

## 4. 行为与状态模型

```xml
<Grid xmlns="https://github.com/avaloniaui"
      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
      xmlns:atom="https://atomui.net" RowDefinitions="Auto,*">
    <atom:CheckBox x:Name="ShowHelp" IsChecked="True" Content="显示帮助栏" />
    <atom:AdaptiveLayout Grid.Row="1">
        <atom:AdaptivePane>
            <atom:TextBlock Text="偏好设置" />
        </atom:AdaptivePane>
        <atom:AdaptivePane GrowthRange="360,560" RevealWidth="160" RestoreDelta="12"
                           FocusFallback="{Binding #ShowHelp}"
                           IsVisible="{Binding #ShowHelp.IsChecked, TargetNullValue=False}">
            <atom:CheckBox Content="显示提示" />
        </atom:AdaptivePane>
    </atom:AdaptiveLayout>
</Grid>
```

按下表顺序改变容器宽度。即使内容收起，分给它的空间仍按区间增长，主区左边界保持稳定。

| 容器宽度 | 主区 | 帮助栏 | 帮助内容 |
| ---: | ---: | ---: | --- |
| 520 | 360 | 160 | 首次显示 |
| 519 | 360 | 159 | 收起，必要时转移焦点 |
| 520 | 360 | 160 | 保持收起 |
| 532 | 360 | 172 | 恢复，焦点留在当前控件 |
| 720 | 520 | 200 | 达到上限 |

显式隐藏辅助区会把它的宽度交还主区，其余区间保持原坐标。隐藏主区时仍为它保留余量。重新显示、换内容、改变阈值或重新挂载后按首次状态判定。应用主动移除或隐藏已聚焦区域前，应先转移焦点。关键操作应在区域之外保留可用入口。

[AdaptivePane 控件设计](../adaptive-pane/overview.md)定义紧凑入口、恢复条件、可用性和工作台组合。以 304 DIP 的双栏容器为例，文档占 240 DIP、详情占 64 DIP，启用紧凑入口只改变详情内容。

## 5. 视觉与主题模型

面板无模板。区域默认水平和垂直拉伸内容，外壳不接收焦点。默认模板裁剪超宽内容，关闭时隐藏并禁用呈现器的容器，保留原有内容和绑定。自定义模板应保留 `PART_ContentPresenter`。使用独立紧凑内容时还要提供 `PART_CompactContentPresenter`，两个呈现器各自裁剪并禁用未开放的内容。没有专属 Token 或公开 Semantic Part。

## 6. 控件家族或集成关系

需要按比例同时伸缩、换行时使用 [FlexPanel](../flex-panel/overview.md)，需要用户拖动分隔条时使用 [Splitter](../splitter/overview.md)。可在分隔条划出的局部区域内使用本面板。横向可滚动的父级可能提供无界宽度，要跟随视口变化时应给面板有限宽度。

## 7. 兼容性不变量

区域外壳保持自动宽度、零最小宽度、无限最大宽度、水平拉伸和零水平外边距。把固定宽度、内容留白与分隔线放在槽内。区域内部的文字换行、滚动条和动态内边距仍由内容负责。布局保证的是槽位连续性。

## 8. 分配模型

设容器宽度为 A，区间为 [s, e)，辅助区宽度为 `clamp(A − s, 0, e − s)`。所有非重叠区间对新增宽度最多分配一次。主区吸收空档和最后的增量。像素取整时先对端点统一取整，完整操作入口所需的宽度向上取整。零宽或零高时关闭内容。

## 9. 文档导航与验证策略

- [实现原理](implementation.md)说明测量、提交、焦点和缓存边界。[变更记录](changelog.md)追踪契约变更。
- 验证时同时覆盖轴向无界、连续增减、跨阈值跳转、隐藏与恢复、键盘和指针输入。对照 Gallery 两个实例检查局部约束和主题切换。

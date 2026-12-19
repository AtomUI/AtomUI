# AdaptivePane 桌面版控件设计

[布局控件](../overview.md) · [AdaptiveLayout](../adaptive-layout/overview.md) · [实现原理](implementation.md) · [变更记录](changelog.md)

## 1. 控件定位

`AdaptivePane` 是 [AdaptiveLayout](../adaptive-layout/overview.md) 的直接子项。父布局决定每个区域的起点与宽度，区域根据分到的空间呈现完整内容、紧凑内容或关闭输入。用户连续调整宽度时，切换内容不会整块移走相邻文档或标签。

| 项目 | 契约 |
| --- | --- |
| 程序集、命名空间 | `AtomUI.Controls` |
| 基类 | `ContentControl` |
| 使用位置 | 一行内恰好一个主区，按需添加任意数量的辅助区。主区可以排在任意位置 |
| 典型用途 | 文档与检查器、导航栏与工作区、设置与帮助 |
| 设计语言 | 共用功能、状态、模板和输入约束。具体按钮、图标、文案与留白由内容提供 |

需要用户拖动分隔线时使用 [Splitter](../splitter/overview.md)。在分隔后的区域内部仍可嵌套独立的自适应布局。

## 2. 尺寸与配置

所有长度单位均为 DIP。`GrowthRange` 的两个端点取自父布局的可用宽度，显示阈值取自区域自身实际分到的宽度。两组数值使用不同的参照系。

| 输入 | 默认值 | 作用 |
| --- | --- | --- |
| `GrowthRange` | `null` | 主区接收余量。设置 `PaneGrowthRange` 后，辅助区在指定区间从零增长至区间长度 |
| `RevealWidth` | `0` | 展示完整内容所需的宽度，含边框与内边距 |
| `CompactRevealWidth` | `null` | 设置后允许更窄的内容，取值为最小可用宽度。清空后恢复默认的整块内容显隐 |
| `CompactContent` | `null` | 可选的第二份内容。未提供时，紧凑状态沿用原控件及其输入状态 |
| `CompactContentTemplate` | `null` | 渲染紧凑数据的模板，与 `ContentTemplate` 分离。单独设置模板不会开启紧凑呈现 |
| `RestoreDelta` | `0` | 宽度不足后重新开放或从紧凑恢复为完整内容所需的额外宽度 |
| `FocusFallback` | `null` | 当前呈现退出时优先接收键盘焦点的外部入口 |

输入为可设置样式的属性。长度要求有限且非负。`CompactRevealWidth ≤ RevealWidth`。辅助区必须满足 `RevealWidth + RestoreDelta ≤ End − Start`。父级在布局前检查组合约束。区域外壳保持自动宽度、水平拉伸、零水平外边距且不设置宽度限制，内容可在内部独立对齐和裁剪。

## 3. 状态与可用性

`ContentState` 与 `IsContentVisible` 是只读直接属性。初值为 `Collapsed` 和 `false`。按最终排列结果发布，测量探测不产生状态变化。可使用属性通知或对应伪类，控件不新增路由事件和命令。

| `AdaptivePaneState` | 伪类 | `IsContentVisible` | 内容行为 |
| --- | --- | --- | --- |
| `Collapsed` | `:collapsed` | `false` | 尚未排列、已脱离视觉树、显式隐藏或本行没有可用面积。零宽辅助区不占水平空间 |
| `Compact` | `:compact` | `false` | 有正宽度，但连最小操作也放不下，或没有配置紧凑入口。两个呈现器均关闭 |
| `Compact` | `:compact` | `true` | 打开独立紧凑内容，或让同一个内容控件自行简化 |
| `Expanded` | `:expanded` | `true` | 打开完整内容 |

用 `ContentState` 决定展示形式，用 `IsContentVisible` 判断当前呈现器是否开放。后者不表示祖先可见或处于滚动视口内。零高度暂时关闭输入，保留最近一次有效的恢复条件。布局无高度时不重新分配水平方向的空间。

显式设置辅助区 `IsVisible="False"` 会把该区宽度交还主区。这是用户主动关闭区域的入口。自动收放只切换呈现器，不能将呈现状态反向绑定到区域的 `IsVisible`、宽度或增长区间。

## 4. 紧凑图标与默认行为

以下双栏布局给主区留出前 240 DIP。示例使用 Gallery 视图模型上的展开操作与 Ant Design 图标。命令由内容提供，图标包只供示例使用。完整内容与紧凑内容可以共享同一个数据模型，视觉控件实例应各自独立。

```xml
<atom:AdaptiveLayout xmlns="https://github.com/avaloniaui"
                     xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                     xmlns:atom="https://atomui.net"
                     xmlns:icons="https://atomui.net/icons/antdesign"
                     xmlns:vm="using:AtomUIGallery.ShowCases.AdaptiveLayout"
                     x:DataType="vm:AdaptiveLayoutViewModel" Height="112">
    <atom:AdaptivePane>
        <atom:TextBlock Text="文档" />
    </atom:AdaptivePane>
    <atom:AdaptivePane GrowthRange="240,360" CompactRevealWidth="44" RevealWidth="96">
        <atom:AdaptivePane.CompactContent>
            <atom:Button ButtonType="Text" Icon="{icons:AntDesignIconProvider InfoCircleOutlined}"
                         HorizontalAlignment="Center" VerticalAlignment="Center"
                         Command="{Binding ExpandDetails}" AutomationProperties.Name="展开详情"
                         atom:ToolTip.Tip="展开详情" />
        </atom:AdaptivePane.CompactContent>
        <atom:TextBlock Text="文档详情" />
    </atom:AdaptivePane>
</atom:AdaptiveLayout>
```

示例的外层容器通过 `MaxWidth="{Binding PreviewWidth}"` 限制可用宽度。点击紧凑按钮时，`ExpandDetails` 将示例宽度设置为 360 DIP。当宿主实际可用宽度更小时，布局仍按实际宽度计算。取消紧凑呈现只需清除 `CompactRevealWidth`，无需移除内容或修改区间。

在 1 倍缩放、正常行高和默认恢复增量下，结果如下。

| 容器宽度 | 文档 | 详情 | 启用紧凑内容 | 未设置紧凑阈值 |
| ---: | ---: | ---: | --- | --- |
| 240 | 240 | 0 | 收起 | 收起 |
| 283 | 240 | 43 | 不开放 | 不开放 |
| 284 | 240 | 44 | 紧凑 | 不开放 |
| 304 | 240 | 64 | 紧凑 | 不开放 |
| 335 | 240 | 95 | 紧凑 | 不开放 |
| 336 | 240 | 96 | 完整 | 完整 |
| 361 | 241 | 120 | 完整 | 完整 |

例如 `RestoreDelta="8"` 时，从 96 缩至 95 后保持紧凑，重新达到 104 才恢复完整。从 44 缩至 43 后关闭，重新达到 52 才恢复紧凑。首次有效排列直接使用 44 和 96。单次跨过多个阈值时直接到达最终状态。

## 5. 工作台组合

以带有 56 DIP 固定工具条的工作台为例，工具条位于布局外。父布局收到的宽度等于客户区宽度减 56。按导航、文档、检查器的顺序声明三个区域。

| 区域 | 增长区间 | 紧凑阈值 | 完整阈值 | 内容策略 |
| --- | --- | ---: | ---: | --- |
| 导航 | `920,1140` | 44 | 106 | 同一组命令切换图标与文字，保持键盘焦点 |
| 文档 | 未设置 | 未设置 | 0 | 标签和正文共用主区宽度 |
| 检查器 | `532,832` | 44 | 258 | 紧凑入口和完整详情使用两个呈现器 |

客户区从 631 增至 632 时，检查器从 43 增至 44。845 增至 846 时，检查器从 257 增至 258。两处文档宽度都保持 532。1019 增至 1020 时导航从 43 增至 44，文档起点只移动 1 DIP。

这些数值属于组合示例。控件只读取局部约束。应用应让标签历史区和标签内边距使用同一份新增空间预算，避免两处同时增长把一个像素的调整放大为多像素位移。

## 6. 交互、主题与兼容性

- 同一个呈现器改变内容密度时保留焦点。切换呈现器或关闭当前内容时，先尝试同一顶层内的 `FocusFallback`，再按键盘导航顺序寻找有效目标。重新展开不抢回焦点。
- 关闭的内容不接受点击、Tab 或辅助技术访问。按下期间收起会释放仍属于该区域的指针捕获。关键命令应在区域外另有入口。
- `Content` 与 `ContentTemplate` 保持原值，按钮状态和编辑中的数据由内容所有者维护。只有一份呈现时可直接通过 `:compact` 调整后代。
- 默认模板继承内容对齐、内边距、圆角和边框。没有专属 Token 或公开 Semantic Part。自定义模板须维护[呈现器契约](implementation.md#模板与生命周期)。
- [Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/Layout/AdaptiveLayout/Views/AdaptiveLayoutShowCase.axaml)提供紧凑呈现开关与显式显隐入口。[父布局分配模型](../adaptive-layout/implementation.md)定义取整和宽度守恒。

# Alert 桌面版架构设计

## 1. 控件定位

`AtomUI.Desktop.Controls.Alert` 在页面内显示一条状态消息。它随父容器布局，适合展示操作结果、补充说明和就地处理入口。需要独立弹层、倒计时或通知堆叠时使用 Message 或 Notification。

控件位于 `AtomUI.Desktop.Controls` 包，AXAML 命名空间为 `https://atomui.net`。

## 2. 设计语言

`Type` 表达 Success、Info、Warning、Error 四种语义，默认 Success。三种内置设计语言共用交互逻辑。AntDesign 和 Shadcn 使用各自的全局色板与度量。PrimeNG 的 Aura、Lara 使用着色背景，Nora 使用实色背景。各语言通过 [Alert Token](token.md) 提供颜色、字重、间距和图标尺寸。

## 3. API 与契约模型

| 入口 | 含义 |
| --- | --- |
| `Message` | 可空字符串，也是 AXAML 内容属性。默认换行。 |
| `Description` | 可空的补充说明。标题与说明各自在 null、空串或纯空白时收起。仅说明时保留说明的排版与内边距，两行均显示时才有间距。 |
| `IsShowIcon` | 显示与类型匹配的图标，默认关闭。 |
| `IsMessageMarqueeEnabled` | 切换标题为单行，溢出时按 MarqueeLabel 的播放条件滚动，默认关闭。 |
| `ExtraAction` | 调用方提供的可选控件，可以容纳一个或多个操作。 |
| `IsClosable`、`CloseIcon`、`CloseIconTemplate` | 仅开关启用时显示关闭按钮。优先使用实例图标，再使用样式或动态资源 `AtomUI.Alert.CloseIconTemplate`。模板缺失或返回空时显示 CloseOutlined，输入和绑定原样保留。 |
| `StrokeDashArray` | 按线段与间隔交替设置边框虚线。空值或空列表绘制实线。 |

```xml
<atom:Alert Type="Warning"
            IsShowIcon="True"
            IsClosable="True"
            Message="磁盘空间不足"
            Description="请清理文件后再同步。"
            CloseRequest="HandleCloseRequest" />
```

## 4. 行为与状态模型

关闭按钮 `PART_CloseBtn` 使用 `IconButton` 的指针、焦点和键盘激活行为。当前按钮在挂载、可见且启用时，每次激活向所属 Alert 发出一次 `CloseRequest`。处理方决定是否隐藏、移除或保留提示。额外操作有独立的事件路径。

`:has-description`、`:has-extra-action`、`:has-close-icon` 分别反映有效描述、操作内容和调用方提供的关闭图标。切换 `IsClosable` 不写入图标属性。切换标题模式或提示类型保留现有语义部件。

## 5. 视觉与主题模型

默认 [ControlTheme](../../../../../src/AtomUI.Desktop.Controls/Alert/Themes/AlertTheme.axaml) 按类型选取背景、边框、文字和状态图标。带描述时，图标和关闭按钮与文本区顶部对齐。标题与描述继承提示的前景和字重。关闭图标常态采用消息前景。悬停和按下时，按钮使用主题的文字色与交互底色。

## 6. 控件家族或集成关系

[MarqueeLabel](../../general/marquee-label/overview.md) 负责标题测量与播放。额外操作的命令、焦点和禁用状态由传入的控件管理。Gallery 的[关闭示例](../../../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Alert/Views/AlertShowCase.axaml) 在页面中处理关闭请求，并提供恢复入口。

## 7. 兼容性不变量

替换模板应保留关闭按钮名称和类型，保持关闭请求与可见性相互独立。清除本地值后，控件应再次服从当前样式和主题。旧模板移除后不能再发出请求或通过状态监听保留旧部件。

## 8. Semantic Part

根节点由应用直接设置样式。图标、内容区、标题、描述、操作区和关闭按钮通过六个生成的专用样式定制。目标类型、数量与用法见 [Semantic Part 契约](semantic-part.md)。

## 9. 文档导航与验证策略

[实现原理](implementation.md) · [Token 设计](token.md) · [变更记录](changelog.md)

验证时分别核对四种状态、普通与紧凑布局、明暗切换、图标回退、操作区替换、标题换行与滚动、模板回收和专用样式。语言切换须检查实际显示的颜色及局部覆盖，测试关闭请求时同时核对事件次数和提示的可见性。

# Statistic 桌面版实现原理

## 1. 实现定位

本页说明数值行的输入、模板投影与生命周期。外部用法见[架构设计](overview.md)，迁移见[变更记录](changelog.md)。

## 2. 源码文件结构

`src/AtomUI.Desktop.Controls/Statistic` 中的三个控件分别维护数值、动画帧和时间。共享呈现属性位于 `AbstractStatistic.cs`，数字格式位于 `StatisticUtils.cs`。各叶子模板位于 `Themes/`。`Statistic.SemanticParts.cs` 为静态模板标记提供生成器描述。

## 3. 核心类职责

`AbstractStatistic` 继承 `HeaderedContentControl`，由框架维护标题和内容的逻辑子项。基类只管理前后缀的逻辑归属和图标绑定。`Statistic` 派生实际呈现内容，`TimerStatistic` 派生时长文本。`StatisticCountUp` 继承 `TemplatedControl`，可独立使用。

## 4. 状态与数据流

`Statistic` 将调用方内容或格式化结果投影为只读的 `EffectiveContent`。自定义内容生效期间跳过格式化，格式属性变化仍使缓存失效。清空内容时用当前值重算。内置数字标记与文本分别通知，因此即使文本相同，阅读方向仍能随内容来源切换。

`StatisticCountUp` 通过 `AddOwner` 复用数字属性的默认值及校验。主题过渡修改 `AnimatingValue` 的当前帧，目标变化写入其基础值。模板只消费只读 `FormattedValue`。嵌套时让数值呈现器的字体和颜色自然继承，不重写数据上下文。

## 5. 组合结构模型

| 层 | Statistic | TimerStatistic |
| --- | --- | --- |
| 外框和布局 | `DashedBorder` 包裹纵向 `RootLayout` | 同左 |
| 标题 | `HeaderLayout` 内的 `HeaderPresenter` | 独立的 `HeaderPresenter` |
| 加载与数值行 | `Skeleton` 包裹横向 `ContentLayout` | 同左 |
| 前后缀 | 两个 `ContentPresenter` 分别消费附加内容与模板 | 同左 |
| 中间内容 | `EffectiveContent` 与 `ContentTemplate` | `RemainingTimeText` 与 `ContentTemplate` |

仅 `Statistic` 的叶子模板声明六个静态[语义部件](semantic-part.md)。计数器的内部文本不属于宿主的部件。加载期间数值行可离开可视树，恢复时使用当前内容。

## 6. 生命周期与模板接入

图标是调用方提供的逻辑子项，不属于模板创建的节点。基类在挂载或替换时，将图标继承的字号、前景色分别绑定到宽高、填充和描边。绑定优先级为 `Template`。替换及脱离时释放，保留调用方本地值和原有模板归属。

计时控件仅在有活动目标且已挂载时跟踪祖先可见性。首次可见时创建计时器，隐藏时停止。重新可见时先按绝对时钟重算。清空、完成及脱离时解除 Tick 和祖先订阅。再次挂载只恢复活动目标。

## 7. 交互与事件处理

`TimerMode` 的四种状态为未设置、正计时、倒计时和已完成。只有目标变化会重新判定方向。倒计时到期后先进入已完成状态，释放计时器，提交零时长与对应文本，最后发出 `CountdownFinished`。回调中可以直接指定下一目标。隐藏期间不会补发中间刷新。

## 8. 内部算法与关键流程

数字路径直接使用原类型的标准 `N` 格式。字符串用固定文化和 `NumberStyles.Float` 尝试解析为 `decimal`，其余对象使用自身的文本表示。整数与两位小数使用默认分隔符时共享格式，其他组合按实例复用。数字属性变化使实例格式失效。

计时器读取目标和当前时钟之差，避免累加 Tick 引入漂移。默认显示截去秒以下部分。正计时在下一整秒刷新，倒计时在余量越过整秒后刷新。格式变化时分析小数秒精度，跳过转义和引号内的文字。一位小数对齐 100 毫秒边界，两位及以上小数、标准时长格式和格式回调采用 10 毫秒间隔。显式间隔覆盖自动选择，倒计时的下一次等待不超过剩余时长向上取整后的毫秒数。UI 线程阻塞时以回调实际执行时刻为准。

## 9. 资源、性能与 AOT 边界

[控件 Token](token.md) 通过主题资源解析。持续工作由计时控件拥有，动画时长和缓动由主题的 `TokenTransitions` 提供。属性注册、模板绑定和编译期类型匹配不需要运行时反射发现。格式化回调在 UI 线程执行，应避免阻塞。

## 10. 维护不变量

显示内容与业务绑定保持单向关系。前后缀替换不能修改原图标的模板父级。计时器、祖先订阅和截止时间分别管理，停止刷新不能改变正倒计时方向。默认主题按控件类型与节点名称设置外观，语义标记仅供应用定制。

## 11. 测试与验证

现有 `AtomUI.Performance` 的 `--verify-statistic-states` 检查内容、上下文和计时生命周期，`--suite statistic` 用于创建与布局采样。变更时使用临时驱动复核 Gallery 绑定、模板重套、隐藏恢复、旧页面回收、主题覆盖和真实过渡终值。改动编译绑定或主题加载路径时验证 Gallery NativeAOT 发布。

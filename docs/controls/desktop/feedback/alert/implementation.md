# Alert 桌面版实现原理

## 1. 实现定位

Alert 的状态来自 Avalonia 属性。内容存在性由控件投影为伪类，模板根据属性与伪类安排内容。消息展示与业务处理的分界见[架构设计](overview.md)，历史调整见[变更记录](changelog.md)。

## 2. 源码文件结构

[Alert.cs](../../../../../src/AtomUI.Desktop.Controls/Alert/Alert.cs) 定义属性、事件和模板生命周期。
[Alert.SemanticParts.cs](../../../../../src/AtomUI.Desktop.Controls/Alert/Alert.SemanticParts.cs) 提供生成样式的描述符。
[AlertTheme.axaml](../../../../../src/AtomUI.Desktop.Controls/Alert/Themes/AlertTheme.axaml) 负责布局和状态选择。
[AlertToken.cs](../../../../../src/AtomUI.Desktop.Controls/Alert/AlertToken.cs) 声明设计语言取值包需要提供的视觉参数。

## 3. 核心类职责

Alert 持有当前模板的名称作用域。MarqueeLabel 负责文字换行、溢出裁剪和播放。IconButton 将鼠标和键盘输入转成 Click。额外操作由 ContentPresenter 承载，其内容归调用方管理。

## 4. 状态与数据流

每次属性变化只更新对应伪类。描述采用非空字符串判定，操作区与自定义关闭图标采用非空对象判定。模板首次挂载时直接读取当时的状态。描述和操作区各自使用同一条显隐条件，避免模板转换器与控件重复判断。

## 5. 组合结构模型

```text
Alert
└─ PixelAlignedBorder
   └─ DockPanel
      ├─ Panel → 四个状态图标
      ├─ IconButton (PART_CloseBtn)
      ├─ ContentPresenter → ExtraAction
      └─ StackPanel
         ├─ MarqueeLabel → Message
         └─ ContentPresenter → Description → 文本或自定义模板
```

| 协作节点 | 布局责任 |
| --- | --- |
| PixelAlignedBorder | 消费根节点的背景、描边、圆角、虚线和内边距。 |
| DockPanel | 先为图标、关闭按钮和操作区分配空间，剩余宽度交给文字。 |
| 图标面板 | 承载四个固定图形，只有当前类型参与可见布局。 |
| StackPanel | 按垂直方向组织标题和描述，限制滚动标题的绘制范围。 |

## 6. 生命周期与模板接入

套用模板时记录名称作用域，监听视觉根移除。暂时脱离视觉树时，框架可能复用原有模板。只有根实际移除才解除监听，释放各部件对旧模板父级的主题监听，再丢弃名称作用域。直接清空模板也经过这条路径。

## 7. 交互与事件处理

类级 Click 处理器核对当前模板中的按钮身份、挂载、有效可见性与启用状态。嵌套 Alert 和额外操作里的 IconButton 不会触发外层关闭。标准按钮提供焦点和键盘激活，关闭名称使用本地化资源。

## 8. 内部算法与关键流程

- 标题默认使用 `Wrap`，开启跑马灯后改为 `NoWrap`。同一 MarqueeLabel 保持消息绑定和样式，只有溢出且满足播放条件时才启动滚动。祖先隐藏、恢复和卸载由标签的可见性门控管理。
- 关闭按钮模板绑定内部解析结果。仅按钮存在且启用关闭时，按 `CloseIcon`、`CloseIconTemplate.Build()`、内置叉号的顺序取图标。三套语言复用默认字典中的 `AtomUI.Alert.CloseIconTemplate`，页面和样式可覆盖。更新、置空和恢复绑定均不需要改写输入属性。
- 布局失效由实际消费尺寸、文本和可见性的子节点向上传播。切换类型时复用原有图标，不在切换路径构造控件或重新绑定画刷。

## 9. 资源、性能与 AOT 边界

颜色与度量通过 [AlertTokenResource](token.md) 读取。模板部件使用静态 AXAML 和编译生成的样式路由。释放旧主题帧使用框架已有的固定成员适配器，控件自身不发现框架私有成员。

## 10. 维护不变量与验证

在保留 Alert 实例的条件下重复清空和重套模板，检查旧部件的弱引用和旧按钮的事件。另行验证卸载重挂、空图标绑定往返、操作区替换、窄宽换行和跑马灯停止与恢复。按 [Semantic Part 契约](semantic-part.md) 检查专用样式命中，并在发布宿主中复核模板和资源装载。

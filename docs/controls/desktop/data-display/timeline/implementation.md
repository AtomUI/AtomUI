# Timeline 桌面版实现原理

## 1. 实现定位

[控件契约](overview.md)由共享层和桌面层共同实现。布局见[方向设计](orientation-layout-design.md)，
资源归属见 [Token 设计](token.md)，迁移见[变更记录](changelog.md)。

## 2. 源码文件结构

`src/AtomUI.Controls/Timeline` 下的 AbstractTimeline、AbstractTimelineItem 和布局面板不引用桌面包。
`src/AtomUI.Desktop.Controls/Timeline` 提供具体容器、TimelineToken、Semantic Part 和三份 AXAML 主题。
各设计语言包的 TimelineTokenRule 负责终端样式值。

## 3. 核心类职责

AbstractTimeline 管理独立 PendingContent 节点并按可见顺序投影状态。TimelineStackPanel 负责主轴槽位。
TimelineSectionPanel 将标签、正文和指示器放进槽位。TimelineIndicator 负责节点形状、图标和连接线的几何。
默认图标在桌面主题中定义，避免基础库依赖特定图标包。

## 4. 状态与数据流

ItemsControl 为数据项生成 TimelineItem，也接受显式容器。PendingContent 使用相同的语义容器，但拥有独立的内容和模板。
只有业务项进入生成器的索引空间。容器集合变化、可见性、标签存在性和反转使顺序失效。
在测量子项前按当前可见序列计算最终状态，只有实际差异产生属性通知。正文更新不重置首尾和奇偶。正序插入或删除时，从尾部更新到首个变动位置的前一个可见节点。反转、标签布局变化等情况重新计算全部可见项。

## 5. 组合结构模型

```text
Timeline → Frame → ScrollViewer → ItemsPresenter → TimelineStackPanel
  ├─ 业务项容器
  └─ 可选 PendingContent 容器
TimelineItem → RootLayout → Section
  ├─ Header → Label
  ├─ Indicator → PART_Layout → PART_Rail、PART_Dot、PART_IconHost → PART_IconPresenter
  └─ ContentPresenter
```

| 节点 | 稳定性 | 职责 |
| --- | --- | --- |
| Timeline、TimelineItem | public | 数据与容器契约 |
| TimelineStackPanel | internal-observable | 协调可见节点、等宽槽和滚动范围 |
| RootLayout、Section、Header | template-stable | 条目外框、内容排列、标签区域 |
| Label、ContentPresenter | template-stable | 两个独立内容模板，普通字符串换行 |
| PART_Rail、PART_Dot、PART_IconHost | template-stable | 边框元素承担连接线、圆点和图标背景 |

普通容器和 PendingContent 的逻辑父级均为 Timeline，`> .semantic-item` 路由对三种来源一致。
模板 marker 和公开类型见[语义部件](semantic-part.md)。

## 6. 生命周期与模板接入

- 生成器管理业务容器。面板移除节点时解除旧顺序状态，显式容器也必须覆盖。节点不保留旧宿主的属性绑定。
- 面板挂载时接入 PendingContent。换内容复用节点，清除或拆除时断开视觉和逻辑父级并释放内部内容。
- 每个 IconTemplatePresenter 只拥有自己的图标。更换时释放尺寸与画刷绑定，解除旧图标的逻辑父级、视觉父级和所继承的模板父级。
- 部件查找在模板接入时完成。指示器直接读取自身的 OwnerTokenSet，替换资源键时释放旧集合。

## 7. 交互与事件处理

连接线与装饰不接管输入。节点内控件按各自的输入契约工作。Reverse 改变布局顺序，数据索引保持源顺序。
验证内嵌交互控件的焦点与辅助功能名称，不能为普通文本节点增加键盘停靠点。

## 8. 内部算法与关键流程

先按可见业务项与 PendingContent 确定共同标签布局和数目，再按最终顺序派生首尾、奇偶和 PendingContent 邻接。
不通过清空再恢复状态触发样式。水平槽位共用边界，垂直连接线根据相邻节点计算端点。
单项、空集合和全部隐藏都有明确的零长度或空尺寸结果。

## 9. 资源、性能与 AOT 边界

固定关系使用模板绑定和样式。位置与实际节点尺寸由布局期计算。资源随主题和作用域更新。
不扫描模型属性，不为布局复制数据源。集合更新与构建、页面导航、容器回收分别测量。

## 10. 维护不变量

业务集合计数不包含 PendingContent。布局过程只消费容器，不增删业务数据。
节点和连接线不能因横纵切换、标签换行、图标混用或 RTL 产生断开或重复覆盖。

## 11. 测试与验证

使用 Timeline 专项状态工具和性能场景。临时测试覆盖 ItemsSource 更新、容器迁移、重挂和回收。
渲染验证涵盖 12 种内置桌面样式的明暗与密度组合、六种布局和两个顺序。验证后清理临时证据并运行定向模块检查。

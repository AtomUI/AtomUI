# ToggleSwitch 桌面版实现原理

## 1. 实现定位

本页说明桌面开关如何把可空布尔值转换为模板状态和布局结果。使用契约见[架构设计](overview.md)，颜色与尺寸规则见 [Token 设计](token.md)，公开样式入口见 [Semantic Part 契约](semantic-part.md)。

## 2. 源码文件结构

| 位置 | 职责 |
| --- | --- |
| `src/AtomUI.Controls/Switch` | `AbstractToggleSwitch`、`SwitchTrack`、`SwitchKnob` 和 `ToggleSwitchContentPanel` |
| `src/AtomUI.Desktop.Controls/Switch` | 桌面入口、语义部件声明、`ToggleSwitchLayoutPanel`、Token 定义 |
| 桌面控件的 `Switch/Themes` | 根主题、把手主题、内容对比度绑定和阴影转换 |
| `src/DesignLanguages` 中各语言的桌面主题包 | 从当前样式、外观、密度和全局值计算开关 Token |

## 3. 核心类职责

`AbstractToggleSwitch` 从 `ToggleButton` 继承取值和激活流程，按尺寸及状态计算把手与内容的目标位置。`ToggleSwitch` 提供主题轨道和文字颜色，供实例覆盖时进行对比度计算。`ToggleSwitchLayoutPanel` 为各层分配空间，`ToggleSwitchContentPanel` 只排列两侧内容。轨道和把手分别由 `SwitchTrack`、`SwitchKnob` 绘制。

## 4. 状态与数据流

`IsChecked` 是唯一选中值。`IFormItemAware` 写入和清空时使用 `SetCurrentValue` 保留绑定，值变更后通知表单。几何计算只在 `IsChecked == true` 时选择开启端，主题以关闭配色作为基础值，通过 `:checked` 切换到开启配色。

`ThemeGrooveBackground`、`ThemeContentColor` 保留状态配色。`GrooveBackground` 默认跟随主题，实例覆盖时由 `ToggleSwitchThemeBindings.ContentForeground` 评估文字对比度。显式指定的内容颜色优先。详见[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)。

## 5. 组合结构模型

```text
ToggleSwitch
└── ToggleSwitchLayoutPanel
    ├── SwitchTrack             PART_Track
    ├── ToggleSwitchContentPanel PART_MainContainer
    │   ├── ContentPresenter    PART_OnContentPresenter   .semantic-content
    │   └── ContentPresenter    PART_OffContentPresenter  .semantic-content
    └── SwitchKnob              PART_SwitchKnob           .semantic-indicator
```

`PART_MainContainer` 负责内容裁剪。两个 presenter 在模板内始终存在，内容为空时对应节点隐藏。把手是内容面板的兄弟节点，允许使用大于轨道高度的尺寸。轨道和把手不独立处理输入。

完整替换模板时，自定义布局需向开关报告两侧内容的最大期望宽度，给把手分配完整尺寸，并在模板中显式绑定位置、按压增宽和内容偏移。仅更改样式时优先使用根属性和生成的专用样式。

## 6. 生命周期与模板接入

| 时机 | 操作 |
| --- | --- |
| 挂载 | 重置过渡初始化会话，分别为当前两侧的直接图标内容建立默认绑定。 |
| 应用模板 | 取当前内容面板和把手。首次有效排列后提交动画基线，已选中的实例直接显示目标位置。 |
| 替换内容 | 释放对应一侧的旧图标绑定，再处理新内容。 |
| 换模板 | 取消交互反馈，清空旧部件引用并重置基线。旧把手脱离时自行释放加载资源。 |
| 脱离 | 取消反馈，释放两组图标绑定，重置初始化会话。 |

## 7. 交互与事件处理

`IsEnabledCore` 同时检查基类的启用条件和 `IsLoading`。加载切换时调用 `UpdateIsEffectivelyEnabled`，让按压取消、键盘、辅助功能、命令和 `:disabled` 共用同一结果。命中测试还要求点位处于开关本地 `Bounds.Size` 内。禁用时取消尚未提交的反馈和已有装饰。

`ToggleInteractionFeedback` 处理指针、空格和点击激活。状态过渡、交互反馈和加载指示具有独立的生命周期。关闭 `IsMotionEnabled` 时，状态直接到达目标，加载弧仍能表达正在处理。

## 8. 内部算法与关键流程

### 测量与排列

所有长度使用 DIP。根面板按把手自身尺寸测量它，按可用空间测量轨道和内容，只向上传播内容期望尺寸。这样即使标签比把手窄，标签变宽仍能触发开关重新测量。

内容宽度大于零时，自然宽度取 `TrackMinWidth` 与内容宽度加两项边距的较大值。空内容只使用 `TrackMinWidth`。自然高度为 `TrackHeight`。外边距、显式宽度和父容器约束由布局系统处理。排列时直接用最终宽高计算端点。

### 把手与内容

关闭端的横坐标为 `TrackPadding`，开启端为最终宽度减端距及绘制宽度。纵坐标为最终高度与把手高度之差的一半。启用按压拉伸时增加静止宽度的 30%，朝轨道内侧延伸，布局尺寸不变。

内容面板在测量时分别计算两侧的垂直中心。普通字符串复用文本布局并考虑字形轮廓与垂直偏移。自定义模板按期望高度居中。任一标签改变高度时，即使较大标签尺寸未变，面板也会通知开关重新排列。滑动过程中复用 presenter 的平移变换，只有对应标签的目标变化才更新该侧。

### 绘制与动画

`SwitchTrack` 以轨道实际边界绘制内描边和圆角。`SwitchKnob` 绘制把手和居中的四分之一圆弧。`SwitchKnobTheme` 将当前 `KnobBoxShadow` 转为默认 `Effect`，用户的 `ToggleSwitchIndicatorStyle` 可以覆盖它。切换阴影时只保留当前值。

位移过渡在宿主内部的 `AnimatedOnContentOffset` 和 `AnimatedOffContentOffset` 上运行。
每次有效值变化都同步到只读的 `OnContentOffset` 和 `OffContentOffset`。
主题通过匹配 `PART_MainContainer` 和派生面板的 Setter 将位移传给两个独立注册的面板输入。
`SwitchKnobTheme` 为独立把手提供尺寸、画刷、弧线宽度和旋转周期。

根主题在样式 Setter 中声明位置、宽度、颜色和透明度过渡。加载时主题提供弧线宽度和转动周期。`MotionGate` 跟随视觉祖先的有效可见性与应用活动状态。停止加载或脱离视觉树时释放动画、画笔引用及可见性订阅。

## 9. 资源、性能与 AOT 边界

模板固定关系通过 `TemplateBinding`、编译绑定和样式选择器表达。直接传入的图标来自调用方的内容树，使用模板优先级的强类型属性绑定。本地宽高、前景、填充和描边优先。没有按字符串反射查找属性或扫描类型的运行时路径。新增模板元素由编译后的 AXAML 静态引用。

## 10. 维护不变量

- 两个标签的尺寸都参与自然宽度计算，轨道和把手不掩盖内容变化。
- 空值保留表单语义，关闭配色与关闭位置同步。
- 加载只降低一次整体透明度，旧模板不再运行动画。
- 显式图标值、用户样式及已有双向绑定在控件状态变化后仍有效。

## 11. 测试与验证

通过真实 Gallery 页面验证六组示例及两种语义样式。针对三种语言检查各样式、明暗和密度组合下的有效 Token、尺寸、按压反馈及开关配色。另测输入中断、连续切换、隐藏恢复、换模板、图标替换、短标签变化和大把手外露。以弱引用核对旧对象回收，以原生窗口核对绘制结果。变更模板资产或注册方式时检查构建诊断和对应发布路径。

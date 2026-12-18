# Spin 桌面版实现原理

本文档描述 Spin 桌面版的内部实现范围、源码职责、状态流、生命周期、资源边界和维护规则。公共设计与 API 契约见 [Spin 桌面版架构设计](overview.md)，变化记录见 [Spin Changelog](changelog.md)。涉及控件 Token 的实现应同时阅读 [Spin Token 设计](token.md)。

## 1. 实现定位

加载反馈分为内容遮罩和持续指示器。两个控件共用尺寸与动效入口，各自管理过渡或持续动画的生命周期。

## 2. 源码文件结构

- `src/AtomUI.Controls/Spin/AbstractSpin.cs`
- `src/AtomUI.Controls/Spin/AbstractSpinIndicator.cs`
- `src/AtomUI.Controls/Spin/IndicatorAnimationMode.cs`
- `src/AtomUI.Controls/Spin/SpinIndicatorDotPanel.cs`
- `src/AtomUI.Desktop.Controls/Spin/Spin.cs`
- `src/AtomUI.Desktop.Controls/Spin/SpinIndicator.cs`
- `src/AtomUI.Desktop.Controls/Spin/SpinToken.cs`
- `src/AtomUI.Desktop.Controls/Spin/Spin.SemanticParts.cs`
- `src/AtomUI.Desktop.Controls/Spin/SpinIndicator.SemanticParts.cs`
- `src/AtomUI.Desktop.Controls/Spin/Themes/SpinIndicatorTheme.axaml`
- `src/AtomUI.Desktop.Controls/Spin/Themes/SpinTheme.axaml`

## 3. 核心类职责

`AbstractSpin` 管理加载状态与内容过渡。`AbstractSpinIndicator` 负责激活目标和动画启停。
`SpinIndicatorDotPanel` 排列四个圆点。桌面 `Spin` 与 `SpinIndicator` 提供默认主题和独立的语义部件声明。
三种设计语言的 `SpinTokenRule` 为同一组 [SpinToken](token.md) 提供取值。

## 4. 状态与数据流

`SpinTheme` 将 `SizeType`、周期、缓动、指示器内容及模板传入嵌套的 `SpinIndicator`。
指示器模板的两条可见性绑定都读取 `CustomIndicator`，启动动画时用相同的空值条件选目标。
切换数据模板只在已有自定义内容时重启动画。

图标位于内容呈现器的逻辑子树。呈现器内的局部样式仅匹配其直接 `PathIcon` 子节点，
以自动尺寸屏蔽通用图标主题默认值。调用方的本地值和绑定优先。
`SpinIndicatorPresenter` 观察直接图标的尺寸，以预设为下限扩展旋转区域，单边缺省时按另一边排列。
替换、清空和离树会解除监听。模板仅在自定义内容激活时应用，避免空内容继续持有旧图标。

## 5. 组合结构模型

```text
Spin
└─ Panel#RootLayout
   ├─ ContentPresenter#ContentPresenter
   └─ Panel#MaskLayout
      ├─ Border#Mask
      └─ StackPanel#IndicatorLayout
         ├─ SpinIndicator#Indicator
         │  └─ Panel
         │     ├─ SpinIndicatorDotPanel#BuiltInIndicatorLayout
         │     │  └─ Ellipse × 4
         │     └─ ContentPresenter#PART_CustomIndicatorPresenter
         └─ TextBlock#Tip
```

| 协作区域 | 归属和用途 | 稳定性 |
| --- | --- | --- |
| 内容与遮罩 | `Spin` 叠放两层，内容容器独立承担透明度或模糊 | 内部布局，定制使用 `container` 和 `mask` |
| 指示区域与提示 | `Spin` 在遮罩上居中排列 `indicator` 和 `description` | 公开语义区域 `section` |
| 四点和自定义内容 | `SpinIndicator` 模板提供两个 `content` 节点 | 内置面板属于内部实现，自定义呈现器是模板接入点 |
| `PART_IndicatorLayout` | 派生模板可提供的自定义动画目标 | 可选，默认桌面模板省略 |

## 6. 生命周期与模板接入

`Spin` 在构造时创建 `TransitionInitializationSession`，加载完成时提交初值，脱离时复位。
`SpinIndicator` 每次加载建立 `MotionGate`。隐藏自身、隐藏祖先或进入后台都会停止当前动画。
脱离时先释放可见性和活动源订阅，再停止目标，防止停止回调在旧窗口启动新动画。

模板名称作用域随实际模板根存续。仅脱离视觉树时框架可以保留模板，以便重挂时复用。
根节点被移除时立即丢弃其作用域并停止动画，这也覆盖换为空模板、没有后续 `OnApplyTemplate` 的情况。

## 7. 交互与事件处理

遮罩层与内容共享排列区域。透明背景仍参与命中，关闭加载后整个遮罩层退出命中。
Spin 不接管任务调度、键盘焦点或宿主的选择状态。

## 8. 内部算法与关键流程

面板以一个直径测量四点，在右、下、左、上四个位置排列。启用布局取整时先把直径向上取整到设备像素，
再以面板最终大小定位。直径和布局取整变化都会使测量失效。旋转中心跟随实际排列后的目标边界。

默认模式以窗口帧时间对周期取余，应用缓动后换算为一周内的角度。内置面板随帧提交旋转并重绘，
圆点由合成器按三分之一周期的间隔依次明暗交替。自定义内容的呈现器直接使用合成旋转。

`IndicatorAnimationMode.Custom` 优先取 `PART_IndicatorLayout`，缺省使用当前显示目标。
先停止旧目标，再读取最新模式和内容。启动期间发生的重启请求在启动结果登记后处理，
确保派生类只对成功启动的同一目标收到一次停止回调。

## 9. 资源、性能与 AOT 边界

停止默认旋转时解除目标尺寸监听，停止合成动画，并让已排队的帧回调释放窗口、面板和合成节点。
静态节点、颜色、尺寸预设和可见性由 AXAML 提供，呈现器负责图标尺寸补齐和居中排列。动态目标只从当前模板作用域解析，无运行时反射。

## 10. 维护不变量

禁止通过给用户图标写本地尺寸来跟踪预设。尺寸变化只更新布局和中心。
过渡关闭时加载反馈仍能运行。遮罩和指示器的替代节点保持[语义部件契约](semantic-part.md)。

## 11. 测试与验证

`AtomUI.Performance --verify-spin-states` 检查合成旋转、遮罩、画刷恢复和尺寸。
单独验证换模板、回调重入和回收。原生窗口需要检查连续画面，合成角度变化本身无法证明画面持续更新。

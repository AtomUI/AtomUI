# BorderBeam 桌面版实现原理

本文档描述 BorderBeam 桌面版的内部边界感知、颜色归一、动画生命周期和连续流光渲染。公共设计与 API 契约见 [BorderBeam 桌面版架构设计](overview.md)，Token 语义见 [BorderBeam Token 设计](token.md)，变化记录见 [BorderBeam Changelog](changelog.md)。

## 1. 实现定位

BorderBeam 的实现目标是在不修改内容控件模板、不拦截内容交互的前提下，绘制贴合内容有效边界的动态流光。实现文档聚焦包装控件、presenter 渲染、感知接口和动画资源释放。

BorderBeam 不表达业务状态，不承担 focus、validation、selected 或 error 等状态逻辑。

## 2. 源码文件结构

主要源码：

- `src/AtomUI.Desktop.Controls/BorderBeam/BorderBeam.cs`：公共 API、内容几何感知、色标集合及主题绘制参数。
- `src/AtomUI.Desktop.Controls/BorderBeam/BorderBeamPresenter.cs`：internal 渲染层，负责渐变缓存、动画生命周期、
  单时钟多相位路径采样以及边框环内的流动高光绘制。
- `src/AtomUI.Desktop.Controls/BorderBeam/IBorderBeamAwareControl.cs`：被装饰控件边界感知接口。
- `src/AtomUI.Desktop.Controls/BorderBeam/BorderBeamGeometry.cs`：边框厚度和圆角几何值。
- `src/AtomUI.Desktop.Controls/BorderBeam/BorderBeamColorStop.cs`：单个渐变停靠点。
- `src/AtomUI.Desktop.Controls/BorderBeam/BorderBeamColorStops.cs`：将色标归一为不可变的渐变采样点。
- `src/AtomUI.Desktop.Controls/BorderBeam/BorderBeamPaint.cs`：成组传递主题颜色、透明度与可见段终点。
- `src/AtomUI.Desktop.Controls/BorderBeam/BorderBeamToken.cs`：BorderBeam 专属 Token。
- `src/AtomUI.Desktop.Controls/BorderBeam/Themes/BorderBeamTheme.axaml`：内容层和 presenter 层装配。

## 3. 核心类职责

`BorderBeam` 继承 `ContentControl`，负责公共属性、感知内容订阅、effective geometry，以及向默认主题暴露颜色、
几何和 motion 输入。它不持有 presenter 引用，也不在 owner 层构造渐变 brush。

`BorderBeamPresenter` 是渲染与动画 owner，负责根据 bounds、border thickness、corner radius、outset、beam size、
count、gradient stops 和 progress 构造当前帧 brush、裁剪和流光绘制。它只拥有一套 animation state，按多个
等距 phase 绘制同一光束视觉。它不参与命中测试，也不读取内容控件状态。

`IBorderBeamAwareControl` 是窄契约，只暴露边界几何和几何变化事件。BorderBeam 不通过类型判断或反射读取特定控件的 internal 属性。

## 4. 状态与数据流

状态流：

```text
BorderBeam public API
  Content / Color / ColorStops / Outset
  BorderThickness / CornerRadius
  IsMotionEnabled / Duration / BeamSize / Count
      ↓
Geometry awareness
  Content geometry or theme tokens
    → DefaultBeamGeometry
    → ControlTheme setters and external overrides
      ↓
ControlTheme TemplateBinding
  effective border thickness
  effective corner radius
  color inputs / outset / motion inputs
      ↓
BorderBeamPresenter
  normalize gradient
  own one animation progress
  reuse clip, path metrics and immutable gradient
  render border-ring clip and N phase beams
```

边界来源优先级：

1. 默认主题通过编译绑定将 `DefaultBeamGeometry` 的厚度和圆角分别供给两个继承属性。应用样式、绑定与本地值可分别覆盖，显式零值有效。
2. 直接内容实现 `IBorderBeamAwareControl` 时取接口返回值，含零值。普通 `Border`、`DashedBorder` 和 `PixelAlignedBorder` 取对应公开属性，四边全零时线宽使用主题值。
3. 其他内容使用主题 Token。最终两项有效值组成 `EffectiveBorderBeamGeometry` 传入呈现器。

颜色来源优先级：

```text
ColorStops.Count > 0
  → normalize stops
else if Color != null
  → [Color 0%, Color 100%]
else
  → theme default gradient
```

## 5. 组合结构模型

默认 `BorderBeamTheme.axaml` 直接表达内容层与装饰层，没有 Adorner、Popup、动态生成容器或额外宿主。

```text
BorderBeam (public)
└─ Grid (ControlTemplate composition node)
   ├─ ContentPresenter#PART_ContentPresenter (template-stable)
   └─ BorderBeamPresenter#PART_BeamPresenter (internal-observable)
```

协作节点：

| 节点 | 类型 | 来源 | 生命周期 owner | 影响的 public API | 稳定性 | Agent 使用边界 |
| --- | --- | --- | --- | --- | --- | --- |
| `BorderBeam` | public `ContentControl` | C# + default ControlTheme | 应用 / VisualTree | 全部 BorderBeam public API | public | 用户直接创建、绑定和样式化的根控件。 |
| `PART_ContentPresenter` | `ContentPresenter` | `BorderBeamTheme.axaml` | ControlTemplate | `Content`、`ContentTemplate`、内容对齐 | template-stable | 可用于维护模板契约，不承载 BorderBeam 状态。 |
| `PART_BeamPresenter` | internal `BorderBeamPresenter` | `BorderBeamTheme.axaml` | ControlTemplate | 颜色、几何、motion、时长、尺寸和数量的可观察渲染 | internal-observable | 只用于理解渲染与生命周期，应用不能直接依赖其类型或属性。 |
| `IBorderBeamAwareControl` content | public opt-in interface | 被装饰内容实例 | `BorderBeam` subscription | effective border thickness / corner radius | public | 宿主可以实现窄几何契约；BorderBeam 不推断宿主 internal 状态。 |

`PART_ContentPresenter` 和 `PART_BeamPresenter` 是默认模板的稳定部件。internal presenter 的 CLR 类型和内部
属性不是用户定制 API；替换模板的应用应通过 BorderBeam public/internal 模板绑定契约提供等价装饰层，且不得
让该层参与命中测试。

## 6. 生命周期与模板接入

`BorderBeam` 不在 `OnApplyTemplate` 中获取、缓存或释放 `PART_ContentPresenter` 与 `PART_BeamPresenter` 引用。
默认 ControlTheme 通过 `TemplateBinding` 将内容和 effective state 单向传入两个模板部件，包括从
`BorderBeam.Count` 到 presenter `Count` 的固定转发。模板实例及其视觉生命周期由 Avalonia 的 ControlTemplate
管理。

挂树时，BorderBeam 订阅当前感知内容的几何变化，并读取最新几何。替换内容时先解除旧订阅。
脱离视觉树后只读取属性值，不保留或新增事件订阅。普通内容使用基类的边框厚度和圆角。
`IsBeamPaintTokenEnabled` 由默认主题启用，控件在挂树期间通过一个 `OwnerTokenSet` 成组更新绘制参数。

`ColorStops` 的 DirectProperty 只通知集合引用替换。BorderBeam 在逻辑树内监听集合，按对象身份比较变更前后的色标。
首次出现时订阅属性并登记宿主，最后一次移除时释放。移动只改变绘制顺序。换源、重置和重套模板时仍在使用的色标继续保留原宿主。
集合或条目变化经 `GradientVersion` 的模板绑定使画刷缓存失效。
`BorderBeamColorStop` 显式实现资源接口。首个仍在使用的控件提供资源，该控件释放后直接切换至下一位，避免中途回退到应用资源。

`Count` 只影响绘制。Gallery 的悬停示例使用根控件的 `:pointerover` 样式切换 `IsMotionEnabled`，复用同一启停流程。

## 7. 交互与事件处理

BorderBeam 不处理 pointer、keyboard、focus、command 或 drag/drop 事件。`PART_BeamPresenter` 必须 `IsHitTestVisible=false`。

内部事件只包括：

- content geometry changed。
- collection changed for `ColorStops`。
- motion / duration / beam size / count / visibility / bounds 变化。
- theme resource 更新导致默认颜色或参数变化。

这些变化只刷新装饰层。周期变化需要重新创建播放订阅，其余输入只在可播放条件改变时启停。

## 8. 内部算法与关键流程

### 8.1 几何归一

有效边框和圆角来自感知接口或 BorderBeam 自身属性。Presenter 的 `Bounds` 与内容层共享同一布局边界，`Outset=null` 时直接使用该边界绘制边框环，不改变 `Measure`、`Arrange` 或任何布局尺寸；`Outset` 非空时仅在 Render 阶段按显式值偏移绘制范围。圆角半径应按 Avalonia 圆角矩形规则夹取，避免半径超过控件尺寸时产生自交路径。

### 8.2 渐变归一

`ColorStops.Percent` 输入区间固定为 `0~100`。内部将停靠点映射到可见高光段，并为尾部透明渐隐保留空间。停靠点需要 clamp 并排序，避免非法输入破坏 brush。

单色 `Color` 使用两个同色端点。无显式颜色时使用主题默认渐变。两种路径都直接创建不可变色标。
显式色标按映射后的百分比排序，末项不足可见段时用末色补足，最后在 100% 处添加透明尾迹。

BorderBeam 在宿主作用域读取两项默认色、不透明度与可见段终点，成组发布给 Presenter。Presenter 在颜色或可见段终点变化时刷新渐变缓存。不透明度单独变化时使用现有画刷重绘。

### 8.3 动画生命周期

动画使用 internal `Progress` 从 `0` 到 `1` 循环，周期由 `Duration` 控制。`Progress` 变化只触发 `BorderBeamPresenter` 重绘。

循环由 `PlayLoop` 建立的实例样式推进。`PlaybackBehavior.OnlyIfVisible` 在祖先不可见时暂停时间轴。
时长或运行条件变化时释放旧作用域再按当前参数建立新运行，detach 释放作用域和视口监听。
`EffectiveViewport` 缓存真实几何，只有与绘制边界（包含 Outset）相交时运行；滚出视口停止，重新进入后恢复。

非正周期保留静态绘制。关闭实例动效、无有效光束长度、无边框、内缩后无面积、透明度为零或有效颜色全透明时，
释放循环订阅。尺寸、边框、外扩、颜色和资源变化会重新判定播放条件。

### 8.4 多光束相位与路径度量

一次 render 首先把 public `Count` 归一为 `effectiveCount = Math.Max(1, Count)`。第 `index` 个光束使用：

```text
NormalizeProgress(Progress + index / effectiveCount)
```

光束共享进度和画刷。绘制矩形包含 `Outset` 带来的原点偏移，与 `BeamSize` 共同决定运动路径。
四个转角使用相同的水平和垂直半径，分别受半宽和半高限制。上半圈由上边、右上角、右边及右下角组成，
下半圈由中心对称得到。每个位置同时返回单位切线。

圆弧角度等于弧长除以半径。两个半径不等时，在路径变化时用 Simpson 积分计算四分之一椭圆的累计弧长。
四角共用 64 个区间，逐帧按距离二分定位并插值角度。裁剪几何单独按绘制矩形、有效线宽和四个真实圆角缓存。

### 8.5 渲染连续性

BorderBeamPresenter 应以一个连续圆角矩形运动路径驱动流光。边框环裁剪跟随被装饰容器的有效边框和圆角；运动路径的转角半径按 `BeamSize` 建立平滑圆角，避免高光段在容器真实小圆角处发生可见面积突变。

高光段按路径切线旋转。紧凑控件限制渐变条的横向绘制范围，避免在转角突然照亮对侧的边，沿路径的渐变长度仍由 `BeamSize` 提供。高光段使用 `90% / 50%` 锚点模型：流光矩形局部坐标的 `90% / 50%` 位置落在运动路径上。该模型让光束提前进入转角并保持尾迹连续，不应分成四条互不衔接的直线分别绘制。

## 9. 资源、性能与 AOT 边界

BorderBeam 不使用反射，不访问内容控件 internal 属性或 template part。集成通过 `IBorderBeamAwareControl` 完成。

实例级 motion 未启用时不应启动循环动画。隐藏祖先下的动画必须暂停；动画取消资源必须在 detached、模板替换、
实例 motion 关闭或动画重启时释放。替换内容后若新边框仍可绘制，则继续使用原时间轴。

ColorStops 使用实例级集合，避免共享默认集合。集合变更应触发渐变重建和 presenter 重绘，不应重建整个模板。

`Count=N` 时，每帧采样并绘制 N 次。光束共用一份不可变画刷、裁剪几何和路径缓存。
持久内存不随光束数量增长。色标订阅按不同对象的数量增长。

## 10. 维护不变量

内部重构必须保持以下不变量：

- BorderBeam 包装内容，不修改内容模板。
- beam presenter 不参与命中测试。
- 默认模板通过 `TemplateBinding` 连接 presenter，不在 BorderBeam 代码中持有模板部件引用。
- 默认模板始终只有一个 beam presenter；多光束共享一个 animation owner。
- 感知接口只暴露边框厚度和圆角。
- content 替换时旧事件订阅必须释放。
- 实例 motion 关闭或 detached 后不持续 invalidation。
- 渐变尾迹连续，圆角转弯处不分段卡顿。
- 非统一圆角只影响边框环裁剪，不直接拆分运动路径。
- public `ColorStops.Percent` 仍按 `0~100` 解释。
- public `Count` 默认值为 `1`，非正值按一个光束渲染；变化只重绘，不重启动画。
- hover 是调用方 Style 对 `IsMotionEnabled` 的组合，不新增事件处理或控件伪类。

## 11. 测试与验证

验证范围：

- `Content` 为普通控件时使用 BorderBeam 自身几何。
- `Content` 实现 `IBorderBeamAwareControl` 时使用控件返回几何，并响应几何变化事件。
- `ColorStops` 优先级高于 `Color`。
- 单色、多 stop、默认渐变和非法 percent clamp。
- `Count` 默认值、模板转发、等距 phase、非正值回退以及实际 draw call 数量。
- 统一圆角和非统一圆角下流光转角连续。
- 实例级 `IsMotionEnabled=false`、自身或祖先不可见、detached 和零尺寸不产生持续 animation tick。
- presenter 不拦截内容点击、焦点和键盘事件。
- Gallery hover、同一 Multiple beams 示例内 `Count=3` / `Count=2` 对照、标准 Avalonia `Border` 自定义容器示例、Customized color 六组预设，以及 Duration `3s` / `6s` / `12s`、BeamSize `100` / `56` / `160`、BorderThickness `2` 线宽对照的 Style、SourceKey、延迟加载结构和四语资源。
- 核对三套设计语言的实际明暗、密度和风格。切换时验证显式值与清除后的主题回落。
- 文档改动运行 `git diff --check`。

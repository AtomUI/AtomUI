# AdornerLayer 实现原理

## 实现定位

桌面主题负责键盘焦点外观。共享控件包负责作用域装饰的挂载与布局。两条路径复用同一套视觉层级。

## 源码文件结构

- `AtomUI.Desktop.Controls/AdornerLayer` 包含默认焦点模板、绘制部件、托管焦点框与 Token。
- `AtomUI.Controls/Primitives/VisualLayers` 包含图层、滚动宿主与层级规则。
- 三个桌面设计语言取值包各自提供 `AdornerLayerTokenRule`。

## 核心类职责

`ScopeAwareAdornerLayer` 为内容选择图层并跟踪目标。`ContentPresentationLayer` 和
`TopLevelPresentationLayer` 复用布局逻辑并保持各自的层级。焦点模板创建的 `FocusOutlineAdorner`
只负责当前目标的描边。`ManagedFocusOutline` 把活动项映射到目标所在视觉根的默认焦点模板。

## 状态与数据流

目标的 `Adorner` 表示期望显示的控件。挂载时在装饰上设置 `AdornedElement`，再设置逻辑父级并加入图层。
属性回调可能同步换值，进入下一步前要核对当前实例。直接管理 `Children` 时，旧子项退出后停止跟踪，
新子项按自己的目标建立跟踪。没有目标的子项使用 Canvas 布局。

## 组合结构模型

```text
AdornerLayer
└─ DefaultFocusAdorner → FocusAdornerTemplate → FocusOutlineAdorner

LayeredScrollContentPresenter
├─ 内容或数据模板生成的 Child
└─ 按需创建的 Panel
   ├─ ScopeAwareAdornerLayer
   └─ ContentPresentationLayer（局部 Drawer）
```

| 节点 | 契约 | 用途 |
| --- | --- | --- |
| AdornerLayer 主题键 | template-stable | 提供可替换的默认焦点模板 |
| FocusOutlineAdorner | internal-observable | 绘制默认描边 |
| 滚动装饰面板 | internal-observable | 随内容定位，不改变内容测量与回收 |

## 生命周期与模板接入

目标离树时移除装饰，保留目标上的附加属性以便重挂。清空属性时还解除挂载事件。
焦点框换目标时解除旧形状观察，换配方或离树时释放对应的资源订阅。
移除焦点框前先清除 Avalonia 的目标引用，让图层在子项仍挂载时释放祖先跟踪。

## 交互与事件处理

键盘焦点与导航活动项分别触发原生和托管焦点路径。内外描边的切换只请求重绘。
装饰面板无背景，焦点框不命中。交互式抽屉和遮罩仍按实际视觉顺序参与命中。

## 内部算法与关键流程

从目标向上选择适用的滚动或表面宿主。复用内容覆盖层时限定为确切类型，避免把水印挂到呈现层。
内置滚动呈现器保留原始 Child。物理滚动使用负偏移定位面板，逻辑滚动由内容自身定位已实现的子项。
自定义普通滚动呈现器需要包装模板时，包装函数捕获原模板，每次物化使用独立的图层。

目标的局部边界按目标到图层的变换得到轴对齐包围盒。目标与图层共同祖先之上的移动相互抵消。
仅位置变化时重新排列，尺寸变化时重新测量。图层把位置交给布局，裁剪使用可释放的属性值。
默认焦点框单独计算圆角、描边中心线和祖先裁剪，避免目标自己的裁剪切掉外描边。

## 资源、性能与 AOT 边界

只有稳定宿主缓存图层，复用时核对父级。临时内容面板随内容一起退出。
资源按作用域成组读取。向视觉层管理器添加图层仍通过 `LayerLadder` 和现有固定成员适配器。

## 维护不变量

同一作用域的内容覆盖与呈现层独立。滚动范围由内容决定。装饰不借用调用方的裁剪几何作可写缓存，
也不改写调用方的渲染变换。焦点模板不改变键盘焦点归属。

## 测试与验证

覆盖带偏移的滚动内容、数据模板替换、祖先单独移动、RTL、层内替换、回调重入、跨根重挂与资源回收。
焦点同时检查真实颜色、线宽、间距和像素位置。不同语言的预期见 [Token 设计](token.md)。

# DeferredContentControl 桌面版架构设计

## 1. 控件定位

`AtomUI.Controls.DeferredContentControl` 为一个开销较大的子控件选择首次创建时机。适合长页面中的代码查看器、图表等。它只管理一个模板根，长列表仍需使用虚拟化容器控制实例总数。

## 2. 设计语言

Ant Design、PrimeNG 和 shadcn 共用相同的布局和加载条件。宿主本身没有背景、边框和加载动画。外层页面负责占位，子控件沿用所在区域的样式和资源。

## 3. API 与契约模型

| 属性 | 默认值 | 用途 |
| --- | --- | --- |
| `ContentTemplate` | `null` | 每次构建返回新的、尚未挂载的 `Control`。清空或替换模板会释放旧实例 |
| `LoadMode` | `OnViewport` | 选择缺失内容的加载条件。变更时复用已创建的内容 |
| `Retention` | `WhileAttached` | 选择何时释放实例 |
| `Content` | `null` | 只读的当前模板根，可供占位控件绑定 |

## 4. 行为与状态模型

`Immediate` 挂载时同步构建。`OnVisible` 等待自身和视觉祖先均可见。`OnViewport` 还要求与有效视口相交。后两种模式在 UI 线程按后台优先级安排一次构建，等待期间条件失效会取消任务。

| 保留策略 | 滚出视口 | 隐藏自身或祖先 | 脱离视觉树 |
| --- | --- | --- | --- |
| `WhileAttached` | 保留 | 保留 | 释放 |
| `WhileVisible` | 保留 | 释放 | 释放 |
| `UntilTemplateChanges` | 保留 | 保留 | 保留 |

`WhileVisible` 与 `Immediate` 组合时，隐藏期间不会创建内容，恢复可见时同步构建。需要跨挂载保留时，使用方应在最终退出时清空模板，以便确定性释放资源。

## 5. 视觉与主题模型

使用 `Height`、`MinHeight` 或外层布局预留空间，避免实例化时滚动范围突变。宿主没有专属 Token 或模板部件。骨架层可直接观察 `Content`。

```xml
<Grid Height="240">
    <atom:Skeleton IsLoading="True"
                   IsVisible="{Binding #Preview.Content, Converter={x:Static ObjectConverters.IsNull}}" />
    <atom:DeferredContentControl Name="Preview" LoadMode="OnViewport">
        <atom:DeferredContentControl.ContentTemplate>
            <Template>
                <atom:Button Content="Preview" />
            </Template>
        </atom:DeferredContentControl.ContentTemplate>
    </atom:DeferredContentControl>
</Grid>
```

## 6. 控件家族或集成关系

模板根继承宿主的数据上下文。切换数据时优先通过绑定更新当前实例。示例见 [Gallery 源码卡片](../../../../../controlgallery/AtomUIGallery/Workspace/Views/ExampleSource.axaml)。

## 7. 兼容性不变量

创建前 `Content` 为 `null`。切换模式不会重建仍满足保留策略的实例。模板根实现 `IDisposable` 时由宿主在移除后调用一次。数据上下文和调用方提供的服务仍由各自的所有者管理。

## 8. 视口边界

显式为零的尺寸不触发视口加载。自动尺寸在内容尚未创建时可以为零，此时检查该轴原点是否位于视口内。只接触视口远端边界不算进入。

## 9. 文档导航与验证策略

参见[实现原理](implementation.md)和[变更记录](changelog.md)。验证时覆盖屏外等待、滚入、隐藏祖先、模板替换、脱树和重挂，分别检查创建次数、实例身份和释放次数。

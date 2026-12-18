# Result 桌面版架构设计

## 1. 控件定位

`Result` 在页面中展示操作结果、等待处理的请求或 HTTP 错误。调用方提供状态、文案、可选操作和详情，
并负责实际的业务处理。

| 包 | 命名空间 | AXAML |
| --- | --- | --- |
| `AtomUI.Desktop.Controls` | `AtomUI.Desktop.Controls` | `xmlns:atom="https://atomui.net"` |

## 2. 设计语言

Ant Design、PrimeNG 和 Shadcn 共用一个模板。状态图像位于顶部，下面依次是标题、副标题、操作和正文。
标题和说明居中换行，正文使用独立的填充背景。每套设计语言从当前作用域取字体、状态色和间距。
亮暗、风格和密度切换不改变操作、状态或用户内容。

## 3. API 与契约模型

| 用途 | 入口 | 约定 |
| --- | --- | --- |
| 状态 | `Status`、`Icon` | 默认 `Info`。普通状态下 `Icon=null` 使用默认图标，异常状态固定显示插画。 |
| 标题 | `Header`、`HeaderTemplate`、`HeaderFontSize` | 标题字号默认取主题值。 |
| 说明 | `SubHeader`、`SubHeaderTemplate`、`SubHeaderFontSize` | 独立控制副标题内容和字号。 |
| 图片模板 | `StatusImageTemplate` | 接收当前 `ResultStatus`，返回独立视觉对象。可通过样式、绑定和动态资源指定。 |
| 操作 | `Extra`、`ExtraTemplate` | 操作区域横向铺满，内部居中。按钮组自行安排间距。 |
| 正文 | `Content`、`ContentTemplate` | 继承 `ContentControl`，承载详情或纠错信息。 |
| 外框 | `Padding`、`Background`、`BorderBrush`、`BorderThickness`、`CornerRadius`、`StrokeDashArray` | 虚线数组为空时使用实线。 |

四个内容属性默认为 `null`。空值隐藏对应区域及其间距。可以传入字符串、控件或搭配数据模板的对象。
同一个控件实例只能由一个父级承载。

`PART_StatusIconPresenter`（`ContentPresenter`）和 `PART_ErrorCodeImage`（`Svg`）是默认模板的两个图像部件。
应用样式通过 [Semantic Part](semantic-part.md) 定制。

## 4. 行为与状态模型

| `ResultStatus` | 默认图像 | 颜色来源 |
| --- | --- | --- |
| `Info` | 感叹号圆标 | `ResultInfoIconColor` |
| `Success` | 对勾圆标 | `ResultSuccessIconColor` |
| `Warning` | 警告三角 | `ResultWarningIconColor` |
| `Error` | 叉号圆标 | `ResultErrorIconColor` |
| `Waiting` | 时钟 | `ResultSuccessIconColor` |
| `ErrorCode403`、`ErrorCode404`、`ErrorCode500` | 权限不足、页面不存在、服务器错误插画 | 插画自带配色 |

普通状态的 `Icon` 接受任意内容，优先级最高。未指定图标或处于 HTTP 错误状态时，依次使用
`StatusImageTemplate`、当前作用域的 `AtomUI.Result.{状态名}.ImageTemplate` 动态资源、内置图形。
三套设计语言为上表八种状态共用默认模板，普通图标的尺寸与颜色由各自的 Token 决定。
实例设为 `null` 可屏蔽样式模板，清除本地值后恢复样式。模板不匹配或返回空时继续查找，
模板生成的内容自行决定布局和配色。页面可按状态覆盖，例如为等待状态设置独立指示器。

```xml
<DataTemplate x:Key="AtomUI.Result.Waiting.ImageTemplate" x:DataType="x:Object">
    <atom:SpinIndicator SizeType="Large" />
</DataTemplate>
```

切入异常状态会释放原图标的呈现关系，
保留调用方设置的 `Icon`。返回普通状态时读取最新值。脱离视觉树期间也可以修改状态和内容。

`Waiting` 表示业务结果待定。调用方在业务完成后设置新状态。Result 没有专属事件、轮询、动画或焦点操作。
操作区根据有效内容高度保留间距。无模板的空白文本、隐藏按钮、空面板和返回空的模板都不占位。
`Extra` 为空时，显式 `ExtraTemplate` 仍可生成操作按钮。透明度为零的可见按钮继续占位。
`Extra` 和 `Content` 中的交互控件保留自身的命令、键盘和指针行为。

## 5. 视觉与主题模型

主题提供标题字号和行高比例。显式设置字号后，行高随字号重新计算。清除本地值会恢复当前主题默认值。
普通图标的尺寸与状态色允许通过图标本地值及样式触发器覆盖。Result 没有独立的 `SizeType` 属性，
紧凑密度通过有效 Token 影响尺寸和间距。具体映射见 [Token 设计](token.md)。

## 6. 控件家族或集成关系

`AtomUI.Controls.Commons.AbstractResult` 声明共享属性和状态投影。`AtomUI.Desktop.Controls.Result` 负责桌面图标样式。
业务控件和操作按钮沿用各自的主题。Gallery 通过延迟加载的示例卡片展示八种状态、自定义图标和语义样式。

## 7. 兼容性不变量

- `Status` 决定显示图标还是插画，模板不反向写入 `Status` 和 `Icon`。
- 切换状态时两个图像部件保持身份，只有当前部件持有呈现内容。更换模板后读取当前属性。
- 主题、密度或局部 Token 变化不覆盖显式字号、图标本地值或用户内容。

## 8. Semantic Part

`root` 表示 Result 本身。`icon` 覆盖两个图像部件。`title`、`subTitle`、`extra`、`body` 对应四个内容区域。
详见 [生成样式和选择器](semantic-part.md)。

## 9. 文档导航与验证策略

- [实现原理](implementation.md) 说明图像切换、模板复用、行高与资源释放。
- [变更记录](changelog.md) 记录布局变化和迁移方式。
- [Gallery 示例](../../../../../controlgallery/AtomUIGallery/ShowCases/Feedback/Result/Views/ResultShowCase.axaml) 展示实际用法。

验证时在三套设计语言中分别切换明暗和密度，检查八种状态、内容为空、窄宽换行、按钮焦点、局部资源覆盖与清除。
在同一实例上验证脱离重挂与重套模板，分别检查最终图像、语义样式和旧对象回收。

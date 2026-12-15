# Empty Token 设计

## 1. 定位

`EmptyToken` 定义三档插画高度、两组描述外距和页脚外距。作用域由 `EmptyTokens.Identity` 标识。
图片内容与可见性属于[控件状态](overview.md)。通用规则见[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

下表中 H 表示当前设计语言和密度的 `ControlHeightLG`，高度单位为 DIP。

| Token | 使用位置 | Ant Design | PrimeNG 与 Shadcn |
| --- | --- | --- | --- |
| `EmptyImgHeight` | Large 的 SVG 和自定义内容区域 | 2.5 × H | 2.5 × H |
| `EmptyImgHeightMD` | Middle 的图片区域 | H | 1.85 × H |
| `EmptyImgHeightSM` | Small 的图片区域 | 0.875 × H | 0.875 × H |
| `DescriptionMargin` | Large 有图时的描述上边距 | `UniformlyMarginXS` | `UniformlyMarginSM` |
| `DescriptionMarginSM` | Middle 与 Small 有图时的描述上边距 | `UniformlyMarginXS` | `UniformlyMarginXS` |
| `FooterMargin` | 页脚上边距 | `UniformlyMargin` | `UniformlyMargin` |

三个外距均为 `Thickness`，默认只有上侧非零。两组描述外距可独立覆盖，也可通过[语义样式](semantic-part.md)定制当前实例。

## 3. 控件专项模型中的 Token 使用

模板按尺寸选择高度和外距。无图片时默认描述外距归零。描述前景使用 `ColorTextDescription`。
预设插画通过一组 `OwnerTokenSet` 读取 Empty 作用域的有效全局 Token。

| 配色输入 | Token | 用途 |
| --- | --- | --- |
| `BorderColor` | `ColorFill` | 两种预设的主要轮廓 |
| `BorderColorSecondary` | `ColorBorderSecondary` | Default 的次级色 |
| `ShadowColor` | `ColorFillTertiary` | Default 的填充和 Simple 的阴影 |
| `ContentColor` | `ColorFillQuaternary` | Simple 的填充 |
| `BgColor` | `ColorBgElevated` | 透明色合成背景 |

Shadcn 的 Empty 规则在控件作用域内使用前景与背景合成多档填充，保持轮廓、填充和阴影的层次。
自定义图片不订阅预设配色。资源暂缺与恢复见[图片计算与结果提交](implementation.md#81-图片计算与结果提交)。

## 4. 控件家族影响

列表、树、级联选择和下拉框使用 Small，DataGrid 使用 Middle。Gallery 展示三档尺寸、文件 SVG 和自定义内容。
局部配置只改变对应作用域的 Empty，不应改变外部实例或宿主背景。

## 5. 兼容性要求

三种设计语言提供同一组 Token。修改映射时同步核对尺寸、主题覆盖、清除覆盖后的回退和宿主空态。
迁移说明见[变更记录](changelog.md)。

## 6. 验证策略

在挂树的 Empty 上切换样式、密度和明暗，分别核对两种预设的尺寸与配色。对六个专属 Token 和六个直接消费的全局
Token 逐项设置控件级覆盖，按实际使用该值的图片或文本检查渲染变化，并验证清除后恢复原有画面。

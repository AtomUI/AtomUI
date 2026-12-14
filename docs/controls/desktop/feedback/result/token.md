# Result Token 设计

## 1. 定位

`ResultToken` 为桌面 Result 定义 15 个专属 Token。三套设计语言的 `ResultTokenRule` 使用所在作用域的
有效全局值推导默认值。通用规则见 [Control Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 区域 | 专属 Token | 默认值与使用条件 |
| --- | --- | --- |
| 外框 | `FramePadding` | 左右为 `UniformlyPaddingXL`，上下为 `2 × UniformlyPaddingLG`。通过 `Padding` 传给外框。 |
| 图像 | `StatusImageMargin` | 普通图标和异常插画共用下距 `UniformlyPaddingLG`。 |
| 普通图标 | `StatusIconSize` | `3 × FontSizeHeading3`，同时设置宽高。 |
| 普通图标颜色 | `ResultInfoIconColor`、`ResultSuccessIconColor`、`ResultWarningIconColor`、`ResultErrorIconColor` | 对应信息、成功、警告、错误色。等待与成功共用颜色。 |
| 异常插画 | `ImageWidth`、`ImageHeight` | 默认 250 × 295 DIP，应用于 403、404、500。 |
| 标题 | `HeaderFontSize`、`HeaderMargin` | 字号取 `FontSizeHeading3`，上下间距取 `UniformlyMarginXS`。 |
| 副标题 | `SubHeaderFontSize` | 字号取 `FontSize`。 |
| 操作 | `ExtraMargin` | 非空操作区上距为 `UniformlyPaddingLG`。 |
| 正文 | `ContentMargin`、`ContentPadding` | 上距为 `UniformlyPaddingLG`，内边距左右为 `2.5 × UniformlyPadding`，上下为 `UniformlyPaddingLG`。 |

## 3. 控件专项模型中的 Token 使用

标题和副标题分别使用 `ColorTextHeading`、`ColorTextDescription`，正文使用 `ColorFillAlter`。
两个相对行高来自 `RelativeLineHeightHeading3` 和 `RelativeLineHeight`。传入实例字号后仍使用当前作用域的比例。
图标尺寸取设计字号，与显式设置的标题字号相互独立。

控件主题负责静态节点和排版。普通图标由内容呈现器创建，桌面层只在实际需要时读取图标尺寸和当前状态色。
切换到插画后释放这两项资源的订阅。机制见[实现原理](implementation.md)。

## 4. 控件家族影响

Ant Design、PrimeNG（Aura、Lara、Nora）和 Shadcn 的八种内置风格使用相同的槽位和公式。
字体、颜色、间距随实际风格、明暗和密度变化。嵌套按钮的视觉值由其自己的 Token 提供。

## 5. 兼容性要求

`Padding`、`HeaderFontSize` 和 `SubHeaderFontSize` 支持实例覆盖和清除。图标的本地值和样式触发器优先于
Result 提供的模板值。通过 [Semantic Part Style](semantic-part.md) 覆盖单个区域时，其他区域仍按其原始来源取值。

## 6. 验证策略

逐项扰动专属 Token 和直接消费的全局 Token，检查对应状态的实际图像、排版和间距变化。
用同一自定义图标切换状态，核对颜色、宽高变更次数与清除覆盖后的回落。分别验证普通、紧凑和深浅主题下的取值。

## 7. 有效 Token 与作用域边界

局部配置写入 `ResultTokens.Identity`。标题及副标题颜色和行高、正文底色读取 Result 自己的有效全局值。
控件离开作用域并重新挂接后，图标尺寸和颜色取新作用域的值。预设值调整见[变更记录](changelog.md)。

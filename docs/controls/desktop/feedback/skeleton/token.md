# Skeleton Token 设计

## 1. 定位

`SkeletonToken` 以 `AbstractSkeletonToken` 为共享基础，为组合骨架、文本行和独立元素提供配色及布局参数。
实例属性决定内容与播放状态。通用分层见 [控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。

## 2. Token 分类

| 视觉职责 | Token | 实际用途 |
| --- | --- | --- |
| 填充与微光 | `GradientFromColor`、`GradientToColor`、`LoadingMotionDuration` | 静态底色、移动高光和单次扫过的周期 |
| 自定义模板渐变 | `LoadingBackgroundStart`、`LoadingBackgroundMiddle`、`LoadingBackgroundEnd` | 各自独立的起点、中点和终点画刷 |
| 标题与段落 | `TitleHeight`、`ParagraphLineHeight`、`BlockRadius`、`ParagraphLineRoundCornerRadius` | 两种行高、普通块圆角、圆头段落行的半径 |
| 组合间距 | `AvatarMarginRight`、`ParagraphMarginTop` | 头像与文字的间距、标题下方的段落间距 |
| 图片占位 | `ImageColor`、`ImageSize`、`ImageContainerSize`、`ImageContainerMaxSize` | 图标画刷和边长、容器默认尺寸及最大尺寸 |

## 3. 控件专项模型中的 Token 使用

| 设计语言 | 微光配色 | 默认周期 |
| --- | --- | --- |
| Ant Design | 底色取 `ColorFillContent`，高光取 `ColorFill` | 1.4 秒 |
| PrimeNG | 浅色取 Surface 200，Nora 取 Surface 300，叠加 40% 白色形成高光。深色以 6% 白色为底，Nora 为 10%，再叠加 4% 白色 | 1.2 秒 |
| Shadcn | 底色取 `ColorFillContent`。当 `ColorFill` 与底色相同，以 20% `MutedForeground` 在底色上合成亮带，否则使用 `ColorFill` | 1.4 秒 |

自定义模板可以通过 `Background="{atom:SkeletonTokenResource LoadingBackgroundMiddle}"` 引用中间画刷。
C# 可在同一作用域设置 `scope.Resources[SkeletonTokenKey.LoadingBackgroundMiddle] = brush;`，
调用 `scope.Resources.Remove(SkeletonTokenKey.LoadingBackgroundMiddle)` 恢复当前主题的值。
起点和终点各有独立的键。内置微光直接使用下面的配色与周期，覆盖模板画刷不会改变内置动画。

运行中的微光读取当前主题作用域中生效的颜色。显式覆盖 `GradientToColor` 时，语言规则尊重该值，
即使它与底色相同。配置颜色时要在实际容器背景上验证透明度合成后的效果。

标题和段落行高默认各为控件高度的一半。段落圆头半径默认取有效段落行高的一半。
标题圆头由自身内容盒裁定，允许单独加高标题。段落行间距取 `SkeletonParagraph` 的 `ControlHeightXS`。
仅在显示标题时应用段落上边距。

## 4. 控件家族影响

`SkeletonAvatar`、`SkeletonButton`、`SkeletonInput` 按各自身份读取尺寸和圆角资源。
`SkeletonImage` 和 `SkeletonNode` 共享容器尺寸约束，后者的自定义内容不使用图片图标颜色和大小。
默认图标边长是控件高度的 1.5 倍，容器边长和上限分别是该基准的 2 倍和 4 倍。

## 5. 兼容性要求

保持组合骨架的 Token owner 透明性。真实内容使用所属宿主资源，骨架自身的颜色和周期由骨架主题提供。
局部设置单个属性时，其他值继续随当前主题变化。微光期间只临时覆盖块背景，停止后还原。

## 6. 验证策略

分别改变标题高度、段落行高、间距、圆角、图片颜色与大小，检查实际元素及像素。
动态切换主题时核对高光和底色，覆盖时长后读取当前合成场景的周期。移除局部配置后检查宿主与兄弟元素。
另见 [架构设计](overview.md)、[实现原理](implementation.md) 和 [变更记录](changelog.md)。

# Rate Token 设计

## 1. 定位

`RateToken` 的作用域为 `Rate`。六个专属 Token 定义整行星项的尺寸、颜色和缩放。
通用规则见[控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)，
评分语义见[架构设计](overview.md)，视觉结构见[实现原理](implementation.md)，历史见[变更记录](changelog.md)。

## 2. Token 分类

| Token | 用途 |
| --- | --- |
| `StarSizeSM`、`StarSize`、`StarSizeLG` | Small、Middle、Large 三档的单颗星宽高，单位为 DIP |
| `StarColor` | 选中部分及当前键盘焦点虚线 |
| `StarBg` | 星项底色，在空星和半星未选侧可见 |
| `StarHoverScale` | 指针或键盘标记下的缩放倍数。1 表示保持当前大小 |

## 3. 控件专项模型中的 Token 使用

`RateTheme` 将颜色映射到可覆盖的 `StarColor` 和 `StarBgColor` 画刷，并把缩放值交给宿主。
`RateItemsControlTheme` 按 `SizeType` 选择星项尺寸。宿主按尺寸创建两份共享字形，
`RateItemTheme` 使用最终排列盒裁剪半星。星间距和焦点框线宽分别来自 Rate 作用域的
`SpacingXS` 和 `BorderThickness`。动效开关和过渡时间分别使用 `EnableMotion` 和 `StateTransitionDuration`。

## 4. 控件家族影响

| 设计语言 | 尺寸与缩放 | 颜色 |
| --- | --- | --- |
| AntDesign | 各档控件高度 × 0.625，缩放 1.2 | 黄色调色板第六色与 `ColorFillContent` |
| PrimeNG | Aura、Nora 中档 16，Lara 中档 18，小档与大档分别乘 0.8 和 1.2。缩放 1 | Nora 使用 `ColorText`，其余使用 `ColorPrimary`。底色为 `ColorTextSecondary` |
| Shadcn | 由各样式对应档位的控件高度 × 0.625，缩放 1.2 | 当前调色板黄色第六色与 `ColorFillContent` |

## 5. 兼容性要求

三份主题共用 Rate 的 Token 身份。实例画刷覆盖主题默认值，清除后回落当前作用域。
评分、预览与焦点位置独立于 Token。缩放改变时保留原有布局和评分。

## 6. 验证策略

逐样式切换浅色、深色和标准、紧凑密度，比较三档实际尺寸、选中及底色画刷、半星像素与悬停比例。
验证显式画刷恢复、关闭动效、焦点框跟随和移除、切换主题后重新打分，以及自定义图标和文字的显示。

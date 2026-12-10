# Upload Token 设计

本文档定义 Upload 相关控件 Token 的专属语义、分类、使用范围和兼容边界。控件 Token 的通用分层、命名、计算、Theme Variables 边界和预设色规则见 [AtomUI 控件 Token 设计规范](../../../../engineering/development/control-token-guidelines.md)。Upload 整体架构见 [Upload 桌面版架构设计](overview.md)，内部实现原理见 [Upload 桌面版实现原理](implementation.md)，设计和契约变化记录见 [Upload Changelog](changelog.md)。

## 1. 定位

Upload Token 只表达组件级视觉变量：条目、触发卡片和拖放区的尺寸、间距，以及 Text 条目的动作图标颜色、悬停底色和预览链接颜色。Token 不承载文件状态、上传进度、准入结果、列表可见性或 Form 错误；这些由 `UploadFile` 的状态、条目容器伪类和 `DataValidationErrors` 表达。

Token scope：

- `UploadToken`，scope id 为 `Upload`，源码位于 `src/AtomUI.Desktop.Controls/Upload/UploadToken.cs`，共 17 个 Token。
- 三套设计语言各有一条 `UploadTokenRule`：`src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.Themes.AntDesign/Upload/UploadTokenRule.cs`、`src/DesignLanguages/PrimeNG/AtomUI.Desktop.Controls.Themes.PrimeNG/Upload/UploadTokenRule.cs`、`src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Upload/UploadTokenRule.cs`。

## 2. Token 分类

| 分类 | Token | 语义 | 默认派生（AntDesign） | 消费位置 |
| --- | --- | --- | --- | --- |
| Text 条目布局 | `TextListItemMargin` | Text 条目头部外边距 | `(0, MarginXS, 0, 0)` | `UploadListItemTheme.axaml` Text 条目 |
| | `TextListItemPadding` | Text 条目头部内边距，为图标和动作区留出水平空间 | `(PaddingXS, PaddingXXS)` | 同上 |
| | `TextListNamePadding` | 文件名与状态文本的水平内边距 | `(PaddingXS, 0)` | 同上 |
| | `TextListProgressPadding` | 进度线的内边距，与文件名左侧对齐 | 左 = `TextListItemPadding.Left + FontSize + TextListNamePadding.Left`，右 = `TextListItemPadding.Right` | 同上 |
| | `TextListProgressLineHeight` | 进度线厚度 | `2` | 同上（`ProgressBar.IndicatorThickness`） |
| 动作颜色 | `ActionsColor` | Text 条目动作按钮图标颜色；失败与拒绝的条目改用错误色 | `ColorIcon` | 同上 |
| Text 条目颜色 | `TextListItemHoverBg` | 指针悬停时 Text 条目头部的底色，比常态底色 `ColorFillSecondary` 强一级 | `ColorFill` | 同上（`:pointerover` 的 `UploadItemFrame`，保留底色过渡） |
| | `TextListLinkColor` | 可预览文件名（预览链接）的颜色 | `ColorLink`（为空时 `ColorInfo`），只调亮度至在常态与悬停头部底色上均达 4.5∶1 | 同上（`ShowPreview=True` 的 `UploadItemFileName`） |
| | `TextListLinkHoverColor` | 指针悬停在预览链接上时的颜色 | `ColorLinkHover`，同上调整 | 同上（`:pointerover`） |
| | `TextListLinkActiveColor` | 按下预览链接时的颜色 | `ColorLinkActive`，同上调整 | 同上（`:pressed`） |
| Picture 条目尺寸 | `PictureListPreviewerSize` | Picture 条目内容行高度与图片缩略图尺寸 | `SizeXXL` | `UploadListItemTheme.axaml` Picture 条目 |
| | `PictureListItemMargin` | Picture 条目外边距，左右各预留一个 `LineWidth`，使外框远离滚动裁剪边界 | `(LineWidth, MarginXS, LineWidth, 0)` | 同上 |
| | `UploadThumbnailSize` | Picture 条目与图片墙卡片中文件图标、等待图标和加载图标的尺寸 | `FontSizeHeading2` | `UploadListItemTheme.axaml` Picture 与图片墙条目 |
| 图片墙尺寸 | `PictureCardSize` | PictureCard / PictureCircle 条目与触发卡片的宽高 | `ControlHeightLG × 2.55` | `UploadTriggerTheme.axaml`（触发卡片）、`UploadListItemTheme.axaml` 卡片条目外框 |
| 拖放区 | `DragIconSize` | 默认拖放区图标尺寸 | `FontSizeHeading3 × 2` | `UploadDefaultDropAreaTheme.axaml` |
| | `DragIconMargin` | 默认拖放区图标外边距 | `(0, 0, 0, Margin)` | 同上 |
| | `DragHeaderMargin` | 默认拖放区主标题外边距 | `(0, 0, 0, MarginXXS)` | 同上 |

全部 17 个 Token 均有主题引用。

## 3. 控件专项模型中的 Token 使用

- `Controls[Upload].Tokens` 覆盖 Text、Picture、图片墙条目与拖放区的有效全局 Token。`UploadTrigger`、`UploadDropZone`、`UploadDefaultDropArea` 为 Token owner 透明部件，过渡时长跟随 Upload。
- 条目容器 `UploadListItem` 的默认内容主题按 `ListType` 选择，Token 只在这些主题中消费；`ItemTemplate` 替换内容后，自定义模板自行决定是否引用 Upload Token。
- 条目状态视觉由容器伪类（`:ready`、`:queued`、`:uploading`、`:succeeded`、`:failed`、`:cancelled`、`:rejected`）在主题中选择全局颜色 Token，不展开为控件 Token：
  - 失败、拒绝与取消条目的文字（文件名、`Rejected` 状态文字及图片墙中继承前景的文字）用文字意图 `ColorErrorText`，边框和图标用 `ColorError`。三条规则在 Upload 视图中把 `ColorErrorText` 再按常态与悬停头部底色只调亮度（见下），使失败行悬停时仍达 4.5∶1；该写入只对 Upload 生效。
  - Text 列表的文件名只有作为预览链接时（`ShowPreview`）取 `TextListLinkColor` 及其悬停、按下色，否则用 `ColorText`。
  - 头部底色的对比度计算：常态为 `ColorFillSecondary` 合成在 `ColorBgContainer` 上，悬停为 `TextListItemHoverBg` 合成在 `ColorBgContainer` 上；前景先对悬停底色、再对常态底色调用 `ColorContrast.FitForeground`（向黑或白混合，色相不变），已达标的颜色保持不变。
  - `Ready`/`Queued` 状态文字：Text 行底色（`ColorFillSecondary`）上用 `ColorText`，因为 `ColorTextSecondary`、`ColorTextTertiary`、`ColorTextDescription` 在 PrimeNG 与 Shadcn 的部分预设中低于 4.5∶1；Picture 列表与图片墙用 `ColorTextSecondary`。
  - 进度与加载图标用 `ColorPrimary`。
- Text 条目行内容高度与动作按钮宽度取全局 `RelativeLineHeight` × 条目字号（与基线相同），不再取 `FontHeight`。
- 内嵌的 `ProgressBar`、`IconButton`、`HyperLinkTextBlock` 和 `AsyncImage` 保留自己的 Token identity；Upload 模板显式提供的进度颜色与厚度、动作图标颜色与尺寸由 Upload 决定。
- `PictureCircle` 的圆形圆角由 `UploadThumbnailCornerRadiusConverter` 按控件尺寸计算，PictureCard 内容框的内层圆角由外框圆角（全局 `BorderRadiusLG`）减去内容框外边距与边框得出，`PictureCircle` 文字区的宽度由 `UploadPictureStackPanel` 按圆在各段文字高度处的弦长计算，都不是 Token。
- 图片墙的卡片间距与行距使用全局 `SpacingXS`（`UploadPictureWrapPanel.ItemSpacing`/`LineSpacing`），卡片遮罩使用全局 `ColorBgMask` 与 `ColorTextLightSolid`。
- 根模板触发区与列表之间的间距、条目内部间距使用全局 `SpacingXS`/`SpacingXXS`，不新增控件 Token。

设计语言差异：

- AntDesign：上表派生公式。`TextListItemHoverBg` 为 `ColorFill`（浅色 15% 黑，深色 18% 白；常态为 6% / 12%）。
- PrimeNG：公式与 AntDesign 相同，`ColorFill` 是 surface 刻度上比 `ColorFillSecondary` 强一级的色阶（浅色 300 对 200，深色 600 对 700）；另以 `PrimeNGUploadTokens.EvaluateGlobal` 覆盖控件级全局 Token `BorderRadiusLG`、`ColorFillAlter`、`ColorBorder`（由触发卡片和 Picture 条目的边框、背景、圆角读取），`EvaluateOwn` 不写入 Upload Token。
- Shadcn：沿用 AntDesign 公式，没有自己的 Upload 取值；只有 `TextListItemHoverBg` 不同：shadcn 的 secondary 没有更强一级的表面（accent、muted 与它取同一色阶），因此取 `ColorText` 以 10% 合成在 `ColorFillSecondary` 上，即其不透明度修饰写法。

三条规则都把控件级全局 `ColorTextLightSolid` 设为 `ColorWhite`。

## 4. 控件家族影响

调整 Upload Token 时必须评估：

- `Upload` 根模板与 `UploadList` 的四种条目主题（Text、Picture、PictureCard、PictureCircle）。
- `UploadTrigger` 的图片墙卡片形态。
- `UploadDefaultDropArea` 的默认拖放视觉。
- `UploadThumbnail` 的图标与图片尺寸（由条目主题以 Token 赋值）。
- Gallery Upload 页面的示例与源码片段，以及 Form 页面中的 Upload 示例。
- Light/Dark 主题与三套设计语言。

## 5. 兼容性要求

- 不删除或重命名已生成的 TokenKind、TokenResource key 和 AXAML 引用；不再被任何主题引用的 Token 必须同时从 `UploadToken` 和三套 `UploadTokenRule` 中删除。
- 不把文件状态、交互状态或 `EffectiveXxx` 状态写成 Token。
- 不在 Token 中展开颜色、状态的组合矩阵；组合关系由主题 selector 表达。
- Token 默认值变更必须同步评估 Gallery 示例和截图可观察外观；默认四种列表与 DropArea 的渲染保持稳定。
- 引入新 Token 时同步 Token 类型、三套设计语言规则、生成资源、主题引用和本文档。

## 6. 验证策略

| 改动类型 | 验证要求 |
| --- | --- |
| Token 文档 | `git diff --check`，检查相对链接存在。 |
| Token 默认值 | 走查四种 `ListType` 与 DropArea 在 Light/Dark 和三套设计语言下的外观。 |
| Token 名称或数量 | 检查生成的 TokenResource key、`Themes/` 中的 `UploadTokenResource` 引用、三套 `UploadTokenRule` 和本文档；运行设计语言一致性测试。 |
| 主题映射 | 走查 hover、各文件状态、disabled 和 motion 视觉。 |

# Form Changelog

本文档记录 Form 控件级设计、API、主题契约、Token 和实现结构的变化。
它不替代仓库根目录 CHANGELOG.md，也不作为正式版本发布说明。

## 2026-12-24

- 表单项的可选文案和必填文案共用模板节点 `MarkText`，自定义必填和可选标记共用 `CustomMarkPresenter`。每个表单项少两个模板节点，显示不变。

## 2026-12-23

- 为表单字段关联标签及动态消息，保留应用自己的帮助说明。

## 2026-12-22

- Fixed
  - 修复自定义表单项高度小于主题高度时，标签占位把输入框向下推的问题。

## 2026-12-18

- `FormAssertValidator.Result` 直接指定 `Error`、`Warning` 或 `Success`，默认值为 `Error`。原先的 `IsAssertResult="True"` 改为 `Result="Success"`，失败警告改为 `Result="Warning"`。`IsWarningOnly` 由 `AbstractFormValidator` 提供，已移出 `IFormValidator`。
- 使用 `Form.ValidateScope` 和 `FormItem.IsValidatedWhenHidden` 代替重写 `IsHiddenItemValidationEnabled`。切换校验范围不会改变具名值项的提交值。
- `IsValueItem="False"` 可直接声明展示行，支持普通控件，跳过回填、重置、校验和标记。
- `Form.ItemSpacing` 统一指定当前布局的项间距。默认跟随主题，消息可以撑高预留行。
- `Form` 和 `FormItem` 改用 `IsLabelVisible`，迁移 `IsHideItemLabel` 时需反转布尔值。`Form.IsShowColon` 和 `Form.IsShowItemDeleteButton` 分别改为 `IsColonVisible` 和 `IsDeleteButtonVisible`。

## 2026-12-15

- `IsValueItem` 决定字段是否参与表单操作。无名值项的错误也会阻止提交。仅供展示的行使用 `FormActionsItem` 或显式设置 `IsValueItem="False"`。
- 提交、校验从排队开始即可取消。校验规则或先前已完成字段的错误变化会取消过期请求。装饰器内部的原生错误参与校验。
- 直接声明项不再因挂载重复发布值快照。隐藏标签同时隐藏标记和提示，切换宿主后按当前断点计算列宽。删除按钮和图标按需创建。

以下改动需要更新调用方并重新编译。

| 原用法 | 迁移方式 |
| --- | --- |
| `IFormValidator.WarningOnly`、`AbstractFormValidator.WarningOnly` | 改用 `IsWarningOnly`，同步自定义验证器实现和 AXAML 属性。 |
| `FormAssertValidator.AssertResult` | 改用 `IsAssertResult`。 |
| 重写 `AbstractForm.ShouldValidateHiddenItems` | 改为重写 `IsHiddenItemValidationEnabled`，默认仍跳过隐藏项。 |
| `FormItem.ChildrenSpacing` | 删除该赋值。该属性原来没有布局效果。字段间距由 `FormItemSpacing` 控制。 |
| 对 `Form.IsShowItemDeleteButton`、`Form.IsHideItemLabel`、`FormItem.IsHideItemLabel` 引用 `DirectProperty` | 改为 `StyledProperty<bool>`，普通属性赋值方式不变，支持 Style Setter。 |

## 2026-12-14

- 字段按标记模式绑定必填、可选文案和自定义模板，减少默认模式下隐藏标记的分配。

## 2026-12-10

- 移除字段、替换模板或内容、卸载表单时释放关联的绑定、反馈、旧消息和输入值。默认 Tooltip 图标按需创建。
- 批量写入与重置一次发布完整值快照。异步提交在参与字段变化或取消后停止发布结果，未返回的校验器不再持有已卸载表单。
- 无标签的具名字段参与有效性汇总，提交按钮保留业务的禁用设置。装饰器支持清空子控件，动态删除按钮响应最小项数变更。
- 桌面 Form 和 FormItem 继承共享层的值、校验属性和事件，桌面层负责布局与反馈呈现。

## 2026-11-10

- Theme：终端 Own 与实际 owner 对齐，共享计算不传播其他控件的覆盖；字段迁移与保留范围见 [Token 设计](token.md)。


- Theme
  - FormItem / FormItemDecorator 跟随 Form 的有效全局 Token；垂直标签启用 VerticalLabelPadding，并取消水平标签行的 control-height 最小高度。

## 2026-09-01

- Theme
  - 对齐上游 FormItem `Extra` 布局：`ExtraPresenter`（`extra`）从 `ContentFrame` 内与控件同行右对齐迁移到 `PART_ContentLayout` 中 help 区域下方（对应上游 `additional { explain, extra }` 顺序），与内容列对齐，不再挤压输入控件水平空间；默认主题补充说明文字色（`ColorTextDescription`）与 `ControlHeightSM` 最小高度，`Extra=null` 时 presenter 隐藏。
- Tests
  - `FormSemanticPartTests` 新增 Extra 几何位置契约测试（位于控件与 help 区域下方、与内容列对齐），模板静态 marker 文档顺序断言更新为 label → content → help → helpItem → extra（对齐上游 DOM 顺序）。

## 2026-08-31

- Semantic Part
  - Add Semantic Part descriptors for `FormItem`: `label`（`TextBlock#PART_Label`，`.semantic-label`，`ContractType` 为 `Avalonia.Controls.TextBlock`）、`content`（`ContentPresenter`，`.semantic-content`）、`extra`（`ExtraPresenter`，`.semantic-extra`）、`help`（`StackPanel#ExtraInfoLayout`，`.semantic-help`）与 `helpItem`（`.semantic-help-item`，`ContractType` 为 `Avalonia.Controls.TextBlock`，`Cardinality` 为 `Multiple` 且 `RuntimeCreated = true`，路由 `/template/ .semantic-help > .semantic-help-item`）。`root` 由生成器隐式提供。
  - `Form` 本身不注册任何 Part（无 `SemanticPart` 声明，也无隐式 `root`）；`FormItemDecorator`、`FormActionsItem`、`SubmitButton`、`ResetButton` 保持不变，避免与 `FormItem` 的 Part 集合产生歧义。
- Breaking API
  - 移除模板部件 `PART_ErrorMsg` 与 `ErrorMessageInlines` 样式属性。校验消息不再用 `Inline` 集合（`Run`/`LineBreak`）拼接，而是逐条消息创建带 `semantic-help-item` marker 的 `TextBlock` 节点，插入在 `Help` 文案之前，前景色跟随 error/warning 消息画刷；校验结果、消息画刷变化时统一重建，Reset 后清空。消息节点不进入逻辑树。
- Gallery
  - 将 Form ShowCase 从 `GalleryStickyTabsHost` 迁移到 `GalleryShowCaseHost`，新增语义部件预览页签：Username 项仅携带 Help 文案，Password 项进入两条 error 消息加 Extra 提示的失败状态（`LabelColInfo="8*"` / `WrapperColInfo="16*"`），与上游 Semantic DOM 示例逐项一致。
  - Examples 列表末尾新增与上游 style-class 示例对应的样式定制 ShowCaseItem（`SourceKey="form-semantic-part"`，文案不出现 “dom”）：两张 `LabelColInfo="4*"` / `WrapperColInfo="20*"` 卡片表单垂直堆叠、每张 `MaxWidth="800"` 水平铺满（等宽保证 label 列宽一致，Username / Email / Submit+reset），第二张为 `Filled` 变体并定制 `root` 描边（`#1677FF`）与 `label` 颜色；root 样式经 `/template/ Border#Frame` 落到 Form 模板根 Border，`label` / `content` 经 `.semantic-label` / `.semantic-content` 后代 selector 定制。
- Docs
  - 新增 [semantic-part.md](semantic-part.md) 作为 Form 家族 Semantic Part 契约的唯一完整来源；overview 增补 §8.5 语义模型与 LLMS 语义表；implementation 更新文件结构、模板 marker 映射表与逐条消息构建说明。

## 2026-08-23

- Architecture
  - Define Form as the bridge that writes Form-owned native errors to `DataValidationErrors` and relays warning/success/validating through `FormStatus`.
  - Align size, variant, feedback and validation propagation with the shared input-control architecture.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Form`.
  - Align generated output paths with `controls/form/index-cn.md` and `controls/form/semantic-cn.md`.

## 2026-06-23

- Docs
  - Add Form control documentation set with architecture overview, implementation notes, Token design and changelog.
  - Document Form layout, FormItem content contract, validation lifecycle, feedback model, submit/reset flow, SizeType forwarding and compatibility invariants.
  - Add Form to the Data Entry control documentation index.
- Token
  - Document FormToken categories for labels, required mark, colon margin, item spacing and vertical label layout.

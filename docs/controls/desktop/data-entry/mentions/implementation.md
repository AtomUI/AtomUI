# Mentions 桌面版实现原理

本文档描述 Mentions 桌面版的内部模板组合、触发符识别、候选弹层、同步/异步加载、过滤、候选插入、Form 和 Token 资源边界。共享输入分层见 [输入控件共享架构设计](../input-control-architecture-design.md)，公共设计与 API 契约见 [Mentions 桌面版架构设计](overview.md)，候选列表状态契约见 [候选列表统一交互设计](../select/candidate-interaction-design.md)，Token 语义见 [Mentions Token 设计](token.md)，变化记录见 [Mentions Changelog](changelog.md)。

Popup 接入边界：`Mentions` 负责业务状态和内容准备，internal Popup 负责实际显示。`PART_Popup` 在模板中通过 `TemplateBinding` 读取 `IsPopupPinnedOpen`。重套模板时宿主先解除旧事件订阅，再接入新弹层。普通外点、Escape、失焦和业务关闭在 pinned 状态下被拦截，detach、窗口销毁、跨 TopLevel 和无效锚点必须走生命周期关闭并释放 Popup host。完整状态机见 [Popup 钉住打开设计](../../other/popup/popup-pinned-open-design.md)。

## 1. 实现定位

`Mentions` 协调弹层、候选、表单和请求的生命周期。`MentionTextArea` 负责文本编辑和当前触发区间。输入框中的内容始终是普通字符串，候选及其显示模板只在列表中使用。

## 2. 源码职责

| 位置 | 责任 |
| --- | --- |
| `Mentions.cs` | 公开契约、模板接入、查询调度、过滤、提交、表单和弹层生命周期。 |
| `MentionTextArea.cs` | 从当前文本和光标计算 `MentionTrigger`，转换前缀坐标，借助 TextArea 编辑能力替换候选。 |
| `MentionOption.cs`、`DataLoad/`、`*EventArgs.cs` | 候选键、显示值、插入值、启用状态、异步结果和事件参数。 |
| `Themes/MentionsTheme.axaml`、`Themes/MentionTextAreaTheme.axaml` | 连接输入、加载指示器和候选列表，配置颜色、尺寸和空态。 |
| `Mentions.SemanticParts.cs`、`MentionsToken.cs` | 声明输入和弹层的[语义部件](semantic-part.md)，定义弹层[尺寸与文字颜色](token.md)。 |

## 3. 输入与编辑

`Value` 与 `PART_TextArea.Text` 双向绑定。初始化仅在 `Value` 为 null 时应用 `DefaultValue`。`IFormItemAware` 以同一值读取、清空和通知变更。原生校验错误、Form 反馈和显式状态通过输入框架统一呈现。

### 触发区间

`Mentions` 持有 `TriggerPrefix`、`Split` 和 `IsDropDownOpen`。`MentionTextArea` 在解析、插入和处理按键时通过当前宿主读取这些值。宿主接入新文本区或替换前缀、分隔符时重新计算触发区间。外观和文本值仍由 AXAML 绑定。

前缀起点和光标索引使用与编辑器一致的 UTF-16 偏移。光标变化、前缀集合替换、分隔符变化或光标之前的文本发生变化时，输入框向前搜索。空白、控制字符和分隔符构成边界。最先遇到的匹配末端优先，同一末端取最长前缀。匹配结果包含起点、完整前缀和查询词。没有匹配时结果为 null。

编辑器在插入时可先更新文本、再发布光标。如果旧光标之前的内容不变，第一次通知无需再扫描。只有当前触发信息改变才通知宿主。输入解析不访问文本布局，模板尚未提供 presenter 时也能计算区间。前缀或位置切换先触发 `CandidateTriggered`，允许处理程序按前缀换源。仅查询词变化会重新填充当前列表。

### 插入与撤销

候选提交前验证可编辑、列表已打开、查询已完成且候选可用。指针点击先通知 `OptionClicked`，键盘确认跳过这一步。两者均在 `MentionInserting` 中允许修改正文或取消。回调后重新确认候选可用、触发词和请求有效。仅完整写入后通知 `MentionInserted`。

取候选 `Value` 的文本，缺失时使用 `Header`。输入框记录一次撤销快照，选择前缀起点至光标的区间，通过编辑器输入路径写回。若右侧已存在分隔符，将它包含在本次替换中，使光标位于分隔符之后。左侧为行首、空白或相同分隔符时不再添加前导分隔符。其他前后文保持原样。

## 4. 查询与候选视图

每次查询先使旧请求失效。非零防抖复用打开期间的计时器，输入继续变化时重启等待。异步或防抖等待时清空可提交的旧视图，模板将列表切换为加载指示器。

- **本地源**。首次填充枚举 `OptionsSource` 并缓存快照。换源时释放旧弱订阅。增删、替换、移动和重置都使快照失效，关闭状态只失效，打开状态按当前查询刷新。
- **手动填充**。`Populating` 的事件参数就是本次请求的身份。处理程序用 `SetOptions` 提交同步只读列表或异步任务，首次提交生效。任务与加载器共用请求序号、取消和超时逻辑，控件负责切回 UI 线程。
- **远程加载**。`OptionsAsyncLoader` 存在时，`AsyncSearchLoadCoordinator` 为加载器提供取消与超时令牌，等待过程也响应令牌。旧请求即使忽略取消也不能发布结果。当前请求的失败或超时通过 `OptionsLoaded` 报告。回调可能关闭弹层或改变查询，因此返回后再次核对请求身份。成功结果只属于本次查询，保留原本地源和绑定。

仅在本地源上过滤。手动提交和加载器的结果直接按原顺序显示。空查询直接使用源快照。有查询时优先使用 `FilterValueSelector`，否则依次取 `Header`、`Value`、`Key`。默认匹配规则为 Contains。全部命中时复用快照，第一个不匹配项出现时才分配过滤列表。若原活动对象仍在结果内且可用，则保留该对象，否则选中首个可用项。全禁用或空结果不设置活动项。成功发布后 `Populated` 提供只读结果。

## 5. 弹层、键盘和几何

`IsDropDownOpen` 表示展开请求，`PART_Popup.IsOpen` 表示物理状态。打开和关闭前的可取消事件决定是否应用请求，拒绝时恢复原值。`:candidateopen` 跟随公开状态。实际打开时挂接祖先可见性和布局通知，开始查询。普通关闭遵守钉住状态。禁用、只读、隐藏、重套模板和卸载会结束不再有效的弹层生命周期。

前缀处的矩形来自文本 presenter 的布局。将其位置转换到 Mentions 坐标系后，横向偏移取矩形左边，向上展开取矩形顶边，向下展开取矩形底边相对控件实际底边的非正偏移。没有前缀时使用控件自身锚点。打开期间的布局变化会重新计算偏移，数值不变时不写入。候选行的最小高度与弹层限高共用 `OptionHeight`。

```text
MaxPopupHeight = OptionHeight × MaxVisibleOptions
               + PopupContentPadding.Top + PopupContentPadding.Bottom
```

输入框保留键盘焦点。列表打开时方向键和 Enter 交给 `CandidateList`，Escape 请求关闭，F4 切换开关。鼠标、触摸和键盘共用列表的有效候选与提交事件。列表关闭时编辑器保持多行文本导航能力。

## 6. 模板与资源生命周期

| 获取位置 | 释放或失效位置 |
| --- | --- |
| 应用模板时建立输入 owner、Popup 开关事件、列表提交与取消事件、禁用项解析器。 | 重套模板时断开旧引用、事件、输入穿透目标和列表数据，关闭旧宿主。 |
| 挂载时订阅窗口失活和集合变更。 | 卸载后释放两者并丢弃本地快照，换源时替换集合订阅。 |
| 打开后跟踪祖先可见性、输入位置和当前查询。 | 关闭或重套模板时解绑布局与祖先通知，取消请求，停止计时器，清空候选视图。 |
| 默认主题在首次展开、弹层测量前创建尺寸资源观察组 `OwnerTokenSet`。 | 关闭后复用并跟踪主题变化。禁用尺寸资源或卸载时释放，重新挂载后按需建立。 |

`PopupFrame`、`LoadingIndicator` 和 `PART_CandidateList` 由 AXAML 创建，模板负责可见性和空态属性。两种弹层宿主的阴影由 `Popup` 自身主题提供。列表主题根据尺寸设置默认空态边距，宿主通过匹配列表语义类的样式传入实例值。主题切换和用户覆盖均沿相同路径生效。运行时代码通过固定模板名称、强类型接口与事件协作，无需按字符串反射私有成员。

## 7. 验证边界

以真实输入与焦点路由核对查询顺序、键鼠和触摸提交、撤销及关闭。用可控制完成顺序的加载器检查乱序、超时、回调内换源和卸载。保留多行、限高、滚动与裁剪条件，核对指针命中和视口。逐个检查公开部件的专用样式、明暗与密度切换，验证旧控件与数据可回收。检查候选文本颜色时遵守[实例配色与对比度](../../../../architecture/systems/theming/instance-surface-contrast.md)。

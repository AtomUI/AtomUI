# 更新日志

AtomUI 的重要变更记录在此文件中。

`AtomUI` 遵循 Semantic Versioning 2.0.0。

英文版本见 [CHANGELOG.md](CHANGELOG.md)。

## 6.4.2

`2026-12-30`

📖 [Migration Guide](docs/releases/6.4.2-api-changes.md) · [中文迁移指南](docs/releases/6.4.2-api-changes.zh-CN.md)

- Breaking Changes
  - 五个自动生成的 `ControlPackageGroup_*` 类型已更名。请一并重新编译应用和扩展，使用裁剪或 NativeAOT 的应用还需重新发布。[生成的注册类型](docs/releases/6.4.2-api-changes.zh-CN.md#generated-groups)
  - Segmented 选项和 ComboBox 输入框现在会处理鼠标左键按下事件。需要监听这些事件的父控件应显式接收已处理的事件。[Segmented](docs/releases/6.4.2-api-changes.zh-CN.md#segmented-press) · [ComboBox](docs/releases/6.4.2-api-changes.zh-CN.md#combo-box-press)
- 控件
  - 恢复自定义标题栏中控件的点击、焦点、快捷键和剪贴板功能。#588
  - ImagePreviewer 在宿主窗口所在的屏幕上打开，并按该屏幕的工作区和缩放比例设置初始大小。在 Wayland 下，非模态预览会关联可见的宿主窗口。#589
  - 修复单行输入框中文字、光标和选区在不同行高和显示缩放比例下偏离垂直中心的问题。#590
- 主题
  - AutoComplete、Cascader、ComboBox、Select 和 TreeSelect 的弹层选项样式支持用可选的 `State` 筛选状态。DataGrid 行样式可以区分已选中行是否处于悬停状态。
  - 支持分别设置计数徽标的底色和文字样式，匹配进行中的 Steps 图标和自动宽度的 OtpLineEdit 单元格。可通过图标样式设置 CheckBox 半选标记和 RadioButton 内圆的画刷。
  - Agent Docs 构建可以导出 Ant Design、PrimeNG 和 Shadcn 的桌面 Token 值及其与语义部件的对应关系。
- Gallery（独立发布）
  - 同步各处的品牌色选择，改善文字对比度，并为显示不全的导航标签提供悬浮提示。

## 6.4.1

`2026-12-27`

📖 [Migration Guide](docs/releases/6.4.1-api-changes.md) · [中文迁移指南](docs/releases/6.4.1-api-changes.zh-CN.md)

- Breaking Changes
  - 生成的 `ControlPackageGroup_*` 类型名已变化。重新编译引用这些类型的应用和扩展，重新发布裁剪和 NativeAOT 应用。[生成的注册类型](docs/releases/6.4.1-api-changes.zh-CN.md#generated-groups)
  - 自定义控件的每条语义部件路由最多可用一次 `>>`。改写超限路由并重新生成样式，解决 `ATOMUIGEN027` 编译错误。[选择器路由](docs/releases/6.4.1-api-changes.zh-CN.md#semantic-routes)
  - 检查替换模板，以及依赖外层样式命中嵌套控件部件的用法。[标签、弹层与表单标记](docs/releases/6.4.1-api-changes.zh-CN.md#control-templates) · [DataGrid 行、单元格与分页](docs/releases/6.4.1-api-changes.zh-CN.md#grid-templates)
  - 在自定义 Window 模板中，将断点指示器放在查询面板的直接子级。[窗口断点](docs/releases/6.4.1-api-changes.zh-CN.md#window-breakpoints)
- 控件
  - 调整窗口大小时，AutoComplete 建议列表会根据可用空间调整高度，避免遮挡输入框和标题栏。#587
  - 覆盖层弹窗会根据触发控件上方或下方的空间调整高度。空间不足时可滚动查看内容，日历行距保持不变，选择器操作按钮仍可使用。#587
  - 禁用自动隐藏后，即使滚动范围变为空，滚动条轨道也会保持主题指定的厚度，避免相邻内容移位。#586
  - ComboBox 弹层关闭时，不再把焦点移回正在卸载的编辑器。
  - 修复 DatePicker 和 TimePicker 在布局后首次打开弹层时部分语义样式未生效的问题，范围选择器同步修复。
- 性能
  - 减少语义部件样式和窗口断点的监听开销，精简 DataGrid 与 FormItem 模板。
  - 图片来源快照数受 `EncodedMemoryCacheEntries` 限制，空闲缓存分区的跟踪记录会及时释放。
- NativeAOT
  - 修复在 macOS Arm64 以外的主机上发布 .NET 8 桌面应用时出现的 `ATOMUIREG008`。AtomUI 现在按构建主机选择 SDK 工具，按目标架构校验原生可执行文件。
- 源码构建
  - 命令行 Debug 构建在 SDK 11 下默认使用 .NET 11，在 SDK 10 下使用 .NET 10。正式包仍支持 .NET 8、10 和 11。
  - 桌面 Gallery 使用 .NET 11，与 NuGet 包独立发布。

## 6.4.0

`2026-12-24`

📖 [Migration Guide](docs/releases/6.4.0-api-changes.md) · [中文迁移指南](docs/releases/6.4.0-api-changes.zh-CN.md)

本版包含 6.4.0-preview.1 和 6.4.0-preview.2 列出的变更。以下条目说明从 6.3.5 升级的影响，以及 preview.2 之后的变化。

- Breaking Changes
  - 从 6.3.5 升级时，迁移预览期间变更的 API、包和主题资源，重新编译 AXAML。[从 6.3.5 升级](docs/releases/6.4.0-api-changes.zh-CN.md#stable)
  - 从 6.3.5 或 preview.1 升级时，复核页签关闭权限、生成 API 的可空标注和紧凑布局。[preview.1 之后的变化](docs/releases/6.4.0-api-changes.zh-CN.md#previews)
  - Windows 或 macOS 要求减少动态效果时，AtomUI 动画会停止播放。要继续播放，请将 `Motion.Preference` 设为 `MotionPreference.Full`。[减少动态效果](docs/releases/6.4.0-api-changes.zh-CN.md#motion)
  - 表单不再覆盖输入控件自身设置的尺寸，空白标签不再占位。清空按钮加入 Tab 顺序。[表单与键盘输入](docs/releases/6.4.0-api-changes.zh-CN.md#desktop-behavior)
  - 树路径先匹配同级节点的键，再匹配值。取消已选 Cascader 分支中的一个子项时，保留其他已勾选的同级项。[选择路径](docs/releases/6.4.0-api-changes.zh-CN.md#selection-paths)
  - 目录上传显示相对路径，名称无效时以 `UploadRejectionReason.InvalidRelativePath` 拒绝。[目录上传](docs/releases/6.4.0-api-changes.zh-CN.md#upload-paths)
- DataGrid 与 ListView
  - 通过 `SetPageDetailsExpanded` 展开或收起整页明细，也可用 `IsPageToggleVisible` 启用表头开关。
  - 滚动到指定行时可选择顶部、居中或底部对齐。按键定位会校验目标列，取消后停止滚动。
  - 通过 `IsGroupHeaderSticky` 保持组标题可见，用 `ScrollToGroup` 跳转到指定分组。
- Pagination
  - 通过 `IsPagePositionPreserved` 在调整页长时保留首个可见项，也可读取 `PageChangedEventArgs.RecommendedPage`。
- 日期与选择输入
  - DatePicker 通过 `IsMultipleEnabled` 和 `SelectedDates` 选择多个日期，可用指针或键盘从标签中移除日期。
  - 日期和时间选择器可用 `IsClearButtonEnabled` 隐藏清空按钮，用 `Cleared` 响应清空操作。
  - Select 通过 `TokenSeparators` 或 `TokenParser` 将输入或粘贴的文本拆分为选项，`TokensRejected` 报告没有匹配的内容。
  - Cascader 通过 `IsCheckStrictly` 独立勾选各级选项。TreeView 通过 `FindItemByPath` 和 `ScrollToPathAsync` 查找并显示节点。
  - 对齐紧凑输入框中的单行文字和标签。向辅助技术提供 OTP 输入位置、字段标签、校验信息和选项位置。
- 布局
  - Drawer 通过 `IsResizable`、`MinDialogSize` 和 `MaxDialogSize` 支持指针和键盘调整大小。
  - Steps 可用 `MaxCount` 折叠较长的步骤，Space 子项可沿行或列拉伸，Splitter 可用 `Splitter.IsContentReleasedOnCollapse` 释放折叠面板的内容。
  - 通过 `DeferredContentControl` 按需创建内容。滚动视图中的 AdaptiveLayout 面板会随后加载的内容增高。
- QRCode
  - 通过 `QuietZone` 在二维码四周保留空白模块。
- Window
  - 窗口可以窄于标题栏的自然宽度，拖动左边缘时不再把窗口推向右侧。
  - 在 Wayland 上还原窗口时保持窗口大小。
- Gallery 源码
  - 新增专注阅读示例的视图、响应式示例页和随主题变化的目录插图。本次仅发布 NuGet 包。

## 6.4.0-preview.2

`2026-12-22`

📖 [Migration Guide](docs/releases/6.4.0-preview.2-api-changes.md) · [中文迁移指南](docs/releases/6.4.0-preview.2-api-changes.zh-CN.md)

- Breaking Changes
  - TabControl 和 TabStrip 现在遵守数据项显式设置的关闭权限。要跟随宿主，请省略 `TabItemData.IsClosable`。[页签权限](docs/releases/6.4.0-preview.2-api-changes.zh-CN.md#tabs)
  - 重新生成控件库、设计语言库和规则包，复核资源键和注册方法的可空 API 基线。[生成的 API](docs/releases/6.4.0-preview.2-api-changes.zh-CN.md#generated-api)
  - 复核 Ant Design 图标和图标目录生成签名的可空标注、重写成员及 API 基线。[图标](docs/releases/6.4.0-preview.2-api-changes.zh-CN.md#icons)
- 页签与导航
  - 通过 `IsTabContextMenuEnabled` 启用本地化的页签菜单，或提供自定义 `TabContextMenu`。可在 `TabContextMenuOpening` 中调整本次菜单，通过 `IsSelectOnRightClick` 启用右键选中。
  - 支持关闭其他、全部、目标之前或之后的页签。批量操作遵守每个页签的关闭权限和取消结果。
  - 通过 `SideNav.PopupMinWidth` 设置折叠菜单和级联子菜单的最小宽度，默认值由主题提供。
- 输入与布局
  - 修复按内容定宽的输入框和可编辑 ComboBox 清空后光标消失的问题。#574
  - 非编辑态 ComboBox 再次点击主体可收起下拉框，失去指针捕获或移出主体后释放会取消点击。#575
  - 修复紧凑高度下输入框、选择器、日期时间控件和表单行的文字裁切及附加项错位。菜单、分页、分段控件、列表和 DataGrid 表头及单元格遵守自定义高度。[布局复核](docs/releases/6.4.0-preview.2-api-changes.zh-CN.md#layout) #577
- Window
  - 修复 macOS 上窗口所在显示器刷新率低于主屏时拖动缩放卡顿的问题。
  - 更换窗口模板或关闭窗口时，释放全屏标题栏中的自定义内容，允许应用继续复用。
- 构建与部署
  - 修复 .NET 8 NativeAOT 使用动画时钟时的 IL2037，修正 .NET 11 裁剪和 NativeAOT 的注册模式。[重新发布应用](docs/releases/6.4.0-preview.2-api-changes.zh-CN.md#deployment)
  - 在 Visual Studio 中切换 Debug 与 Release 配置时保持依赖还原图一致。
- Gallery 源码
  - 新增带预览的组件目录、独立的指南语言选择及页签菜单、紧凑布局示例。本次仅发布 NuGet 包。

## 6.4.0-preview.1

`2026-12-20`

📖 [Migration Guide](docs/releases/6.4.0-preview.1-api-changes.md) · [中文迁移指南](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md)

- Breaking Changes
  - 升级 Avalonia，自建 Gallery 迁移到 GalleryKit，重新编译 AXAML。[包与构建](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#packages)
  - 重新生成主题键，通过管理器解析主题回调，检查尺寸运算和缺失键。[主题与共享类型](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#themes)
  - 分开处理文件准入与上传结果，指定隐藏字段是否参与校验。[上传与校验](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#upload)
  - 更新清除和显密按钮属性，迁移日期时间范围、数字编辑原文、输入框前后缀和颜色格式化器。[编辑器与范围](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#input)
  - 更新异步查询回调、树节点父子关系和选择集合。[选择与树](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#selection)
  - 更新 DataGrid 筛选与冻结列、列表选择和分页事件。[列表与表格](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#lists)
  - 分别配置弹层定位与宿主，迁移窗口模板、浮出层和抽屉。[窗口与弹层](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#popups)
  - 区分对话框动作与结果，更新消息和漫游引导的生命周期。[对话框与反馈](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#feedback)
  - 更新按钮模板、指针交互、滑块提交时机与进度样式。[按钮与指示器](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#buttons)
  - 迁移栅格尺寸、面板外框、标签页标题和导航模板。[布局与导航](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#layout)
  - 核对文本高亮、图片状态、计时方式和自定义展示模板。[内容与动画](docs/releases/6.4.0-preview.1-api-changes.zh-CN.md#display)
- AdaptiveLayout
  - 按宿主宽度分配各面板空间。面板折叠时可切换到紧凑内容，并指定焦点回退目标。
  - 分别设置显示阈值与恢复余量，减少断点附近反复切换。
- 上传与数据输入
  - 分别报告文件准入和每次上传的结果。重试后仍可取得此前尝试的结果。
  - 编辑不完整的范围时保留已确认的一端。数值输入框分别保存输入原文和解析后的数值。
  - 忽略过期查询结果，区分当前候选项与已提交选择。
  - 在 SearchEdit 中输入长查询时保持光标可见，并在 TextBox 文本与尾部按钮之间保留间距。#571 #572
- 列表与导航
  - 子树变动和重新加载时同步勾选节点、父子关系及选择快照。
  - 同步 DataGrid 筛选值和列状态。ListView 更新及穿梭面板间移动数据时保持选择稳定。
- 主题与控件
  - 修复运行时开启跟随系统外观后主题未同步的问题。#567
  - 修正 Ant Design 滑块的轨道和手柄样式、PrimeNG Aura 面板间距及展开内容的对齐。
  - 侧边内容变化时保持页签标题对齐，关闭面板后恢复焦点。
  - 修复 TabControl 和 CardTabControl 中指定了内容模板的页签与缓存父页面共用视图模型时可能崩溃的问题。#573
- 窗口与弹层
  - macOS 实时调整窗口大小时保持标题栏按钮对齐，修正 Windows 10 顶部边框。
  - 避免锚定弹层遮挡标题栏，修复移除菜单锚点时的崩溃。#569
- 资源生命周期
  - TreeView 丢失指针捕获或离开窗口时释放拖动预览。复用页签和按钮内容时释放旧宿主。
  - Windows 空闲时停止渲染回调。应用保留内容时，释放已离树的合成节点。
- 语言包模板
  - 新建语言包项目时，默认引用与模板同版本的 `AtomUI.Generator`，仍可用 `--atomUIVersion` 指定其他版本。
- Gallery
  - 恢复桌面任务栏标题并使用共享应用图标。#559 #560
  - 增加自适应布局示例和多选快捷键说明。

## 6.3.5

`2026-12-12`

📖 [Migration Guide](docs/releases/6.3.5-api-changes.md) · [中文迁移指南](docs/releases/6.3.5-api-changes.zh-CN.md)

- Breaking Changes
  - Upload 改由控件管理文件列表，请迁移文件准入策略和传输接口。[迁移指南](docs/releases/6.3.5-api-changes.zh-CN.md#upload)
  - 从节点读取树加载结果，并处理容器已回收的情况。访问 Select 弹层前请等待当前选项请求完成。[迁移指南](docs/releases/6.3.5-api-changes.zh-CN.md#树与选择器)
  - 通过视图或分页器请求翻页。更新自定义集合视图、分组和过滤描述以及总数计算。[迁移指南](docs/releases/6.3.5-api-changes.zh-CN.md#listview-与集合视图)
  - 将 ListView 和 ListBox 自定义行状态移到容器准备和清理阶段。[迁移指南](docs/releases/6.3.5-api-changes.zh-CN.md#行回收)
  - 更新 Transfer 搜索设置和自定义树视图。选择事件报告两侧最终勾选键。[迁移指南](docs/releases/6.3.5-api-changes.zh-CN.md#transfer)
  - 重新构建 Form 集成代码，并检查输入框回填数据的长度上限。[迁移指南](docs/releases/6.3.5-api-changes.zh-CN.md#表单与文本输入)
  - 重新发布浏览器资源，重新生成登记数据并编译主题。[迁移指南](docs/releases/6.3.5-api-changes.zh-CN.md#浏览器与生成产物)
- 上传
  - 支持回填已上传文件、调度前拒绝文件、按字节报告进度及逐项重试或取消。键盘可以访问文本行中的预览和文件操作。
- 列表、树与选择
  - 分组折叠、翻页和满页新增草稿时保持行身份。共享视图保留已有配置，回收行不再沿用旧状态。
  - 换源后丢弃树和选择器的过期加载结果。Transfer 树搜索保留匹配项及其祖先，清除搜索后恢复展开状态。
  - 菜单、树和导航弹层在呈现器创建后仍能响应列表换源。
- 表单与输入
  - 每次批量操作只发布一次值快照，过期校验结果不再回写。修复粘贴后的光标和计数偏差。密码输入框不再把原文交给自动溢出提示。
  - 释放旧模板部件和事件订阅。改善输入框、ComboBox 和 Upload 的错误色及警告色对比度。
- 布局、浏览器与构建
  - Space 分隔符和 CompactSpace 布局跟随内容及方向变化。恢复浏览器输入法和验证码组合输入，支持在浏览器中使用 SplitView 和树弹层。
  - 仓库增量构建在复制或发布程序集前核验 AXAML 编译结果。

## 6.3.4

`2026-12-09`

📖 [Migration Guide](docs/releases/6.3.4-api-changes.md) · [中文迁移指南](docs/releases/6.3.4-api-changes.zh-CN.md)

- Breaking Changes
  - 原地展开的 `NavMenu` 迁移到 `SideNav`，横向 `NavMenu` 迁移到 `TopNav`。同时更新节点类型、事件、Token 和 Semantic PART 样式。旧纵向弹层模式没有直接替代控件。[迁移指南](docs/releases/6.3.4-api-changes.zh-CN.md#导航)
  - 自定义 GalleryBase 侧栏改用 `IGallerySidebarNavHost`，并重新编译使用导航节点的代码。[迁移指南](docs/releases/6.3.4-api-changes.zh-CN.md#gallerybase-侧栏)
  - 仓库性能脚本改用 `--suite sidenav` 和 `--verify-sidenav-states`。[迁移指南](docs/releases/6.3.4-api-changes.zh-CN.md#导航性能工具)
  - 复核依赖颜色的主题覆盖。受影响控件会拟合命名颜色，并为应用提供的底色选择可读的前景。[迁移指南](docs/releases/6.3.4-api-changes.zh-CN.md#自定义颜色与主题取值)
  - 重建引用生成登记类型或携带预计算登记数据的包与应用。[迁移指南](docs/releases/6.3.4-api-changes.zh-CN.md#生成的登记类型)
  - 重新编译使用 Button 系列及 Tour Token 枚举的代码。以数值持久化的键须先完成迁移，再用新版读取。[迁移指南](docs/releases/6.3.4-api-changes.zh-CN.md#token-枚举数值)
- 导航与弹层
  - SideNav 支持折叠为图标栏、原地展开和手风琴模式。TopNav 显示选中节点所在的路径，并打开级联弹层。两者均支持键盘导航，共用节点模型。
  - 弹层内的选中标记即时更新，点击父项标题时保留当前弹层，并修正带箭头弹层的间距。Gallery 分别展示命令菜单与导航控件。
- 主题与动效
  - 设计语言可为导航、徽标、悬浮按钮、可展开内容、瀑布流布局和标签页重排提供组件动效。设置控件的对应动效属性可覆盖或关闭该动效。
  - Button、Tag、Badge、ToolTip 等控件为命名颜色和应用提供的底色选择可读的前景。可显式设置前景，或使用 `ColorFit.Mode` 保留指定的命名底色。
  - 填充色过渡时维持主题标签的可读性。TextShimmer 压暗移动亮带周围的文字。
- 打包
  - `AtomUI.I18n.PtBR` 聚合包包含 AtomUI 包图标。

## 6.3.3

`2026-12-07`

📖 [Migration Guide](docs/releases/6.3.3-api-changes.md) · [中文迁移指南](docs/releases/6.3.3-api-changes.zh-CN.md)

- Breaking Changes
  - 最低 Avalonia 版本提高到 12.2.1。还原和发布前，请更新显式引用及集中管理的 Avalonia 版本。[迁移指南](docs/releases/6.3.3-api-changes.zh-CN.md#avalonia-1221)
  - 引用生成的 `ControlPackageGroup_*` 类型或携带预计算登记数据的包与应用需要重建。请使用包登记入口，避免绑定生成类型名。[迁移指南](docs/releases/6.3.3-api-changes.zh-CN.md#生成的登记类型)
- 文本效果
  - 新增支持滑入、淡入和擦入的 TextReveal、可交叉淡化短标签的 TextMorph，以及提示工作进行中的 TextShimmer。效果遵循继承的动效设置并保留文本布局。
  - 修复 TextReveal 在播放过程中退出视口后再次进入时，启用了重复播放却未重播的问题。
- 指针手势
  - 新增可按需启用的鼠标长按和横向拖动。长按根据后端时间戳在松开时确认。横拖锁定横轴，纵向先超过阈值时让出滚动。
- Transfer 与局部主题
  - 解除 Transfer 与下拉部件之间的静态依赖环，修复 Browser Mono AOT 下的初始化失败。
  - 局部主题适配器验证实际解析的 Avalonia 程序集中的必要成员和 IL，使兼容的补丁版本可以使用该适配器。

## 6.3.2

`2026-12-04`

📖 [Migration Guide](docs/releases/6.3.2-api-changes.md) · [中文迁移指南](docs/releases/6.3.2-api-changes.zh-CN.md)

- Breaking Changes
  - 使用匹配的 Core 与 Generator 重建自定义控件包和设计语言包，以生成 v5 启动清单。将旧设计语言主题键迁移为所属语言资源字典中的类型键。[迁移指南](docs/releases/6.3.2-api-changes.zh-CN.md#启动登记与设计语言主题)
  - 显式引用所用 Alibaba 字体包并在 `AppBuilder` 上登记。`AtomUI.Controls` 移除对 Alibaba Sans 的传递依赖。[迁移指南](docs/releases/6.3.2-api-changes.zh-CN.md#alibaba-字体包)
  - 在完整的第三方 Upload 翻译中补齐 `Retry` 单元，并重建语言包。[迁移指南](docs/releases/6.3.2-api-changes.zh-CN.md#upload-翻译)
  - 复核自定义 RTL 适配中的物理边定位、反向滑块与弹层输入处理。[迁移指南](docs/releases/6.3.2-api-changes.zh-CN.md#布局与输入行为)

- 布局方向与主题
  - 应用布局可跟随语言或固定为从左到右、从右到左，窗口与子树可单独设置方向。Gallery 的桌面标题栏和浏览器工具栏提供方向切换。
  - 局部作用域中的隐式控件主题按当前设计语言或最近的祖先 Token 类型解析。按实际生效的模板校验 Semantic PART，并降低主题查找和订阅开销。
- Drawer、ProgressBar 与 ListView
  - 底部 Drawer 可用 `IsDragToCloseEnabled` 启用拖动关闭，并通过 `DrawerDragHandleStyle` 定制手柄。
  - 线形、分段、环形和仪表盘进度条通过 `IndeterminateSegmentRatio` 和 `IndeterminateEasing` 配置不确定态动画。显式成功与异常状态优先显示。
  - ListView 通过 `IsGroupExpansionEnabled` 展开与收起分组，分组分页按数据行计数。
- 弹层与菜单
  - 修复绘制标题栏及其镜像布局中的弹层与工具提示定位。指针弹层在布局变化时保留锚点，按下窗口装饰时关闭启用了轻量关闭的弹层。[#556](https://github.com/AtomUI/AtomUI/issues/556)
  - 在原生 Wayland 下移动或调整窗口大小后，首次右键即可重新打开上下文菜单。共享 Flyout 换用打开宿主时保持对应的轻量关闭策略。[#554](https://github.com/AtomUI/AtomUI/issues/554) · [#556](https://github.com/AtomUI/AtomUI/issues/556)
- DataGrid
  - 分组表头对齐可见及重排后的列，表头背景横贯表格，横向网格线位于行间居中，冻结列边界的阴影连续显示。[#552](https://github.com/AtomUI/AtomUI/issues/552)
- 桌面控件
  - 可编辑 ComboBox 在筛选展开和上一次弹层结束关闭时保留文本选区。
  - `OtpLineEdit` 支持平台剪贴板粘贴快捷键，并沿用字符过滤和长度约束。
  - 在 `RangeDatePicker` 日历格按 Escape 可取消未确认编辑，弹层关闭后恢复输入框焦点。
  - 单击设置为禁止遮罩关闭的模态弹窗遮罩时，保留动作按钮的键盘焦点。
  - Upload 支持在原列表项重试失败传输，切换列表呈现形式时保留触发器。下拉定位、键盘导航与选区跟随控件实际布局方向。

## 6.3.1

`2026-11-30`

📖 [Migration Guide](docs/releases/6.3.1-api-changes.md) · [中文迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md)

- Breaking Changes
  - 将 Avalonia 引用升级到 12.2.0。检查包资产筛选规则，Shadcn 桌面主题包现已交付登记资产。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#avalonia-依赖与包资产)
  - FlexPanel 改用 Avalonia 的 Flex 类型和附加属性。更新配置并重新编译受影响的程序集。`Direction="Row"` 等 AXAML 字面量仍然有效。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#flexpanel)
  - TabStripItem 继承 Avalonia 的 `object?` 类型 `Icon` 并支持 `IconTemplate`。更新强类型读取和自定义主题后，重新编译消费方。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#tabstrip-项图标)
  - 将 WaveSpirit API、AXAML 和主题种子迁移到 `InteractionEffect`、`IsInteractionEffectEnabled` 和 `EnableInteractionEffect`。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#交互反馈)
  - 将悬停、勾选等状态时长覆盖迁移到新的状态过渡 Token，并重建编译主题。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#动效时长)
  - 颜色编辑器需要原始主色时从配置读取种子。有效的 `ColorPrimary` Token 可能经过对比度调整。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#主色种子)
  - 移除 `AbstractSkeleton`、`AbstractSpinIndicator` 和 `SwitchKnob` 上的 `IsMotionEnabled` 绑定，改用所属控件的加载或活动状态控制指示器。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#持续加载指示器)
  - 使用不确定态标记的新 schema 重建自定义 CheckBox 取值包。需要独立高度时设置 `IndicatorTristateMarkHeight`。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#checkbox-不确定态标记)
  - 将通过 `BoxShadowsSecondary` 配置的窗口阴影迁移至 `WindowFrameShadows` 或 Window 专用的 `FrameShadows`。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#窗口外框阴影)
  - Token 键的数值与生成登记标识已变化。迁移已存储的键，重建依赖包及编译主题，并重新发布裁剪与 NativeAOT 应用。[迁移指南](docs/releases/6.3.1-api-changes.zh-CN.md#生成登记与-token-schema)

- 主题与动效
  - 支持在嵌套作用域中使用设计语言、控件主题和动效方案。保留应用覆盖，并在输入法组字期间延迟应用祖先主题更新。
  - 为 Ant Design、Shadcn 和 PrimeNG 推导控件各状态下可读的前景与背景配色，同时保留显式覆盖。
  - 支持按设计语言选择波浪、涟漪和按压缩放等交互效果。改善所属弹层间的焦点保留，并使焦点环贴合控件外边缘。
  - 改善 macOS Metal、Windows 和 Linux Wayland 上的动画帧节奏。Wayland 窗口阴影可独立于窗口内容缓存。
- DataGrid
  - 新增 `RowSpacing` 和 `BodyPadding`。行间距不参与行命中，列头与应用内边距后的表体保持对齐。[#551](https://github.com/AtomUI/AtomUI/pull/551)
- 控件行为与样式
  - Carousel 自动轮播独立于过渡动效，关闭过渡时直接切到目标页。
  - 横向和纵向线形 ProgressBar 支持不确定态动画，并公开外部模板所需的属性。修复成功与异常图标的布局。
  - 新增 Slider 滑块和 ToggleSwitch 轨道、滑块的圆角选项，以及 Separator 缩进和 Segmented、OptionButtonGroup 模板定制。
  - 改善 DatePicker 和 ColorPicker 的紧凑布局、Button 加载图标尺寸，以及紧凑容器里的 BorderBeam 绘制。
- Gallery
  - 通过 GalleryBase 公开控件 Token 定义，并更新设计语言菜单。
- 性能工具
  - 原生动效探针在提交前捕获合成器批次。报告消费方应读取 schema 4。

## 6.3.0

`2026-11-24`

📖 [Migration Guide](docs/releases/6.3.0-api-changes.md) · [中文迁移指南](docs/releases/6.3.0-api-changes.zh-CN.md)

- Breaking Changes
  - 在启动时显式选择并注册设计语言。为启用的控件包安装对应取值包，包括按需使用的 DataGrid 和 ColorPicker。 [迁移指南](docs/releases/6.3.0-api-changes.zh-CN.md#启用设计语言)
  - 用 `ThemeSelection` 取代主题算法链和旧主题选择入口。更新更名的主题 API，并改用语言、风格、明暗和密度。 [迁移指南](docs/releases/6.3.0-api-changes.zh-CN.md#选择主题)
  - 将主题定义转换为 XML v2，并以 ABI 4 重新构建编译主题包。 [迁移指南](docs/releases/6.3.0-api-changes.zh-CN.md#主题定义-xml-v2)
  - 将自定义控件 Token 迁移为公开 partial 声明，使用 `IControlTokenRule.Apply` 将取值规则移到对应语言包。 [迁移指南](docs/releases/6.3.0-api-changes.zh-CN.md#控件-token-类与第三方控件包)
  - 将对公开 Token 计算器的直接引用改到各语言命名空间下的新名称。 [迁移指南](docs/releases/6.3.0-api-changes.zh-CN.md#取值包计算器命名)
  - 将自定义控件 Token 覆盖迁到当前所有者，更新变化的值类型，并迁移已删除的 `SharedTokenResourceValue`。 [迁移指南](docs/releases/6.3.0-api-changes.zh-CN.md#控件-token-覆盖迁移)
  - 同步升级相关包和 Generator，重新生成启动数据，再发布裁剪与 NativeAOT 应用。 [迁移指南](docs/releases/6.3.0-api-changes.zh-CN.md#生成注册与启动镜像)

- 设计语言
  - 发布 Ant Design、Shadcn、PrimeNG 三个设计语言包，各提供 Controls、Desktop Controls、DataGrid 和 ColorPicker 取值包。Gallery 与应用通过同一套框架 API 切换语言、风格、明暗和密度。
- 启动与控件
  - 压缩生成的启动清单，应用主题变更时复用 Token 资源和不受影响的控件快照。
  - 修复绑定动画结束后的 ToggleSwitch 把手位置、子项尺寸变化后的 FlexPanel 重排，以及局部作用域弹层定位和窗口边框行为。
  - 公开 `Button.ContentPadding` 和 ColorPicker 视图的 `SliderTrackHeight`，便于定制。

- 启动注册表的热查询不再逐次进入条目锁或格式化控件身份字符串；生成启动的身份、校验与类型三条路径上，已注册（命中）的查询预热后零分配（未命中仍会格式化诊断键）。
- 主题消费图登记实际 `TokenTransitions.Duration` 读取；已迁移控件包与 GalleryBase 将有效消费诊断作为编译错误。
- Watermark 文本默认值在挂载、主题发布与重挂时跟随作用域 `ColorTextBase` / `FontSizeLG`；显式字形值优先，默认透明度仍为 0.3。
- 主题发布开销：未变化的 Token 在发布间保持同一资源实例（全局表、控件有效全局差量与 Own 表），`OwnerTokenResource`、`TokenTransitions` 与 `TokenResourceBinder` 绑定在发布的变更键不含自己的键时跳过解析，不再对每次 `ResourcesChanged` 重新解析；`OwnerTokenResource` / `TokenTransitions` 经一个静态观察者只观察 `ThemeScope.TokenOwner`，不再订阅目标的全部属性变化。变体切换、局部 `ThemeConfigProvider` 变化、运行时 owner 变化、时长变化与局部资源变化照常刷新。
- 新增公开 API：`AtomUI.Theme.Resources.OwnerTokenResourceExtension`（`{atom:OwnerTokenResource Kind}`，共享基元按 owner 有效全局值读取 Token）、`AtomUI.Theme.Resources.TokenTransitions`（`<atom:TokenTransitions>` 及过渡上的附加属性 `atom:TokenTransitions.Duration`）、`AtomUI.Theme.DesignTokens.ReservedTokenAttribute`（标记已声明但尚未消费的 Own Token）。

- ColorPicker
  - 渐变 stop 文本在实时 Token 发布及禁用/启用往返后持续更新；关闭后恢复面板 ColorText 继承，不再保留拷贝的 trigger 画刷，并保留本地前景。Popup View 默认采用自身 EnableMotion，trigger false 作为关闭门控，显式 View 本地值优先。
  - ColorPicker、GradientColorPicker及两个公开View使用独立有效Token；Popup View与嵌套公开编辑器保持各自作用域，预设色项跨Collapse跟随View。
  - Alpha输入宽度和数值按钮宽度接通真实编辑器；保留原48px Alpha、16px按钮、11px紧凑字号和262px输入行。预设勾选图标通过FillBrush/StrokeBrush绘制明暗对比色（原Foreground未参与图标绘制）。空色斜线改用ColorError/LineWidthBold，浅色预设项勾选改用ColorTextSecondary（原固定rgba(0,0,0,.45)）。

- DataGrid
  - 表格部件与筛选弹层读取 DataGrid 有效全局值；Spin 内容恢复表格 owner，嵌套公开控件保持各自身份。局部命名资源在发布及 owner 替换后持续更新实际列文本与编辑器。
  - 接通展开按钮/菜单筛选背景、筛选悬停别名和排序图标 margin；默认排序图标增加已有 8px margin，拖动表头背景由固定 #808080 改为 ColumnReorderActiveBg。展开按钮默认背景改为不透明，包含悬停/选中行背景之上的状态。
  - 表头悬停图标使用 ColorIconHover 的 RGB；分组头尺寸/单侧 margin 与分隔线读取既有全局 Token，保留默认尺寸、滚动和布局行为。
  - CSS 展开几何、独立 sticky 表头、筛选搜索/高度及自动列宽共 11 字段保留为 Reserved；选择列和详情列保持自动测量与显式 Column.Width 行为。

- 主题一致性
  - 主题一致性：NumericUpDown Large 字号使用 FontSizeLG（默认16），Small/Middle 保持 FontSize（默认14）；Small 空多选 Cascader 使用小号 padding；公开标题栏 AddOn 按钮在非激活窗口中使用非激活悬停色。

- 窗口、滚动与共享基元
  - 保留受保护 flyout pointer offset API 中 Shared / 自定义 / 已类型化 resource key 的原义；已打开的 flyout 可直接 ShowAt(newTarget) 并持续读取新作用域，同目标关闭动效取消行为保持不变。
  - Window / WindowTitleBar、ScrollViewer、FlyoutHost、TreeViewFlyoutPresenter 与 ArrowDecoratedBox 读取控件有效全局值；共享部件、PathIcon、Embedding 与启动 Splash 读取有效 owner。保留滚动条尺寸、可见性与输入几何。
  - Icon.FallbackColor 现作用于 fallback 绘制区域（默认白色不变）；ArrowSize 随主题变化重建箭头几何。窗口首次显示背景遵循局部 Own 覆盖；内部背景、resize 与反馈可见性更新保留用户绑定。
  - TreeViewFlyoutPresenter 现绘制 PopupBgColor（原来被空 TemplateBinding 遮蔽）；菜单/树形 pointer offsets 遵循局部 Own 覆盖。TextSelectionHandle 补齐 Avalonia12 必需的透明 indicator 与 caret/start/end 选择器，保留32px可见形状并读取 owner 选区色。Splash 关闭图标描边改随 LineWidth（默认1px，原为1.5px）；间距、关闭图标尺寸和内缩遵循现有全局 Token。

- 录入类剩余控件
  - Form、Descriptions、Upload、Mentions、OtpLineEdit、Segmented 的主题与透明部件读取控件有效全局值；候选弹层全局值跟随 Mentions / AutoComplete，候选部件使用宿主全局值，内部 Mentions 编辑器跟随 Mentions，独立公开 TextArea 保持自身身份。
  - 可见变化：垂直 Form 标签按文本自然高度加 `VerticalLabelPadding`（默认下方 8px）布局，不再保留水平布局的控件高度下限；Descriptions 纵向带边框分隔线跟随 `LineWidth`，不再固定为 1px 边框；OTP separator 跟随 `CellGap`（默认仍为 4px），OTP 状态样式及根边框画刷投射生效且不写 cell 本地画刷；Upload 进度线厚度随 Token 变化刷新；Segmented 轨道背景与圆角随 Token 变化重绘。
- Button 家族
  - 控件级覆盖（`Controls[Button]`、`Controls[DropdownButton]` 等）作用于全部主题读取与代码侧变体颜色；局部与 Application 资源作用于变体颜色。
  - 修复 HyperLinkButton 的仅图标、加载与危险视觉，BackTop 徽标，以及由分组或 Host 提供的 FloatButtonGroup 阴影。
- 输入家族
  - 控件级覆盖（`Controls[LineEdit]`、`Controls[TextBox]`、`Controls[NumericUpDown]` 等）作用于该控件自己的共享输入表面（边框、背景、圆角、状态色、焦点阴影、内边距），不影响其他输入控件；NumericUpDown 的输入表面与内嵌编辑器不再跟随 `Controls[ButtonSpinner]` 或 `Controls[TextBox]`。
  - LineEdit 与 SearchEdit 按尺寸预设设置字号（`LineEdit.InputFontSize*`、SearchEdit 的 `FontSize*`）：大号输入框为 16px，小号保持中号字号（`LineEdit.InputFontSizeSM` 默认等于 `InputFontSize`，与 antd 一致）；设置 `IsCustomFontSize` 可保留继承或本地字号。
  - 输入框焦点阴影现在绘制；TextArea 的 resize 指示绘制在输入表面之上（`TextArea.ResizeHandleSize`）；AutoComplete 把 `PlaceholderForeground` 交给内部输入框；附加区状态色不再擦除附加区图标上的用户画刷。
- Select 家族
  - 控件级覆盖（`Controls[Select]`、`Controls[ComboBox]`、`Controls[Cascader]`、`Controls[TreeSelect]`）现在作用于该控件自身的输入表面、下拉弹层、候选项和手柄；ComboBoxItem、CascaderView、CascaderViewItem 以各自 identity 读取 Global Token。
  - 这些控件的根 `BorderBrush` / `Background` 改为投射到输入表面，不再写入本地值；Select 候选行应用 `OptionHeight` 与新接入的 `Select.OptionPadding`，候选文本使用 `ColorText`，TreeSelect 的 `MinPopupWidth` 生效。
  - 这些控件的聚焦阴影不再被裁剪；`Select.SelectAffixPadding`、`Select.FixedItemMargin` 标为保留，暂无视觉效果。
  - 可见变化：Select 下拉弹层高度跟随 `OptionHeight`（选项高度 × 每页数量）；TreeSelect 下拉弹层最小宽度为 300px（`TreeSelect.MinPopupWidth`）；ComboBox 占位文字改用 `ColorTextPlaceholder`，不再是 30% 不透明度；Cascader 禁用选项的图标改用 `ColorTextDisabled` 着色，不再是 0.3 不透明度。
- 选择类家族
  - 控件级覆盖（`Controls[CheckBox]`、`Controls[RadioButton]`、`Controls[ToggleSwitch]`、`Controls[Slider]`、`Controls[Rate]`，以及 CheckBoxGroup / RadioButtonGroup 的间距）现在作用于该控件的全部主题读取，包括指示器、开关把手、滑动条轨道与滑块、评分星；SliderTrack 与 SliderThumb 是 Token owner 透明部件，`Controls[Slider]` 同样设置它们的过渡时长；分组内的选项保留 CheckBox / RadioButton 自身的 identity。
  - `Controls[CheckBox]` 可设置指示器尺寸（`CheckIndicatorSize`、`CheckedMarkSize`、`BorderRadiusSM`），勾选标记跟随 `ColorWhite`；RadioButton 选中填充使用 `RadioButton.RadioBgColor`；ToggleSwitch 加载指示线宽跟随 `LineWidth`。
  - Token 变化现在会重新布局或重绘 RadioButton 圆点、ToggleSwitch 内容边距、Slider 轨道（尺寸、滑轨与内边距）和 Slider 滑块背景；`Slider.MarginPartWithMark` 与 `Slider.SliderTrackSize` 标为保留，暂无视觉效果（轨道横向尺寸与内边距跟随默认值相同的 `ThumbCircleSizeHover`）。
  - 可见变化：Rate 应用 `SizeType`（小号与大号星使用 `StarSizeSM` / `StarSizeLG`）；Rate 键盘焦点虚线框改为 `BorderThickness`（1px），不再是 0.75px；禁用或加载中的 ToggleSwitch 按 antd 以 `SwitchDisabledOpacity` 整体变暗一次，把手（原为 0.9）与开/关内容（原先不变暗）现在与轨道同一透明度。
- 进度条家族
  - 控件级覆盖（`Controls[ProgressBar]`、`Controls[StepsProgressBar]`、`Controls[CircleProgress]`、`Controls[DashboardProgress]`）现在作用于该控件的全部主题读取，包括状态色、状态图标与过渡时长；每个控件以自己的有效 Global Token 计算 `DefaultColor` / `RemainingColor`。
  - `ProgressBar.LineBorderRadius` 设置圆头进度条圆角，`StepsProgressBar.ProgressStepMarginInlineEnd` / `ProgressStepMinWidth` 设置步骤间距与最小步骤宽度，`CircleTextColor` 设置圆形百分比文字颜色；`ProgressBar.ProgressActiveMotionDuration` 标为保留（Active 闪光动画尚未实现）。
  - 线形与步骤进度条上的本地或样式 `MinWidth` / `MinHeight`、圆形与仪表盘进度条上的本地 `FontSize` 不再被计算出的文字几何覆盖；Token 变化会重新布局圆形文字与状态图标。
  - 可见变化：圆形与仪表盘进度条的百分比文字改用 `ColorText`（`CircleTextColor`），不再是 `ColorTextLabel`；小于 2px 的显式 `ChunkWidth` 提升到 `ProgressStepMinWidth`。
- Steps
  - `Controls[Steps]` 现在作用于 item、图标、Connector、箭头与 Panel 的全部主题读取；StepsItem 是 Token owner 透明部件，Steps 同样设置它们的过渡时长；自定义图标保留 IconPresenter 自身的 identity。
  - 会被状态样式覆盖的模板默认值改为样式 Setter，尺寸、类型与 Panel 状态因此生效：Small Panel 箭头使用 `LineWidth` 与 `PanelArrowWidthSM`；Dot 与 OutlineDot 的 Connector 使用 `DotLineThickness`；Indicator 间距跟随 Panel、标题竖排、Dot、Navigation（`NavItemGutter`）与 Inline 状态；纵向最后一项去掉底部内边距；Inline 项不再有 Connector 间隙。
  - 可见变化：Dot 与 OutlineDot 的 Connector 为 `LineWidthBold`（2px，`DotLineThickness` 默认改为与 antd 一致的 `LineWidthBold`），不再是 1px；OutlineDot 边框读取新增的 `Steps.OutlineDotBorderThickness`（2px，不变），Indicator 边框读取 `BorderThickness`；以及上述间距与内边距变化。
- Tag / Badge 家族
  - 控件级覆盖（`Controls[Tag]`、`Controls[CheckableTag]`、`Controls[CheckableTagGroup]`、`Controls[CountBadge]`、`Controls[DotBadge]`、`Controls[RibbonBadge]`）现在作用于该控件的全部主题读取，包括 Tag 的状态色与实心文字色、绘制在装饰层中的徽标指示器及其动效时长；`Tag.TagCloseIconSize` 设置关闭图标尺寸；分组内的标签保留 CheckableTag 自身的 identity。
  - Tag 的预设色、状态色与自定义色改由主题投射，不再以 Template 优先级写入，应用样式、语义 Part 样式与本地值可按原生优先级覆盖 `Background`、`Foreground`、`BorderBrush`（含默认颜色的实心与描边标签）；Token 变化会重新应用 Tag 边框宽度。
  - 徽标预设色（`BadgeColor`、`DotColor`、`RibbonColor`）取自主题的预设色板，并在主题变化时重算；清除或设为无效颜色时恢复主题颜色（`IndicatorColor`、状态色或 `DotColor`、`ColorPrimary`），不再让计数与圆点指示器没有填充、缎带停留在先前颜色；`ShadowColor` 变化时 DotBadge 外环会重绘；带装饰目标的 DotBadge、CountBadge 脱离时先清除被装饰元素，再从装饰层移除指示器。
  - 可见变化：暗色主题下预设色徽标使用暗色色板（暗色算法下 antd 的 `color-6`），不再是亮色；自定义颜色 Tag 的浅色背景改为由该颜色生成的色板第 1 级，不再是固定 HSL 亮度 0.95 的颜色，暗色主题下为暗色色板第 1 级，不再是接近白色的浅色。这与 antd 6.7.0 有意不同：antd 在所有主题下都把 HSL 亮度固定为 0.95，AtomUI 改用色板以便暗色主题下仍然可读。
  - FloatButton 徽标预设色（`BadgeColor`）与徽标一样取自色板：按钮挂载时解析（挂载前在 XAML 中设置的值现在生效，不再回落到 `ColorError`），主题变化时重算（暗色主题使用暗色色板），清除颜色时恢复 `ColorError`。
- Feedback 家族
  - 控件级覆盖（`Controls[Alert]`、`Controls[ToolTip]`）现在作用于该控件全部主题读取；`Alert.CloseIconSize` 设置 Alert 关闭图标尺寸（默认 `FontSizeIcon`，与此前同为 12px），`ToolTip.MotionDuration` 设置 Tooltip 缩放动效时长（默认 `MotionDurationFast`，不变）。
  - ToolTip 预设色（`ToolTip.PresetColor`）取主题预设色板，挂载时与主题变化时重新计算；预设色与自定义色由主题投射，应用样式与本地 `Background` 可以覆盖，未设置颜色重新打开的 Tooltip 回到 `ToolTipBackground`，不再沿用上一次的颜色。
  - 可见变化：暗色主题下带预设色的 Tooltip 使用暗色色板（暗色算法的 antd `color-6`），不再沿用亮色。
  - 控件级覆盖（`Controls[Dialog]`、`Controls[MessageBox]`、`Controls[DialogButtonBox]`、`Controls[MessageCard]`、`Controls[WindowMessageManager]`、`Controls[NotificationCard]`、`Controls[WindowNotificationManager]`、`Controls[PopupConfirm]`）现在作用于该控件全部主题读取；对话框 surface（标题栏、标题栏按钮、遮罩、presenter 动效）跟随承载它的 Dialog 或 MessageBox，消息折叠背板跟随 `Controls[MessageCard]`，嵌套按钮保留 Button / IconButton 身份。
  - 最大化的 Overlay 对话框经主题去掉圆角（恢复后回到 `BorderRadiusLG`），消息与通知管理器的窗口安全区外边距不再以本地值写入。
  - 可见变化：通知描述文本应用 `FontHeight` 行高（默认 22px），不再使用字体自然行高，多行描述略高。
- Navigation 家族
  - 控件级覆盖（`Controls[NavMenu]`、`Controls[Menu]`、`Controls[MenuItem]`、`Controls[MenuItemGroup]`、`Controls[MenuSeparator]`、`Controls[ContextMenu]`、`Controls[MenuFlyoutPresenter]`）作用于该控件的全部主题读取。NavMenu 的菜单项、分组标题、分隔线、horizontal 底线与子菜单弹层随 `Controls[NavMenu]`；horizontal 与 inline 菜单项 header 为 Token owner 透明，其过渡时长也随 NavMenu。Menu 的 Own Token 继续作用于所有菜单弹层（菜单栏子菜单、上下文菜单、下拉菜单）。
  - NavMenu inline 折叠宽度动画改读 NavMenu 有效的 `MotionDurationMid`（局部 `ThemeConfigProvider` 生效），不再读应用资源并回落 200 ms；Menu 从自身资源作用域查找 `TopLevelMenuItemTheme`，局部提供的主题优先于应用主题。
  - 危险项：`NavMenuNode.IsDanger` / `INavMenuNode.IsDanger`（默认 `false`；投影到公开的 `BaseNavMenuItemHeader.IsDanger` / `IsDangerProperty`）与 `MenuItem.IsDanger` / `MenuItemData.IsDanger`（`IMenuItemData.IsDanger`，默认 `false`）以 `Danger*` / `DarkDanger*` Token 绘制；`NavMenu.DangerItemActiveBg`、`DangerItemSelectedBg` 与 antd 一致默认 `ColorErrorBg`。
  - 新接通的 Token（默认值保持原渲染）：light horizontal NavMenu 顶层项使用 `HorizontalItemSelectedColor`（选中文字与 active bar）、`HorizontalItemSelectedBg`、`HorizontalItemHoverBg`、`HorizontalItemBorderRadius`（默认 0，与 antd 一致；light 顶层项背景在各状态下都透明，只有主题或应用样式给出背景时可见），`HorizontalLineHeight` 作用于菜单项文字，`TopLevelItemPopupMarginToAnchor`（改为 `UniformlyMarginXXS`）为顶层弹层间距；Menu 顶层项使用 `TopLevelItemColor`、`TopLevelItemBg`（改为透明），展开时使用 `TopLevelItemSelectedColor` / `TopLevelItemSelectedBg`；菜单图标间距使用 `Menu.ItemIconMarginInlineEnd`（改为 `UniformlyMarginXXS`）；新增 `Menu.GroupTitlePadding` 取代写死的分组标题内间距 16,8。
  - 控件级覆盖（`Controls[TabControl]`、`Controls[CardTabControl]`、`Controls[TabStrip]`、`Controls[CardTabStrip]`、`Controls[TabItem]`、`Controls[TabStripItem]`）作用于该控件的全部主题读取；共享的页签基础主题、页签滚动视图（溢出按钮、边缘阴影）与溢出菜单随宿主。TabControl 的 Own Token 作用于全部四种页签宿主。页签项从自身资源作用域查找命名主题（`TabItemTheme`、`CardTabItemTheme`、`TabStripItemTheme`、`CardTabStripItemTheme`），局部提供的主题优先于应用主题。
  - `TabControl.InkBarThickness` 变化后墨条立即重新布局，卡片圆角 Token 变化后 CardTabControl / CardTabStrip 页签立即重算（此前都要等下一次选择或尺寸变化）。
  - 控件级覆盖（`Controls[Breadcrumb]`、`Controls[BreadcrumbItem]`、`Controls[Pagination]`、`Controls[SimplePagination]`、`Controls[Tour]`、`Controls[TourStep]`、`Controls[DefaultTourIndicator]`）作用于该控件的全部主题读取；Pagination 与 SimplePagination 共用的页码项随宿主。
  - `Pagination.PaginationMiniQuickJumperInputWidth` 设置小尺寸快速跳转与简洁模式输入框宽度，`Pagination.ItemInputBg` 填充简洁模式输入框，`Pagination.PaginationItemPaddingInline` 改为作用于页码文字（此前写在空的背景边框上，从未生效；默认值改为仅水平方向）。
  - Tour：弹层间距（`Tour.PopupMarginToAnchor` 加步骤 Gap 偏移）在打开期间随 Token 与 Gap 变化重算，关闭期间不再重算；遮罩颜色不再在初始化时复制进步骤，`ColorBgMask` 变化即时作用于打开的 Tour。
  - 可见变化：小尺寸快速跳转输入框宽 44px（antd `controlHeightLG * 1.1`，此前 50px）；四位及以上页码两侧各有 6px 行内内间距。
  - 可见变化：NavMenu Vertical / Horizontal 子菜单弹层内的菜单项改用 `NavMenu.SubMenuItemBorderRadius`（`BorderRadiusSM`，4px，与 antd 一致），此前为 `ItemBorderRadius`（8px）。
- Layout / Container 家族
  - 控件级覆盖（`Controls[Card]`、`Controls[CardActionButton]`、`Controls[CardMetaContent]`、`Controls[Collapse]`、`Controls[Expander]`、`Controls[GroupBox]`、`Controls[Splitter]`、`Controls[SplitView]`、`Controls[Separator]`、`Controls[CompactSpaceAddOn]`、`Controls[Masonry]`）作用于该控件的全部主题读取。Card 网格项、Card 页签内容与 Collapse 面板项是 Token owner 透明部件，读取宿主 Token，`Controls[Card]` / `Controls[Collapse]` 作用于它们；卡片操作区、分隔条手柄与拖拽条随宿主。Card 圆角经 `Controls[Card].BorderRadiusLG` 设置。
  - `Card.ExtraColor` 设置头部 extra 文字色，`Card.ActionsBg` 改为真正填充操作区（此前被模板背景遮蔽）；新增 `Separator.TitleFontWeight`（默认 500，与 antd 一致），并接通 `Separator.HorizontalWithTextGutterMargin`（大号带标题分割线，即 antd 未设尺寸的分割线；antd `md` / `sm` 尺寸外边距优先，对应 AtomUI Middle / Small），取代固定字重与普通外边距。
  - 新增 `Card.RestingShadows`（AtomUI 扩展，antd 无对应 Token）：有边框卡片的静止阴影，供主题预设给卡片设置常驻阴影；默认是与 `CardShadows` 同层数的透明阴影，Borderless 卡片仍为 `BoxShadowsTertiary`，悬停的 hoverable 卡片仍为 `CardShadows`。
  - Token 变化后立即重新布局：Splitter 面板间距（`Splitter.SplitBarSize`，此前每次测量只读取一次）、Separator 标题内间距、边距比例与纵向外间距（`TextPaddingInline`、`OrientationMarginPercent`、`VerticalMarginInline`）。
  - 可见变化：Collapse 与 Expander 内容区按 antd 绘制 `ContentBg`（`ColorBgContainer`），此前透明；ghost 样式的 Collapse / Expander 头部改为透明，此前为 `ContentBg`；页面背景不是容器色时可见（如暗色主题下的 `ColorBgLayout`）。SplitView 窗格默认带打开/关闭动效（`IsMotionEnabled` 跟随 `EnableMotion`，此前除非显式设置否则关闭）；窗格分隔线改为 `ColorBorder` 填充的 `LineWidth` 线条（渲染仍为 1px）。大号带标题的水平 Separator 上下外边距改用 `HorizontalWithTextGutterMargin`（16px），此前为 `HorizontalMarginBlockLG`（24px）。
- Data 家族（列表、树、骨架屏）
  - 控件级覆盖（`Controls[ListBox]`、`Controls[ListView]`、`Controls[TreeView]`、`Controls[Skeleton]` 以及骨架屏占位控件 `Controls[SkeletonAvatar]`、`Controls[SkeletonButton]`、`Controls[SkeletonInput]`、`Controls[SkeletonImage]`、`Controls[SkeletonNode]`、`Controls[SkeletonParagraph]`）现在作用于该控件的全部主题读取。ListBoxItem、ListViewItem、TreeViewItem 标为 Token owner 透明，列表或树的覆盖同样作用于条目、树节点头部与展开按钮及其过渡时长；列表与树的基础主题从 owner 读取全局 Token，Cascader 过滤列表与 Select 候选列表跟随 Cascader / Select。
  - Skeleton 标为 Token owner 透明：被它包裹的内容（Card 与 Dialog 正文、Statistic 数值）保持宿主的 Token owner，`Controls[Card]` / `Controls[Dialog]` 的覆盖（含动效时长）作用于其中的无 identity 部件；`CardGridContent` 出于同样原因标为 Token owner 透明。
  - `ListBox.ItemDisabledColor` / `ListView.ItemDisabledColor` 接通禁用条目文字色，`Skeleton.TitleHeight` 接通标题行高度（默认值不变）；流光画刷跟随显式覆盖的 `Skeleton.GradientFromColor` / `GradientToColor`。新增 `Skeleton.ImageColor`（AtomUI 扩展，默认 `#bfbfbf` 与 antd 相同），用于图片占位图标。`TreeView.DirectoryNodeSelectedBg` / `DirectoryNodeSelectedColor`（antd DirectoryTree）标为保留，暂无视觉效果。
  - 列表条目分割线改由 `LineWidth` 绘制（应用或 Semantic Part 样式设置的 `BorderThickness` 仍整体替换），树节点与展开按钮图标的尺寸与颜色取自树（`IconSize`、`ColorText`）。
  - 可见变化：ListBox 选中项的对勾现为 `ColorPrimary`、`IconSize` 尺寸并应用 `SelectedIndicatorMargin`（其样式此前指向错误元素，从未生效）；禁用树节点的图标与展开按钮改用 `ColorTextDisabled`，此前以 0.3 不透明度弱化。
- Data 家族（头像、时间轴、统计数值、走马灯、图片预览）
  - 控件级覆盖（`Controls[Avatar]`、`Controls[AvatarGroup]`、`Controls[Timeline]`、`Controls[Statistic]`、`Controls[TimerStatistic]`、`Controls[StatisticCountUp]`、`Controls[Carousel]`、`Controls[CarouselNavButton]`、`Controls[ImagePreviewer]`、`Controls[ImageGroupPreviewer]`）现在作用于该控件的全部主题读取。TimelineItem 与 CarouselPage 标为 Token owner 透明，Timeline / Carousel 的覆盖同样作用于条目、时间轴节点与页面内容；组内头像与走马灯箭头保持 Avatar / CarouselNavButton identity。图片预览界面（封面、浮层、查看器、工具栏、标题栏、预览窗口）跟随 `Controls[ImagePreviewer]`。
  - 新增 `Carousel.ArrowOpacity`（静止箭头不透明度，默认 0.2；antd 固定 0.4）与 `ImagePreviewer.ErrorIconSize`（加载失败图标尺寸，默认 48px），均为 AtomUI 扩展，取代主题字面量；`ImagePreviewer.FloatToolbarIndicatorPadding` 默认值改为 0（原仅水平的默认值从未产生视觉效果）。
  - 未设置 `IndicatorColor` 的时间轴节点在主题或 `Controls[Timeline]` 变化时跟随 `ColorPrimary`（默认色此前在模板应用时一次性复制），`Timeline.ItemPaddingBottom*` 变化后条目立即重新测量。
  - 可见变化：走马灯前后切换箭头与边缘的距离改为 `Carousel.ArrowOffset`（8px，antd `arrowOffset`），此前为 `PaginationOffset`（12px）；分页位置变化时箭头边距也会刷新（此前变更通知发给了错误的属性）。
- Data 家族（日历、日期面板、日期与时间选择器）
  - 控件级覆盖（`Controls[Calendar]`、`Controls[LunarCalendar]`、`Controls[DateViewer]`、`Controls[RangeDateViewer]`、`Controls[DatePicker]`、`Controls[RangeDatePicker]`、`Controls[TimePicker]`、`Controls[RangeTimePicker]`）现在作用于该控件的全部主题读取。Calendar 把 Token owner 转发给模板中的 DateViewer，日期格、面板和业务条跟随 `Controls[Calendar]` / `Controls[LunarCalendar]`；Picker 把 owner 转发给弹层 Presenter（位于注册控件 ArrowDecoratedBox 内），日期 Presenter 再转发给其 DateViewer / RangeDateViewer，TimeView 再转发给各列（位于注册控件 ScrollViewer 内），弹层日期面板（日期格、头部、面板文字）、按钮区、TimeView 与改为 Token owner 透明的 TimeViewCell 跟随 Picker：`Controls[DatePicker].ColorPrimary` 与 antd `components.DatePicker.colorPrimary` 一样改变选中日期格的颜色，`Controls[DateViewer]` 的全局 Token 不再作用于 Picker 弹层。弹层外框与 Calendar Header 的选择框保持各自身份。共享的 InfoPickerInput 主题读取具体 Picker 的全局 Token；范围箭头与激活条的 Own Token 经实际 `RangeDatePicker` / `RangeTimePicker` 终端设置。
  - `TimePicker.ButtonsMargin` 现在设置时间选择器按钮区的间距（此前借读 `DatePicker.ButtonsPanelMargin`，默认值相同），`TimePicker.PeriodHostWidth` 设置上午/下午列宽；时间单元读取所属 Picker 的全局 Token，不再借读 ListView 的 Own Token（默认值相同）。新增以下 AtomUI 扩展取代主题与代码中的字面量，默认值均不变：`Calendar.FullCellMargin`、`FullCellPadding`、`FullCellBorderThickness`、`RangeBarGap`、`RangeBarLabelPadding`；`LunarCalendar.MarkerSize`、`MarkerMargin`、`MarkerCornerRadius`；`DateViewer.HeaderBorderThickness`、`FooterBorderThickness`、`WeekNumberOpacity`；`DatePicker.HeaderBorderThickness`；`TimePicker.ItemMargin`。Calendar 业务条标签使用 `FontSizeSM` 与 `ColorTextLightSolid`，不再写死 12px 白色文字。
  - Picker 的根 `BorderBrush` 经 `HostBorderBrush` 投射到输入框，不再写入本地值；范围箭头的尺寸与颜色取自 Picker；激活条厚度变化后重新定位到输入框底边；禁用时间单元的样式改为指向单元的内容呈现器；Calendar 业务条移除后不再被保留（此前每个业务条与标签都绑定在业务条面板上）。
  - 可见变化：Picker 不再裁剪输入框的焦点阴影，聚焦时的焦点环（`InputActiveShadow`、`InputErrorActiveShadow`、`InputWarningActiveShadow`）完整显示在 Picker 四周，范围 Picker 也一样（此前 DatePicker / TimePicker 只露出一小段，范围 Picker 完全不可见）。指针在弹层中预览日期或时间时，预览写入的输入框文字为 `ColorTextPlaceholder`（对应 antd `-input-placeholder`）；其余情况下弹层打开期间输入框保持 `ColorText`，禁用文字与此前一样为 `ColorTextDisabled`。
- Popup
  - Popup 动效（`MotionDurationMid`、`EnableMotion`）跟随 `Controls[Popup]`，弹层宿主（`OverlayPopupHost`、`PopupRoot`）的文本默认值跟随承载 Popup 的控件；Tooltip 与 Popover 缩放原点按框体实际绘制的圆角内缩，不再读取根 `BorderRadius` / `BorderRadiusLG`，控件级圆角覆盖会移动原点（默认圆角下原点不变）。
  - Popup 承载的内容（下拉候选项、弹层框体）现在继承宿主控件的 Token owner，`Controls[X]` 的覆盖（包括动效时长）作用于 X 的下拉弹层；`Controls[Popup]` 仍作用于 Popup 自身的阴影、圆角和锚点间距。
- Theme
  - 写在 ControlTemplate 元素上的 Token 读取（`{atom:XxxTokenResource}`、`{atom:SharedTokenResource}`）现在与 `DynamicResource` 一样取 Template 优先级，触发样式（`:pointerover`、`:disabled`、类与属性选择器，包括应用样式）可以覆盖它们；非触发的样式 Setter 仍不能覆盖，模板外的读取优先级不变。
  - 变换类 Token 值（`ImmutableTransform`，例如 `RibbonBadge.CornerTransform`）按矩阵格式化（`1,0,0,0.75,0,0`），不同变换不再共用同一规范文本，覆盖值可往返解析。
  - 可见变化：原先被这些读取遮蔽的状态样式生效。暗色 NavMenu 的分组标题使用 `NavMenu.DarkGroupTitleColor`，不再是 `GroupTitleColor`；LunarCalendar 的调休上班标记使用 `LunarCalendar.WorkdayMarkerColor`，不再是 `HolidayMarkerColor`。

- 展示类剩余控件
  - 仅当显式设置 QRCode.Color=null 时，点阵回退到该二维码的有效 ColorText（含透明度）并随局部主题更新，不再固定为纯黑；显式非空 Color 仍优先，正常主题设置的非空默认画刷保持原有路径。
  - Transfer 装饰框、筛选图标和间距，Drawer 覆盖层，Spin 指示器/提示/遮罩，Result 文本与内容，Empty 预设图形和描述，QRCode 边框，链接/选区文字，BorderBeam 及默认焦点装饰读取各自有效全局 Token。Drawer 局部主题发布会即时刷新覆盖层，关闭时释放资源桥接；嵌套已注册控件保留自身身份。
  - Result 状态图标在改变图标 Token 的主题发布（例如切换暗色）后保持状态颜色与尺寸：状态画刷与尺寸以可撤销的模板值投递，不再覆盖图标自身主题值；自定义 `Icon` 显式设置的 `FillBrush`、`StrokeBrush`、`Width`、`Height` 保持不变。
  - 可见变化：HyperLinkTextBlock 保持透明默认背景，使着色、悬停和选中表格行的底色可见；仅显式应用 Background 绘制到已有文本节点，默认主题不消费 ColorBgContainer。Transfer 搜索图标颜色及筛选框外间距跟随穿梭宿主；既有几何与动画端点保持不变。

## 6.2.15

`2026-11-15`

📖 [Migration Guide](docs/releases/6.2.15-api-changes.md) · [中文迁移指南](docs/releases/6.2.15-api-changes.zh-CN.md)

- Breaking Changes
  - 自定义 `IForm` 实现须补齐 `ValidateAsync(FormValidateOptions, CancellationToken)` 重载，并检查本地化默认提示与校验反馈。[迁移指南](docs/releases/6.2.15-api-changes.zh-CN.md#form-校验契约)
  - 星级提示改用桌面 `Rate.ToolTips`。`AbstractRate` 及其共享派生控件不再提供该属性。[迁移指南](docs/releases/6.2.15-api-changes.zh-CN.md#rate-提示)
  - 同时导入两个命名空间时，请限定桌面文本输入基类的名称。虚方法声明移至共享基类后重新编译派生类，并检查自定义模板、属性所有者及模型程序集查找。[迁移指南](docs/releases/6.2.15-api-changes.zh-CN.md#共享控件基类与类型转发)
  - Carousel 在控件隐藏、脱离、禁用、应用停用或窗口最小化时暂停自动播放。[迁移指南](docs/releases/6.2.15-api-changes.zh-CN.md#carousel-自动播放)
  - ListBox、ListView 和 Transfer 的 Tab 与方向键将焦点落在条目。依赖容器、组标题或复选框接收焦点的自定义主题和测试需要调整。[迁移指南](docs/releases/6.2.15-api-changes.zh-CN.md#列表键盘焦点)
  - 同步升级相关包与 Generator，重新编译生成注册的消费方，并重新发布裁剪与 NativeAOT 应用。[迁移指南](docs/releases/6.2.15-api-changes.zh-CN.md#生成注册)
- Form
  - 支持按字段或静默校验、读取逐字段报告和处理 `SubmitFailed`。新增 `RequiredText` 标记，并提供英语、简体中文、繁体中文和巴西葡萄牙语语言包的校验文案。
- Button、Slider 和 Rate
  - Button 新增 `Success`、`Warning` 配色和 `Rectangular` 形状。
  - Slider 可用 `IsDotsVisible` 显示刻度点，并通过 `IsSnapToMarksOnly` 吸附到标记。
  - Rate 支持只读，也可单独关闭悬停预览。
- TreeView、Transfer、ComboBox 和 Mentions
  - TreeView 在容器回收后保留展开、选中和勾选状态，支持跨视口键盘导航与跨未实现行的 Shift 范围选择。#541
  - 勾选级联覆盖整棵数据树，TreeView 和 Transfer 开启虚拟化后仍保留 `CheckedItems`。
  - 候选行回收后保持高亮对齐，ComboBox 按可见候选项导航，Mentions 的预选、键盘和指针导航跳过禁用候选项。#541
  - 恢复 ListBox、ListView 和 Transfer 的键盘焦点入口，方向键每次移动一项，焦点描边绘制在条目内侧。
- DataGrid、TabControl 和 Segmented
  - 修复分数缩放下滚动偏移落入相邻槽位之间时的崩溃。#540
  - TabControl 和 TabStrip 的选中指示线对齐从右向左布局中的镜像标题。
  - Segmented 的选中滑块和过渡维持在轨道内边距区域内。
- 共享控件
  - 新增支持起始、末尾和中间截断的共享 `AbstractEllipsis` 基类。
  - 使用 `DragTranslation` 预览 FloatButton 拖动位移，并通过 `CommitDragTranslation()` 将位移提交到锚点偏移。
  - 装饰容器新增 `ArrowAnchorOffset`，内部虚拟化堆叠面板支持将滚动项对齐到起始边。
  - 组合徽标可以将装饰目标交由内部徽标挂载，避免重复更改同一目标的父级。
- 控件性能
  - 降低 Icon、Button、Pagination、进度指示器和输入控件的创建与运行开销。隐藏图标暂停动效，文本度量复用结果，ToggleSwitch 通过渲染变换实现动画。
  - 逐项插入 NavMenu 内置条目的总开销随条目数线性增长。

## 6.2.14

`2026-11-13`

📖 [Migration Guide](docs/releases/6.2.14-api-changes.md) · [中文迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md)

- Breaking Changes
  - Dependencies：要求 Avalonia 12.1.6。固定在 12.1.5 的应用须先升级 Avalonia 再安装 AtomUI 6.2.14，详见[迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md#avalonia-依赖升级到-1216)。
  - Skeleton 将 `AbstractSkeleton` 移到共享程序集，旧活动动画层改用微光块标记。请检查自定义缓动、启停入口和单独段落的默认宽度。[迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md#skeleton-基类移到共享层)
  - Space 将 `SpaceItemsAlignment` 移到 `AtomUI.Controls`。请重新编译使用 `Space.ItemsAlignment` 的程序集。[迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md#spaceitemsalignment-换了命名空间)
  - Card 将 `Extra`、`Cover`、`IsLoading` 等属性字段改为声明在共享基类 `AbstractCard`。请重新编译按 6.2.13 编译的程序集。[迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md#card-属性字段移到-abstractcard)
  - Empty 和 Result 分别将 `Description`、`Icon` 放宽为 `object?`。请调整按原类型读取的代码，并重新编译依赖旧签名的程序集。[迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md#emptydescription-与-resulticon-改为-object)
  - Empty 的 `EmptyDescriptionStyle` 改为作用于 `ContentPresenter`，请调整 Setter 的目标类型。[迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md#empty-description-semantic-part-改为内容呈现器)
  - 键盘与主题调整了焦点 Token、Tab 顺序及日期时间选择器的确认规则，请检查自定义主题和键盘自动化。[迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md#键盘焦点和选择器交互)
  - Watermark 的文字默认跟随宿主主题，主题提交触发的动效在首帧内收束。[迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md#watermark-和主题动效)
  - 注册组身份随版本变更。请同步升级相关包与 Generator、重新编译生成代码消费方，并重新发布裁剪/NativeAOT 应用。[迁移指南](docs/releases/6.2.14-api-changes.zh-CN.md#生成的注册身份)
- TreeView 和 TreeSelect
  - 新增键盘导航，区分活动节点与已选节点。TreeView 扩展选区时保留已选成员，TreeSelect 可先浏览下拉树，再用 Enter 或 Space 提交。#535
- 键盘焦点
  - 采用 Ant Design 风格焦点描边，调整输入控件的 Tab 顺序。ComboBox 清除按钮和 NumericUpDown 可通过键盘到达，树和菜单的已选活动项保留描边。
- DatePicker 和 TimePicker
  - 按显示格式解析键入日期，支持从输入框导航弹层面板，以及通过 Enter、Escape 和键盘确认范围。
  - 确认时提交面板显示的时间，仅对悬停预览使用灰色文字。
- ComboBox、Select 和 Dialog
  - 统一 ComboBox 占位符颜色，新增键盘清除和清除 Semantic Part，保持下拉离场期间的筛选内容稳定。#534
  - 清空响应式多选后移除残留的“+ 0 …”标签。#537
  - 点击 Dialog 内容弹层时保留焦点，提升 Dialog 层级时保持挂载。#532
- DataGrid 和 Card
  - 滚动时保留行拖动，拖出视口边缘时继续自动滚动。#536
  - 在分界线外绘制冻结列阴影，并让阴影偏移随高 DPI 正确缩放。
  - Card 仅在加载期间创建骨架。
- 内容、布局和动效
  - Empty 支持自定义图片和描述，Result 支持自定义图标和等待状态，ProgressBar 支持自定义信息区内容。
  - Space 支持配置换行和主轴分布，Badge 新增内容和描边选项，Tag 新增描边样式。
  - 每组 Skeleton 共用一条微光动画。SpinIndicator 增加自定义动画入口，MarqueeLabel 增加启动延迟和悬停控制。
  - Watermark 支持跟随主题的文字颜色与字体选项。
- 图片加载
  - AsyncImage 支持按视口懒加载，栅格图片解码尺寸可按覆盖模式计算。
- 启动与主题
  - 减少 JIT 启动等待，缩小语言定义与启动注册的生成代码。从应用作用域解析根主题，减少 Token 和资源查询分配。
- TextArea
  - 未设置 `Height` 且被父容器拉伸时填满可用高度，`Lines` 只决定自然高度。（Gitee IKV2LQ）
- Windows 渲染与 Splash
  - Windows 渲染循环改按 DWM 合成节拍出帧，Spin、Skeleton 等合成动画不再跳帧。Splash 不确定进度按渲染帧推进。
- 构建与 NativeAOT
  - Release 包在 net8.0、net10.0 之外新增 `net11.0` 资产，支持使用 SDK 11 构建。net8 裁剪、NativeAOT 和兼容桥接后端改为跟随 SDK 选定的官方引擎，不再绑定固定 SDK 版本。#538
  - 修复生成的包定义在 Native8 发布时被阻断，并保持 6.2.14 之前构建的包与 ILLink8 后端及桥接兼容。

## 6.2.13

`2026-11-06`

📖 [Migration Guide](docs/releases/6.2.13-api-changes.md) · [中文迁移指南](docs/releases/6.2.13-api-changes.zh-CN.md)

- Breaking Changes
  - Dependencies：要求 Avalonia 12.1.5。固定在 12.1.4 的应用须先升级 Avalonia 再安装 AtomUI 6.2.13，详见[迁移指南](docs/releases/6.2.13-api-changes.zh-CN.md)。
  - Registration：生成的 `ControlPackageGroup_*` 身份随程序集版本变化。请同步升级相关包与 Generator、重新编译消费方并重新发布裁剪/NativeAOT 应用，详见[迁移指南](docs/releases/6.2.13-api-changes.zh-CN.md)。
- Avalonia 与 Wayland
  - 升级到 Avalonia 12.1.5，移除上游已修复的 Wayland 共享时钟兼容路径；Wayland 帧节拍与初始缩放校验成员契约并记录应用状态。
  - 上游已修复选区前景色刷新，输入控件直接使用 Avalonia `TextPresenter`；`PART_TextPresenter`、`input` Semantic Part 及选择/密码行为不变。
- DataGrid
  - 新增 `SelectTriggerType="Row"`：点击行内任意位置改变选择，`Extended` 下普通点击切换单行、Shift 范围选择；`SelectIndicator` 默认值与 `Cell` 语义不变。#418
  - 编辑器 OneWay 绑定副本保留 ElementName 来源，并移除公共编辑路径中的反射绑定构造。
- Select
  - 多选模式下保留被当前筛选隐藏的已选值。#531
- Masonry
  - 修复 Measure 约束宽度与 Arrange 最终宽度不一致且子项尺寸依赖宽度时的永久布局循环。
  - 重新布局不再对既有项做位置滑动；新项仍淡入（仅限扩展视口范围内），移除项仍原位淡出。
- NavMenu 与 Popup
  - 菜单与 Inline 子菜单整体合成透明度，修复菜单背景淡出后项目背景仍显眼的问题。
- Gallery
  - 侧边栏折叠后在 Header Action 与第一个导航项之间保留间距，默认跟随 `UniformlyMarginXXS`，也可通过 `GalleryShellOptions.CollapsedSidebarHeaderSpacing` 配置；请移除产品侧的边距绕过以免间距叠加。
  - 修复 Avalonia 12.1.5 下 Gallery NativeAOT 发布与性能工具构建。

## 6.2.12

`2026-11-04`

📖 [Migration Guide](docs/releases/6.2.12-api-changes.md) · [中文迁移指南](docs/releases/6.2.12-api-changes.zh-CN.md)

- Breaking Changes
  - Motion：弹层组件统一默认入场/离场动效，关闭请求可能异步完成；依赖宿主已拆除的逻辑须等待 `Closed`，或禁用相应动效。详见[迁移指南](docs/releases/6.2.12-api-changes.zh-CN.md)。
  - ComboBox：空数据源现在默认显示空态，设置 `IsShowEmptyIndicator="False"` 可保留原显示方式，详见[迁移指南](docs/releases/6.2.12-api-changes.zh-CN.md)。
  - DataGrid：默认 `SelectIndicator` 模式下普通单元格点击保留选择；需要点击单元格选择时设置 `SelectTriggerType="Cell"`，详见[迁移指南](docs/releases/6.2.12-api-changes.zh-CN.md)。
  - Registration：生成的 `ControlPackageGroup_*` 身份随程序集版本变化。请同步升级相关包与 Generator、重新编译消费方并重新发布裁剪/NativeAOT 应用，详见[迁移指南](docs/releases/6.2.12-api-changes.zh-CN.md)。
- Motion
  - 为选择器、Picker、自动完成、按钮及子菜单的配置 owner 提供 `OpenMotion`/`CloseMotion`，按组件确定方向与原点；显式 null 禁用对应方向，直接使用的 Popup 默认仍无动效。
  - 保留应用 Style/绑定覆盖，默认定义按实例隔离，更换弹层、重建模板或脱离时释放旧宿主、转发订阅与合成资源。
  - 禁用动效时收敛正在播放的请求，并保持 overlay 与原生弹层呈现一致。
- ComboBox 与 Empty
  - 为空源及筛选无匹配提供自定义空态内容、内容模板与内边距；Gallery 通过专用 Semantic Part Style 展示定制。
  - Empty 重新挂树时恢复插画，主题资源暂缺时保留已有图片，避免空态图片被清空。
- DataGrid
  - 通过指示器控制选择时保留 current 单元格、焦点与编辑能力；`Cell` 模式继续支持 Ctrl/Shift 选择。
- DatePicker 与 TimePicker
  - 修复绑定迁入共享输入主题后，右侧附加内容模板、图标与 Form 反馈未正确显示的问题。
- Window
  - 修复 Windows 无装饰置顶窗口进入全屏后无法渲染的问题，覆盖恢复及窗口样式生命周期处理。#528
- Gallery
  - 修复 AXAML 元素名称绑定，在构建期收集示例源码，并补充日期范围分隔符示例。

## 6.2.11

`2026-11-01`

📖 [Migration Guide](docs/releases/6.2.11-api-changes.md) · [中文迁移指南](docs/releases/6.2.11-api-changes.zh-CN.md)

- Breaking Changes
  - FloatButtonGroup：即使 `IsOpen` 设置了本地值或绑定，trigger 交互现在也会更新状态，并开始触发 `Clicked`/`Opened`/`Closed`。请检查受控状态处理，详见[迁移指南](docs/releases/6.2.11-api-changes.zh-CN.md)。#518
  - DataGrid：字段 schema、本地字段及 descriptor 的签名增加可编辑与写回参数。请重新编译消费方，并显式为源端编辑启用可写字段，详见[迁移指南](docs/releases/6.2.11-api-changes.zh-CN.md)。
  - Registration：生成的 `ControlPackageGroup_*` 身份随程序集版本变化。请同步升级相关包与 Generator、重新编译消费方，并重新发布裁剪/NativeAOT 应用，详见[迁移指南](docs/releases/6.2.11-api-changes.zh-CN.md)。
  - Gallery 打包：移除 `EnsureAppImageLauncher.ps1`，请用仓库内 AppImage、DMG 和 zip 打包脚本替代原辅助脚本及外部 AtomUITools 调用，详见[迁移指南](docs/releases/6.2.11-api-changes.zh-CN.md)。
- DataGrid
  - 单元格与整行行内编辑经 `IDataGridEditableSource` 提交；本地字段支持 setter 和标量转换，校验字段是否可写，并在值无效时保持编辑状态。
  - 支持可写本地源的行拖拽排序，显示目标行及插入位置反馈，并修复拖拽影子行布局。#519
  - 行重排后保持视口位置，拖至首行的目标行立即可见。#522
  - 数据换代时清除旧滚动意图，视口变大后收敛偏移，并修复滚动回退、删行及收起详情后的偏移错误。#520 #521
  - 修复 Shift 选区、当前行投影、`ScrollIntoView`，以及挂起键盘导航覆盖后续鼠标选择的问题。
  - 同步嵌套列分组、对齐冻结分组表头、避免重复计算冻结列宽度，并让右冻结列左缘手柄调整该列自身。
  - 丢弃容器时释放行、列头与筛选弹层绑定，并在快照过期重启后恢复展开分组。
- FloatButton
  - Hover 模式下，指针从 trigger 移向菜单时保持菜单打开。#516
  - 禁用的 group 忽略 trigger 交互，同步打开状态绑定及生命周期事件。#518
- Resource Lifecycle
  - ColorPicker、ButtonSpinner 和 NavMenu 脱离可视树时释放全局输入及共享 Flyout 订阅。#517
- Localization
  - 缓存语言目录未命中并跳过非 enum 键，避免资源查找中的重复反射分配。
- Registration and Build
  - 为受支持且实际执行链接的 iOS/Android Mono 应用物化 TypeMap 注册，包括 iOS partial linking。
  - NuGet 打包脚本新增可选 `VersionOverride`，默认版本来源仍为 `AtomUIVersion`。
- Gallery
  - 使用仓库内脚本生成 Windows zip、Linux AppImage 和 macOS DMG，并统一一次发布中的构建后缀。
  - 固定并校验外部打包工具，保留签名身份，校验下载、安装包配置及上传产物。

## 6.2.10

`2026-10-30`

📖 [Migration Guide](docs/releases/6.2.10-api-changes.md) · [中文迁移指南](docs/releases/6.2.10-api-changes.zh-CN.md)

- 破坏性变更
  - 动效：公共动效类型由 `AtomUI.MotionScene` 移至 `AtomUI.Animations`；移除 `IMotion`、`MotionSpiritType`、动效 Actor（`BaseMotionActor`、`BaseLayoutAwareMotionActor`、`MotionActor`、`LayoutAwareMotionActor`、`IMotionActor`）以及基于 Actor 的 `Run`/`RunAsync`。`AbstractMotion` 改为抽象类，通过 `Build(MotionBuilder, in MotionContext)` 描述、`PlayAsync(Control)` 播放，`Duration`/`Easing` 默认值改为跟随主题 Token；详见 [6.2.10 迁移指南](docs/releases/6.2.10-api-changes.zh-CN.md)。
  - 控件：Popup、Flyout、FlyoutHost、ContextMenu、TreeView 的 `OpenMotion`/`CloseMotion` 改用 `AtomUI.Animations.AbstractMotion`；Badge、Collapse、Expander、Dialog、Drawer、FloatButton、Message、Notification、NavMenu、TreeView、TreeSelect、Transfer 主题中的动效模板部件更名；详见 [6.2.10 迁移指南](docs/releases/6.2.10-api-changes.zh-CN.md)。
  - Window：`WithAtomUIDefaultOptions()` 在 Windows 上改为优先 `RedirectionSurface`，需要 `AcrylicBlur`、`Mica` 的应用须自行把 `WinUIComposition` 排在前面；详见 [6.2.10 迁移指南](docs/releases/6.2.10-api-changes.zh-CN.md)。
  - 注册：生成的 `ControlPackageGroup_*` 标识随 6.2.10 程序集版本变化。请同步升级 AtomUI 包与 Generator、重新构建预编译消费方，并重新发布裁剪/NativeAOT 应用；详见 [6.2.10 迁移指南](docs/releases/6.2.10-api-changes.zh-CN.md)。
- 动效
  - 动效直接作用于控件，由帧驱动并写入合成层变换通道，不再需要 Actor 包装；反向请求从当前呈现值连续接续，不再重新开始。
  - 通过 `Motion.IsVisible`/`Enter`/`Leave` 与新增的 `ContentViewport` 声明显隐与展开收起动效，新增 `SequenceMotion` 与 `ParallelMotion`。
  - 布局动效只失效动画中的视口，并只重新排列尺寸变化的祖先，消除子菜单、Expander、Collapse、TreeView 展开时的逐帧整窗重绘。
  - 修复展开前内容短暂暴露自然高度，以及准备期间重入导致旧请求覆盖新布局的问题。
- Popup
  - 窗口型 Popup 改用与 Overlay Popup 相同的 `BoxShadowsSecondary` 阴影，内容与锚点的距离保持不变。
  - 窗口型 Popup 的阴影区域在 Windows、X11、Wayland、macOS 上把指针输入交给下方内容，包括其他应用程序。
- Window
  - Windows 优先使用 `RedirectionSurface`，消除 live resize 时的对向边缘错帧与白屏。
  - 恢复 Windows 10 在 `RedirectionSurface` 下激活态的左、右、下边框。
  - Wayland 在首次布局前预测窗口缩放，消除启动约 250 ms 后的整窗重排。
- Dialog 与 Drawer
  - 模态遮罩与抽屉动画期间合成缓存的窗口内容，在实测 Wayland Gallery 上每帧渲染线程耗时降低约 70%。
  - 无放置目标的对话框从面板中心缩放。
- NavMenu
  - Inline 折叠宽度动画改由原生时钟驱动，移除 16 ms 定时循环。
- Wayland
  - 默认按预计上屏时间提交已准备好的 EGL 帧；可通过 AppContext 开关 `AtomUI.Experimental.WaylandFramePacing` 关闭。
- DataGrid
  - 行未填满表格时，右键空白区域可打开上下文菜单。
- 文档
  - 增加中英文设计语言与主题定制规范。

## 6.2.9

`2026-10-25`

📖 [Migration Guide](docs/releases/6.2.9-api-changes.md) · [中文迁移指南](docs/releases/6.2.9-api-changes.zh-CN.md)

- 破坏性变更
  - 注册：生成的 `ControlPackageGroup_*` 标识随 6.2.9 程序集版本变化。请同步升级 AtomUI 包与 Generator、重新构建预编译消费方，并重新发布裁剪/NativeAOT 应用；详见 [6.2.9 迁移指南](docs/releases/6.2.9-api-changes.zh-CN.md)。
- Splash
  - 恢复完整卡片阴影，将静态阴影与动画内容分开缓存，同时保留卡片内容裁剪和外观定制入口。
- 字体与打包
  - 将 `AtomUI.Fonts.AlibabaPuHuiTi` 纳入正式 NuGet 发布，包含现有普惠体 3.0 Regular 字体。
  - 显式标记的字体包首次发布时，仅在 NuGet 确认没有任何已发布版本后省略不存在的历史基线；已有包继续执行普通基线校验，网络错误仍中止发布。
- 文档
  - 增加 Headless 与 xUnit 测试接入指南。#512

## 6.2.8

`2026-10-21`

📖 [Migration Guide](docs/releases/6.2.8-api-changes.md) · [中文迁移指南](docs/releases/6.2.8-api-changes.zh-CN.md)

- 破坏性变更
  - 注册：生成的 `ControlPackageGroup_*` 标识随 6.2.8 程序集版本变化。请同步升级 AtomUI 包与 Generator、重新构建预编译消费方，并重新发布裁剪/NativeAOT 应用；详见 [6.2.8 迁移指南](docs/releases/6.2.8-api-changes.zh-CN.md)。
  - Window Token：新增 Windows 10 边框 Token 后，部分既有 `WindowTokenKind` 与 `WindowTokenKey` 枚举数值改变。请重新编译自定义主题及资源消费方，将持久化或硬编码的 Token 数字改为具名成员；详见迁移指南。
- DashedBorder
  - 将子元素裁剪更新移到绘制前，修复显示缩放变化时的崩溃，同时保留圆角裁剪与分数缩放下的边框对齐。
- Window
  - 恢复 Windows 10 CSD 窗口缺失的顶边，匹配激活/非激活颜色，并在高 DPI 下保持一个物理像素；其他平台和窗口状态继续使用平台边框。
- ImagePreviewer
  - 修复快速连续点击旋转时角度倒转、来回摆动，保持旋转连续。
- TypeMap 与构建
  - TypeMap 发布默认支持 .NET 10 及后续稳定版本，取消 SDK/补丁白名单；Browser 使用 SDK 选择的 ILLink/WASM 工具链，保留映射转换、ABI 与消费产物校验。#510
  - 构建工具允许向后续运行时主版本前滚，最低工具版本改为 TypeMap 引入的 10.0.0。

## 6.2.7

`2026-10-20`

📖 [Migration Guide](docs/releases/6.2.7-api-changes.md) · [中文迁移指南](docs/releases/6.2.7-api-changes.zh-CN.md)

- 破坏性变更
  - 启动：`UseAtomUI` 应用配置改为在平台服务就绪后、Application 构造前执行。回调副作用及异常发生在平台 setup 阶段，不再发生于登记调用期间；详见 [6.2.7 迁移指南](docs/releases/6.2.7-api-changes.zh-CN.md)。
  - 注册：生成式注册组标识随 6.2.7 程序集版本更新。请同步升级 AtomUI 包和 Generator、重新编译消费方，并重新发布裁剪/NativeAOT 应用；详见迁移指南。
  - 主题资源：AtomUI 默认资源现在优先于独立应用 Style 子项的资源。有意通过 `Style.Resources` 覆盖全局同键资源的应用，须将覆盖移到 `Application.Resources`；普通 Setter 与局部作用域优先级保留。详见迁移指南。
- 主题与本地化
  - 在 App.axaml 声明 FluentTheme 时保留 AtomUI 窗口装饰，显式声明 Application.Resources 根字典时保留语言资源。#506 #507
  - 保留应用显式覆盖及原有合并字典次序；切换期间复用主题/语言 Provider，并完整清理部分挂载失败。
  - 增加 AtomUI 与其他框架主题集成的正式开发者指南。
- 启动与 Core
  - 防止普通模块配置间接构造 AvaloniaObject 时，在平台初始化前创建 Dispatcher，造成持续的动画与定时器卡顿。
  - 保留后台主题准备、每个 Application 实例的配置隔离及 Initialize 前的内核提交；增加按需独立原生进程验收入口，检查启动顺序与稳态定时器行为。
- 控件与动效
  - IconButton 与 ToggleIconButton 直接提交父模板驱动的初始外观，修复 Tag 关闭图标首帧前景色；重挂载和更换模板后仍恢复后续正常过渡。
  - ToggleSwitch、Segmented、TabControl、TabStrip、RadioButton、ListBox、ListView、ComboBox、Carousel、Pagination、Breadcrumb 以及 IconButton/ToggleIconButton 的初始状态改为直接提交；首次显示、重新挂载和重新应用模板不再补播选中、尺寸或外观过渡，后续用户操作仍保留原有时长与缓动。
  - ToggleSwitch 默认文本按实际字形轮廓垂直居中，兼容字体回退与 shaping offset。

## 6.2.6

`2026-10-19`

📖 [Migration Guide](docs/releases/6.2.6-api-changes.md) · [中文迁移指南](docs/releases/6.2.6-api-changes.zh-CN.md)

- 破坏性变更
  - 启动与主题：将 AtomUI 配置入口移到 `AppBuilder.UseAtomUI`，要求应用类接入生成式启动挂接，将旧 Extras Splash 替换为框架管理的 `AtomUI.Controls` Splash，引入分阶段包加载和生成式编译主题注册，并将启动包清单升级到版本 2。应用和生成式消费方请按 [6.2.6 API 迁移指南](docs/releases/6.2.6-api-changes.zh-CN.md) 完成迁移。
  - 注册：六个控件包公开生成的 `ControlPackageGroup_*` 类型名随 6.2.6 程序集标识变化，字体包也开始参与注册管线。请同步升级 AtomUI 包与 Generator，重新编译已编译的消费方，并重新发布裁剪/NativeAOT 应用；详见迁移指南。
  - 依赖：最低要求 Avalonia 12.1.4。固定使用 12.1.3 的应用须先升级 Avalonia，再安装 AtomUI 6.2.6；详见迁移指南。
- 启动与 Core
  - 通过分阶段注册、主题惰性编译和生成式注册，减少启动工作量、分配与主题/资源初始化成本。
  - 修复主窗体首个渲染批次后的 Splash 交接，并共享 Wayland 调度时钟，避免动画定时卡顿。
  - 针对 Avalonia 12.1.4 更新 Wayland 兼容路径，改为校验调度后端和时钟结构，不再硬编码程序集版本。
  - 隔离 Avalonia Grid 测量临时缓存，避免仍存活的 Grid 保留已关闭 Dialog；检测到上游已清理测量缓存时自动跳过兼容处理。
- Cascader
  - 对齐 Ant Design 键盘导航并修复搜索焦点路由。#502
- NumericUpDown、Skeleton 与 Window
  - 修复 NumericUpDown 清除按钮命中及步进按钮方形布局。
  - 改用样式驱动 Skeleton shimmer，并观察异步动画异常。
  - 修复 `TitleBarFrameBackground` 更新问题。
- Dialog、ImagePreviewer 与 SplitView
  - 修复 Dialog 遮罩自然尺寸恢复、单轴状态隔离和缩放偏移。#499
  - 统一 ImagePreviewer 缩放变换并修正成员布局检查。
  - 修正 SplitView 动效属性与滚动条 owner 注册。
- 控件与 Gallery
  - 修正共享控件和桌面控件中样式属性与路由事件的 owner 注册类型。
  - 修复 TreeView 的 `ItemsSource` 回放暴露临时选择、勾选与 Form 值变更，导致 TreeSelect 重复上报 Form 值的问题；保留回放完成前的连续修改与嵌套换源，并把值相等的旧节点重映射为新实例。
  - 修复 TextMate 分词状态被并发访问导致 Gallery 代码高亮偶发缺失的问题。
  - 复用 Gallery 路由配置并延迟创建命令和计时器，降低启动开销。
- 构建与依赖
  - 新增 `buildTransitive/AtomUI.CompiledThemes.targets`，并在 `tools/net10.0` 中携带编译主题构建任务加载的 Avalonia 程序集；字体包开始携带注册载荷。
  - 将支持的 Avalonia 依赖和包消费方 fixture 升级到 12.1.4。

## 6.2.5

`2026-10-10`

📖 [Migration Guide](docs/releases/6.2.5-api-changes.md) · [中文迁移指南](docs/releases/6.2.5-api-changes.zh-CN.md)

- 破坏性变更
  - 注册：六个控件包公开生成的 `ControlPackageGroup_*` 类型名随版本变化。请同步升级 AtomUI 包、重新编译已编译的消费方，并重新发布裁剪/NativeAOT 应用；详见 [6.2.5 API 迁移指南](docs/releases/6.2.5-api-changes.zh-CN.md)。
- Window
  - 修复应用主题切换后窗口内容背景未更新的问题，同时保留透明窗口行为和显式设置的后备背景。#496

## 6.2.4

`2026-10-07`

📖 [Migration Guide](docs/releases/6.2.4-api-changes.md) · [中文迁移指南](docs/releases/6.2.4-api-changes.zh-CN.md)

- Breaking Changes
  - TimePicker 和 RangeTimePicker：`IsNeedConfirm` 默认启用、24 小时制，普通滚动默认只浏览。需要旧模式时显式设置，并复核提交/Now 时机；详见 [6.2.4 API 迁移指南](docs/releases/6.2.4-api-changes.zh-CN.md)。
  - TimePicker 主题：调整列宽、单元格内边距与循环滚动模板；自定义主题及滚动假设需按迁移指南复核。
  - 包与注册：Release 在 `net10.0` 之外恢复 `net8.0`，增加 .NET 8 裁剪/AOT 构建资产。请同步升级 AtomUI 包、重编译预编译消费方并重新发布裁剪/AOT 应用；构建前提及平台限制见迁移指南。
- TimePicker
  - 分离提交值、候选值和悬停预览；显式确认统一提交有效候选，关闭确认时在关闭或失焦提交。
  - 新增 `IsChangeOnScroll`，时/分/秒循环选择保持居中，列内焦点滚动不再推动外围页面。
  - 修复无效文本、外部值更新、范围端点切换和钉住弹层重复确认；Gallery 示例同步展示实际提交值。
- ColorPicker
  - 为 ColorPicker 和 GradientColorPicker 增加可选 `IsNeedConfirm`，提供本地化确认和取消操作。
  - 草稿编辑与清除可取消，渐变草稿独立，有效输入仅提交一次；保留默认同步模式。
- NativeAOT、构建与打包
  - 仅 .NET 8 目标使用兼容依赖后端；现代目标使用匹配的官方 TypeMap 引擎，并自动转换受支持的预编译 .NET 8 包输入。
  - 将构建工具统一到 AtomUI.Toolchain，校验包的框架与内容契约，工具运行文件不进入应用输出。
  - 修复无 Generator 引用测试项目的冷构建/并行构建错误，避免重复导出导入的本地化 Catalog。
- Gallery
  - 修复分数缩放下 ShowCase 布局循环导致 Form 标签消失；DateViewer 延迟示例初次只物化一项。

## 6.2.3

`2026-10-05`

📖 [Migration Guide](docs/releases/6.2.3-api-changes.md) · [中文迁移指南](docs/releases/6.2.3-api-changes.zh-CN.md)

- Breaking Changes
  - Calendar：将 `CalendarCellType` 替换为 `DateViewerCellType`，`CalendarCellContext` 改为继承 `DateViewerCellContext`；自定义单元格上下文和模板需要重新编译。详见 [6.2.3 API 迁移指南](docs/releases/6.2.3-api-changes.zh-CN.md)。
  - DatePicker：移除旧 `CalendarView` 公共类型，迁移并密封 `DateSelectedEventArgs`，密封 `ChoosingStatusEventArgs`；请按迁移指南使用共享面板契约。
  - Theme 与 Token：替换旧日期面板模板和 Semantic Part 目标，移除过时的 DatePicker Token 键，将 `RangeCalendarSpacing` 更名为 `RangePanelSpacing`，并调整生成的 Calendar/DatePicker Token 枚举值。请重新编译自定义主题并使用具名 Token 成员，详见迁移指南。
  - Registration：六个控件包中版本相关的生成 `ControlPackageGroup_*` 标识变化；请重新编译生成注册消费方并重新发布 trimming/NativeAOT 应用，详见迁移指南。
- DateViewer、Calendar 与 DatePicker
  - 新增独立 DateViewer 和 RangeDateViewer，支持日期、周、月、季度、年选择，Compact/Content 展示、强类型模板、原子范围和 Semantic Part 专用样式。
  - Calendar、LunarCalendar 与 DatePicker 共享日期面板，保留 Calendar 业务 Header、农历内容和范围条。
  - 改进日期面板几何、Today/焦点视觉、周格式与语言切换，统一范围高亮和端点圆角。
  - 修复 RangeDatePicker 端点轮换、弹层锚点、反向 Hover 预览和关闭/重开后的部分确认；保持复用的确认按钮和时间控件可交互。
- 输入与窗口生命周期
  - 防止跨窗口指针输入改变 Rate、Slider、TimePicker、ButtonSpinner、ToolTip 和 TreeView 拖拽状态；禁用、卸载和窗口关闭时安全释放临时状态。
  - 移除 CandidateList、Select 和 Cascader 下拉项继承的分隔线。
- Watermark 与布局
  - 修复 Watermark 本地化 Glyph 资源、owner 挂载及主题/语言更新；跳过无效和完全裁剪的平铺项，同时保持旋转、交错和镜像相位。
  - 修正 Rate、ToggleSwitch、Segmented、Skeleton、ColorBlock 和 Popup 阴影/箭头布局的最终 Bounds 几何，覆盖 Margin 和缩放。
- Gallery 与 Generator
  - 新增本地化 DateViewer 示例和 Semantic Part 预览。
  - 修复 ShowCase 延迟物化和占位视觉，改进放大内容边界、覆盖层与命中，同时保留滚动行为。
  - 缓存生成的注册描述符，减少启动工作并保持注册契约。

## 6.2.2

`2026-09-30`

📖 [Migration Guide](docs/releases/6.2.2-api-changes.md) · [中文迁移指南](docs/releases/6.2.2-api-changes.zh-CN.md)

- 破坏性变更
  - Packaging：产品包现在只提供 `lib/net10.0`；面向 `net8.0` 的应用与类库必须改为 `net10.0` 并使用 .NET 10 SDK。详见 [6.2.2 API 迁移指南](docs/releases/6.2.2-api-changes.zh-CN.md)。
  - 注册与主题：以生成的 TypeMap 替换 Unit/Plan/Sidecar AOT 注册 ABI，移除旧注册、单主题 provider 和资产 Schema 契约。第三方控件包必须使用 v6.2.2 生成器重建；迁移步骤见指南。
  - 构建与平台元数据：退役 `AtomUI.LinkedRegistration*` 资产及自定义主题平台元数据，改用 `AtomUI.Registration.targets` 与标准平台 Attribute。自定义构建导入和主题作者需按指南迁移。
  - 生成 Token 与桌面注册：移除未声明 Own Token 的控件所对应的生成 Token key 类型及 `UseAllDesktopControls()`；DataGrid 和 WindowTitleBar Token 枚举数字值发生变化。集成代码需重建，并改用 `UseDesktopControls()` 和 Token 成员名称；详见迁移指南。
- DataGrid
  - 增加顶部/底部分页区域的额外内容与模板，以及控制页大小选择器显示的 `IsShowPageSizeSelector`。
- Button、WindowTitleBar 与 Steps
  - 恢复 Button 键盘焦点环，并对齐 WindowTitleBar AddOn 与 caption 按钮的几何尺寸。
  - 修复 Steps 自然尺寸测量，同时保留连接线。
- Flyout、FloatButton 与 RibbonBadge
  - 支持通过键盘触发 Flyout 和 FloatButton 组的展开与收起。
  - 修复 RibbonBadge 折角绘制坐标。
- Dialog、Motion 与 Gallery
  - 将 Dialog 遮罩动效移至合成器并统一 Zoom 状态。
  - 增加 Gallery 示例放大与 DataGrid 分页示例，更新 Badge 示例和 Gallery 品牌图形。
- NativeAOT、构建与依赖
  - 以 TypeMap 管线替换 linked registration 与裁剪流程，改进反射裁剪并缩小生成的 Token 描述符。
  - 桌面裁剪与 NativeAOT 发布兼容后续 .NET 10 补丁工具链，Browser 继续使用固定工具链。
  - 将 Avalonia 升级到 12.1.3。

## 6.2.1

`2026-09-22`

📖 [Migration Guide](docs/releases/6.2.1-api-changes.md) · [中文迁移指南](docs/releases/6.2.1-api-changes.zh-CN.md)

- 破坏性变更
  - Pagination：固定导航容器与 Semantic Part marker 池由 11 个缩减为 9 个，同时将可见页码窗口与快速跳页行为对齐 Ant Design。依赖旧数量的快照、自动化或主题工具需要同步更新；迁移说明见 [6.2.1 API 变更示例](docs/releases/6.2.1-api-changes.zh-CN.md)。
- Pagination
  - 新增可通过指针与 Enter 键触发的向前/向后快速跳页项、本地化自动化名称、默认 5 页跳转，以及 `IsShowLessItems=true` 时的 3 页跳转。
  - 新增 `IsShowLessItems` 与 `IsShowPrevNextJumpers`；页码窗口变化时复用稳定导航容器，保持 hover/focus 过渡连续。
  - 新增 `SizeChangerTemplate` 与 `PaginationSizeChangerContext`，允许应用替换默认 page-size ComboBox，同时继续由 Pagination 管理状态并保留 TwoWay binding。
- Menu
  - 防止键盘导航到叶子项时打开空子菜单，并在集合动态变化后正确协调钉住或延迟填充的子菜单状态。
- Steps
  - 修复垂直副标题叠印，并让 Inline hover 背景与 Panel 裁剪正确跟随 Steps 类型。
- Message 与 Notification
  - 管理器激活时重新激活窗口反馈层，使跨管理器反馈层叠顺序保持确定。
- Gallery
  - 修复登录 Form 的选项行布局。
  - 保持 ColorPicker Semantic Part 触发器完整显示在钉住弹层上方，并新增 Pagination 自定义 size changer 示例。

## 6.2.0

`2026-09-18`

📖 [Migration Guide](docs/releases/6.2.0-api-changes.md) · [中文迁移指南](docs/releases/6.2.0-api-changes.zh-CN.md)

- 破坏性变更
  - SearchEdit：将公共 `SearchEditButtonStyle` 枚举重命名为 `SearchButtonType`。`SearchButtonStyle` 名称和枚举值保持不变，请更新 C# 与 XAML 中的枚举类型引用。详见[6.2.0 API 变更示例](docs/releases/6.2.0-api-changes.zh-CN.md)。
  - OtpLineEdit：移除 `SeparatorInterval`。设置 `Separator` 后会在每个相邻 cell 之间显示分隔符；自定义内容使用 `SeparatorTemplate`，整体间距使用 `OtpLineEditToken.CellGap`。详见迁移指南。
  - Button：移除 `CustomBackground`，改用标准 `Background` 和 `BorderBrush` 属性。详见迁移指南。
  - ProgressBar：移除受保护的 `AbstractGeneralProgressBar.DrawIndicatorBar` 辅助方法；自定义派生控件需要自行实现绘制或使用模板/Semantic Part 样式。
  - Separator：移除 `AbstractSeparator.DashStyle` 和 `DotStyle`；需要标准虚线定义时使用 `SeparatorRail.DashStyle` 和 `SeparatorRail.DotStyle`。
  - Theme manager：增加 `IThemeManager.SemanticParts` 语义部件 registry 属性。自定义实现必须增加该属性，内置 `ThemeManager` 无需改动。详见迁移指南。
  - Notification：移除旧的八参数构造函数以及 `CardExpiredPollingInterval` / `CleanupPollingInterval` 属性；生命周期调度器现在是唯一的过期协调器。
  - Notification 管理器：新增 `IMessageManager.DestroyAll()` 和 `INotificationManager.DestroyAll()`；自定义实现需要增加这些方法。
  - Transfer：将受保护的 `BuildSourcePanelSource` 和 `BuildTargetPanelSource` 返回类型改为 `IReadOnlyList<IItemKey>?`；自定义派生控件需要更新重写方法和调用方。
  - Notification Token：移除 `NotificationMarginBottom`、`NotificationContentMargin` 和 `HeaderMargin`；生成的 Token 枚举值按当前源码声明生成。
- Semantic Part 与 Gallery
  - 为输入、导航、数据展示、反馈和布局控件族增加生成式 Semantic Part 契约和专用样式入口。
  - 为 Popup、Dialog、Drawer、Tour 和 ImagePreviewer 增加跨视觉根高亮与 Gallery 预览，修复 owner 作用域样式和本地化目录一致性。
  - 增加 ComboBox、Splash、GroupBox、Expander、DataGrid、Menu、TabControl、TabStrip、NumericUpDown 等控件的语义示例。
  - 修复 sticky tab 提升更新与模板销毁竞态导致访问已释放视觉部件的问题。
- Popup、Dialog 与 Theme
  - 修复 Dialog、Drawer、PopupConfirm、Menu 和 Picker 控件的钉住遮罩所有权、跨窗口弹层路由、语义作用域跟踪和根表面定制。
  - 修复主题源码命名空间漂移，将 Semantic Part 预览契约统一放在公共 `AtomUI.Theme` 命名空间。
- 异步、动效与缓存
  - 防止异步展开/搜索加载的并发重复生产，正确区分显式取消，并修复有界主题缓存的完成发布竞态。
  - 改进反馈堆叠、Masonry 动效、Segmented 选中滑块过渡以及不可见控件的任务关停行为。
- 本地化、构建与 AOT
  - 让生成的设计 Token 枚举与当前源码声明保持一致；新增或重命名 Token 属性属于 v6.2.0 API 表面变更。
  - 恢复 canonical XLIFF 单元排序并补齐 Gallery 葡萄牙语（巴西）目录覆盖。
  - 增加以上一 NuGet 版本为基线的 API 与包布局发布门禁，并使用 content-addressed 仓库构建任务工具集避免过期 MSBuild 程序集。
  - 保持 linked registration、trimming 和 NativeAOT Gallery 验证路径与扩展后的语义控件表面一致。

## 6.1.9

`2026-09-11`

📖 [Migration Guide](docs/releases/6.1.9-api-changes.md) · [中文迁移指南](docs/releases/6.1.9-api-changes.zh-CN.md)

- 破坏性变更
  - Build：AtomUI MSBuild 任务改为通过 SDK 编译器适配器在单次运行的 .NET 进程中执行，不再从影子副本进程内加载 `AtomUI.Build.Tasks`。构建工具以 `net10.0` 程序集交付，因此消费方项目需要使用 .NET 10 SDK 构建；原有的进程内加载入口和影子目录结构不再保留。产品库目标框架不变。迁移示例见 [6.1.9 API 变更示例](docs/releases/6.1.9-api-changes.zh-CN.md)。
- DataGrid
  - 修复单选行在行之间切换时需要点击两次的问题。#461
  - 修复排序后回收单元格泄漏排序状态的问题。#462
  - 修复动态设置右冻结列数量不生效的问题。
- Motion、Collapse、Expander 与 NavMenu
  - 以共享执行器统一内容展开与收起动效：同步驱动完整高度与透明度插值、稳定内容裁剪、反转连续性，并由单一执行所有者和单一时钟驱动。修复手风琴在展开收起与快速切换分支时的闪烁和抖动。
- Window 与 ImagePreviewer
  - 修复全屏标题栏 Logo 重复挂载导致的崩溃。
  - 修复 ImagePreviewer 预览窗口标题栏按钮无法点击的问题；Windows 标题栏 AddOn 按钮与开关按钮几何对齐托管 caption button，同时保留 Linux/macOS 视觉。
- Avatar 与图片加载
  - 通过新增的 `SvgConformanceMode` 选项支持含重复 id 的安全本地 SVG 资源：`Compatible`（默认）容忍重复 id，`Strict` 将其判定为 `InvalidImageData`。
  - 将文字测量、缩放与居中移入模板，修复 Avatar 在短文本、临界宽度和超长文本下的文字居中问题。
- BorderBeam
  - 新增 `Count` 属性，在单一动画时钟和 Presenter 内绘制多条等距光束。
  - 修复未设置 `Outset` 时的默认边框几何，使流光贴合内容边界。
  - 补充多光束、悬停触发光束与自定义容器 Gallery 示例。

## 6.1.8

`2026-09-08`

📖 [Migration Guide](docs/releases/6.1.8-api-changes.md) · [中文迁移指南](docs/releases/6.1.8-api-changes.zh-CN.md)

- 破坏性变更
  - DataGrid：以基于 Range 的 `IDataGridSource`、不可变 `DataGridQuery`、`DataGridSelectionState` 和 `CurrentRowKey` 契约替代集合型 `ItemsSource` 与可变 CollectionView 状态。本地集合必须包装为 `DataGridLocalSource<T>`，远端数据源需实现 `IDataGridSource`；列查询改为通过 `FieldId` 和 Source Schema 绑定，不再使用成员路径排序/过滤 API。
  - 图片加载：以封闭的 `ImageSource` 类型层次及其构造器替代 `ImageLoadSource` 工厂；将 `ImageCacheMode` 拆分为 `ImageCacheReadPolicy` 与 `ImageCacheStoragePolicy`；加载结果改用 `ImageLoadOrigin`、`ImageSourceValidation` 和内容身份描述缓存与校验状态。
  - 主题：具体 `[ControlDesignToken]` 类型现在必须为 `sealed`；需要共享继承时必须引入显式标记的抽象 Token 层。`ColorPickerToken` 现已封闭，不能继续派生。迁移示例见 [6.1.8 API 变更示例](docs/releases/6.1.8-api-changes.zh-CN.md)。
- DataGrid
  - 新增基于本地或远端 Range Source 的不可变查询、分页、分组展开与声明式选择状态，支持有界 Viewport 加载、取消、Snapshot 校验和远端能力接口。#455
  - 修复排序后选中行样式丢失，并在数据变化时正确重置 Viewport Range 与自动行高估值。#454 #457
- 图片加载与 ImagePreviewer
  - 新增封闭的强类型图片来源模型、来源校验、内容寻址缓存、独立的缓存读取/存储策略以及更安全的 borrowed image 所有权。
  - 新增 `ImageSwitchMode.Immediate` 和 `WaitForLoaded`，并修复快速切换预览时过期加载覆盖当前图片的问题。#450
- Window 与导航
  - 新增 `Window.IsTitleVisible`，改进标题栏 Logo 的实时回退行为，并扩充 Gallery 标题栏示例。#451
  - 统一 NavMenu 指针和键盘激活顺序，保护可重入选择变化，并恢复 Pressed 视觉与动效 Easing。#452
- Select 家族
  - 修复 Select、TreeSelect 和 Cascader 多选模式的 Prefix 间距，并统一 Select、AutoComplete 与 Mentions 的空结果提示。
- NativeAOT、Browser Gallery 与构建
  - 保留 trimmed/NativeAOT 应用跨项目和 binary-only 依赖的 linked-registration 闭包。#453
  - 普通 Browser Gallery 构建继续启用原生 WebAssembly 链接，确保运行时包含 SkiaSharp 原生资产。
  - 修复 NuGet 发布产物上传路径，将 canonical XLIFF 统一为单个末尾 LF，并新增 VSTest 临时目录自动清理且不收集崩溃 Dump。
- Gallery、依赖与平台
  - 降低 ShowCase Masonry 在窗口缩放过程中的闪烁。
  - 将 Avalonia 升级到 `12.1.2`，并简化平台相关项目接线。

## 6.1.7

`2026-09-02`

- DataGrid
  - 修复启用网格线和冻结列时左上角表头在行表头旁额外绘制列分隔线的问题。
- TextBox
  - 修复 `SizeType=Small` 与自定义高度 TextBox 的布局，使输入框架正确跟随共享尺寸 Token 或本地高度。
- Button 和 Browser Gallery
  - Browser 环境下的桌面控件改用共享的 Button、DropdownButton 和 IconButton 主题资产，不再维护 Browser-only override 副本，使 Button 家族在不同目标上的视觉表现保持一致。
- 文档
  - 刷新 README 赞助者致谢信息。

## 6.1.6

`2026-08-29`

📖 [Migration Guide](docs/releases/6.1.6-api-changes.md) · [中文迁移指南](docs/releases/6.1.6-api-changes.zh-CN.md)

- 破坏性变更
  - Avatar：将 `Avatar` 和 `AbstractAvatar` 移至 `AtomUI.Controls`；以强类型 `Source`、`FallbackSource` 和 `RequestOptions` 替代 `Src`、`BitmapSrc`；将 `TextRenderTransform` 调整为内部 API；并将生成的 Avatar Token API 移至 `AtomUI.Controls.DesignTokens`。`CardMetaContent.Avatar` 现在使用基础控件包中的 Avatar 类型。
  - ImagePreviewer：以包含不可变 `ImagePreviewItem` 的 `ItemsSource` 替代 `Source`、`Sources`、`FallbackSource`、`MaxConcurrentLoads` 及预览器专用的 source/loader 契约，图片来源统一使用 `ImageLoadSource`。并发改为通过应用级 `UseImageLoading` 配置，标题解析器需接受 `in ImagePreviewTitleResolveContext` 并读取 `context.Item`。
  - 输入控件：`LineEdit` 不再继承 AtomUI `TextBox`；`LineEdit`、`TextBox` 和 `TextArea` 现在共享公开基类 `AbstractTextInput`。`OtpLineEditCell` 及其生成的单元格 Token API 调整为内部实现；OTP 外观应通过 `OtpLineEdit` 和共享输入框架契约配置。迁移示例见 [6.1.6 API 变更示例](docs/releases/6.1.6-api-changes.zh-CN.md)。
- 图片加载、Avatar 与 ImagePreviewer
  - 新增应用级统一图片加载管线，提供 `AsyncImage`、强类型 URI/文件/资源/存储/字节/流/图片来源、请求选项、加载状态、进度与错误事件、有界并发、优先级以及编码/解码缓存。
  - 新增安全的网络 SVG 加载，并提供重定向、响应大小、图片尺寸和凭据转发限制；同时强化取消、缓存所有权以及附加/分离生命周期行为。
  - 将 Avatar 和 ImagePreviewer 迁移到统一管线，支持缩略图/回退来源、重新加载、封面与当前图片加载状态、不可变预览项和稳定的标题元数据。
- 输入控件与 Form
  - 以 `AbstractTextInput` 和 `InputControlFrame` 统一 TextBox、TextArea、LineEdit 与 OTP 输入的校验、状态、尺寸、外观变体、AddOn 和反馈架构。
  - 编辑期间保持 TextBox 输入框架宽度稳定，并在模板和生命周期变化后保留校验反馈订阅。
- Steps、Masonry 与导航
  - 新增 Steps `Panel` 类型及 Filled、Outlined 变体，提供 Token 化表面和响应式布局行为。
  - 新增 Masonry `StableColumns` 和 `Reflow` 布局策略，默认使用稳定列，同时避免图片解码与布局反馈循环，并恢复最终宽度测量和加载骨架布局。
  - TreeView 重新附加到可视树后恢复节点绑定；NavMenu 临时弹层关闭时保留选择；语言切换后重新测量 ToggleSwitch 内容。
- TabControl 和 TabStrip
  - 修复 overflow 页签关闭行为：遵循最终生效的 `IsClosable`，统一转发到控件 owner 的关闭流程；关闭被拒绝或取消时保留源页签和菜单项，并确保 `Items` 与 `ItemsSource` 路径下的 `Closing`/`Closed`、选择状态和集合语义一致。
- Window 与平台
  - 新增公开的 `WindowTitleBarButton` 和 `WindowTitleBarToggleButton`，用于实现标题栏 AddOn 操作。
  - 修复 Windows 实时调整窗口大小时的合成回退对齐，以及 macOS 录屏或显示几何变化后的 caption button 位置。
- Motion、Popup 与生命周期
  - 控件实际不可见时暂停周期性动画、计时器和视觉工作，恢复可见后从当前状态继续。
- 构建、打包与本地化
  - 从按内容键控的影子副本加载 MSBuild Task，避免重复构建时使用过期 Task 程序集或发生依赖冲突。
  - 将托管构建输出迁移到 `.artifacts`，并在消费项目树中隐藏语言包实现文件。

## 6.1.5

`2026-08-21`

- Dialog、Drawer 和 MessageBox
  - 新增 `Dialog.IsMaskClosable`（默认 `true`）和 `MessageBoxOptions.IsMaskClosable`，控制点击模态遮罩是否关闭弹窗；`IsClosable` 仍只控制头部关闭按钮，设为 `false` 时遮罩点击会被忽略。
  - 让 Dialog 或 Window Drawer 内容中的 Popup、Flyout、MenuFlyout、ToolTip、ContextMenu 和带 Popup 控件始终留在所属 Window 的 `TopLevel`，位于模态内容之上并保留正常 light-dismiss 层级，包括 DataGrid 过滤弹层。
  - 直接实例化的 Dialog 默认居中，与 `DialogOptions` 和静态 Dialog API 保持一致，同时保留显式 `Custom` 锚点和偏移语义。
  - Dialog 关闭动画期间保持完整 Surface 内容附着，使文本、输入控件、Footer 操作和阴影同步完成动画与释放。
- Popup
  - 新增可选的 `Popup.SurfaceBackground`，默认值为 `null`。设置非空 Brush 时启用 host-owned surface；内置 Flyout、ToolTip、ContextMenu、选择器、Picker、菜单、Tour 和 ColorPicker 家族继续使用既有 content-owned surface，不重复绘制 frame 表面。
- ToolTip
  - 新增 `TextWrapping`（默认 `Wrap`）和 `TextTrimming` 附加属性，长提示文本在 `ToolTipMaxWidth` 内换行，而不是被裁剪。
  - 允许以 `ToolTip` 实例作为 `Tip` 时覆盖宿主的呈现属性；实例上显式设置的呈现属性优先，未设置时回落到宿主。
  - 将 `IsOpen` 视为声明式的期望打开状态，与 `Tip` 就绪状态和宿主挂载状态协调，而不是设置即打开的边沿触发行为。
- Window 和 WindowTitleBar
  - 统一逻辑树中各标题栏的宿主行为与 CSD 几何；内容区标题栏获得标题按钮、拖动和双击行为，但不拥有尺寸提示。
  - 隐藏 AtomUI 标题栏时保留 `WindowDecorations.Full`，仅隐藏绘制层，避免留下标题栏高度的空白带。
- 候选交互
  - 统一 Select、AutoComplete、ComboBox、Cascader 和 Mentions 的指针与键盘候选导航，使高亮项与 `Enter` 提交目标保持一致；指针移动仍不会提交选择。
- NativeAOT 和 Build
  - 按程序集 identity 和契约 hash 规范化 linked-registration Sidecar 输入，优先使用正式 Project 或 Package Sidecar，再回退到 metadata extraction；发现冲突 manifest 时直接报告，而不是向 linked build 输入重复注册计划。
  - 在隔离的 .NET task host 中运行 linked-registration、Localization 和主题资产 MSBuild Task，避免不同构建之间发生 Task 依赖与加载上下文冲突。

## 6.1.4

`2026-08-18`

📖 [Migration Guide](docs/releases/6.1.4-api-changes.md) · [中文迁移指南](docs/releases/6.1.4-api-changes.zh-CN.md)

- 破坏性变更
  - SearchEdit：以 `SearchRequested` 替代 `SearchButtonClick`。事件处理器需迁移到 `SearchRequestedEventArgs`，从中读取查询文本快照以及 `Button` / `EnterKey` 触发来源；Enter 现在默认发起搜索，可通过 `IsSearchOnEnterEnabled=false` 禁用。
  - Localization：移除 `LanguageCatalogAttribute`、`LanguageCatalogDescriptor` 和 `TranslationBundleDescriptor` 的 `ContractVersion`，包括 Descriptor 构造参数；移除 `AtomUILanguageContractVersion` 和 `AtomUIRequireVerifiedLanguageContract`；并以 `AtomUIBuildTasksAssembly` 替代自定义构建任务路径覆盖属性 `AtomUILocalizationBuildTasksAssembly`。自定义 Catalog 和语言包需改用稳定 Catalog Key 与源文本 fingerprint，并基于 6.1.4 重新构建。迁移写法见 [6.1.4 API 变更示例](docs/releases/6.1.4-api-changes.zh-CN.md)。
- AOT、Generator 和 Build
  - 为 trimming、NativeAOT 和 WebAssembly AOT 应用新增编译期 linked registration。AtomUI 现在根据 C# 和 AXAML 使用情况生成静态注册计划，保留所需控件包资源，并通过有界的包级 fallback 处理动态场景，不进行运行时程序集扫描。
  - 新增构建期 linked-registration sidecar 和包 manifest；普通构建不加载 publish analyzer，Gallery 普通构建不再隐式执行 publish 工作，并减少重复生成的 Descriptor Factory。
  - 为第三方控件包新增 `ControlPackageRegistrationEntryAttribute` 和默认包粒度注册；真正可独立裁剪的控件族可以显式启用目录粒度。
  - 集中维护 NuGet 发布清单，将 `AtomUI.Desktop.Controls.Extras` 纳入扩展包 build、pack 和产物校验，并在项目没有 AXAML 输入时跳过主题资产生成。
- Window 和导航
  - 为 `Window` 新增 `IsMinimizeCaptionButtonVisible` 和 `IsMaximizeCaptionButtonVisible`，补齐最小化、最大化、关闭、全屏和置顶 caption button 的独立可见性控制，同时继续由平台能力和窗口状态决定操作是否有效。
  - 修复 Wayland 启动时原生标题栏闪现；避免 trimmed Window 应用保留完整 Ant Design 图标目录；为标题栏 Logo 与 LeftAddOn 新增 Token 化间距。
  - NavMenu 新增可配置的折叠 Tooltip，支持节点级内容、Header fallback、Placement 和延迟设置。
  - 修复 Tab Header 进入 overflow menu 后丢失模板的问题，保持 `TabControl.HeaderTemplate` 和 `CardTabStrip.ItemTemplate` 渲染一致。#430
- 数据录入和 DataGrid
  - Select 将 pointer hover 和键盘导航统一到同一个 active candidate，使 Single、Multiple 和 Tags 模式下的高亮项与 Enter 提交目标保持一致。
  - 修复非编辑 ComboBox 重新打开后键盘焦点丢失的问题，使连续使用 Down 和 Enter 仍能更新选中项。#428
  - 修复 `ItemsSource` 为空时 DataGrid Star 列宽未按有限 Header viewport 正确分配的问题。
- Gallery
  - 为桌面和浏览器 Gallery Shell 新增响应式内容断点、Metadata 布局和侧边栏折叠行为。
  - Icon Gallery 新增实时筛选和一键复制图标名称，并提供本地化成功或失败反馈。

## 6.1.3

`2026-08-08`

📖 [Migration Guide](docs/releases/6.1.3-api-changes.md) · [中文迁移指南](docs/releases/6.1.3-api-changes.zh-CN.md)

- 破坏性变更
  - Theme：自定义主题和控件包需要从手工维护 Token/Theme 注册迁移到生成式控件包 descriptor 和 `Themes/**/*.axaml` 资源清单，并在主题 schema 冻结前通过 `Application.UseAtomUI(...)` 完成注册。主题 builder、attribute、descriptor 和状态中的字符串算法 ID 需要改为 `ThemeAlgorithm` 枚举值。
  - Localization：已移除 `LanguageCode`、`LanguageVariant`、语言 Provider/Pool 和 ThemeManager 语言注册 API，请迁移到 `LanguageTag`、Catalog enum、XLIFF 2.1 资源、`UseLanguages()` 和生成式模块注册。Catalog enum 成员名和 XLIFF unit ID 现在是稳定契约 identity；应用与静态语言包必须一起重新构建，不能混用原数字 ID Catalog 与新 Key Catalog。
  - Upload：移除 `Upload.IsOpenFileDialogOnClick`，改用 `UploadDropZone.IsOpenFileDialogOnClick` 和 `SourceKind`；以 `AllowedFileTypes` 替代 `Upload.Accepts`；移除旧 drop 事件和仅 URI 文件契约；自定义集成需迁移到强类型 source、input batch、admission 和 completion 契约，并以 `Files` 作为唯一状态所有者。
  - Timeline：新增水平 `Orientation`，以逻辑方向 `Start` / `End` 替代 `TimelineMode.Left` / `Right`，并将 `IndicatorLeftModeMargin` / `IndicatorRightModeMargin` 重命名为 `IndicatorStartModeMargin` / `IndicatorEndModeMargin`。
  - Tag：以 `TagVariant`（`Filled`、`Solid` 或 `Outlined`）替代 `IsBordered`；可选择标签场景请使用新的 `CheckableTag` / `CheckableTagGroup` 选择 API。
  - Separator：`SizeType` 从 `SizeType` 改为 `CustomizableSizeType`，并实现 `ICustomizableSizeTypeAware`；`Custom` 间距由控件实例或其所在样式负责。迁移写法见 [6.1.3 API 变更示例](docs/releases/6.1.3-api-changes.zh-CN.md)。
- Calendar 和 DatePicker
  - 新增 Calendar 控件，支持日期、月份和年份视图、Mini/Fullscreen 密度、自定义 Header 和 Cell、周数显示、日程通知、范围条、禁用日期组合、键盘导航及自动化访问。
  - DatePicker 新增可切换 picker 模式以及 `MinDate` / `MaxDate` 范围约束。
- Localization、Generator 和 Build
  - 以生成式 XLIFF 2.1 Catalog、强类型资源扩展、应用 bootstrap 和不可变语言快照替代运行时语言 Provider，同时保留现有 `{atom:XxxLangResource Key}` XAML 用法。
  - 新增静态语言包构建契约、active/dormant 模块生成式注册、verified/deferred 包 manifest、局部覆盖和 Catalog 校验；注册流程不依赖运行时程序集扫描或 XLIFF 解析，并保持 NativeAOT 兼容。
  - 为 AtomUI 各模块新增官方葡萄牙语（巴西）`pt-BR` 语言包，并在 Gallery 中支持语言切换。
- Theme
  - 将主题定义和生成式控件主题 manifest 编译为完整、不可变的根级与局部快照，原子发布主题变化，并按规范化内容 digest 复用等价主题缓存。
  - 对齐 Ant Design Token 语义、完整控件 Token 快照和组合输入控件状态，包括生成式 exact control identity、资源 key 以及 Effective Global/Own Token 访问。
- Upload
  - 将文件选择、目录选择、拖放和程序化输入统一到跨平台准入管线，使用强类型文件 source 所有权、串行批次和确定性终态。
  - 新增目录策略、遍历限制、数量溢出策略和快照错误报告，并统一 picker 与 drop 输入的 `IsMultipleEnabled` 行为。
  - 加固替换、取消、清理和上传进度收尾；已接收 source 会保留到执行退出，任务进入终态后不再更新进度。
- 导航和选择控件
  - Menu 新增 `IsScrollEnabled`，支持可滚动的弹出菜单。
  - NavMenu 新增层级条目组合、可折叠侧边栏 Header，改进内联折叠显示，并在 Items 替换时清理过期选择。
  - Segmented 新增垂直和圆角变体、键盘导航及动态选项加载。
  - OptionButtonGroup 新增垂直布局；Timeline 新增水平布局和逻辑 Start/End/Alternate 放置模式。
- 数据录入、数据展示和通用控件
  - Tag 新增 Filled/Solid/Outlined 变体、预设/状态/自定义颜色处理、CheckableTag 以及支持单选和多选的 CheckableTagGroup。
  - Slider 新增多 Handle 值和单个 Handle 禁用状态。
  - Button 新增 `IconWidth` 和 `IconHeight`；Steps 新增 `ItemHeaderForeground`、`ItemSubHeaderForeground` 和 `ItemRailBackground` 语义样式属性。
  - TextBox 和 TextArea 使用文本 viewport metrics 改进 OverflowTip 判断，恢复 Separator 预设间距，并新增 Gallery Drawer 表单示例。
  - 新增 LunarCalendar，支持农历日期换算、节气、传统节日、节假日/调休标记和可配置的周末高亮。
- Window、DataGrid、Gallery 和依赖
  - 新增 Window 标题栏 add-on facade，并修复 ImagePreviewer 从客户端装饰 overlay 路由工具栏请求的行为。
  - 修复 DataGrid 行重排重置崩溃、集合移动和重排生命周期问题，并减少重排路径中的内存分配。
  - 补充打包版本 Gallery Developer Tools 所需的运行时依赖。
  - Avalonia 从 `12.1.0` 升级到 `12.1.1`；该补丁依赖升级不要求 AtomUI 源码迁移。

## 6.1.2

`2026-07-27`

- Theme 和 Gallery
  - 新增通用 `ThemePreference` 枚举，支持 `Light`、`Dark` 和 `System`。
  - Gallery 外观菜单新增浅色、深色和跟随系统模式；跟随系统时会随操作系统浅深色变化自动切换。
- Dialog、Drawer 和 Window
  - 修复 overlay Dialog 和 Drawer 的 mask 没有完整覆盖绘制窗口 chrome，或因此改变窗口内容几何的问题。
- Splitter
  - 修复交叉轴无限约束时测量结果不为有限尺寸的问题。

## 6.1.1

`2026-07-25`

📖 [Migration Guide](docs/releases/6.1.1-api-changes.md) · [中文迁移指南](docs/releases/6.1.1-api-changes.zh-CN.md)

- 破坏性变更
  - ListView：将选择状态从可替换的 Avalonia `ISelectionModel` 调整为只读 `IListViewSelection` 门面。直接设置 `Selection`、`SelectedItem`、`SelectedItems` 或 `SelectedValue` 的代码，需要迁移到 `SelectedIndex` 或 `Selection.Select` / `Selection.Deselect` / `Selection.Clear` / `Selection.SelectAll`；`SelectionChanged` 事件参数改为 `ListViewSelectionChangedEventArgs`，并移除旧的 `ListCollectionViewChangedEventArgs` 类型。`ListItemData.IsSelected` 已移除，`ListItemData`、`GroupListItemData` 和 `SelectOption` 从 record 调整为 class。迁移示例见 [6.1.1 API 变更示例](docs/releases/6.1.1-api-changes.zh-CN.md)。
- Window 和 Dialog
  - 修复 macOS modal dialog window 的标题栏和 resize 区域行为，避免窗口内外出现重复 resizer，并稳定点击 owner 外区域时的 modal 闪动。
  - 修复 Wayland dialog/window resize 过程中尺寸约束丢失、窗口突然变大、fractional scale 边框和 mask 错位的问题。
  - 修复 Windows CSD dialog/window resize、背景预热、frame dark mode 和最小高度约束，避免原生边界与绘制装饰不同步。
  - 统一 Window 平台 chrome 管理边界，保持 Windows、macOS、Wayland、X11 和其他 Linux 装饰逻辑分离。
- WindowTitleBar
  - 新增 `WindowTitleBar.TitleAlignment` 和 `Window.TitleAlignment`，支持 `Auto`、`Left`、`Center`、`WindowCenter`、`Right` 标题对齐模式。
  - 修复 Windows/Linux 下 logo 与 left add-on 的排列顺序、Windows caption button 光标和标题栏 padding。
- ListView、Select 和 Transfer
  - 修复过滤、分组、分页和重复数据项场景下选择状态与数据视图索引错位的问题。
  - 新增 `ItemKeySelector` 和 `SelectedIndexes`，让 ListView 可以按稳定业务 key 和 source index 维护选择状态。
- DataGrid
  - 修复 DataGrid template 重新应用后分页器没有回放当前页、页大小和总数的问题。
- ImagePreviewer
  - 修复预览 dialog 打开时的 resize motion、标题居中和背景稳定性问题。
- Drawer、ScrollViewer 和基础布局
  - 修复 Drawer mask 没有覆盖可见窗口 frame 的问题。
  - 修复 fractional scale 下子像素溢出导致 auto scrollbar 错误显示的问题。
  - 修复 SplitButton arrange 过程中子元素 bounds 不稳定的问题。
- Gallery、文档和构建
  - 移除 Gallery 中内置 API 和 Design Token metadata table sidecar，LLMS 文档不再引用这些 Gallery 表格。
  - 将可复现的 generated files 从仓库跟踪中移除，并修复生成 theme asset manifest 时的 CRLF 输出问题。

## 6.1.0

`2026-07-20`

📖 [Migration Guide](docs/releases/6.1.0-api-changes.md) · [中文迁移指南](docs/releases/6.1.0-api-changes.zh-CN.md)

- 破坏性变更
  - Dialog 和 MessageBox：围绕异步 Session 重建静态展示和宿主生命周期。直接引用 `IDialogHost`、`IDialogHostProvider`、`IDialogActionResult` 或 `IMessageBoxActionResult`，或依赖 callback 式宿主关闭 API 的自定义代码，应迁移到 `ShowDialogAsync`、`ShowDialogModalAsync`、`ShowMessageBoxAsync`、`ShowMessageBoxModalAsync`、`Dialog.OpenAsync`、`Dialog.BeforeCloseAsync` 和返回的 `Task<object?>`。迁移示例见 [6.1.0 API 变更示例](docs/releases/6.1.0-api-changes.zh-CN.md)。
  - Steps：将基于 Selection 的契约替换为受控步骤状态。请将 `CurrentStep` 迁移到 `Current`，`InitialStep` 迁移到 `Initial`，`CurrentStepStatus` / `StepsItemStatus` 迁移到 `Status` / `StepsStatus`，`Style` / `ItemIndicatorType` 迁移到 `Type`，`LabelPlacement` 迁移到 `TitlePlacement`，`ProgressValue` / `IsShowItemProgress` 迁移到可空 `Percent`；步骤项描述从 `Description` / `DescriptionTemplate` 迁移到 `Content` / `ContentTemplate`，可点击步骤变更改为处理 `CurrentChangeRequested`，不再依赖 Selection 直接变更。迁移示例见 [6.1.0 API 变更示例](docs/releases/6.1.0-api-changes.zh-CN.md)。
- Theme
  - 新增基于 resolver 的主题定义加载能力，支持内置资源、应用资源和显式启用的用户主题目录，并统一使用 XML 主题定义格式。
  - 新增 `IThemeDefinitionResolver`、`IThemeManager.AvailableThemes`、`IThemeManager.CurrentTheme`、`ThemeCatalogDiagnostics`、`ThemeCatalogChanged` 和 `ReloadThemesAsync`，应用可以发现、切换并原子刷新主题 Catalog。
  - 新增 `WithApplicationId`、`UseUserThemeDirectory()` 和 `UseUserThemeDirectory(string directory)`；显式启用时，默认用户主题目录为应用数据目录下的 `{ApplicationId}/Themes`。
  - 重建主题解析、绑定、Catalog 编译、Snapshot 缓存和 Token 资源发布流程，让根主题和局部主题都发布完整 Snapshot，并在解析或编译失败时保留上一版状态。
  - 生成 AXAML 共享控件 Token 资源元数据，并隔离控件 Token 作用域，使 primary、link 和 text button 状态随当前主题稳定变化。
- Gallery 主题
  - 新增 Daybreak Blue、Polar Green、Sunset Orange、Golden Purple 和 Magenta 等内置主题定义，并通过带色块的主题设置子菜单暴露。
  - Gallery 通过 Theme manager 完成主题切换，并为桌面 Gallery 启用用户主题目录加载。
- Window 和 Native
  - 将 Avalonia 依赖升级到 `12.1.0`，并新增原生 Wayland 支持。
  - 稳定 Windows 和 Linux 绘制装饰，包括 Windows 10 CSD frame 渲染、深色主题标题栏、caption 按钮、实时 resize、Wayland 圆角 CSD 裁剪和 Linux client-frame 视觉层。
  - 为 Dialog 和 Drawer overlay 分离完整窗口 mask、可见 frame bounds 和阴影范围，让 mask 覆盖绘制标题栏，同时 placement 保持在可见 frame 内。
- Dialog、Drawer 和 MessageBox
  - 将 Dialog 和 MessageBox 统一到同一套 Session、Presenter 和 Surface 生命周期，覆盖 UI Dispatcher 构造、异步打开/关闭、关闭拦截、owner close 和确定性 teardown。
  - 优化 overlay 与 window presenter 的尺寸、拖动、resize、最大化、mask 路由、焦点恢复、取消和重入行为。
  - 降低 overlay dialog transition 开销。
- 导航和选择控件
  - Steps：新增 `OutlineDot`、受控导航请求事件、确定性的步骤编号/status/connector 语义、pointer click wave 行为，以及用于水平、垂直和导航布局的新 layout panel。
  - Cascader：支持键盘候选导航，并稳定展开、过滤、选中 option 同步和 popup 状态。
  - Menu 和 NavMenu：新增子菜单 hover intent，支持 detached title bar 中的 popup，新增生命周期安全的节点命令，并修复 pointer 或布局变化导致的子菜单状态跳变。
  - Collapse 和 Expander：优化 separator、accordion、内容可见性和 motion cleanup 行为。
- 数据录入、数据显示和通用控件
  - 为 CascaderView、ListView 和 ListBox 新增自定义 EmptyIndicator 支持。
  - 为 TransferItemDecorator 新增 list 和 tree transfer 视图的 item count 处理。
  - 修复 AddOnDecoratedBox 仅模板提供 add-on 内容、模板拥有的 EmbeddedTextBox 输入框、embedded 输入 padding、DatePicker 和 TimePicker 输入尺寸，以及 NumericUpDown 默认输入 padding 覆盖。
  - 移除 ColorPicker spectrum 颜色名称 tooltip，并稳定 ImagePreviewer 搜索和主题资源。
  - 修复 Row/Splitter 布局恢复和精确 grid line 换行问题。
- 反馈和浮层控件
  - Notification：普通通知默认不显示 type icon，对齐关闭按钮 hover/pressed 状态，使用 primary 色生成进度条渐变，将默认自动关闭时长设为 4.5 秒，并缩小内部卡片间距。
  - Tour：修正目标 placement，并为高亮区域添加动画。
- Icons、Gallery、Generator 和文档
  - 新增面向 AI、应用和社交/服务场景的 SVG 图标。
  - 为 Gallery 新增 Windows 渲染 fallback，并刷新 Gallery baseline、生成文档和主题设计文档。
  - 新增 XML 主题绑定、Token 发布和可选控件包使用的生成式主题 schema 与控件 Token 资源元数据。
  - 将包元数据更新到 `6.1.0`。

## 6.0.8

`2026-07-10`

📖 [Migration Guide](docs/releases/6.0.8-api-changes.md) · [中文迁移指南](docs/releases/6.0.8-api-changes.zh-CN.md)

- 破坏性变更
  - ImagePreviewer：将 `SourceUri`、`SourceUris`、`FallbackSourceUri` 统一替换为基于 `IImagePreviewSource` 的 `Source`、`Sources`、`FallbackSource`；URI、本地文件和 Avalonia 资源请使用 `UriImagePreviewSource`，按需数据流请使用 `StreamImagePreviewSource`。迁移示例见 [6.0.8 API 变更示例](docs/releases/6.0.8-api-changes.zh-CN.md)。
  - Upload：移除旧的 `IsUploadDirectoryEnabled`、`IsShowUploadTrigger` 和 `DefaultTaskList` 组合方式，改为由 `UploadTrigger`、`UploadDropZone` 和 `Files` 组成可组合上传入口。迁移示例见 [6.0.8 API 变更示例](docs/releases/6.0.8-api-changes.zh-CN.md)。
- 数据录入和选择控件
  - 新增 OtpLineEdit 一次性验证码输入控件，支持 `Text` 双向绑定、`Length`、`InputMode`、`Formatter`、遮罩、分隔符、`Completed` 事件、四种 `StyleVariant`、Form 和 `DataValidationErrors` 集成。
  - 将 Form 验证统一接入 Avalonia `DataValidationErrors`，并新增 `ValidateTrigger`；默认改为值变更时验证，也可配置为失焦触发。
  - 为 Select、Cascader、TreeSelect、ListView、CheckBoxGroup、RadioButtonGroup、Rate、DatePicker、TimePicker、Transfer、ColorPicker、Slider、Dialog、Tour、ImagePreviewer 等控件补齐或调整默认双向绑定与数据验证语义。
  - 为 Select、ComboBox 和 Cascader 新增溢出内容提示能力，支持 `IsShowOverflowTip`、`OverflowTipDelay` 和 `OverflowTipPlacement`。
  - 为 DatePicker 和 TimePicker 新增弹层展示锚点属性，并补充范围选择绑定示例。
- Upload
  - 重构 Upload 为文件状态协调器，新增 `UploadFileItem`、`UploadTrigger`、`UploadDropZone`、`UploadFileValueMode`、`AutoUpload`、`ListMaxHeight`、`ListScrollBarVisibility`、`SuccessAutoRemoveDelay`、`PendingText` 和 `TriggerContent` 等能力。
  - 优化文件选择、目录选择、拖拽上传、上传列表滚动、图片列表预览、删除状态和成功自动移除行为。
- ImagePreviewer
  - 新增基于 `IImagePreviewSource` 的 URI 与懒加载数据流图片源模型，支持 `CoverIndex`、`MaxConcurrentLoads` 和 `PreloadCount`。
  - 修复多图加载中单张失败会过早切换 fallback 的问题；现在只有整组图片全部失败时才使用 `FallbackSource`。
  - 优化多图预览标题、封面加载、预览窗口导航图标和 20 张远程图片示例。
- DataGrid
  - 新增列过滤数据模型，支持 `Filters`、`SelectedFilterValues`、`FilterTextMemberPath`、`FilterValueMemberPath`、`FilterChildrenMemberPath`、`FilterPresenterMode`、`FilterSelectionMode` 和 `FilterApplyMode`。
  - 优化过滤选择、树形过滤、筛选值绑定和 Gallery 示例。
- TabControl 和 TabStrip
  - 新增 Tab 拖动排序能力，支持 `IsTabReorderEnabled`、`TabActivationTrigger`、`TabReordering` 和 `TabReordered`。
  - 优化 Chrome 风格拖动预览、滚动时锚点保持、选中指示条同步、左右 placement 下无图标 Tab 的布局和默认 Line Tab 垂直紧凑间距。
- TreeView、Cascader 和 NavMenu
  - 修复 TreeView `ItemsSource` 拖拽移动崩溃，并改进拖拽、选中项双向绑定、表单值和 descendants bring-into-view 行为。
  - 修复 Cascader 选择同步和展开状态崩溃问题，并补齐 `SelectedOption` / `SelectedOptions` 双向绑定。
  - 新增 NavMenu popup frame，改进弹出层宿主、定位和关闭行为。
- Dialog、FloatButton 和基础视觉
  - 为 Dialog 新增 `BeforeCloseAsync`，支持异步关闭校验，并统一关闭请求处理。
  - 为 FloatButton 新增命令支持，并优化滚动容器场景下的浮动层定位和 controlled `IsOpen` 行为。
  - 优化 Avatar 图片裁剪、控件边框按布局缩放渲染、Button 边框渲染和 Space 预设间距。
- Gallery、文档和构建
  - 扁平化标准 Showcase 示例结构，补充 Tab 拖动、Upload、ImagePreviewer、OtpLineEdit、选择绑定和范围选择示例。
  - 更新控件设计文档、Window 标题栏定制说明、Feature Request issue 规范、README 包版本和 Gallery banner。
  - 清理多处未使用 localization using，移除 Labs 包并更新工程文档。

## 6.0.7

`2026-07-03`

- DatePicker
  - 新增日期、周、月、季度和年份等选择模式，并优化范围面板行为和输入框首选宽度计算。
  - 优化范围选择状态、hover 渲染和 CalendarView 生命周期处理。
- DataGrid
  - 优化行详情高度估算和展开行虚拟化稳定性。
  - 修复空或 null `ItemsSource` 场景下点击表头/标题按钮导致崩溃的问题。
  - 优化选择列初始状态处理，以及带边框表格的外框圆角行为。
  - 修复 DataGrid 模板单元格中的 AutoComplete 焦点保持问题。
- Select
  - 修复 Tags 模式动态选项创建会修改用户 `OptionsSource` 的问题。
  - 优化 Tags 键盘交互：Enter 提交当前动态候选项，Escape 关闭弹层，Up/Down 可从搜索输入框导航候选项。
  - 修复多选和 Tags 在 IME 预编辑文本渲染期间 placeholder 显示不正确的问题。
- ImagePreviewer
  - 新增通过 `ImageSourceUri` 加载本地和远程图片源的能力。
  - 新增预览窗口标题解析、`PreviewTitleIcon`、加载 skeleton 和本地化错误状态。
- Gallery 和文档
  - 新增可复用的 Gallery 源码展示组件、代码查看器懒加载、可复制代码选区和生成式代码片段目录支持。
  - 新增 Gallery API 表格和 Design Token 表格文本可选中能力。
  - 新增 LLMS 文档生成，并刷新控件文档覆盖范围。
  - 新增组织介绍文档页面，并将 README 包示例更新到 `6.0.7`。
- Splash 和 Window
  - 新增 Splash 控件和服务，支持 owner window、Gallery 版本标签和更稳定的显示逻辑。
  - 新增 Windows 窗口 chrome 管理，支持 DWM 阴影处理并优化 resize 伪影。
- 控件
  - 新增 Extras 和 Labs 补充控件模块。
  - 新增 Splitter 分隔线样式 API 和 Gallery 示例覆盖。
  - 优化 NumberUpDown handle 定制和模式行为。
  - 优化 Button 阴影渲染、SplitButton resize 布局稳定性、Drawer 右键行为、Message 和 Notification 反馈层级、弹出层阴影以及 Separator 紧凑间距。
  - 优化 Form validator 兼容性，并新增 `ExtraExtraExtraLarge` 断点布局处理。
- Localization 和 Build
  - 更新语言 provider 生成方式，并为 GalleryBase 新增中文语言支持。
  - 新增 AppImage launcher 验证支持，并更新 Gallery 和 NuGet 包发布工作流。

## 6.0.6

`2026-06-24`

- 兼容性说明
  - 多个尺寸感知控件现在使用可定制尺寸模型，除内置尺寸类型外也支持 `Custom` 尺寸行为。直接依赖旧尺寸类型契约的项目应验证源码兼容性。
- 新增
  - 为 Button 系列、DropdownButton、NumericUpDown、Mentions、Select、TreeSelect、ToggleSwitch、SpinIndicator 以及相关尺寸感知控件新增可定制尺寸支持。
  - 新增 Button 图标位置配置能力。
  - 新增 Slider 桌面控件、文档和 Gallery 示例。
  - 新增 `Col.Flex` 支持，并优化 Row/Grid 响应式布局行为。
  - 新增 ComboBox 可编辑过滤、候选项键盘导航、Enter/Escape 行为和空结果反馈。
  - 新增 NavMenu 键盘导航、激活项反馈和内联折叠模式。
  - 新增初始主题算法配置，让应用首帧即可按深色主题渲染。
  - 新增 TreeView/Cascader 可绑定节点或选项支持，覆盖面向绑定的数据场景。
  - 新增可复用的 GalleryBase toolkit 包，并集成 Gallery shell 和路由基础能力。
- 变更
  - 优化 Button、SplitButton、LineEdit、SearchEdit、DatePicker、TimePicker、ColorPicker、Select、TreeSelect 等控件的自定义尺寸布局和 Gallery 示例。
  - 优化 Form 校验流程，避免提交型校验过早显示错误。
  - 优化 Collapse 手风琴状态处理、padding 计算和内容可见性行为。
  - 优化 Expander 指示器间距、内容可见性和布局行为。
  - 优化 Descriptions、Segmented、Steps、ProgressBar、Skeleton、Card、AvatarGroup、Transfer、Upload、Pagination 和 Breadcrumb 的实现结构和正确性。
  - 优化 SpinIndicator 动画处理、默认对齐和可定制尺寸渲染。
  - 优化 RibbonBadge 定位和 adorner 可见性行为。
  - 优化 CompactSpace 内部协作和布局处理。
  - 将 Avalonia 依赖从 `12.0.4` 升级到 `12.0.5`。
- 修复
  - 修复 DatePicker 和 TimePicker 输入框首选宽度计算问题。
  - 修复 ListBox/ListView 过滤项状态处理问题。
  - 修复 NavMenu 在内联折叠模式下的选择保持问题。
  - 修复 Gallery AppImage installer 资源路径问题。
  - 修复 Gallery macOS DMG 工作流，避免使用未使用的 Homebrew taps。
  - 修复 Breadcrumb 生成项状态清理和 `IBreadcrumbItemData.Content` 映射问题。
- 文档
  - 新增或补全文档覆盖：LineEdit、SearchEdit、ListView、NumericUpDown、Select、Slider、ToggleSwitch、TreeSelect、Descriptions、Expander、Segmented、ProgressBar、Card、Cascader、Form 等桌面控件。
  - 新增控件优化 skill 文档，包含 API 布局、文件拆分、生命周期和根因优化规则。
  - 更新 Gallery 示例，覆盖自定义尺寸、键盘导航和新文档控件场景。

## 6.0.5

`2026-06-19`

- 破坏性变更
  - 响应式布局 API 统一到 `AtomUI.Controls.Shared.MediaQuery`。
  - 新增共享的 `ResponsiveInt`、`ResponsiveDouble`、`ResponsiveGutter` 和 `ResponsiveValueMap` 模型。
  - 新增 `xxxl` 断点和对应的 `ScreenXXXL` token 支持。
  - Grid、Descriptions 和 Masonry 现在共享同一套 mobile-first 响应式解析和 fallback 规则。
  - 依赖旧控件级响应式解析的自定义代码，尤其是依赖 `DescriptionsMediaBreakInfo` 的代码，应迁移到共享响应式值类型。
- Gallery
  - 重构 Gallery shell 和 showcase 页面结构。
  - 新增 sticky showcase tabs、延迟加载 showcase、场景诊断和快照归一化。
  - 为多数已迁移 showcase 页面新增本地化 API 表格和 Design Token 表格。
  - 对齐 Browser Gallery 路由和导航到共享桌面 Gallery 组件。
  - 新增 Gallery 版本展示和 Community Telegram 区域。
- 新控件和布局
  - 新增 BorderBeam，包含几何、颜色 stop、token、Gallery、文档和测试。
  - 新增 Masonry，支持响应式列、gutter、加载 skeleton、图片 demo、Gallery 示例和布局测试。
  - 为 Grid、Descriptions 和 Masonry 新增共享响应式布局支持。
- 桌面控件
  - Button：新增 `Color`、`Variant` 和 `CustomBackground` 支持，包括渐变背景以及更新后的 Gallery/API 文档。
  - NumericUpDown：新增 inline spinner 模式并优化 handle 样式。
  - ButtonSpinner：优化禁用状态处理，并新增样式 variant 支持。
  - NavMenu：新增 `ClearSelection`、`IsItemBackgroundEnabled`，并优化选择协作、内联间距和背景行为。
  - TextArea：优化 resize 行为。
  - GroupBox：修复背景透明时边框不可见的问题。
  - Pagination：优化 page size 校验和自定义 page size 选项。
  - Dialog 和 Menu：防止 dialog close/open 流程重入，并优化 menu 关闭行为。
  - HyperLinkButton：让图标颜色跟随前景色。
- NativeAOT、诊断和 DataGrid
  - 强化 NativeAOT 场景下的生成式数据成员访问器。
  - 新增 AOT 数据成员路径 analyzer 和编译器诊断规范。
  - 修复 DataGrid 排序路径解析，并新增排序回归测试。
  - 修复 Gallery Design Token 表格空状态。
  - 为非 Visual `AvaloniaObject` 使用场景实现 scoped resource 和 theme host，避免动态资源滞留泄漏。
- Native Window 和平台稳定性
  - 优化 Linux 窗口初始化、缩放、frame extents、window chrome 管理、弹出层支持和标题栏菜单关闭行为。
  - 优化 macOS 标题栏 logo 可见性。
  - 优化 Windows Win32 composition 选项以提升性能和稳定性。
  - 修正 popup、dialog、title bar 和 Gallery 文本问题。
- Build 和 Release
  - 恢复桌面诊断，并稳定生成源码的换行。
  - 优化 NativeAOT Gallery 发布工作流和验证。
  - 更新 `PublishToLocal.ps1` 版本提取逻辑，改为使用 `AtomUIVersion`。
  - 更新 AtomUI 6.0 发布定位相关包元数据。

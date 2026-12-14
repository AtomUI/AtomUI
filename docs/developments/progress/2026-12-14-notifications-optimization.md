# Notifications 重构与验收记录

2026-12-14（上海时间），用户在审阅方案后回复「我同意」。17:05 从 `release/6.0` 的
`3d80c7860797` 创建 `optimize/Notifications`，工作树为
`/Users/chinboy/.codex/worktrees/optimize-Notifications/AtomUI`。范围包括不保留兼容层的重构和验证。
后续补充了暗色叠卡透字、收拢后展开先向上露出两项原生窗口问题。提交和合并待审查。

[迁移说明](../../controls/desktop/feedback/notification/changelog.md)记录接口变化。
[实现原理](../../controls/desktop/feedback/notification/implementation.md)记录进度、关闭与资源归属。
[堆叠契约](../../architecture/systems/control-infrastructure/feedback-stack.md)记录裁剪与位移的关系。

## 故障复现与单变量验证

| 原始触发条件 | 原有结果 | 重构后 |
| --- | --- | --- |
| PrimeNG Lara，Dark Compact，五张异高卡片从展开到折叠，前卡为 Error | 错误卡底色为 `#29ef4444`，透出 Warning 正文和 Success 按钮。前卡内容区有 47,762 个像素变化 | 只改状态背景合成，位置、层级与裁剪保持不变。底色为 `#ff3b1f22`，变化 0 像素 |
| 用户截图对应 PrimeNG Lara，Light Normal，右上，依次展示 Default、Information、Success、Warning、Error，Success 有操作按钮 | 关闭堆叠时，133 DIP 高的 Success 在首轮布局丢失裁剪，可见上沿从 63.48 跳到 4.96 DIP，随后向下。悬停展开未出现该跳变 | 裁剪随位移恢复，首轮布局上沿保持 63.48 DIP，最终 220 DIP。撤销开关后没有残留裁剪 |
| Aura 短卡片从折叠展开 | 旧插值把 48 DIP 阴影与内容一起放开，个别采样的裁剪边缘反向移动 0.5 至 0.9 DIP | 分段恢复正文和阴影。同一阈值下未检出反向跳变 |
| 12 秒且开启进度，约 400 ms 后读取卡片 | `Expiration` 变为 11.6525144 秒 | 始终为 12 秒，仅进度比例变化 |
| 独立卡片设置零时长并启用进度 | 创建了进度条 | 无进度节点 |
| 主指针按下后拖出、右键单击 | 两者分别触发了卡片回调 | 两者均不触发，随后主键点击可用 |
| 正文内嵌另一张卡片，先关闭子卡 | 外卡被提前移除 | 保留冒泡，外层只处理自身关闭，重复 Close 也只回调一次 |
| 既有通知状态验证 | 读取已删除的私有计时器字段，两项失败 | 直接推进调度循环，检查实际到期、永久项、回调和释放。状态验证通过 |

点击复现先记录输入命中与祖先。940 × 820 DIP 窗口中，点 (555.04, 50.88) 命中卡片 Border，
卡片尺寸 384 × 96，展示器位于 (532, 24)，卡片变换为单位矩阵。记录了父链、裁剪、层级和命中开关。
初版只监听 Tapped，拖出后快速单击被归为 DoubleTapped，遗漏一次有效点击。最终以同一主指针的按下、移动、
释放与平台点击范围判定，保留子按钮和嵌套卡片的输入归属。

## 视觉、交互与资源

- 复用 `DesignLanguageVariants.All`，每次检查主题提交结果及实际语言、样式、明暗、密度。
  AntDesign 4 组，PrimeNG Aura、Lara、Nora 12 组，Shadcn Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea 32 组。
  每组 5 种通知，两个所有者的 11 个语义部件通过 AXAML 专用样式及实际 Setter 值检查。
- macOS arm64，Debug，net10.0，使用 AtomUI Window。无头框架输入 48/48，原生默认动效 48/48。
  最终验证驱动与工作树加载的控件程序集 SHA-256 均为
  `3bb2b51dbf4617654e2ba3372acbca01c5110e27fbfbbf7a90aaadbde44c7df4`。
  每组验证展开、三层折叠、再次展开和 5 次正常关闭。无头通过悬停展开，原生通过关闭堆叠展开。
  在布局提交及其后约 560 ms 内每约 12 ms 读取坐标、缩放、裁剪、透明度和层级，反向位移判定阈值为 0.5 DIP。
  原生首轮 Shadcn Vega、Nova、Maia、Lyra 的 Normal 明暗共 8 组记录到鼠标停在 Default 卡片，
  列表维持展开。将原窗口移离指针后按原顺序重测这 8 组，全部折叠成功。
- 原生截图使用 `screencapture -l`，缩放 2。最终同态、1 DIP 位移和恢复的整窗差异为 0、51,485、0 像素。
  逐组采样五张卡片的底色，前卡正文区折叠前后通道差超过 8 的像素均为 0。只比较前卡内容区域，
  不把整窗或阴影变化计入透字。
- AntDesign Light Normal、PrimeNG Lara Dark Compact、Shadcn Mira Light Compact 加测六位置、
  LTR/RTL、阈值 1/2/3/5、卡片间隙左中右、缩放后静止指针离开和重新进入、长标题、空正文、
  自定义图标与内容、键盘按钮、显式空退场动效和关闭打断。六位置 90/90 次关闭回调正确。
- 三种代表样式的中途插入、反向展开与禁用动效均释放快照。暂停时进度稳定，关闭再打开进度的比例从
  0.812 恢复到 0.809，重套模板和跨语言、品牌色及中性色切换都未重置时长。
  8 轮释放后，管理器、队列、调度器、唤醒对象、计时器、卡片、动效、进度条、回调所有者及展示器剩余 0/80。
- 真实 Gallery 路由发现 9 个示例。确认按钮仅关闭本项，全部关闭按钮清空当前管理器，两个语义示例命中自定义背景与圆角。
  `--audit --audit-showcases notification --leak-check 4` 访问再离开四次，旧页面存活 0。
- Complex 注册夹具临时加入通知断言，以 `-c Release -r osx-arm64 --self-contained true -p:PublishAot=true -p:FixtureRealDesktop=true`
  发布并启动。5 张卡片、3 层命中、进度条、图标和 5 次关闭回调均通过，输出 `PRODUCT_PASS selected`。
  首次构建第三方夹具提示 ATOMUIGEN042。未执行整套 Gallery 发布、Browser、其他操作系统或全仓回归。

## 性能对照

macOS arm64，Debug，net10.0。先在同一工作树运行 `AtomUI.GalleryPerformance --feedback-stack --iterations 25 --warmup 5`
和 `AtomUI.Performance --suite notification --count 25`。每批 24 条永久通知，关闭动效，仅隔离队列与布局开销。
下表时间为均值 / 中位数 / P95，单位 ms。分配为当前线程均值，单位 KiB。

| 场景 | 基线时间 | 新版时间 | 分配基线 → 新版 |
| --- | --- | --- | --- |
| 创建 24 张 | 48.60 / 55.47 / 64.73 | 48.44 / 38.21 / 91.01 | 10131.22 → 9988.20 |
| 收展 20 轮 | 3.87 / 3.42 / 5.46 | 9.35 / 7.50 / 26.07 | 664.29 → 664.75 |
| 清空 24 张 | 4.23 / 2.65 / 7.90 | 6.63 / 6.29 / 13.91 | 860.93 → 844.00 |
| Gallery 冷导航 10 次 | 1051.77 / 1008.78 / 1257.95 | 1313.94 / 1137.99 / 2190.75 | 121298.78 → 121299.52 |
| Gallery 重复导航 10 次 | 257.89 / 251.19 / 304.61 | 284.23 / 263.89 / 390.98 | 118216.51 → 118219.79 |

Gallery 使用 `--showcase notification --cold-iterations 10 --iterations 10 --warmup 3`，尺寸 1300 × 900，
每次均为 662 个视觉节点。导航不触发通知展示。单卡工具中 Information、Progress、MaxItems 路径分配分别为
403.2 → 399.1、409.2 → 405.8、2335.7 → 2282.5 KiB。首轮墙钟耗时中有多项上升，当时系统一分钟负载达到 59.63。

为隔离调度等待，核对存量基线产物中 22 个相关源文件的 PDB 校验值。存量 Gallery 主机启动停在错误等待界面，
已结束该进程，改用同一个临时无头宿主交替加载新旧控件产物。沿用反馈探针的 24 张通知和 20 轮收展，
双方使用相同的 `INotification` 输入，关闭分层编译，以 `CLOCK_THREAD_CPUTIME_ID` 测量 UI 线程。
各 3 批，每批预热 6 次、测量 30 次。合并 90 个样本的时间单位为 ms，分配为三批均值。

| 场景 | 基线 CPU 均值 / 中位数 / P95 | 新版 CPU 均值 / 中位数 / P95 | 分配基线 → 新版 KiB |
| --- | --- | --- | --- |
| 创建 24 张 | 17.533 / 17.172 / 20.668 | 17.568 / 17.245 / 20.115 | 7171.58 → 7118.17 |
| 收展 20 轮 | 5.088 / 4.041 / 7.485 | 5.029 / 3.809 / 8.022 | 629.05 → 626.71 |
| 清空 24 张 | 4.487 / 5.029 / 5.886 | 4.901 / 5.178 / 6.415 | 890.74 → 877.13 |

按（基线 − 新版）÷ 基线计算，三项分配分别减少 0.74%、0.37%、1.53%。清空的 CPU 均值增加约 0.41 ms，
P95 增加约 0.53 ms。墙钟与 CPU 采样的离散程度不同，不能据此声称整体提速或排除小幅回退。

## 布尔属性命名核查

通知接口、初始化模型及卡片统一使用 `IsShowProgress`，卡片的注册字段为 `IsShowProgressProperty`。
改名前读取当前编译产物，三个入口均为 `ShowProgress`。改后按相同方式复核，旧名消失且三项均命中新名。
管理器从数据模型读取开关，计时卡片创建进度条，独立卡片关闭与恢复开关的行为一并验证。
仅对照测量的历史数据模型使用旧名，两个版本的卡片使用同名属性。

### 其他控件的公开属性

按用户追加授权，迁移前核查了 Core、Controls.Shared、Controls、Desktop.Controls、ColorPicker、DataGrid、Extras 和
GalleryBase 的 Debug/net10.0 编译产物。用 Roslyn 追溯继承链，检查 606 个派生自 Avalonia Control 的类型，
匹配源码声明、布尔类型（含可空类型）、属性注册、覆盖及接口来源。以下按公开类型自身声明计数，包含自有
`AddOwner` 和附加属性，继承后未重声明的不重复计数。清单中的属性全部迁移。

迁移前共有 31 个控件类型的 44 处自有公开声明未带 `Is`，包括 37 个 StyledProperty、4 个 DirectProperty、
2 个附加属性及 1 个普通 CLR 属性。其中 10 处以 `Show` 开头。每项给出原名和现名。链接指向当前包装属性，附加属性指向注册字段。

| 程序集 | 公开控件类型 | 布尔属性 |
| --- | --- | --- |
| Controls | `AbstractCountBadge` | `BadgeIsVisible` → [`IsBadgeVisible`](../../../src/AtomUI.Controls/Badge/AbstractCountBadge.cs#L226) |
| Controls | `AbstractDotBadge` | `BadgeIsVisible` → [`IsBadgeVisible`](../../../src/AtomUI.Controls/Badge/AbstractDotBadge.cs#L186) |
| Controls | `AbstractRibbonBadge` | `BadgeIsVisible` → [`IsBadgeVisible`](../../../src/AtomUI.Controls/Badge/AbstractRibbonBadge.cs#L133) |
| Controls | `DashedBorder` | `ClipContentToCornerRadius` → [`IsClipContentToCornerRadius`](../../../src/AtomUI.Controls/Primitives/DashedBorder.cs#L80) |
| Controls | `ScopeAwareOverlayLayer` | `Injecting` → [`IsInjecting`](../../../src/AtomUI.Controls/Primitives/VisualLayers/ScopeAwareOverlayLayer.cs#L53) |
| Controls | `TextReveal` | `RepeatOnViewportEntry` → [`IsRepeatOnViewportEntry`](../../../src/AtomUI.Controls/TextEffects/Reveal/TextReveal.cs#L146) |
| Desktop.Controls | `AbstractAutoComplete` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/AutoComplete/AbstractAutoComplete.cs#L746) |
| Desktop.Controls | `AbstractSelect` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/Select/AbstractSelect.cs#L380) |
| Desktop.Controls | `Button` | `EffectiveIconVisible` → [`IsEffectiveIconVisible`](../../../src/AtomUI.Desktop.Controls/Buttons/Button.cs#L383) |
| Desktop.Controls | `Calendar` | `Fullscreen` → [`IsFullScreen`](../../../src/AtomUI.Desktop.Controls/Calendar/Calendar.cs#L125)、`ShowWeek` → [`IsShowWeek`](../../../src/AtomUI.Desktop.Controls/Calendar/Calendar.cs#L134) |
| Desktop.Controls | `ComboBox` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/ComboBox/ComboBox.cs#L406) |
| Desktop.Controls | `ContextMenu` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/Menu/ContextMenu.cs#L166) |
| Desktop.Controls | `DateViewer` | `ShowWeek` → [`IsShowWeek`](../../../src/AtomUI.Desktop.Controls/DateViewer/DateViewer.cs#L58)、`ShowHeader` → [`IsShowHeader`](../../../src/AtomUI.Desktop.Controls/DateViewer/DateViewer.cs#L62) |
| Desktop.Controls | `DropdownButton` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/DropdownButton/DropdownButton.cs#L282) |
| Desktop.Controls | `FlyoutHost` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/Flyouts/FlyoutHost.cs#L295) |
| Desktop.Controls | `HighlightableTextBlock` | `HasMatch` → [`IsMatchFound`](../../../src/AtomUI.Desktop.Controls/TextBlock/HighlightableTextBlock.cs#L146) |
| Desktop.Controls | `ListView` | `AutoScrollToSelectedItem` → [`IsAutoScrollToSelectedItem`](../../../src/AtomUI.Desktop.Controls/ListView/ListView.Selecting.cs#L112)、`WrapSelection` → [`IsWrapSelection`](../../../src/AtomUI.Desktop.Controls/ListView/ListView.Selecting.cs#L213) |
| Desktop.Controls | `LunarCalendar` | `ShowSolarTerms` → [`IsShowSolarTerms`](../../../src/AtomUI.Desktop.Controls/Calendar/LunarCalendar.cs#L65)、`ShowTraditionalFestivals` → [`IsShowTraditionalFestivals`](../../../src/AtomUI.Desktop.Controls/Calendar/LunarCalendar.cs#L76)、`ShowHolidays` → [`IsShowHolidays`](../../../src/AtomUI.Desktop.Controls/Calendar/LunarCalendar.cs#L89)、`HighlightWeekends` → [`IsHighlightWeekends`](../../../src/AtomUI.Desktop.Controls/Calendar/LunarCalendar.cs#L100) |
| Desktop.Controls | `Mentions` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/Mentions/Mentions.cs#L429) |
| Desktop.Controls | `Menu` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/Menu/Menu.cs#L118) |
| Desktop.Controls | `MenuFlyoutPresenter` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/Flyouts/MenuFlyoutPresenter.cs#L147) |
| Desktop.Controls | `RangeDateViewer` | `ShowWeek` → [`IsShowWeek`](../../../src/AtomUI.Desktop.Controls/DateViewer/RangeDateViewer.cs#L134)、`ShowHeader` → [`IsShowHeader`](../../../src/AtomUI.Desktop.Controls/DateViewer/RangeDateViewer.cs#L139) |
| Desktop.Controls | `Select` | `AutoScrollToSelectedOptions` → [`IsAutoScrollToSelectedOptions`](../../../src/AtomUI.Desktop.Controls/Select/Select.cs#L322) |
| Desktop.Controls | `SelectableTextBlock` | `HasSelection` → [`IsTextSelected`](../../../src/AtomUI.Desktop.Controls/TextBlock/SelectableTextBlock.cs#L35) |
| Desktop.Controls | `SplitButton` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/SplitButton/SplitButton.cs#L407) |
| Desktop.Controls | `ToolTip` | `ShowOnDisabled` → [`IsShowOnDisabled`](../../../src/AtomUI.Desktop.Controls/Tooltip/ToolTip.cs#L167)、`ServiceEnabled` → [`IsServiceEnabled`](../../../src/AtomUI.Desktop.Controls/Tooltip/ToolTip.cs#L176) |
| Desktop.Controls | `Upload` | `AutoUpload` → [`IsAutoUpload`](../../../src/AtomUI.Desktop.Controls/Upload/Upload.cs#L313) |
| Desktop.Controls.ColorPicker | `AbstractColorPicker` | `ShouldUseOverlayPopup` → [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls.ColorPicker/AbstractColorPicker.cs#L481) |
| Desktop.Controls.DataGrid | `DataGrid` | `CanUserReorderColumns` → [`IsUserColumnReorderingEnabled`](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.cs#L581)、`CanUserResizeColumns` → [`IsUserColumnResizingEnabled`](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.cs#L590)、`CanUserSortColumns` → [`IsUserColumnSortingEnabled`](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.cs#L599)、`CanUserFilterColumns` → [`IsUserColumnFilteringEnabled`](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.cs#L608)、`CanUserReorderRows` → [`IsUserRowReorderingEnabled`](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.cs#L618)、`AutoGenerateColumns` → [`IsAutoGenerateColumns`](../../../src/AtomUI.Desktop.Controls.DataGrid/DataGrid.cs#L856) |
| Desktop.Controls.DataGrid | `DataGridCell` | `OwningColumnDragging` → [`IsOwningColumnDragging`](../../../src/AtomUI.Desktop.Controls.DataGrid/Cell/DataGridCell.cs#L120) |
| Toolkits.GalleryBase | `GalleryCodeViewer` | `ShowLineNumbers` → [`IsShowLineNumbers`](../../../src/AtomUI.Toolkits.GalleryBase/Controls/GalleryCodeViewer.cs#L133) |

### 其他声明与外部契约

另有 10 个自有 protected 声明（含两处覆写），以及 2 个非 Control 类型上的公开注册属性。
这些未计入上表。Flyout 是多个控件通过 AddOwner 共享的注册所有者，随其使用方同步修改。其余独立属性维持原状。

| 程序集 | 类型 | 其他声明 |
| --- | --- | --- |
| Controls | `AbstractCarousel` | [`CanLoop`](../../../src/AtomUI.Controls/Carousel/AbstractCarousel.cs#L160) |
| Controls | `AbstractForm` | [`ShouldValidateHiddenItems`](../../../src/AtomUI.Controls/Form/AbstractForm.cs#L247) |
| Controls | `AbstractNumericUpDown` | [`AllowsEmptyText`](../../../src/AtomUI.Controls/Input/AbstractNumericUpDown.cs#L159)、[`ReportsTextConversionErrors`](../../../src/AtomUI.Controls/Input/AbstractNumericUpDown.cs#L177) |
| Controls | `AbstractRate` | [`HandlesPointerRating`](../../../src/AtomUI.Controls/Rate/AbstractRate.cs#L273) |
| Controls | `AbstractTextInput` | [`CanClearText`](../../../src/AtomUI.Controls/Input/AbstractTextInput.cs#L264)、[`AllowsClearForMultilineInput`](../../../src/AtomUI.Controls/Input/AbstractTextInput.cs#L271) |
| Controls.Shared | `UploadFile` | [`CanUpload`](../../../src/AtomUI.Controls.Shared/Upload/UploadFile.cs#L196) |
| Desktop.Controls | `Flyout` | [`IsOverlayPopupEnabled`](../../../src/AtomUI.Desktop.Controls/Flyouts/Flyout.cs#L234) |
| Desktop.Controls | `ListView` | [`AlwaysSelected`](../../../src/AtomUI.Desktop.Controls/ListView/ListView.Selecting.cs#L237) |
| Desktop.Controls | `NumericUpDown` | [`ReportsTextConversionErrors`](../../../src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDown.cs#L441) |
| Desktop.Controls | `TextArea` | [`AllowsClearForMultilineInput`](../../../src/AtomUI.Desktop.Controls/Input/TextArea.cs#L142) |

四处 `BypassFlowDirectionPolicies` 覆写 Avalonia.Visual。`AbstractAutoComplete.ClearSelectionOnLostFocus` 和
`TreeSelect.AutoScrollToSelectedItem` 分别复用 Avalonia.TextBox 和 SelectingItemsControl 的注册名。
这六处外部契约单列，未计入自有属性。

迁移前，同范围的全局 Skill 源码检查覆盖 2,228 个 C# 和 394 个 AXAML 文件。新增的 `BOOL001` 检出
147 处直接注册与 16 处复用来源，其中包含内部类型和非公开属性。该数字按注册字段计数，不能与上面的公开 API
统计相加。Notifications 自身没有该规则命中。其他规则在改动前已有 63 个错误，未作为本次通知功能的回归项。

### 44 处迁移验收

- 用同一临时驱动读取工作树改动前后的编译产物。迁移前缺少 44 个新入口，迁移后 44 个入口均存在，
  旧成员、旧字段及旧附加访问器全部消失。新旧快照的值类型、公开访问、注册类型、原始所有者、只读性、
  继承、默认绑定模式和样式属性默认值一致。`DataGridCell` 保留内部注册和公开读取的组合。
- `Flyout.IsOverlayPopupEnabled` 及各 AddOwner、菜单项和模板使用同一名称。保留 Avalonia 的
  `ShouldUseOverlayLayer`、`ListBox.WrapSelection`、`SelectingItemsControl.AutoScrollToSelectedItem` 及编辑器的
  `ShowLineNumbers`。日历的 `:fullscreen`、`:show-week` 伪类、历史版本说明和旧版性能场景标识保持稳定。
- 复用 48 个变种，在真实 AtomUI Window 的无头渲染中切换周号、日期导航、徽标、下拉覆盖层和文本选择，
  核对 ToolTip 附加属性及继承、日历伪类和通知进度。徽标退出期间部件仍在树中，按默认动效结束后检查释放。
- Chrome 加载 Browser Gallery，验证工具栏在同窗覆盖层中展开，并按 RTL、LTR、跟随语言顺序切换方向。
  Badge、Calendar、ComboBox 和 InfoFlyout 的旧状态检查依赖过期的部件或绑定数量。按当前模板核对单个
  Ribbon 装饰器、DateViewerCell、实际下拉层及 Flyout 绑定替换。DataGrid 另做一万次视口切换检查。
- 64 个涉及改名的控件源文件与迁移前按文件、规则和行号对照，417 项原有结构提示无增减，没有重排无关成员。
  命名检查纳入工作区和暂存区验证。`BOOL001` 拒绝新增的非 Is 布尔属性，存量问题不跨类型抵扣。

## 清理和模块验证

- 临时窗口、参数化驱动、复现用例、位图、临时 Gallery 入口和 NativeAOT 夹具断言均已清理。
  未增加常驻控件测试。保留迁移后的性能场景和既有状态验证入口，不再反射读取管理器的私有字段。
- 首轮通知重构的成员与静态初始化顺序检查覆盖 Notifications 及修改的队列、面板和调度器，共 15 个 C# 文件、3 个控件，0 项未解决。
  进度条的渲染依赖由静态构造器登记。注释检查 0 项，测试准入审计通过。
- 原计划的通用性能对照未登记通知工具，模块测试通过后仍有待办。现由
  [Notification 性能专项](../../engineering/workflows/affected-verification.md#notification-性能专项)
  对两个测量宿主进行三轮配对，覆盖 10 个通知场景和 6 个堆叠场景。历史宿主使用匹配的控件启动映像，
  通过临时编译输入适配旧属性名，产品未加兼容层。前面的独立采样用于诊断，两套测量口径分开记录。
- 按[受影响范围验证](../../engineering/workflows/affected-verification.md)运行三个专项。
  `platform-browser-menu` 核验实际浏览器菜单，`performance-control-properties` 对照 8 组共 64 个场景，
  `performance-notification` 对照 16 个场景。当前回执见 `.artifacts/verification/specialist.json`。
  最终以 `.artifacts/verification/latest.json` 中的 `iteration-passed` 和空的剩余义务列表为准。
- 最终验证显式传入当前修改的控件、Gallery、性能工具、验证策略、执行器和工具自测文件。
  保留分支和工作树供用户审查，没有提交、合并或推送。

```bash
python3 scripts/verification/test.py check --id platform-browser-menu -- python3 scripts/verification/browser-gallery/verify_menu.py
python3 scripts/verification/test.py check --id performance-control-properties -- python3 scripts/verification/performance/verify_control_properties.py
python3 scripts/verification/test.py check --id performance-notification -- python3 scripts/verification/performance/verify_notification.py
git diff --check
```

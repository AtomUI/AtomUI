# Hero Gallery 对接发现的 AtomUI 桌面交互问题研发日志

**2026-12-01 · 四项修复已提交，本地预览已发布**

问题来自 `AtomUI.DesignLanguages.Hero` 的 P03、P05、P06、P09 和 X00。历史复现使用 NuGet 发布版 AtomUI 6.3.1（对应源码标签 `v6.3.1`）、Avalonia 12.2.0 和 `net10.0`，在 macOS 上以 Headless/Skia 运行实际 AtomUI `Window` 和控件树。各条目保留消费端历史证据，本轮结果统一记录在文末。

证据路径以 `AtomUI.DesignLanguages.Hero` 仓库根目录为起点。`.artifacts/evidence/` 是消费端本地验证输出，复现步骤与验收判据保存在本日志。

## 实施顺序

| 顺序 | 条目与归属 | 完成条件 |
| --- | --- | --- |
| 1 | P05 · 可编辑 ComboBox | 原实例首次输入正确替换选区，筛选与提交产出正确。 |
| 2 | P03 · 桌面 OtpLineEdit | 原生控件经平台快捷键粘贴成功，保持编辑及只读语义。 |
| 3 | P06 · RangeDatePicker Escape | 从弹层日历格取消，回退草稿、保留提交值并恢复焦点。 |
| 4 | P09 · Overlay Dialog Tab | 原组合操作后，正反向 Tab 都能访问对话框内动作，取消和确认各自恢复有效焦点。 |

先处理 P05 已观察到的错误文本提交，再补 P03 的桌面输入入口，随后修复 P06、P09 的焦点路径。四项各自复现、修复和验收。单项缺少可判定证据时，该项保持待复验，其余项照常推进。

P06 逐日禁用单独评审 API。获准实施后，日期选择器的共享代码先完成 Escape 修复再接入禁用规则。P09 Drawer 拖动暂缓，保留原始轨迹供后续决策。

## P03 · OTP 聚焦后处理系统粘贴

### 原场景复现

1. 在成员表单场景用发布版原生 `OtpLineEdit` 显示六格验证码。用指针点中一格，确认控件内有键盘焦点。
2. 将六位数字放入宿主剪贴板并按平台粘贴快捷键。历史 Headless 探针使用 Ctrl+V。
3. 原生控件的值仍为空。同一控件实例保持焦点时，借助文字输入事件发送六位数字可正常填格。

在当前源码重放时使用原生 `OtpLineEdit`，保留 Hero 成员表单的 420 DIP 宽度、指针聚焦和剪贴板路径。用原实例的文字输入作对照，确认差异位于粘贴入口。

### 修复与验收

1. 先确认按键是否到达外层控件及活动格，检查已有处理状态。桌面控件按平台快捷键配置接入剪贴板，并复用受保护的 `InsertText` 及其现有字符过滤、长度和写回逻辑。
2. 剪贴板异步读取完成后，核对控件仍可编辑，焦点、活动位置和文本仍对应当次操作。每次粘贴只写回一次，并兼容已经处理该快捷键的子类。
3. 原场景经平台快捷键填满六格。粘贴 `42-8503` 得到 `428503`，退格后为 `42850`，键入 `7` 后得到完整值 `428507`。额外数字遵循现有长度约束，只读与禁用状态保持原值。用 macOS 原生宿主验证 Command+V，单独记录结果。

Gallery 的 `ClipboardOtpLineEdit` 已通过受保护的 `InsertText` 接通此操作。历史 `Published_plain_otp_baseline_probe` 通过表示复现了发布版差异。证据见 `.artifacts/evidence/p03/inspection.txt`、`member-form-visual.trx`。源码入口见 [OtpLineEdit](../../../src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEdit.cs)。

## P05 · ComboBox 自动展开时保留当前编辑选区

### 原场景复现

1. 打开成员搜索场景，使用已启用编辑和筛选的原生 `ComboBox`。先选择工程组成员 `m-102`，字段显示 `Alex Chen · alex.eng@example.com`，弹层关闭。
2. 保持焦点在主输入框，按 Ctrl+A 全选，再输入 `External guest`。
3. 首次文字输入打开弹层，弹层的焦点处理折叠了原选区。历史断言实际读到旧邮箱后接新文字。

### 修复与验收

1. 在当前源码保留 560 × 810 DIP 成员搜索场景。记录全选后、弹层打开时及首次输入后的焦点、选区和文本。沿 `TextInput`、打开弹层及 `FocusEditableTextBox` 的顺序确认选区折叠位置。
2. 修复编辑器已聚焦且由本次编辑触发自动展开的路径，让当前选区按编辑器现有语义处理。检查显式展开、候选键盘导航和提交仍可正常使用。
3. 同一实例按原序操作后首次输入替换全选，字段精确为 `External guest`，弹层按新文字筛选。再验证选中成员时仍提交稳定 ID `m-102`，允许自定义文本的配置提交 `External guest` 时返回自定义文本结果。

历史根因线索在 `ComboBox` 的关闭到打开与焦点处理路径。证据见 `.artifacts/evidence/p05/inspection.txt` 和失败轨迹 `combo-replacement-probe.trx`。源码入口见 [ComboBox](../../../src/AtomUI.Desktop.Controls/ComboBox/ComboBox.cs)。

## P06 · RangeDatePicker 弹层单日禁用和 Escape

共同场景使用需要确认的原生 `RangeDatePicker`，显示 2027 年 4 月和 5 月。有效范围为 4 月 1 日至 5 月 31 日，业务样本选择 4 月 29 日至 5 月 3 日，并要求禁用 5 月 6 日。

### Escape · 原场景复现

从开始输入框打开弹层，点选 4 月 29 日，确认键盘焦点实际落在弹层日历格。草稿未确认时按 Escape，记录弹层开关、两个端点、输入文本和焦点目标。历史结果是弹层保持打开。另从输入框重放 Escape 路径，作为焦点位置的单变量对照。

### Escape · 修复与验收

1. 核对当前工作树弹层视觉根、按键来源和事件处理状态，确认日历格的 Escape 在哪一层漏过取消入口。
2. 在有效弹层会话内把 Escape 接到已有取消路径，复用草稿回退和关闭策略。验证该按键只取消当前会话一次。
3. 原场景下弹层关闭，未确认端点和预览文本回退，焦点回到开始输入框。在已有提交值的复验中，已确认端点保留；再打开并按原两次确认流程提交 4 月 29 日至 5 月 3 日。输入框原有取消路径继续生效。如触及共用取消逻辑，同时核对 `IsPopupPinnedOpen` 下回退草稿且保持打开的行为。

历史证据见 `.artifacts/evidence/p06/inspection.txt`、`release-dates.trx` 和 `release-dates-input-cancel.trx`。旧失败 TRX 的等待断言较粗，当前复现需直接记录焦点与关闭状态。源码入口见 [InfoPickerInput](../../../src/AtomUI.Desktop.Controls/Primitives/InfoPickerInput/InfoPickerInput.cs) 和 [RangeDatePicker](../../../src/AtomUI.Desktop.Controls/DatePicker/RangeDatePicker.cs)。

### 逐日禁用 · 独立 API 草案

历史对照中，5 月 6 日在原生弹层内仍可选，同页内嵌日历和范围视图已通过 `DisabledDate` 禁用该日。以此为 API 实现前的基线。

| 契约 | 拟定行为 |
| --- | --- |
| 公开属性 | `RangeDatePicker.DisabledDate`，类型 `Func<DateTime, bool>?`，默认 `null`。用 `StyledProperty` 支持实例赋值、绑定和 Style Setter，拟通过 `AddOwner` 复用 `DateViewer.DisabledDateProperty`。 |
| 生效范围 | `PickerMode.Date` 生效，含日期时间范围。传入 `value.Date`，返回 `true` 表示该日不能作为端点。须同时满足现有 `MinDate` / `MaxDate`，周、月、季度、年沿用各自的周期规则。 |
| 选择与提交 | 鼠标、键盘、手工键入和适用的日期快捷入口执行同一判定。每次部分确认检查当前端点，最终提交检查两个端点。草案允许合法端点之间包含禁用日，整段可用性由应用按业务校验。 |
| 更新与兼容 | 替换委托或设回 `null` 时，刷新已打开弹层的日期面板、候选校验和确认状态。新规则使已有端点失效时，保留调用方已写入或已提交的值，允许编辑替换。新的完成提交须通过校验。 |

实现时由 `RangeDatePicker` 将条件传给 `RangeDatePickerPresenter`，使面板投影和编辑会话使用同一端点判定。先确定并评审上表契约，再实现并验证公开入口。共享归属见 [RangeDatePickerPresenter](../../../src/AtomUI.Desktop.Controls/DatePicker/RangeDatePickerPresenter.cs)、[DatePickerEditSession](../../../src/AtomUI.Desktop.Controls/DatePicker/DatePickerEditSession.cs) 和 [DateViewer 可选日期契约](../../controls/desktop/data-entry/date-viewer/overview.md)。

验收时在原双月弹层中用公开属性禁用 5 月 6 日，分别从鼠标、键盘和文本入口尝试提交该端点，均无新提交。正常范围 4 月 29 日至 5 月 3 日仍可两次确认。另用 5 月 5 日至 5 月 7 日验证区间内部可以包含禁用日。在弹层打开时把规则换为禁用一个已提交端点，确认日期格和确认状态刷新，已提交值保持原值。设回 `null` 后恢复原上下界行为。

## P09 · 底部 Drawer 拖动和危险确认焦点

### 底部 Drawer 松手行为 · 暂缓

1. 使用 780 × 600 DIP 的对话框与抽屉场景。在右侧抽屉以真实滚轮滚到第 18 项，选择并应用。用同一个 Drawer 实例从底部重新打开，确认保留选项。
2. 待入场结束，从已确认命中的底部 Drawer 标题区域按住，向下拖动 100 DIP 后松手。
3. 发布版普通 Drawer 在拖动中没有位移，松手后也没有相应的回弹或关闭动作。

暂缓普通 Drawer 拖动开发与验收。后续恢复时先确定显式启用方式、拖动区域、关闭与回弹条件以及指针捕获丢失处理。100 DIP 用于重放历史轨迹。届时验证面板跟手、回弹与关闭两条分支、指针捕获释放，同时保留滚轮到第 18 项、关闭后焦点归还和底层首击生效。

已整理 [底部 Drawer 拖动关闭需求说明与 HTML 原型](../specs/2026-12-01-bottom-drawer-drag-requirements.md)，供启用方式、手势边界和验收评审。

历史 `modal-stable.trx` 中的基线检查通过表示观察到了无位移。多停靠点 Sheet 串联由 Hero X03 跟踪。证据见 `.artifacts/evidence/p09/inspection.txt` 和 `modal-stable.trx`。源码入口见 [Drawer](../../../src/AtomUI.Desktop.Controls/Drawer/Drawer.cs)。

### 危险确认的 Tab 焦点

#### 原场景复现

1. 在 780 × 600 DIP 的对话框与抽屉场景打开禁用遮罩关闭的 Overlay 危险确认。初始焦点在 `Cancel`，按两次 Tab 经过 `Remove` 回到 `Cancel`。
2. 以真实指针点击遮罩坐标 `(16, 220)`，再按 Esc。弹窗保持打开，成员数据未改变。随后按 Tab。
3. 失败轨迹中第一个 Tab 将焦点落在 `DialogSurface`，而非可操作按钮。

#### 修复与验收

1. 在当前源码按原组合重放，记录遮罩实际命中及遮罩、Escape、首个 Tab 之后的焦点。再分别只点遮罩、只按 Escape 做单变量对照，核对 `OverlayDialogPresenter` 激活路径、`DialogSurface` 焦点回退和 Tab 导航之间的关系。
2. 修复已确认的焦点入口或导航路径。模态已打开时，Tab 和 Shift+Tab 应从当前焦点进入或继续遍历实际可操作元素。本场景保持现有遮罩、Escape 和显式关闭策略。
3. 重放原组合后弹窗仍开启，关闭回调和业务提交均为零。Tab 和 Shift+Tab 在 `Cancel`、`Remove` 间双向循环。取消和确认各仅触发一次 `Finished`，只有确认修改成员数据。
4. 取消后焦点回到 `RemoveMember`。确认会在 Hero 的 `Finished` 回调中禁用 `RemoveMember`，消费端复验的后备焦点拟用页面上仍可操作的下一项 `OpenRightDrawer`。框架验收核对合法触发目标的恢复和失效目标的处理，Hero 验收核对业务后备目标。

证据见 `.artifacts/evidence/p09/inspection.txt` 及失败轨迹 `modal-final-frames.trx`。源码入口见 [OverlayDialogPresenter](../../../src/AtomUI.Desktop.Controls/Dialog/OverlayHost/OverlayDialogPresenter.cs) 和 [DialogSession](../../../src/AtomUI.Desktop.Controls/Dialog/DialogSession.cs)。

## 修复后交付记录

优先复用 Hero 已有页面、数据和输入驱动，在 AtomUI 当前源码上建立针对预期行为的失败证据。修复后以同一场景和断言复验。每项记录源码和环境、命令与结果、实际焦点或状态观察、测试去留与清理。具体控件的临时用例和专用产物在验收后清理，再用 `python3 scripts/verification/test.py run --scope iterate --path <实际改动模块>` 或精确 `dotnet test --filter` 验证最终工作树，并运行 `git diff --check`。按实际改动合批执行模块验证。 [单元测试与验收规范](../../engineering/development/test-value-and-lifecycle.md#4-新增功能与-bug-修复执行流程)

各子项独立记录经验证的 AtomUI 产物或版本。Hero 使用对应产物重放受影响页面，P03 用原生 `OtpLineEdit` 验证系统粘贴，P05 在同一实例验证覆盖输入，P06 和 P09 重放各自的焦点场景。逐日禁用按 API 单独记验收。Drawer 暂缓状态与 Hero 候选是否放行分别在各自记录中确认。

### 本轮复验与实现

以 `release/6.0` 的 `f1fe32ec4` 为修复前基线。在 macOS 27.2.1 arm64、SDK 11.0.100、Debug/net10.0、Avalonia 12.2.0 下，通过临时 MSBuild 导入把探针编入 Hero 现有测试工程。以当前源码构建的桌面控件 DLL 替换隔离输出中的发布版 DLL，复用同一 Hero 页面、主题注册与输入驱动。修复前运行 6 项，5 项因目标行为失败，仅 Dialog 的单独 Escape 对照通过。

| 子项 | 修复前观察 | 实现与验收要点 |
| --- | --- | --- |
| P05 | 已全选 0–32，弹层先于文本编辑打开，结果为 `Alex Chen · alex.eng@example.comExternal guest`。 | 编辑器先处理 `TextInput`，筛选弹层随后打开。弹层退场结束时，既有焦点恢复入口让已聚焦的筛选编辑器继续持有焦点，避免重置选区。 |
| P03 | 点击原生 OTP 格后，Ctrl+V 留空，同实例文字输入得到 `428503`。 | 桌面控件识别平台粘贴快捷键，读取后验证焦点与编辑位置并复用 `InsertText`。原生 macOS `NSWindow` 同页接收合成系统 Command+V，得到 `428503`。 |
| P06 | 日历格收到 Escape，事件到达 picker 隧道后未被处理，弹层仍开着，开始输入框暂显 `2027-04-29`。 | 范围选择器接收本弹层内未处理的 Escape。原场景回退到空值，焦点回到开始输入框。复验还覆盖已提交端点、两次确认和固定打开。 |
| P09 | `(16, 220)` 命中遮罩内部 `Border`。单点遮罩让焦点移到 `OverlayDialogPresenter`，首个 Tab 落到 `DialogSurface`。单独 Escape 保持 `Cancel` 焦点。 | 遮罩子树的左键按下和抬起在隧道阶段消费，保留按钮焦点和原关闭策略。消费端通过临时 `Closed` 接线核对确认后焦点可移到 `OpenRightDrawer`。 |

P05 用同一临时驱动做了两次对照。发布版重放全选并输入会追加旧文本，当前产物在输入后才展开，字段和过滤值精确为 `External guest`。补充探针在弹层关闭请求时设置全选。只有文本路由修复的中间产物仍在关闭完成时把选区从 `0–32` 折叠为 `32–32`。加入焦点保护后，同一步骤的选区仍为 `0–32`，随后输入成功替换。

最终 Hero 定向运行使用 `dotnet test --no-build --filter`，选中 8 个临时原场景与对照用例，以及 5 个既有成员表单、搜索、日期和模态用例。结果 13/13 通过、0 跳过。隔离消费端使用当前源码生成的 `AtomUI.Desktop.Controls.dll`，SHA-256 为 `e3bc437017727d8c6f938123704a6e2455bf2446e3928d212905fe1b4d626024`。macOS 原生 OTP 验证使用 SHA-256 为 `a105e9237420f2b7a89f4ac0e5355aaab0ecf316368d14361764e89e7108525a` 的产物，后续源码差异限于 ComboBox 焦点恢复。

Hero 后备焦点和本地 DLL 消费均已用临时驱动验证。正式包版本绑定及 Hero 页面的后备焦点接入仍按消费端流程跟踪。逐日禁用 API 草案待评审，普通 Drawer 拖动继续暂缓。

### 清理后验证

临时探针、宿主、隔离的测试程序集和原始 TRX 已清理。四个控件源码文件的成员布局检查与基线均为 18 项存量诊断。修复使用现有的强类型输入与焦点 API。

```bash
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls/ComboBox \
  --path src/AtomUI.Desktop.Controls/OtpLineEdit \
  --path src/AtomUI.Desktop.Controls/DatePicker \
  --path src/AtomUI.Desktop.Controls/Dialog
```

清理后的定向验证结果为 `iteration-passed`，总耗时 161.739 秒。Shadcn 85 项、生成器 473 项、Gallery 2 项，共 560 项通过。`git diff --check` 通过。

## 6.3.2 本地预览

仓库版本源升至 `6.3.2`。以 `3f793df99` 为源码基线，使用版本覆盖 `6.3.2-local.1` 生成 36 个 Release 包。DataGrid 使用基线中的编译输入，本轮打包时已核对 22 个工作区差异输入。主线合并布局方向提交 `e8971b8ba` 发生在打包完成后，包内资源按锁定基线重新核对。

- **包验证** Release 构建通过。36 个包的声明、资产内容及适用目标框架契约通过，与 6.3.1 的包布局一致。ApiCompat 报告 6 个包共 18 项 `CP0001`，均为随程序集版本变化的生成类型 `ControlPackageGroup_*`。消费方需同步升级相关 AtomUI 包并重新编译生成注册数据。
- **本地投递** 36 个包均已投递到 `AtomUILocal`（`/Users/chinboy/Data/nuget-atomui-local`），逐包 SHA-256 与构建产物一致。桌面控件包的 SHA-256 为 `79b879f215c5fb1d1d6cb7e9d8ae3a57efc81a9061dffa66b9ae7d566e8fd811`。
- **普通消费** 使用干净缓存从本地源还原，.NET 10 独立桌面宿主启动并加载 `AtomUI.Desktop.Controls` 6.3.2.0，显示六个 OTP 格。仓库的 `NamedResources` 夹具在 6.3.1 与此预览上均因应用类型缺少 `partial` 报 `ATOMUILOC008`。
- **Hero 复验** 已发布的独立字体包 `AtomUI.Fonts.Inter 6.3.1` 精确依赖 `AtomUI.Core 6.3.1`，直接还原报 `NU1107`。按本地预览重新构建配套字体包并放入临时验证源后，Hero 从实际本地源消费框架包，现有表单、搜索、日期和模态定向测试 5/5 通过。字体包的正式配套发行仍单独跟踪。

## 底部 Drawer 拖动关闭

当前控件契约及动效交接见 [Drawer 设计](../../controls/desktop/feedback/drawer/overview.md#底部手柄关闭) 与 [实现原理](../../controls/desktop/feedback/drawer/implementation.md#底部拖动关闭)。

原 Hero 对话框与抽屉场景在 macOS 原生 AtomUI `NSWindow` 上重放，客户区为 780 × 600 DIP，缩放 2×。输入进入真实窗口的 Avalonia 路由。发布版 6.3.1 和当前源码默认实例均以实际命中的标题文字重放 100 DIP，面板仍在 Y=280 DIP，且保持开启。同一实例先从右侧验证滚轮到达第 18 项并应用，再从底部复用已应用选项。候选宿主使用原 Hero 页面与 Hero 主题、英文资源及运行时注册，候选桌面控件程序集来自当前源码 Debug/net10.0 构建。

| 验收 | 原生观测 |
| --- | --- |
| 采样有效性 | `screencapture` 按 NSWindow 编号取得 1560 × 1200 PNG。同一状态 A/A 像素差异为零，1 DIP 扰动可检出，恢复后像素差异回到零。人工核看浅色打开、跟手、回弹及深色跟手帧。 |
| 跟手、回弹 | 打开高度 320 DIP，阈值 96 DIP。42 DIP 短拖使浅色面板上缘从像素行 562 到 646，回弹后回到 562。手柄命中、遮罩命中、滚动偏移 372 DIP、草稿、已开启状态和页脚焦点均满足断言。 |
| 阈值、关闭 | 越阈后松手回到阈值以下会回弹。96 DIP 松手时首个退场位置为 96 DIP，面板当时仍挂层。完成后一次 `Closed`，捕获已释放，移除 Hero 的焦点回调后框架仍归还触发按钮焦点，底层首击生效。重开显示已应用的第 18 项。 |
| 中断及减少动效 | 钉住、捕获丢失、注入的触控取消均回弹。验证减少动效即时回弹及关闭。深色场景下程序关闭接管 100 DIP 位移，迟到的指针释放不重复关闭。触控证据来自框架输入路由，实体触屏待实机确认。 |
| Gallery | 自定义位置示例的底部实例启用拖动。页面检查核对生成的 `DrawerDragHandleStyle`、`Background=#1677FF` 和无事件回退。 |

候选原生驱动通过 80 条断言，拍摄 11 帧。成员布局检查与基线均为 15 项存量诊断。临时驱动、截图及专用输出已清理。

清理后对 Drawer 和 Drawer Gallery 示例执行定向验证，构建通过，Shadcn 38 项、生成器 393 项、Gallery 42 项通过。模块选择器同时选入标记为 `Explicit=true` 的 `Measure_Design_Language_Scenarios`，因该专项测量未运行而返回证据不完整。对同一 Gallery 选择做 `--no-build --no-restore` 复核，正常测试 42/42 通过，明确识别出跳过的是该专项测量。变更范围的 `git diff --check` 通过。

### 2026-12-02 独立 Demo 脚本复验

在仓库外构建独立 Demo，以 `ProjectReference` 引用当前工作区桌面控件源码。临时用同一套 Core 和生成器重建 Hero 主题包，解决旧包的启动清单格式不匹配。Demo 复用原 Hero 筛选页面，在 macOS `NSWindow` 的 780 × 600 DIP、2× 缩放下运行。运行程序集与源码构建输出 SHA-256 一致，值为 `287FC66AEACA49C3E86D7D123B2729E1DCE123868F5E3C8C2047FF8FC4514735`。

脚本退出码 0，84 条断言通过，按窗口编号取得 13 帧原生截图。同状态 A/A 像素差为零，1 DIP 扰动可检出，恢复后差异为零。默认关闭功能时下拖标题 100 DIP，面板位移为零。开启后浅色 42 DIP 短拖使握把平移 84 像素，回弹回到第 584 行，滚动、焦点与草稿保留。松手阈值与首个退场呈现位置均为 96 DIP，关闭一次后归还触发焦点并验证底层首击。深色下拖 100 DIP，握把平移 200 像素，重开保留已应用选项。钉住和注入触控取消均回弹。已核看浅色跟手、回弹和深色跟手帧，临时 Demo、重建产物和截图已清理。

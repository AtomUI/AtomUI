# Ant Design 桌面增强进度

[任务和判据](../plans/2026-12-23-antd-desktop-features.md)以 AD 编号关联。基线 4efee7168，技术验收和用户审查分别记录。所有任务尚未提交。

[三批代码复审](#三批代码复审)覆盖 17 项，修正 10 个复现问题。本次复审定向测试 1,191 项通过，脚本验收 17/17，资源生命周期 28/28。

三批共 17 项均完成开发、行为验证和脚本离屏视觉检查。第一批 6 项、第二批 6 项、第三批 5 项。按各项最终改动路径复验，16 项返回 `iteration-passed`。AD16 的 93 项测试已通过，原生发布与平台交互另附本机证据，CLI 仍为 `pending`。各任务测试集有交叉，数量不累加。

用户已审校 AD17 两条巴西葡语文案，代码和交互仍待用户审查。

| 批次 | ID | 模块 | 当前状态 |
|---|---|---|---|
| 1 | AD01 | Pagination、ListView、DataGrid | 技术验收通过（离屏） |
| 1 | AD02 | Cascader 与 CascaderView | 技术验收通过（离屏） |
| 1 | AD03 | Select | 技术验收通过（离屏） |
| 1 | AD04 | QRCode | 技术验收通过（离屏） |
| 1 | AD05 | 日期和时间选择器 | 技术验收通过（离屏） |
| 1 | AD06 | Space | 技术验收通过（离屏） |
| 2 | AD07 | TreeView | 技术验收通过（离屏） |
| 2 | AD08 | Drawer | 技术验收通过（离屏） |
| 2 | AD09 | Steps | 技术验收通过（离屏） |
| 2 | AD10 | DataGrid 滚动 | 技术验收通过（离屏） |
| 2 | AD11 | DataGrid 详情 | 技术验收通过（离屏） |
| 2 | AD12 | Upload | 技术验收通过（离屏） |
| 3 | AD13 | ListView | 技术验收通过（离屏） |
| 3 | AD14 | DatePicker | 技术验收通过（离屏） |
| 3 | AD15 | Splitter | 技术验收通过（离屏） |
| 3 | AD16 | Motion | 本机专项通过，CLI pending |
| 3 | AD17 | 辅助功能 | 技术验收通过（离屏） |

## 执行记录

验收环境为本机 macOS arm64，临时 Proof.csproj 引用当前工作区源码。各项执行 `dotnet build` 后启动 `bin/Debug/net10.0/Proof`，通过系统窗口列表确认进程与窗口。按窗口号执行 `screencapture -x -o -l` 未取得原生画面，图像证据来自真实窗口内控件的 `RenderTargetBitmap`。表中视觉结论仅覆盖离屏渲染。V 中的三元数字依次为静止对照、移动 1 DIP、还原三个阶段与基准帧的差异像素数。最终验证命令中的路径相对仓库根目录。

### AD01@v1

- R/B　同一脚本旧版 4×10→20 仍在第 4 页，推荐值空，第 31 项不可见。新增可选策略和事件信息。默认页码 4、推荐 2，采纳后 21–40。末页 50×20→30 为 33 且一次通知。普通切页、无数据、停用与恢复无推荐。总数 int.MaxValue 时 21474837×100→50 得 42949673。ListView 双端均为 2、内部索引 1，DataGrid 双端均为 2，只有一次有效请求、起始索引 20。
- V　桌面 DLL ABF8E0C95090，PID 47892，窗口 1068，2×。macOS 原生截窗返回 could not create image from window，使用 RenderTargetBitmap。静态、移动 1 DIP、还原差异 0/11558/0，明暗文字命中 1259/1345 像素，已检查分页选中、列表首行 Record 21 和表格双端。仅验证窗口内布局。
- F　无适用既有控件用例，临时工程及媒体已删除。首次发现期间台账有更新，稳定后重跑 `python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls.Shared/EventArgs/PageChangedArgs.cs --path src/AtomUI.Desktop.Controls/Pagination`，Shared 24 类 286 项与 Generator 1 类 379 项，iteration-passed，67.259 s。外层计时脚本在结束时用了 zsh 保留变量，已改正，核对了 CLI 日志和报告。git diff --check 通过。

### AD02@v1

- R/B　旧版独立用例留下祖先半选，勾父后同时选中子项，取消子项时父项丢失。增加 IsCheckStrictly 并由主题下传。相同用例通过，直接视图及实际下拉都验证，切换模式、回填、禁用、追加节点、ShowParent、MaxCount=1 通过，联动模式包含 4 项。
- V　B0AB8BF40128，PID 50860，窗口 1105，离屏 2×，0/13649/0。明暗文字 7051/7357 像素，人工核对父项半选与勾选、England 和 London 两个独立标签。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Cascader`，DesignLanguages.Shadcn 通过 47 项（2.56 秒），Generator 通过 379 项（2.179 秒），`iteration-passed`，共 43.407 秒。

### AD03@v1

- R/B　旧版两种模式均把输入保留为过滤文本，SelectionChanged 为零。改后 Tags 一次选中 Joe/London/Lin，拒绝 Bob/Full。Multiple 仅 Joe/Lin。跨行、引号委托、大小写比较、禁用、上限、删除、模拟组词和普通过滤通过。文本通过实际搜索框注入，未改系统剪贴板，尚无系统粘贴或输入法端到端证据。
- V　D30FEC308716，PID 55381，窗口 1549，离屏 2×，0/5696/0。首次 A/A 差 1916，复测标题激活颜色波动 1967，临时空标题后门禁通过。明暗文字 4454/4724，5 项在 285×58 内分两行，检查了顺序和边界。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Select`，DesignLanguages.PrimeNG 通过 4 项（5.552 秒），DesignLanguages.Shadcn 通过 48 项（7.711 秒），Desktop.Controls.DataGrid 通过 29 项（3.329 秒），Generator 通过 988 项（80.664 秒），AtomUIGallery 通过 2 项（4.889 秒），`iteration-passed`，共 189.84 秒。

### AD04@v1

- R/B　旧版短长码改为 4 时均仅有 2 px 边框，没有静区。复验去掉边框，QuietZone 为零时边距为零，4 时四边分别为 64 和 29 px，对应定位图案 112 和 50 px，误差小于 1 px。负数归零。长码切 H 和 3 模块为 18 px。
- V　5266178E9B14，PID 58806，窗口 1797，离屏 2×，0/44285/0。检查短长码、深色主题白底、蓝色中心图标、清空及恢复。未做摄像头实扫。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls/QRCode --path src/AtomUI.Desktop.Controls/QRCode`，Controls 通过 34 项（2.725 秒），Generator 通过 379 项（2.393 秒），`iteration-passed`，共 45.878 秒。

### AD05@v1

- R/B　原单值和范围清除后都无事件且无法关闭按钮。单值日期和时间用指针按下释放，范围用 Space 键。各一次，事件内四个控件的值和范围两个端点均空。开关和只读隐藏按钮，程序赋值、禁用后调用 Clear 不增加计数。表单重置按同一清除路径静态检查。
- V　8301AF77DD52，PID 60916，窗口 1988，离屏 2×，0/17153/0。明暗文字 5283/5545，14×14 按钮按状态显隐，值清空、空输入和范围分隔符清晰，4 次焦点均留在控件内。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Primitives/InfoPickerInput`，Generator 通过 379 项（3.55 秒），`iteration-passed`，共 47.979 秒。

### AD06@v1

- R/B　旧版两行高度仍为 24、16，列宽 22。新增 Stretch 后两行高 60、40，行距 12，竖排列宽 96。显式高度 28 不变，ItemHeight 70 及恢复默认正常。Start、Center、End 偏移为 0、18、36。
- V　3A33DA250161，PID 62422，窗口 2254，离屏 2×，0/6756/0。检查拉伸区域填色、深色文字 5265 像素、行距与灰色固定尺寸项。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls/Space`，Controls 通过 34 项（3.943 秒），`iteration-passed`，共 30.521 秒。

### AD07@v1

- R/B　旧版无定位接口，目标未生成。折叠数据查询、缺失段、三层展开、默认选择与焦点保持、显式选择聚焦通过。懒加载一次，连续请求仅最后一次定位生效，显式取消与脱离窗口都通过。
- V　63F9246CA58C，PID 66710，窗口 2428，离屏 2×，0/7677/0。初次将行末 2 DIP 间隙计入判据。复核 BringHeaderIntoView 后直接测标题，144 + 26 = 170，完整进入视口，Item 24 深色高亮可见，文字 5094 像素。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/TreeView`，Generator 通过 379 项（3.981 秒），`iteration-passed`，共 40.73 秒。

### AD08@v1

- R/B　旧四边均无手柄。增加独立热区。四向各从 205 拖到 250，按键到 258，超出上限收敛为 330，丢失捕获回到 258，共 8 次完成事件。50% 在 644 宽为 322，宿主宽 265、135、410 时依次为 160、135、205，恢复后仍是百分比。开关关闭手柄消失。
- V　FFF7E8A5571D，PID 71849，窗口 2577，离屏 2×，0/3075/0。检查左右上下边界位置、遮罩及底部 6 DIP 热区与关闭手柄并存，明暗内容均未裁切。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Drawer`，DesignLanguages.Shadcn 通过 30 项（2.992 秒），Generator 通过 379 项（2.564 秒），`iteration-passed`，共 48.657 秒。

### AD09@v1

- R/B　11 项原先全部显示，现 Initial=4，MaxCount=5，当前 9 时为 4、…、8、9、10、…、14。省略符不触发请求，原始编号 10 返回 10。首尾、删除尾项、取消上限均验证。
- V　4A0D8968BB3B，PID 74827，窗口 2621，离屏 2×，0/25057/0。检查深浅色、连接线和纵向。470 DIP 的并排标题末项多行，改用可选 TitlePlacement=Vertical 后完整显示。未自动覆盖用户布局。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Steps`，Generator 通过 379 项（3.111 秒），`iteration-passed`，共 42.078 秒。

### AD10@v1

- R/B　旧版 47 行无论对齐均停在 y=0。同步、异步和偏移接入后，首次测量末行多出 7 DIP，切换 36→56 行高时跨窗落在旧位置。按新窗口实测高度再算一次，行高变化同步重建索引。原重载保持可见位置，未知键和非有限偏移已测。
- V　4A0D8968BB3B，PID 79033，窗口 2666，离屏 2×，0/8660/0。冻结第一列，217.5 DIP 视口中顶部+10、居中、底部−4 分别为 10、90、176.5。末行 180.5+37，改高后 160.5+57。36 DIP 示例正文受默认内边距挤压，复核 56 DIP 明暗截图文字完整。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Rows.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Selection.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Virtualization.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Scrolling.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Privates.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGridScrollAlignment.cs`，Desktop.Controls.DataGrid 通过 119 项（3.301 秒），Generator 通过 404 项（4.247 秒），`iteration-passed`，共 33.077 秒。

### AD11@v1

- R/B　原手动展开列没有表头操作，单行 57 DIP。开启表头用 Space 激活，批量仅一次事件，展开高 121 DIP。收起第一行显示混合态。滚至第 30 行仍展开，批量收起后为 57。换页隔离，模板不匹配行跳过，关闭开关卸载表头。
- V　4A0D8968BB3B，PID 83635，窗口 2691，离屏 2×，0/23596/0。检查表头、行图标与明细、分页，暗色文字 5828 像素。目录级 iterate 562 项通过，477.716 秒，目录命中发布级 native-aot 和 package-layout 导致 pending，未做发布验证。以下按改动文件复验。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridDetailExpanderColumn.cs --path src/AtomUI.Desktop.Controls.DataGrid/Column/DataGridRowExpander.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.PageDetails.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Privates.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.RangeLoading.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Rows.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.cs --path src/AtomUI.Desktop.Controls.DataGrid/Themes/DataGridRowExpanderTheme.axaml`，Desktop.Controls.DataGrid 通过 119 项（2.981 秒），Generator 通过 404 项（4.237 秒），`iteration-passed`，共 33.973 秒。

#### AD11 追加验收

- 追加回归　收起唯一匹配行后原为混合态，替换为零匹配模板后仍显示旧明细。改为只统计已知可展示行并重新计算可见性，三项失败断言均转为通过。远程未加载行仍按批量默认值估算。
- V　D2149D02788B，PID 6056，窗口 3193，离屏 2×，0/23596/0。第二页无匹配时表头收起且无旧明细，前述翻页、按行与离屏复用用例同时通过。
- F　临时工程及媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.PageDetails.cs --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Rows.cs`，119+404 项，iteration-passed，32.703 秒。

### AD12@v1

- R/B　实际两级目录输入原先得到两个 note.txt，路径、时间和重试断言失败。改后队列显示 project/a/note.txt 与 project/b/note.txt。模拟传输 2 次加失败重试 1 次，修改时间均为 2026-01-05T04:03:02Z，进度到 100%。自动上传缺省路径时间为空，移除成功，7 类无效路径被拒绝。
- V　E3F726274FF4，PID 89113，窗口 2708，离屏 2×，0/5185/0。复核等待中和完成状态、明暗色同名文件可区分，暗色标题 5925 像素。通过存储输入接口注入，无网络请求。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls.Shared/Upload --path src/AtomUI.Desktop.Controls/Upload`，Controls.Shared 通过 33 项（2.253 秒），Generator 通过 384 项（2.459 秒），`iteration-passed`，共 40.075 秒。

### AD13@v1

- R/B　原列表在滚动 138 DIP 后无组头且无法定位。300 条 12 组，跳第 9 组 y=0，原组头空格折叠后行数 312→287，筛选仅余第 6 组后吸顶头折叠仅剩 1 行，选择保持空。
- V　CC81C03C135C，PID 91058，窗口 2732，离屏 2×，0/28967/0。推入时旧头 y=−16、高 32，新头 y=16。暗色跳第 11 组实现数小于 50，复核浅色筛选、Up 键焦点行 y=32，关闭恢复。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/ListView`，Generator 通过 379 项（2.243 秒），`iteration-passed`，共 33.826 秒。

### AD14@v1

- R/B　原单日输入无多选开关。纯日期模式表单回填三值去重为两日，42 格中 2 个选中，草稿加至 3 后 Esc 回退，确认后 3 个写回。Backspace、移除按钮、清空、只读、方向键和 Enter 通过，恢复单值选中 1 格，范围面板 84 格。
- V　95CEE3B5B394，PID 93985，窗口 2764，离屏 2×，0/8394/0。首版标签默认文字未渲染，换用 ContentControl 后脚本断言两条日期文字可见。自定义模板暗色可见，285 DIP 五标签折三行，高 124 DIP。单选与多选离屏弹层图均见偏移阴影，原生合成结果待复核。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls.Shared/Dates --path src/AtomUI.Desktop.Controls/DatePicker --path src/AtomUI.Desktop.Controls/DateViewer/Internal/DatePanelAutomationPeer.cs --path src/AtomUI.Desktop.Controls/DateViewer/Internal/DateViewerCellAutomationPeer.cs --path src/AtomUI.Desktop.Controls/Primitives/InfoPickerInput`，Controls.Shared 通过 286 项（37.083 秒），DesignLanguages.Shadcn 通过 47 项（2.611 秒），Generator 通过 379 项（2.118 秒），AtomUIGallery 通过 2 项（2.783 秒），`iteration-passed`，共 103.071 秒。

### AD15@v1

- R/B　默认折叠 1 次创建 0 次卸载。开启后先复现 0 次卸载和旧视图存活。调整呈现器模板后 1 次卸载、6 轮回收后原视图和校准样本均释放，右面板存活。原数据保留，展开累计构造恰好 2 次。保留既有 WorkflowCases.Splitter 中释放断言。`python3 scripts/verification/lifecycle.py controls --select AtomUI.Desktop.Controls.Splitter --repeat 2` Release 原生专项 4/4，无缺项。
- V　27650345B90A，PID 96546，窗口 2804，离屏 2×，0/12141/0。核对 311→0→311 DIP，右侧扩到 622 DIP，无旧内容残影，暗色标题 6393 像素。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/Splitter`，Generator 通过 379 项（2.021 秒），`iteration-passed`，共 33.366 秒。

### AD16@v1

- R/B　旧版无系统入口。启动读 macOS 的 NSWorkspace 偏好为正常，切换窗口时重读。脚本在系统信号入口模拟开关，未改系统设置。6 条 Token 过渡由 200 ms 降为 0。淡入与返回顶部中途切换后 100 ms 内到终态，循环进度固定，直接设置偏移 365 DIP 生效。恢复后循环继续，局部关闭仍生效。
- V　DBA1E1C610E7，PID 98801，窗口 2846，离屏 2×，0/12596/0。正常 286 ms 颜色 #b1d9ff，偏移 535.98 DIP。减弱后 #1e90ff、偏移 0，恢复后终态同色。暗色标题 6557 像素。
- F　临时专项已清理。git diff --check 通过。`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Native/NativeMotionSettings.cs --path src/AtomUI.Core/Animations/Motion/Motion.Preference.cs --path src/AtomUI.Core/Animations/Motion/Motion.cs --path src/AtomUI.Core/Animations/Motion/Playback/MotionPlayback.cs --path src/AtomUI.Core/Animations/AnimationExtensions.cs --path src/AtomUI.Controls/FloatButton/AbstractBackTopFloatButton.cs --path src/AtomUI.Desktop.Controls/ThemeManagerBuilderExtensions.cs --path src/AtomUI.Core/Theme/Resources/TransitionDurationBinding.cs` 34+57+1+1 项通过，53.9 秒。CLI 保留 native-aot、platform-interaction 两项人工义务 pending，未写回执。以 AD16 工作树执行 Gallery PublishToLocal.ps1，osx-arm64 Release NativeAOT 输出校验成功。二进制 A9DCF2A7347B，PID 1440，系统窗口列表确认窗口 2854 为 1242×718，验证后停止。ReactiveUI 和 ReactiveUI.Avalonia 有 IL2104、IL3053 警告。Windows API 未上机，其他平台沿用主题及应用覆盖。

### AD17@v1

- R/B　原 OTP 仅有自带帮助、Tab 跳过清除、虚拟项为 -1/-1。脚本验证掩码、位序 4→3、错误文案同状态替换、警告、字段解绑、标签和帮助并存，英文和简中切换。OTP、LineEdit、SearchEdit、TextBox、Select、TreeSelect、Cascader 的 Tab 到达清除键，后三项及 OTP 空格清除后焦点回到宿主，Select 搜索和普通弹层 Esc 后焦点在控件内。首次模块构建被 ATOMUILOC007 拦截，用户审校通过 pt-BR 两条后才标为 final 并复验。
- V　D2149D02788B，PID 4108，窗口 2946，离屏 2×，0/13153/0。200 个候选仅生成 10 个容器。Team 064 标记 65/200，y 288 + 高 32 = 视口 320 DIP。核对清除焦点轮廓、错误和警告色、深浅主题与选项边界。Select 弹层离屏图也出现偏移阴影，与 AD14 一起留待原生复核。读屏检查覆盖 Avalonia 自动化接口，未做平台读屏实听。
- F　临时专项和媒体已清理。git diff --check 通过，`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Controls/Input/AbstractOtpInput.cs --path src/AtomUI.Controls/Localization/Common --path src/LanguagePacks/pt-BR/AtomUI.Controls.I18n.PtBR/Localization/Common/pt-BR.xlf --path src/AtomUI.Desktop.Controls/Form/FormItem.cs --path src/AtomUI.Desktop.Controls/Select --path src/AtomUI.Desktop.Controls/OtpLineEdit --path src/AtomUI.Desktop.Controls/Input --path src/AtomUI.Desktop.Controls/Cascader/Themes/CascaderTheme.axaml --path src/AtomUI.Desktop.Controls/TreeSelect/Themes/TreeSelectTheme.axaml`，Controls 通过 12 项（2.343 秒），DesignLanguages.PrimeNG 通过 8 项（3.619 秒），DesignLanguages.Shadcn 通过 48 项（5.081 秒），Desktop.Controls.DataGrid 通过 29 项（2.228 秒），Generator 通过 999 项（55.707 秒），Localization.IntegrationTests 通过 1 项（443.396 秒），AtomUIGallery 通过 5 项（2.89 秒），`iteration-passed`，合计 1,102 项，共 567.603 秒。

## 首轮实施复核

- 定向验证覆盖全部改动的运行时代码、模板和语言资源。按项目规则删除临时控件测试，唯一保留的测试增量是 AD15 在现有资源生命周期场景中加入的释放断言。未运行全量回归。
- TreeView 新增接口的四处参数注释已按 XML 多行规范修正。`python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls/TreeView` 复验 Generator 379 项通过，共 51.04 秒。对所有 85 个变更或新增的 C# 和 AXAML 文件执行 `python3 scripts/verification/comments.py check`，违规 0 项。
- AD17 的 `OtpPosition` 和 `OtpInvalid` 已按用户确认标为 `final`。巴西葡语官方包的完整依赖、部分依赖、未引用损坏目录和已引用损坏目录用例均符合预期。
- 所有功能改动完成后执行 `pwsh -NoLogo -NoProfile -File controlgallery/AtomUIGallery.Desktop/scripts/PublishToLocal.ps1 -publishRootPath <临时发布目录> -runtime osx-arm64 -buildType Release -publishAot true`。NativeAOT 产物校验通过，Gallery 二进制 SHA-256 前 12 位为 `D05BEE5B2130`。启动 5 秒后，系统窗口列表确认 PID 16426 的窗口 3246 可见，大小 1242×718。验证后已关闭。ReactiveUI 和 ReactiveUI.Avalonia 各报 IL2104、IL3053。该结果仅覆盖 macOS arm64 发布和启动。
- 根据[专项义务](../../engineering/workflows/affected-verification.md#专项义务)，AD16 的原生发布和平台交互无统一的已注册校验脚本。独立证据与 CLI 状态分别保留。Windows 系统减弱动画与平台读屏效果尚未实测。
- 已删除本轮临时工程、脚本、截图、原始日志、生命周期采样与 Gallery 临时发布目录。工作区文件检查和 `git diff --check` 通过。未暂存、未提交。

## 三批代码复审

在 `release/6.0` 的 `4efee7168` 与本轮开始时的未提交实现之间核对公开和受保护成员、模板、事件、虚拟化与资源持有关系。按前述 AD 编号重新执行 17 项验收。8 项中复现 10 个问题，标为 R01–R10。修复均保留本轮开始时的公开签名和默认配置。其余 9 项复验未发现新的功能缺陷。

### 逐项结果

临时外部应用直接引用当前源码项目，目标为 .NET 10，Avalonia 12.2.2，AntDesign 明暗主题，macOS arm64。以 `dotnet build` 构建，分进程执行每个场景。记录 327 次检查，含进程对应的 DLL 校验、行为断言、像素校准和主题切换。PID 和窗口号中间以斜杠分隔。桌面 DLL 的 SHA-256 前 12 位为 `C110125FC54A`。预检 BOOL001 提示内部属性命名，改为 `IsExpansionRequested` 后单独重新编译并重跑 AD07，记录采用 `0ADE35D32EF2` 的结果。

| 项 | 结论与证据 | 通过检查 | PID / 窗口 | 2× 离屏差异像素 |
|---|---|---:|---|---|
| AD01 | 保留三参数 PageChangedEventArgs 和旧切页语义。页长 10→20 时第 4 页推荐 2，ListView 上下同页，DataGrid 只发一次请求。空表、停用、末页和最大整数总数通过。 | 16 | 31331/3988 | 0/11558/0 |
| AD02 | 核对独立与联动切换、禁用项、追加节点和上限。独立模式选父不带子，取消子仍保留父。MaxCount 为 1 时拒绝第二项。 | 15 | 31379/3997 | 0/13649/0 |
| AD03 | 修复 R01。自定义选项内编辑器输入 Joe,Lin 原会选中两项。现在仅本实例当前模板的搜索框可以提交，异步粘贴也重查编辑器。普通 Tags 提交一次，自定义解析、比较、拒绝项通过。 | 10 | 31442/4006 | 0/5696/0 |
| AD04 | QuietZone 默认零，负数归零。短码和长码四边分别 64、29 px，纠错等级和图标变更后重绘正常。 | 13 | 31480/4015 | 0/44285/0 |
| AD05 | 单值、范围、日期和时间四种清除路径均只发一次 Cleared，事件内已清空。开关、焦点、只读和程序调用无误发。 | 23 | 31571/4024 | 0/17153/0 |
| AD06 | 保留原枚举值与显式尺寸。两行伸展到 60 和 40 DIP，显式 28 DIP 不变，竖排列宽 96 DIP。 | 13 | 31614/4033 | 0/6756/0 |
| AD07 | 修复 R02、R03。定位被覆盖后旧分支仍展开，同步重入加载器时第二次定位提前失败。现在共享加载与展开意图区分，子项写入后才完成等待。取消后缓存一项且保持收起，再定位成功，重入也只加载一次。 | 21 | 32900/4141 | 0/7677/0 |
| AD08 | 修复 R04。原 50% 宽拖回起点会被写为 322 px。现在保留 50%，调整宿主后尺寸 160→135→205 DIP，四边及键盘共 8 次有效通知，回到起点不通知。 | 35 | 31803/4051 | 0/3075/0 |
| AD09 | 首尾和当前窗口的真实步骤数量符合 MaxCount，省略项无点击，触发返回原索引 10，删除和恢复上限通过。 | 11 | 31924/4060 | 0/25057/0 |
| AD10 | 旧滚动重载保持可见行位置。冻结列场景下顶部加偏移、居中、底部减偏移实测 10、90、176.5 DIP，变更行高、末行及无效参数通过。 | 23 | 32010/4069 | 0/8660/0 |
| AD11 | 修复 R05。单行展开再批量收起，翻页返回旧明细复现。批量操作现在移除本页已有的单行状态和测量缓存。往返后行与表头均收起，最后匹配行、空模板匹配和卸载表头通过。 | 16 | 32119/4078 | 0/23596/0 |
| AD12 | 同名文件按目录区分，修改时间随请求与重试保留。拒绝七种无效路径。模拟传输完成、移除和自动上传通过。 | 19 | 32175/4087 | 0/5185/0 |
| AD13 | 修复 R06。模板清空时旧组头隐藏但控件仍引用原视口和组头。现在解除订阅并清空两个字段，重新套用模板后折叠有效。顶推 −16 DIP，方向键目标位于组头下方 32 DIP。 | 16 | 32230/4096 | 0/28967/0 |
| AD14 | 修复 R07、R08。自动化 Select 原会反选，现只选目标日期，重复选、加、减均幂等。单值与集合间切换原无表单通知，复验五次有效切换恰好五次通知，月切年无重复。草稿、回滚、标签与范围通过。 | 30 | 32354/4105 | 0/8394/0 |
| AD15 | 修复 R09。派生 ContentControl 已开启释放但折叠仍保留原 Border，现匹配派生面板并替换为占位 Panel。默认保留，开启后旧视图弱引用回收，展开使用原数据仅重建一次。 | 11 | 32459/4114 | 0/12141/0 |
| AD16 | 复核系统偏好、应用覆盖、局部禁用、循环和中途终止。模拟偏好切换后过渡归零，滚动到顶，直接设置偏移仍生效，恢复动效通过。 | 16 | 32502/4123 | 0/12596/0 |
| AD17 | 修复 R10。虚拟候选按可见选项计数，排除组标题和隐藏行。Team 064 从 69/210 改为 65/200，Work 3 从 4/12 改为 1/8，再切换到 2/9、3/10。OTP 掩码和表单帮助、七种清除键及焦点恢复通过。 | 39 | 32595/4132 | 0/13153/0 |

首轮窗口激活期间 AD16 静止对照出现 2,045 个差异像素，AD14 与 AD17 也出现焦点不稳。改为等待测试窗口激活、焦点稳定后执行，重跑各项。实测全部满足静止与还原为零、平移 1 DIP 有差异。复看分页、标签、遮罩、表头、组头顶推、焦点和暗色画面。原生截窗仍失败，只认可离屏渲染。Select 和 DatePicker 弹层阴影仍需原生复核。覆盖范围仍受原记录中的平台、系统输入、读屏、扫码及网络条件限制。

### API、兼容性和生命周期

- 外部 C# 调用项目以警告即错误编译，覆盖旧的 `PageChangedEventArgs(int, int, int)`、`ScrollIntoView(null, null)`、`ScrollIntoViewAsync(key, null, default)` 和日期清除与重置。加载外部 AXAML 的 15 个控件，核对属性注册、包装器、附加属性与默认值。异步对齐重载保留显式偏移参数，避免旧的第三参数 `default` 发生重载歧义。验证只覆盖用到的调用路径，未做全包二进制兼容性比对。
- `dotnet build src/DesignLanguages/AntDesign/AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign/AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign.csproj --framework <TFM> --no-restore` 在 net8.0 和 net11.0 下均为零警告、零错误。运行验证使用 net10.0。
- `python3 scripts/verification/lifecycle.py controls --select AtomUI.Desktop.Controls.<控件名> --repeat 2` 逐项运行 Splitter、Select、ListView、TreeView、Drawer、DatePicker、DataGrid，Release 每项 4/4，共 28/28，无缺失或失败断言。派生面板、过期搜索框、失效导航和模板替换另外在临时应用中验证。
- 结构检查工具 `check-control-project.py` 以 `--theme-loading auto` 检查 Controls、Desktop.Controls、Desktop.Controls.DataGrid，修复前后均有 17 条错误，均在三批变更文件以外。建议由 68 条降至 66 条。三批变更文件内仍有 6 条结构建议，涉及 DataGrid 大文件及分片名称、DrawerContainer、Splitter、Steps 和 TreeView 的属性顺序。未扩大到其他控件的存量整理。变更涉及的 89 个 C# 和 AXAML 文件通过 `comments.py check`。

### 清理后定向验证

临时控件工程、脚本、构建副本、图像和生命周期证据已清理。本轮没有新增常驻测试文件，保留初次实施的 Splitter 释放断言。运行以下命令得到 `iteration-passed`，总耗时 164.821 秒。24 个输入映射到 5 个测试工程、47 个测试类。PrimeNG 4 项、Shadcn 78 项、DataGrid 119 项、Generator 988 项、Gallery 2 项，共 1,191 项通过。未执行全量回归。本轮未改动 AD16 原生实现，首轮 macOS NativeAOT 记录和平台专项 `pending` 状态见上文。

```sh
python3 scripts/verification/test.py run --scope iterate \
  --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.Rows.cs \
  --path src/AtomUI.Desktop.Controls/DatePicker/DatePicker.cs \
  --path src/AtomUI.Desktop.Controls/DatePicker/DatePickerEditSession.cs \
  --path src/AtomUI.Desktop.Controls/DatePicker/DatePickerPresenter.cs \
  --path src/AtomUI.Desktop.Controls/DateViewer/Internal/DatePanelSession.cs \
  --path src/AtomUI.Desktop.Controls/DateViewer/Internal/DateViewerCell.cs \
  --path src/AtomUI.Desktop.Controls/DateViewer/Internal/DateViewerCellAutomationPeer.cs \
  --path src/AtomUI.Desktop.Controls/DateViewer/Internal/IDatePanelHost.cs \
  --path src/AtomUI.Desktop.Controls/Drawer/Drawer.cs \
  --path src/AtomUI.Desktop.Controls/ListView/ListView.cs \
  --path src/AtomUI.Desktop.Controls/Select/Select.cs \
  --path src/AtomUI.Desktop.Controls/Select/SelectCandidateList.cs \
  --path src/AtomUI.Desktop.Controls/Select/SelectCandidateListItem.cs \
  --path src/AtomUI.Desktop.Controls/Select/SelectResultOptionsBox.cs \
  --path src/AtomUI.Desktop.Controls/Select/Themes/SelectCandidateListItemTheme.axaml \
  --path src/AtomUI.Desktop.Controls/Splitter/Splitter.cs \
  --path src/AtomUI.Desktop.Controls/Splitter/Themes/SplitterTheme.axaml \
  --path src/AtomUI.Desktop.Controls/TreeView/TreeView.AsyncItemDataLoad.cs \
  --path src/AtomUI.Desktop.Controls.DataGrid/DataGrid.PageDetails.cs \
  --path src/AtomUI.Desktop.Controls/DatePicker/DatePicker.Multiple.cs \
  --path src/AtomUI.Desktop.Controls/Drawer/DrawerInfoContainer.Resize.cs \
  --path src/AtomUI.Desktop.Controls/ListView/ListView.Sticky.cs \
  --path src/AtomUI.Desktop.Controls/Select/Select.Tokens.cs \
  --path src/AtomUI.Desktop.Controls/TreeView/TreeView.Navigation.cs
```

`git diff --check` 通过。仍在主工作区 `release/6.0`，未暂存、未提交。

# NumericUpDown 桌面重构验收记录

基线为本地 `release/6.0` 的 `3d80c7860`，开发分支为 `optimize/NumericUpDown`。范围包括共享数值编辑、桌面模板、Gallery 示例及对应测量入口。[迁移说明](../../controls/desktop/data-entry/numeric-up-down/changelog.md) 记录模板类型、属性声明位置、清除图标回退和前缀路径的变化。

## 行为与交互

- 基线上的编辑探针复现了外部赋值丢失前导零、输入中间态清空数值、字符串模式与精度同时启用时原文被覆盖、外部字符串越界、错误文本失焦后被覆盖和模式切换丢失编辑器。隐藏浮动手柄以透明度、位移和实际命中为准，子节点仍挂载不能单独作为失败判据。
- 临时驱动引用工作区 `AtomUI.ControlBaseline`，以 AtomUI Window 运行。重构后 `dotnet probe.dll trace` 重复八次原操作序列，328 个断言通过。覆盖绑定清空、Form 通知次数、原文、尾零、超长输入、正负舍入、德语小数点、运行时转换器替换、范围、Tab、键盘、左右手柄、模式切换和空后缀居中。输入 `01.2350` 并以两位精度提交，原文不变，数值为 1.24。显示精度改变不再反向修改程序赋值。
- `feedback` 96 项通过，核对两种模式、四种外观下的外部校验错误、转换错误、Form 警告、只读、键盘和显式排版。`integration` 56 项通过，含 32 个动画采样点、滚轮向外传递、CompactSpace、DataGrid 数值列编辑与取消、ColorPicker 48 DIP 输入和下拉框换格式，以及从 Gallery 提取的四个专用 Semantic Style 在两种模式下的实际 Setter 值。
- 120 × 32、值 1、允许清除、动效开启时，以真实指针路径验证按钮先于编辑器命中。额外的 160 DIP 无效文本场景曾在悬停前取点、悬停后点击时未清除。`flight` 14 项通过，7 个时点按钮中心从窗口横坐标 159 移至 141，编辑区右边界与按钮左边界同步。原坐标移出按钮后能命中步进区，点击当前中心能清空。保留原有避让动效。
- 模板替换、反复切换和卸载重挂后检查旧按钮不再触发，单次清空只有一次通知。堆分析定位点击后的短期引用来自 Avalonia 长按计时器。处理计时器并 GC 后，旧外框、按钮、编辑器、宿主四个弱引用均释放。
- 关联问题单独记录。未进行任何数值编辑时，直接把 `ColorPickerView.Format` 从 Rgba 改为 Hsva，属性更新但 RGB 面板仍可见。用同一驱动替换为基线两个控件程序集，结果相同。实际下拉选择可切换到 HSV。未改 ColorPicker。
- 数值同步对照本地 `/Users/chinboy/Projects/ReferenceProjects/Avalonia` 的 12.2.1 标签（`f82550b9c`），读取 NumericUpDown 的失焦提交、模板接入和格式化流程。未切换参考仓库工作区。

## 设计语言与渲染

以 `AtomUI.GalleryPerformance --list-variants` 和同一套主题请求构造器为准。每个样式均测试浅色和深色、标准和紧凑密度。每个主题覆盖 Input / Spinner × Outlined / Filled / Borderless / Underlined × Small / Middle / Large / Custom。用同一窗口动态换肤并检查前后缀、实际尺寸、对齐、手柄、编辑、清除、上下键、禁用和范围。修改前后各有 1,536 个布局组合，分别通过 7,344 个断言。

| 设计语言 | 样式 | 每个样式通过的主题数 | 布局组合 |
| --- | --- | ---: | ---: |
| AntDesign | Default | 4/4 | 128 |
| PrimeNG | Aura、Lara、Nora | 各 4/4 | 384 |
| Shadcn | Vega、Nova、Maia、Lyra、Mira、Luma、Sera、Rhea | 各 4/4 | 1,024 |

48 组 Skia 图像均有像素差异，涉及前后缀文本、局部行内对齐和换肤时的边框。没有以逐像素一致作为结果。原生 macOS 2× 窗口抽查 AntDesign 浅色标准、PrimeNG Lara 深色标准和 Shadcn Luma 浅色紧凑。重复帧差 0 像素，控件加宽 1 DIP 后差 539 像素，恢复差 0。三组价格示例的蓝色边框分别命中 2,680、2,736、2,504 个像素，重量示例的紫色下划线各命中 1,280 个像素，逐通道容差 8。

内层编辑器精简前后复用同一窗口驱动再次逐一核对上述 48 组，分别通过 9,108 项断言。包含长文本滚动、Tab 和空格清除、切换模式保留选区、格式化、校验、重用编辑器和专用语义样式。47 组截图完全一致，AntDesign 浅色紧凑的差异局限于 1 × 9 像素区域，无通道差值超过 8 的像素。再次运行原生 2× 截图，扰动和还原结果与上文一致。

## 性能对照

`AtomUI.Performance --verify-numericupdown-states` 基线有 7 项失败，其中 6 项误把静态语义部件当作动态移除节点，1 项为自定义图标清空后未恢复默认图标。改为检查同一节点的显示、折叠和旧内容释放后通过。

首次重构后，16 个场景中有 14 个分配量增加。内层编辑器继承完整 TextBox 模板，实际树中出现第二套 InputControlFrame、布局、内容承载和附件。保留同一个 EmbeddedTextBox 类型和编辑功能，用宿主局部主题去掉重复外框与附件，默认实例从基线 55 个视觉节点降到首轮 54 个，最终 47 个。

下表是精简后 Release/net10.0 的一次配对诊断。两侧使用同一 `AtomUI.Performance` 和相同运行依赖，历史版本只重编共享控件和桌面控件。三轮交替运行 `--suite numericupdown --count 15 --json`。每个根实例的中位耗时为 Elapsed.Ticks ÷ 10,000 ÷ 15，分配为字节数 ÷ 1,024 ÷ 15。Batch30 每个根包含 30 个数字输入框。

| 场景 | 原耗时 ms | 现耗时 ms | 原分配 KiB | 现分配 KiB | 视觉节点 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Default | 8.069 | 7.135 | 1009.1 | 898.2 | 55 → 47 |
| AllowClear.Empty | 7.858 | 6.472 | 1089.3 | 978.9 | 58 → 50 |
| AllowClear.Value | 6.755 | 6.752 | 1089.3 | 978.8 | 58 → 50 |
| StringMode | 4.773 | 6.222 | 1021.7 | 910.5 | 55 → 47 |
| KeyboardDisabled | 4.195 | 6.339 | 1006.5 | 896.4 | 55 → 47 |
| SizeLarge | 3.612 | 5.048 | 1005.5 | 896.0 | 55 → 47 |
| SizeSmall | 3.676 | 3.442 | 1006.5 | 895.9 | 55 → 47 |
| Filled | 3.292 | 3.502 | 1006.8 | 896.3 | 55 → 47 |
| Borderless | 3.043 | 3.297 | 1003.5 | 892.9 | 55 → 47 |
| Disabled | 2.876 | 3.240 | 1025.8 | 914.0 | 55 → 47 |
| OuterAddOns | 3.282 | 3.152 | 1047.4 | 935.6 | 57 → 49 |
| InnerTextAddOns | 2.848 | 2.738 | 1031.4 | 920.6 | 57 → 49 |
| InnerIconAddOns | 2.916 | 2.468 | 1078.9 | 968.3 | 57 → 49 |
| StatusError | 3.049 | 2.381 | 1011.2 | 899.9 | 55 → 47 |
| StatusIcon | 2.824 | 2.652 | 1057.7 | 937.9 | 56 → 48 |
| GalleryShape.Batch30 | 124.176 | 104.845 | 31462.1 | 28108.7 | 1668 → 1428 |

全部 16 项的分配中位数下降。耗时受机器负载影响，单次诊断的 Borderless 中位数仍有波动。Gallery 基线首屏实际加载 17 个编辑器，旧的 30 个同时加载条件超时。修改后以首批 5 个编辑器、配套外框和布局稳定为就绪条件。先后各测 30 次时，重复导航耗时中位数从 274.68 上升到 346.22 ms，分配从 118,157.31 降至 116,133.50 KiB。正式专项改用交替进程测量，核对每轮实际编辑器、外框与卡片数，原始轮次以当前工作区自动回执为准。

## 构建与验证

- Release 控件及 Gallery 性能工具编译通过。Complex 样例以 `dotnet publish -c Release -r osx-arm64 --self-contained true -p:PublishAot=true -p:FixtureRealDesktop=true` 发布并运行，24 项检查后输出 `PRODUCT_PASS selected`，包括 ButtonSpinner 基础主题、应用覆盖和本地定制。ThirdParty 测试夹具有 5 条 ATOMUIGEN042 警告。
- 成员审计覆盖共享基类和桌面控件目录共 6 个 C# 文件、3 个控件声明，27 项结构问题降到 0。两处源码注释检查均为 0。控件、主题和 Gallery 不新增常驻测试。复用并修正既有测量入口。
- 仅在核验工具自测中保留专项选择、配置隔离、证据失效和失败回执的回归检查。新增测试先复现就绪条件和控件状态文件未被任何已登记对照覆盖的问题。共用入口中的其他改动仍保留原有专项限制。
- 临时验收用例、历史输入、截图和转储按测试生命周期清理。模块范围为共享编辑器、桌面控件、Gallery 页面、两处性能入口和本次修改的核验工具。此前 Debug 与 Release 的单测各 433 项通过，但未登记的专项无法附加。现在按 [NumericUpDown 与 Gallery 导航](../../engineering/workflows/affected-verification.md#numericupdown-与-gallery-导航) 分别执行两种配置的 check 和定向 run。核对 `.artifacts/verification/specialist.json` 中的两份独立回执以及 `latest.json` 的剩余义务。未运行全仓回归。

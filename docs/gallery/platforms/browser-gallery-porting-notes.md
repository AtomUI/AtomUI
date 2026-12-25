# AtomUI Gallery Browser 主题与宿主架构

本文档记录 AtomUI Gallery Browser 的当前宿主、Control 包注册、平台主题选择和验证边界。它描述最新实现，
不再把迁移期的手工 Token 白名单、聚合主题或最小主题清单作为维护方案。

## 1. 设计结论

Browser Gallery 继续复用 Desktop Gallery 的产品模块、导航、路由和 ShowCase。应用侧使用与 Desktop 相同的
Control 包入口，在 `AppBuilder` 链上登记配置（`.UseAtomUI(BrowserGalleryApplication.Configure)`）：

```csharp
public static void Configure(IAtomUIBuilder builder)
{
    ArgumentNullException.ThrowIfNull(builder);
    builder.UseLanguages(
        GalleryLanguageDefaults.Resolve(CultureInfo.CurrentUICulture),
        [LanguageTags.EnUS, LanguageTags.ZhCN, LanguageTags.ZhTW, LanguageTags.PtBR]);
    builder.WithDefaultFontFamily(FontFamily.Parse(
        $"{AlibabaSansFontConstants.FontFamily}, {AlibabaPuHuiTiFontConstants.FontFamily}, $Default"));
    builder.UseDesktopControls();
    builder.UseDesktopExtras();
    builder.UseDesktopColorPicker();
    builder.UseDesktopDataGrid();
    builder.UseGalleryControls();
    builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
    builder.UsePrimeNG();
    builder.UseShadcn();
    builder.WithInitialDesignLanguage<AntDesignLanguage>();
}
```

Browser Gallery 在 `AppBuilder` 链上通过 `WithFontAlibabaSans()` 和 `WithFontAlibabaPuHuiTi()` 注册已显式引用的
NuGet 字族包。上面的默认字体链引用已注册的字族。

浏览器是单线程运行时，配置回调不提前执行，内核在 `Attach` 中同步提交（见
[宿主差异](../../architecture/systems/startup/lifecycle.md#9-宿主差异)）。

平台差异由 Control 包内部处理。Browser 项目不维护 Control Token 类型列表、主题 ResourceInclude 清单或逐
Control 注册调用。

## 2. Browser 宿主

`BrowserGalleryView` 继承 `GalleryBrowserShellView`，只提供产品配置、`WorkspaceWindowViewModel` 工厂、
`CaseNavigation` 工厂和 Browser 字体。导航分组、默认页面、路由、OverlayLayer、media breakpoint、footer 和
ShowCase 生命周期由 `AtomUI.GalleryKit.Desktop` 与 `AtomUIGalleryModule` 统一维护。

Browser 启动通过 ReactiveUI Avalonia 集成使用与 Desktop 相同的路由登记入口：

```csharp
await AppBuilder.Configure<BrowserGalleryApplication>()
    .UseReactiveUI(build =>
        build.ConfigureViewLocator(locator => AtomUIGalleryModule.RegisterViews(locator)))
    .StartBrowserAppAsync("out");
```

`AtomUI.Native` 通过 NuGet 的 `buildTransitive` 资产为使用 Avalonia.Browser 12.2.1 或 12.2.2 的单线程浏览器应用登记 .NET
JavaScript 初始化器。运行时在 managed `Main` 前加载该模块，Gallery 和下游应用沿用 `StartBrowserAppAsync`。
`UseDesktopControls()` 的应用级生命周期持有原始键盘输入订阅。路由 `KeyDown` 仍收到原键符号，DOM 编辑器接管输入时
才抑制 Avalonia 随后的字符合成。模块将 `insertText` 送到 Avalonia 现有提交入口，并合并同一次编辑中的
`compositionend`。释放订阅时同步停用 JS 拦截。

Browser 不缓存、预热或手工创建 ShowCase 页面，也不维护独立页面枚举和 `switch` 工厂。
`AtomUIGalleryModule.RegisterViews` 复用私有固定路由元数据，仅向传入 locator 登记延迟工厂；完整配置仍由
应用的 `UseGalleryControls()` 通过 `UseGalleryKit(AtomUIGalleryModule.Configure)` 构建。该复用不会保存 Browser 应用、页面实例、字体或本地化结果，
也不会把 ReactiveUI 默认的 locator 工厂变为单例。详见 [路由登记边界](https://github.com/AtomUI/AtomUI.GalleryKit/blob/release/6.0/docs/modules/desktop/configuration-and-routing.md)。

## 3. 生成式 Control 包注册

主题注册主线：

```mermaid
flowchart LR
    App["BrowserGalleryApplication"] --> Entry["UseDesktopControls / optional packages"]
    Entry --> Generated["PackageMetadata"]
    Generated --> Controls["exact Control descriptors"]
    Generated --> Assets["ControlTheme asset manifest"]
    Assets --> Filter["platform identity / asset selector"]
    Filter --> Provider["Browser ControlThemesProvider"]
    Provider --> Styles["Avalonia Styles"]
```

每个包的生成入口一次性注册：

- 每个 public、可主题化 Control 的 exact CLR type、identity 和可选 Own Token descriptor。
- 每个独立 `*Theme.axaml` 叶子的 owner、引用 Control identity、Semantic Part Theme 契约和资产 URI。
- 生成的强类型 `XxxTokenResource` 和主题资源加载包装。

运行时不扫描程序集或 AXAML，不根据 `TargetType`、继承或 `BasedOn` 推断 identity。

### 3.1 Common Controls

`UseCommonControls()` 在 native window 与 Browser 下分别使用 `CommonControlThemesProvider` 和
`BrowserCommonControlThemesProvider`，两者都接收同一份生成 descriptor 和资产 manifest。Common Browser 路径
不再排除 `EmbeddableControlRootTheme.axaml`。

`EmbeddableControlRootTheme.axaml` 曾在 Browser 启动时把 Token 返回的不可变 Brush 直接赋给要求具体
`SolidColorBrush` 的 `TopLevel.SystemBarColorProperty`。当前在 API 边界显式创建 `SolidColorBrush`，因此该主题可由
Common generated resources 正常加载：

```xml
<Setter Property="TopLevel.SystemBarColor">
    <SolidColorBrush Color="{atom:SharedTokenResource ColorBgContainer}" />
</Setter>
```

这个修复保留主题资产完整性，不需要为 Browser 维护 Common 主题例外清单。

### 3.2 Desktop Controls

`UseDesktopControls()` 注册 Desktop 包及其 Common 包依赖。注册生成器读取类型的 `UnsupportedOSPlatform` 标记，
为控件描述符和引用这些类型的主题资产生成平台筛选。Desktop 和 Browser 使用同一份可用主题资产。

当前 Browser 排除的 identity 是：

```text
AdornerLayer
Window
WindowTitleBar
```

这是平台能力筛选，不是 Token 白名单。其余被选择 Control 仍拥有完整 identity、可选 Own Token 和全部可配置
Global Token。

`OtpLineEdit` 已通过 Avalonia.Browser 12.2.1 单线程宿主的 NuGet 消费验收。裁剪和 AOT 两种发布包均验证了
数字输入和输入法提交去重。Chrome 中的 AOT 发布包还用 macOS 系统拼音验证了 `LineEdit` 和字符模式的
`OtpLineEdit`，两处均只写入一次选中的汉字。

Control 包不维护 Browser 专用主题替代资产。Button 家族必须通过 `ButtonTheme.axaml`、`DropdownButtonTheme.axaml` 和
`IconButtonTheme.axaml` 本身支持 Native 与 Browser；不得通过 `Buttons/Themes/Browser/` 或 `BrowserButtonThemes.axaml`
复制一套平台视觉。

### 3.3 Optional Packages

Extras、ColorPicker 和 DataGrid 也通过各自的 `PackageMetadata` 一次性注册 descriptor、主题
叶子和 Provider。Browser Gallery 使用正常的 `UseDesktopExtras()`、`UseDesktopColorPicker()` 和
`UseDesktopDataGrid()`，不维护额外 Token 类型列表。

## 4. Token 边界

Browser 与 Desktop 使用同一 ThemeSchemaRegistry 规则：

```text
Configurable Control Tokens = All registered Global Tokens + Current Control Own Tokens
```

Control 级配置可以覆盖任意已注册 Global Token；合法但没有被当前 Control 消费的 Token 可以没有视觉效果。
Own Token 与 Global Token 禁止同名，未知名称报错。Browser 不维护“这个页面或主题用了哪些 Token”的依赖或
白名单。

AXAML 继续使用统一资源语义：

- `SharedTokenResource` 读取真正的 Global Token。
- `XxxTokenResource` 读取 Xxx Control 的 Effective Global Token 或 Own Token。
- Semantic Part Theme 显式引用 owner 与真实 Part Control 的 TokenResource。

## 5. Runtime 初始化

Desktop Control 包的初始化回调在所有平台注册 `MotionTransformOptionsAnimator`，使 Browser 中 FloatButton 等依赖
`TransformOperations` 的动效不会停留在隐藏起始态。存在 `IInputManager` 时安装 `ToolTipService`。
桌面窗口的宽度断点由模板内的 `MediaBreakPointIndicator` 测量，包初始化时无需安装全局查询。

Window、WindowTitleBar 和其他 native host 能力由 exact identity 筛选与运行时 feature 判断隔离，不能通过减少
全局 Token schema 或手工删主题来规避。

## 6. 调试结论

| 现象 | 根因 | 当前处理 |
| --- | --- | --- |
| Browser 启动出现 `ImmutableSolidColorBrush -> SolidColorBrush` 转换异常 | `TopLevel.SystemBarColorProperty` 是具体类型 API 边界 | 在 `EmbeddableControlRootTheme` 显式构造 `SolidColorBrush`，并保留回归测试。 |
| 新 Control 或主题在 Browser 中容易遗漏 | 迁移期维护了独立 Token/主题清单 | 使用 generated package registration；只维护少量确有平台能力差异的 identity 排除。 |
| Button Browser 替代主题覆盖不完整或加载到 Native | Button 曾通过 Browser 专用主题资产复制平台视觉 | Button 家族只保留共享主题资产，Browser 注册不再做主题路径替换，并用回归测试禁止 Browser 专用主题目录。 |
| FloatButton 展开后子按钮保持隐藏 | Browser 未注册 `TransformOperations` animator | 所有平台注册 Motion animator，native-only 服务继续受 feature 判断保护。 |
| ReactiveUI 页面无法激活 | Browser AppBuilder 未注册 Avalonia activation 和共享 ViewLocator | `UseReactiveUI(...)` 与 `AtomUIGalleryModule.RegisterViews(...)` 统一注册。 |
| DOM 文本为空但页面实际已渲染 | Avalonia Browser 主要绘制到 canvas | 结合 splash error、当前端口 console、canvas 像素和截图验证。 |
| console 出现旧 wasm/端口错误 | 浏览器保留旧页面日志 | 每次 smoke 停止旧宿主并只判断当前 URL 的 console 与画面。 |

## 7. 验证基线

涉及 Browser 注册、包注册、共享主题或平台筛选时至少执行：

```bash
dotnet build controlgallery/AtomUIGallery.Browser/AtomUIGallery.Browser.csproj -c Debug
python3 scripts/verification/test.py run --scope iterate --path src/AtomUI.Desktop.Controls
dotnet test tests/AtomUIGallery.Tests/AtomUIGallery.Tests.csproj --framework net10.0 --no-restore
git diff --check
```

还必须实际启动 Browser，确认当前端口没有 splash error 或 console error/warn，并检查 canvas 非空、默认 Gallery
页面和受影响 ShowCase 可见。涉及共享主题注册时同时验证 Desktop build；涉及 descriptor、资源包装或裁剪边界时
执行 Gallery NativeAOT publish。

## 8. 扩展规则

1. 新 Control 按标准目录提供 public Control、可选 `[ControlDesignToken]` Own Token 和独立 `*Theme.axaml` 叶子，
   不修改 Browser Token/主题清单，也不新增 Browser 专用主题目录。
2. 只有确认 Control 依赖 Browser 不支持的平台能力时，才把 exact identity 加入 Browser 排除集合，并增加身份过滤
   与运行时测试。
3. 支持平台差异时，优先把差异收敛到共享 Control 实现、共享主题状态、公共 Avalonia 能力或明确的 host/capability
   adapter；不得通过 Browser 专用主题资产复制完整控件视觉。
4. Window、Dialog native host、Notification native host、文件系统和平台协议能力必须通过 feature 判断或独立
   host 边界处理，不能污染共享 Token schema。
5. Browser 启动异常优先定位完整异常类型和 API 属性边界；不要先删除主题资产或缩小 Global Token schema。

# 多设计语言主题登记与共享 Flyout 验证

工作树基线为 `release/6.0` 的 `695125fb4`，含本次评审开始时已有的未提交修改。环境为 macOS 27.2.1 arm64、.NET SDK 11.0.100、目标 `net10.0`。正式契约见[主题覆盖与冲突规则](../../architecture/foundations/control-registration-contracts.md#34-设计语言主题覆盖)。

## 可失败的场景

| 入口 | 修改前的观察 | 验收判据 |
| --- | --- | --- |
| 生成器跨包模板 | 基语言把 Shell 的嵌入控件从 Editor 换为 AlternateEditor。派生包删除 AlternateEditor 的标记时漏报，删除 Editor 的标记时误报 `ATOMUIGEN032`。 | 只核对有效外层所用的内层控件。同 Token 的平级语言各自选择模板，同时引用可选包时按包校验可选组合。 |
| 同键 BasedOn | 外部 Editor 主题通过同键 BasedOn 继承默认模板，同一个静态标记被计数两次。 | 同一模板在同一条嵌套路由中只计一次，模板内两个同名标记仍分别计数。 |
| 命名主题 | `AtomUI.Theme.2x.Demo.SplitButton` 被识别成旧设计语言键，生成器报 `ATOMUIREG016`。 | `2x` 无法作为语言 ID，键按普通命名资源导出。合法旧键保留迁移诊断。 |
| 手工包追加与首次登记 | 已有语言和控件槽位被重复声明，换成直接提供资源字典的路径后追加成功，普通类型键查询读到了冲突主题。加入资产与工厂匹配检查后，首次登记失败仍使字典持有资源宿主。 | 两种追加路径均在提交前报出双方资产；旧快照和模板仍可用。单独缺工厂时报告资产 ID，字典 Owner 保持为空。 |
| 共享 Flyout | Click 宿主打开后，将同一实例赋给已挂载的 Hover 宿主，遮罩消失，同一位置的外部点击失效。 | 原锚点、可见遮罩、外部点击关闭同时成立。活动宿主切换触发方式更新策略。替换后的 Hover 在真实命中锚点时静止保持打开，离开后关闭，Focus 打开时没有轻量关闭遮罩。 |

## 用例去留

Core 保留语言槽位、Token 继承、清单往返、追加原子性与首次登记失败的所有权断言。生成器将跨语言路由和同键 BasedOn 归入既有 Semantic Part 用例，命名键反例归入导出用例。这些契约影响第三方包的编译与每次启动，普通构建不能区分标记误报和漏报，现有初始注册测试也无法检出追加后泄漏到普通资源查找的问题。索引用例只使用内存数据，跨包检查使用 Roslyn 内存引用，所有权与追加使用 Core 既有 Headless 宿主。控件树、输入坐标和 NativeAOT 消费程序属于本次专项验证。

## 专项结果

- Gallery 使用 Headless 窗口、Skia 绘制和实际鼠标输入。Click 宿主先通过外部点击关闭对照；Hover 宿主接入后，原锚点与可见遮罩仍在，同位置外部点击再次关闭。替换实例后，指针留在锚点超过离开延迟仍打开，移出后关闭；切换到 Focus 后重新取得焦点，弹层打开且关闭遮罩未启用。
- 同窗三个局部作用域均使用真实 Desktop Button。Ant Design 与 PrimeNG 共用默认主题，Shadcn 构建了 `ShadcnButtonRoot`。给 Shadcn 按钮设置显式主题，正常布局后命中自定义模板中的具名部件。
- Release NativeAOT 使用 `dotnet publish -c Release -r osx-arm64` 对应的 RID、运行时及 ILC 10.0.14，运行两个独立可执行文件。双语言应用消费 Shadcn 模板后切回 Ant Design；仅启用 Ant Design 的应用仍引用 Shadcn 项目。ILC map 中 Shadcn Button 主题字典的 `Populate` 方法数量分别为 **1 / 0**，两个产物中的 QRCode 取值规则方法数均为 **0**。
- 临时控件测试、NativeAOT 消费工程、两个产物和 ILC map 已清理。正式实现沿用现有 Flyout 事件、Popup 遮罩和资源所有权桥。

## 清理后的模块复验

在系统临时目录和 Gallery 测试目录清理完成后，对以下四个项目执行 `dotnet test tests/<项目> --framework net10.0 --no-restore --filter '<筛选>'`。表中每个类名或命名空间片段使用 `FullyQualifiedName~`，多个条件以 `|` 连接。耗时为 VSTest 报告的测试时间。

| 项目 | 筛选片段 | 通过 | 耗时 |
| --- | --- | ---: | ---: |
| `AtomUI.Core.Tests` | `LanguageThemeIndexTests`、`ControlThemeAssetContractTests`、`ControlThemeAssetManifestTests`、`ThemeStartupTests`、`ControlRegistrationRuntimeTests`、`StartupPackageIndexDisabledPackageTests`、`ApplicationLocalizationStartupTests`、`ApplicationScopeTests`、`ThemeConfigProviderTests` | 97 | 1.85 s |
| `AtomUI.Generator.Tests` | `AtomUI.Generator.Tests.Registration.`、`SemanticPartGeneratorTests`、`DesignLanguageRegistrationGeneratorTests`、`ApplicationStartupHookGeneratorTests` | 242 | 21.09 s |
| `AtomUI.DesignLanguages.Parity.Tests` | `SampleParityTests` | 3 | 1.42 s |
| `AtomUIGallery.Tests` | `GeneratedStartupQueryTests` | 3 | 1.21 s |

共 **345 项通过，0 失败，0 跳过**。另运行 `dotnet run --project tools/validation/AtomUI.ThemeAssetsValidation --no-restore -c Debug`，实际物化 380 个主题资产并释放应用作用域。`python3 scripts/verification/test.py audit` 与 `git diff --check HEAD` 通过。FlyoutStateHelper 的成员布局检查为 1 个文件、1 个控件、0 个问题。

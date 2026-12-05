# AtomUI 编译期诊断规范

本文档定义 AtomUI 编译期 warning / error 的统一维护规则，适用于 Roslyn analyzer、source generator diagnostic、AOT 兼容诊断，以及后续 AXAML、Theme、Token 等可在编译期发现的问题。

编译期诊断的目标是把可静态证明的问题尽早暴露给开发者。诊断不是运行时异常说明，也不是一次性 bug 修复记录。

## 适用范围

新增或修改以下能力时必须遵循本文档：

- `DiagnosticAnalyzer` 报告的 warning / error。
- source generator 通过 `ReportDiagnostic` 报告的问题。
- AOT、trimming、动态成员访问、字符串 path 等编译期兼容性检查。
- 后续 AXAML、Theme、Token、资源注册等静态检查。

专项文档只描述领域背景和触发场景；诊断 ID、命名、severity、编码组织、测试要求统一维护在本文档中。

## 诊断 ID 规则

AtomUI 诊断 ID 使用固定格式：

```text
ATOMUI<DOMAIN><NNN>
```

示例：

```text
ATOMUIAOT001
ATOMUIGEN001
ATOMUIXAML001
ATOMUITOKEN001
```

规则：

- `ATOMUI` 是固定项目前缀。
- `DOMAIN` 使用大写英文领域名，不加下划线、点号或连字符。
- `NNN` 使用三位数字，从 `001` 开始递增。
- ID 一旦发布，不能复用，不能改变语义。
- 诊断废弃时在注册表中标记 deprecated，不把旧 ID 分配给新问题。

.NET / Roslyn 生态通常使用 `CS8602`、`CA1852`、`IDE0005`、`IL2026`、`SYSLIB0011`、`RS2008` 这类“字母前缀 + 数字”格式。AtomUI 也采用这种格式，避免 `ATOMUI_AOT_001`、`ATOMUI.AOT.001`、`ATOMUI-AOT-001`。

这种格式更适合 `.editorconfig` 和 `#pragma`：

```ini
dotnet_diagnostic.ATOMUIAOT001.severity = error
```

```csharp
#pragma warning disable ATOMUIAOT001
```

## 领域前缀

已保留的领域前缀：

| Prefix | 领域 | 用途 |
|---|---|---|
| `AOT` | AOT / trimming | NativeAOT、trimming、动态成员访问、字符串 path |
| `GEN` | Source generator | generator 输入、生成失败、生成物一致性 |
| `XAML` | AXAML | AXAML 静态结构、绑定、资源引用 |
| `TOKEN` | Theme / Token | Token 定义、注册、资源键、主题约束 |
| `LOC` | Localization | Language Catalog、XLIFF、语言元数据和静态语言包 |
| `REG` | Control Registration | TypeMap 控件/资源契约、Package bootstrap、工具链和浏览器后端诊断；已分配 `001`–`016` |
| `LINK` | 历史 Linked Registration | Deprecated / reserved，仅保留已发布 ID 的历史语义，不用于新注册体系 |

新增领域前缀前必须先更新本文档，说明用途和 owner。

## 当前诊断注册表

本表记录已有诊断。TypeMap 本地实现与验证状态见 [AOT 与裁剪架构](../../architecture/foundations/aot-and-trimming.md)。
`REG` 错误语义与历史 `LINK` ID 分列在后文。

[资源平台声明收敛](../../architecture/foundations/aot-typemap-registration.md#7-平台分支)已实现：平台域错误继续使用
`ATOMUIREG006`，输入来源改为 Control/资源 CLR 类型及程序集的标准声明。显式资源 `x:Class` 无法解析或身份不合法时，
使用 `ATOMUIREG003`，带 AXAML 位置、类名和所属程序集，不得当作无声明继续。域不一致报告资产、冲突目标或 Token owner。
资源类校验限于 ResourceDictionary/ControlTheme 根；其他合法 AXAML 根不产生这类错误。退役的 `LINK` ID 不复用。

| ID | Category | Severity | Trigger | Fix | Owner |
|---|---|---|---|---|---|
| `ATOMUITHEME001` | Theme | Error | 应用开启首次装载接入，但构建工具缺失，或 Avalonia 运行时输入未通过身份、目标框架或 IL 接入校验 | 按诊断核对工具和程序集路径。若 Avalonia 内部接入点变化，需要适配相应成员或控制流 | 基于包的构建接入 |
| `ATOMUITOKEN001` | Token | Error | 编译主题输入无效、超限，或构建中间产物不能可靠生成 | 修正 XML/输入路径及容量，清理失效输出后重建 | Compiled theme input task |
| `ATOMUITOKEN002` | Token | Error | 编译主题绑定失败，或设计语言 / 控件取值规则的声明不合法，包括：主题 XML 的 `Language` 不由任何被引用的语言包声明（`Design language '…' is not declared by any referenced language package.`）、未知或重复的 Control、未知 Token、`<LanguageTokens>` 里的名称不是该语言的语言 Token、`Locked` 用在非种子或条件段 / Control 上、条件段里的 Control 固定轴、Token 类型没有静态字面量能力或字面量转换失败、包内重复的主题 `Id`（在 XML 行列，该主题不生成程序）；`[DesignLanguage]` 类不是派生自 `DesignLanguage<TLanguageToken>`、带公开无参构造函数的非抽象非泛型类，`Id` 不返回常量字符串，语言 Token 类型未在同一程序集用 `[LanguageDesignToken]` 声明，`[LanguageDesignToken]` 类不是派生自 `LanguageDesignToken` 的顶层非泛型类；`[ControlTokenRule]` 类不是带公开无参构造函数的非抽象非泛型类、未恰好实现一次 `IControlTokenRule<TLanguageToken, TToken>`、`TToken` 不是绑定了控件的控件 Token，或两个推导类绑定同一对类型（在出错的类型上） | 按带源位置的诊断修正主题定义或声明；主题引用的语言需由本程序集或被引用的语言包声明 | Compiled theme generator / Derivation generators |
| `ATOMUIREG001` | Registration | Error | 顶层主题导出目标、key 不明确或重复 | 声明可解析的 target 和唯一 Type/string key | Registration generator |
| `ATOMUIREG002` | Registration | Error | TokenResource 没有唯一且可访问的实际 owner | 修正 namespace 或 Token 契约 | Registration generator |
| `ATOMUIREG003` | Registration | Error | 主题目标不可访问、开放泛型或不是 StyledElement；资源 x:Class 不能绑定到本程序集的可访问具体资源类 | 使用可访问的具体主题目标 | Registration generator |
| `ATOMUIREG004` | Registration | Error | include 非常量、缺失、构造环，或 StaticResource 没有词法/显式 include 来源或可验证默认 type-key 条件（全包同名字符串导出不算依赖） | 修正 URI、依赖或资源作用域 | Registration generator |
| `ATOMUIREG005` | Registration | Error | package、Group、Token owner、资产或生成符号身份冲突 | 保留唯一且一致的完整身份 | Registration generator / TypeMap linker |
| `ATOMUIREG006` | Registration | Error | marker ABI/Group 无效、目标框架不受支持或与官方 TypeMap API/实际工具版本不匹配、平台字符串/资源域不兼容，或链接后端不受支持 | 重新构建匹配 ABI 的包/后端并修正平台或链接配置 | Registration generator / TypeMap linker |
| `ATOMUIREG007` | Registration | Error | 可达 TypeMap accessor 未正确转换，或 Sweep/输出产物与转换结果不一致 | 启用匹配后端，重新链接并验证生成 accessor/helper | TypeMap linker |
| `ATOMUIREG008` | Registration | Error | Native8 发布的隔离输出、SDK/runtime、trim 或 whole-program 输入不满足已验收边界 | 使用受支持的 Native8 发布参数并保持 registration scope 输出隔离 | Native8 build backend |
| `ATOMUIREG009` | Registration | 已退役 | 历史启动分区后端降级诊断，片段统一在启动提交时执行，不再产生 | 删除旧 `AtomUICriticalControls` 配置；编号保留，不复用 | Registration generator |
| `ATOMUIREG010` | Registration | 已退役 | 历史 `BootstrapRegistration` 标记校验；分级启动删除后该标记不存在，不再产生 | 删除旧标记；编号保留，不复用 | Registration generator |
| `ATOMUIREG011` | Registration | Error | 应用引用包清单缺失、版本不兼容、编码损坏或程序集身份不一致 | 用当前生成器重建诊断指出的二进制包 | Startup image linker |
| `ATOMUIREG012` | Registration | Error | 应用包、Control、资产、导出或语义依赖冲突 | 保留唯一身份，修正 owner 和资产声明 | Startup image linker |
| `ATOMUIREG013` | Registration | Error | 二进制或本项目编译主题所需 owner、Token 类型、key、阶段或能力与应用契约不匹配 | 以应用实际 schema 重建主题，程序集版本号单独变化不构成错误 | Startup image linker |
| `ATOMUIREG014` | Registration | Error | 语言模块/目录/翻译槽冲突、格式文本无效或静态声明支持语言缺少翻译覆盖 | 修正二进制语言数据并补齐该语言在最终 en-US 回退之前的目录覆盖 | Startup image linker |
| `ATOMUIREG015` | Registration | Warning | 具体 Application 不能自动实现启动镜像 host | 使用顶层非泛型 partial Application，或显式 UseStartupImage 并手动 Attach | Startup image linker |
| `ATOMUIREG016` | Registration | Error | 顶层 ControlTheme 使用旧覆盖键，语言段为合法语言 ID 且类型段匹配目标 CLR 类型 | 声明程序集的 DesignLanguageThemePackage，将键改为匹配 TargetType 的 x:Type | Theme export generator |
| `ATOMUIAOT001` | AOT | Warning | 已知 data member path 的 model type，但找不到 generated accessor | 给类型、接口或基类添加 `[GenerateDataMemberAccessors]`，或显式传入 `IDataMemberAccessorDescriptor` | DataMemberAccessors |
| `ATOMUIAOT002` | AOT | Warning | model type 有 generated accessor，但目标 path 不会被生成 | 改成可访问实例属性、修正 path，或显式传入 descriptor | DataMemberAccessors |
| `ATOMUIAOT003` | AOT | Warning | 使用字符串常量 path，编译期无法确认 model type | 使用 `nameof(Type.Property)`，或显式传入 descriptor | DataMemberAccessors |
| `ATOMUIGEN001` | Generator | Warning | `[GenerateScopedResourceHost]` 标记的类型不是非泛型 partial 顶层 class | 改为非泛型 `partial class`，或移除该 attribute | ScopedResourceHost |
| `ATOMUIGEN002` | Generator | Warning | `[GenerateScopedResourceHost]` 标记的类型未继承 `AvaloniaObject` | 只在非 Visual `AvaloniaObject` 描述对象上使用该 attribute | ScopedResourceHost |
| `ATOMUIGEN003` | Generator | Warning | `[GenerateScopedResourceHost]` 标记的类型继承了 `Control`、`StyledElement` 或 `Visual` | Visual 控件应使用视觉树资源宿主，不使用该 attribute | ScopedResourceHost |
| `ATOMUIGEN004` | Generator | Warning | `[GenerateScopedResourceHost]` 标记的类型已经实现 `IResourceHost` 或 `IThemeVariantHost` | 删除手写实现后再使用该 attribute，或移除该 attribute | ScopedResourceHost |
| `ATOMUIGEN013` | Generator | Error | Control Design Token 继承链包含未标记或具体中间层，或没有到达 `AbstractControlDesignToken` | 显式标记每个非根层，并把中间层改为 `abstract` | ControlDesignToken |
| `ATOMUIGEN020` | Generator | Error | 具体 `[ControlDesignToken]` 终端未声明 `sealed` | 封闭终端；需要复用时另建标记的抽象定义层 | ControlDesignToken |
| `ATOMUIGEN021` | Generator | Error | Control Design Token 定义层或终端使用泛型 | 改为非泛型 Token 类型 | ControlDesignToken |
| `ATOMUIGEN022` | Generator | Error | 继承链中的属性同名、隐藏或形成重复 schema key | 只保留一个具有稳定语义的属性声明 | ControlDesignToken |
| `ATOMUIGEN023` | Generator | Error | Own Token 属性为 static、indexer、显式接口实现、访问器不可访问、`init`-only、`required` 或 virtual/abstract/override | 改为生成代码可访问的非 virtual 实例普通 get/set 属性，或使用 `[NotTokenDefinition]` 排除辅助属性 | ControlDesignToken |
| `ATOMUIGEN025` | Generator | Error | 抽象 Control Design Token 定义层名称不以非空 `Token` 后缀结束 | 使用表达家族语义的 `*Token` 名称 | ControlDesignToken |
| `ATOMUIGEN026` | Generator | Error | Control Design Token 声明为嵌套类型 | 把 Token 移到 namespace 下作为顶级类；泛型容器中的嵌套 Token 仍使用 `ATOMUIGEN021` | ControlDesignToken |
| `ATOMUIGEN027` | Generator | Error | Semantic Part 的 Control/Part 声明、名称、path、class、cardinality 或 customization 非法 | 按 Semantic Part 声明契约修正 `[SemanticPart]` | SemanticParts |
| `ATOMUIGEN028` | Generator | Error | 同一 Control 的 Part name、path 或 selector class 重复 | 为每个 Part 使用唯一名称、path 和 `.semantic-*` class | SemanticParts |
| `ATOMUIGEN029` | Generator | Error | Semantic Part `ContractType` 不是 public `StyledElement` | 使用稳定且公开可引用的 Avalonia 类型 | SemanticParts |
| `ATOMUIGEN030` | Generator | Error | `SelectorAndTheme` 缺少合法的 public get/set `ControlTheme` 属性契约 | 修正 `ThemePropertyName`、属性类型、public setter 或 `ContractType` | SemanticParts |
| `ATOMUIGEN031` | Generator | Warning | Semantic Part 未声明引入版本 | 设置非空 `Since` | SemanticParts |
| `ATOMUIGEN032` | Generator | Error | 某个 ControlTemplate 的 marker 数量不满足 cardinality | 为每个适用模板补齐或移除 marker，或修正 cardinality | SemanticParts |
| `ATOMUIGEN033` | Generator | Error | marker 节点类型不能赋值给 `ContractType` | 把 class 放到兼容节点，或重新设计稳定 ContractType | SemanticParts |
| `ATOMUIGEN034` | Generator | Error | Control 声明静态 Part，但不存在适用的可分析 ControlTemplate | 提供叶子 ControlTheme/ControlTemplate，或仅在真实动态创建场景使用 `RuntimeCreated` | SemanticParts |
| `ATOMUIGEN035` | Generator | Error | 同一 ControlTemplate 节点同时承担多个 Semantic Part | 将不同公开职责拆分到独立节点，每个节点只保留一个 Semantic Part marker | SemanticParts |
| `ATOMUIGEN036` | Generator | Error | 已声明 Part 的 `Classes.semantic-*` marker 使用了 false 或动态值 | 使用静态 `Classes.semantic-*="True"`；状态变化通过属性或伪类表达 | SemanticParts |
| `ATOMUIGEN037` | Generator | Error | Semantic Style 的完整 CLR identity 与另一生成候选、当前程序集已有类型或 canonical XML namespace 下可见的引用程序集 public 类型冲突 | 调整 Control 或 Part path 命名，或移除占用 `AtomUI.Theme.Styling` 生成 identity 的类型 | SemanticParts |
| `ATOMUIGEN038` | Generator | Error | Semantic Part 的 `Since` 不是 `major.minor.patch` 三段式发布版本（例如写成版本线 `6.0` / `6.2`，或带 `v` 前缀、预发布后缀、段数不符） | 写成具体发布版本，例如 `6.2.0` | SemanticParts |
| `ATOMUIGEN039` | Generator | Error | 具体 Application 手写了 `RegisterServices` 重写，但方法体内没有调用 `ApplicationStartup.Attach` | 在 `base.RegisterServices()` 之后调用 `ApplicationStartup.Attach(this)`，或删除手写重写让生成器生成 | ApplicationStartupHook |
| `ATOMUIGEN041` | Generator | Warning | ControlTheme 读全局 Token 的 TokenResource 种类与 TargetType 的 Token 身份不匹配：有身份的 TargetType 用了 `SharedTokenResource`，或无身份的 TargetType 用了 `SharedTokenResource` 且没有共享语义注释；有身份的 TargetType 用了 `OwnerTokenResource` 且该 ControlTheme 前没有紧邻的 `<!-- owner: 原因 -->` 注释；任何 ControlTheme 中出现在加载时冻结应用级值的 `SharedTokenResourceValue`，或在 `*Transition` 元素的 `Duration`/`Delay` 上使用任何 TokenResource（过渡由样式全部目标共享且无资源宿主，均无豁免） | 有身份改用 `XxxTokenResource`，无身份改用 `OwnerTokenResource`；确属跨控件共享时在 Setter 上方加注释说明；有身份的主题被无身份部件复用（需跟随宿主）时在 ControlTheme 前加 `owner:` 注释；过渡时长改用 `atom:TokenTransitions` 与 `atom:TokenTransitions.Duration` | ThemeAssets |
| `ATOMUIGEN042` | Generator | Warning | Own Token 字段在所属包的主题 AXAML 与代码中无任何引用，且未标 `[ReservedToken]` | 接通消费，或加 `[ReservedToken("原因")]`，或删除字段 | DesignToken |
| `ATOMUIGEN043` | Generator | Warning | 控件代码经 `Application.Current.TryGetResource`、`TryFindResource` 或 `FindResource` 读 Token key，或在读取失败分支回落视觉字面量 | 改用 `ControlTokenAccessor`、`TokenResourceBinder` 或 AXAML TokenResource；删除回落值 | ThemeConsumption |
| `ATOMUIGEN044` | Generator | Warning | 控件代码以字面量构造视觉值（`Color.FromRgb`、`Color.Parse`、`Brushes.X`、`new Thickness(n)`、`FontSize = n` 等赋给视觉属性），`Colors.Transparent` 与 `0` 除外 | 改为 Own Token 或 Global Token；预设色从 `PresetPalettes` 读取 | ThemeConsumption |
| `ATOMUIGEN045` | Generator | Warning | 主题 AXAML 中出现颜色字面量，或数值视觉字面量（CornerRadius、BorderThickness、FontSize、StrokeThickness、Width/Height 等）未以 `<!-- layout -->` 注释标注 | 视觉值改读 Token（线宽用 `LineWidth`）；确属布局常量时加 `<!-- layout -->` | ThemeAssets |
| `ATOMUIGEN047` | Generator | Warning | 控件代码以 `SetValue(prop, value)` 或属性赋值把 LocalValue 写入视觉 StyledProperty，覆盖用户绑定与主题 Setter | 改用 `SetCurrentValue`，或带 `BindingPriority.Template` 的可撤销写入 | ThemeConsumption |
| `ATOMUIGEN049` | Generator | Error | `[ControlDesignToken]` 或 `[GlobalDesignToken]` 类型的 Token 属性（非 static、未标 `[NotTokenDefinition]`）不是 partial 属性，或所在类不是 partial 类；生成器不为它产出跳过冻结属性的实现 | 把类改为 `partial class`，把属性改为 `partial` 属性（如 `public partial Color X { get; set; }`），实现由 `TokenPropertyImplementationGenerator` 生成；初始化器可留在声明处 | DesignToken |
| `ATOMUIGEN050` | Generator | Error | `[ControlTokenRule]` 推导没有写其控件 Token 类在该控件包内声明的某个属性（`'…' never writes token '…' of '…'`，在推导类上）；基类在其他包里声明的属性由设计语言契约测试检查 | 在 `Apply` 里为该属性赋值；控件 Token 必须写全，包括行为开关与继承属性 | Derivation |
| `ATOMUIGEN051` | Generator | Error | 推导在第一次写入自己的某个控件 Token 之前读取了它（`'…' reads token '…' before writing it`，在读取表达式上）；推导里第一次带参数的方法调用之后的读取不检查 | 先写再读；显式值在推导之前冻结，写入后读取得到的就是有效值 | Derivation |
| `ATOMUIGEN052` | Generator | Error | 取值包在某种语言下为某个控件包的部分 Token 类写了推导，却漏掉该控件包的其他公开终端 Token 类（无位置） | 为诊断指出的 Token 类补上 `[ControlTokenRule]` 推导 | Derivation |
| `ATOMUIGEN053` | Generator | Error | 包依赖方向错误：控件包引用了语言包或取值包；语言包引用了控件包；自身不声明控件 Token 的取值包里有派生自 `Control` 的类型 | 去掉错误方向的引用；控件放回控件包，取值包只放推导与共享推导辅助方法 | Derivation |
| `ATOMUIGEN056` | Generator | Error | `[ControlBehaviorContribution]` 的语言类型、控件策略类、构造入口无效，或重复声明同一语言和控件 | 继承控件公开的策略类型，提供公开无参构造，并为每对语言与控件只声明一份 | Registration |
| `ATOMUIGEN057` | Generator | Error | `[ControlTokenSurface]` 的名称、成员或可写范围无效 | 为组指定唯一名称，依次指定不同的 Color 前景和底色，Global 输出只能使用可写的 Map/Alias | Token |
| `ATOMUIGEN101` | Generator | Warning | Gallery source code display generator 发现参与默认源码匹配的 `ShowCasePanel` 缺少 `Name` | 给 `ShowCasePanel` 设置稳定 `Name`，或使用显式源码 key 规则 | GallerySourceCodeDisplay |
| `ATOMUILOC001` | Localization | Error | AtomUI 固定语言数据记录的 schema、标识符、BCP 47 标签或元数据无效 | 按数据 schema 修正发生错误的具体记录 | LanguageTags |
| `ATOMUILOC002` | Localization | Error | AtomUI 固定语言数据包含重复的属性标识符或规范 BCP 47 标签 | 删除重复记录并为每个属性和标签保留唯一映射 | LanguageTags |
| `ATOMUILOC003` | Localization | Error | `[LanguageCatalog]` 声明不是可生成的稳定 enum 契约 | 使用 public 非泛型 enum、至少一个隐式顺序资源项且不使用 `[Flags]` | LocalizationGenerator |
| `ATOMUILOC004` | Localization | Error | Catalog 成员缺少显式正整数 ID，或 ID 重复、越界 | 为每个成员分配唯一且永久保留的显式正 `Int32` ID | LocalizationGenerator |
| `ATOMUILOC005` | Localization | Error | XLIFF 文档不符合 AtomUI 支持的 XLIFF 2.1 结构或语言元数据规则 | 修正 XML namespace、版本、语言标签、file/unit/segment 结构或翻译状态 | LocalizationGenerator |
| `ATOMUILOC006` | Localization | Error | XLIFF 的 Catalog identity、unit 或源契约与代码声明不匹配 | 使用目标 Catalog 导出的模板同步 file ID、unit Key、源文本、占位符和 fingerprint | LocalizationGenerator |
| `ATOMUILOC007` | Localization | Error | 翻译文本不可发布或 CompositeFormat 参数契约无效 | 提供 translated target，并保持源/目标占位符索引与格式语法一致 | LocalizationGenerator |
| `ATOMUILOC008` | Localization | Error | 应用类型无法实现生成式语言 bootstrap | 保留唯一的非抽象 partial Avalonia Application host，或移除应用级语言输入 | LocalizationGenerator |
| `ATOMUILOC009` | Localization | Error | 静态语言包包含运行时代码/二进制、非法路径、缺失必需 metadata、未满足 Verified 要求或混合目标语言 | 删除运行时资产，并使用模板生成的声明式 contentFiles/buildTransitive 包结构 | AtomUI.Build.Tasks |
| `ATOMUILOC010` | Localization | Warning | 静态语言包没有取得目标模块的权威 `en-US` 契约，打包只能执行延迟契约校验 | 添加作者期 `PrivateAssets=all` 组件 PackageReference；社区包也可保留 Deferred 并由消费应用完成完整校验 | AtomUI.Build.Tasks |

独立 ILLink 适配器使用公开 `CreateCustomErrorMessage` API，因此传输编号为 `IL6505`、`IL6506`、`IL6507`，
分别对应消息中的 `ATOMUIREG005`、`ATOMUIREG006`、`ATOMUIREG007`。REG 保持统一语义编号；不得通过私有 API 改写 ILLink 前缀。

`ATOMUIGEN041`–`ATOMUIGEN047`（`046` 已退役；`040`、`048` 随 Token 类里的计算方法一起退役，见下文）属于主题消费精确性
检查，保证"声称可定制的 Token 设置后一定有效果"。它们默认 Warning；仓库五个控件包与 GalleryBase 在项目 `WarningsAsErrors`
中将 041、042、043、044、045、047 统一提升为 Error。生成器在外部 AXAML/生成位置报告的诊断不受目录 `.editorconfig` 可靠控制，
因此包级编译器门禁与现有消费合同共同验证；已退役的 ID 不进入活跃严重级别清单。
`ATOMUIGEN050`–`ATOMUIGEN053` 是取值包的构建期检查（完整性、先读后写、覆盖、依赖方向），均为 Error。控件包生成
`[assembly: TokenSchemaDigest]`，取值包为它覆盖的每个控件包生成 `[assembly: CoversTokenSchema]`；两者在配置提交时比对，
不一致即启动失败——这是运行时校验，不是编译诊断。
`ATOMUIGEN049` 由 IDE 设计期可见的 `TokenPropertyImplementationGenerator` 报告，位置按文件路径与行列构造、不持有语法树，
所以源码中的 `#pragma warning disable` 与按文件生效的 `.editorconfig` 节对它不起作用，只能在项目级设置中调整；它是
Error，正常情况下应修正代码而不是抑制。`[DesignLanguage]`、`[LanguageDesignToken]` 与 `[ControlTokenRule]` 声明不合法（抽象、
泛型、缺少公开无参构造函数、`Id` 不是常量、没有恰好实现一次 `IControlTokenRule<,>`、同一对类型有两个推导）时生成器在该类型上
报 `ATOMUITOKEN002`；语言是否完整由设计语言契约测试确认，见
[编写设计语言](../../guides/theming/writing-design-languages.md#5-覆盖规则与启动校验)。
`042` 的引用分析只统计所属包内的主题 AXAML 与 C# 引用，不分析应用代码。`044`、`047` 只报告可静态证明的
写法：经变量间接传入的字面量、运行时才能确定的 Setter 目标不报告，由评审补充。
`043`、`044`、`047` 检查控件代码，只在控件包内运行：编译单元引用 `SharedTokenKind` 且不是其定义程序集，并且声明了
`[ControlDesignToken]` 类型，或项目设置了编译器可见属性 `AtomUIThemeConsumptionAnalysis=true`（仓库内五个第一方控件包已设置，
未设置视为关闭）；`[ControlDesignToken]` 类型内部不报告。背景与修复规则见
[Control Token 规范](control-token-guidelines.md)。

`ATOMUIGEN005` 和 `ATOMUIGEN006` 原本约束 `[ControlDesignToken]` 类型上的 `public const ID`，该手工 ID 契约已
删除，因此这两个诊断不在新主题架构中复用。无参数 `[ControlDesignToken]` 本身继续保留，只负责标记 Own Token
类型，不携带 Control 类型或 identity。Control identity 由可主题化 Control 和主题资产约定生成；相关歧义、Token
继承、Global/Own 重名、资产依赖和注册错误应使用新的独立诊断 ID。

## TypeMap 注册诊断

`REG` 是当前控件注册领域的诊断前缀。以下语义依次对应注册诊断编号（`ATOMUIREG009` 已退役），
精确编号见上表；Core 启动时才可判断的冲突使用运行时异常。旧 `LINK` ID 不复用。
类型与资源行为以 [控件注册契约](../../architecture/foundations/control-registration-contracts.md)为准，
发布 ABI 以 [TypeMap 契约](../../reference/aot/typemap-contract.md)为准。

| 错误语义 | 可静态证明的触发条件 | 处理 | 修复方向 | owner |
| --- | --- | --- | --- | --- |
| `AmbiguousThemeExport` | 主题导出、TargetType 或默认主题归属不唯一 | Error | 明确默认导出/自定义主题边界，不按目录或短类型名猜归属 | 普通控件注册 Generator |
| `InvalidTokenOwner` | identity 与实际 owner Type 冲突，或必要 Token owner 不符合契约 | Error；动态合并冲突由运行时校验 | 修正 owner/identity，并在身份去重前完成 canonicalization | 普通 Generator / Core 注册校验 |
| `InaccessibleRegistrationType` | 生成片段无法正常访问 owner、代理或 factory，或开放泛型没有明确主题 owner | Error | 提供可正常访问的非泛型契约，不以反射绕过 | 普通控件注册 Generator |
| `InvalidResourceDependency` | 包内 StaticResource 无法在声明作用域解析，include 非法或存在资源构造循环 | Error | 修正本地资源和显式 include；宿主开放 DynamicResource 不按内部依赖误报 | 主题资产 Generator |
| `RegistrationIdentityConflict` | Package、Group、key、FragmentId、AssetId 或导出定义出现不兼容冲突 | Error | 保持唯一且一致的身份；同 key 不用多个 trimTarget 表达 OR | 普通 Generator / 浏览器链接后端 |
| `UnsupportedRegistrationBackend` | 未验收工具链、错误后端 ABI、非预期链接阶段或程序集处理状态 | Error，阻止发布 | 使用已验收组合或完成后端适配，不能全包兜底 | 浏览器链接后端 / 构建集成 |
| `UnloweredTypeMapAccessor` | 应转换的可达自有 accessor 遗漏，或仍调用目标后端不可执行的 TypeMapping API | Error，阻止发布 | 修正自动接线、helpers 保留和转换完整性 | 浏览器链接后端 / 产物验证 |

同名的无关私有资源不能单独触发 `InvalidResourceDependency`；开放宿主 DynamicResource 与包内必需资源必须按普通
资源作用域区分。运行时才可确认的缺包、跨包 owner、资源和语义错误由启动校验报告，不伪装为应用 usage 编译诊断，
也不为复刻旧诊断重新引入消费 DLL 调用图分析。

## 已退役的 Generator 诊断

下列 ID 标记为 **retired / reserved**：不再有生产者，不分配给新语义，`.editorconfig` 与测试不再引用。`046` 在源码中保留
ID 常量并标 `[Obsolete]`；`024`、`048` 的常量与 descriptor 已随分析器删除；`040` 的分析器已删除，常量与 descriptor 暂留。

| ID | 原语义，仅用于识别旧日志 | 退役原因 |
| --- | --- | --- |
| `ATOMUIGEN024` | 后续层 `CalculateTokenValues` 没有把唯一的直接 base 调用放在 block body 第一条并原样转发参数 | 控件 Token 类不再有计算方法，取值移入设计语言取值包的控件取值规则 |
| `ATOMUIGEN040` | `CalculateTokenValues` / `CalculateAliasTokenValues` 以 `double.IsNaN` / `float.IsNaN` 判断 Token 是否被显式设置 | 显式值在推导之前冻结，推导不判断显式性；Token 类不再有计算方法 |
| `ATOMUIGEN048` | `CalculateTokenValues` / `CalculateAliasTokenValues` 内对基字段无条件赋值后又读取它派生其他字段，缺少 `IsExplicit` 守卫 | 冻结语义下推导对显式属性的写入被忽略、读取得到显式值，`IsExplicit` 守卫已删除 |
| `ATOMUIGEN046` | ControlTemplate 节点属性（字面量或 TokenResource）上的默认值遮蔽同节点同属性的状态 Setter | TokenResource 在模板内取 Template 优先级后，模板内字面量与 TokenResource 读取均为 Template 优先级，低于触发样式（`StyleTrigger`），遮蔽不再可能发生 |

## 历史 LINK 诊断保留表

下列 ID 全部标记为 **retired / reserved**，不分配给新语义。当前源码已移除其生产者；仅用于识别历史版本的日志。
遇到这些 ID 应检查构建工具版本并保留原始诊断证据，不能把增加旧 root、恢复
Sidecar 或全包 fallback 作为 TypeMap 的修复方案。

| ID | 历史语义，仅用于识别旧日志 | 历史 owner |
| --- | --- | --- |
| `ATOMUILINK001` | 应用静态计划 owner 不唯一 | LinkedPublishGenerator |
| `ATOMUILINK002` | 动态使用无法解析，旧管线扩大包保留范围 | LinkedPublishGenerator |
| `ATOMUILINK003` | 缺少兼容旧 manifest | LinkedPublishGenerator |
| `ATOMUILINK004` | 旧显式 root 无法解析 | LinkedPublishGenerator |
| `ATOMUILINK005` | 旧粒度、Unit、公共资源声明或输入来源冲突 | LinkedPublishGenerator / Build.Tasks |
| `ATOMUILINK006` | 旧 linked-registration manifest 不兼容或损坏 | Build.Tasks |
| `ATOMUILINK007` | 动态 AXAML/资源来源触发旧包级保留 | LinkedPublishGenerator |
| `ATOMUILINK008` | 旧使用分析判断包入口未调用 | LinkedPublishGenerator |
| `ATOMUILINK009` | 旧注册入口 Attribute 或方法签名无效 | OrdinaryGenerator |
| `ATOMUILINK010` | 动态使用未被旧静态计划覆盖 | LinkedPublishGenerator |
| `ATOMUILINK011` | 旧 Attribute 与项目 metadata 的 Unit 声明不一致 | LinkedPublishGenerator |
| `ATOMUILINK012` | 同一文件内旧 Unit 声明冲突 | LinkedPublishGenerator |

## Severity 规则

- 默认使用 `Warning`。
- 只有生成结果必然错误、编译产物不可用、或继续编译会掩盖严重错误时才使用 `Error`。
- 对迁移期可能大量触发的问题，先使用 `Warning`，再由具体项目通过 `.editorconfig` 升级为 `Error`。
- 不要用 analyzer warning 替代运行时 guard。编译期无法证明安全时，运行时仍要有明确异常或该领域允许的兼容边界；控件注册和 Browser 发布禁止自动全包 fallback。

## 代码组织

Roslyn 诊断定义集中放在：

```text
src/AtomUI.Generator/Diagnostics/
├── AtomUIDiagnosticIds.cs
├── AtomUIDiagnosticCategories.cs
└── AtomUIDiagnosticDescriptors.cs
```

规则：

- Roslyn diagnostic ID 必须来自 `AtomUIDiagnosticIds`。
- Roslyn category 必须来自 `AtomUIDiagnosticCategories`。
- `DiagnosticDescriptor` 优先定义在 `AtomUIDiagnosticDescriptors`。
- analyzer 可以放在对应领域目录，例如 `DataMemberAccessors/`、`DesignToken/`、`Language/`、`ThemeAssets/`；
  控件代码侧的主题消费 analyzer（`ATOMUIGEN043`、`044`、`047`）放在 `ThemeConsumption/`。
- analyzer 不要在业务文件中散落硬编码 ID、category 或重复 descriptor。

浏览器链接后端不能为了复用诊断定义而加载 Roslyn Generator。跨工具共享的 ID/消息契约应采用无 Roslyn/ILLink
运行时依赖的共同定义或生成输入，仍以本注册表为唯一分配来源；工具适配层分别形成 Roslyn diagnostic 或构建错误。

## Descriptor 编码规则

每个 `DiagnosticDescriptor` 必须满足：

- `Id` 使用 `AtomUIDiagnosticIds` 常量。
- `Category` 使用 `AtomUIDiagnosticCategories` 常量。
- `Title` 使用英文短句，不加句号。
- `MessageFormat` 使用英文，必须包含触发对象，并给出修复方向。
- `DefaultSeverity` 按本文档 severity 规则选择。
- `isEnabledByDefault` 默认 `true`。
- `Location` 指向最小可修复语法节点，例如 path、attribute、类型名，而不是整个文件或整个 class。
- 一个 diagnostic 只表达一个根因，不把多个修复方向混到一个 ID 中。

## Analyzer 编码规则

- 只报告可以静态证明的问题；无法证明时可以报告“不可验证”类诊断，但不能编造具体类型或 path。
- 避免对 generated code 报告诊断，除非诊断专门检查 generated code。
- 不要在 analyzer 中执行昂贵的全编译扫描；优先注册具体 syntax / symbol action。
- 不要依赖源码字符串匹配判断语义；使用 `SemanticModel`、`ISymbol`、`ITypeSymbol` 等 Roslyn API。
- 诊断位置要落在用户需要修改的表达式上。
- analyzer 自身不能引入运行时依赖，必须保持可作为 analyzer 包加载。
- 浏览器链接后端诊断由独立编译工具产生，不把 ILLink/Cecil 依赖装入普通 Roslyn Generator；错误 ID 仍由本注册表统一管理。

## 测试规则

每个新增 diagnostic 必须包含：

- 正例：应报告，并断言 ID、数量和关键 message。
- 反例：正确写法不报告。
- 边界：无法静态证明时不误报，或按设计报告“不可验证”类诊断。
- 如果诊断与 AOT 相关，至少覆盖 generated accessor、显式 descriptor 或等价修复路径中的一种。

测试应放在对应 generator 测试项目中：

```text
tests/AtomUI.Generator.Tests/
```

浏览器后端还必须覆盖实际转换阶段、工具链/ABI 不匹配、helpers 缺失和残留 accessor 的失败对照；不能只断言诊断文本而
跳过真实发布产物检查。

测试中如果故意验证该领域允许的 fallback 或错误路径，需要用局部 `#pragma warning disable <ID>` 标明意图，不要在项目级别全局 suppress。

## 文档要求

新增 diagnostic 时必须同步更新：

- 本文档的诊断注册表。
- 对应领域文档，例如 AOT 规则写到 [aot-programming-guidelines.md](aot-programming-guidelines.md)。
- 如果诊断需要用户迁移，补充修复示例。

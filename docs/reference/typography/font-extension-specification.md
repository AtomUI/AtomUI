# AtomUI 字体扩展规范

| 项 | 内容 |
|---|---|
| 规范版本 | 1.0.0 |
| 状态 | 待批准 |
| 适用范围 | `AtomUI.Fonts.<Family>` 字族包及 `AtomUI.Fonts.Shared` 共享功能包 |
| 参考实现仓库 | [`AtomUI.Fonts`](https://github.com/AtomUI/AtomUI.Fonts) |
| 对照基线 | Avalonia 12.2.0 |

## 导言

### 目的

字体扩展以独立 NuGet 包分发。应用通过 Avalonia 的 `AppBuilder` 注册，每个字族可以单独引用和发布。
`AtomUI.Fonts.Shared` 为字族包提供可复用的字体功能，首项为字体集合的幂等注册守卫。
本规范供字体包作者、应用作者和发布维护者使用，也适用于其他仓库维护的 `AtomUI.Fonts.*` 包。

本规范以 Avalonia 官方的字体包做法为基线，对照见附录 A。

### 规范性用语

| 用语 | 含义 |
|---|---|
| **必须** | 强制要求，违反即不符合本规范 |
| **不得** | 禁止，违反即不符合本规范 |
| **应当 / 不宜** | 除非有充分理由并记录偏离，否则遵守 |
| **可以** | 允许 |

标注“说明”的段落只陈述事实或背景，不构成要求。

### 条款编号与验证方式

条款编号形如 `FE-<章>-<序>`，全篇唯一。修订本规范时只新增编号，不复用已删除条款的编号。

每条“必须”和“不得”的末尾标注验证它的检查项，形如 `〔V1〕`。检查项 V1 至 V10 在
第 13.1 节列出各项的通过条件。参考实现的验收范围见[发行交接记录](font-package-transition.md#已有验收及缺口)。只能靠人工判断的条款标注 `〔评审〕`。
“应当”和“不宜”默认由评审检查。

### 与其它文档的关系

本规范拥有“字体扩展契约”这一事实：包标识、依赖、公开 API、注册语义、包布局、清单、版本与发布约束。其它文档
解释机制或给出操作步骤，只链接到本规范，不复述规则。任何文档与本规范不一致时，以本规范为准。

| 文档 | 职责 |
|---|---|
| [字体子系统架构](../../architecture/systems/typography/overview.md) | 解释字体资源注册与字体 Token 派生两条轴 |
| [字体族解析与回退](../../architecture/systems/typography/font-family-resolution.md) | 默认字体链、静默回退与三条覆盖路径 |
| [制作 AtomUI 字体包](../../guides/typography/creating-a-font-package.md) | 新建字体包的操作步骤 |

### 现状与过渡

`AtomUI.Fonts` 独立仓的 Alibaba Sans 和 Alibaba PuHuiTi 项目通过 `AtomUI.Fonts.Shared` 复用注册守卫。Fonts Gallery
作为应用引用字族包。候选包和迁移状态见[发行交接记录](font-package-transition.md#逐包状态)。

两个 Alibaba 字族的首个独立发行版为 6.3.2。主仓的 Gallery 宿主显式引用 NuGet 字族包。已有 6.3.1 应用的注册迁移
和这次发行的兼容性说明见[独立字体包的发行交接](font-package-transition.md)。

## 1. 范围与术语

### 1.1 范围

第 2 至 7 章规定包与消费者的契约，第 8 至 14 章规定版本、打包、许可和验收。主题字体 Token 派生与排版由
字体子系统文档维护。字体权利人决定授权范围，发布者依第 12 章记录来源和再分发审查结论。
第 4、11、12 章关于字体资产、清单和原始许可的要求适用于字族包。

### 1.2 术语

| 术语 | 含义 |
|---|---|
| 字体扩展 | 符合本规范的 NuGet 包：内嵌一个字族的原始字体文件，并把它们暴露为一个 Avalonia `EmbeddedFontCollection` |
| 字体包（字族包） | 承载一个字族的 NuGet 包，包 ID 为 `AtomUI.Fonts.<Family>` |
| 共享功能包 | `AtomUI.Fonts.Shared`，供字族包复用字体相关功能的 NuGet 包 |
| 字面（face） | 一个字重与一个字型的组合，对应一个字体文件 |
| 字族（family） | 字体内部元数据中字族名相同的全部字面 |
| 字体键 | `fonts:` 方案下的集合标识，例如 `fonts:AlibabaSans` |
| 字族 URI | Avalonia `FontFamily` 可解析的完整字符串，形如 `fonts:AlibabaSans#Alibaba Sans` |
| 注册 | 把一个字体集合加入 Avalonia `FontManager` 的过程 |
| 应用 | 引用字体包并负责注册的可执行程序，可以是 AtomUI 应用，也可以是不使用 AtomUI 的 Avalonia 应用 |
| 类库 | 被应用引用、自身不是程序入口的程序集 |
| 遵循仓库 | 产出并发布字族包或共享功能包的源码仓库 |

### 1.3 角色

字体包作者在遵循仓库中产出字体包。应用决定引用哪些字体包，并完成注册。类库只引用字族，不替应用注册。
共享功能包由 `AtomUI.Fonts` 仓库维护。AtomUI 框架提供默认字体链，与字族包和共享功能包独立。

### 1.4 条款

- **FE-1-1（必须）** 字体扩展必须是一个 NuGet 包，其中的原始字体文件通过
  `Avalonia.Media.Fonts.EmbeddedFontCollection` 的子类暴露。〔评审〕
- **FE-1-2（必须）** 一个字体包只承载一个字族，可以包含该字族的多个字面。〔V1〕〔V2〕
- **FE-1-3（不得）** 不得提供汇总包或元包，不得把多个字族打进同一个包。〔评审〕
- **FE-1-4（不得）** 共享功能包不得携带字体文件、提供具体字族或依赖任何字族包。〔V4〕〔V6〕

## 2. 包标识与命名

`<Family>` 是字族的 PascalCase 标识，例如 `AlibabaSans`、`AlibabaPuHuiTi`、`Inter`。本章 FE-2-1 至 FE-2-7 适用于字族包。

- **FE-2-1（必须）** 包 ID 形如 `AtomUI.Fonts.<Family>`。`<Family>` 匹配 `[A-Z][A-Za-z0-9]*`。〔V6〕
- **FE-2-2（必须）** 包 ID、程序集名与根命名空间三者完全相同。〔V5〕
- **FE-2-3（必须）** 公开类型名恰为 `<Family>FontCollection`、`<Family>FontConstants` 和 `AppBuilderExtension`，
  全部位于根命名空间下。〔V5〕
- **FE-2-4（必须）** 注册方法名统一为 `WithFont<Family>`，其中 `<Family>` 与包 ID 的字族标识一致。例如
  `AtomUI.Fonts.Inter` 提供 `WithFontInter()`，`AtomUI.Fonts.JetBrainsMono` 提供 `WithFontJetBrainsMono()`。〔V5〕
- **FE-2-5（必须）** 字体键形如 `fonts:<名>`，`<名>` 在全部 AtomUI 字体包中唯一。〔V1〕〔评审〕
- **FE-2-6（不得）** 字体键不得使用 Avalonia 保留的 `fonts:SystemFonts` 和 `fonts:Inter`，也不得复用其他已发布包 ID
  占用的键。同一包 ID 的后续版本沿用原键。〔评审〕
- **FE-2-7（不得）** 已发布的字体键、字族 URI、字族名和常量值不得更改。需要更改时必须使用新的包 ID。〔评审〕
- **FE-2-8（必须）** `AtomUI.Fonts.Shared` 是保留的共享功能包 ID，也是该包的程序集名与根命名空间。〔V5〕〔V6〕

## 3. 依赖

字族包直接依赖 `Avalonia`。复用共享功能时，依赖链还包括字族包 → `AtomUI.Fonts.Shared` → `Avalonia`。

- **FE-3-1（必须）** 字族包直接依赖 `Avalonia`。使用共享功能时，必须直接依赖 `AtomUI.Fonts.Shared`，由 NuGet 将
  该包传递给应用。直接运行时 NuGet 依赖仅限这两个包。〔V6〕
- **FE-3-2（不得）** 除字族包按 FE-3-1 引用 `AtomUI.Fonts.Shared` 外，两类包均不得依赖、引用或内联其他
  `AtomUI.*` 程序集、项目或包，包括 `AtomUI.Core` 和 `AtomUI.Generator`。共享程序集由其 NuGet 包分发，
  字族包不得内嵌该程序集。〔V4〕〔V6〕
- **FE-3-3（不得）** 包内不得包含 `build/`、`buildTransitive/`、`analyzers/`、`tools/`、`contentFiles/`、`ref/`
  或 `runtimes/` 目录。〔V6〕
- **FE-3-4（不得）** 字体包不得声明 `AtomUIRegistrationPackageId`，不得参与 AtomUI 的启动包注册管线、TypeMap
  或条件注册。〔V4〕〔评审〕
- **FE-3-5（必须）** 字族包必须能在不引用 AtomUI 框架的 Avalonia 应用中使用。应用显式引用所需字族包即可恢复其依赖。〔V9〕
- **FE-3-6（必须）** `AtomUI.Fonts.Shared` 唯一的直接运行时 NuGet 依赖是 `Avalonia`。FE-3-3 和 FE-3-4 同样适用于
  共享功能包。〔V4〕〔V6〕

## 4. 字体资产

- **FE-4-1（必须）** 字体文件放在项目的 `Assets/` 目录下，并通过 `AvaloniaResource` 嵌入程序集。〔V1〕〔V6〕
- **FE-4-2（不得）** 不得包含 TrueType Collection（`.ttc`）和可变字体。只允许静态的 TrueType（`.ttf`）与
  OpenType（`.otf`）字体。每个文件对应一个静态字面。〔V1〕
- **FE-4-3（不得）** 原始字体文件不得修改、子集化或重写元数据。录入或替换时与上游原件逐字节核对并记录来源和哈希。〔V1〕〔评审〕
- **FE-4-4（必须）** 清单中的字重和字型必须匹配实际文件。字重读取 `OS/2.usWeightClass`。字型读取
  `OS/2.fsSelection`。第 9 位（`OBLIQUE`）须为 0。第 0 位（`ITALIC`）为 0 时记为 `Normal`，为 1 时记为 `Italic`。〔V1〕
- **FE-4-5（必须）** 字族名以字体内部元数据为准：取 name 表 ID 16（Typographic Family Name），缺失时取
  ID 1（Family Name）。文件名不参与。〔V1〕
- **FE-4-6（应当）** 同一字族的全部字面放在同一个包内。
- **FE-4-7（必须）** 同一字重和字型的组合只能对应一个字面文件，清单中的文件路径互不相同。〔V1〕

## 5. 公开 API

以普惠体为例，包导出 `AlibabaPuHuiTiFontCollection`、`AlibabaPuHuiTiFontConstants` 和 `AppBuilderExtension`。
注册方法可调用 `AtomUI.Fonts.Shared` 的守卫。以下示例已导入该命名空间。

```csharp
public static AppBuilder WithFontAlibabaPuHuiTi(this AppBuilder appBuilder)
{
    ArgumentNullException.ThrowIfNull(appBuilder);
    return appBuilder.ConfigureFonts(manager => FontCollectionRegistration.EnsureRegistered(
        manager, FontKey, static () => new AlibabaPuHuiTiFontCollection()));
}
```

`FontKey` 是由 `AlibabaPuHuiTiFontConstants.CollectionUri` 构造的绝对 URI。包的项目结构与三个文件的职责见
[制作指南](../../guides/typography/creating-a-font-package.md)。

- **FE-5-1（必须）** 公开类型恰好是 `<Family>FontCollection`、`<Family>FontConstants` 和 `AppBuilderExtension`
  三个，没有第四个。〔V5〕
- **FE-5-2（必须）** `<Family>FontCollection` 必须是 `public sealed class`，继承
  `Avalonia.Media.Fonts.EmbeddedFontCollection`，提供 public 无参构造函数。构造时传入的键与来源固定为
  `fonts:<名>` 和 `avares://AtomUI.Fonts.<Family>/Assets`。〔V5〕
- **FE-5-3（必须）** `<Family>FontConstants` 必须是 `public static class`，恰好公开三个 `const string`：
  `CollectionUri`、`FamilyName`、`FontFamily`，并满足 `FontFamily == CollectionUri + "#" + FamilyName`。〔V1〕〔V5〕
- **FE-5-4（必须）** `AppBuilderExtension` 必须是 `public static class`，恰好公开一个扩展方法
  `WithFont<Family>(this AppBuilder appBuilder)`，返回传入的同一个 `AppBuilder` 实例。〔V5〕
- **FE-5-5（不得）** 除上述三个类型的上述成员外，不得公开其它类型或成员。〔V5〕
- **FE-5-6（不得）** 不得提供作用在 `IAtomUIBuilder` 或任何 AtomUI 类型上的扩展方法。〔V4〕〔V5〕
- **FE-5-7（必须）** 每个公开类型和公开成员必须有 XML 文档注释，并把 XML 文档文件随包输出。〔V6〕〔评审〕
- **FE-5-8（可以）** 可以保留 `[assembly: XmlnsDefinition("https://atomui.net", "<根命名空间>")]`。它是
  Avalonia 特性，不构成对 AtomUI 的依赖。
- **FE-5-9（必须）** 新增公开成员必须先由新版规范定义；实现该规范时，再按第 8 章决定包版本。〔评审〕
- **FE-5-10（必须）** 共享功能包的公开 API 面向字族包实现。共享功能包须提供字体集合幂等注册能力，并为公开 API 提供随包
  XML 文档。应用使用的 `AppBuilder` 注册入口及 FE-5-1 至 FE-5-5 的 API 形态由字族包提供。〔V5〕〔V6〕〔评审〕

## 6. 注册语义

- **FE-6-1（必须）** 唯一的注册入口是 `WithFont<Family>`。它必须通过 `AppBuilder.ConfigureFonts` 完成，
  不得在方法被调用时立即触碰 `FontManager`。〔V5〕〔评审〕
- **FE-6-2（必须）** 注册必须幂等：重复执行本包入口的回调时，同一 `FontManager` 和字体键沿用首次添加成功的集合。
  重复调用不得替换、释放或重复添加该集合。〔V3〕
- **FE-6-3（必须）** 登记状态必须按 `FontManager` 实例隔离。新的 manager 能独立注册；守卫不得阻止旧 manager 被回收，
  也不得让两个 manager 共享同一个集合实例。〔V3〕〔评审〕
- **FE-6-4（必须）** 守卫必须线程安全。对同一 manager 和键的并发登记只能添加一次；添加失败后允许重试。〔V3〕〔评审〕
- **FE-6-5（不得）** 注册不得修改默认字体族，不得写入任何主题 Token，不得与主题事务交互。〔评审〕
- **FE-6-6（必须）** 集合的生命周期随 `FontManager`。字体包不提供移除集合的 API。〔评审〕
- **FE-6-7（不得）** 字体包不得自动注册：不得在模块初始化器或静态构造函数中登记，也不得探测自己是否被引用。〔评审〕
- **FE-6-8（必须）** `appBuilder` 为 `null` 时抛出 `ArgumentNullException`。〔V5〕
- **FE-6-9（必须）** 共享守卫按 `FontManager` 实例和字体键区分登记状态，遵守 FE-6-2 至 FE-6-7。同一个 manager 上的
  不同字体键可分别注册。应用通过各字族包的 `WithFont<Family>` 注册，调用共享守卫由字族包负责。〔V3〕〔V5〕〔评审〕

说明：Avalonia 的 `FontManager.AddFontCollection` 对同一键的语义是替换并释放旧集合，而按键查询已登记集合的
`TryGetFontCollection` 是 internal 的。FE-6-2 的守卫因此只能由字体包自己维护，这也决定了 FE-7-7。

说明：Avalonia 12.2.0 在 `Application.Initialize()` 返回后执行 `AfterSetup` 回调，随后调用
`OnFrameworkInitializationCompleted()`。`ConfigureFonts` 使用该回调，布局与注册的先后取决于宿主何时创建视图。

## 7. 消费契约

### 7.1 应用

```csharp
using AtomUI;
using AtomUI.Fonts.AlibabaSans;

// 在现有 AppBuilder 链上添加字体；ConfigureAtomUI 保留宿主的控件和设计语言配置。
appBuilder.WithFontAlibabaSans().UseAtomUI(ConfigureAtomUI);
```

- **FE-7-1（必须）** 应用必须显式引用它使用的字体包，并自行完成注册。AtomUI 的产品包不依赖任何字体包，不会把
  字体包传递带入应用。〔评审〕
- **FE-7-2（必须）** 应用必须在 `AppBuilder` 链上调用 `WithFont<Family>()`，且该调用必须发生在 `Setup()` 之前。
  回调只在 `Setup()` 期间执行。〔评审〕
- **FE-7-3（应当）** 注册调用应当写在 `UseAtomUI` 之前。
- **FE-7-4（不得）** 类库不得替应用注册字体。需要特定字族的类库应当在文档中声明，由应用决定是否注册。〔评审〕
- **FE-7-5（必须）** 引用字族时使用完整的字族 URI，即 `fonts:<名>#<字族名>`，或 `<Family>FontConstants.FontFamily`。
  单独写字族名会交给系统字体解析，无法保证命中包内字体。〔评审〕
- **FE-7-6（可以）** 字族 URI 可以作为逗号分隔回退链中的一项，与系统字族及 `$Default` 组合。
- **FE-7-7（不宜）** 应用不宜绕过 `WithFont<Family>()`，直接用 `FontManager.AddFontCollection` 登记字体包的
  集合类，也不宜手动移除或替换该键。包内守卫只跟踪经自身入口成功完成的登记。

### 7.2 与 AtomUI 默认字体链的关系

说明：AtomUI 的 `FontFamily` Seed Token 默认值首项是 `fonts:AlibabaSans#Alibaba Sans`。这是字符串形式的
前向引用。应用没有注册对应字体包时，Avalonia 静默跳过它并回退到后续字族，不产生异常、诊断或日志。完整后果见
[字体族解析与回退](../../architecture/systems/typography/font-family-resolution.md)。

- **FE-7-8（必须）** AtomUI 默认字体链中的 `fonts:` 项必须视为可选项。框架不得假设它已经注册。〔评审〕
- **FE-7-9（不得）** AtomUI 框架不得依赖任何字族包或 `AtomUI.Fonts.Shared`。〔评审〕
- **FE-7-10（不得）** AtomUI 框架不得提供字体包的自动发现，也不得提供针对具体字体包或字体集合的注册入口。
  〔评审〕

### 7.3 启动时序

说明：注册在启动序列中的位置如下，依据是本仓库的
[`StartupRun.cs`](../../../src/AtomUI.Core/Startup/StartupRun.cs)、
[`SplashPresenter.cs`](../../../src/AtomUI.Controls/Splash/SplashPresenter.cs) 和 Avalonia 的 `AppBuilder`：

```text
Setup()
  ├ 平台服务就绪
  ├ Application.RegisterServices()  → 符合条件时，AtomUI 在内核提交前显示 Splash 并限时等待首帧
  ├ Application.Initialize()
  ├ AfterSetup 回调                → WithFont<Family>() 配置的回调在此执行并登记字体
  ├ OnFrameworkInitializationCompleted()
  └ 进入应用生命周期的后续阶段
```

AtomUI 的启动 Splash 可能已经先行排版。在 `OnFrameworkInitializationCompleted()` 中创建的窗口可以使用已登记
的字族。其他 `AfterSetup` 回调若依赖字体，应排在字体注册回调之后。

- **FE-7-11（不得）** 应用不得依赖“Splash 使用字体包字体”这一行为。在 `Application.Initialize()` 中排版文字的
  代码同样处在登记之前。〔评审〕

## 8. 版本

本章通用的版本与兼容性条款同时适用于共享功能包。`AtomUI.Fonts.Shared` 有自己的包版本，可以独立于各字族包演进。

- **FE-8-1（必须）** 字体包的版本遵循语义化版本 2.0.0，并且独立于 AtomUI 版本和 Avalonia 版本。〔V7〕〔评审〕
- **FE-8-2（必须）** 正式发布的版本必须是稳定的三段式版本，不得带预发布后缀。〔V7〕
- **FE-8-3（必须）** 沿用已发布包 ID 时，新版必须高于公共源该 ID 的最高版本，并满足 FE-8-4 的兼容性要求。首次使用
  新包 ID 时没有历史版本可比较。〔V7〕
- **FE-8-4（必须）** 版本按 8.1 节的规则递增。〔评审〕
- **FE-8-5（不得）** 已发布的版本不得重发、覆盖或撤回。〔V7〕〔评审〕
- **FE-8-6（必须）** 字体的原始版本（清单的 `sourceVersion`）与包版本分别记录。包版本不反映字体的原始版本号。
  〔V1〕
- **FE-8-7（可以）** 同一遵循仓库内的多个字体包可以共用一个版本号，也可以各自演进。

### 8.1 递增规则

| 级别 | 触发条件 | 例子 |
|---|---|---|
| PATCH | 兼容的实现修正、打包修正或文档更新；既有字面、公开 API 和支持范围保持兼容 | 修正守卫对重复调用的处理 |
| MINOR | 同一字族增加字面；提高同一 Avalonia 大版本内的依赖下界；新版规范允许的兼容 API 新增 | 从仅含 400 增加到含 400、700 |
| MAJOR | 替换或移除已发布字面、破坏既有公共 API、移除支持的目标框架或跨 Avalonia 大版本 | 移除旧包的 `IAtomUIBuilder` 入口；将可继承的集合类改为 `sealed` |

先核对 FE-2-7。更换已发布的键、字族名、字族 URI 或字体常量值时使用新包 ID。同一 ID 下，符合目标规范的
变更取命中的最高级别。替换原始字体即使保留了字族名，也可能改变字形度量和应用布局。

## 9. 目标框架与 NuGet 依赖

- **FE-9-1（必须）** Release 包的目标框架集合为 `net8.0`、`net10.0` 和 `net11.0`，即 AtomUI 支持的运行时。〔V6〕
- **FE-9-2（必须）** 两类包的 nuspec 中每个目标框架各有一个依赖组。共享功能包的组仅含 `Avalonia`，字族包的组按 FE-3-1
  声明依赖。版本使用下界形式 `X.Y.Z`。`AtomUI.Fonts.Shared` 的下界取字族包实际编译并验证的版本，字族包声明的
  Avalonia 下界须满足该共享版本的依赖要求。〔V6〕〔评审〕
- **FE-9-3（必须）** 下界取编译和验证实际使用的 Avalonia 版本。下调下界之前，必须在目标下界版本上通过第 13 章适用的检查。〔评审〕
- **FE-9-4（不得）** 不得依赖 `Avalonia.Fonts.*` 或任何其它字体包。〔V6〕
- **FE-9-5（可以）** 非 Release 构建可以只构建其中一个框架，以便日常开发。
- **FE-9-6（必须）** 字族包每个目标框架的程序集都必须内嵌完整的字体文件字节。〔V6〕

## 10. 包布局与 NuGet 元数据

### 10.1 包内条目

字族包的条目见下表。共享功能包的差异见 FE-10-7。

| 条目 | 要求 |
|---|---|
| `<PackageId>.nuspec` | 必须 |
| `[Content_Types].xml`、`_rels/.rels` | 必须 |
| `lib/<tfm>/<PackageId>.dll` | 必须，每个目标框架一份 |
| `lib/<tfm>/<PackageId>.xml` | 必须，XML 文档 |
| `LICENSE` | 必须，包装代码的许可 |
| `PACKAGE-LICENSE.txt` | 必须，包装代码许可与字体条款的合并文本，供 NuGet 展示 |
| 原始许可或来源声明 | 必须，文件名由清单的 `license` 字段指定 |
| `README.nuget.md` | 必须 |
| `font-manifest.json` | 必须，与源码逐字节一致 |
| `logo.png` | 必须，包图标 |
| `package/services/metadata/core-properties/*.psmdcp` | 可有 |
| `.signature.p7s` | 可有，签名后出现 |

### 10.2 条款

- **FE-10-1（必须）** 包内必须包含 10.1 节的每个必需条目，附加条目仅限该表标为可有的项。〔V6〕
- **FE-10-2（必须）** nuspec 必须包含 `id`、`version`、`authors`、`description`、`license`、`readme`、`icon`、
  `tags` 和 `repository`。其中 `license` 的 `type` 为 `file`，值为 `PACKAGE-LICENSE.txt`；`readme` 为
  `README.nuget.md`；`icon` 为 `logo.png`；`repository` 的 `type` 为 `git`，`url` 为遵循仓库地址。〔V6〕
- **FE-10-3（不得）** 不得用 `licenseUrl` 或许可表达式代替许可文件。包装代码的许可与字体的原始条款不同，两者
  必须以文件形式随包提供。〔V6〕
- **FE-10-4（必须）** 包内的 `font-manifest.json`、原始许可或来源声明、`PACKAGE-LICENSE.txt`、`README.nuget.md`、
  `LICENSE` 和 `logo.png` 必须与源码逐字节一致。〔V6〕
- **FE-10-5（必须）** 构建必须是确定性的。正式候选 nuspec 的 `repository@commit` 必须等于发布所用的完整提交 SHA。
  未提交工作区的包只能用于开发验证。〔V6〕〔评审〕
- **FE-10-6（不得）** 包内不得出现重复条目或损坏的条目。〔V6〕
- **FE-10-7（必须）** 共享功能包沿用 FE-10-1 至 FE-10-6 的通用要求。包内条目从 10.1 节排除 `font-manifest.json`、字体
  原始许可或来源声明及 `PACKAGE-LICENSE.txt`，nuspec 的 `license` 文件指向 `LICENSE`。〔V6〕

## 11. font-manifest.json

每个字体包的项目目录下必须有 `font-manifest.json`，记录字体的来源、字面和许可状态。

| 字段 | 类型 | 要求 | 含义 |
|---|---|---|---|
| `packageId` | string | 必须 | 等于包 ID |
| `familyName` | string | 必须 | 字体内部字族名 |
| `familyUri` | string | 必须 | 字族 URI |
| `source` | string | 必须 | 字体的官方来源页面 |
| `sourceVersion` | string | 必须 | 字体内部版本字符串，取自 name 表 ID 5 |
| `license` | string | 必须 | 项目与包根目录下的单个文件名，与打包配置一致 |
| `faces` | array | 必须，至少一项 | 字面清单，见下表 |
| `licenseStatus` | string | 必须 | `source-recorded` 或 `unverified`，语义见第 12 章 |
| `licenseSource` | string | `source-recorded` 时必填 | 原始许可的来源地址 |
| `sourceArchive` | string | 可选 | 原始压缩包的下载地址 |
| `sourceArchiveSha256` | string | 可选 | 所记录压缩包原始字节的 SHA-256，小写十六进制，共 64 位 |

`faces` 的每一项：

| 字段 | 类型 | 要求 | 含义 |
|---|---|---|---|
| `file` | string | 必须 | 相对项目目录、以 `Assets/` 开头的文件路径，实际文件位于该目录内 |
| `name` | string | 必须 | 字面的展示名 |
| `weight` | integer | 必须 | 字重，等于 `OS/2` 表的 `usWeightClass` |
| `style` | string | 必须 | `Normal` 或 `Italic`，按 FE-4-4 核对 |
| `sha256` | string | 必须 | 文件原始字节的 SHA-256，小写十六进制，共 64 位 |

- **FE-11-1（必须）** 清单及每个字面必须满足上表的字段类型、必填条件与取值范围；必填字符串必须非空。〔V1〕
- **FE-11-2（必须）** `faces[].sha256` 必须等于对应文件的 SHA-256。〔V1〕
- **FE-11-3（必须）** 按 FE-4-4 校验 `faces[].weight` 和 `faces[].style`。〔V1〕
- **FE-11-4（必须）** 每个文件按 FE-4-5 优先取 name ID 16，只有缺失时才取 ID 1。`familyName` 必须匹配所取
  ID 的一个名称，并能由 V2 解析；`sourceVersion` 必须匹配每个文件的 ID 5。〔V1〕
- **FE-11-5（必须）** `Assets/` 下的字体文件集合必须与 `faces` 一一对应。〔V1〕
- **FE-11-6（必须）** `packageId` 必须等于实际包 ID。`familyUri` 必须与公开的 `FontFamily` 常量逐字符相等，键和
  字族名分别对应 `CollectionUri` 和 `FamilyName`。通过公开入口注册后，用清单 URI 解析必须命中声明的字族。〔V1〕〔V2〕〔V5〕
- **FE-11-7（必须）** 包内的 `font-manifest.json` 必须与源码文件逐字节一致，包括编码、换行与空白，按 FE-10-4 比较。〔V6〕
- **FE-11-8（应当）** 新增字段应当先在本规范登记。

## 12. 许可与溯源

- **FE-12-1（必须）** 字体的权利归字体权利人所有。发布包必须随包提供字体的原始许可或法律声明；开发候选缺少原始文本时按 FE-12-2 处理。〔V1〕〔评审〕
- **FE-12-2（必须）** 取不到原始许可文本时，必须提供来源声明，如实记录官方来源地址、原始压缩包地址与其
  SHA-256（如有）、获取日期，以及与官方来源逐字节核对的事实。来源声明只记录来源，不授予任何权利。此时
  `licenseStatus` 必须为 `unverified`。〔评审〕
- **FE-12-3（必须）** 包装代码的许可沿用遵循仓库的 `LICENSE`。`PACKAGE-LICENSE.txt` 必须同时包含包装代码许可
  与字体原始条款或来源声明。〔V6〕〔评审〕
- **FE-12-4（不得）** 包装代码的许可不得被表述为替代、覆盖或放宽字体的原始条款。〔评审〕
- **FE-12-5（必须）** `licenseStatus` 为 `source-recorded`，当且仅当已经收录字体的原始许可或法律声明，并且
  `licenseSource` 给出了可追溯的来源。〔V7〕〔评审〕
- **FE-12-6（不得）** `licenseStatus` 不是 `source-recorded` 的包不得发布新版本。已发布的版本不受影响，也不得
  重传。〔V7〕
- **FE-12-7（必须）** 替换或新增字体文件时，必须重新核对来源与许可，并更新清单。〔评审〕
- **FE-12-8（必须）** 发布前必须按字族和字体版本记录再分发审查结论，注明哪项原始条款或授权材料涵盖
  “将原始字体嵌入程序集并通过公共 NuGet 包分发”及需要履行的条件。依据不足时保留本地候选。
  `source-recorded` 只记录原文已收录。〔评审〕

## 13. 一致性验证与发布

### 13.1 检查项

下表定义通过条件。遵循仓库可以选用自己的脚本、测试框架和 Gallery。逐包的执行记录保存在发布该包的仓库中。

| 编号 | 检查对象 | 通过条件 |
|---|---|---|
| V1 | 源文件与清单 | 按第 4、11 章校验必填字段、类型、字体格式、内部字族名和版本、实际字重与字型、哈希、来源文档。核对路径和字重与字型组合的唯一性，逐一核对 `Assets/` 与 `faces`。 |
| V2 | 真实字体解析 | 调用包公开入口后，使用清单中的完整 URI 解析。实际字族与清单相同，集合的真实字面与清单逐项对应，至少一个该字族覆盖的代表字符返回非零字形。 |
| V3 | 注册与生命周期 | 在同一 manager 连续两次注册，第二次保留首次解析的字面实例；在第二个独立 manager 中仍能注册、解析，两个 manager 各自持有集合。同键并发只添加一次，添加失败后可重试。共享守卫另验证不同字体键可在同一 manager 上分别登记。 |
| V4 | 依赖边界 | 核对程序集引用、项目输入及包依赖，满足第 3 章；Gallery 和测试项目单独核算。 |
| V5 | 公开 API | 逐包核对第 2、5、6 章适用的公开 API。字族包还要比较清单和常量，验证扩展返回原 builder、拒绝空参数并延后登记。同时引用 AtomUI 和 Avalonia 的 Inter 包时，验证 `WithFontInter()` 和 `WithInterFont()` 可在同一作用域调用。共享功能包核对 FE-2-8、FE-5-10 和 FE-6-9。 |
| V6 | 实际 nupkg | 核对两类包各自的必备条目、白名单、全部 TFM 的依赖组、XML 文档及 nuspec 元数据。检查字族包的内嵌字体字节，并确认共享功能包不含字体资产。将指定文件与源码逐字节比较；正式候选另核对来源仓库和提交。 |
| V7 | 发布版本与许可状态 | 对选中包 ID 查询公共源，验证独立版本、版本顺序和目标版本尚未发布。字族包另核对 FE-12-5、FE-12-6。兼容级别和适用的再分发依据另经评审。 |
| V8 | 验证工具自测 | 违规输入能使对应检查失败。至少覆盖缺少必填字段、错误的注册键、重复的字重与字型组合、字型声明与原文件不符、清单仅改变换行、许可未核实、目标版本已发布、两类包的非法依赖，以及发布清单有包却没有适用的契约测试结果。 |
| V9 | 候选包消费 | 使用隔离的包缓存，从本地候选源恢复实际 nupkg。Avalonia 消费者显式引用所需字族包并通过其公开入口验证注册与代表字形。使用共享功能的字族包须验证传递恢复 `AtomUI.Fonts.Shared`；验证共享候选时，用调用该候选的字族包执行探针。三个 TFM 各自运行字族探针；普通发布和 NativeAOT 均运行产物，并按实际覆盖的 TFM 和 RID 记录结果。 |
| V10 | Gallery 视觉 | 涉及界面改动时按书面步骤验证代表字形、实际字重与字型及回退表现，记录截图对应的环境与结果。 |

### 13.2 条款

- **FE-13-1（必须）** 字族包发布前必须通过 V1 至 V9。共享功能包发布前必须通过 V3 至 V9。〔评审〕
- **FE-13-2（必须）** V2 至 V5 必须在真实 Skia 字体后端上运行，不得只验证资源存在。〔评审〕
- **FE-13-3（必须）** CI 必须在 Windows、Linux、macOS 三个平台上执行 V1、V8 以及构建和测试。〔评审〕
- **FE-13-4（必须）** 发布必须由人工显式触发，并以经过评审的完整提交 SHA 为源。〔评审〕
- **FE-13-5（必须）** 发布只打包一次。构建阶段产出候选包、校验并生成 `SHA256SUMS`；发布阶段只消费同一份产物，
  上传前重新校验版本与校验和，不重新构建。〔评审〕
- **FE-13-6（不得）** 上传失败或结果不明时不得自动重试，不得用 skip-duplicate 掩盖状态。每个包的上传结果必须
  单独记录。〔评审〕
- **FE-13-7（不得）** 本地构建的候选包不得被当作已发布证据。公共源上不存在该版本之前，不得声称已发布。〔评审〕
- **FE-13-8（必须）** 涉及界面改动时执行 V10，先有书面步骤，再有回传的截图。没有回传证据时标注“待视觉验收”。〔V10〕〔评审〕
- **FE-13-9（不得）** 视觉验收的截图、录屏不得进入遵循仓库。〔评审〕
- **FE-13-10（必须）** 必须逐包核对发布清单和实际执行 V2 至 V5 的包 ID。每个选中包都要有依 FE-13-1 适用的结果；
  缺少结果时必须报告对应包 ID 并阻止该包发布。〔V2〕〔V3〕〔V4〕〔V5〕〔V8〕〔评审〕
- **FE-13-11（必须）** V9 记录必须列出包 ID、版本及本次恢复的 nupkg 的 SHA-256。上传前与 FE-13-5 中同一候选
  的校验和逐项比对。已有记录与本次候选一致时可复用；缺少记录或哈希不同时，先对本次候选完成消费验证。〔V9〕〔评审〕
- **FE-13-12（必须）** 发布依赖 `AtomUI.Fonts.Shared` 的字族包前，须在目标公共源确认其声明的共享依赖下界版本可恢复。
  同一批次涉及新版本时，先用两类候选包做组合消费验证，再发布并确认共享包，最后发布字族包。〔V7〕〔V9〕〔评审〕

## 14. 新增字体包流程

1. 取得上游原件，核对字族、字面、版本与许可。把来源及与公开分发相关的许可条款记在该包的记录中。
2. 选定包 ID、字体键和唯一注册方法名，核对已发布的键与官方方法名。已有包还需核对第 8 章的兼容规则。
3. 建立项目，放入原始字体、三个公开类型、清单及随包文件。使用 `AtomUI.Fonts.Shared` 时，按第 3、9 章声明依赖。
4. 同时登记发布清单、契约测试和 Gallery 预览，为新包选一个实际覆盖的代表字符。从报告中核对本包已执行 V2 至 V5。
5. 完成源码检查与评审。正式候选由已评审的提交生成，依据第 13 章对同一候选完成验证、上传和公共源确认。

具体项目结构、命令及消费端探针见[制作 AtomUI 字体包](../../guides/typography/creating-a-font-package.md)。

## 15. 附录

### 附录 A：与 Avalonia 官方做法的对照

Avalonia 支持在样式中直接引用字体资源，也支持将 `EmbeddedFontCollection` 封装成共享 NuGet 包。
官方 `Avalonia.Fonts.Inter` 通过 `AppBuilder.ConfigureFonts` 注册；AtomUI 沿用这一入口，并在调用
`AddFontCollection` 前按 manager 去重，避免替换和释放已有集合。[Avalonia 字体文档](https://docs.avaloniaui.net/docs/styling/custom-fonts) · [Inter 注册实现](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/src/Avalonia.Fonts.Inter/AppBuilderExtension.cs)

### 附录 B：已知限制

- `FontManager` 没有公开的按键查询 API。字体包的守卫与应用直接调用 `AddFontCollection` 的登记无法互相去重，
  这是 FE-7-7 的原因。
- v1 描述静态直立和斜体字面。扩展到可变字体时需要定义清单如何描述轴与实例。
- 字体注册的启动边界见第 7.3 节。`Setup()` 已结束后追加的 `ConfigureFonts` 回调不会补执行。

### 附录 C：现有包的一致性状态

逐包状态与已知验证缺口见[独立字体包的发行交接](font-package-transition.md#逐包状态)。

### 附录 D：兼容性与迁移

沿用 6.x 包 ID 时的应用改造和发行顺序见[应用迁移与发布交接](font-package-transition.md#应用迁移与发布交接)。

### 附录 E：参考资料

- [语义化版本 2.0.0](https://semver.org/lang/zh-CN/)，包版本兼容性
- [OpenType OS/2 字体度量表](https://learn.microsoft.com/en-us/typography/opentype/spec/os2#fsselection)，字重与字型元数据
- [Avalonia 12.2.0 字体变化轴解析测试](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/tests/Avalonia.Base.UnitTests/Media/FontManagerVariationTests.cs)
- [How to add a custom font](https://docs.avaloniaui.net/docs/how-to/custom-font-how-to)，Avalonia 官方文档
- [`FontManager.cs`](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/src/Avalonia.Base/Media/FontManager.cs)，
  Avalonia 12.2.0
- [`AppBuilder.cs`](https://github.com/AvaloniaUI/Avalonia/blob/5d9e6d1b0e87337f74f233bead580db186412357/src/Avalonia.Controls/AppBuilder.cs)，
  Avalonia 12.2.0

## 变更记录

| 规范版本 | 日期 | 说明 |
|---|---|---|
| 1.0.0 | 2026-12-03 | 待批准草案，定义 `AtomUI.Fonts.Shared` 的契约和逐包发行验收，支持静态直立和斜体字面，统一 `WithFont<Family>` 入口 |

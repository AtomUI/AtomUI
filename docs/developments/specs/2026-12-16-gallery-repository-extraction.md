# AtomUI.GalleryKit 基础库独立方案

2026-12-16 · 设计稿，待评审。目标仓库已克隆，尚未初始化工程或复制源码。

## 1. 仓库边界

**AtomUI.GalleryKit 只维护供各产品开发 Gallery 使用的基础库和配套编译工具。各产品的 Gallery 应用继续留在各自仓库。**

判断一个项目是否应当进入 GalleryKit，先看它能否供另一个产品直接使用。工具包可以提供外壳、导航、路由、示例卡片、放大、源码展示、主题和本地化机制。产品名称、路由表、具体示例、业务数据、品牌资源、应用入口与平台分发由各产品维护。

| 仓库 | 长期职责 |
| --- | --- |
| `AtomUI.GalleryKit` | 可复用的 Gallery 基础库、专用源码生成器、库级验证、开发者文档与 NuGet 打包 |
| `AtomUI` | 控件、主题、通用生成器与 Toolchain，以及完整的 `controlgallery/`、Desktop 和 Browser 宿主、应用测试与发布 |
| `AtomUI.Mobile` | 移动产品包以及完整的 `gallery/`，包括 Showcase、桌面工作台、模拟器、iOS 和 Android 宿主、应用测试与发布 |
| 其他生态产品 | 自己的 Gallery、示例内容、平台入口与应用交付。按需消费匹配版本的基础库 |

首轮采用复制方式。保留原仓源码、现有引用、解决方案和发布入口。切换消费、交接发包权和清理旧工程另行评审，避免同时出现两个正式发布者。

## 2. 工程与命名空间

建议统一使用 `AtomUI.GalleryKit.<平台>[.Generator]`。仓库名和解决方案名为 `AtomUI.GalleryKit`。平台名描述所依赖的控件体系，Desktop 同时供桌面和 Browser 使用。当前没有需要单独交付的公共运行库，暂不创建 `AtomUI.GalleryKit` 或 `AtomUI.GalleryKit.Core` 包。

| 当前名称或原规划名称 | 新项目名与 C# 根命名空间 | 状态 |
| --- | --- | --- |
| `AtomUI.Toolkits.GalleryBase` | `AtomUI.GalleryKit.Desktop` | 首批复制 |
| `AtomUI.Toolkits.GalleryBase.Generator` | `AtomUI.GalleryKit.Desktop.Generator` | 首批复制 |
| `AtomUI.Mobile.Toolkits.GalleryBase` | `AtomUI.GalleryKit.Mobile` | 规划，尚无独立实现 |
| `AtomUI.Mobile.Toolkits.GalleryBase.Generator` | `AtomUI.GalleryKit.Mobile.Generator` | 规划，尚无独立实现 |

目录、`.csproj` 文件名与 `RootNamespace` 对齐。测试在对应项目名后追加 `.Tests`。保留有明确职责的子命名空间，如 `AtomUI.GalleryKit.Desktop.Controls`、`AtomUI.GalleryKit.Desktop.Shell`、`AtomUI.GalleryKit.Desktop.SourceCode` 和 `AtomUI.GalleryKit.Desktop.Generator.ShowCaseSource`。首轮不额外改动 `ShowCasePanel`、`ShowCaseItem`、`UseGalleryBase()` 等公开符号。

### 命名迁移与兼容性

1. **C# 与生成器。** 更新命名空间、using、类型全名和测试桩。[源码片段生成器](../../../src/AtomUI.Toolkits.GalleryBase.Generator/ShowCaseSource/ShowCaseCodeSnippetCatalogGenerator.cs) 输出中直接引用旧的 `SourceCode` 类型，需改为新类型。消费项目的片段目录仍生成在 `{RootNamespace}.Generated` 下。用实际编译验证生成代码能解析新运行库。
2. **AXAML。** 建议使用 `https://atomui.net/gallery-kit/desktop`（`gallery`）与 `https://atomui.net/gallery-kit/mobile`（`mgallery`）。同步调整 `XmlnsDefinition`、`x:Class` 和 `using:`。Desktop 将[原有两个 URI](../../../src/AtomUI.Toolkits.GalleryBase/Properties/AssemblyInfo.cs)作为兼容别名验证。别名仅覆盖 XML 命名空间，使用旧 CLR 名称的 C# 和 AXAML 仍需迁移。
3. **程序集与包。** 建议最终让 `AssemblyName`、NuGet `PackageId` 与新项目名一致。该项涉及二进制兼容和发包，独立于命名空间调整评审。原包、既有版本和消费仓引用保持原状。新旧运行库避免在同一应用中重复加载。
4. **友元与注册。** [Core](../../../src/AtomUI.Core/AtomUI.Core.csproj) 和 [Controls.Shared](../../../src/AtomUI.Controls.Shared/AtomUI.Controls.Shared.csproj) 通过 `InternalsVisibleTo` 指定旧程序集。先核查实际 internal 调用。切换程序集名前，能使用公开契约的先替换，其余需要上游提供包含新友元名的匹配包，并保留旧消费方所需的授权。名称迁移不自动授权修改上游。
5. **资源。** 按实际程序集名核对 `avares://`、[Builder 注册 ID](../../../src/AtomUI.Toolkits.GalleryBase/ThemeManagerBuilderExtensions.cs)、生成的注册命名空间、XLIFF 文件 ID 与覆盖资源、Token 和主题键。变更生成输入后重新生成，禁止手改生成文件。保留 `AtomUIThemeControlCatalog=AtomUI` 并核验主题加载。

### 首批复制清单

仅按下表选取源工程。禁止按目录名含 `Gallery` 或项目输出类型为 Library 批量导入。

| 来源 | 目标 | 范围 |
| --- | --- | --- |
| [GalleryBase](../../../src/AtomUI.Toolkits.GalleryBase/AtomUI.Toolkits.GalleryBase.csproj) | `src/AtomUI.GalleryKit.Desktop/` | 通用 Shell、配置、导航、路由、展示控件、源码查看、Token、主题和语言资源 |
| [GalleryBase.Generator](../../../src/AtomUI.Toolkits.GalleryBase.Generator/AtomUI.Toolkits.GalleryBase.Generator.csproj) | `src/AtomUI.GalleryKit.Desktop.Generator/` | Roslyn 编译期源码片段生成器 |

只取人工维护的源文件和必要资源。排除构建缓存、个人配置、生成输出和临时验证文件。原仓跟踪了 `GeneratedFiles` 下的 Token 常量快照，先确认生成器能独立重建并核对结果，不把旧生成物当作源码编译。保留来源、许可证、署名和必要的第三方声明。

**基础库测试**可复用 [GalleryBase.Tests](../../../tests/AtomUI.Toolkits.GalleryBase.Tests/AtomUI.Toolkits.GalleryBase.Tests.csproj) 和 [Generator.Tests](../../../tests/AtomUI.Toolkits.GalleryBase.Generator.Tests/AtomUI.Toolkits.GalleryBase.Generator.Tests.csproj) 的独立契约用例。只保留不读取产品仓的测试输入。生成器测试中的虚拟路径和内存源码属于测试数据，不能为满足路径而复制真实 Gallery。产品应用的测试工程整体留在原仓。

### 其他产品的归属

- **Mobile** 的 `docs/modules/mobile-gallery-base/overview.md` 标注为预实现架构。当前未找到可复制的独立移动基础库。`MobileGallery.Showcase` 包含真实示例、页面和产品逻辑，即使编译为类库也留在 Mobile。待实施时采用 `AtomUI.GalleryKit.Mobile` 和 `AtomUI.GalleryKit.Mobile.Generator`，再按同一标准纳入 `src/`。
- **Terminal** 的 `AtomUI.Terminal.Gallery.Shared` 包含 Terminal 示例目录、数据和工作负载，供本产品的多个宿主共享。首轮不复制。
- **Fonts、AI.Controls、MachGrid、设计语言等产品** 已经可以消费 PC GalleryBase。只维护一份共用基础库，产品无需搬迁，也不按产品复制多份相同代码。

### 明确排除

`controlgallery/`、`gallery/`、`MobileGallery.Showcase`、`AtomUIGallery.Tests`、`MobileGallery.Tests`、应用性能工具、依赖真实应用的主题验证工具、平台 SDK 配置、安装器、签名配置和 `release-gallery.yml` 均留在所属仓库。GalleryKit 不创建演示应用或常驻样例宿主。

## 3. 工程结构

采用 AtomUI 的根目录构建入口和职责分层。一个解决方案管理全部基础库，首批只有两个生产工程。下图是目标布局，按实际交付创建目录。

```text
AtomUI.GalleryKit/
├── AtomUI.GalleryKit.slnx
├── global.json
├── Directory.Build.props
├── Directory.Build.targets
├── Directory.Packages.props
├── build/
│   ├── GalleryKit.Repository.props
│   ├── GalleryKit.Repository.targets
│   ├── Versions.props
│   ├── ProjectDefaults.props
│   ├── OutputPaths.props
│   ├── PackageMetadata.props
│   └── PackageValidation.props
├── src/
│   ├── AtomUI.GalleryKit.Desktop/
│   └── AtomUI.GalleryKit.Desktop.Generator/
├── tests/
│   ├── AtomUI.GalleryKit.Desktop.Tests/
│   └── AtomUI.GalleryKit.Desktop.Generator.Tests/
├── scripts/
│   ├── verification/
│   └── hooks/
├── docs/
│   ├── overview.md
│   ├── modules/
│   ├── guides/
│   ├── engineering/
│   └── developments/
├── .editorconfig
├── .gitattributes
├── .gitignore
├── AGENTS.md
├── LICENSE
├── README.md
├── README.zh-CN.md
└── README.nuget.md
```

解决方案按 Libraries、Tooling、Tests 分组。默认还原、构建和库测试无需安装 Browser、Android 或 iOS 工作负载。未来若移动基础库使用可移植目标框架，同样加入根解决方案。实际设备与平台体验验证继续由产品宿主负责。

### 工程规则

1. 根目录的 `Directory.Build.props` 和 `Directory.Build.targets` 只导入本仓库的 `GalleryKit.Repository.*`。版本、编译默认值、输出路径、包元数据和兼容性检查分别维护。原仓 [Repository.targets](../../../build/AtomUI.Repository.targets) 包含指向本地 Toolchain、Native 和通用生成器的路径，不能原样复制。
2. 由 `Directory.Packages.props` 统一管理版本，`build/Versions.props` 维护经核对的依赖组合。本地联调允许使用 Git 忽略的 `build/LocalFeed.props` 指定候选包。正式构建禁止依赖相邻工作目录。
3. 构建产物统一归入 `.artifacts/`，按工程、配置及目标框架隔离。生成文件排除重复编译，测试临时结果在验证后清理。
4. 沿用 AtomUI 的 LF、命名、C# 控制流大括号、可空性检查、英文公共 API 注释和自有 Boolean 属性以 `Is` 开头的规范。控件样式优先使用 AXAML ControlTheme，Semantic PART 通过专用 Style 定制。注册和源码目录优先编译期生成，明确订阅和资源释放位置。
5. `AGENTS.md` 只维护工程入口、依赖边界、协作与检查要求。文档目录入口采用 `overview.md`。库 API、接入方式及生成器契约由 GalleryKit 维护，产品使用示例、宿主调试与平台发布说明留在各产品仓。

## 4. 依赖与 NuGet 交付

```mermaid
flowchart LR
    App["使用桌面控件的 Gallery（产品仓）"] --> Base["AtomUI.GalleryKit.Desktop"]
    App -. "编译期按需引用" .-> Gen["AtomUI.GalleryKit.Desktop.Generator"]
    Base --> Desktop["AtomUI.Desktop.Controls NuGet"]
    Base -. "编译期" .-> Common["AtomUI.Generator NuGet"]
```

- 命名与兼容范围见第 2 节。Desktop 基础库依赖 Desktop 控件，手机应用使用后续的 Mobile 基础库。两套工具包在移动产品的桌面工作台共存时，分别验证类型解析、生成输出、语言和主题注册互不冲突。
- 将原项目对 `AtomUI.Desktop.Controls` 与 `AtomUI.Generator` 的跨仓引用改为包引用。通用生成器仅作 Analyzer 和构建依赖。测试所需的 Localization 和 AntDesign 取值包同样使用 NuGet。基础库及测试不得引用任何产品 Gallery 项目。
- 保留当前 PC 基础库 Debug 的 `net10.0` 与正式包的 `net8.0`、`net10.0`、`net11.0` 契约。正式打包使用 SDK 11 或以上。专用生成器保持 `netstandard2.0`，隔离发布属性及 RID，禁止流入应用运行时。
- `AtomUI.GalleryKit.Desktop` 建议按 AtomUI 同版策略构建。[原发布清单](../../../scripts/NuGetPackageProjects.ps1)只登记了旧基础库。[Desktop 应用](../../../controlgallery/AtomUIGallery/AtomUIGallery.csproj) 当前通过项目引用使用专用生成器。因此，切换原仓前需要解决跨仓 Analyzer 交付。
- 建议先在本地源验证独立的同版 Analyzer 包，使用 `PrivateAssets=all`，只供需要源码切片的产品显式引用。原应用继续拥有示例文件收集和 `GallerySourceOriginalPath` 元数据。没有确认分发方式前保留原应用的项目引用，不新增公开包。
- 候选包对照原有 `buildTransitive/`、`tools/`、XLIFF、主题及 TypeMap 资产。通用工具由同版上游供给，缺失的打包入口逐项确认。工具包可独立编译和外部消费者可正确注册、裁剪是两项独立验收。

## 5. 实施顺序与验收

以下项目均为待执行。仅限基础库范围，不要求迁移或重新发布任何 Gallery 应用。

| 步骤 | 交付 | 验收 |
| --- | --- | --- |
| K01 | 建立统一工程规则，固定来源版本与文件清单 | 一套 SDK 入口和中央版本管理，无产品应用、平台宿主或跨仓绝对路径 |
| K02 | 复制两项基础工程，迁移命名空间、生成器、资源及测试 | 无相邻源码仓依赖即可还原、编译和运行相应测试。验证生成代码和 AXAML 引用新类型，核对友元、主题和语言资源行为 |
| K03 | 构建本地候选包 | 检查目标框架、API、包资产和 Analyzer 加载。使用唯一候选版本与独立缓存，核对来源和哈希 |
| K04 | 独立消费验收 | 在临时目录验证包还原、XAML、注册、主题、语言与源码片段。真实 Gallery 联调在产品仓中完成，临时驱动与产物验收后清理 |
| K05 | 评审后续接管条件 | 列明候选包兼容结果、生成器分发方案、下游严格锁版消费结果及回退版本。单独决定是否切换产品引用及发布权 |

日常验证沿用显式模块路径或精确测试筛选。永久测试仅保留符合准入规则的基础契约。产品 UI、平台、NativeAOT 和 Browser 专项在相应消费仓按实际影响验证，不能以库编译成功替代。提交前执行注释与测试准入检查。

**回退方式**　复制和本地候选验证期间，原仓继续正常开发和发布。候选失败时停用本地覆盖，恢复已验证版本。任何后续交接都要先确认同一包和版本只有一个发布入口，保留历史版本和原应用路径。

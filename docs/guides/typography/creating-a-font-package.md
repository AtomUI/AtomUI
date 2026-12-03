# 制作 AtomUI 字体包

本文以独立仓库 `AtomUI.Fonts` 为例，从上游字体文件制作一个可由 Avalonia 应用注册的 NuGet 包。下列路径和命令
均相对于该仓库根目录。公开 API、包布局和发布条件见[字体扩展规范](../../reference/typography/font-extension-specification.md)。

## 1. 准备字体与来源材料

从字体权利人指定的来源取得原件，保留版本、来源地址和许可文本。核对许可是否涵盖嵌入程序集和公开分发 NuGet 包，
将依据记在该字族的发布记录中。只有来源材料时，可以先做本地验证。

以普惠体为例，项目是 `src/AtomUI.Fonts.AlibabaPuHuiTi/`，其资产是 `Assets/AlibabaPuHuiTi-3-55-Regular.otf`。
建立 `font-manifest.json` 时，从文件内部读取字族名（优先 name ID 16，缺失时取 ID 1）、版本（ID 5）、字重
和字型。该文件的字族是 `Alibaba PuHuiTi 3.0`，字重为 400，字型为 `Normal`。为每个实际收录的字面记录相对路径和
SHA-256；多字重包可以参照同仓的 `src/AtomUI.Fonts.AlibabaSans/font-manifest.json`。核对原件后再录入哈希。

## 2. 在独立仓建立项目

在 `src/AtomUI.Fonts.<Family>/` 创建同名项目。参考实现通过 `src/Directory.Build.props` 导入
`build/FontPackage.props`，统一提供 Avalonia 依赖、目标框架、字体资源嵌入和打包条目。
下例是普惠体项目，项目引用在打包时成为共享功能包依赖。

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <Description>Embedded Alibaba PuHuiTi 3.0 fonts for Avalonia applications.</Description>
    <FontLicenseFile>FONT-LICENSE.txt</FontLicenseFile>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../AtomUI.Fonts.Shared/AtomUI.Fonts.Shared.csproj" />
  </ItemGroup>
</Project>
```

按本包实际情况设置描述和 `FontLicenseFile`，使其与清单的 `license` 一致。字体文件放在 `Assets/` 直属目录；
当前共享属性使用 `Assets/*.ttf`、`Assets/*.otf`。在项目根目录准备清单、`README.nuget.md`、原始许可或来源声明
以及 `PACKAGE-LICENSE.txt`。仓库根目录的包装代码许可和图标由共享属性加入包。

## 3. 实现集合、常量与注册入口

从同仓的普惠体项目对照三个文件。新包统一替换命名空间、程序集名、字体键、字族名及方法名，用字体内部名称保留
空格和版本号。集合的资源地址须匹配实际程序集名。

| 文件 | 普惠体的实现 |
|---|---|
| `AlibabaPuHuiTiFontConstants.cs` | `CollectionUri` 为 `fonts:AlibabaPuHuiTi`，`FamilyName` 为 `Alibaba PuHuiTi 3.0`，`FontFamily` 与清单的 `familyUri` 相同 |
| `AlibabaPuHuiTiFontCollection.cs` | 密封类继承 `EmbeddedFontCollection`。无参构造传入集合键及 `avares://AtomUI.Fonts.AlibabaPuHuiTi/Assets` |
| `AppBuilderExtension.cs` | `WithFontAlibabaPuHuiTi(this AppBuilder)` 检查空参数，经 `ConfigureFonts` 调用共享守卫，为当前 manager 创建集合 |

守卫由 `AtomUI.Fonts.Shared` 提供，应用按字族包依赖恢复它。为三个公开类型及其公开成员写好 XML 注释。在新包的
README 中给出真实的注册方法名、完整字体 URI 和可用字重。

## 4. 把新包接入发布、测试和 Gallery

1. 将项目加入 `AtomUI.Fonts.slnx`，并在 `scripts/release/packages.json` 登记包 ID、项目、清单路径和消费探针的代表字符。
2. 在 `tests/AtomUI.Fonts.Tests` 引入项目并补齐注册、包 ID 测试数据和代表字符。可按字体实际覆盖选择
   `A` 或 `中`。核对测试报告确实包含新包的 V2 至 V5 结果。
3. Fonts Gallery 的桌面入口在 `gallery/FontsGallery.Desktop/Program.cs`。添加注册调用，在
   `gallery/FontsGallery/Models/FontCatalog.cs` 加入预览项，核对其 URI、字重、来源版本和许可状态与清单一致。
   Gallery 同时支持项目引用和 NuGet 消费，更新其两种引用及相应的集中版本条目。

先执行低成本的源码和字体契约检查：

```sh
python3 scripts/release/validate_nupkg.py --sources-only
dotnet test tests/AtomUI.Fonts.Tests/AtomUI.Fonts.Tests.csproj -c Release
```

## 5. 用消费者验证实际字体

在现有应用的 `AppBuilder` 链上调用包入口。下例给已有宿主添加普惠体。AtomUI 应用保留原有的
`UseAtomUI` 配置和设计语言；纯 Avalonia 应用也使用同一行注册代码。

```csharp
using AtomUI.Fonts.AlibabaPuHuiTi;

appBuilder.WithFontAlibabaPuHuiTi();
```

在一个文本控件上指定完整字族 URI，即可独立验证这个包。应用要把它加入主题默认字体时，再在 AtomUI 配置中通过
`builder.WithDefaultFontFamily(...)` 设置或扩充原有回退链。已有主题显式设置 `FontFamily` Token 时，它优先于
builder 的默认值。详见[字体族解析与回退](../../architecture/systems/typography/font-family-resolution.md)。

```xml
<TextBlock FontFamily="fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0" Text="中文 Aa" />
```

在注册回调执行完毕后运行以下探针，例如在消费者的 `OnFrameworkInitializationCompleted()` 中执行。
它同时检查实际字族和代表字形，能发现界面已有文字、实际却命中回退字体的情况。

```csharp
using AtomUI.Fonts.AlibabaPuHuiTi;
using Avalonia.Media;

var requested = new Typeface(AlibabaPuHuiTiFontConstants.FontFamily);
if (!FontManager.Current.TryGetGlyphTypeface(requested, out var face) ||
    (face.TypographicFamilyName ?? face.FamilyName) != AlibabaPuHuiTiFontConstants.FamilyName ||
    face.CharacterToGlyphMap.GetGlyph('中') == 0)
{
    throw new InvalidOperationException("未解析到普惠体的中文字形。");
}
```

## 6. 验证打包结果

在本地空输出目录打出本次选中的包。下面以普惠体为例，`version` 取当前仓库自己的 `FontsVersion`。

```sh
package_id=AtomUI.Fonts.AlibabaPuHuiTi
candidate_dir=$(mktemp -d)
project="src/$package_id/$package_id.csproj"
version=$(dotnet msbuild "$project" -getProperty:FontsVersion -nologo)
dotnet pack "$project" -c Release -o "$candidate_dir"
python3 scripts/release/validate_nupkg.py "$candidate_dir" \
  --packages "$package_id" --expected-version "$version" --write-checksums
```

V9 使用隔离的 NuGet 缓存，将选中的字体包 ID 映射到该候选目录，按规范第 13 章运行消费者，并记录实际使用的包哈希。
正式发布从已评审提交打包，另外核对 `--expected-commit`。开发候选的消费结果随 `AtomUI.Fonts` 的候选包工件保存，
正式候选和上传状态由对应的发布工作流记录。命令细节见该仓库的 `docs/engineering.md`。

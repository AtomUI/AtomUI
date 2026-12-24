<img src="./resources/images/readme/atomui-oss-banner.png"/>
<br/>
<div align="center">

[![AntDesign](https://img.shields.io/badge/AntDesign%20-6.0-1677ff?style=flat-square&logo=antdesign)](https://ant-design.antgroup.com/components/overview-cn)
[![AtomUI](https://img.shields.io/badge/AtomUI-6.4.0--preview.2-1677ff?style=flat-square)](https://www.nuget.org/packages/AtomUI.Desktop.Controls)
[![NuGet Download](https://img.shields.io/nuget/dt/AtomUI.Desktop.Controls?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/AtomUI.Desktop.Controls)
[![][github-license-shield]][github-license-link]

[更新日志](./CHANGELOG.zh-CN.md) · [提交 Bug][github-bug-report-link] · [提交需求][github-feature-request-link] · [报告安全漏洞](SECURITY.zh-CN.md)

</div>

![](https://raw.githubusercontent.com/andreasbm/readme/master/assets/lines/rainbow.png)

[github-release-shield]: https://img.shields.io/github/v/release/AtomUI/AtomUI?color=369eff&labelColor=black&logo=github&style=flat-square

[github-release-link]: https://github.com/AtomUI/AtomUI/releases

[github-releasedate-shield]: https://img.shields.io/github/release-date/AtomUI/AtomUI?color=black&labelColor=black&style=flat-square

[github-releasedate-link]: https://github.com/AtomUI/AtomUI/releases

[github-contributors-shield]: https://img.shields.io/badge/contributors-welcome-c4f042?labelColor=black&style=flat-square

[github-contributors-link]: https://github.com/AtomUI/AtomUI/graphs/contributors

[github-forks-shield]: https://img.shields.io/github/forks/AtomUI/AtomUI?color=8ae8ff&labelColor=black&style=flat-square

[github-forks-link]: https://github.com/AtomUI/AtomUI/network/members

[github-stars-shield]: https://img.shields.io/github/stars/AtomUI/AtomUI?color=ffcb47&labelColor=black&style=flat-square

[github-stars-link]: https://github.com/AtomUI/AtomUI/network/stargazers

[github-issues-shield]: https://img.shields.io/github/issues/AtomUI/AtomUI?color=ff80eb&labelColor=black&style=flat-square

[github-bug-report-link]: https://github.com/AtomUI/AtomUI/issues/new?template=bug_report.yml

[github-feature-request-link]: https://github.com/AtomUI/AtomUI/issues/new?template=feature_request.yml

[github-license-shield]: https://img.shields.io/badge/license-LGPL--3.0-white?labelColor=black&style=flat-square

[github-license-link]: https://github.com/AtomUI/AtomUI/blob/master/LICENSE

文档语言: [English](README.md) | [简体中文](README.zh-CN.md)

<img src="./resources/images/readme/atomui-oss-photo-workspace.webp" width="1200" alt="由 AtomUI OSS 控件组成的照片工作区，展示文件列表、星级评分、导出步骤和取色器"/>

#### 介绍

AtomUI 是面向 Avalonia/.NET 桌面应用的 Ant Design 6 组件体系，目标是把 Ant Design 的企业级交互模式、
视觉语言、设计 Token 和主题定制能力带到 Windows、macOS、Linux 原生跨平台应用中。

项目提供面向生产场景的桌面控件、图标包、字体包、原生窗口集成、DataGrid、ColorPicker，以及用于自定义控件、
Token 和本地化开发的源代码生成器。欢迎提交 Issue、PR 和改进建议。

<img src="./resources/images/readme/Gallery.zh-CN.svg" width="1200" alt="AtomUI 桌面端和移动端控件演示"/>

#### 特性

- 将 Ant Design 6 的交互体验和视觉体系适配到原生 Avalonia 桌面应用。
- 提供覆盖布局、导航、数据录入、反馈、数据展示等场景的开箱即用控件，并按需提供 DataGrid、ColorPicker 等高级包。
- 基于 Avalonia 样式与资源系统实现 Token 驱动的主题能力，便于在应用级统一定制视觉风格。
- 使用统一的 .NET/XAML 开发模型支持 Windows、macOS、Linux 跨平台桌面应用。
- 提供自定义控件、主题 Token、本地化相关的源代码生成能力，减少重复基础设施代码。

#### 运行环境

.NET 8、.NET 10、.NET 11（NuGet 包提供 net8.0 / net10.0 / net11.0）<br>
Avalonia 12.2.2<br>
支持 Windows、macOS 12 及以上、Linux 跨平台<br>

源码构建需要 .NET SDK 10.0.300 或更高版本（含 SDK 11）；Release 三框架打包需要 SDK 11。浏览器版 Gallery 需要原生链接
SkiaSharp 与 HarfBuzz，因此要为当前 SDK 安装 WebAssembly workload：SDK 10 装 `wasm-tools`，SDK 11 装 `wasm-tools-net10`。
未安装时构建只警告 `NativeFileReference` 不会被链接，产物无法渲染。

裁剪与 AOT 发布使用 SDK 选择的官方 ILLink、ILC 和 WASM 工具链，不设置 SDK 或补丁版本白名单：TypeMap 与
net8-only 包兼容桥接面向 .NET 10 及以后，net8 裁剪与 NativeAOT 后端接受官方 8.x 引擎；发布时验证映射转换结果和实际消费产物。

#### 最新版本说明

AtomUI 6.4.0-preview.2 新增可选的页签菜单、批量关闭操作和折叠式 SideNav 弹层最小宽度设置，修复紧凑高度下的控件布局和 macOS 窗口缩放卡顿。
升级前请核对页签关闭权限和生成 API 的可空标注，重新构建裁剪及 NativeAOT 应用。
[迁移指南](docs/releases/6.4.0-preview.2-api-changes.zh-CN.md) · [更新日志](./CHANGELOG.zh-CN.md#640-preview2)

#### 准备升级到 6.4.0

从 6.3.5 升级涉及破坏性 API 和包结构变更。[6.4.0 迁移指南](docs/releases/6.4.0-api-changes.zh-CN.md)分别列出从稳定版及两个预览版升级的检查项。下方安装示例仍使用 preview.2。

#### 感谢通明湖中心孵化 AtomUI OSS

<div style="margin-top: 50px">
  <img src="./resources/images/readme/TLAIC.svg" width="400"/>
</div>

#### 感谢 Gitee 对 AtomUI 的认可

<p align="center">
    <img src="./resources/images/readme/GVP.png" width="600"/>
</p>

#### 中文社区

目前我们提供 QQ 和微信开发者交流群，欢迎对 AtomUI 或 Avalonia 感兴趣的开发者扫码加入：

<table border="0">
    <tbody>
        <tr>
            <td align="center" valign="middle">
                <img src="./resources/images/readme/wechat.jpg" width="200"/>
            </td>
            <td align="center" valign="middle">
                <img src="./resources/images/readme/QQ.png" width="200" height="200"/>
            </td>
        </tr>
    </tbody>
</table>

> PS：扫码请注明来意，比如：学习 `AtomUI` 或 `Avalonia` 爱好者。

#### 开始使用

在使用 Ant Design 的 Avalonia 桌面项目中，安装 `AtomUI.Desktop.Controls.Themes.AntDesign`。该包会引入桌面控件和 Ant Design 设计语言。
DataGrid、ColorPicker 和 Extras 按需添加。

常用 NuGet 包如下。

| 包名                                  | 描述                              |
|-------------------------------------|---------------------------------|
| AtomUI.Native                       | 原生平台适配基础设施                      |
| AtomUI.Core                         | 核心基础设施 — 主题系统、Token 系统、动画     |
| AtomUI.Icons.Shared                 | 图标基础设施                          |
| AtomUI.Icons.AntDesign              | Ant Design 图标包                  |
| AtomUI.Controls.Shared              | 面向控件开发的共享接口与枚举                 |
| AtomUI.Controls                     | 基础控件与通用能力                       |
| AtomUI.Desktop.Controls             | 桌面控件库 — 主要安装包                  |
| AtomUI.Desktop.Controls.Themes.AntDesign | 桌面控件的 Ant Design 取值包          |
| AtomUI.Desktop.Controls.DataGrid    | DataGrid 数据表格控件（按需引入）          |
| AtomUI.Desktop.Controls.ColorPicker | ColorPicker 颜色选择器控件（按需引入）      |
| AtomUI.Desktop.Controls.Extras      | 补充桌面控件（按需引入）                    |
| AtomUI.Generator                    | 面向自定义控件、Token 与本地化开发的源代码生成器   |

```bash
dotnet add package AtomUI.Desktop.Controls.Themes.AntDesign --version 6.4.0-preview.2
```

您也可以在 IDE 的 NuGet 包管理器中安装。以 Rider 为例，可以依次点击：

NuGet -> 软件包

搜索 `AtomUI`，即可找到可用包，并按项目需要安装。

> 安装前请查看包详情中的“框架”和“依赖”，确认目标框架与 Avalonia 版本兼容。

##### 启用 AtomUI 库

###### 配置项目文件

```xml
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <OutputType>WinExe</OutputType>
        <TargetFramework>net10.0</TargetFramework>
        <ImplicitUsings>enable</ImplicitUsings>
        <Nullable>enable</Nullable>
        <BuiltInComInteropSupport>true</BuiltInComInteropSupport>
        <ApplicationManifest>app.manifest</ApplicationManifest>
    </PropertyGroup>

    <ItemGroup>
        <PackageReference Include="AtomUI.Desktop.Controls.Themes.AntDesign" Version="6.4.0-preview.2"/>
        <PackageReference Include="AvaloniaUI.DiagnosticsSupport" Version="2.2.1"/>
        <PackageReference Include="AtomUI.Fonts.AlibabaSans" Version="6.3.2"/>
    </ItemGroup>
</Project>
```

下方示例显式引用独立发布的 Alibaba Sans。[AtomUI.Fonts 仓库](https://github.com/AtomUI/AtomUI.Fonts)

###### 配置程序入口文件

在 `AppBuilder` 链上启用 AtomUI，并将 `MyApp` 替换为项目的命名空间。

```csharp
using Avalonia;
using System;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Localization;

namespace MyApp;

internal class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>()
                         .UseAtomUIPlatformDetect()
                         .WithAtomUIDefaultOptions()
                         .WithFontAlibabaSans()
                         .UseAtomUI(builder =>
                         {
                             builder.UseLanguages(
                                 LanguageTags.ZhCN,
                                 [LanguageTags.EnUS, LanguageTags.ZhCN, LanguageTags.ZhTW]);
                             builder.UseDesktopControls();
                             builder.UseAntDesign(static ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
                         })
                         .WithDeveloperTools()
                         .LogToTrace();
    }
}
```

###### 把 `Application` 类声明为 `partial`

AtomUI 生成器会把 `partial` 应用类挂接到启动流程，`Initialize()` 执行时 AtomUI 已经就绪。
保留项目中用于创建主窗体的 `OnFrameworkInitializationCompleted()` 重写方法。

```csharp
using Avalonia;
using Avalonia.Markup.Xaml;

namespace MyApp;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
}
```

需要启动 Splash 时见[启动指南](docs/guides/startup/overview.md)。

###### 按需添加控件

安装同版本的 NuGet 包，并在 `UseAtomUI` 回调中加入对应的调用。

| 控件 | NuGet 包 | 启动调用 |
| --- | --- | --- |
| DataGrid | `AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign` | `builder.UseDesktopDataGrid();` |
| ColorPicker | `AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign` | `builder.UseDesktopColorPicker();` |
| Extras | `AtomUI.Desktop.Controls.Extras` | `builder.UseDesktopExtras();` |

AtomUI 在启动时为已启用的控件自动匹配项目引用的 Ant Design 取值包。详见[设计语言包指南](docs/guides/theming/design-language-packages.md)。

###### 开始使用 AtomUI

注册 AtomUI 后，可以直接在 XAML 中使用 AtomUI 控件和 Ant Design 图标。

```xml
<atom:Window xmlns="https://github.com/avaloniaui"
             xmlns:atom="https://atomui.net"
             xmlns:antdicons="https://atomui.net/icons/antdesign">
    <atom:Space Orientation="Horizontal">
        <atom:Button ButtonType="Primary">开始使用</atom:Button>
        <atom:Button Icon="{antdicons:AntDesignIconProvider StarOutlined}">在 GitHub 上点赞</atom:Button>
    </atom:Space>
</atom:Window>
```

<div style="height:50px"></div>

#### 体验所有控件

您可以在本机启动 Gallery 项目，浏览 AtomUI 控件、典型用法、示例和生成文档。

在 IDE 中打开 `AtomUI.slnx`，展开 `Gallery` 解决方案文件夹，将 `AtomUIGallery.Desktop` 设为启动项目即可运行。

```bash
git clone https://github.com/AtomUI/AtomUI.git
cd AtomUI
dotnet run --project controlgallery/AtomUIGallery.Desktop/AtomUIGallery.Desktop.csproj
```

<div style="height:50px"></div>

#### 小的示例项目

Gallery 项目覆盖面较完整。如果您希望先看更小的入门项目，可以前往：

[AtomUI/AtomUI.Examples](https://github.com/AtomUI/AtomUI.Samples)

这些示例展示了更紧凑的应用搭建方式，更适合作为新项目起点。

#### 赞助商

<table>
  <tr>
    <td align="center" width="50%">
      <a href="https://sophnet.com/">
        <img src="./resources/images/readme/sponsors/sophnet.png" height="56" alt="SophNet"/>
      </a>
      <p>SophNet 提供稳定高效的 AI 模型 API 平台，帮助开发者快速接入大模型能力。</p>
    </td>
    <td align="center" width="50%">
      <a href="https://hsy.com/aboutus/">
        <img src="./resources/images/readme/sponsors/hsycloud.svg" height="56" alt="火数云"/>
      </a>
      <p>火数云提供云服务器、高防与 GPU 算力服务，支持企业安全、可靠地完成业务上云。</p>
    </td>
  </tr>
</table>

#### 致谢

<div>
    <div align="center">
      <h1>Ant Design</h1>
      <img height="180" src="https://gw.alipayobjects.com/zos/rmsportal/KDpgvguMpGfqaHPjicRK.svg">
    </div>
Ant Design 是由蚂蚁集团推出的企业级 UI 设计语言和 React 组件库。它提供了一套高质量、统一的 React 组件，包含丰富的预设主题与国际化支持，致力于提升企业级应用的设计和开发效率。其优雅的设计和出色的开发体验，使其成为中后台项目中最流行的前端解决方案之一。
</div>

<div style="margin-top: 50px">
    <div align="center">
        <h1>Avalonia OSS</h1>
        <img src="./resources/images/readme/avalonia-oss.png"/>
    </div>
Avalonia 是一个跨平台的 .NET UI 框架，使用 XAML 语言设计界面。它支持 Windows、macOS、Linux、iOS 和 Android 等多个平台，提供与 WPF 相似的开发体验。凭借其高性能的渲染引擎和丰富的控件库，Avalonia 能够帮助企业快速构建现代化的桌面和移动应用程序。
</div>

#### 许可证说明

使用 AtomUI OSS 的项目需要遵循 LGPL v3 协议。<strong>商业应用，包括公司内部项目、个人商业项目和外包项目，
在使用已发布二进制包链接的情况下可以免费使用</strong>。如果基于源码定制 AtomUI，则需要按协议开放修改代码，
或购买商业授权。商业授权请联系：北京秦派软件科技有限公司。

### 🤝 贡献

欢迎反馈和修复缺陷、开发新控件、完善文档或补充 Gallery 示例。
您可以浏览[待解决的 Issue][github-issues-link]，也可以从[贡献指南](CONTRIBUTING.zh-CN.md)了解如何运行 Gallery、验证改动和提交 PR。
参与项目讨论时，请遵守[行为准则](CODE_OF_CONDUCT.zh-CN.md)。

[![][pr-welcome-shield]][pr-welcome-link]

[![][github-contrib-shield]][github-contrib-link]

[github-issues-link]: https://github.com/AtomUI/AtomUI/issues

[pr-welcome-shield]: https://img.shields.io/badge/PR%20WELCOME-%E2%86%92-ffcb47?labelColor=black&style=for-the-badge

[pr-welcome-link]: https://github.com/AtomUI/AtomUI/pulls

[github-contrib-shield]: https://contrib.rocks/image?repo=chinware%2FAtomUI

[github-contrib-link]: https://github.com/AtomUI/AtomUI/graphs/contributors

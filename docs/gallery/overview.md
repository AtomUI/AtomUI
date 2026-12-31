# Gallery 文档

Desktop 与 Browser 共用 [AtomUIGallery](../../controlgallery/AtomUIGallery/AtomUIGallery.csproj) 的页面、导航和本地化。
[AtomUI.GalleryKit](https://github.com/AtomUI/AtomUI.GalleryKit) 独立维护展示控件、工作区、路由、语义部件预览和源码生成器。

## 接入 GalleryKit

Gallery 独立于 AtomUI 库发布。[Gallery 版本文件](../../controlgallery/Versions.props) 维护以下版本，库发布不修改它。

| 属性 | 用途 |
| --- | --- |
| `GalleryVersion` | Gallery 应用、安装包和 `gallery-v<版本>` 标签的版本 |
| `GalleryAtomUIVersion` | 正式安装包使用的 AtomUI 包版本，必须已发布到 nuget.org |
| `GalleryKitVersion` | GalleryKit 桌面控件包、设计语言取值包和示例源码生成器的统一版本 |
| `AtomUIGalleryRuntimeVersion` | Desktop 自包含发布使用的 .NET 运行时版本，主版本须与 Desktop 宿主的目标框架一致 |
| `AtomUIGalleryBrowserRuntimeVersion` | Browser 宿主使用的 .NET 运行时版本 |

Desktop 宿主及承载它的 GalleryPerformance 使用同一文件中的 `AtomUIGalleryTargetFramework`，当前为 `net11.0`，
构建需要 .NET 11 SDK。.NET 10 在 macOS 上默认使用 segments GC，Avalonia 固定（pinned）的字体表会阻止它
压缩托管堆，页面卸载后留下大量碎片；.NET 11 默认使用 regions GC，可以绕开这些固定对象压缩并归还内存。
共享页面库 `AtomUIGallery` 与 `AtomUIGallery.Tests` 仍使用 `net10.0`，Browser 宿主仍使用 `net10.0-browser`。

开发时引用仓库内的库源码。传入 `-p:GalleryUsePublishedPackages=true` 后，
[构建入口](../../controlgallery/Directory.Build.targets) 将库项目引用替换为同名的已发布包。

[Gallery 中央包管理](../../controlgallery/Directory.Packages.props) 将 `AtomUI.GalleryKit.Desktop`、
`AtomUI.GalleryKit.Desktop.Themes.*` 和 `AtomUI.GalleryKit.Desktop.Generator` 锁定到同一版本。
共享 Gallery 项目为两个宿主启用的 AntDesign、PrimeNG 和 Shadcn 分别引用取值包，启动时会校验所有已启用的设计语言。
专用生成器以 `PrivateAssets="all"` 参与编译。AtomUI 控件包不依赖 GalleryKit。

本地联调时，先将当前控件和依赖项按独立预览版本打到本地 NuGet 源，再由 GalleryKit 用该版本构建并验证整套包。
开发机和 CI 都需要能还原所选的预览包。修改控件的二进制接口后需重新构建 GalleryKit 并更新版本，
否则包内编译后的 AXAML 可能在运行时找不到成员。同一版本的包应保持内容不变。

两个宿主各调用一次 `UseGalleryControls()`。它通过包依赖登记 `UseGalleryKit(AtomUIGalleryModule.Configure)`。
[产品模块](../../controlgallery/AtomUIGallery/AtomUIGalleryModule.cs) 配置品牌、默认页、导航树、路由和源码提供器。
ReactiveUI 通过 `RegisterViews` 登记延迟工厂。初始化后，工作区和导航通过
`GalleryKitConfigurationProvider.GetRequired()` 共享当前应用的配置。

```xml
xmlns:gallery="https://atomui.net/gallery-kit/desktop"
xmlns:product="https://atomui.net/gallery"
```

`gallery:` 用于 `ShowCasePanel`、`ShowCaseItem` 和 `SemanticPartPreview` 等通用控件。
`product:` 用于产品类型和资源扩展，例如 `{product:ButtonShowCaseLangResource PageSubtitle}`。

Avalonia 已将 AXAML 作为 `AdditionalFiles` 传入。`PrepareGallerySourceCodeDisplayAdditionalFiles` 只将后台代码和 ViewModel 复制到中间目录，
用 `.gallerysource` 文件及其 `GallerySourceOriginalPath` 元数据提供生成输入。
GalleryKit 的生成器在产品程序集中生成 `ShowCaseCodeSnippetCatalog`。运行时通过
`AtomUIGalleryShowCaseCodeSnippetProvider` 读取示例，无需访问源码目录。

## Authoring

- [ShowCase 页面设计](authoring/gallery-showcase-design-pattern.md)
- [Semantic Part Gallery Preview](authoring/semantic-part-preview.md)：独立 Tab、真延迟创建、descriptor 驱动目标解析、
  Adorner 生命周期和零 Control 增量边界。
- [ShowCase 组织规范](authoring/organization.md)

## Platforms

- [Gallery 平台宿主](platforms/overview.md)
- [Browser Gallery 主题与宿主](platforms/browser-gallery-porting-notes.md)
- [Mobile Gallery](platforms/mobile-gallery.md)：指向独立 AtomUI.Mobile 仓库的 Mobile Gallery 与 iOS/Android 宿主。

## Localization

- [pt-BR 翻译术语表](localization/pt-br-translation-glossary.md)

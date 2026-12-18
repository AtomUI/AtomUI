# 源码模块

本目录按源码项目或发布包描述实现边界、注册入口、关键目录和内部依赖。跨多个项目的稳定模型由
[Architecture](../architecture/overview.md) 维护；具体 Control 的公共行为和模板契约由
[Control 文档](../controls/overview.md) 维护。

| 模块文档 | 对应源码项目或包 | 推荐架构阅读 |
|---|---|---|
| [Native](native/overview.md) | `src/AtomUI.Native` | [运行平台](../architecture/foundations/runtime-platforms.md)、[Windowing](../architecture/systems/windowing/overview.md) |
| [Core](core/overview.md) | `src/AtomUI.Core` | [主题系统](../architecture/systems/theming/overview.md)、[本地化系统](../architecture/systems/localization/overview.md)、[Motion 重构目标](../architecture/systems/motion/overview.md)、[统一图片加载](../architecture/systems/image-loading/overview.md) |
| [Localization](localization/overview.md) | `src/AtomUI.Localization` | [本地化系统](../architecture/systems/localization/overview.md) |
| [Controls.Shared](controls-shared/overview.md) | `src/AtomUI.Controls.Shared` | [Control 基础设施](../architecture/systems/control-infrastructure/overview.md)、[统一图片加载](../architecture/systems/image-loading/overview.md) |
| [Controls](controls/overview.md) | `src/AtomUI.Controls` | [渲染系统](../architecture/systems/rendering/overview.md)、[统一图片加载](../architecture/systems/image-loading/overview.md) |
| [Mobile Controls](mobile-controls/overview.md) | 指向独立 AtomUI.Mobile 仓库的 `AtomUI.Mobile.Controls` 包 | [Mobile 系统](../architecture/systems/mobile/overview.md) |
| [Generator](generator/overview.md) | `src/AtomUI.Generator` | [主题系统](../architecture/systems/theming/overview.md)、[本地化系统](../architecture/systems/localization/overview.md) |
| [Toolchain](toolchain/overview.md) | `src/AtomUI.Toolchain`，统一构建任务、公共模型及裁剪后端 | [设计思路与职责边界](toolchain/design.md)、[构建与验证](toolchain/build-and-verification.md)、[构建与打包](../architecture/foundations/build-and-packaging.md) |
| [ILLink10 后端](typemap-linker/overview.md) | `src/AtomUI.Toolchain/Backends/ILLink10`，Toolchain 的 Browser/TypeMap 后端详解 | [Browser TypeMap 链接](../architecture/foundations/aot-browser-linking.md) |
| [Themes](themes/overview.md) | `src/AtomUI.Themes.*`，PrimeNG / Shadcn 预设主题包 | [编译主题包](../architecture/systems/theming/compiled-theme-packages/overview.md) |
| [Fonts](fonts/overview.md) | `src/AtomUI.Fonts.*` | [主题系统](../architecture/systems/theming/overview.md) |
| [Icons](icons/overview.md) | `src/AtomUI.Icons.*` | [整体架构](../architecture/overview.md) |
| [AtomUIGallery](../gallery/overview.md) | `controlgallery/AtomUIGallery` | [GalleryKit 接入](../gallery/overview.md#接入-gallerykit) |

语言包项目由本地化架构说明。GalleryKit 运行库与专用生成器在独立仓库维护。
Toolchain 内部 profile 共用一个源码项目；表中的 ILLink10 文档不表示独立项目。

表中 Mobile Controls 只是指向 AtomUI.Mobile 仓库的入口，不是本解决方案中的源码项目。

# Fonts 模块概览

字体资源由独立的 AtomUI.Fonts 仓库维护和发布。应用按需引用字族 NuGet 包，通过 `AppBuilder` 注册字体集合。
AtomUI 控件包提供主题默认字体链，应用可以在回退链中使用已经注册的字族。[AtomUI.Fonts 仓库](https://github.com/AtomUI/AtomUI.Fonts)

| 宿主 | 引用的字族包 | 注册方法 |
|---|---|---|
| Desktop Gallery | `AtomUI.Fonts.AlibabaSans` | `WithFontAlibabaSans()` |
| Browser Gallery | `AtomUI.Fonts.AlibabaSans`、`AtomUI.Fonts.AlibabaPuHuiTi` | `WithFontAlibabaSans()`、`WithFontAlibabaPuHuiTi()` |

[字体子系统架构](../../architecture/systems/typography/overview.md)说明字体集合与 Token 的关系。
[字体扩展规范](../../reference/typography/font-extension-specification.md)定义字族包的公开契约。

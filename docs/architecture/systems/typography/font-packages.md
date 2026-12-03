# 字体包与资源注册

应用引用独立的 `AtomUI.Fonts` 字族包，通过 `AppBuilder` 将字体集合加入 Avalonia 的 `FontManager`。
字体包由独立仓维护。[AtomUI.Fonts 仓库](https://github.com/AtomUI/AtomUI.Fonts)

## 从字体文件到字族

字体文件嵌入字族程序集。Avalonia 的 `EmbeddedFontCollection` 按字体元数据选择字族和真实字面。
`avares://AtomUI.Fonts.AlibabaSans/Assets` 是程序集内的资源位置，`fonts:AlibabaSans#Alibaba Sans` 是应用指定字族的完整 URI。
应用可以使用包提供的 `FontFamily` 常量。

| 字族包 | 字族 URI | 字面 |
|---|---|---|
| `AtomUI.Fonts.AlibabaSans` | `fonts:AlibabaSans#Alibaba Sans` | 300、400、500、700、800、900 |
| `AtomUI.Fonts.AlibabaPuHuiTi` | `fonts:AlibabaPuHuiTi#Alibaba PuHuiTi 3.0` | 400 |

## 应用注册与主题选择

Desktop Gallery 注册 Alibaba Sans，系统字体承担后续回退。Browser Gallery 注册两个字族，依次尝试 Alibaba Sans、
普惠体和 `$Default`。

```csharp
using AtomUI.Fonts.AlibabaPuHuiTi;
using AtomUI.Fonts.AlibabaSans;

appBuilder.WithFontAlibabaSans().WithFontAlibabaPuHuiTi();
```

注册方法通过 `ConfigureFonts` 添加集合。共享包 `AtomUI.Fonts.Shared` 按 `FontManager` 实例和字体键去重，
Avalonia 持有并释放集合。注册让字族可用。控件使用哪个字族仍取决于 `FontFamily` 属性、主题 Token 和回退链。

- [字体族解析与回退](font-family-resolution.md)
- [启动注册时序](../../../reference/typography/font-extension-specification.md#73-启动时序)
- [制作 AtomUI 字体包](../../../guides/typography/creating-a-font-package.md)

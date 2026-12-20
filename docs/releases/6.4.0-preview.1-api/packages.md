# Packages and dependencies · 包与依赖

[API index · 变更索引](overview.md)

All 33 packages ship at `6.4.0-preview.1`. The runtime targets remain `net8.0`, `net10.0` and `net11.0`. The table shows direct dependency changes from each NuGet manifest. A dash means the dependency is absent.

本次发布 33 个包，版本统一为 `6.4.0-preview.1`。运行库继续支持 .NET 8、10、11。下表按 NuGet 清单列出直接依赖变化，横线表示该版本无此依赖。

The `AtomUI.Toolkits.GalleryBase` entries record the retirement of that package from the AtomUI release. Custom galleries should check the separate GalleryKit feed before migrating. AtomUI Gallery and GalleryKit are outside this release.

旧版 `AtomUI.Toolkits.GalleryBase` 的条目记录该包退出 AtomUI 发版清单。自建 Gallery 请先确认独立的 GalleryKit 包源及版本。本次不发布 AtomUI Gallery 或 GalleryKit。

| Package · 包 | Dependency · 依赖 | 6.3.5 | 6.4.0-preview.1 | TFM |
|---|---|---|---|---|
| `AtomUI.Controls` | `AtomUI.Controls.Shared` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls` | `AtomUI.Core` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls` | `AtomUI.Icons.AntDesign` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Controls.Shared` | `AtomUI.Core` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls.Shared` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Controls.Themes.AntDesign` | `AtomUI.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls.Themes.AntDesign` | `AtomUI.DesignLanguages.AntDesign` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls.Themes.AntDesign` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Controls.Themes.PrimeNG` | `AtomUI.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls.Themes.PrimeNG` | `AtomUI.DesignLanguages.PrimeNG` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls.Themes.PrimeNG` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Controls.Themes.Shadcn` | `AtomUI.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls.Themes.Shadcn` | `AtomUI.DesignLanguages.Shadcn` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Controls.Themes.Shadcn` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Core` | `AtomUI.Localization` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Core` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Core` | `Avalonia.Native` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Core` | `Avalonia.Win32` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Core` | `Avalonia.X11` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.DesignLanguages.AntDesign` | `AtomUI.Core` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.DesignLanguages.PrimeNG` | `AtomUI.Core` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.DesignLanguages.Shadcn` | `AtomUI.Core` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls` | `AtomUI.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls` | `AtomUI.Native` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls` | `Avalonia.Desktop` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls` | `Avalonia.Wayland` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls` | `Avalonia.X11` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker` | `AtomUI.Desktop.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker` | `Avalonia.Controls.ColorPicker` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign` | `AtomUI.DesignLanguages.AntDesign` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign` | `AtomUI.Desktop.Controls.ColorPicker` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign` | `AtomUI.Desktop.Controls.Themes.AntDesign` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.AntDesign` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.PrimeNG` | `AtomUI.DesignLanguages.PrimeNG` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.PrimeNG` | `AtomUI.Desktop.Controls.ColorPicker` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.PrimeNG` | `AtomUI.Desktop.Controls.Themes.PrimeNG` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.PrimeNG` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Shadcn` | `AtomUI.DesignLanguages.Shadcn` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Shadcn` | `AtomUI.Desktop.Controls.ColorPicker` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Shadcn` | `AtomUI.Desktop.Controls.Themes.Shadcn` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Shadcn` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid` | `AtomUI.Desktop.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign` | `AtomUI.DesignLanguages.AntDesign` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign` | `AtomUI.Desktop.Controls.DataGrid` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign` | `AtomUI.Desktop.Controls.Themes.AntDesign` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.AntDesign` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.PrimeNG` | `AtomUI.DesignLanguages.PrimeNG` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.PrimeNG` | `AtomUI.Desktop.Controls.DataGrid` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.PrimeNG` | `AtomUI.Desktop.Controls.Themes.PrimeNG` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.PrimeNG` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Shadcn` | `AtomUI.DesignLanguages.Shadcn` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Shadcn` | `AtomUI.Desktop.Controls.DataGrid` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Shadcn` | `AtomUI.Desktop.Controls.Themes.Shadcn` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.DataGrid.Themes.Shadcn` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Extras` | `AtomUI.Desktop.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.AntDesign` | `AtomUI.Controls.Themes.AntDesign` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.AntDesign` | `AtomUI.DesignLanguages.AntDesign` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.AntDesign` | `AtomUI.Desktop.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.AntDesign` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.PrimeNG` | `AtomUI.Controls.Themes.PrimeNG` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.PrimeNG` | `AtomUI.DesignLanguages.PrimeNG` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.PrimeNG` | `AtomUI.Desktop.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.PrimeNG` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.Shadcn` | `AtomUI.Controls.Themes.Shadcn` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.Shadcn` | `AtomUI.DesignLanguages.Shadcn` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.Shadcn` | `AtomUI.Desktop.Controls` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Desktop.Controls.Themes.Shadcn` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Icons.AntDesign` | `AtomUI.Core` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Icons.Shared` | `AtomUI.Core` | `6.3.5` | `6.4.0-preview.1` | 8 / 10 / 11 |
| `AtomUI.Localization` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Native` | `Avalonia` | `12.2.1` | `12.2.2` | 8 / 10 / 11 |
| `AtomUI.Toolkits.GalleryBase` | `AtomUI.Desktop.Controls` | `6.3.5` | — | 8 / 10 / 11 |
| `AtomUI.Toolkits.GalleryBase` | `Avalonia` | `12.2.1` | — | 8 / 10 / 11 |
| `AtomUI.Toolkits.GalleryBase` | `Avalonia.AvaloniaEdit` | `12.0.0` | — | 8 / 10 / 11 |
| `AtomUI.Toolkits.GalleryBase` | `AvaloniaEdit.TextMate` | `12.0.0` | — | 8 / 10 / 11 |
| `AtomUI.Toolkits.GalleryBase` | `ReactiveUI.Avalonia` | `12.0.3` | — | 8 / 10 / 11 |
| `AtomUI.Toolkits.GalleryBase` | `TextMateSharp.Grammars` | `2.0.3` | — | 8 / 10 / 11 |

## Language pack template · 语言包模板

The `atomUIVersion` option in `AtomUI.LanguagePack.Template` previously defaulted to `6.1.3`. The default now follows the package version. It sets the generated project’s `AtomUI.Generator` reference and the example in its README. Existing projects keep their references.

`AtomUI.LanguagePack.Template` 的 `atomUIVersion` 参数原先默认为 `6.1.3`，现在跟随模板包版本。它同时决定新项目对 `AtomUI.Generator` 的引用和 README 示例中的版本。已有项目的引用保持原样。

```sh
dotnet new atomui-language-pack --name CurrentPack
dotnet new atomui-language-pack --name PinnedPack --atomUIVersion 6.3.5
```

| Project · 项目 | Generator in 6.3.5 · 原版本 | Generator in 6.4.0-preview.1 · 本版 |
|---|---|---|
| `CurrentPack` | `6.1.3` | `6.4.0-preview.1` |
| `PinnedPack` | `6.3.5` | `6.3.5` |

## Build tools · 构建工具

Each assembly is listed once even when several packages embed it. Package paths come from the new archives.

相同工具随多个包分发时仅对照一次。下表列出本版的包内路径与承载包。

| Path · 路径 | Packages · 所在包 |
|---|---|
| `analyzers/dotnet/cs/AtomUI.Generator.dll` | `AtomUI.Generator` |
| `tools/net10.0/AtomUI.Build.Tasks.dll` | `AtomUI.Controls`, `AtomUI.DesignLanguages.AntDesign`, `AtomUI.DesignLanguages.PrimeNG`, `AtomUI.DesignLanguages.Shadcn`, `AtomUI.Desktop.Controls`, `AtomUI.Desktop.Controls.ColorPicker`, `AtomUI.Desktop.Controls.DataGrid`, `AtomUI.Desktop.Controls.Extras`, `AtomUI.Desktop.Controls.Themes.Shadcn`, `AtomUI.Generator` |
| `tools/netstandard2.0/AtomUI.Generator.dll` | `AtomUI.Controls`, `AtomUI.DesignLanguages.AntDesign`, `AtomUI.DesignLanguages.PrimeNG`, `AtomUI.DesignLanguages.Shadcn`, `AtomUI.Desktop.Controls`, `AtomUI.Desktop.Controls.ColorPicker`, `AtomUI.Desktop.Controls.DataGrid`, `AtomUI.Desktop.Controls.Extras`, `AtomUI.Desktop.Controls.Themes.Shadcn`, `AtomUI.Generator` |
| `tools/registration/net8/illink/AtomUI.Registration.ILLink8.dll` | `AtomUI.Controls`, `AtomUI.DesignLanguages.AntDesign`, `AtomUI.DesignLanguages.PrimeNG`, `AtomUI.DesignLanguages.Shadcn`, `AtomUI.Desktop.Controls`, `AtomUI.Desktop.Controls.ColorPicker`, `AtomUI.Desktop.Controls.DataGrid`, `AtomUI.Desktop.Controls.Extras`, `AtomUI.Desktop.Controls.Themes.Shadcn`, `AtomUI.Generator` |
| `tools/typemap/AtomUI.TypeMap.Linker.dll` | `AtomUI.Controls`, `AtomUI.DesignLanguages.AntDesign`, `AtomUI.DesignLanguages.PrimeNG`, `AtomUI.DesignLanguages.Shadcn`, `AtomUI.Desktop.Controls`, `AtomUI.Desktop.Controls.ColorPicker`, `AtomUI.Desktop.Controls.DataGrid`, `AtomUI.Desktop.Controls.Extras`, `AtomUI.Desktop.Controls.Themes.Shadcn`, `AtomUI.Generator` |

## Browser and localization · 浏览器与本地化

Rebuild Browser assets. The initializer target in `AtomUI.Native.targets` now also accepts `Avalonia.Browser` 12.2.2 alongside 12.2.1. Refresh custom XLIFF files for the catalogs below. The built-in English SearchEdit catalog resides under `Input`.

请重新构建 Browser 资源。`AtomUI.Native.targets` 为输入法初始化脚本增加了对 `Avalonia.Browser` 12.2.2 的支持，保留 12.2.1。请同步下列语言资源，内置英文 SearchEdit 目录为 `Input`。

| Package · 包 | Catalog · 资源类 | ID | Locale · 语言 | 6.3.5 | 6.4.0-preview.1 |
|---|---|---|---|---|---|
| `AtomUI.Desktop.Controls` | `AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceKind` | `Decrease` | `en-US` | — | `Decrease` |
| `AtomUI.Desktop.Controls` | `AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceKind` | `Increase` | `en-US` | — | `Increase` |
| `AtomUI.Desktop.Controls` | `AtomUI.Desktop.Controls.Localization.DatePickerLangResourceKind` | `InvalidDate` | `en-US` | — | `Enter a date that matches the format and limits.` |
| `AtomUI.Desktop.Controls` | `AtomUI.Desktop.Controls.Localization.SearchEditLangResourceKind` | `Search` | `en-US` | — | `Search` |
| `AtomUI.Desktop.Controls` | `AtomUI.Desktop.Controls.Localization.TimePickerLangResourceKind` | `InvalidTime` | `en-US` | — | `Enter a time that matches the format, step and limits.` |
| `AtomUI.Desktop.Controls.I18n.PtBR` | `AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceKind` | `Decrease` | `pt-BR` | — | `Diminuir` |
| `AtomUI.Desktop.Controls.I18n.PtBR` | `AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceKind` | `Increase` | `pt-BR` | — | `Aumentar` |
| `AtomUI.Desktop.Controls.I18n.PtBR` | `AtomUI.Desktop.Controls.Localization.DatePickerLangResourceKind` | `InvalidDate` | `pt-BR` | — | `Insira uma data no formato esperado e dentro dos limites permitidos.` |
| `AtomUI.Desktop.Controls.I18n.PtBR` | `AtomUI.Desktop.Controls.Localization.SearchEditLangResourceKind` | `Search` | `pt-BR` | — | `Pesquisar` |
| `AtomUI.Desktop.Controls.I18n.PtBR` | `AtomUI.Desktop.Controls.Localization.TimePickerLangResourceKind` | `InvalidTime` | `pt-BR` | — | `Insira um horário que respeite o formato, o intervalo e os limites.` |

## Imported files · 导入文件

Changed MSBuild and catalog entries follow. Files from the retired package are listed separately.

以下按文件列出 MSBuild 和语言清单的变更。最后单列随旧包退出的文件。

### `AtomUI.Desktop.Controls.I18n.PtBR/buildTransitive/AtomUI.Desktop.Controls.I18n.PtBR.props`

```diff
+     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/ButtonSpinner/pt-BR.xlf" AtomUILanguageSourceKind="StaticLanguagePack" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls.I18n.PtBR" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="ButtonSpinner/pt-BR.xlf" AtomUILanguageSourceFingerprint="fc4e5f091b15f0c397ea4c9ce095b334c8e49b7acbaa6b6545dc89043445dd4f" />
-     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/DatePicker/pt-BR.xlf" AtomUILanguageSourceKind="StaticLanguagePack" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls.I18n.PtBR" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="DatePicker/pt-BR.xlf" AtomUILanguageSourceFingerprint="c9e0a2dd32f31362434bb8b7c37a504025da14387dd35b0daad8931a78738f36" />
+     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/DatePicker/pt-BR.xlf" AtomUILanguageSourceKind="StaticLanguagePack" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls.I18n.PtBR" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="DatePicker/pt-BR.xlf" AtomUILanguageSourceFingerprint="c8aac196e457ca2bc7d7c82636d494ad8f9c693dffea3d08976d56d9d9b532b0" />
-     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/TimePicker/pt-BR.xlf" AtomUILanguageSourceKind="StaticLanguagePack" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls.I18n.PtBR" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="TimePicker/pt-BR.xlf" AtomUILanguageSourceFingerprint="57b4440b24a334b2db70af2fcbe71727a87e5d216f74d0c59e19f4e3246288fa" />
+     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/SearchEdit/pt-BR.xlf" AtomUILanguageSourceKind="StaticLanguagePack" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls.I18n.PtBR" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="SearchEdit/pt-BR.xlf" AtomUILanguageSourceFingerprint="82f00f7b7a5457c3ab2226aa48c2edd2248f5320420d280f1bafbb595d27e772" />
+     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/TimePicker/pt-BR.xlf" AtomUILanguageSourceKind="StaticLanguagePack" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls.I18n.PtBR" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="TimePicker/pt-BR.xlf" AtomUILanguageSourceFingerprint="40867da54583e12676184a7d9521516e20db6b34c7a031f0e3837e22006356d3" />
```

### `AtomUI.Desktop.Controls.I18n.PtBR/contentFiles/any/any/AtomUI.LanguagePack.xml`

```diff
+   <catalog moduleId="AtomUI.Desktop.Controls" catalogId="AtomUI.Desktop.Controls.Localization.ButtonSpinnerLangResourceKind" path="ButtonSpinner/pt-BR.xlf" sourceFingerprint="fc4e5f091b15f0c397ea4c9ce095b334c8e49b7acbaa6b6545dc89043445dd4f" />
-   <catalog moduleId="AtomUI.Desktop.Controls" catalogId="AtomUI.Desktop.Controls.Localization.DatePickerLangResourceKind" path="DatePicker/pt-BR.xlf" sourceFingerprint="c9e0a2dd32f31362434bb8b7c37a504025da14387dd35b0daad8931a78738f36" />
+   <catalog moduleId="AtomUI.Desktop.Controls" catalogId="AtomUI.Desktop.Controls.Localization.DatePickerLangResourceKind" path="DatePicker/pt-BR.xlf" sourceFingerprint="c8aac196e457ca2bc7d7c82636d494ad8f9c693dffea3d08976d56d9d9b532b0" />
-   <catalog moduleId="AtomUI.Desktop.Controls" catalogId="AtomUI.Desktop.Controls.Localization.TimePickerLangResourceKind" path="TimePicker/pt-BR.xlf" sourceFingerprint="57b4440b24a334b2db70af2fcbe71727a87e5d216f74d0c59e19f4e3246288fa" />
+   <catalog moduleId="AtomUI.Desktop.Controls" catalogId="AtomUI.Desktop.Controls.Localization.SearchEditLangResourceKind" path="SearchEdit/pt-BR.xlf" sourceFingerprint="82f00f7b7a5457c3ab2226aa48c2edd2248f5320420d280f1bafbb595d27e772" />
+   <catalog moduleId="AtomUI.Desktop.Controls" catalogId="AtomUI.Desktop.Controls.Localization.TimePickerLangResourceKind" path="TimePicker/pt-BR.xlf" sourceFingerprint="40867da54583e12676184a7d9521516e20db6b34c7a031f0e3837e22006356d3" />
```

### `AtomUI.Desktop.Controls/buildTransitive/AtomUI.Desktop.Controls.props`

```diff
+     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/ButtonSpinner/Localization/en-US.xlf" AtomUILanguageSourceKind="ModuleBuiltIn" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="ButtonSpinner/Localization/en-US.xlf" AtomUILanguageSourceFingerprint="fc4e5f091b15f0c397ea4c9ce095b334c8e49b7acbaa6b6545dc89043445dd4f" />
-     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/DatePicker/Localization/en-US.xlf" AtomUILanguageSourceKind="ModuleBuiltIn" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="DatePicker/Localization/en-US.xlf" AtomUILanguageSourceFingerprint="c9e0a2dd32f31362434bb8b7c37a504025da14387dd35b0daad8931a78738f36" />
+     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/DatePicker/Localization/en-US.xlf" AtomUILanguageSourceKind="ModuleBuiltIn" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="DatePicker/Localization/en-US.xlf" AtomUILanguageSourceFingerprint="c8aac196e457ca2bc7d7c82636d494ad8f9c693dffea3d08976d56d9d9b532b0" />
-     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/TimePicker/Localization/en-US.xlf" AtomUILanguageSourceKind="ModuleBuiltIn" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="TimePicker/Localization/en-US.xlf" AtomUILanguageSourceFingerprint="57b4440b24a334b2db70af2fcbe71727a87e5d216f74d0c59e19f4e3246288fa" />
+     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/Input/Localization/en-US.xlf" AtomUILanguageSourceKind="ModuleBuiltIn" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="Input/Localization/en-US.xlf" AtomUILanguageSourceFingerprint="82f00f7b7a5457c3ab2226aa48c2edd2248f5320420d280f1bafbb595d27e772" />
+     <AtomUILanguage Include="$(MSBuildThisFileDirectory)../contentFiles/any/any/TimePicker/Localization/en-US.xlf" AtomUILanguageSourceKind="ModuleBuiltIn" AtomUILanguageSourceIdentity="AtomUI.Desktop.Controls" AtomUILanguageModuleId="AtomUI.Desktop.Controls" AtomUILanguageContractValidation="Verified" AtomUILanguagePackagePath="TimePicker/Localization/en-US.xlf" AtomUILanguageSourceFingerprint="40867da54583e12676184a7d9521516e20db6b34c7a031f0e3837e22006356d3" />
```

### `AtomUI.Native/buildTransitive/AtomUI.Native.targets`

```diff
-                                                       '%(RuntimeCopyLocalItems.NuGetPackageVersion)' == '12.2.1'" />
+                                                       ('%(RuntimeCopyLocalItems.NuGetPackageVersion)' == '12.2.1' or
+                                                        '%(RuntimeCopyLocalItems.NuGetPackageVersion)' == '12.2.2')" />
```

### `AtomUI.Toolkits.GalleryBase`

- `buildTransitive/AtomUI.CompiledThemes.targets`
- `buildTransitive/AtomUI.Generator.props`
- `buildTransitive/AtomUI.Generator.targets`
- `buildTransitive/AtomUI.Localization.props`
- `buildTransitive/AtomUI.Localization.targets`
- `buildTransitive/AtomUI.Registration.Bridge.targets`
- `buildTransitive/AtomUI.Registration.Framework.targets`
- `buildTransitive/AtomUI.Registration.Native8.targets`
- `buildTransitive/AtomUI.Registration.Net8.Host.targets`
- `buildTransitive/AtomUI.Registration.Net8.Transforms.targets`
- `buildTransitive/AtomUI.Registration.Net8.targets`
- `buildTransitive/AtomUI.Registration.targets`
- `buildTransitive/AtomUI.ThemeAssets.targets`
- `buildTransitive/AtomUI.Toolchain.Tasks.targets`
- `buildTransitive/AtomUI.Toolkits.GalleryBase.props`
- `buildTransitive/AtomUI.Toolkits.GalleryBase.targets`
- `contentFiles/any/any/Localization/GalleryShowCaseHeaderLang/en-US.xlf`
- `contentFiles/any/any/Localization/SemanticPartPreviewLang/en-US.xlf`

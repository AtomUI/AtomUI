# Binary compatibility · 二进制兼容性

[API index · 变更索引](overview.md)

The .NET SDK compared the 33 continuing packages with 6.3.5. Seven reported 4,890 diagnostics across .NET 8, 10 and 11. Grouping by package, rule and symbol gives 1,630 distinct findings. One API can affect several accessors or rules. Upgrading requires migration and a rebuild.

使用 .NET SDK 按 6.3.5 逐包对照 33 个延续发布的包，7 个包在三个目标框架上共报告 4,890 条兼容性诊断。按包、规则和符号合并后有 1,630 项。一个属性可能分别涉及读写访问器，单项 API 也可能触发多条规则。升级需要迁移并重新编译。

This comparison covers binary compatibility of the library assemblies. The [full declaration index](overview.md) also covers additions, tools, theme keys and the retired GalleryBase package.

本表聚焦运行库的二进制兼容性。[完整声明索引](overview.md) 另含新增 API、构建工具、主题资源键和退出发版的 GalleryBase 包。

| Package · 包 | Unique · 去重后 | Total · 原始数 |
|---|---:|---:|
| `AtomUI.Controls` | 268 | 804 |
| `AtomUI.Controls.Shared` | 11 | 33 |
| `AtomUI.Core` | 29 | 87 |
| `AtomUI.Desktop.Controls` | 1197 | 3591 |
| `AtomUI.Desktop.Controls.ColorPicker` | 29 | 87 |
| `AtomUI.Desktop.Controls.DataGrid` | 95 | 285 |
| `AtomUI.Desktop.Controls.Themes.Shadcn` | 1 | 3 |

## Rules · 规则

| Rule · 规则 | Impact · 影响 | Unique · 去重后 |
|---|---|---:|
| [`CP0001`](#cp0001) | Removed or moved type · 类型已移除或迁移 | 150 |
| [`CP0002`](#cp0002) | Missing member or signature · 原成员或签名不再可用 | 1247 |
| [`CP0005`](#cp0005) | New abstract member · 抽象类新增必需成员 | 1 |
| [`CP0006`](#cp0006) | New interface member · 接口新增成员 | 21 |
| [`CP0007`](#cp0007) | Base type change · 原基类关系已移除 | 6 |
| [`CP0008`](#cp0008) | Interface no longer implemented · 类型不再实现原接口 | 5 |
| [`CP0009`](#cp0009) | Derivation restricted · 外部继承受限 | 7 |
| [`CP0011`](#cp0011) | Enum numeric value change · 枚举数值变化 | 173 |
| [`CP0012`](#cp0012) | Overriding restricted · 不再支持重写 | 2 |
| [`CP0019`](#cp0019) | Reduced visibility · 可访问性收窄 | 18 |

<a id="cp0001"></a>

## CP0001 · Removed or moved type · 类型已移除或迁移

Update the type reference and AXAML namespace. Regenerate compiler-owned types.

更新类型引用及 AXAML 命名空间，重新运行相关生成器。

[Types · 受影响类型](types.md)

<a id="cp0002"></a>

## CP0002 · Missing member or signature · 原成员或签名不再可用

Check both accessors and overloads. Update callers and recompile.

按新签名核对访问器和重载，修改调用并重编译。

- [`AtomUI.Controls`](members-controls.md) · 234
- [`AtomUI.Controls.Shared`](members-controls-shared.md) · 7
- [`AtomUI.Core`](members-core.md) · 20
- [`AtomUI.Desktop.Controls · 1–350 / 931`](members-desktop-controls-1.md) · 350
- [`AtomUI.Desktop.Controls · 351–700 / 931`](members-desktop-controls-2.md) · 350
- [`AtomUI.Desktop.Controls · 701–931 / 931`](members-desktop-controls-3.md) · 231
- [`AtomUI.Desktop.Controls.ColorPicker`](members-desktop-controls-colorpicker.md) · 18
- [`AtomUI.Desktop.Controls.DataGrid`](members-desktop-controls-datagrid.md) · 37

<a id="cp0005"></a>

## CP0005 · New abstract member · 抽象类新增必需成员

Implement the new member in derived controls.

派生控件需要实现新成员。

### `AtomUI.Desktop.Controls`

```text
bool AtomUI.Desktop.Controls.Primitives.InfoPickerInput.HasValueToClear()
```

<a id="cp0006"></a>

## CP0006 · New interface member · 接口新增成员

Complete the interface implementation in models, adapters and controls.

为模型、适配器和控件补齐接口实现。

### `AtomUI.Controls`

```text
bool AtomUI.Controls.IImageLoadControl.IsImageLoadFailed
bool AtomUI.Controls.IImageLoadControl.IsImageLoaded
bool AtomUI.Controls.IImageLoadControl.IsImageLoading
void AtomUI.Desktop.Controls.ICascaderOption.SetParentNode(AtomUI.Desktop.Controls.ICascaderOption?)
```

### `AtomUI.Controls.Shared`

```text
bool AtomUI.Controls.IInteractionEffectAwareControl.IsVisualFeedbackEnabled
```

### `AtomUI.Core`

```text
AtomUI.Theme.ThemeSelectionResult AtomUI.Theme.IThemeManager.ResolveSelection(AtomUI.Theme.ThemeSelection, AtomUI.Theme.ThemeAppearance?)
```

### `AtomUI.Desktop.Controls`

```text
System.EventHandler<AtomUI.Desktop.Controls.Primitives.CandidateEventArgs>? AtomUI.Desktop.Controls.Primitives.ICandidateList.Canceled
System.EventHandler<AtomUI.Desktop.Controls.Primitives.CandidateEventArgs>? AtomUI.Desktop.Controls.Primitives.ICandidateList.Committed
bool AtomUI.Desktop.Controls.Primitives.ICandidateList.TrySetActiveIndex(int)
bool AtomUI.Desktop.Controls.Primitives.ICandidateList.TrySetActiveItem(object)
int AtomUI.Desktop.Controls.Primitives.ICandidateList.ActiveIndex
object? AtomUI.Desktop.Controls.Primitives.ICandidateList.ActiveItem
void AtomUI.Desktop.Controls.IDialog.AcceptWithResult<T>(T)
void AtomUI.Desktop.Controls.IDialog.RejectWithResult<T>(T)
void AtomUI.Desktop.Controls.IListViewSelection.Toggle(int)
void AtomUI.Desktop.Controls.IMessageManager.Close(AtomUI.Desktop.Controls.IMessage)
void AtomUI.Desktop.Controls.INavNode.SetParentNode(AtomUI.Desktop.Controls.INavNode?)
void AtomUI.Desktop.Controls.INotificationManager.Close(AtomUI.Desktop.Controls.INotification)
void AtomUI.Desktop.Controls.ITourAction.NotifyDetached()
void AtomUI.Desktop.Controls.ITreeItemNode.SetParentNode(AtomUI.Desktop.Controls.ITreeItemNode?)
void AtomUI.Desktop.Controls.Primitives.ICandidateList.ProcessKeyDown(Avalonia.Input.KeyEventArgs)
```

<a id="cp0007"></a>

## CP0007 · Base type change · 原基类关系已移除

Replace inherited calls and conversions that depend on the previous base type.

调整依赖原基类的调用和转换。

### `AtomUI.Controls`

```text
AtomUI.Controls.Commons.AbstractOptionButton → Avalonia.Controls.RadioButton
AtomUI.Controls.FormAssertValidator → AtomUI.Controls.AbstractFormValidator
AtomUI.Controls.ToggleSwitchContentPanel → Avalonia.Controls.Canvas
```

### `AtomUI.Core`

```text
AtomUI.Theme.Resources.SharedTokenResourceExtension → AtomUI.Theme.Resources.TokenResourceExtension<AtomUI.Theme.Resources.SharedTokenKind>
```

### `AtomUI.Desktop.Controls`

```text
AtomUI.Desktop.Controls.SelectableTextBlock → AtomUI.Desktop.Controls.TextBlock
AtomUI.Desktop.Controls.SliderTrack → Avalonia.Controls.Primitives.TemplatedControl
```

<a id="cp0008"></a>

## CP0008 · Interface no longer implemented · 类型不再实现原接口

Review casts, generic constraints and interface-based templates.

检查类型转换、泛型约束和按接口匹配的模板。

### `AtomUI.Controls`

```text
AtomUI.Controls.ToggleSwitchContentPanel → Avalonia.Input.INavigableContainer
```

### `AtomUI.Desktop.Controls`

```text
AtomUI.Desktop.Controls.Message → System.ComponentModel.INotifyPropertyChanged
AtomUI.Desktop.Controls.Notification → System.ComponentModel.INotifyPropertyChanged
AtomUI.Desktop.Controls.TreeItemNode → System.IEquatable<AtomUI.Desktop.Controls.TreeItemNode>
AtomUI.Desktop.Controls.TreeViewFlyoutPresenter → AtomUI.Controls.IShadowMaskInfoProvider
```

<a id="cp0009"></a>

## CP0009 · Derivation restricted · 外部继承受限

Use a supported concrete base or composition where the type is sealed or lacks an accessible constructor.

类型已密封或不再有可访问构造函数，请改用支持的具体基类或组合方式。

### `AtomUI.Controls`

```text
AtomUI.Controls.Commons.AbstractBackTopFloatButton
AtomUI.Controls.Commons.AbstractCircleProgress
AtomUI.Controls.Commons.AbstractCountBadge
AtomUI.Controls.Commons.AbstractDotBadge
AtomUI.Controls.Commons.AbstractFloatButton
AtomUI.Controls.Commons.AbstractRibbonBadge
```

### `AtomUI.Desktop.Controls`

```text
AtomUI.Desktop.Controls.MentionOptionClickedEventArgs
```

<a id="cp0011"></a>

## CP0011 · Enum numeric value change · 枚举数值变化

Migrate stored numbers by name before loading them with the new version. Rebuild callers that inline constants.

按名称迁移持久化的数值，重编译内联了常量的调用方。

[Numeric values · 数值对照](enum-values.md)

<a id="cp0012"></a>

## CP0012 · Overriding restricted · 不再支持重写

Remove the override and review the current extension points.

移除原重写并核对新版本的扩展点。

### `AtomUI.Controls`

```text
AtomUI.Controls.AbstractCollapse.CreateCollapseItem()
```

### `AtomUI.Desktop.Controls`

```text
AtomUI.Desktop.Controls.Primitives.InfoPickerInput.ConfigureIsClearButtonVisible()
```

<a id="cp0019"></a>

## CP0019 · Reduced visibility · 可访问性收窄

Call protected constructors only through derived types.

通过派生类访问受保护的构造函数。

### `AtomUI.Controls`

```text
AtomUI.Controls.Commons.AbstractOptionButton.AbstractOptionButton()   Public → Protected
AtomUI.Controls.Commons.AbstractProgressBar.AbstractProgressBar()   Public → Protected
AtomUI.Controls.Commons.AbstractSegmented.AbstractSegmented()   Public → Protected
AtomUI.Controls.Commons.AbstractTimeline.AbstractTimeline()   Public → Protected
```

### `AtomUI.Controls.Shared`

```text
AtomUI.Controls.Data.AbstractListGroupDescription.AbstractListGroupDescription()   Public → Protected
AtomUI.Controls.Utils.StringAbstractContainsFilter.StringAbstractContainsFilter(AtomUI.Controls.Utils.ValueFilterMode)   Public → Protected
```

### `AtomUI.Core`

```text
AtomUI.Controls.IconProvider<TIconKind>.IconProvider()   Public → Protected
AtomUI.Controls.IconProvider<TIconKind>.IconProvider(TIconKind)   Public → Protected
AtomUI.Theme.Resources.BaseControlTheme.BaseControlTheme()   Public → Protected
AtomUI.Theme.Resources.BaseControlTheme.BaseControlTheme(System.Type)   Public → Protected
AtomUI.Theme.Resources.TokenResourceExtension<TTokenKind>.TokenResourceExtension()   Public → Protected
AtomUI.Theme.Resources.TokenResourceExtension<TTokenKind>.TokenResourceExtension(TTokenKind)   Public → Protected
```

### `AtomUI.Desktop.Controls`

```text
AtomUI.Desktop.Controls.AbstractAutoComplete.AbstractAutoComplete()   Public → Protected
AtomUI.Desktop.Controls.AbstractStatistic.AbstractStatistic()   Public → Protected
AtomUI.Desktop.Controls.BaseTabStrip.BaseTabStrip()   Public → Protected
AtomUI.Desktop.Controls.Primitives.InfoPickerInput.InfoPickerInput()   Public → Protected
```

### `AtomUI.Desktop.Controls.ColorPicker`

```text
AtomUI.Desktop.Controls.AbstractColorPicker.AbstractColorPicker()   Public → Protected
AtomUI.Desktop.Controls.AbstractColorPickerView.AbstractColorPickerView()   Public → Protected
```

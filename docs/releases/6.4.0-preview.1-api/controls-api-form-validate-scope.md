# `AtomUI.Controls.dll` · API · FormValidateScope – ToggleSwitchContentPanel

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Controls.FormValidateScope`

```diff
+ public enum AtomUI.Controls.FormValidateScope : int
+ All = 1
+ VisibleOnly = 0
+ public FormValidateScope()
```

## `AtomUI.Controls.GridColFlex`

```diff
+ public static AtomUI.Controls.GridColFlex FromPixels(double pixels)
```

## `AtomUI.Desktop.Controls.ICascaderOption`

```diff
+ void SetParentNode(AtomUI.Desktop.Controls.ICascaderOption? parentNode)
- void UpdateParentNode(AtomUI.Desktop.Controls.ICascaderOption? parentNode)
```

## `AtomUI.Controls.ICollapseItemData`

```diff
+ public interface AtomUI.Controls.ICollapseItemData
+ object? Header { get; }
+ bool IsEnabled { get; }
+ bool IsExpandIconVisible { get; }
+ bool IsSelected { get; }
```

## `AtomUI.Desktop.Controls.ICollapseItemData`

```diff
- public interface AtomUI.Desktop.Controls.ICollapseItemData
- object? Header { get; }
- bool IsEnabled { get; }
- bool IsSelected { get; }
- bool IsShowExpandIcon { get; }
```

## `AtomUI.Controls.IconTemplatePresenter`

```diff
- public static readonly Avalonia.StyledProperty<AtomUI.Controls.IconTemplate?> IconTemplateProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Controls.IIconTemplate?> IconTemplateProperty
- [Avalonia.Metadata.ContentAttribute] public AtomUI.Controls.IconTemplate? IconTemplate { get; set; }
+ [Avalonia.Metadata.ContentAttribute] public AtomUI.Controls.IIconTemplate? IconTemplate { get; set; }
```

## `AtomUI.Controls.IFormValidator`

```diff
- bool WarningOnly { get; }
```

## `AtomUI.Controls.IImageLoadControl`

```diff
- bool IsFailed { get; }
+ bool IsImageLoadFailed { get; }
+ bool IsImageLoaded { get; }
+ bool IsImageLoading { get; }
- bool IsLoaded { get; }
- bool IsLoading { get; }
```

## `AtomUI.Desktop.Controls.ImagePreviewItem`

```diff
- public sealed record AtomUI.Desktop.Controls.ImagePreviewItem : System.IEquatable<AtomUI.Desktop.Controls.ImagePreviewItem>
- public AtomUI.Controls.ImageSource? FallbackSource { get; init; }
- public AtomUI.Controls.ImageRequestOptions? RequestOptions { get; init; }
- public AtomUI.Controls.ImageSource Source { get; init; }
- public object? Tag { get; init; }
- public AtomUI.Controls.ImageSource? ThumbnailSource { get; init; }
- public string? Title { get; init; }
- public ImagePreviewItem(AtomUI.Controls.ImageSource source)
- public bool Equals(AtomUI.Desktop.Controls.ImagePreviewItem? other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- public override string ToString()
- public static bool operator ==(AtomUI.Desktop.Controls.ImagePreviewItem? left, AtomUI.Desktop.Controls.ImagePreviewItem? right)
- public static bool operator !=(AtomUI.Desktop.Controls.ImagePreviewItem? left, AtomUI.Desktop.Controls.ImagePreviewItem? right)
- public AtomUI.Desktop.Controls.ImagePreviewItem <Clone>$()
```

## `AtomUI.Desktop.Controls.ImageSwitchMode`

```diff
- public enum AtomUI.Desktop.Controls.ImageSwitchMode : int
- Immediate = 0
- WaitForLoaded = 1
- public ImageSwitchMode()
```

## `AtomUI.Controls.OptionButtonData`

```diff
- public class AtomUI.Controls.OptionButtonData : AtomUI.Controls.IHeadered, AtomUI.Controls.IOptionButtonData
+ public class AtomUI.Controls.OptionButtonData : AtomUI.Controls.IHeadered
```

## `AtomUI.Controls.OptionButtonGroupChrome`

```diff
+ protected override void OnUnloaded(Avalonia.Interactivity.RoutedEventArgs e)
```

## `AtomUI.Controls.OptionButtonPointerEventArgs`

```diff
- public class AtomUI.Controls.OptionButtonPointerEventArgs : System.EventArgs
- public AtomUI.Controls.Commons.AbstractOptionButton? Button { get; }
- public bool IsHovering { get; set; }
- public bool IsPressed { get; set; }
- public OptionButtonPointerEventArgs(AtomUI.Controls.Commons.AbstractOptionButton button)
```

## `AtomUI.Controls.OptionButtonPosition`

```diff
+ public enum AtomUI.Controls.OptionButtonPosition : int
+ First = 1
+ Last = 3
+ Middle = 2
+ Single = 0
+ public OptionButtonPosition()
```

## `AtomUI.Controls.OptionButtonPositionTrait`

```diff
- public enum AtomUI.Controls.OptionButtonPositionTrait : int
- First = 0
- Last = 1
- Middle = 2
- OnlyOne = 3
- public OptionButtonPositionTrait()
```

## `AtomUI.Controls.OptionCheckedChangedEventArgs`

```diff
- public class AtomUI.Controls.OptionCheckedChangedEventArgs : Avalonia.Interactivity.RoutedEventArgs
- public AtomUI.Controls.Commons.AbstractOptionButton CheckedOption { get; }
- public int Index { get; }
- public OptionCheckedChangedEventArgs(Avalonia.Interactivity.RoutedEvent routedEvent, AtomUI.Controls.Commons.AbstractOptionButton option, int index)
```

## `AtomUI.Controls.OptionCheckedEventArgs`

```diff
+ public class AtomUI.Controls.OptionCheckedEventArgs : Avalonia.Interactivity.RoutedEventArgs
+ public int Index { get; }
+ public AtomUI.Controls.Commons.AbstractOptionButton Option { get; }
+ public OptionCheckedEventArgs(Avalonia.Interactivity.RoutedEvent routedEvent, AtomUI.Controls.Commons.AbstractOptionButton option, int index)
```

## `AtomUI.Controls.PaneGrowthRange`

```diff
+ [System.ComponentModel.TypeConverterAttribute(typeof(AtomUI.Controls.PaneGrowthRangeConverter))] public readonly readonly struct AtomUI.Controls.PaneGrowthRange : System.IEquatable<AtomUI.Controls.PaneGrowthRange>
+ public double End { get; }
+ public double Start { get; }
+ public PaneGrowthRange()
+ public PaneGrowthRange(double start, double end)
+ public bool Equals(AtomUI.Controls.PaneGrowthRange other)
+ public override bool Equals(object obj)
+ public override int GetHashCode()
+ public static AtomUI.Controls.PaneGrowthRange Parse(string text)
+ public override string ToString()
+ public static bool TryParse(string? text, out AtomUI.Controls.PaneGrowthRange range)
+ public static bool operator ==(AtomUI.Controls.PaneGrowthRange left, AtomUI.Controls.PaneGrowthRange right)
+ public static bool operator !=(AtomUI.Controls.PaneGrowthRange left, AtomUI.Controls.PaneGrowthRange right)
```

## `AtomUI.Controls.PaneGrowthRangeConverter`

```diff
+ public sealed class AtomUI.Controls.PaneGrowthRangeConverter : System.ComponentModel.TypeConverter
+ public PaneGrowthRangeConverter()
+ public override bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext? context, System.Type sourceType)
+ public override object? ConvertFrom(System.ComponentModel.ITypeDescriptorContext? context, System.Globalization.CultureInfo? culture, object value)
```

## `AtomUI.Controls.Commons.ProgressInfoKind`

```diff
+ public enum AtomUI.Controls.Commons.ProgressInfoKind : int
+ Custom = 4
+ Exception = 3
+ None = 0
+ Percent = 1
+ Success = 2
+ public ProgressInfoKind()
```

## `AtomUI.Controls.RateValueChangedEventArgs`

```diff
- public double NewValue { get; set; }
+ public double? NewValue { get; }
- public double OldValue { get; }
+ public double? OldValue { get; }
- public RateValueChangedEventArgs(double oldValue, double newValue)
+ public RateValueChangedEventArgs(double? oldValue, double? newValue)
```

## `AtomUI.Controls.Primitives.ScopeAwareAdornerLayer`

```diff
- public static readonly Avalonia.AttachedProperty<Avalonia.Controls.Control?> AdornedElementProperty
+ public static readonly Avalonia.AttachedProperty<Avalonia.Visual?> AdornedElementProperty
+ protected override void ChildrenChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
```

## `AtomUI.Controls.Primitives.ScopeAwareOverlayLayer`

```diff
- public bool Injecting { get; private set; }
+ public bool IsInjecting { get; private set; }
```

## `AtomUI.Controls.SwitchKnob`

```diff
- public static readonly Avalonia.StyledProperty<bool> IsCheckedStateProperty
+ public static readonly Avalonia.StyledProperty<bool> IsLoadingProperty
- public bool IsCheckedState { get; set; }
+ public bool IsLoading { get; set; }
- public void NotifyStartLoading()
- public void NotifyStopLoading()
```

## `AtomUI.Controls.TextReveal`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsViewportReplayEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> RepeatOnViewportEntryProperty
+ public bool IsViewportReplayEnabled { get; set; }
- public bool RepeatOnViewportEntry { get; set; }
```

## `AtomUI.Controls.ToggleSwitchContentPanel`

```diff
- public sealed class AtomUI.Controls.ToggleSwitchContentPanel : Avalonia.Controls.Canvas
+ public class AtomUI.Controls.ToggleSwitchContentPanel : Avalonia.Controls.Panel
```

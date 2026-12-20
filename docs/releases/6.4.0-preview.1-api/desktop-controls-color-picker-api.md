# `AtomUI.Desktop.Controls.ColorPicker.dll` · API

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.AbstractColorPicker`

```diff
+ public static readonly Avalonia.StyledProperty<bool> IsClearButtonEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsClearEnabledProperty
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.PopupHostMode> PopupHostModeProperty
- public static readonly Avalonia.StyledProperty<bool> ShouldUseOverlayPopupProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.ColorSpectrumComponents> SpectrumAxesProperty
+ public bool IsClearButtonEnabled { get; set; }
- public bool IsClearEnabled { get; set; }
+ public AtomUI.Desktop.Controls.PopupHostMode PopupHostMode { get; set; }
- public bool ShouldUseOverlayPopup { get; set; }
+ public Avalonia.Controls.ColorSpectrumComponents SpectrumAxes { get; set; }
- public AbstractColorPicker()
+ protected AbstractColorPicker()
```

## `AtomUI.Desktop.Controls.AbstractColorPickerView`

```diff
- public static readonly Avalonia.StyledProperty<Avalonia.Controls.ColorSpectrumComponents> ColorSpectrumComponentsProperty
- private protected bool IgnorePropertyChanged
+ public static readonly Avalonia.StyledProperty<bool> IsClearButtonEnabledProperty
- public static readonly Avalonia.StyledProperty<bool> IsClearEnabledProperty
+ public static readonly Avalonia.StyledProperty<Avalonia.Controls.ColorSpectrumComponents> SpectrumAxesProperty
- public Avalonia.Controls.ColorSpectrumComponents ColorSpectrumComponents { get; set; }
+ public bool IsClearButtonEnabled { get; set; }
- public bool IsClearEnabled { get; set; }
+ public Avalonia.Controls.ColorSpectrumComponents SpectrumAxes { get; set; }
- public AbstractColorPickerView()
+ protected AbstractColorPickerView()
```

## `AtomUI.Desktop.Controls.AbstractColorPickerViewToken`

```diff
+ public double EditorSpacing { get; set; }
```

## `AtomUI.Desktop.Controls.ColorPicker`

```diff
- public static readonly Avalonia.AttachedProperty<System.Func<Avalonia.Media.Color, AtomUI.Desktop.Controls.ColorFormat, string>?> ColorTextFormatterProperty
+ public static readonly Avalonia.StyledProperty<System.Func<Avalonia.Media.Color, AtomUI.Desktop.Controls.ColorFormat, string>?> TextFormatterProperty
+ public System.Func<Avalonia.Media.Color, AtomUI.Desktop.Controls.ColorFormat, string>? TextFormatter { get; set; }
- public static System.Func<Avalonia.Media.Color, AtomUI.Desktop.Controls.ColorFormat, string>? GetColorTextFormatter(AtomUI.Desktop.Controls.ColorPicker colorPicker)
- protected override void NotifyPickerPresenterCreated(Avalonia.Controls.Control pickerPresenter)
+ protected override void OnInitialized()
- protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
- public static void SetColorTextFormatter(AtomUI.Desktop.Controls.ColorPicker colorPicker, System.Func<Avalonia.Media.Color, AtomUI.Desktop.Controls.ColorFormat, string> formatter)
+ protected override void UpdateDataValidation(Avalonia.AvaloniaProperty property, Avalonia.Data.BindingValueType state, System.Exception? error)
```

## `AtomUI.Generated.AtomUIDesktopControlsColorPicker.ControlPackageGroup_15F545CA91E48925`

```diff
+ [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public sealed class AtomUI.Generated.AtomUIDesktopControlsColorPicker.ControlPackageGroup_15F545CA91E48925
```

## `AtomUI.Generated.AtomUIDesktopControlsColorPicker.ControlPackageGroup_D251CF8CBD911823`

```diff
- [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public sealed class AtomUI.Generated.AtomUIDesktopControlsColorPicker.ControlPackageGroup_D251CF8CBD911823
```

## `AtomUI.Desktop.Controls.GradientColorPicker`

```diff
- public static readonly Avalonia.AttachedProperty<System.Action<Avalonia.Media.LinearGradientBrush?, AtomUI.Desktop.Controls.ColorFormat, Avalonia.Controls.Controls>?> ColorTextFormatterProperty
+ public static readonly Avalonia.StyledProperty<System.Func<Avalonia.Media.LinearGradientBrush, AtomUI.Desktop.Controls.ColorFormat, string>?> TextFormatterProperty
+ public System.Func<Avalonia.Media.LinearGradientBrush, AtomUI.Desktop.Controls.ColorFormat, string>? TextFormatter { get; set; }
- public static System.Action<Avalonia.Media.LinearGradientBrush?, AtomUI.Desktop.Controls.ColorFormat, Avalonia.Controls.Controls>? GetColorTextFormatter(AtomUI.Desktop.Controls.GradientColorPicker colorPicker)
- protected override void NotifyPickerPresenterCreated(Avalonia.Controls.Control pickerPresenter)
+ protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
+ protected override void OnInitialized()
- public static void SetPresetColor(AtomUI.Desktop.Controls.GradientColorPicker colorPicker, System.Func<Avalonia.Media.LinearGradientBrush?, AtomUI.Desktop.Controls.ColorFormat, Avalonia.Controls.Controls> formatter)
+ protected override void UpdateDataValidation(Avalonia.AvaloniaProperty property, Avalonia.Data.BindingValueType state, System.Exception? error)
```

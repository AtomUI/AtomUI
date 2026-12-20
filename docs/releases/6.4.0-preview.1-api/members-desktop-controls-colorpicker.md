# AtomUI.Desktop.Controls.ColorPicker · CP0002

[Binary compatibility · 二进制兼容性](compatibility.md#cp0002) · [API index · 变更索引](overview.md)

6.3.5 signatures to migrate · 需要迁移的旧签名

```text
bool AtomUI.Desktop.Controls.AbstractColorPicker.IsClearEnabled.get
void AtomUI.Desktop.Controls.AbstractColorPicker.IsClearEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractColorPicker.IsClearEnabledProperty
bool AtomUI.Desktop.Controls.AbstractColorPicker.ShouldUseOverlayPopup.get
void AtomUI.Desktop.Controls.AbstractColorPicker.ShouldUseOverlayPopup.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractColorPicker.ShouldUseOverlayPopupProperty
Avalonia.Controls.ColorSpectrumComponents AtomUI.Desktop.Controls.AbstractColorPickerView.ColorSpectrumComponents.get
void AtomUI.Desktop.Controls.AbstractColorPickerView.ColorSpectrumComponents.set
Avalonia.StyledProperty<Avalonia.Controls.ColorSpectrumComponents> AtomUI.Desktop.Controls.AbstractColorPickerView.ColorSpectrumComponentsProperty
bool AtomUI.Desktop.Controls.AbstractColorPickerView.IsClearEnabled.get
void AtomUI.Desktop.Controls.AbstractColorPickerView.IsClearEnabled.set
Avalonia.StyledProperty<bool> AtomUI.Desktop.Controls.AbstractColorPickerView.IsClearEnabledProperty
Avalonia.AttachedProperty<System.Func<Avalonia.Media.Color, AtomUI.Desktop.Controls.ColorFormat, string>?> AtomUI.Desktop.Controls.ColorPicker.ColorTextFormatterProperty
System.Func<Avalonia.Media.Color, AtomUI.Desktop.Controls.ColorFormat, string>? AtomUI.Desktop.Controls.ColorPicker.GetColorTextFormatter(AtomUI.Desktop.Controls.ColorPicker)
void AtomUI.Desktop.Controls.ColorPicker.SetColorTextFormatter(AtomUI.Desktop.Controls.ColorPicker, System.Func<Avalonia.Media.Color, AtomUI.Desktop.Controls.ColorFormat, string>)
Avalonia.AttachedProperty<System.Action<Avalonia.Media.LinearGradientBrush?, AtomUI.Desktop.Controls.ColorFormat, Avalonia.Controls.Controls>?> AtomUI.Desktop.Controls.GradientColorPicker.ColorTextFormatterProperty
System.Action<Avalonia.Media.LinearGradientBrush?, AtomUI.Desktop.Controls.ColorFormat, Avalonia.Controls.Controls>? AtomUI.Desktop.Controls.GradientColorPicker.GetColorTextFormatter(AtomUI.Desktop.Controls.GradientColorPicker)
void AtomUI.Desktop.Controls.GradientColorPicker.SetPresetColor(AtomUI.Desktop.Controls.GradientColorPicker, System.Func<Avalonia.Media.LinearGradientBrush?, AtomUI.Desktop.Controls.ColorFormat, Avalonia.Controls.Controls>)
```

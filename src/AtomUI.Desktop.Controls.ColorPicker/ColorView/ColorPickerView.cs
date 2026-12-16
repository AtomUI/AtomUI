using Avalonia;
using Avalonia.Data;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Editor surface of a single color, exposed through <see cref="Value" />. <c>ColorPicker</c> creates it as its
/// presenter, and it can also be placed directly, without that control.
/// </summary>
public class ColorPickerView : AbstractColorPickerView
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
#pragma warning disable ATOMUIGEN044 // Color-model data endpoints/default values, independent of theme chrome.
    public static readonly StyledProperty<Color> ValueProperty =
        AvaloniaProperty.Register<ColorPickerView, Color>(nameof(Value),
            Colors.White,
            defaultBindingMode: BindingMode.TwoWay,
            coerce: CoerceColor);
#pragma warning restore ATOMUIGEN044

    /// <summary>
    /// The current color. Defaults to white, binds two-way and updates once per distinct RGB or alpha change.
    /// When <see cref="AbstractColorPickerView.IsAlphaEnabled" /> is false, the color is opaque.
    /// </summary>
    public Color Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    #endregion

    #region 公共事件定义
    /// <summary>
    /// Raised after the editor or the binding changes the effective value.
    /// </summary>
    public event EventHandler<ColorChangedEventArgs>? ValueChanged;
    #endregion

    #region 内部协作 API

    internal Color? DraftValue { get; private set; }

    internal void ResetDraft(Color? value)
    {
        EndEdit();
#pragma warning disable ATOMUIGEN044 // Color-model data endpoints/default values, independent of theme chrome.
        SetCurrentValue(ValueProperty, value ?? Colors.White);
        SetCurrentValue(HsvValueProperty, (value ?? Colors.White).ToHsv());
#pragma warning restore ATOMUIGEN044
        DraftValue = value == null ? null : Value;
        SetCurrentValue(IsEmptyDraftProperty, IsNeedConfirm && value == null);
        BeginEdit();
    }

    internal override void NotifyInputColorEdited()
    {
        DraftValue = HsvValue.ToRgb();
        SetCurrentValue(IsEmptyDraftProperty, false);
    }

    #endregion

    /// <summary>
    /// Called when the clear block named <c>PART_ClearColor</c> raises <c>ClearRequest</c>. The base call makes
    /// <see cref="AbstractColorPickerView.HsvValue" /> transparent and raises
    /// <see cref="AbstractColorPickerView.ColorValueCleared" />. This override then discards the draft and marks
    /// it empty when a confirmation is required.
    /// </summary>
    protected override void NotifyColorClearRequest()
    {
        base.NotifyColorClearRequest();
        DraftValue = null;
        SetCurrentValue(IsEmptyDraftProperty, IsNeedConfirm);
    }

    /// <summary>
    /// Synchronizes the color and HSV cursor without losing hue when saturation or value reaches zero.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
        {
            if (HsvValue.ToRgb() != Value)
            {
                SetCurrentValue(HsvValueProperty, Value.ToHsv());
            }
            NotifyColorChanged(new ColorChangedEventArgs(change.GetOldValue<Color>(), Value));
        }
        else if (change.Property == HsvValueProperty)
        {
            var color = HsvValue.ToRgb();
            if (Value != color)
            {
                SetCurrentValue(ValueProperty, color);
            }
        }
        else if (change.Property == IsAlphaEnabledProperty)
        {
            CoerceValue(ValueProperty);
        }
        else if (change.Property == IsNeedConfirmProperty)
        {
            SetCurrentValue(IsEmptyDraftProperty, IsNeedConfirm && DraftValue == null);
        }
    }

    /// <summary>
    /// Updates the open draft before reporting a change of the effective color.
    /// </summary>
    protected virtual void NotifyColorChanged(ColorChangedEventArgs e)
    {
        if (IsEditing)
        {
            DraftValue = e.NewColor;
            SetCurrentValue(IsEmptyDraftProperty, e.NewColor == null);
        }
        ValueChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Called after the user picks a color in the palette. It sets <see cref="Value" /> to the picked color and, when
    /// a confirmation is required, also makes that color the draft and marks the draft as not empty.
    /// </summary>
    protected override void NotifyPaletteColorSelected(Color color)
    {
        SetCurrentValue(ValueProperty, color);
        if (IsEditing)
        {
            // Explicit selection forms a draft even when equal to the editor fallback.
            DraftValue = Value;
            SetCurrentValue(IsEmptyDraftProperty, false);
        }
    }
}

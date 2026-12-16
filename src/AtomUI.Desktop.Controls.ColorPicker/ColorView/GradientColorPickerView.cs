using Avalonia;
using Avalonia.Media;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Editor surface of a linear gradient, exposed through <see cref="Value" />. <c>GradientColorPicker</c> creates
/// it as its presenter.
/// </summary>
public class GradientColorPickerView : AbstractColorPickerView
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="DefaultValue" /> property.
    /// </summary>
    public static readonly StyledProperty<LinearGradientBrush?> DefaultValueProperty =
        AvaloniaProperty.Register<GradientColorPickerView, LinearGradientBrush?>(nameof(DefaultValue));

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<LinearGradientBrush?> ValueProperty =
        AvaloniaProperty.Register<GradientColorPickerView, LinearGradientBrush?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Initial brush used when the view initializes without a selection.
    /// </summary>
    public LinearGradientBrush? DefaultValue
    {
        get => GetValue(DefaultValueProperty);
        set => SetValue(DefaultValueProperty, value);
    }

    /// <summary>
    /// The current gradient. Binds two-way and raises <see cref="GradientValueChanged" /> on replacement.
    /// </summary>
    public LinearGradientBrush? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    #endregion

    #region 公共事件定义
    /// <summary>
    /// Raised after <see cref="Value" /> changes, with the previous and the new gradient. When a confirmation is
    /// required, the new gradient has become the draft before the event is raised, and
    /// <see cref="AbstractColorPickerView.IsEmptyDraft" /> is set to whether it is <see langword="null" />.
    /// </summary>
    public event EventHandler<GradientColorChangedEventArgs>? GradientValueChanged;
    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<GradientColorPickerView, int?> ActivatedStopIndexProperty =
        AvaloniaProperty.RegisterDirect<GradientColorPickerView, int?>(
            nameof(ActivatedStopIndex),
            o => o.ActivatedStopIndex,
            (o, v) => o.ActivatedStopIndex = v);

    private int? _activatedStopIndex;

    internal int? ActivatedStopIndex
    {
        get => _activatedStopIndex;
        set => SetAndRaise(ActivatedStopIndexProperty, ref _activatedStopIndex, value);
    }

    #endregion

    #region 内部协作 API

    internal LinearGradientBrush? DraftValue { get; private set; }

    internal void ResetDraft(LinearGradientBrush? value, int? activeIndex = null)
    {
        EndEdit();
        // An empty committed value still needs an editable stop. The editor fallback
        // is a projection only: the nullable draft remains empty until user input.
        var editorValue = CopyGradient(value) ?? new LinearGradientBrush
        {
#pragma warning disable ATOMUIGEN044 // Color-model data endpoints/default values, independent of theme chrome.
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops = new GradientStops { new(Colors.White, 0) }
        };
#pragma warning restore ATOMUIGEN044
        SetCurrentValue(ValueProperty, editorValue);
        var stops = editorValue.GradientStops;
        var index = activeIndex is >= 0 && activeIndex < stops.Count ? activeIndex.Value : 0;
        SetCurrentValue(ActivatedStopIndexProperty, stops.Count > 0 ? index : null);
#pragma warning disable ATOMUIGEN044 // White is the fallback editing cursor for an empty gradient.
        var activeColor = stops.Count > 0 ? stops[index].Color : Colors.White;
#pragma warning restore ATOMUIGEN044
        SetCurrentValue(HsvValueProperty, activeColor.ToHsv());
        DraftValue = value == null ? null : Value;
        SetCurrentValue(IsEmptyDraftProperty, IsNeedConfirm && value == null);
        BeginEdit();
    }

    internal static LinearGradientBrush? CopyGradient(LinearGradientBrush? value)
    {
        if (value == null)
        {
            return null;
        }
        var copy = new LinearGradientBrush
        {
            StartPoint = value.StartPoint,
            EndPoint = value.EndPoint,
            Opacity = value.Opacity,
            SpreadMethod = value.SpreadMethod
        };
        foreach (var stop in value.GradientStops)
        {
            copy.GradientStops.Add(new GradientStop(stop.Color, stop.Offset));
        }
        return copy;
    }

    internal static bool GradientEquals(LinearGradientBrush? left, LinearGradientBrush? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }
        if (left == null || right == null || left.StartPoint != right.StartPoint ||
            left.EndPoint != right.EndPoint || left.Opacity != right.Opacity ||
            left.SpreadMethod != right.SpreadMethod || left.GradientStops.Count != right.GradientStops.Count)
        {
            return false;
        }
        for (var i = 0; i < left.GradientStops.Count; ++i)
        {
            if (left.GradientStops[i].Color != right.GradientStops[i].Color ||
                left.GradientStops[i].Offset != right.GradientStops[i].Offset)
            {
                return false;
            }
        }
        return true;
    }

    internal override void NotifyInputColorEdited()
    {
        DraftValue = Value;
        SetCurrentValue(IsEmptyDraftProperty, false);
    }

    /// <summary>
    /// Called after the user picks a color in the palette. It sets
    /// <see cref="AbstractColorPickerView.HsvValue" /> to the picked color and, when a confirmation is required,
    /// makes the current <see cref="Value" /> the draft and marks the draft as not empty.
    /// </summary>
    #endregion

    /// <summary>
    /// Calls the base member and then, when <see cref="Value" /> is <see langword="null" />, sets <see cref="Value" />
    /// to <see cref="DefaultValue" />.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (Value == null)
        {
            SetCurrentValue(ValueProperty, DefaultValue);
        }
    }

    /// <summary>
    /// Updates the draft and publishes the new gradient after a value change.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsNeedConfirmProperty)
        {
            SetCurrentValue(IsEmptyDraftProperty, IsNeedConfirm && DraftValue == null);
        }
        else if (change.Property == ValueProperty)
        {
            NotifyGradientValueChanged(new GradientColorChangedEventArgs(
                change.GetOldValue<LinearGradientBrush?>(), Value));
        }
    }

    /// <summary>
    /// Reports a gradient change by raising <see cref="GradientValueChanged" />. When a confirmation is required,
    /// the new gradient first becomes the draft and <see cref="AbstractColorPickerView.IsEmptyDraft" /> is set to
    /// whether it is <see langword="null" />. Called when <see cref="Value" /> changes.
    /// </summary>
    protected virtual void NotifyGradientValueChanged(GradientColorChangedEventArgs e)
    {
        if (IsEditing)
        {
            DraftValue = e.NewColor;
            SetCurrentValue(IsEmptyDraftProperty, e.NewColor == null);
        }
        GradientValueChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Called when the clear block named <c>PART_ClearColor</c> raises <c>ClearRequest</c>. It replaces
    /// <see cref="Value" /> with a left-to-right gradient whose only stop is transparent black at offset 0, sets
    /// <see cref="AbstractColorPickerView.HsvValue" /> to a fully transparent color and raises
    /// <see cref="AbstractColorPickerView.ColorValueCleared" />. It then discards the draft and marks the draft empty
    /// when a confirmation is required. The base member is not called.
    /// </summary>
    protected override void NotifyColorClearRequest()
    {
        SetCurrentValue(ValueProperty, new LinearGradientBrush()
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops = new GradientStops()
            {
#pragma warning disable ATOMUIGEN044 // Color-model data endpoints/default values, independent of theme chrome.
                new GradientStop(Color.FromArgb(0,0, 0, 0), 0.0)
            }
        });
#pragma warning restore ATOMUIGEN044
        HsvValue = new HsvColor(0.0, 0, 0, 0);
        InvokeColorValueClearedEvent();
        DraftValue = null;
        SetCurrentValue(IsEmptyDraftProperty, IsNeedConfirm);
    }

    /// <inheritdoc />
    protected override void NotifyPaletteColorSelected(Color color)
    {
        SetCurrentValue(HsvValueProperty, color.ToHsv());
        if (IsEditing)
        {
            NotifyInputColorEdited();
        }
    }
}

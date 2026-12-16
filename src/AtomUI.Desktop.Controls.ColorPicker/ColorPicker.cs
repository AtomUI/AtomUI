using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Color picker that edits a single color. The popup hosts a <see cref="ColorPickerView" />, and the picker
/// itself shows the color in its color indicator and, when <see cref="AbstractColorPicker.IsTextVisible" />
/// is <see langword="true" />, as formatted text. While <see cref="AbstractColorPicker.IsNeedConfirm" /> is
/// <see langword="true" /> (confirm mode below), the popup edits a draft, and only
/// <see cref="CommitConfirmationDraft" /> writes that draft to <see cref="Value" />.
/// </summary>
public partial class ColorPicker : AbstractColorPicker
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="DefaultValue" /> property.
    /// </summary>
    public static readonly StyledProperty<Color?> DefaultValueProperty =
        AvaloniaProperty.Register<ColorPicker, Color?>(nameof(DefaultValue));

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<Color?> ValueProperty =
        AvaloniaProperty.Register<ColorPicker, Color?>(
            nameof(Value),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);

    /// <summary>
    /// Identifies the <see cref="ColorTextFormatter" /> property.
    /// </summary>
    public static readonly StyledProperty<Func<Color, ColorFormat, string>?> ColorTextFormatterProperty =
        AvaloniaProperty.Register<ColorPicker, Func<Color, ColorFormat, string>?>(nameof(ColorTextFormatter));

    /// <summary>
    /// Identifies the <see cref="ValueSyncStrategy" /> property.
    /// </summary>
    public static readonly StyledProperty<ColorPickerValueSyncMode> ValueSyncStrategyProperty =
        AvaloniaProperty.Register<ColorPicker, ColorPickerValueSyncMode>(nameof(ValueSyncStrategy), ColorPickerValueSyncMode.Immediate);

    /// <summary>
    /// Initial selection when <see cref="Value" /> is empty at initialization. Clearing the picker or
    /// applying a new template does not restore this value.
    /// </summary>
    public Color? DefaultValue
    {
        get => GetValue(DefaultValueProperty);
        set => SetValue(DefaultValueProperty, value);
    }

    /// <summary>
    /// The selected color, or <see langword="null" /> for no color, which shows the empty-color indicator and the
    /// empty text. Binds two-way by default. Outside confirm mode the popup writes to it as
    /// <see cref="ValueSyncStrategy" /> decides, and its clear button empties it at once; in confirm mode only a
    /// committed draft is written.
    /// </summary>
    public Color? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Formats each selected color using the current format. The default is <see langword="null" />,
    /// which uses the built-in text. The picker owns the text elements and updates their layout.
    /// </summary>
    public Func<Color, ColorFormat, string>? ColorTextFormatter
    {
        get => GetValue(ColorTextFormatterProperty);
        set => SetValue(ColorTextFormatterProperty, value);
    }

    /// <summary>
    /// Decides when a change made in the popup becomes <see cref="Value" /> outside confirm mode: at once with
    /// <see cref="ColorPickerValueSyncMode.Immediate" />, the default, or once when the popup closes with
    /// <see cref="ColorPickerValueSyncMode.OnCompleted" />. In confirm mode the committed draft decides instead.
    /// The popup's clear button empties <see cref="Value" /> at once, whatever the strategy.
    /// </summary>
    public ColorPickerValueSyncMode ValueSyncStrategy
    {
        get => GetValue(ValueSyncStrategyProperty);
        set => SetValue(ValueSyncStrategyProperty, value);
    }
    #endregion

    #region 公共事件定义
    /// <summary>
    /// Raised after <see cref="Value" /> changes, whatever the source: the popup, a binding, a form item or the
    /// clear action. The arguments carry the previous and the new color.
    /// </summary>
    public event EventHandler<ColorChangedEventArgs>? ValueChanged;
    /// <summary>
    /// Raised with the chosen color once it is committed: when the popup closes outside confirm mode and a
    /// confirmation operation, and when a confirmation draft is committed. It is not raised while
    /// <see cref="Value" /> is <see langword="null" />.
    /// </summary>
    public event EventHandler<ColorSelectedEventArgs>? ValueSelected;
    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<ColorPicker, string?> ColorTextProperty =
        AvaloniaProperty.RegisterDirect<ColorPicker, string?>(
            nameof(ColorText),
            o => o.ColorText,
            (o, v) => o.ColorText = v);

    private string? _colorText;

    internal string? ColorText
    {
        get => _colorText;
        set => SetAndRaise(ColorTextProperty, ref _colorText, value);
    }

    #endregion

    #region 内部协作 API

    internal override void ResetDraft() => Editor?.ResetDraft(Value);

    internal override void CommitConfirmationDraft()
    {
        SetCurrentValue(ValueProperty, Editor?.DraftValue);
        if (Value is { } value)
        {
            ValueSelected?.Invoke(this, new ColorSelectedEventArgs(value));
        }
    }

    #endregion

    private ColorPickerView? Editor => PickerPresenter as ColorPickerView;
    private ColorBlock? _colorIndicator;

    static ColorPicker()
    {
        AffectsMeasure<ColorPicker>(ColorTextFormatterProperty);
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (Value == null && DefaultValue != null)
        {
            SetCurrentValue(ValueProperty, DefaultValue);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
        {
            if (Editor is { IsEditing: true } view && (IsNeedConfirm || view.DraftValue != Value))
            {
                ResetDraft();
            }
            GenerateValueText();
            GenerateColorBlockBackground();
            ValueChanged?.Invoke(this, new ColorChangedEventArgs(change.GetOldValue<Color?>(), change.GetNewValue<Color?>()));
            NotifyFormValueChanged();
        }
        else if (change.Property == ColorTextFormatterProperty)
        {
            GenerateValueText();
        }
        else if (change.Property == ValueSyncStrategyProperty && IsPickerOpen && !IsConfirmationOperationActive)
        {
            ResetDraft();
        }
    }

    /// <inheritdoc />
    protected override void GenerateValueText()
    {
        if (IsTextVisible)
        {
            ColorText = Value is { } color
                ? ColorTextFormatter?.Invoke(color, Format) ?? FormatColor(color, Format)
                : EmptyColorText;
        }
    }

    /// <summary>
    /// Updates the color indicator for <see cref="Value" />: the color becomes its background, or, when
    /// <see cref="Value" /> is <see langword="null" />, the background is transparent and the indicator switches
    /// to empty-color mode.
    /// </summary>
    protected override void GenerateColorBlockBackground()
    {
        _colorIndicator?.SetCurrentValue(ColorBlock.IsEmptyColorModeProperty, Value == null);
        if (Value is { } color)
        {
            SetColorBlockBackgroundColorIfChanged(color);
        }
        else
        {
            SetColorBlockBackgroundBrushIfChanged(Brushes.Transparent);
        }
    }

    /// <inheritdoc />
    protected override void UpdateDataValidation(AvaloniaProperty property, BindingValueType state, Exception? error)
    {
        base.UpdateDataValidation(property, state, error);
        if (property == ValueProperty)
        {
            DataValidationErrors.SetError(this, error);
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _colorIndicator = e.NameScope.Find<ColorBlock>("PART_ColorIndicator");
        GenerateValueText();
        GenerateColorBlockBackground();
    }

    /// <inheritdoc />
    protected override Control CreatePresenter() => new ColorPickerView();

    /// <inheritdoc />
    protected override void NotifyPickerOpened()
    {
        base.NotifyPickerOpened();
        if (Editor is { } view)
        {
            view.ResetDraft(Value);
            view.ValueChanged += HandleViewChanged;
            view.ColorValueCleared += HandleColorCleared;
        }
    }

    /// <inheritdoc />
    protected override void NotifyPickerClosed()
    {
        var view = Editor;
        if (view != null)
        {
            view.EndEdit();
            view.ColorValueCleared -= HandleColorCleared;
            view.ValueChanged -= HandleViewChanged;
        }
        base.NotifyPickerClosed();
        if (view != null && !IsNeedConfirm && !IsConfirmationOperationActive && !IsLifecycleClosing)
        {
            if (ValueSyncStrategy == ColorPickerValueSyncMode.OnCompleted)
            {
                SetCurrentValue(ValueProperty, view.DraftValue);
            }
            if (Value is { } value)
            {
                ValueSelected?.Invoke(this, new ColorSelectedEventArgs(value));
            }
        }
    }

    #region 实现 FormItem 接口
    /// <summary>
    /// Sets <see cref="Value" /> from the value the owning form item provides. A value that is not a
    /// <see cref="Color" />, including <see langword="null" />, empties <see cref="Value" />.
    /// </summary>
    /// <param name="value">
    /// The color supplied by the form item.
    /// </param>
    protected override void NotifySetFormValue(object? value)
    {
        SetCurrentValue(ValueProperty, value as Color?);
    }

    /// <summary>
    /// Returns <see cref="Value" /> as the value reported to the owning form item.
    /// </summary>
    /// <returns>
    /// The selected color, or <see langword="null" /> when none is selected.
    /// </returns>
    protected override object? NotifyGetFormValue()
    {
        return Value;
    }

    /// <summary>
    /// Clears the committed value and any open draft.
    /// </summary>
    protected override void NotifyClearFormValue()
    {
        if (Value == null && IsPickerOpen)
        {
            ResetDraft();
        }
        SetCurrentValue(ValueProperty, null);
    }
    #endregion

    private void HandleViewChanged(object? sender, ColorChangedEventArgs args)
    {
        if (Editor is { IsEditing: true } && !IsNeedConfirm && ValueSyncStrategy == ColorPickerValueSyncMode.Immediate)
        {
            SetCurrentValue(ValueProperty, args.NewColor);
        }
    }

    private void HandleColorCleared(object? sender, EventArgs args)
    {
        if (!IsNeedConfirm)
        {
            SetCurrentValue(ValueProperty, null);
        }
    }
}

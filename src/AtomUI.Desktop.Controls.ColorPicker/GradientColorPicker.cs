using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaTextBlock = Avalonia.Controls.TextBlock;

/// <summary>
/// Color picker that edits a linear gradient. The popup hosts a <see cref="GradientColorPickerView" />, and
/// the picker displays the committed stops from left to right in its color indicator and, when
/// <see cref="AbstractColorPicker.IsTextVisible" /> is <see langword="true" />, as one text run per stop.
/// While <see cref="AbstractColorPicker.IsNeedConfirm" /> is <see langword="true" /> (confirm mode below),
/// the popup edits a draft, and only <see cref="CommitConfirmationDraft" /> writes that draft to
/// <see cref="Value" />.
/// </summary>
public partial class GradientColorPicker : AbstractColorPicker
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="DefaultValue" /> property.
    /// </summary>
    public static readonly StyledProperty<LinearGradientBrush?> DefaultValueProperty =
        GradientColorPickerView.DefaultValueProperty.AddOwner<GradientColorPicker>();

    /// <summary>
    /// Identifies the <see cref="Value" /> property.
    /// </summary>
    public static readonly StyledProperty<LinearGradientBrush?> ValueProperty =
        GradientColorPickerView.ValueProperty.AddOwner<GradientColorPicker>(
            new(defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true));

    /// <summary>
    /// Identifies the <see cref="TextFormatter" /> property.
    /// </summary>
    public static readonly StyledProperty<Func<LinearGradientBrush, ColorFormat, string>?> TextFormatterProperty =
        AvaloniaProperty.Register<GradientColorPicker, Func<LinearGradientBrush, ColorFormat, string>?>(nameof(TextFormatter));

    /// <summary>
    /// Initial selection only when <see cref="Value" /> is unset. An explicit or bound null, clearing the picker or
    /// applying a new template never restores this value.
    /// </summary>
    public LinearGradientBrush? DefaultValue
    {
        get => GetValue(DefaultValueProperty);
        set => SetValue(DefaultValueProperty, value);
    }

    /// <summary>
    /// The selected gradient, or <see langword="null" /> for no color, which shows the empty-color indicator and
    /// the empty text. Binds two-way by default. Outside confirm mode, every change made in the open popup,
    /// including clearing, is written here at once. Confirm mode publishes an independent snapshot.
    /// </summary>
    public LinearGradientBrush? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Formats the entire selected gradient as one label. The default, <see langword="null" />,
    /// shows each stop separately and highlights the active stop while editing.
    /// </summary>
    public Func<LinearGradientBrush, ColorFormat, string>? TextFormatter
    {
        get => GetValue(TextFormatterProperty);
        set => SetValue(TextFormatterProperty, value);
    }

    #endregion

    #region 公共事件定义
    /// <summary>
    /// Raised after <see cref="Value" /> changes, whatever the source: the popup, a binding, a form item or the
    /// clear action. The arguments carry the previous and the new gradient.
    /// </summary>
    public event EventHandler<GradientColorChangedEventArgs>? GradientValueChanged;

    /// <summary>
    /// Raised with the chosen gradient once it is committed: when the popup closes outside confirm mode and a
    /// confirmation operation, and when a confirmation draft is committed. It is not raised while
    /// <see cref="Value" /> is <see langword="null" />.
    /// </summary>
    public event EventHandler<GradientColorSelectedEventArgs>? ValueSelected;
    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<IBrush?> InactiveStopTextColorProperty =
        AvaloniaProperty.Register<GradientColorPicker, IBrush?>(nameof(InactiveStopTextColor));


    internal static readonly DirectProperty<GradientColorPicker, int?> ActivatedStopIndexProperty =
        AvaloniaProperty.RegisterDirect<GradientColorPicker, int?>(
            nameof(ActivatedStopIndex),
            o => o.ActivatedStopIndex,
            (o, v) => o.ActivatedStopIndex = v);

    internal IBrush? InactiveStopTextColor
    {
        get => GetValue(InactiveStopTextColorProperty);
        set => SetValue(InactiveStopTextColorProperty, value);
    }

    private int? _activatedStopIndex;

    internal int? ActivatedStopIndex
    {
        get => _activatedStopIndex;
        set => SetAndRaise(ActivatedStopIndexProperty, ref _activatedStopIndex, value);
    }

    #endregion

    #region 内部协作 API

    internal override void ResetDraft() => Editor?.ResetDraft(Value);

    internal override void CommitConfirmationDraft()
    {
        var draft = Editor?.DraftValue;
        if (!GradientColorPickerView.GradientEquals(Value, draft))
        {
            SetCurrentValue(ValueProperty, GradientColorPickerView.CopyGradient(draft));
        }
        if (Value is { } value)
        {
            ValueSelected?.Invoke(this, new GradientColorSelectedEventArgs(value));
        }
    }

    #endregion

    private GradientColorPickerView? Editor => PickerPresenter as GradientColorPickerView;
    private WrapPanel? _textPanel;
    private int? _latestActivatedStopIndex;
    private LinearGradientBrush? _observedGradient;

    static GradientColorPicker()
    {
        AffectsMeasure<GradientColorPicker>(TextFormatterProperty);
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (!IsSet(ValueProperty) && DefaultValue != null)
        {
            SetCurrentValue(ValueProperty, DefaultValue);
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveGradient(Value);
        GenerateValueText();
        GenerateColorBlockBackground();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        ObserveGradient(null);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty)
        {
            if (this.IsAttachedToVisualTree())
            {
                ObserveGradient(Value);
            }
            if (Editor is { IsEditing: true } view && (IsNeedConfirm || view.DraftValue != Value))
            {
                ResetDraft();
            }
            GenerateValueText();
            GenerateColorBlockBackground();
            GradientValueChanged?.Invoke(this, new GradientColorChangedEventArgs(
                change.GetOldValue<LinearGradientBrush?>(), change.GetNewValue<LinearGradientBrush?>()));
            NotifyFormValueChanged();
        }
        else if (change.Property == TextFormatterProperty)
        {
            GenerateValueText();
        }
        else if (change.Property == ActivatedStopIndexProperty)
        {
            HandleGradientActiveStopChanged(ActivatedStopIndex);
        }
    }

    /// <inheritdoc />
    protected override void GenerateValueText()
    {
        if (_textPanel == null || !IsTextVisible)
        {
            return;
        }

        var value = Value;
        var stops = value?.GradientStops;
        var formatter = TextFormatter;
        var count = formatter != null ? 1 : Math.Max(1, stops?.Count ?? 0);
        var children = _textPanel.Children;
        while (children.Count > count)
        {
            children.RemoveAt(children.Count - 1);
        }
        for (var i = 0; i < count; i++)
        {
            if (i == children.Count)
            {
                children.Add(new AvaloniaTextBlock());
            }
            var text = (AvaloniaTextBlock)children[i];
            if (value == null || stops is not { Count: > 0 })
            {
                text.Text = EmptyColorText;
                continue;
            }
            if (formatter != null)
            {
                text.Text = formatter(value, Format);
                continue;
            }

            var stop = stops[i];
            var label = $"{FormatColor(stop.Color, Format)} {stop.Offset * 100:0}%";
            text.Text = i == count - 1 ? label : label + ", ";
        }
        HandleGradientActiveStopChanged(ActivatedStopIndex);
    }

    /// <summary>
    /// Displays the committed stops on the horizontal editing axis while preserving the source brush geometry.
    /// </summary>
    protected override void GenerateColorBlockBackground()
    {
        if (Value is not { } value)
        {
            SetColorBlockBackgroundBrushIfChanged(Brushes.Transparent);
            return;
        }

        var preview = ColorBlockBackground as LinearGradientBrush ?? new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative)
        };
        preview.GradientStops = value.GradientStops;
        preview.Opacity = value.Opacity;
        SetColorBlockBackgroundBrushIfChanged(preview);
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
        _textPanel = e.NameScope.Find<WrapPanel>("PART_ColorTextPanel");
        GenerateValueText();
        GenerateColorBlockBackground();
    }

    /// <inheritdoc />
    protected override Control CreatePresenter() => new GradientColorPickerView();

    /// <inheritdoc />
    protected override void NotifyPickerOpened()
    {
        base.NotifyPickerOpened();
        if (Editor is { } view)
        {
            view.ResetDraft(Value, _latestActivatedStopIndex);
            // The active stop belongs to lazy popup content outside the trigger template.
            this[!ActivatedStopIndexProperty] = view[!GradientColorPickerView.ActivatedStopIndexProperty];
            view.GradientValueChanged += HandleViewChanged;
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
            view.GradientValueChanged -= HandleViewChanged;
            _latestActivatedStopIndex = ActivatedStopIndex;
            SetCurrentValue(ActivatedStopIndexProperty, null);
        }
        base.NotifyPickerClosed();
        if (view != null && !IsNeedConfirm && !IsConfirmationOperationActive && !IsLifecycleClosing)
        {
            if (Value is { } value)
            {
                ValueSelected?.Invoke(this, new GradientColorSelectedEventArgs(value));
            }
        }
    }

    #region 实现 FormItem 接口
    /// <summary>
    /// Sets <see cref="Value" /> from the value the owning form item provides. A value that is not a
    /// <see cref="LinearGradientBrush" />, including <see langword="null" />, empties <see cref="Value" />.
    /// </summary>
    /// <param name="value">
    /// The gradient supplied by the form item.
    /// </param>
    protected override void NotifySetFormValue(object? value)
    {
        SetCurrentValue(ValueProperty, value as LinearGradientBrush);
    }

    /// <summary>
    /// Returns <see cref="Value" /> as the value reported to the owning form item.
    /// </summary>
    /// <returns>
    /// The selected gradient, or <see langword="null" /> when none is selected.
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

    // A gradient can outlive the picker. Its stops publish their own changes without replacing Value.
    private void ObserveGradient(LinearGradientBrush? gradient)
    {
        if (ReferenceEquals(_observedGradient, gradient))
        {
            return;
        }
        if (_observedGradient != null)
        {
            _observedGradient.PropertyChanged -= HandleGradientChanged;
            UnsubscribeStops(_observedGradient.GradientStops);
        }
        _observedGradient = gradient;
        if (gradient != null)
        {
            gradient.PropertyChanged += HandleGradientChanged;
            SubscribeStops(gradient.GradientStops);
        }
    }

    private void SubscribeStops(GradientStops stops)
    {
        stops.CollectionChanged += HandleStopsChanged;
        foreach (var stop in stops)
        {
            stop.PropertyChanged += HandleStopChanged;
        }
    }

    private void UnsubscribeStops(GradientStops stops)
    {
        stops.CollectionChanged -= HandleStopsChanged;
        foreach (var stop in stops)
        {
            stop.PropertyChanged -= HandleStopChanged;
        }
    }

    private void HandleGradientChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == GradientBrush.GradientStopsProperty)
        {
            UnsubscribeStops(change.GetOldValue<GradientStops>());
            SubscribeStops(change.GetNewValue<GradientStops>());
        }
        GenerateColorBlockBackground();
        RefreshGradientContent();
    }

    private void HandleStopsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems != null)
        {
            foreach (GradientStop stop in e.OldItems)
            {
                stop.PropertyChanged -= HandleStopChanged;
            }
        }
        if (e.NewItems != null)
        {
            foreach (GradientStop stop in e.NewItems)
            {
                stop.PropertyChanged += HandleStopChanged;
            }
        }
        RefreshGradientContent();
    }

    private void HandleStopChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        RefreshGradientContent();
    }

    private void RefreshGradientContent()
    {
        if (Editor is { IsEditing: true } view)
        {
            view.ResetDraft(Value, ActivatedStopIndex);
        }
        GenerateValueText();
        NotifyFormValueChanged();
    }

    private void HandleViewChanged(object? sender, GradientColorChangedEventArgs args)
    {
        if (Editor is { IsEditing: true } && !IsNeedConfirm)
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

    private void HandleGradientActiveStopChanged(int? index)
    {
        if (_textPanel == null)
        {
            return;
        }
        for (var i = 0; i < _textPanel.Children.Count; i++)
        {
            _textPanel.Children[i].Classes.Set("active-stop", i == index && TextFormatter == null && Value?.GradientStops.Count > 0);
        }
    }
}

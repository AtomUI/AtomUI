using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Converters;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal class ColorPickerInput : TemplatedControl
{
    #region 公共属性定义
    public static readonly StyledProperty<ColorFormat> FormatProperty =
        AbstractColorPickerView.FormatProperty.AddOwner<ColorPickerInput>();

    public static readonly StyledProperty<bool> IsFormatEnabledProperty =
        AbstractColorPickerView.IsFormatEnabledProperty.AddOwner<ColorPickerInput>();

#pragma warning disable ATOMUIGEN044 // Color-model data endpoints/default values, independent of theme chrome.
    public static readonly StyledProperty<HsvColor> ColorValueProperty =
        AvaloniaProperty.Register<ColorPickerInput, HsvColor>(nameof(ColorValue),
            Colors.White.ToHsv());
#pragma warning restore ATOMUIGEN044

    public static readonly StyledProperty<bool> IsClearButtonEnabledProperty =
        AbstractColorPickerView.IsClearButtonEnabledProperty.AddOwner<ColorPickerInput>();

    public static readonly StyledProperty<bool> IsAlphaVisibleProperty =
        AbstractColorPickerView.IsAlphaVisibleProperty.AddOwner<ColorPickerInput>();

    public ColorFormat Format
    {
        get => GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    public bool IsFormatEnabled
    {
        get => GetValue(IsFormatEnabledProperty);
        set => SetValue(IsFormatEnabledProperty, value);
    }

    public HsvColor ColorValue
    {
        get => GetValue(ColorValueProperty);
        set => SetValue(ColorValueProperty, value);
    }

    public bool IsClearButtonEnabled
    {
        get => GetValue(IsClearButtonEnabledProperty);
        set => SetValue(IsClearButtonEnabledProperty, value);
    }

    public bool IsAlphaVisible
    {
        get => GetValue(IsAlphaVisibleProperty);
        set => SetValue(IsAlphaVisibleProperty, value);
    }
    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsNeedConfirmProperty =
        AbstractColorPickerView.IsNeedConfirmProperty.AddOwner<ColorPickerInput>();

    internal static readonly StyledProperty<bool> IsInputValidProperty =
        AvaloniaProperty.Register<ColorPickerInput, bool>(nameof(IsInputValid), true);

    internal static readonly StyledProperty<double> EditorSpacingProperty =
        AvaloniaProperty.Register<ColorPickerInput, double>(nameof(EditorSpacing));

    internal bool IsNeedConfirm
    {
        get => GetValue(IsNeedConfirmProperty);
        set => SetValue(IsNeedConfirmProperty, value);
    }

    internal bool IsInputValid
    {
        get => GetValue(IsInputValidProperty);
        private set => SetCurrentValue(IsInputValidProperty, value);
    }

    internal double EditorSpacing
    {
        get => GetValue(EditorSpacingProperty);
        set => SetValue(EditorSpacingProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal event EventHandler? ColorInputEdited;

    internal void ResetInput()
    {
        using var scope = BeginIgnoringConfigureValues();
        ConfigureColorValues();
        if (!IsInputValid)
        {
            foreach (var input in _inputs.OfType<NumericUpDown>())
            {
                input.SetCurrentValue(NumericUpDown.TextProperty,
                    input.Value?.ToString(input.FormatString, input.NumberFormat ?? CultureInfo.CurrentCulture.NumberFormat));
            }
        }
        IsInputValid = true;
    }

    internal bool TryCommitInput()
    {
        // Valid text is projected synchronously, including edits that precede a focus change.
        IsInputValid = TryReadInput(out _);
        return IsInputValid;
    }

    #endregion

    private bool TryReadInput(out HsvColor color)
    {
        color = ColorValue;
        if (_hexValueInput == null)
        {
            return true;
        }
        var alpha = ColorValue.A * 100;
        if (IsAlphaVisible && !TryReadNumeric(_alphaInput, out alpha))
        {
            return false;
        }
        // Displayed percentages are integral. Keep the original byte until the percentage itself changes.
        if (alpha == Math.Round(ColorValue.A * 100))
        {
            alpha = ColorValue.A * 100;
        }
        var alphaByte = (byte)Math.Round(alpha * 255 / 100, MidpointRounding.AwayFromZero);
        if (Format == ColorFormat.Hex)
        {
            var text = (_hexValueInput.Text ?? string.Empty).Trim();
            if (!Color.TryParse(text.AsSpan(), out var rgb) &&
                !Color.TryParse(("#" + text).AsSpan(), out rgb))
            {
                return false;
            }
            color = Color.FromArgb(alphaByte, rgb.R, rgb.G, rgb.B).ToHsv();
            return true;
        }
        if (Format == ColorFormat.Hsva)
        {
            if (!TryReadNumeric(_hValueInput, out var hue) || !TryReadNumeric(_sValueInput, out var saturation) ||
                !TryReadNumeric(_vValueInput, out var value))
            {
                return false;
            }
            color = HsvColor.FromAhsv(alpha / 100, hue, saturation / 100, value / 100);
            return true;
        }
        if (!TryReadNumeric(_rValueInput, out var red) || !TryReadNumeric(_gValueInput, out var green) ||
            !TryReadNumeric(_bValueInput, out var blue))
        {
            return false;
        }
        color = Color.FromArgb(alphaByte, (byte)red, (byte)green, (byte)blue).ToHsv();
        return true;
    }

    private bool TryReadNumeric(NumericUpDown? input, out double value)
    {
        value = 0;
        if (input == null)
        {
            return false;
        }
        if (!IsNeedConfirm)
        {
            value = (double)input.Value.GetValueOrDefault();
            return input.Value.HasValue;
        }
        var text = input.Text?.Trim().TrimEnd('%').Trim();
        if (!decimal.TryParse(text, input.ParsingNumberStyle, input.NumberFormat ?? CultureInfo.CurrentCulture.NumberFormat, out var number) ||
            number < input.Minimum || number > input.Maximum)
        {
            return false;
        }
        value = (double)number;
        return true;
    }

    private void HandleEditorChanged(object? sender, AvaloniaPropertyChangedEventArgs args)
    {
        if (_ignoringConfigureValues)
        {
            return;
        }
        if (sender == _hexValueInput)
        {
            if (Format != ColorFormat.Hex || args.Property != LineEdit.TextProperty)
            {
                return;
            }
        }
        else if (args.Property != (IsNeedConfirm ? NumericUpDown.TextProperty : (AvaloniaProperty)NumericUpDown.ValueProperty))
        {
            return;
        }

        var valid = TryReadInput(out var color);
        IsInputValid = !IsNeedConfirm || valid;
        if (valid)
        {
            using var scope = BeginIgnoringConfigureValues();
            SetCurrentValue(ColorValueProperty, color);
            ColorInputEdited?.Invoke(this, EventArgs.Empty);
        }
    }

    private Control[] _inputs = [];

    private ComboBox? _colorFormatComboBox;
    private NumericUpDown? _alphaInput;
    private LineEdit? _hexValueInput;
    private NumericUpDown? _hValueInput;
    private NumericUpDown? _sValueInput;
    private NumericUpDown? _vValueInput;
    private NumericUpDown? _rValueInput;
    private NumericUpDown? _gValueInput;
    private NumericUpDown? _bValueInput;
    private bool _ignoringConfigureValues;

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        foreach (var input in _inputs)
        {
            input.PropertyChanged -= HandleEditorChanged;
        }
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ConfigureComboBoxSelected();
        ResetInput();
        foreach (var input in _inputs)
        {
            input.PropertyChanged -= HandleEditorChanged;
            input.PropertyChanged += HandleEditorChanged;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (this.IsAttachedToVisualTree())
        {
            if (change.Property == ColorValueProperty)
            {
                if (_ignoringConfigureValues)
                {
                    return;
                }
                ResetInput();
            }
            else if (change.Property == FormatProperty || change.Property == IsNeedConfirmProperty)
            {
                ConfigureComboBoxSelected();
                ResetInput();
            }
        }
    }

    private void ConfigureComboBoxSelected()
    {
        if (_colorFormatComboBox != null)
        {
            if (Format == ColorFormat.Hex)
            {
                _colorFormatComboBox.SelectedIndex = 0;
            }
            else if (Format == ColorFormat.Hsva)
            {
                _colorFormatComboBox.SelectedIndex = 1;
            }
            else if (Format == ColorFormat.Rgba)
            {
                _colorFormatComboBox.SelectedIndex = 2;
            }
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        foreach (var input in _inputs)
        {
            input.PropertyChanged -= HandleEditorChanged;
        }
        if (_colorFormatComboBox != null)
        {
            _colorFormatComboBox.SelectionChanged -= HandleFormatChanged;
        }

        base.OnApplyTemplate(e);
        _colorFormatComboBox = e.NameScope.Find<ComboBox>("PART_ColorFormatComboBox");
        _alphaInput = e.NameScope.Find<NumericUpDown>("PART_AlphaInput");
        _hexValueInput = e.NameScope.Find<LineEdit>("PART_HexValueInput");
        _hValueInput = e.NameScope.Find<NumericUpDown>("PART_HValueInput");
        _sValueInput = e.NameScope.Find<NumericUpDown>("PART_SValueInput");
        _vValueInput = e.NameScope.Find<NumericUpDown>("PART_VValueInput");
        _rValueInput = e.NameScope.Find<NumericUpDown>("PART_RValueInput");
        _gValueInput = e.NameScope.Find<NumericUpDown>("PART_GValueInput");
        _bValueInput = e.NameScope.Find<NumericUpDown>("PART_BValueInput");

        if (_colorFormatComboBox != null)
        {
            _colorFormatComboBox.SelectionChanged += HandleFormatChanged;
            ConfigureComboBoxSelected();
        }

        _inputs = new Control?[] { _hexValueInput, _alphaInput, _hValueInput, _sValueInput, _vValueInput,
            _rValueInput, _gValueInput, _bValueInput }.OfType<Control>().ToArray();
        foreach (var input in _inputs)
        {
            input.PropertyChanged += HandleEditorChanged;
        }
        ResetInput();
    }

    private void HandleFormatChanged(object? sender, SelectionChangedEventArgs args)
    {
        if (_colorFormatComboBox?.SelectedItem is ComboBoxItem comboBoxItem &&
            comboBoxItem.Tag is ColorFormat colorFormat)
        {
            SetCurrentValue(FormatProperty, colorFormat);
        }
    }

    private void ConfigureColorValues()
    {
        if (Format == ColorFormat.Hex)
        {
            var rgbValue = ColorValue.ToRgb();
            if (_hexValueInput != null)
            {
                var colorText = ColorToHexConverter.ToHexString(rgbValue, AlphaComponentPosition.Leading, false, true);
                _hexValueInput.Text = colorText;
            }
        }
        else if (Format == ColorFormat.Hsva)
        {
            if (_hValueInput != null)
            {
                var inputValue = (int)ColorValue.H;
                _hValueInput.Value = inputValue;
            }
            if (_sValueInput != null)
            {
                var inputValue = new decimal(ColorValue.S * 100);
                _sValueInput.Value = inputValue;
            }
            if (_vValueInput != null)
            {
                var inputValue = new decimal(ColorValue.V * 100);
                _vValueInput.Value = inputValue;
            }
        }
        else if (Format == ColorFormat.Rgba)
        {
            var rgbValue = ColorValue.ToRgb();
            if (_rValueInput != null)
            {
                var inputValue = rgbValue.R;
                _rValueInput.Value = inputValue;
            }

            if (_gValueInput != null)
            {
                var inputValue = rgbValue.G;
                _gValueInput.Value = inputValue;
            }

            if (_bValueInput != null)
            {
                var inputValue = rgbValue.B;
                _bValueInput.Value = inputValue;
            }
        }
        if (_alphaInput != null)
        {
            var alpha = (int)Math.Round(ColorValue.A * 100);
            _alphaInput.Value = alpha;
        }
    }

    private IgnoreConfigureValues BeginIgnoringConfigureValues() => new IgnoreConfigureValues(this);

    private readonly struct IgnoreConfigureValues : IDisposable
    {
        private readonly ColorPickerInput _owner;
        private readonly bool _previous;

        public IgnoreConfigureValues(ColorPickerInput owner)
        {
            _owner = owner;
            _previous = owner._ignoringConfigureValues;
            _owner._ignoringConfigureValues = true;
        }

        public void Dispose() => _owner._ignoringConfigureValues = _previous;
    }
}

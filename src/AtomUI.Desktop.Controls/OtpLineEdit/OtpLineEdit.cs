using System.Globalization;
using System.Text;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// One-time password input for the desktop. It presents the code one character per cell, with an optional
/// separator between the cells and an optional clear button beside them; <see cref="AbstractOtpInput" /> owns
/// the text and the editing.
/// </summary>
public partial class OtpLineEdit : AbstractOtpInput,
                                   IMotionAwareControl,
                                   ICustomizableSizeTypeAware,
                                   IInputControlStyleVariantAware,
                                   IFormItemFeedbackAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="CellTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> CellTemplateProperty =
        AvaloniaProperty.Register<OtpLineEdit, IDataTemplate?>(nameof(CellTemplate));

    /// <summary>
    /// Identifies the <see cref="PlaceholderText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        AvaloniaProperty.Register<OtpLineEdit, string?>(nameof(PlaceholderText));

    /// <summary>
    /// Identifies the <see cref="IsClearButtonEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClearButtonEnabledProperty =
        AvaloniaProperty.Register<OtpLineEdit, bool>(nameof(IsClearButtonEnabled));

    /// <summary>
    /// Identifies the <see cref="ClearIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> ClearIconProperty =
        AvaloniaProperty.Register<OtpLineEdit, PathIcon?>(nameof(ClearIcon));

    /// <summary>
    /// Identifies the <see cref="Separator" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> SeparatorProperty =
        AvaloniaProperty.Register<OtpLineEdit, object?>(nameof(Separator));

    /// <summary>
    /// Identifies the <see cref="SeparatorTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> SeparatorTemplateProperty =
        AvaloniaProperty.Register<OtpLineEdit, IDataTemplate?>(nameof(SeparatorTemplate));

    /// <summary>
    /// Identifies the <see cref="CellWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> CellWidthProperty =
        AvaloniaProperty.Register<OtpLineEdit, double?>(nameof(CellWidth));

    /// <summary>
    /// Identifies the <see cref="CellBorderBrush" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> CellBorderBrushProperty =
        AvaloniaProperty.Register<OtpLineEdit, IBrush?>(nameof(CellBorderBrush));

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<OtpLineEdit>();

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<OtpLineEdit>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<OtpLineEdit>();

    /// <summary>
    /// Gets or sets the character template. Each cell supplies a read-only
    /// <see cref="OtpLineEditCellContext" />. The default, <see langword="null" />, uses the built-in
    /// character and placeholder. The cell frame and caret remain under the input's control.
    /// </summary>
    public IDataTemplate? CellTemplate
    {
        get => GetValue(CellTemplateProperty);
        set => SetValue(CellTemplateProperty, value);
    }

    /// <summary>
    /// Hint for inactive empty cells. A string with exactly <see cref="Length" /> Unicode text elements
    /// supplies one hint per cell. Any other non-empty string is repeated. The default is <see langword="null" />.
    /// </summary>
    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> shows a clear button beside the cells while <see cref="Text" /> is not null or
    /// empty. The button stays hidden while <see cref="IsReadOnly" /> is <see langword="true" />. Clicking it calls
    /// <see cref="Clear" />.
    /// </summary>
    public bool IsClearButtonEnabled
    {
        get => GetValue(IsClearButtonEnabledProperty);
        set => SetValue(IsClearButtonEnabledProperty, value);
    }

    /// <summary>
    /// Icon of the clear button. The built-in button supplies its default icon when none is specified.
    /// </summary>
    public PathIcon? ClearIcon
    {
        get => GetValue(ClearIconProperty);
        set => SetValue(ClearIconProperty, value);
    }

    /// <summary>
    /// Content shown between two adjacent cells, or <see langword="null" />, the default, to show no separator.
    /// It is shown after every cell except the last. Without a separator the theme joins the cells without a gap
    /// when the <c>JoinCells</c> token is on; with one the cells are spaced by the <c>CellGap</c> token. With a
    /// <see cref="SeparatorTemplate" /> the content is wrapped in a separator context for the template.
    /// </summary>
    public object? Separator
    {
        get => GetValue(SeparatorProperty);
        set => SetValue(SeparatorProperty, value);
    }

    /// <summary>
    /// Template that presents the <see cref="Separator" /> content of every separator, or <see langword="null" />,
    /// the default, to present the content itself. Its data context is an <c>OtpLineEditSeparatorContext</c> that
    /// exposes the content, the preceding cell's zero-based index and the separator's one-based index.
    /// </summary>
    public IDataTemplate? SeparatorTemplate
    {
        get => GetValue(SeparatorTemplateProperty);
        set => SetValue(SeparatorTemplateProperty, value);
    }

    /// <summary>
    /// Width of every character cell, in device-independent pixels. <see langword="null" />, the default, takes
    /// the width of the <see cref="SizeType" />: the <c>CellWidthLG</c> token for Large, <c>CellWidthSM</c> for
    /// Small and the <c>CellWidth</c> token for Middle and Custom.
    /// </summary>
    public double? CellWidth
    {
        get => GetValue(CellWidthProperty);
        set => SetValue(CellWidthProperty, value);
    }

    /// <summary>
    /// Border of every character cell. The cell theme applies it over the border brush of every state, and it wins
    /// over the <c>BorderBrush</c> of the control. When both are <see langword="null" />, the default, the theme
    /// paints the border of each cell by its state.
    /// </summary>
    public IBrush? CellBorderBrush
    {
        get => GetValue(CellBorderBrushProperty);
        set => SetValue(CellBorderBrushProperty, value);
    }

    /// <summary>
    /// Size preset for the character cells. With <c>Custom</c>, cells inherit the font size and use
    /// the base width and height tokens, with the height capped by the available input height.
    /// An explicit <see cref="CellWidth" /> overrides the width in every size.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Frame style of the character cells: outlined, filled, borderless or underlined. Every cell follows it.
    /// </summary>
    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// Whether the cells and the clear button play their motion. The theme sets it from the
    /// <c>EnableMotion</c> token; <see langword="false" /> turns the motion off.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<OtpLineEdit, IReadOnlyList<OtpLineEditCellInfo>> CellItemsProperty =
        AvaloniaProperty.RegisterDirect<OtpLineEdit, IReadOnlyList<OtpLineEditCellInfo>>(
            nameof(CellItems),
            o => o.CellItems);

    internal static readonly DirectProperty<OtpLineEdit, bool> IsEffectiveShowClearButtonProperty =
        AvaloniaProperty.RegisterDirect<OtpLineEdit, bool>(
            nameof(IsEffectiveShowClearButton),
            o => o.IsEffectiveShowClearButton);

    internal static readonly StyledProperty<FormValidateFeedback?> FormFeedbackProperty =
        AvaloniaProperty.Register<OtpLineEdit, FormValidateFeedback?>(nameof(FormFeedback));

    internal static readonly DirectProperty<OtpLineEdit, bool> IsFormFeedbackVisibleProperty =
        AvaloniaProperty.RegisterDirect<OtpLineEdit, bool>(
            nameof(IsFormFeedbackVisible),
            o => o.IsFormFeedbackVisible);

    internal static readonly StyledProperty<bool> JoinCellsProperty =
        AvaloniaProperty.Register<OtpLineEdit, bool>(nameof(JoinCells));

    internal static readonly StyledProperty<double> CellGapProperty =
        AvaloniaProperty.Register<OtpLineEdit, double>(nameof(CellGap));

    internal static readonly DirectProperty<OtpLineEdit, double> EffectiveCellGapProperty =
        AvaloniaProperty.RegisterDirect<OtpLineEdit, double>(nameof(EffectiveCellGap), o => o.EffectiveCellGap);

    private readonly AvaloniaList<OtpLineEditCellInfo> _cellItems = [];

    internal IReadOnlyList<OtpLineEditCellInfo> CellItems
    {
        get
        {
            if (_cellItems.Count == 0)
            {
                ResizeCells();
            }
            return _cellItems;
        }
    }

    private bool _isEffectiveShowClearButton;

    internal bool IsEffectiveShowClearButton
    {
        get => _isEffectiveShowClearButton;
        private set => SetAndRaise(IsEffectiveShowClearButtonProperty, ref _isEffectiveShowClearButton, value);
    }

    internal FormValidateFeedback? FormFeedback
    {
        get => GetValue(FormFeedbackProperty);
        set => SetValue(FormFeedbackProperty, value);
    }

    private bool _isFormFeedbackVisible;

    internal bool IsFormFeedbackVisible
    {
        get => _isFormFeedbackVisible;
        private set => SetAndRaise(IsFormFeedbackVisibleProperty, ref _isFormFeedbackVisible, value);
    }

    internal bool JoinCells
    {
        get => GetValue(JoinCellsProperty);
        set => SetValue(JoinCellsProperty, value);
    }

    internal double CellGap
    {
        get => GetValue(CellGapProperty);
        set => SetValue(CellGapProperty, value);
    }

    private double _effectiveCellGap;

    internal double EffectiveCellGap
    {
        get => _effectiveCellGap;
        private set => SetAndRaise(EffectiveCellGapProperty, ref _effectiveCellGap, value);
    }

    #endregion

    private IconButton? _clearButton;
    private ItemsControl? _cellsHost;
    private OtpInputMethodClient? _inputMethodClient;
    private IDisposable? _feedbackStatusSubscription;

    private bool AreCellsJoined => JoinCells && Separator is null;

    static OtpLineEdit()
    {
        AffectsMeasure<OtpLineEdit>(LengthProperty, SizeTypeProperty);
        TextInputMethodClientRequestedEvent.AddClassHandler<OtpLineEdit>(
            static (control, args) => control.ProvideInputMethodClient(args));
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEffectivelyEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed ||
            e.Source is not Visual source ||
            source.FindAncestorOfType<OtpLineEditCell>(includeSelf: true)?.DataContext is not OtpLineEditCellInfo item)
        {
            return;
        }

        var index = _cellItems.IndexOf(item);
        if (index >= 0 && Focus(NavigationMethod.Pointer, e.KeyModifiers))
        {
            ActiveIndex = index;
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (_cellItems.Count != 0)
        {
            if (property == LengthProperty)
            {
                ResizeCells();
            }
            else if (property == TextProperty)
            {
                UpdateCharacters(change.GetOldValue<string?>());
            }
            else if (property == IsMaskedProperty || property == MaskCharProperty && IsMasked)
            {
                UpdateCharacters();
            }
            else if (property == FlowDirectionProperty)
            {
                UpdateVisualIndices();
            }
            else if (property == PlaceholderTextProperty)
            {
                UpdatePlaceholders();
            }
            else if (property == SeparatorProperty || property == SeparatorTemplateProperty || property == JoinCellsProperty)
            {
                UpdateSeparators();
            }
            else if (property == ActiveIndexProperty)
            {
                UpdateFocus(change.GetOldValue<int>());
                UpdateFocus(ActiveIndex);
            }
            else if (property == IsFocusedProperty || property == IsEffectivelyEnabledProperty ||
                     property == IsReadOnlyProperty)
            {
                UpdateFocus(ActiveIndex);
            }
            else if (property == SizeTypeProperty || property == StyleVariantProperty ||
                     property == IsMotionEnabledProperty || property == EffectiveStatusProperty ||
                     property == CellBorderBrushProperty || property == BorderBrushProperty)
            {
                UpdateAppearance();
            }
        }

        if (property == CellGapProperty || property == JoinCellsProperty || property == SeparatorProperty)
        {
            EffectiveCellGap = AreCellsJoined ? 0 : CellGap;
        }

        if (property == TextProperty || property == IsClearButtonEnabledProperty || property == IsReadOnlyProperty)
        {
            IsEffectiveShowClearButton = IsClearButtonEnabled && !IsReadOnly && !string.IsNullOrEmpty(Text);
        }
        if (property == FormFeedbackProperty)
        {
            ConfigureFormFeedbackSubscription();
        }
        if (property == ActiveIndexProperty)
        {
            _inputMethodClient?.UpdateCursorRectangle();
        }

        if ((change.Property == IsReadOnlyProperty || change.Property == IsEffectivelyEnabledProperty) &&
            IsFocused && this.IsAttachedToVisualTree())
        {
            RaiseEvent(new TextInputMethodClientRequeryRequestedEventArgs
            {
                RoutedEvent = InputMethod.TextInputMethodClientRequeryRequestedEvent
            });
        }

        if (change.Property == InputMethod.IsInputMethodEnabledProperty && !change.GetNewValue<bool>())
        {
            ReleaseInputMethodClient();
        }
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        if (ReferenceEquals(e.Source, this))
        {
            ReleaseInputMethodClient();
        }

        base.OnLostFocus(e);
    }

    /// <inheritdoc />
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (_clearButton is not null)
        {
            _clearButton.Click -= HandleClearButtonClicked;
            _clearButton = null;
        }
        _cellsHost = null;
        base.OnTemplateChanged(e);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _clearButton = e.NameScope.Find<IconButton>("PART_ClearButton");
        if (_clearButton is not null)
        {
            _clearButton.Click += HandleClearButtonClicked;
        }

        _cellsHost = e.NameScope.Find<ItemsControl>("PART_CellsHost");
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseInputMethodClient();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Calls the base method, then subscribes to the validation status of <see cref="FormFeedback" />, which
    /// drives <see cref="IsFormFeedbackVisible" />. The subscription is created only while the control is
    /// attached to a logical tree; while no feedback is set, <see cref="IsFormFeedbackVisible" /> is set to
    /// <see langword="false" />.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        ConfigureFormFeedbackSubscription();
    }

    /// <summary>
    /// Disposes the subscription to the validation status of <see cref="FormFeedback" /> after the base call,
    /// so a detached control no longer reacts to status changes; <see cref="IsFormFeedbackVisible" /> keeps
    /// its last value. The subscription is created again when the control is attached to a logical tree.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromLogicalTree(e);
        _feedbackStatusSubscription?.Dispose();
        _feedbackStatusSubscription = null;
    }

    #region 实现 FormItem 接口

    void IFormItemFeedbackAware.SetFeedbackControl(FormValidateFeedback? value)
    {
        if (!ReferenceEquals(FormFeedback, value))
        {
            FormFeedback = value;
        }
    }

    #endregion

    private void ProvideInputMethodClient(TextInputMethodClientRequestedEventArgs e)
    {
        if (!ReferenceEquals(e.Source, this) || e.Client is not null)
        {
            return;
        }

        if (!IsFocused || !CanEdit() || !this.IsAttachedToVisualTree())
        {
            ReleaseInputMethodClient();
            return;
        }

        if (_inputMethodClient is null)
        {
            _inputMethodClient = new OtpInputMethodClient(this);
            LayoutUpdated += UpdateInputMethodCursorRectangle;
        }

        e.Client = _inputMethodClient;
    }

    private void ReleaseInputMethodClient()
    {
        if (_inputMethodClient is not null)
        {
            LayoutUpdated -= UpdateInputMethodCursorRectangle;
            _inputMethodClient = null;
        }
    }

    private void UpdateInputMethodCursorRectangle(object? sender, EventArgs e)
    {
        _inputMethodClient?.UpdateCursorRectangle();
    }

    private Rect GetInputMethodCursorRectangle()
    {
        var container = _cellsHost?.ContainerFromIndex(ActiveIndex);
        var cell = (container as ContentPresenter)?.Child is Panel panel
            ? panel.Children.FirstOrDefault() as OtpLineEditCell
            : container as OtpLineEditCell;
        var caret = cell?.CaretVisual ?? cell;
        if (caret?.TransformToVisual(this) is { } transform)
        {
            return new Rect(caret.Bounds.Size).TransformToAABB(transform);
        }

        return new Rect(0, 0, 1, Bounds.Height);
    }

    private void HandleClearButtonClicked(object? sender, RoutedEventArgs args)
    {
        if (!CanEdit() || !IsEffectiveShowClearButton)
        {
            return;
        }

        var returnMethod = (sender as InputClearIconButton)?.GetFocusReturnMethod();
        Clear();
        if (returnMethod is { } method)
        {
            Focus(method);
        }
    }

    private void ResizeCells()
    {
        var length = Length;
        while (_cellItems.Count > length)
        {
            _cellItems.RemoveAt(_cellItems.Count - 1);
        }
        while (_cellItems.Count < length)
        {
            var index = _cellItems.Count;
            _cellItems.Add(new OtpLineEditCellInfo(index, GetVisualCellIndex(index)));
        }

        UpdateVisualIndices();
        UpdateCharacters();
        UpdatePlaceholders();
        UpdateSeparators();
        UpdateAppearance();
    }

    private void UpdateVisualIndices()
    {
        foreach (var item in _cellItems)
        {
            item.Context.VisualIndex = GetVisualCellIndex(item.Context.CellIndex);
        }
    }

    private void UpdateCharacters(string? previous = null)
    {
        var remaining = Text.AsSpan();
        var mask = IsMasked ? MaskChar.ToString() : null;
        var index = 0;
        var limit = _cellItems.Count;
        if (previous is not null)
        {
            // The common OTP path has one code unit per cell. Skip unchanged cells at both ends.
            if (Ascii.IsValid(previous) && Ascii.IsValid(remaining) &&
                !previous.Contains('\r') && !remaining.Contains('\r'))
            {
                limit = Math.Min(limit, Math.Max(previous.Length, remaining.Length));
                index = Math.Min(limit, remaining.CommonPrefixLength(previous));
                if (previous.Length == remaining.Length)
                {
                    while (limit > index && previous[limit - 1] == remaining[limit - 1])
                    {
                        limit--;
                    }
                }
                remaining = remaining[index..];
            }
        }

        for (; index < limit; index++)
        {
            var cell = _cellItems[index].Context;
            if (remaining.IsEmpty)
            {
                cell.DisplayText = null;
                continue;
            }

            var width = StringInfo.GetNextTextElementLength(remaining);
            var character = remaining[..width];
            if (mask is not null)
            {
                cell.DisplayText = mask;
            }
            else if (!character.SequenceEqual(cell.DisplayText))
            {
                cell.DisplayText = character.ToString();
            }
            remaining = remaining[width..];
        }
    }

    private void UpdatePlaceholders()
    {
        var placeholder = PlaceholderText;
        var split = ElementCount(placeholder) == Length;
        var remaining = placeholder.AsSpan();
        foreach (var cell in _cellItems)
        {
            if (split)
            {
                var width = StringInfo.GetNextTextElementLength(remaining);
                cell.Context.PlaceholderText = remaining[..width].ToString();
                remaining = remaining[width..];
            }
            else
            {
                cell.Context.PlaceholderText = placeholder;
            }
        }
    }

    private void UpdateSeparators()
    {
        var joined = AreCellsJoined;
        var separator = Separator;
        var template = SeparatorTemplate;
        for (var index = 0; index < _cellItems.Count; index++)
        {
            var item = _cellItems[index];
            var hasNext = index < _cellItems.Count - 1;
            item.JoinsPreviousCell = joined && index > 0;
            item.JoinsNextCell = joined && hasNext;
            item.IsSeparatorVisible = hasNext && separator is not null;
            item.SeparatorTemplate = template;
            item.Separator = !item.IsSeparatorVisible ? null : template is null
                ? separator
                : new OtpLineEditSeparatorContext(index, index + 1, separator, template);
        }
        UpdateFocus(ActiveIndex);
    }

    private void UpdateFocus(int index)
    {
        if (index < 0 || index >= _cellItems.Count)
        {
            return;
        }

        var cell = _cellItems[index];
        cell.Context.IsActive = index == ActiveIndex && IsFocused && IsEffectivelyEnabled;
        cell.Context.IsInputTarget = index == ActiveIndex && CanEdit();
        cell.FocusZIndex = AreCellsJoined && cell.Context.IsActive ? 1 : 0;
    }

    private void UpdateAppearance()
    {
        var size = SizeType;
        var variant = StyleVariant;
        var motion = IsMotionEnabled;
        var brush = CellBorderBrush ?? BorderBrush;
        foreach (var cell in _cellItems)
        {
            cell.SizeType = size;
            cell.StyleVariant = variant;
            cell.IsMotionEnabled = motion;
            cell.EffectiveStatus = EffectiveStatus;
            cell.HostBorderBrush = brush;
        }
    }

    private void ConfigureFormFeedbackSubscription()
    {
        _feedbackStatusSubscription?.Dispose();
        _feedbackStatusSubscription = null;
        if (!((ILogical)this).IsAttachedToLogicalTree)
        {
            IsFormFeedbackVisible = false;
            return;
        }

        if (FormFeedback is { } feedback)
        {
            _feedbackStatusSubscription = feedback.GetObservable(FormValidateFeedback.ValidateStatusProperty)
                                                  .Subscribe(status => IsFormFeedbackVisible = status != FormValidateStatus.Default);
        }
        else
        {
            IsFormFeedbackVisible = false;
        }
    }

    private sealed class OtpInputMethodClient(OtpLineEdit owner) : TextInputMethodClient
    {
        private Rect _cursorRectangle = owner.GetInputMethodCursorRectangle();

        public override Visual TextViewVisual => owner;
        public override Rect CursorRectangle => _cursorRectangle;

        // OTP cells display committed characters. Avalonia delivers the IME commit through TextInput.
        public override bool SupportsPreedit => false;
        public override bool SupportsSurroundingText => false;
        public override string SurroundingText => string.Empty;

        // The platform's composition selection belongs to its own input buffer.
        public override TextSelection Selection
        {
            get => default;
            set { }
        }

        internal void UpdateCursorRectangle()
        {
            var cursorRectangle = owner.GetInputMethodCursorRectangle();
            if (cursorRectangle != _cursorRectangle)
            {
                _cursorRectangle = cursorRectangle;
                RaiseCursorRectangleChanged();
            }
        }
    }
}

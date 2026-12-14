using AtomUI.Animations;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// Base class of the range pickers (<c>RangeDatePicker</c>, <c>RangeTimePicker</c>): an info picker input whose
/// two text boxes hold the start and the end value. It tracks which of the two inputs is active, opens the
/// picker popup under that input and underlines it with the range indicator.
/// </summary>
public abstract class RangeInfoPickerInput : InfoPickerInput
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="SecondaryPlaceholderText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> SecondaryPlaceholderTextProperty =
        AvaloniaProperty.Register<RangeInfoPickerInput, string?>(nameof(SecondaryPlaceholderText));

    /// <summary>
    /// Gets or sets the placeholder text of the end input only; the start input has its own placeholder. The
    /// default is <see langword="null" />, which shows no placeholder.
    /// </summary>
    public string? SecondaryPlaceholderText
    {
        get => GetValue(SecondaryPlaceholderTextProperty);
        set => SetValue(SecondaryPlaceholderTextProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<RangeInfoPickerInput, RangeActivatedPart> RangeActivatedPartProperty =
        AvaloniaProperty.RegisterDirect<RangeInfoPickerInput, RangeActivatedPart>(nameof(RangeActivatedPart),
            o => o.RangeActivatedPart);

    /// <summary>
    /// Size of the range arrow between the two inputs. The arrow is a registered Icon, so an owner read on it would
    /// resolve to the Icon identity: the theme reads the picker's values on the picker and template-binds them to
    /// the arrow.
    /// </summary>
    internal static readonly StyledProperty<double> RangeArrowSizeProperty =
        AvaloniaProperty.Register<RangeInfoPickerInput, double>(nameof(RangeArrowSize), double.NaN);

    /// <summary>
    /// Brush of the range arrow (read on the picker for the same reason as <see cref="RangeArrowSizeProperty" />).
    /// </summary>
    internal static readonly StyledProperty<IBrush?> RangeArrowBrushProperty =
        AvaloniaProperty.Register<RangeInfoPickerInput, IBrush?>(nameof(RangeArrowBrush));

    internal static readonly StyledProperty<double> RangePickerIndicatorOpacityProperty =
        AvaloniaProperty.Register<RangeInfoPickerInput, double>(nameof(RangePickerIndicatorOpacity), 0d);

    internal static readonly StyledProperty<double> PickerIndicatorOffsetXProperty =
        AvaloniaProperty.Register<RangeInfoPickerInput, double>(nameof(PickerIndicatorOffsetX), double.NaN);

    internal static readonly StyledProperty<string?> SecondaryTextProperty =
        AvaloniaProperty.Register<RangeInfoPickerInput, string?>(nameof(SecondaryText));

    private RangeActivatedPart _rangeActivatedPart;

    internal RangeActivatedPart RangeActivatedPart
    {
        get => _rangeActivatedPart;
        set => SetAndRaise(RangeActivatedPartProperty, ref _rangeActivatedPart, value);
    }

    internal double RangeArrowSize
    {
        get => GetValue(RangeArrowSizeProperty);
        set => SetValue(RangeArrowSizeProperty, value);
    }

    internal IBrush? RangeArrowBrush
    {
        get => GetValue(RangeArrowBrushProperty);
        set => SetValue(RangeArrowBrushProperty, value);
    }

    internal double RangePickerIndicatorOpacity
    {
        get => GetValue(RangePickerIndicatorOpacityProperty);
        set => SetValue(RangePickerIndicatorOpacityProperty, value);
    }

    internal double PickerIndicatorOffsetX
    {
        get => GetValue(PickerIndicatorOffsetXProperty);
        set => SetValue(PickerIndicatorOffsetXProperty, value);
    }

    internal string? SecondaryText
    {
        get => GetValue(SecondaryTextProperty);
        set => SetValue(SecondaryTextProperty, value);
    }

    #endregion

    private readonly TransitionInitializationSession _transitionInitialization;

    private Rectangle? _rangePickerIndicator;
    private protected TextBox? SecondaryInfoInputBox { get; private set; }

    /// <summary>
    /// Defers indicator transitions until the initial layout is ready.
    /// </summary>
    protected RangeInfoPickerInput()
    {
        _transitionInitialization = new TransitionInitializationSession(this);
    }

    /// <summary>
    /// Clears both editors.
    /// </summary>
    public override void Clear()
    {
        base.Clear();
        SecondaryInfoInputBox?.Clear();
    }

    /// <summary>
    /// Calls the base implementation, then completes the transition initialization session of this control, as
    /// <see cref="OnApplyTemplate" /> does when the template is applied. Call the base method from an override.
    /// </summary>
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        _transitionInitialization.CompleteInitialization();
    }

    /// <summary>
    /// Resets the transition initialization session of this control, then calls the base implementation. The session
    /// is completed again when the template is applied or the control loads.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _transitionInitialization.Reset();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Resets the transition initialization session when the template changes, before the base implementation runs.
    /// The session is completed again when the new template is applied.
    /// </summary>
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        _transitionInitialization?.Reset();
        base.OnTemplateChanged(e);
        SecondaryInfoInputBox = null;
        _rangePickerIndicator = null;
    }

    /// <summary>
    /// Resolves the secondary editor and indicator before the base class applies a pending open request.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        SecondaryInfoInputBox = e.NameScope.Get<TextBox>("PART_SecondaryInfoInputBox");
        _rangePickerIndicator = e.NameScope.Get<Rectangle>("PART_RangePickerIndicator");
        base.OnApplyTemplate(e);
        _transitionInitialization.CompleteInitialization();
    }

    /// <inheritdoc />
    protected override void SetupPopupProperties()
    {
        if (PickerPopup is not null)
        {
            PickerPopup.OverlayInputPassThroughElement = DecoratedBox;
        }
    }

    /// <inheritdoc />
    private protected override void AttachTemplateHandlers()
    {
        base.AttachTemplateHandlers();
        if (SecondaryInfoInputBox is not null)
        {
            SecondaryInfoInputBox.PropertyChanged += HandleInputTextChanged;
        }
    }

    /// <inheritdoc />
    private protected override void DetachTemplateHandlers()
    {
        if (SecondaryInfoInputBox is not null)
        {
            SecondaryInfoInputBox.PropertyChanged -= HandleInputTextChanged;
        }
        base.DetachTemplateHandlers();
    }

    /// <summary>
    /// Calls the base implementation, then reacts to a change of <c>RangeActivatedPart</c>: it places the picker
    /// popup and the range indicator at the input of the new part, or hides the indicator when no part is active,
    /// and moves keyboard focus from the other input to the input of the active part. Call the base method from
    /// an override.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == RangeActivatedPartProperty)
        {
            SetupPickerIndicatorPosition();
            NotifyRangeActivatedPartChanged();
            SyncKeyboardFocusToActivatedPart();
        }
    }

    /// <summary>
    /// Calls the base implementation, then activates the start part when the start input receives focus and the
    /// end part when the end input does. Focus on any other element leaves the active part unchanged. Call the
    /// base method from an override.
    /// </summary>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (ReferenceEquals(e.Source, InfoInputBox))
        {
            RangeActivatedPart = RangeActivatedPart.Start;
        }
        else if (ReferenceEquals(e.Source, SecondaryInfoInputBox))
        {
            RangeActivatedPart = RangeActivatedPart.End;
        }
    }

    /// <summary>
    /// Calls the base implementation, then deactivates the active part, which hides the range indicator, unless the
    /// picker is open or the element that receives focus is a picker element (<c>IsPickerElement</c>). Call the base
    /// method from an override.
    /// </summary>
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        if (!IsPickerOpen && !IsPickerElement(e.NewFocusedElement))
        {
            RangeActivatedPart = RangeActivatedPart.None;
        }
    }

    /// <summary>
    /// Calls the base implementation, then also accepts the secondary info input box (<c>SecondaryInfoInputBox</c>)
    /// and its visual descendants, so that keys typed into the end input are handled like keys typed into the start
    /// input. Call the base method from an override to keep both input boxes recognized.
    /// </summary>
    /// <param name="source">
    /// The source of the event, such as <c>KeyEventArgs.Source</c>.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when <paramref name="source" /> is either input box or lies within one of them;
    /// otherwise <see langword="false" />.
    /// </returns>
    private protected override bool IsPickerInputElement(object? source) =>
        base.IsPickerInputElement(source) ||
        source is Visual visual && SecondaryInfoInputBox is not null &&
        (ReferenceEquals(visual, SecondaryInfoInputBox) || SecondaryInfoInputBox.IsVisualAncestorOf(visual));

    /// <summary>
    /// The input of the activated part, or null when no part is active.
    /// </summary>
    private protected TextBox? ActivatedInputBox => RangeActivatedPart switch
    {
        RangeActivatedPart.Start => InfoInputBox,
        RangeActivatedPart.End => SecondaryInfoInputBox,
        _ => null
    };

    /// <inheritdoc />
    private protected override void OnInputTextChanged(TextBox input, string text)
    {
        RangeActivatedPart = input == SecondaryInfoInputBox ? RangeActivatedPart.End : RangeActivatedPart.Start;
        base.OnInputTextChanged(input, text);
    }

    /// <inheritdoc />
    private protected override void OpenPickerFromPointer(PointerReleasedEventArgs args)
    {
        if (InfoInputBox is { } start && SecondaryInfoInputBox is { } end)
        {
            // Resolve padding and the separator in editor coordinates, including mirrored layouts.
            var startDistance = Math.Abs(args.GetPosition(start).X - start.Bounds.Width / 2);
            var endDistance   = Math.Abs(args.GetPosition(end).X - end.Bounds.Width / 2);
            RangeActivatedPart = startDistance < endDistance ? RangeActivatedPart.Start : RangeActivatedPart.End;
        }
        base.OpenPickerFromPointer(args);
    }

    /// <summary>
    /// Tracks the final editor bounds when the available width, density or add-ons change.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);
        SetupPickerIndicatorPosition();
        return size;
    }

    /// <inheritdoc />
    protected override void NotifyPickerClosing()
    {
        RangeActivatedPart = RangeActivatedPart.None;
        base.NotifyPickerClosing();
    }

    /// <summary>
    /// Notifies the date or time session of the new active endpoint.
    /// </summary>
    protected abstract void NotifyRangeActivatedPartChanged();

    /// <summary>
    /// Aligns the indicator with the active editor. The template anchors its bottom edge and animates its position.
    /// </summary>
    protected void SetupPickerIndicatorPosition()
    {
        if (_rangePickerIndicator is not { } indicator)
        {
            return;
        }
        var input         = ActivatedInputBox;
        var opacity       = input is null ? 0d : 1d;
        var targetOpacity = this.GetBaseValue(RangePickerIndicatorOpacityProperty);
        if (!targetOpacity.HasValue || targetOpacity.Value != opacity)
        {
            RangePickerIndicatorOpacity = opacity;
        }
        if (input is null || input.Bounds.Width <= 0 || indicator.GetVisualParent() is not Visual canvas ||
            input.TranslatePoint(default, canvas) is not { } offset)
        {
            return;
        }
        if (!MathUtils.AreClose(indicator.Width, input.Bounds.Width))
        {
            indicator.Width = input.Bounds.Width;
        }
        // Compare the target, not the intermediate value of a running transition.
        var targetX = this.GetBaseValue(PickerIndicatorOffsetXProperty);
        if (!targetX.HasValue || !MathUtils.AreClose(targetX.Value, offset.X))
        {
            PickerIndicatorOffsetX = offset.X;
        }
    }

    private void SyncKeyboardFocusToActivatedPart()
    {
        var target = ActivatedInputBox;
        var focused = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
        if (target is not null && !ReferenceEquals(focused, target) &&
            (ReferenceEquals(focused, InfoInputBox) || ReferenceEquals(focused, SecondaryInfoInputBox)))
        {
            target.Focus(NavigationMethod.Tab);
        }
    }

}

internal enum RangeActivatedPart
{
    None,
    Start,
    End
}

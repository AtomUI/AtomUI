using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace AtomUI.Desktop.Controls;

using AvaloniaListBoxItem = Avalonia.Controls.ListBoxItem;

// Token-owner transparent cell: a TimeViewCell belongs to one picker's time view and has no Own Tokens; its theme reads the
// owner's globals, so Controls[TimePicker] (or the hosting date picker) reaches the cells.
/// <summary>
/// One selectable option in a column of the time view shown in a picker popup.
/// </summary>
[TokenOwnerTransparent]
[PseudoClasses(KeyboardActivePseudoClass)]
public class TimeViewCell : AvaloniaListBoxItem
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<TimeViewCell>();

    // Forwarded by the owning TimePickerColumn from its TimeView.
    internal static readonly StyledProperty<Thickness> ItemBackgroundInsetProperty =
        AvaloniaProperty.Register<TimeViewCell, Thickness>(nameof(ItemBackgroundInset));

    internal static readonly StyledProperty<bool> CenterItemContentProperty =
        AvaloniaProperty.Register<TimeViewCell, bool>(nameof(CenterItemContent));

    internal static readonly DirectProperty<TimeViewCell, IBrush?> LabelForegroundProperty =
        AvaloniaProperty.RegisterDirect<TimeViewCell, IBrush?>(nameof(LabelForeground), cell => cell.LabelForeground);

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal Thickness ItemBackgroundInset
    {
        get => GetValue(ItemBackgroundInsetProperty);
        set => SetValue(ItemBackgroundInsetProperty, value);
    }

    internal bool CenterItemContent
    {
        get => GetValue(CenterItemContentProperty);
        set => SetValue(CenterItemContentProperty, value);
    }

    private IBrush? _labelForeground;

    internal IBrush? LabelForeground
    {
        get => _labelForeground;
        private set => SetAndRaise(LabelForegroundProperty, ref _labelForeground, value);
    }

    /// <summary>
    /// The selected value of the column that navigation keys from the picker input are stepping.
    /// </summary>
    internal bool IsKeyboardActive
    {
        get => PseudoClasses.Contains(KeyboardActivePseudoClass);
        set => PseudoClasses.Set(KeyboardActivePseudoClass, value);
    }

    #endregion

    #region 内部协作 API

    internal const string KeyboardActivePseudoClass = ":keyboard-active";

    #endregion

    private SolidColorBrush? _labelBrush;

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ForegroundProperty)
        {
            // A new foreground object invalidates text shaping. Retain a brush for immutable
            // palette colors and let other brushes keep their own mutation and transform semantics.
            if (Foreground is ImmutableSolidColorBrush { Transform: null } brush)
            {
                _labelBrush ??= new SolidColorBrush();
                _labelBrush.Color = brush.Color;
                _labelBrush.Opacity = brush.Opacity;
                LabelForeground = _labelBrush;
            }
            else
            {
                LabelForeground = Foreground;
            }
        }
    }

    /// <summary>
    /// After calling the base implementation, adds the semantic part class that marks the cell as a
    /// popup item, so that <c>TimePickerPopupItemStyle</c> applies to it.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        Classes.Add(TimePickerSemanticParts.PopupItemClass);
    }
}

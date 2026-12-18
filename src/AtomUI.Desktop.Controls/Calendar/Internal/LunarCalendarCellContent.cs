using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Internal.Calendar;

/// <summary>
/// Lunar text presentation only. All interaction belongs to DateViewerCell.
/// </summary>
internal sealed class LunarCalendarCellContent : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<LunarCalendarCellContext?> ContextProperty =
        AvaloniaProperty.Register<LunarCalendarCellContent, LunarCalendarCellContext?>(nameof(Context));
    public static readonly StyledProperty<DateViewerPresentation> PresentationProperty =
        AtomUI.Desktop.Controls.DateViewer.PresentationProperty.AddOwner<LunarCalendarCellContent>();
    public static readonly StyledProperty<bool> IsWeekendHighlightEnabledProperty =
        LunarCalendar.IsWeekendHighlightEnabledProperty.AddOwner<LunarCalendarCellContent>();
    public static readonly DirectProperty<LunarCalendarCellContent, bool> IsShowMarkerProperty =
        AvaloniaProperty.RegisterDirect<LunarCalendarCellContent, bool>(nameof(IsShowMarker), content => content.IsShowMarker);

    public LunarCalendarCellContext? Context { get => GetValue(ContextProperty); set => SetValue(ContextProperty, value); }
    public DateViewerPresentation Presentation { get => GetValue(PresentationProperty); set => SetValue(PresentationProperty, value); }
    public bool IsWeekendHighlightEnabled { get => GetValue(IsWeekendHighlightEnabledProperty); set => SetValue(IsWeekendHighlightEnabledProperty, value); }
    public bool IsShowMarker => Context is { IsHoliday: true } or { IsAdjustedWorkday: true };

    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContextProperty || change.Property == IsWeekendHighlightEnabledProperty)
        {
            PseudoClasses.Set(":weekend", IsWeekendHighlightEnabled && Context?.IsWeekend == true);
            PseudoClasses.Set(":holiday", Context?.IsHoliday == true);
            PseudoClasses.Set(":workday", Context?.IsAdjustedWorkday == true);
            PseudoClasses.Set(":selected", Context?.IsSelected == true);
            PseudoClasses.Set(":disabled", Context?.IsDisabled == true);
            PseudoClasses.Set(":outside", Context?.IsInView == false);
            if (change.Property == ContextProperty)
            {
                var oldContext = change.GetOldValue<LunarCalendarCellContext?>();
                var wasVisible = oldContext is { IsHoliday: true } or { IsAdjustedWorkday: true };
                if (wasVisible != IsShowMarker)
                {
                    RaisePropertyChanged(IsShowMarkerProperty, wasVisible, IsShowMarker);
                }
            }
        }

        // Fullscreen selected dates take the active-item colors in dark appearance; see DateViewerCell.
        if (change.Property == ThemeVariantScope.ActualThemeVariantProperty)
        {
            PseudoClasses.Set(DateViewer.DateViewerCell.DarkVariantPseudoClass,
                ThemeVariant.Dark.Equals(change.GetNewValue<ThemeVariant?>()));
        }
    }
}

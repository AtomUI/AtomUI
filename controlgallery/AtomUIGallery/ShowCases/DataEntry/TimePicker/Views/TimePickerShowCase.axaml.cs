using AtomUI.Controls;

namespace AtomUIGallery.ShowCases.TimePicker;

public partial class TimePickerShowCase : GalleryReactiveUserControl<TimePickerViewModel>
{
    public const string LanguageId = nameof(TimePickerShowCase);

    public TimePickerShowCase()
    {
        InitializeComponent();
    }

    private void HandlePickerSizeTypeOptionCheckedChanged(object? sender, OptionCheckedChangedEventArgs args)
    {
        if (DataContext is TimePickerViewModel viewModel)
        {
            viewModel.HandlePickerSizeTypeOptionCheckedChanged(sender, args);
        }
    }

    private void SetBoundSelectedTimeToNoon(object? sender, Avalonia.Interactivity.RoutedEventArgs args)
    {
        if (DataContext is TimePickerViewModel viewModel)
        {
            viewModel.BoundSelectedTime = new TimeOnly(12, 0);
        }
    }

    private void ClearBoundSelectedTime(object? sender, Avalonia.Interactivity.RoutedEventArgs args)
    {
        if (DataContext is TimePickerViewModel viewModel)
        {
            viewModel.BoundSelectedTime = null;
        }
    }

    private void SetBoundSelectedTimeRangeToWorkHours(object? sender, Avalonia.Interactivity.RoutedEventArgs args)
    {
        if (DataContext is TimePickerViewModel viewModel)
        {
            viewModel.BoundRange = new AtomUI.Desktop.Controls.TimeRange(new TimeOnly(9, 0), new TimeOnly(18, 0));
        }
    }

    private void ClearBoundSelectedTimeRange(object? sender, Avalonia.Interactivity.RoutedEventArgs args)
    {
        if (DataContext is TimePickerViewModel viewModel)
        {
            viewModel.BoundRange = null;
        }
    }
}

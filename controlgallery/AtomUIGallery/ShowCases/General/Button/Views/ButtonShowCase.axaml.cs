using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AtomUIGallery.ShowCases.Button;

public partial class ButtonShowCase : GalleryReactiveUserControl<ButtonViewModel>
{
    public const string LanguageId = nameof(ButtonShowCase);

    /// <summary>
    /// Keeps the four size choices compact when their row is at most 380 units wide.
    /// </summary>
    public static IValueConverter OptionGroupSize { get; } =
        new FuncValueConverter<double, CustomizableSizeType>(static width =>
            width <= 380 ? CustomizableSizeType.Small : CustomizableSizeType.Middle);

    public ButtonShowCase()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Applies the checked size to the example buttons.
    /// </summary>
    public void HandleButtonSizeTypeOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        if (ViewModel is { } viewModel)
        {
            var sizeType = args.Index switch
            {
                0 => CustomizableSizeType.Large,
                1 => CustomizableSizeType.Middle,
                2 => CustomizableSizeType.Small,
                3 => CustomizableSizeType.Custom,
                _ => viewModel.ButtonSizeType
            };
            viewModel.ButtonSizeType = sizeType;
        }
    }

    /// <summary>
    /// Applies the checked icon position to the example buttons.
    /// </summary>
    public void HandleButtonIconPlacementOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        if (ViewModel is { } viewModel)
        {
            var iconPlacement = args.Index switch
            {
                0 => ButtonIconPlacement.Start,
                1 => ButtonIconPlacement.End,
                _ => viewModel.ButtonIconPlacement
            };
            viewModel.ButtonIconPlacement = iconPlacement;
        }
    }

    public void HandleLoadingBtnClick(object? sender, RoutedEventArgs args)
    {
        if (sender is AtomUIButton button)
        {
            button.IsLoading = true;
            Dispatcher.UIThread.InvokeAsync(async () =>
            {
                await Task.Delay(TimeSpan.FromSeconds(3));
                button.IsLoading = false;
            });
        }
    }
}

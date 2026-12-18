using AtomUI.Controls;

namespace AtomUIGallery.ShowCases.Expander;

public partial class ExpanderBehaviorShowCase : GalleryReactiveUserControl<ExpanderViewModel>
{
    public ExpanderBehaviorShowCase()
    {
        InitializeComponent();
    }

    private void HandleExpandButtonPosOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        if (DataContext is ExpanderViewModel viewModel)
        {
            viewModel.HandleExpandButtonPosOptionChecked(sender, args);
        }
    }

    private void HandleExpandDirectionOptionChecked(object? sender, OptionCheckedEventArgs args)
    {
        if (DataContext is ExpanderViewModel viewModel)
        {
            viewModel.HandleExpandDirectionOptionChecked(sender, args);
        }
    }
}

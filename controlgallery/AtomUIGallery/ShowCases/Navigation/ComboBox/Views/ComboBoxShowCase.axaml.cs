namespace AtomUIGallery.ShowCases.ComboBox;

public partial class ComboBoxShowCase : GalleryReactiveUserControl<ComboBoxViewModel>
{
    public const string LanguageId = nameof(ComboBoxShowCase);

    public ComboBoxShowCase()
    {
        InitializeComponent();
    }

    private void HandleCitySelectionCommitted(object? sender, EventArgs e)
    {
        if (sender is AtomUI.Desktop.Controls.ComboBox { DataContext: ComboBoxViewModel model })
        {
            model.CityCommitCount++;
        }
    }
}

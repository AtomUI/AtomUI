namespace AtomUIGallery.ShowCases.Statistic;

/// <summary>
/// Demonstrates numeric, animated and time-based statistics.
/// </summary>
public partial class StatisticShowCase : GalleryReactiveUserControl<StatisticViewModel>
{
    /// <summary>
    /// Localization identity for this page.
    /// </summary>
    public const string LanguageId = nameof(StatisticShowCase);

    /// <summary>
    /// Initializes the long-running examples from a common timestamp on each activation.
    /// </summary>
    public StatisticShowCase()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            if (DataContext is StatisticViewModel viewModel)
            {
                var now = DateTime.Now;
                var offset = new TimeSpan(2, 0, 0, 30);
                viewModel.Deadline = now + offset;
                viewModel.Before = now - offset;
            }
        });
    }
}

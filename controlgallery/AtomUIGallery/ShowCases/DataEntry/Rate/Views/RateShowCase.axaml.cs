using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using Avalonia;

namespace AtomUIGallery.ShowCases.Rate;

public partial class RateShowCase : GalleryReactiveUserControl<RateViewModel>
{
    public const string LanguageId = nameof(RateShowCase);

    public RateShowCase()
    {
        InitializeComponent();
        this.WhenActivated(disposables =>
        {
            if (DataContext is RateViewModel viewModel)
            {
                ConfigureLocalizedTooltips(viewModel);

                var languageManager = GalleryLocalization.GetLanguageManager();
                if (languageManager != null)
                {
                    EventHandler<LanguageChangedEventArgs> handler = (_, _) => ConfigureLocalizedTooltips(viewModel);
                    languageManager.LanguageChanged += handler;
                    Disposable.Create(() => languageManager.LanguageChanged -= handler)
                        .DisposeWith(disposables);
                }

                Disposable.Create(() =>
                {
                    viewModel.Tooltips = null;
                }).DisposeWith(disposables);
            }
        });
    }

    private static void ConfigureLocalizedTooltips(RateViewModel viewModel)
    {
        viewModel.Tooltips = new List<string>
        {
            RateShowCaseLanguage.Get(RateShowCaseLangResourceKind.P2TooltipTerrible, "terrible"),
            RateShowCaseLanguage.Get(RateShowCaseLangResourceKind.P2TooltipBad, "bad"),
            RateShowCaseLanguage.Get(RateShowCaseLangResourceKind.P2TooltipNormal, "normal"),
            RateShowCaseLanguage.Get(RateShowCaseLangResourceKind.P2TooltipGood, "good"),
            RateShowCaseLanguage.Get(RateShowCaseLangResourceKind.P2TooltipWonderful, "wonderful"),
        };
        viewModel.RefreshLocalizedState();
    }
}

internal static class RateShowCaseLanguage
{
    public static string Get(RateShowCaseLangResourceKind resourceKind, string fallback)
    {
        if (Application.Current is null)
        {
            return fallback;
        }

        return GalleryLocalization.Get(resourceKind, fallback);
    }

    public static string Format(
        RateShowCaseLangResourceKind resourceKind,
        string fallback,
        params object?[] args)
    {
        return GalleryLocalization.Format(resourceKind, fallback, args);
    }
}

using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using Avalonia;

namespace AtomUIGallery.ShowCases.CheckBox;

/// <summary>
/// Displays the CheckBox examples and refreshes their labels while the page is active.
/// </summary>
public partial class CheckBoxShowCase : GalleryReactiveUserControl<CheckBoxViewModel>
{
    /// <summary>
    /// Identifier of the language catalog used by the page.
    /// </summary>
    public const string LanguageId = nameof(CheckBoxShowCase);

    /// <summary>
    /// Creates the page and registers the activation scope for its language subscription.
    /// </summary>
    public CheckBoxShowCase()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            if (DataContext is CheckBoxViewModel viewModel)
            {
                viewModel.RefreshLocalizedTexts();

                var languageManager = GalleryLocalization.GetLanguageManager();
                if (languageManager != null)
                {
                    EventHandler<LanguageChangedEventArgs> handler = (_, _) => viewModel.RefreshLocalizedTexts();
                    languageManager.LanguageChanged += handler;
                    Disposable.Create(() => languageManager.LanguageChanged -= handler)
                        .DisposeWith(disposables);
                }

                Disposable.Create(() =>
                {
                    viewModel.CheckBoxOptions       = null;
                    viewModel.DefaultCheckBoxOptions = null;
                    viewModel.TwoWayCheckBoxOptions = null;
                    viewModel.TwoWayCheckedOptions  = null;
                }).DisposeWith(disposables);
            }
        });
    }
}

internal static class CheckBoxShowCaseLanguage
{
    public static string Get(CheckBoxShowCaseLangResourceKind resourceKind, string fallback)
    {
        if (Application.Current is null)
        {
            return fallback;
        }

        return GalleryLocalization.Get(resourceKind, fallback);
    }

    public static string Format(
        CheckBoxShowCaseLangResourceKind resourceKind,
        string fallback,
        params object?[] args)
    {
        return GalleryLocalization.Format(resourceKind, fallback, args);
    }
}

using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using AtomUI.Desktop.Controls;

namespace AtomUIGallery.ShowCases.Mentions;

public partial class MentionsShowCase : GalleryReactiveUserControl<MentionsViewModel>
{
    public const string LanguageId = nameof(MentionsShowCase);

    public MentionsShowCase()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            if (DataContext is MentionsViewModel viewModel)
            {
                InitBasicMentionOptions(viewModel);
                InitSemanticPreviewOptions(viewModel);
                InitStyleClassOptions(viewModel);
                viewModel.MentionTriggers          = ["@", "#", "::"];
                viewModel.MentionOptionAsyncLoader = new MentionOptionsAsyncLoader();

                Disposable.Create(() =>
                {
                    viewModel.BasicMentionOptions      = null;
                    viewModel.SemanticPreviewOptions   = null;
                    viewModel.StyleClassOptions        = null;
                    viewModel.MentionTriggers          = null;
                    viewModel.MentionOptionAsyncLoader = null;
                }).DisposeWith(disposables);
            }
        });
    }

    private void InitSemanticPreviewOptions(MentionsViewModel viewModel)
    {
        viewModel.SemanticPreviewOptions =
        [
            new MentionOption { Header = "afc163", Value = "afc163" },
            new MentionOption { Header = "zombieJ", Value = "zombieJ" },
            new MentionOption { Header = "yesmeck", Value = "yesmeck" }
        ];
    }

    private static void InitStyleClassOptions(MentionsViewModel viewModel)
    {
        viewModel.StyleClassOptions =
        [
            new MentionOption { Header = "afc163", Value = "afc163" },
            new MentionOption { Header = "zombieJ", Value = "zombieJ" }
        ];
    }

    private void InitBasicMentionOptions(MentionsViewModel viewModel)
    {
        viewModel.BasicMentionOptions =
        [
            new MentionOption()
            {
                Header = "afc163",
                Value  = "afc163"
            },
            new MentionOption()
            {
                Header = "zombieJ",
                Value  = "zombieJ"
            },
            new MentionOption()
            {
                Header = "yesmeck",
                Value  = "yesmeck"
            }
        ];
    }

    private void HandleAliasPopulating(object? sender, MentionsPopulatingEventArgs e)
    {
        if (sender is AtomUIMentions mentions && e.Predicate is { Length: > 0 } alias &&
            mentions.OptionsSource is { } options &&
            string.Equals(alias, "dev", StringComparison.OrdinalIgnoreCase))
        {
            var team = options.FirstOrDefault(option => option.Header is "engineering");
            if (team != null)
            {
                e.SetOptions([team]);
            }
        }
    }

    private void HandleCandidateTriggered(object? sender, MentionCandidateTriggeredEventArgs e)
    {
        if (sender is AtomUIMentions mentions && DataContext is MentionsViewModel viewModel)
        {
            mentions.OptionsSource = e.TriggerChar switch
            {
                "#" => [new MentionOption { Header = "1.0" }, new MentionOption { Header = "2.0" },
                        new MentionOption { Header = "3.0" }],
                "::" => [new MentionOption { Header = "design" }, new MentionOption { Header = "engineering" }],
                _ => viewModel.BasicMentionOptions
            };
        }
    }
}

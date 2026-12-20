using AtomUI.Controls;
using AtomUI.Controls.Utils;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.DataLoad;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia.Layout;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static IReadOnlyList<PerfScenario> CreateMentionsScenarios()
    {
        return
        [
            new PerfScenario("Mentions.Default.Closed", _ => new Mentions
            {
                Width = 300
            }),
            new PerfScenario("Mentions.OptionsSource.Closed", _ => new Mentions
            {
                Width         = 300,
                OptionsSource = CreateMentionOptions()
            }),
            new PerfScenario("Mentions.AllowClear.Closed", _ => new Mentions
            {
                Width         = 300,
                IsClearButtonEnabled = true,
                OptionsSource = CreateMentionOptions()
            }),
            new PerfScenario("Mentions.AutoSize.Closed", _ => new Mentions
            {
                Width         = 300,
                IsAutoSize    = true,
                OptionsSource = CreateMentionOptions()
            }),
            new PerfScenario("Mentions.AsyncLoader.Closed", _ => new Mentions
            {
                Width              = 300,
                OptionsAsyncLoader = new ImmediateMentionOptionsAsyncLoader()
            }),
            new PerfScenario("Mentions.ContainsFilter.Closed", _ => new Mentions
            {
                Width         = 300,
                Filter        = ValueFilterFactory.BuildFilter(ValueFilterMode.Contains),
                OptionsSource = CreateMentionOptions()
            }),
            new PerfScenario("Mentions.PopupMaterialized", _ => OpenMentionsAfterLoaded(new Mentions
            {
                Width         = 300,
                OptionsSource = CreateMentionOptions()
            })) { CreateWindow = static () => new AtomUI.Desktop.Controls.Window() },
            new PerfScenario("Mentions.GalleryShape", _ => CreateMentionsGalleryShape())
        ];
    }

    private static List<IMentionOption> CreateMentionOptions()
    {
        return
        [
            new MentionOption { Header = "afc163", Value = "afc163" },
            new MentionOption { Header = "zombieJ", Value = "zombieJ" },
            new MentionOption { Header = "yesmeck", Value = "yesmeck" },
            new MentionOption { Header = "AlexSmith42", Value = "AlexSmith42" },
            new MentionOption { Header = "JordanLee86", Value = "JordanLee86" },
            new MentionOption { Header = "TaylorBrown13", Value = "TaylorBrown13" }
        ];
    }

    private static Control CreateMentionsGalleryShape()
    {
        var options = CreateMentionOptions();
        var panel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing     = 10
        };

        panel.Children.Add(new Mentions
        {
            Width         = 300,
            DefaultValue  = "@afc163",
            OptionsSource = options
        });

        panel.Children.Add(new Mentions { Width = 300, StyleVariant = InputControlStyleVariant.Outlined });
        panel.Children.Add(new Mentions { Width = 300, StyleVariant = InputControlStyleVariant.Filled });
        panel.Children.Add(new Mentions { Width = 300, StyleVariant = InputControlStyleVariant.Borderless });
        panel.Children.Add(new Mentions { Width = 300, StyleVariant = InputControlStyleVariant.Underlined });

        panel.Children.Add(new Mentions
        {
            Width              = 300,
            OptionsAsyncLoader = new ImmediateMentionOptionsAsyncLoader()
        });

        panel.Children.Add(new Mentions
        {
            Width         = 300,
            TriggerPrefix = ["@", "#"]
        });

        panel.Children.Add(new Mentions
        {
            Width         = 300,
            IsEnabled     = false,
            OptionsSource = options
        });
        panel.Children.Add(new Mentions
        {
            Width         = 300,
            IsReadOnly    = true,
            OptionsSource = options
        });
        panel.Children.Add(new Mentions
        {
            Width         = 300,
            Placement     = MentionsPlacementMode.Top,
            OptionsSource = options
        });
        panel.Children.Add(new Mentions
        {
            Width         = 300,
            Status        = InputControlStatus.Error,
            DefaultValue  = "@afc163",
            OptionsSource = options
        });
        panel.Children.Add(new Mentions
        {
            Width         = 300,
            Status        = InputControlStatus.Warning,
            DefaultValue  = "@afc163",
            OptionsSource = options
        });
        panel.Children.Add(new Mentions
        {
            Width         = 300,
            IsAutoSize    = true,
            OptionsSource = options
        });
        panel.Children.Add(new Mentions
        {
            Width         = 300,
            IsClearButtonEnabled = true,
            OptionsSource = options
        });
        panel.Children.Add(new Mentions
        {
            Width         = 300,
            IsClearButtonEnabled = true,
            PreferredLines         = 3,
            OptionsSource = options
        });

        return panel;
    }

    private static Mentions OpenMentionsAfterLoaded(Mentions mentions)
    {
        mentions.Loaded += static (sender, _) =>
        {
            var input = ((Mentions)sender!).GetVisualDescendants().OfType<TextArea>().Single();
            input.Focus();
            input.RaiseEvent(new TextInputEventArgs { RoutedEvent = InputElement.TextInputEvent, Text = "@a" });
        };
        return mentions;
    }

    private sealed class ImmediateMentionOptionsAsyncLoader : IMentionOptionsAsyncLoader
    {
        public Task<MentionOptionsLoadResult> LoadAsync(string? context, CancellationToken token)
        {
            return Task.FromResult(new MentionOptionsLoadResult
            {
                StatusCode = RpcStatusCode.Success,
                Data       = CreateMentionOptions()
            });
        }
    }
}

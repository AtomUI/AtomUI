using System.Reactive;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.DataLoad;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Mentions;

public class MentionsViewModel : ReactiveObject, IRoutableViewModel
{
    public static EntityKey ID = "Mentions";

    public IScreen HostScreen { get; }

    public string? UrlPathSegment => ID.ToString();

    private List<IMentionOption>? _basicMentionOptions = [];

    public List<IMentionOption>? BasicMentionOptions
    {
        get => _basicMentionOptions;
        set => this.RaiseAndSetIfChanged(ref _basicMentionOptions, value);
    }

    private IMentionOptionsAsyncLoader? _mentionOptionAsyncLoader;

    public IMentionOptionsAsyncLoader? MentionOptionAsyncLoader
    {
        get => _mentionOptionAsyncLoader;
        set => this.RaiseAndSetIfChanged(ref _mentionOptionAsyncLoader, value);
    }

    private List<IMentionOption>? _semanticPreviewOptions;

    public List<IMentionOption>? SemanticPreviewOptions
    {
        get => _semanticPreviewOptions;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewOptions, value);
    }

    private List<IMentionOption>? _styleClassOptions;

    public List<IMentionOption>? StyleClassOptions
    {
        get => _styleClassOptions;
        set => this.RaiseAndSetIfChanged(ref _styleClassOptions, value);
    }

    private List<string>? _mentionTriggers = [];

    public List<string>? MentionTriggers
    {
        get => _mentionTriggers;
        set => this.RaiseAndSetIfChanged(ref _mentionTriggers, value);
    }

    private string? _boundValue = "@afc163";

    public string? BoundValue
    {
        get => _boundValue;
        set
        {
            if (_boundValue == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _boundValue, value);
            this.RaisePropertyChanged(nameof(BoundValueText));
        }
    }

    public string BoundValueText => string.IsNullOrEmpty(BoundValue) ? "-" : BoundValue;

    public ReactiveCommand<Unit, Unit> SetBoundValueCommand { get; }

    public ReactiveCommand<Unit, Unit> ClearBoundValueCommand { get; }

    public MentionsViewModel(IScreen screen)
    {
        HostScreen              = screen;
        SetBoundValueCommand    = ReactiveCommand.Create(SetBoundValue);
        ClearBoundValueCommand  = ReactiveCommand.Create(ClearBoundValue);
    }

    private void SetBoundValue()
    {
        BoundValue = "@zombieJ";
    }

    private void ClearBoundValue()
    {
        BoundValue = null;
    }

}

internal sealed class MentionOptionsAsyncLoader : IMentionOptionsAsyncLoader
{
    private static readonly string[] Names = ["Alex", "Alice", "Alison", "Jordan", "Morgan", "Riley", "Taylor"];

    public async Task<MentionOptionsLoadResult> LoadAsync(string? context, CancellationToken token)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(600), token);
        return new MentionOptionsLoadResult
        {
            Data = Names.Where(name => name.Contains(context ?? string.Empty, StringComparison.OrdinalIgnoreCase))
                        .Select(name => new MentionOption { Header = name, Value = name })
                        .ToArray()
        };
    }
}

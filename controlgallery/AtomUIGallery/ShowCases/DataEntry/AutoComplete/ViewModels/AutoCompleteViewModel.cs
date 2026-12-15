using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.AutoComplete;

/// <summary>
/// Hosts the input value, loaders and candidate sources used by the AutoComplete examples.
/// </summary>
public class AutoCompleteViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Navigation key for the AutoComplete page.
    /// </summary>
    public static EntityKey ID = "AutoComplete";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    private string? _controlledValue;

    /// <summary>
    /// The text of the controlled example, including free text that has no matching option.
    /// </summary>
    public string? ControlledValue
    {
        get => _controlledValue;
        set => this.RaiseAndSetIfChanged(ref _controlledValue, value);
    }

    private ICompleteOptionsAsyncLoader? _basicOptionsAsyncLoader;

    /// <summary>
    /// Supplies the same suggestions to the plain and bound inputs.
    /// </summary>
    public ICompleteOptionsAsyncLoader? BasicOptionsAsyncLoader
    {
        get => _basicOptionsAsyncLoader;
        set => this.RaiseAndSetIfChanged(ref _basicOptionsAsyncLoader, value);
    }

    private ICompleteOptionsAsyncLoader? _customOptionsAsyncLoader;

    /// <summary>
    /// Builds email suggestions while the input contains no domain.
    /// </summary>
    public ICompleteOptionsAsyncLoader? CustomOptionsAsyncLoader
    {
        get => _customOptionsAsyncLoader;
        set => this.RaiseAndSetIfChanged(ref _customOptionsAsyncLoader, value);
    }

    private ICompleteOptionsAsyncLoader? _customInputOptionsAsyncLoader;

    /// <summary>
    /// Keeps line breaks in the value and displays a single-line label.
    /// </summary>
    public ICompleteOptionsAsyncLoader? CustomInputOptionsAsyncLoader
    {
        get => _customInputOptionsAsyncLoader;
        set => this.RaiseAndSetIfChanged(ref _customInputOptionsAsyncLoader, value);
    }

    private ICompleteOptionsAsyncLoader? _uncertainCategoryOptionsAsyncLoader;

    /// <summary>
    /// Supplies search results with labels that need no further local filtering.
    /// </summary>
    public ICompleteOptionsAsyncLoader? UncertainCategoryOptionsAsyncLoader
    {
        get => _uncertainCategoryOptionsAsyncLoader;
        set => this.RaiseAndSetIfChanged(ref _uncertainCategoryOptionsAsyncLoader, value);
    }

    private List<IAutoCompleteOption>? _certainCategoryOptions;

    /// <summary>
    /// Category headings and selectable entries in display order.
    /// </summary>
    public List<IAutoCompleteOption>? CertainCategoryOptions
    {
        get => _certainCategoryOptions;
        set => this.RaiseAndSetIfChanged(ref _certainCategoryOptions, value);
    }

    private List<IAutoCompleteOption>? _filterCaseOptions;

    /// <summary>
    /// Street names for case-insensitive substring matching.
    /// </summary>
    public List<IAutoCompleteOption>? FilterCaseOptions
    {
        get => _filterCaseOptions;
        set => this.RaiseAndSetIfChanged(ref _filterCaseOptions, value);
    }

    private List<IAutoCompleteOption>? _semanticPreviewOptions;

    /// <summary>
    /// Candidates kept visible while inspecting popup parts.
    /// </summary>
    public List<IAutoCompleteOption>? SemanticPreviewOptions
    {
        get => _semanticPreviewOptions;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewOptions, value);
    }

    private List<IAutoCompleteOption>? _styleClassOptions;

    /// <summary>
    /// Candidates shared by the two examples of semantic styles.
    /// </summary>
    public List<IAutoCompleteOption>? StyleClassOptions
    {
        get => _styleClassOptions;
        set => this.RaiseAndSetIfChanged(ref _styleClassOptions, value);
    }

    /// <summary>
    /// Creates the page on its navigation host.
    /// </summary>
    public AutoCompleteViewModel(IScreen screen)
    {
        HostScreen = screen;
    }
}

/// <summary>
/// Shared mockVal logic of the antd basic, status, variant, allowClear and custom demos:
/// the input text yields the three options [text, text repeated twice, text repeated three times].
/// </summary>
public class MockValOptionsAsyncLoader : ICompleteOptionsAsyncLoader
{
    /// <inheritdoc />
    public Task<CompleteOptionsLoadResult> LoadAsync(string? context, CancellationToken token)
    {
        List<IAutoCompleteOption> data = [];
        if (!string.IsNullOrWhiteSpace(context))
        {
            for (var repeat = 1; repeat <= 3; repeat++)
            {
                var value = string.Concat(Enumerable.Repeat(context, repeat));
                data.Add(new AutoCompleteOption()
                {
                    Header  = value.Replace("\r\n", " ").Replace("\n", " "),
                    Content = value
                });
            }
        }
        return Task.FromResult(new CompleteOptionsLoadResult()
        {
            StatusCode = RpcStatusCode.Success,
            Data       = data
        });
    }
}

/// <summary>
/// antd options demo: builds the value@domain email options from the input text.
/// </summary>
public class EmailOptionsAsyncLoader : ICompleteOptionsAsyncLoader
{
    private static readonly string[] Suffixes = ["gmail.com", "163.com", "qq.com"];

    /// <inheritdoc />
    public Task<CompleteOptionsLoadResult> LoadAsync(string? context, CancellationToken token)
    {
        List<IAutoCompleteOption> data = [];
        if (!string.IsNullOrWhiteSpace(context) && !context.Contains('@'))
        {
            foreach (var suffix in Suffixes)
            {
                var value = $"{context}@{suffix}";
                data.Add(new AutoCompleteOption()
                {
                    Header  = value,
                    Content = value
                });
            }
        }
        return Task.FromResult(new CompleteOptionsLoadResult()
        {
            Data = data
        });
    }
}

/// <summary>
/// Returns ranked labels whose display text differs from the value inserted into the search field.
/// </summary>
public class UncertainCategoryOptionsAsyncLoader : ICompleteOptionsAsyncLoader
{
    /// <inheritdoc />
    public Task<CompleteOptionsLoadResult> LoadAsync(string? context, CancellationToken token)
    {
        List<IAutoCompleteOption> data = [];

        if (!string.IsNullOrWhiteSpace(context))
        {
            var count = Random.Shared.Next(1, 5);
            for (var i = 0; i < count; i++)
            {
                var newValue = $"{context}{i}";
                data.Add(new CustomAutoCompleteOption()
                {
                    Header      = $"Found {context} on {newValue}",
                    Content     = newValue,
                    ResultCount = Random.Shared.Next(100, 200)
                });
            }
        }

        return Task.FromResult(new CompleteOptionsLoadResult()
        {
            Data = data
        });
    }
}

/// <summary>
/// A search result with a count displayed beside its label.
/// </summary>
public record CustomAutoCompleteOption : AutoCompleteOption
{
    /// <summary>
    /// Number of results represented by the suggestion.
    /// </summary>
    public int ResultCount { get; set; }
}

/// <summary>
/// Grouped options of the antd certain-category demo: an item with IsGroupHeader true renders as the
/// category title row; every other item renders a title and a citation count.
/// </summary>
public record CategoryAutoCompleteOption : AutoCompleteOption
{
    /// <summary>
    /// Shows the category heading instead of a citation count.
    /// </summary>
    public bool IsGroupHeader { get; init; }

    /// <summary>
    /// Shows the selectable entry layout.
    /// </summary>
    public bool IsGroupItem => !IsGroupHeader;

    /// <summary>
    /// Citation count shown for an entry in the category.
    /// </summary>
    public int ReferenceCount { get; init; }
}

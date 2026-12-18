using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Reactive;
using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.Select;

/// <summary>
/// Selection data and binding commands for the Select gallery page.
/// </summary>
public class SelectViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Route key used by gallery navigation.
    /// </summary>
    public static EntityKey ID = "Select";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    private List<SelectOption>? _randomOptions;

    /// <summary>
    /// Generated options shared by the multiple-selection and tag examples.
    /// </summary>
    public List<SelectOption>? RandomOptions
    {
        get => _randomOptions;
        set => this.RaiseAndSetIfChanged(ref _randomOptions, value);
    }

    private List<ISelectOption>? _basicSelectedOptions = [];

    /// <summary>
    /// People and disabled entries for the basic and binding examples.
    /// </summary>
    public List<ISelectOption>? BasicSelectedOptions
    {
        get => _basicSelectedOptions;
        set => this.RaiseAndSetIfChanged(ref _basicSelectedOptions, value);
    }

    private List<ISelectOption>? _defaultSelectedOptions;

    /// <summary>
    /// Initial choices for the multiple-selection example.
    /// </summary>
    public List<ISelectOption>? DefaultSelectedOptions
    {
        get => _defaultSelectedOptions;
        set => this.RaiseAndSetIfChanged(ref _defaultSelectedOptions, value);
    }

    private ISelectOption? _defaultSelectedOption;

    /// <summary>
    /// Initial choice for the single-selection example.
    /// </summary>
    public ISelectOption? DefaultSelectedOption
    {
        get => _defaultSelectedOption;
        set => this.RaiseAndSetIfChanged(ref _defaultSelectedOption, value);
    }

    private ISelectOption? _boundSelectedOption;

    /// <summary>
    /// Single value edited by the binding example and its commands.
    /// </summary>
    public ISelectOption? BoundSelectedOption
    {
        get => _boundSelectedOption;
        set
        {
            this.RaiseAndSetIfChanged(ref _boundSelectedOption, value);
            this.RaisePropertyChanged(nameof(BoundSelectedOptionText));
        }
    }

    private IList<ISelectOption>? _boundSelectedOptions;
    private INotifyCollectionChanged? _boundSelectedOptionsCollectionChangedSource;

    /// <summary>
    /// Selected values observed by the binding example, including edits made in place.
    /// </summary>
    public IList<ISelectOption>? BoundSelectedOptions
    {
        get => _boundSelectedOptions;
        set
        {
            if (ReferenceEquals(_boundSelectedOptions, value))
            {
                this.RaisePropertyChanged(nameof(BoundSelectedOptionsText));
                return;
            }

            if (_boundSelectedOptionsCollectionChangedSource != null)
            {
                _boundSelectedOptionsCollectionChangedSource.CollectionChanged -= HandleBoundSelectedOptionsCollectionChanged;
            }

            this.RaiseAndSetIfChanged(ref _boundSelectedOptions, value);

            _boundSelectedOptionsCollectionChangedSource = value as INotifyCollectionChanged;
            if (_boundSelectedOptionsCollectionChangedSource != null)
            {
                _boundSelectedOptionsCollectionChangedSource.CollectionChanged += HandleBoundSelectedOptionsCollectionChanged;
            }
            this.RaisePropertyChanged(nameof(BoundSelectedOptionsText));
        }
    }

    /// <summary>
    /// Label beside the bound single choice, or a dash when cleared.
    /// </summary>
    public string BoundSelectedOptionText => BoundSelectedOption?.Header?.ToString() ?? "-";

    /// <summary>
    /// Labels of the bound choices in selection order.
    /// </summary>
    public string BoundSelectedOptionsText => BoundSelectedOptions is { Count: > 0 }
        ? string.Join(", ", BoundSelectedOptions.Select(option => option.Header?.ToString()))
        : "-";

    private List<ISelectOption>? _singleLucyOptions;

    /// <summary>
    /// Single-entry source for examples that only offer Lucy.
    /// </summary>
    public List<ISelectOption>? SingleLucyOptions
    {
        get => _singleLucyOptions;
        set => this.RaiseAndSetIfChanged(ref _singleLucyOptions, value);
    }

    /// <summary>
    /// Searches by display name or identifier and simulates a cancellable service request.
    /// </summary>
    public SelectOptionsProvider FindPeople => async (filterValue, cancellationToken) =>
    {
        await Task.Delay(250, cancellationToken);
        var search = filterValue?.ToString() ?? string.Empty;
        return SearchOptions?.Where(option =>
            option.Header?.ToString()?.Contains(search, StringComparison.OrdinalIgnoreCase) == true ||
            option.Content?.ToString()?.Contains(search, StringComparison.OrdinalIgnoreCase) == true).ToArray() ?? [];
    };

    private List<ISelectOption>? _searchOptions;

    /// <summary>
    /// People offered by the search examples.
    /// </summary>
    public List<ISelectOption>? SearchOptions
    {
        get => _searchOptions;
        set => this.RaiseAndSetIfChanged(ref _searchOptions, value);
    }

    private List<CustomOption>? _customCountryOptions;

    /// <summary>
    /// Countries with flags and localized names for the option template.
    /// </summary>
    public List<CustomOption>? CustomCountryOptions
    {
        get => _customCountryOptions;
        set => this.RaiseAndSetIfChanged(ref _customCountryOptions, value);
    }

    private List<ISelectOption>? _groupedPersonOptions;

    /// <summary>
    /// People grouped by job role.
    /// </summary>
    public List<ISelectOption>? GroupedPersonOptions
    {
        get => _groupedPersonOptions;
        set => this.RaiseAndSetIfChanged(ref _groupedPersonOptions, value);
    }

    private List<ISelectOption>? _variantOptions;

    /// <summary>
    /// Shared choices for comparing the four input styles.
    /// </summary>
    public List<ISelectOption>? VariantOptions
    {
        get => _variantOptions;
        set => this.RaiseAndSetIfChanged(ref _variantOptions, value);
    }

    private List<ISelectOption>? _hideSelectedOptions;

    /// <summary>
    /// Choices that disappear from the dropdown while selected.
    /// </summary>
    public List<ISelectOption>? HideSelectedOptions
    {
        get => _hideSelectedOptions;
        set => this.RaiseAndSetIfChanged(ref _hideSelectedOptions, value);
    }

    private List<ISelectOption>? _maxCountLimitedOptions;

    /// <summary>
    /// Options used to demonstrate the maximum selection count.
    /// </summary>
    public List<ISelectOption>? MaxCountLimitedOptions
    {
        get => _maxCountLimitedOptions;
        set => this.RaiseAndSetIfChanged(ref _maxCountLimitedOptions, value);
    }

    private List<ISelectOption>? _prefixSuffixOptions;

    /// <summary>
    /// Choices for fields with leading or trailing content.
    /// </summary>
    public List<ISelectOption>? PrefixSuffixOptions
    {
        get => _prefixSuffixOptions;
        set => this.RaiseAndSetIfChanged(ref _prefixSuffixOptions, value);
    }

    private List<SelectOption>? _maxTagCountOptions;

    /// <summary>
    /// Generated labels for the fixed and responsive overflow examples.
    /// </summary>
    public List<SelectOption>? MaxTagCountOptions
    {
        get => _maxTagCountOptions;
        set => this.RaiseAndSetIfChanged(ref _maxTagCountOptions, value);
    }

    private CustomizableSizeType _selectSizeType = CustomizableSizeType.Middle;

    /// <summary>
    /// Size shared by both controls in the size example.
    /// </summary>
    public CustomizableSizeType SelectSizeType
    {
        get => _selectSizeType;
        set => this.RaiseAndSetIfChanged(ref _selectSizeType, value);
    }

    private ISelectOptionsAsyncLoader? _selectOptionsAsyncLoader;

    /// <summary>
    /// Loader used to demonstrate opening a dropdown after an asynchronous request.
    /// </summary>
    public ISelectOptionsAsyncLoader? SelectOptionsAsyncLoader
    {
        get => _selectOptionsAsyncLoader;
        set => this.RaiseAndSetIfChanged(ref _selectOptionsAsyncLoader, value);
    }

    private List<ISelectOption>? _semanticPreviewOptions;

    /// <summary>
    /// Candidate data for the semantic preview.
    /// </summary>
    public List<ISelectOption>? SemanticPreviewOptions
    {
        get => _semanticPreviewOptions;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewOptions, value);
    }

    private IList<ISelectOption>? _semanticPreviewSelectedOptions;

    /// <summary>
    /// Selected tags displayed in the semantic preview.
    /// </summary>
    public IList<ISelectOption>? SemanticPreviewSelectedOptions
    {
        get => _semanticPreviewSelectedOptions;
        set => this.RaiseAndSetIfChanged(ref _semanticPreviewSelectedOptions, value);
    }

    private List<ISelectOption>? _styleClassOptions;

    /// <summary>
    /// Candidate data for the custom semantic styles.
    /// </summary>
    public List<ISelectOption>? StyleClassOptions
    {
        get => _styleClassOptions;
        set => this.RaiseAndSetIfChanged(ref _styleClassOptions, value);
    }

    /// <summary>
    /// Creates the binding commands for the gallery navigation screen.
    /// </summary>
    public SelectViewModel(IScreen screen)
    {
        HostScreen = screen;
        SetBoundSelectedOptionCommand  = ReactiveCommand.Create(SetBoundSelectedOption);
        ClearBoundSelectedOptionCommand = ReactiveCommand.Create(ClearBoundSelectedOption);
        SetBoundSelectedOptionsCommand = ReactiveCommand.Create(SetBoundSelectedOptions);
        ClearBoundSelectedOptionsCommand = ReactiveCommand.Create(ClearBoundSelectedOptions);
    }

    /// <summary>
    /// Assigns the second person to the single-selection field.
    /// </summary>
    public ReactiveCommand<Unit, Unit> SetBoundSelectedOptionCommand { get; }

    /// <summary>
    /// Clears the bound single value.
    /// </summary>
    public ReactiveCommand<Unit, Unit> ClearBoundSelectedOptionCommand { get; }

    /// <summary>
    /// Selects the first and third people, reusing an observable collection when available.
    /// </summary>
    public ReactiveCommand<Unit, Unit> SetBoundSelectedOptionsCommand { get; }

    /// <summary>
    /// Clears the selected values through the view model.
    /// </summary>
    public ReactiveCommand<Unit, Unit> ClearBoundSelectedOptionsCommand { get; }

    private void SetBoundSelectedOption()
    {
        if (BasicSelectedOptions is { Count: > 1 })
        {
            BoundSelectedOption = BasicSelectedOptions[1];
        }
    }

    private void ClearBoundSelectedOption()
    {
        BoundSelectedOption = null;
    }

    private void SetBoundSelectedOptions()
    {
        if (BasicSelectedOptions is not { Count: > 2 })
        {
            return;
        }

        if (BoundSelectedOptions is ObservableCollection<ISelectOption> collection)
        {
            collection.Clear();
            collection.Add(BasicSelectedOptions[0]);
            collection.Add(BasicSelectedOptions[2]);
        }
        else
        {
            BoundSelectedOptions = new ObservableCollection<ISelectOption>
            {
                BasicSelectedOptions[0],
                BasicSelectedOptions[2]
            };
        }
    }

    private void ClearBoundSelectedOptions()
    {
        if (BoundSelectedOptions is ObservableCollection<ISelectOption> collection)
        {
            collection.Clear();
        }
        else
        {
            BoundSelectedOptions = new ObservableCollection<ISelectOption>();
        }
    }

    private void HandleBoundSelectedOptionsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        this.RaisePropertyChanged(nameof(BoundSelectedOptionsText));
    }

}

/// <summary>
/// Simulates a cancellable request for localized options.
/// </summary>
public class SelectOptionsAsyncLoader : ISelectOptionsAsyncLoader
{
    /// <inheritdoc />
    public async Task<SelectOptionsLoadResult> LoadAsync(object? context, CancellationToken token)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(600), token);
        var options = new List<ISelectOption>();
        options.Add(new SelectOption()
        {
            Header  = SelectShowCaseLanguage.Get(SelectShowCaseLangResourceKind.P2HeaderJack, "Jack"),
            Content = "jack"
        });
        options.Add(new SelectOption()
        {
            Header  = SelectShowCaseLanguage.Get(SelectShowCaseLangResourceKind.P2HeaderLucy, "Lucy"),
            Content = "lucy"
        });
        options.Add(new SelectOption()
        {
            Header  = SelectShowCaseLanguage.Get(SelectShowCaseLangResourceKind.P2HeaderYiminghe, "Yiminghe"),
            Content = "yiminghe"
        });
        options.Add(new SelectOption()
        {
            Header    = SelectShowCaseLanguage.Get(SelectShowCaseLangResourceKind.P2HeaderDisabled, "Disabled"),
            Content   = "disabled",
            IsEnabled = false
        });
        return new SelectOptionsLoadResult()
        {
            Data       = options,
            StatusCode = RpcStatusCode.Success
        };
    }
}

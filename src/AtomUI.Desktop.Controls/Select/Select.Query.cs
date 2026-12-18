using AtomUI.Controls;
using Avalonia;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

public partial class Select
{
    /// <summary>
    /// Identifies the <see cref="OptionsProvider" /> property.
    /// </summary>
    public static readonly StyledProperty<SelectOptionsProvider?> OptionsProviderProperty =
        AvaloniaProperty.Register<Select, SelectOptionsProvider?>(nameof(OptionsProvider));

    /// <summary>
    /// Identifies the <see cref="QueryDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan> QueryDelayProperty =
        AvaloniaProperty.Register<Select, TimeSpan>(nameof(QueryDelay), validate: static value => value >= TimeSpan.Zero);

    /// <summary>
    /// An optional query delegate. When set, it supplies candidates in display order and takes precedence
    /// over <see cref="Populating" /> and the initial collection loader. Results leave the source intact.
    /// </summary>
    public SelectOptionsProvider? OptionsProvider
    {
        get => GetValue(OptionsProviderProperty);
        set => SetValue(OptionsProviderProperty, value);
    }

    /// <summary>
    /// The interval to wait after an edit before starting an external query. Defaults to zero.
    /// Changes during this interval supersede the previous query.
    /// </summary>
    public TimeSpan QueryDelay
    {
        get => GetValue(QueryDelayProperty);
        set => SetValue(QueryDelayProperty, value);
    }

    /// <summary>
    /// Raised for a new search when no provider is configured. Supply options during the event or
    /// leave the request unanswered to use the local collection.
    /// </summary>
    public event EventHandler<SelectPopulatingEventArgs>? Populating;

    /// <summary>
    /// Raised after a current, successful query, including one that returns no options.
    /// </summary>
    public event EventHandler<SelectPopulatedEventArgs>? Populated;

    private CancellationTokenSource? _query;
    private IReadOnlyList<ISelectOption>? _queryOptions;
    private Dictionary<EntityKey, ISelectOption>? _optionsByKey;
    private int _queryRevision;

    private void CancelQuery()
    {
        ++_queryRevision;
        if (_query is not { } pending)
        {
            return;
        }

        _query = null;
        IsLoading = false;
        pending.Cancel();
    }

    private void RefreshQuery()
    {
        if (!_candidateListActivated || !IsDropDownOpen || _candidateList is null)
        {
            return;
        }

        var revision = _queryRevision + 1;
        CancelQuery();
        if (revision != _queryRevision || !_candidateListActivated || !IsDropDownOpen)
        {
            return;
        }

        if (OptionsProvider is null && Populating is null)
        {
            ApplyQueryResult(null, FilterValue, revision);
            return;
        }

        var request = new CancellationTokenSource();
        _query = request;
        _ = RunQueryAsync(request, FilterValue, revision);
    }

    private async Task RunQueryAsync(CancellationTokenSource request, object? filterValue, int revision)
    {
        using (request)
        {
            var token = request.Token;
            IReadOnlyList<ISelectOption>? options = null;
            SelectOptionsLoadResult? outcome = null;
            try
            {
                if (QueryDelay > TimeSpan.Zero)
                {
                    PreparePendingQuery(revision);
                    await Dispatcher.AwaitWithPriority(Task.Delay(QueryDelay, token), DispatcherPriority.Normal);
                }
                if (!ReferenceEquals(request, _query))
                {
                    return;
                }
                if (QueryTimeout > TimeSpan.Zero)
                {
                    request.CancelAfter(QueryTimeout);
                }
                Task<IReadOnlyList<ISelectOption>>? pending;
                if (OptionsProvider is { } provider)
                {
                    pending = provider(filterValue, token) ??
                              throw new InvalidOperationException("The options provider returned no task.");
                }
                else
                {
                    var args = new SelectPopulatingEventArgs(filterValue, token);
                    try
                    {
                        Populating?.Invoke(this, args);
                    }
                    finally
                    {
                        args.Complete();
                    }
                    options = args.Options;
                    pending = args.PendingOptions;
                }

                if (pending is not null)
                {
                    if (ReferenceEquals(request, _query))
                    {
                        PreparePendingQuery(revision);
                    }
                    if (!pending.IsCompleted)
                    {
                        await Dispatcher.AwaitWithPriority(pending.WaitAsync(token), DispatcherPriority.Normal);
                    }
                    var result = await pending;
                    token.ThrowIfCancellationRequested();
                    options = Array.AsReadOnly(result.ToArray());
                    outcome = new SelectOptionsLoadResult { Data = options };
                }
            }
            catch (OperationCanceledException)
            {
                outcome = new SelectOptionsLoadResult
                {
                    StatusCode = token.IsCancellationRequested ? RpcStatusCode.Timeout : RpcStatusCode.Cancelled
                };
            }
            catch (Exception error)
            {
                outcome = new SelectOptionsLoadResult { StatusCode = RpcStatusCode.Unknown, UserFriendlyMessage = error.Message };
            }

            if (!ReferenceEquals(request, _query))
            {
                return;
            }
            _query = null;
            IsLoading = false;
            if (revision != _queryRevision || !IsDropDownOpen)
            {
                return;
            }
            if (outcome is not null)
            {
                NotifyOptionsLoaded(new SelectOptionsLoadedEventArgs(OptionsAsyncLoadContext, outcome, filterValue));
            }
            if (outcome is { IsSuccess: false })
            {
                SetCandidateOptions(Array.Empty<ISelectOption>(), revision);
            }
            else
            {
                ApplyQueryResult(options, filterValue, revision);
            }
        }
    }

    private void PreparePendingQuery(int revision)
    {
        if (revision != _queryRevision || IsLoading)
        {
            return;
        }
        IsLoading = true;
        SetCandidateOptions(Array.Empty<ISelectOption>(), revision);
    }

    private void ApplyQueryResult(IReadOnlyList<ISelectOption>? options, object? filterValue, int revision)
    {
        if (!SetCandidateOptions(options, revision) || _candidateList is not { } list)
        {
            return;
        }

        var text = filterValue?.ToString();
        if (Mode == SelectMode.Tags && list.TotalItemCount == 0 && !string.IsNullOrWhiteSpace(text))
        {
            var tag = new SelectOption { Header = text, Content = text, IsDynamicAdded = true };
            if (options is null)
            {
                AddRuntimeDynamicOption(tag);
            }
            else
            {
                SetCandidateOptions([tag], revision);
            }
            _addNewOption = tag;
            list.TrySetActiveItem(tag);
        }
        else if (IsDefaultActiveFirstOption && list.ActiveIndex < 0)
        {
            list.ActivateFirstOption();
        }

        if (revision == _queryRevision && Populated is { } populated)
        {
            populated(this, new SelectPopulatedEventArgs(filterValue, list.GetCandidateSnapshot()));
        }
    }

    private bool SetCandidateOptions(IReadOnlyList<ISelectOption>? options, int revision)
    {
        if (revision != _queryRevision || _candidateList is not { } list)
        {
            return false;
        }

        var previousSource = list.ItemsSource;
        ++_candidateUpdateDepth;
        try
        {
            if (_addNewOption is { } previous)
            {
                _addNewOption = null;
                if (SelectedOptions?.Contains(previous, ReferenceEqualityComparer.Instance) != true)
                {
                    RemoveRuntimeDynamicOption(previous);
                }
            }
            list.ClearActiveCandidate();
            if (_queryOptions is not null && options is null)
            {
                list.ItemsSource = null;
            }
            _queryOptions = options;
            _optionsByKey = null;
            if (options is null)
            {
                ConfigureLocalFilter();
                list.ItemsSource = _effectiveOptions;
            }
            else
            {
                // Provider and event results already have a defined order. They must never be
                // processed by the local filter or sent back to the business collection.
                list.Filter = null;
                list.FilterValue = null;
                list.IsGroupEnabled = false;
                list.ItemsSource = options;
            }
        }
        finally
        {
            --_candidateUpdateDepth;
        }
        if (!ReferenceEquals(previousSource, list.ItemsSource))
        {
            SyncSelectionToCandidateList();
        }
        return revision == _queryRevision && ReferenceEquals(list, _candidateList);
    }

    private void ConfigureLocalFilter()
    {
        if (_candidateList is not { } list)
        {
            return;
        }
        list.FilterValueSelector = FilterValueSelector;
        list.Filter = Filter;
        list.FilterValue = FilterValue;
        list.IsGroupEnabled = IsGroupEnabled;
    }

    private ISelectOption ResolveQueryOption(ISelectOption selected)
    {
        if (_queryOptions is null || selected.ItemKey is not { } key)
        {
            return selected;
        }
        if (_optionsByKey is null)
        {
            _optionsByKey = new Dictionary<EntityKey, ISelectOption>();
            foreach (var option in _queryOptions)
            {
                if (option.ItemKey is { } itemKey)
                {
                    _optionsByKey.TryAdd(itemKey, option);
                }
            }
        }

        return _optionsByKey.GetValueOrDefault(key, selected);
    }

    private ISelectOption ResolveSelectedOption(ISelectOption candidate)
    {
        if (_queryOptions is not null && candidate.ItemKey is { } key &&
            SelectedOptions is { Count: > 0 } selected)
        {
            foreach (var item in selected)
            {
                if (item.ItemKey is { } itemKey && itemKey.Equals(key))
                {
                    return item;
                }
            }
        }
        return candidate;
    }
}

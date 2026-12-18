using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Desktop.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using AvaloniaTextBox = Avalonia.Controls.TextBox;

namespace AtomUI.Desktop.Controls;

public abstract partial class AbstractAutoComplete
{
    private IReadOnlyList<IAutoCompleteOption>? _view;

    private void ConnectEditor()
    {
        if (InputBox is { } input)
        {
            // TextChanged observes the final selection after editing. A two-way template binding
            // would also send back the transient text of a selection replacement.
            input.TextChanged += HandleTextChanged;
            WriteEditorText(Value);
        }
        if (IsDropDownOpen)
        {
            StartQuery(QueryOrigin.Open, Value);
        }
        else if (IsPopupPinnedOpen)
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
        }
    }

    private void DisconnectEditor()
    {
        if (InputBox != null)
        {
            InputBox.TextChanged -= HandleTextChanged;
        }
        _popupLayoutTokens?.Dispose();
        _popupLayoutTokens = null;
        PseudoClasses.Set(StdPseudoClass.Pressed, false);
    }

    private void ReleaseTemplate()
    {
        DisconnectEditor();
        CancelQuery();
        ReleaseOpenSubscriptions();
        if (InputBox != null)
        {
            InputBox.PropertyChanged -= HandleEditorPropertyChanged;
            InputBox = null;
        }
        if (_candidateList != null)
        {
            _candidateList.Committed -= HandleCandidateListCommitted;
            _candidateList.Canceled -= HandleCandidateListCanceled;
            _candidateList.ItemsSource = null;
            _candidateList = null;
        }
        if (_popup != null)
        {
            _popup.Opened -= HandlePopupOpened;
            _popup.Closed -= HandlePopupClosed;
            _popup.OverlayInputPassThroughElement = null;
            _popup.CloseForLifecycle();
            _popup = null;
        }
        _view = null;
    }

    private void HandleEditorPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (!ReferenceEquals(sender, InputBox))
        {
            return;
        }
        if (e.Property == TemplatedParentProperty && e.NewValue == null)
        {
            ReleaseTemplate();
        }
        else if (e.Property == AbstractTextInput.IsComposingProperty && e.GetNewValue<bool>())
        {
            Dismiss();
        }
        else if (e.Property == AvaloniaTextBox.TextProperty && IsLoading &&
                 !SameText(InputBox?.Text, Value))
        {
            // Invalidate immediately, before a queued loader continuation can publish the old text.
            CancelQuery();
        }
    }

    private static bool SameText(string? left, string? right) =>
        string.Equals(left ?? string.Empty, right ?? string.Empty, StringComparison.Ordinal);

    private void HandleTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (ReferenceEquals(sender, InputBox) && InputBox is { } input &&
            input is not AbstractTextInput { IsComposing: true } && !SameText(Value, input.Text))
        {
            SetCurrentValue(ValueProperty, input.Text);
        }
    }

    private void WriteEditorText(string? value)
    {
        if (InputBox is { } input && !SameText(input.Text, value))
        {
            input.SetCurrentValue(AvaloniaTextBox.TextProperty, value ?? string.Empty);
            if (!SameText(input.Text, value) && Value == value)
            {
                // MaxLength may have shortened the text in the shared editor.
                SetCurrentValue(ValueProperty, input.Text);
            }
        }
    }

    private void HandleValueChanged(string? previous)
    {
        var value = Value;
        var edited = InputBox is { } input && SameText(value, input.Text);
        var fromSelection = SelectedOption is { } selected && GetCommitText(selected) == value;
        if (!fromSelection)
        {
            CancelQuery();
            SetCurrentValue(SelectedOptionProperty, null);
        }
        if (Value != value)
        {
            return;
        }
        WriteEditorText(value);
        if (Value != value)
        {
            return;
        }
        var version = _queryId;
        NotifyValueChanged(new CompleteValueChangedEventArgs(value, ValueChangedEvent));
        _formValueChanged?.Invoke(this, EventArgs.Empty);
        if (fromSelection || version != _queryId || Value != value || !this.IsAttachedToVisualTree())
        {
            return;
        }
        var origin = edited ? QueryOrigin.Edit : QueryOrigin.Value;
        if (edited && IsCompletionEnabled && value?.Length > (previous?.Length ?? 0))
        {
            origin = QueryOrigin.Complete;
        }
        StartQuery(origin, value);
    }

    private void HandleSelectionChanged(IAutoCompleteOption? previous)
    {
        var selected = SelectedOption;
        if (selected != null)
        {
            if (IsLoading)
            {
                CancelQuery();
            }
            var text = GetCommitText(selected);
            if (!SameText(Value, text))
            {
                SetCurrentValue(ValueProperty, text);
                ClearTextSelection();
            }
        }
        if (ReferenceEquals(selected, SelectedOption))
        {
            NotifySelectionChanged(new SelectionChangedEventArgs(SelectionChangedEvent,
                previous == null ? Array.Empty<object>() : new object[] { previous },
                selected == null ? Array.Empty<object>() : new object[] { selected }));
        }
    }

    private static string? GetCommitText(IAutoCompleteOption option) =>
        option.Content?.ToString() ?? option.Header?.ToString() ?? option.ItemKey?.ToString();

    private void ClearTextSelection()
    {
        if (InputBox is { } input)
        {
            input.SelectionStart = input.SelectionEnd = input.Text?.Length ?? 0;
        }
    }

    private void ReplaceSource()
    {
        if (_options == null)
        {
            return;
        }
        // ItemCollection reports removal and addition for a single source replacement.
        _options.CollectionChanged -= HandleOptionsChanged;
        try
        {
            _options.SetItemsSource(OptionsSource);
        }
        finally
        {
            _options.CollectionChanged += HandleOptionsChanged;
        }
        LocalItemsChanged();
    }

    private void HandleOptionsChanged(object? sender, NotifyCollectionChangedEventArgs e) => LocalItemsChanged();

    private void LocalItemsChanged()
    {
        if (OptionsAsyncLoader != null || _hasSubmittedOptions)
        {
            return;
        }
        if (SelectedOption != null && !Options.Contains(SelectedOption))
        {
            SetCurrentValue(SelectedOptionProperty, null);
        }
        RefreshLocalQuery();
    }

    private void RefreshLocalQuery()
    {
        if (!_hasSubmittedOptions && OptionsAsyncLoader == null && _queryOrigin != QueryOrigin.None && !IsLoading)
        {
            PublishLocal(++_queryId);
        }
    }

    private void PublishLocal(long request)
    {
        var items = Options;
        var filter = Filter;
        var selector = FilterValueSelector;
        var query = FilterValue ?? string.Empty;
        var previous = _view;
        List<IAutoCompleteOption>? matches = null;
        int count = 0;
        for (var i = 0; i < items.Count; i++)
        {
            if (items[i] is not IAutoCompleteOption option)
            {
                continue;
            }
            if (filter != null && query.Length != 0)
            {
                var key = selector != null ? selector(option) : option.Header?.ToString() ?? GetCommitText(option);
                var included = filter.Filter(key, query);
                if (request != _queryId)
                {
                    return;
                }
                if (!included)
                {
                    continue;
                }
            }
            // Copy only after the first difference. Equal records may be distinct selectable rows.
            if (matches == null && (previous == null || count >= previous.Count ||
                                    !ReferenceEquals(previous[count], option)))
            {
                matches = new List<IAutoCompleteOption>(count + 1);
                for (var j = 0; j < count; j++)
                {
                    matches.Add(previous![j]);
                }
            }
            matches?.Add(option);
            count++;
        }
        IReadOnlyList<IAutoCompleteOption> view = matches != null ? matches.AsReadOnly()
            : count == 0 ? Array.Empty<IAutoCompleteOption>()
            : count == previous!.Count ? previous : Array.AsReadOnly(previous.Take(count).ToArray());
        PublishView(request, view);
    }

    private void ClearView()
    {
        _view = null;
        if (_candidateList != null)
        {
            _candidateList.ItemsSource = null;
            _candidateList.ActiveItem = null;
            _candidateList.SelectedItem = null;
        }
    }

    private void PublishView(long request, IReadOnlyList<IAutoCompleteOption> view)
    {
        if (request != _queryId || _candidateList is not { } list)
        {
            return;
        }
        var active = list.ActiveItem;
        _view = view;
        if (!ReferenceEquals(list.ItemsSource, view))
        {
            list.ItemsSource = view;
            if (request != _queryId)
            {
                return;
            }
            list.ActiveItem = active != null && view.Any(item => ReferenceEquals(item, active))
                ? active : null;
        }
        IsLoading = false;
        if (request != _queryId)
        {
            return;
        }
        NotifyPopulated(new CompletePopulatedEventArgs(view));
        if (request != _queryId)
        {
            return;
        }
        UpdateCompletion(view);
        if (request == _queryId)
        {
            ApplyPopupRequest(view.Count > 0 && _queryOrigin != QueryOrigin.Value);
        }
    }

    private void UpdateCompletion(IReadOnlyList<IAutoCompleteOption> view)
    {
        var prefix = FilterValue ?? string.Empty;
        var input = InputBox;
        var complete = _queryOrigin == QueryOrigin.Complete && IsCompletionEnabled && prefix.Length > 0 &&
                       input != null && input.SelectionStart == input.SelectionEnd &&
                       input.CaretIndex == prefix.Length && input.Text == prefix;
        IAutoCompleteOption? match = null;
        for (var i = 0; i < view.Count; i++)
        {
            var option = view[i];
            if (!option.IsEnabled || GetCommitText(option) is not { } text)
            {
                continue;
            }
            if (text == Value || (complete && text.Length > prefix.Length &&
                                 text.StartsWith(prefix, StringComparison.CurrentCultureIgnoreCase) &&
                                 (MaxLength <= 0 || text.Length <= MaxLength)))
            {
                match = option;
                break;
            }
        }
        var request = _queryId;
        SelectCandidate(match);
        if (request != _queryId || _candidateList is not { } list)
        {
            return;
        }
        if (match != null && complete && input != null && input.Text?.Length > prefix.Length)
        {
            input.SelectionStart = prefix.Length;
            input.SelectionEnd = input.Text.Length;
        }
        // Opening initializes navigation from the text. Once open, filtering must not move the
        // active row or scroll a newly matched item into view ahead of a keyboard or pointer action.
        if (_popup?.IsOpen != true || complete)
        {
            list.ActiveItem = match;
        }
    }

    private void SelectCandidate(IAutoCompleteOption? option)
    {
        if (option != null && InputBox is { } input && GetCommitText(option) is { } text &&
            !SameText(input.Text, text))
        {
            // SelectedText records a native edit. Replacing Text directly discards the undo history.
            input.SelectAll();
            input.SelectedText = text;
            if (!SameText(input.Text, text))
            {
                // The editor may have applied a length limit or removed a line break.
                SetCurrentValue(SelectedOptionProperty, null);
                SetCurrentValue(ValueProperty, input.Text);
                return;
            }
        }
        SetCurrentValue(SelectedOptionProperty, option);
    }

    private void HandleCandidateListCommitted(object? sender, CandidateEventArgs e)
    {
        if (!IsDropDownOpen || IsLoading || !CanOpen() ||
            !ReferenceEquals(sender, _candidateList) || e.Item is not IAutoCompleteOption { IsEnabled: true } selected)
        {
            return;
        }
        CancelQuery();
        SelectCandidate(selected);
        SetCurrentValue(IsDropDownOpenProperty, false);
        ClearTextSelection();
        InputBox?.Focus();
    }

    private void HandleCandidateListCanceled(object? sender, CandidateEventArgs e)
    {
        if (ReferenceEquals(sender, _candidateList))
        {
            CancelCandidateNavigation();
        }
    }

    private void CancelCandidateNavigation()
    {
        if (_queryOrigin == QueryOrigin.Complete && !SameText(Value, FilterValue))
        {
            SetCurrentValue(SelectedOptionProperty, null);
            SetCurrentValue(ValueProperty, FilterValue);
            ClearTextSelection();
        }
        Dismiss();
    }
}

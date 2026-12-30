using System.Runtime.InteropServices;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Logging;

namespace AtomUI.Desktop.Controls;

public partial class Select
{
    /// <summary>
    /// Identifies the <see cref="TokenSeparators" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TokenSeparatorsProperty =
        AvaloniaProperty.Register<Select, string?>(nameof(TokenSeparators));

    /// <summary>
    /// Identifies the <see cref="TokenParser" /> property.
    /// </summary>
    public static readonly StyledProperty<Func<string, IEnumerable<string>?>?> TokenParserProperty =
        AvaloniaProperty.Register<Select, Func<string, IEnumerable<string>?>?>(nameof(TokenParser));

    /// <summary>
    /// Characters that split a multiple selection or tag input. Null or empty disables splitting.
    /// </summary>
    public string? TokenSeparators
    {
        get => GetValue(TokenSeparatorsProperty);
        set => SetValue(TokenSeparatorsProperty, value);
    }

    /// <summary>
    /// Optional parser that takes precedence over <see cref="TokenSeparators" />. Return null to keep filtering.
    /// </summary>
    public Func<string, IEnumerable<string>?>? TokenParser
    {
        get => GetValue(TokenParserProperty);
        set => SetValue(TokenParserProperty, value);
    }

    /// <summary>
    /// Reports unknown, disabled or excess input tokens once after a batch. Duplicates are ignored.
    /// </summary>
    public event EventHandler<IReadOnlyList<string>>? TokensRejected;

    private int _pasteVersion;

    private async void HandleTokenPaste(RoutedEventArgs e)
    {
        if (Mode == SelectMode.Single || !IsEffectiveFilterEnabled || !IsDropDownOpen ||
            e.Source is not SelectFilterTextBox { IsComposing: false, IsReadOnly: false } input ||
            _selectedOptionsBox?.IsSearchInput(input) != true ||
            (TokenParser is null && TokenSeparators?.IndexOfAny(['\r', '\n']) is not >= 0) ||
            input.GetOwningTopLevel()?.Clipboard is not { } clipboard)
        {
            return;
        }

        // A single-line TextBox truncates clipboard text at the first line break before TextChanged.
        e.Handled = true;
        var version = ++_pasteVersion;
        var text = input.Text ?? string.Empty;
        var start = Math.Min(input.SelectionStart, input.SelectionEnd);
        var end = Math.Max(input.SelectionStart, input.SelectionEnd);
        string? pasted;
        try
        {
            pasted = await clipboard.TryGetTextAsync();
        }
        catch (Exception error) when (error is TimeoutException or OperationCanceledException or UnauthorizedAccessException or COMException)
        {
            Logger.TryGet(LogEventLevel.Warning, AtomUILogArea.Control)?.Log(this,
                "Could not read text from the clipboard: {Error}", error);
            return;
        }

        if (version != _pasteVersion || !IsDropDownOpen || Mode == SelectMode.Single || !IsEffectiveFilterEnabled ||
            _selectedOptionsBox?.IsSearchInput(input) != true ||
            !input.IsFocused || input.IsComposing || input.IsReadOnly || !input.IsEffectivelyEnabled ||
            string.IsNullOrEmpty(pasted) || (input.Text ?? string.Empty) != text ||
            Math.Min(input.SelectionStart, input.SelectionEnd) != start || Math.Max(input.SelectionStart, input.SelectionEnd) != end)
        {
            return;
        }
        if (pasted.IndexOfAny(['\r', '\n']) < 0 || !TryCommitTokens(text[..start] + pasted + text[end..]))
        {
            input.SelectedText = pasted;
        }
    }

    private bool TryCommitTokens(string text)
    {
        IEnumerable<string>? tokens;
        if (TokenParser is { } parser)
        {
            tokens = parser(text);
            if (tokens is null)
            {
                return false;
            }
        }
        else
        {
            if (string.IsNullOrEmpty(TokenSeparators) || text.AsSpan().IndexOfAny(TokenSeparators) < 0)
            {
                return false;
            }
            tokens = text.Split(TokenSeparators.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        }

        var next = SelectedOptions?.ToList() ?? [];
        var lookup = new Dictionary<string, ISelectOption>(StringComparer.Ordinal);
        var candidates = (_queryOptions ?? _effectiveOptions).Concat(next).Where(static option =>
            option is not IGroupListItemData { IsGroupItem: true });
        var compare = DefaultValueCompareFn;
        // Freeze the initial candidates. The selection grows during parsing, so a live query over it
        // would visit newly created tags twice and repeat work for already selected source options.
        var customCandidates = compare == null
            ? null
            : candidates.Distinct<ISelectOption>(ReferenceEqualityComparer.Instance).ToList();
        if (compare == null)
        {
            foreach (var option in candidates)
            {
                if ((FilterValueSelector?.Invoke(option) ?? option.Header ?? option.Content)?.ToString() is { } key)
                {
                    lookup.TryAdd(key, option);
                }
            }
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var present = new HashSet<ISelectOption>(next, ReferenceEqualityComparer.Instance);
        var added = new List<ISelectOption>();
        var rejected = new List<string>();
        foreach (var token in tokens)
        {
            var value = token.Trim();
            if (value.Length == 0 || !seen.Add(value))
            {
                continue;
            }
            ISelectOption? match = null;
            if (compare == null)
            {
                lookup.TryGetValue(value, out match);
            }
            else
            {
                foreach (var option in customCandidates!)
                {
                    if (compare(value, option))
                    {
                        match = option;
                        break;
                    }
                }
            }
            if (match != null && present.Contains(ResolveSelectedOption(match)))
            {
                continue;
            }
            if (next.Count >= MaxCount || match is { IsEnabled: false } || (match == null && Mode != SelectMode.Tags))
            {
                rejected.Add(value);
                continue;
            }
            if (match == null)
            {
                match = new SelectOption { Header = value, Content = value, IsDynamicAdded = true };
                added.Add(match);
                customCandidates?.Add(match);
            }
            next.Add(match);
            present.Add(match);
        }

        if (added.Count > 0)
        {
            _runtimeDynamicOptions.AddRange(added);
            _effectiveOptions.AddRange(added);
        }
        SetSelectedOptionsIfChanged(next);
        SetCurrentValue(FilterValueProperty, null);
        _selectedOptionsBox?.ClearSearchInput();
        if (rejected.Count > 0)
        {
            TokensRejected?.Invoke(this, rejected);
        }
        return true;
    }
}

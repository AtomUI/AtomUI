using AtomUI.Controls.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls;

public partial class ComboBox
{
    private void ConfigureEffectiveFilterEnabled()
    {
        IsEffectiveFilterEnabled = IsEditable && IsFilterEnabled;
    }

    private void SyncFilterValueFromText()
    {
        if (!IsEffectiveFilterEnabled)
        {
            return;
        }

        var text = Text;
        SetCurrentValue(FilterValueProperty, string.IsNullOrEmpty(text) ? null : text);
    }

    private enum FilterPass
    {
        Idle,
        Evaluating,
        Restart,
        Deferred
    }

    private void RefreshFilteredItemVisibility()
    {
        // A selector may synchronously replace the source or query. Never publish part of the old result.
        if (_filterPass is FilterPass.Evaluating or FilterPass.Restart)
        {
            _filterPass = FilterPass.Restart;
            return;
        }

        if (IsFilterProjectionDeferred)
        {
            _filterPass = FilterPass.Deferred;
            return;
        }

        try
        {
            do
            {
                _filterPass = FilterPass.Evaluating;
                EvaluateFilter();
            }
            while (_filterPass == FilterPass.Restart);
        }
        finally
        {
            _filterPass = FilterPass.Idle;
        }
    }

    private void EvaluateFilter()
    {
        var projection = GetCurrentFilterProjection();
        var matches = projection.IsActive ? new bool[Items.Count] : null;
        if (matches is not null)
        {
            using var evaluator = BindingEvaluator<string?>.TryCreate(projection.TextBinding);
            for (var index = 0; index < matches.Length; index++)
            {
                var value = SelectFilterValue(Items[index], evaluator, projection.ValueSelector);
                matches[index] = projection.Filter!.Filter(value, projection.Value);
                if (_filterPass == FilterPass.Restart)
                {
                    return;
                }
            }
        }

        var wasFiltered = _filterMatches is not null;
        _filterMatches = matches;
        _presentedFilterProjection = projection;
        if (wasFiltered || matches is not null)
        {
            ApplyFilterToRows();
        }
        ConfigureEmptyIndicator();
        EnsureCandidateItemSelectionIsValid();
    }

    private void RefreshStaleFilteredItemVisibility()
    {
        if (_filterPass == FilterPass.Deferred || GetCurrentFilterProjection() != _presentedFilterProjection)
        {
            RefreshFilteredItemVisibility();
        }
    }

    private void ResetFilterPresentation()
    {
        _presentedFilterProjection = default;
        if (_filterMatches is not null)
        {
            _filterMatches = null;
            ApplyFilterToRows();
        }
    }

    private void ApplyFilterToRows()
    {
        // Hidden rows can make the realized range much larger than the viewport. Looking up the
        // index of each row would scan that range once per row. Walk the slots in order instead.
        var first = 0;
        var last = Items.Count - 1;
        if (ItemsPanelRoot is VirtualizingStackPanel panel)
        {
            first = Math.Max(first, panel.FirstRealizedIndex);
            last = Math.Min(last, panel.LastRealizedIndex);
        }

        for (var index = first; index <= last; index++)
        {
            if (ContainerFromIndex(index) is ComboBoxItem row)
            {
                row.SetFilterMatch(IsFilterMatch(index));
            }
        }
    }

    private bool IsFilterMatch(int index) =>
        _filterMatches is null || ((uint)index < (uint)_filterMatches.Length && _filterMatches[index]);

    private void ConfigureEmptyIndicator()
    {
        IsEffectiveEmptyVisible = IsShowEmptyIndicator && !HasVisibleMatch();
        IsDefaultEmptyIndicatorVisible = IsEffectiveEmptyVisible && EmptyIndicator is null && EmptyIndicatorTemplate is null;
    }

    private bool HasVisibleMatch()
    {
        if (_filterMatches is null)
        {
            return Items.Count > 0;
        }

        for (var i = 0; i < _filterMatches.Length && i < Items.Count; i++)
        {
            if (_filterMatches[i] && (Items[i] is not Control control || control.IsVisible))
            {
                return true;
            }
        }
        return false;
    }

    private FilterProjection GetCurrentFilterProjection() => new(
        IsEffectiveFilterEnabled,
        FilterValue,
        Filter,
        FilterValueSelector,
        TextSearch.GetTextBinding(this) ?? DisplayMemberBinding);

    private static object? SelectFilterValue(
        object? item,
        BindingEvaluator<string?>? textBindingEvaluator,
        DefaultFilterValueSelector? selector)
    {
        if (selector != null)
        {
            return selector(item);
        }

        if (item is AvaloniaObject avaloniaObject)
        {
            var text = TextSearch.GetText(avaloniaObject);
            if (!string.IsNullOrEmpty(text))
            {
                return text;
            }
        }

        if (textBindingEvaluator != null)
        {
            var text = textBindingEvaluator.Evaluate(item);
            if (!string.IsNullOrEmpty(text))
            {
                return text;
            }
        }

        if (item is ContentControl contentControl)
        {
            return contentControl.Content?.ToString();
        }

        return item?.ToString();
    }

    private readonly record struct FilterProjection(
        bool IsEnabled,
        object? Value,
        IValueFilter? Filter,
        DefaultFilterValueSelector? ValueSelector,
        BindingBase? TextBinding)
    {
        public bool IsActive => IsEnabled && Filter is not null && !string.IsNullOrEmpty(Value?.ToString());
    }
}

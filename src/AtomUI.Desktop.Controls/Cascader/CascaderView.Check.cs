using System.Collections.Specialized;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

public partial class CascaderView
{
    /// <summary>
    /// Checks the option attached to <paramref name="item" /> with its subtree and adds the checked options to
    /// <see cref="SelectedOptions" />. Does nothing when the item is not checkable or has no attached option.
    /// </summary>
    public void CheckedSubTree(CascaderViewItem item)
    {
        if (item.IsEffectiveCheckable() && item.AttachedOption is { } option)
        {
            CheckedSubTree(option);
        }
    }

    /// <summary>
    /// Checks the option, its checkable descendants and every ancestor whose children are then all checked, and adds
    /// those options to <see cref="SelectedOptions" />.
    /// </summary>
    /// <remarks>
    /// Leaves the selection unchanged if the option cannot be checked or the whole change would exceed the
    /// hosting Cascader's <c>MaxCount</c>. Newly checked ancestors also count toward the limit.
    /// A changed selection raises <see cref="SelectedOptionsChanged" /> after the check states are updated.
    /// </remarks>
    public void CheckedSubTree(ICascaderOption viewOption)
    {
        TryCheckSubTree(viewOption);
    }

    /// <summary>
    /// Unchecks the option attached to <paramref name="item" /> with its subtree and removes the unchecked options
    /// from <see cref="SelectedOptions" />. Does nothing when the item is not checkable or has no attached option.
    /// </summary>
    public void UnCheckedSubTree(CascaderViewItem item)
    {
        if (item.IsEffectiveCheckable() && item.AttachedOption is { } option)
        {
            UnCheckedSubTree(option);
        }
    }

    /// <summary>
    /// Unchecks the option and its checkable descendants, updates the check state of their ancestors, and removes the
    /// options that are no longer checked from <see cref="SelectedOptions" />.
    /// </summary>
    /// <remarks>
    /// Does nothing when the option is not checkable. The check state is written to the option data and to the item
    /// containers that are realized. In linked mode, checked siblings replace a partially unchecked parent
    /// in the selection. If this would exceed the selection limit, the branch stays checked.
    /// A changed selection raises <see cref="SelectedOptionsChanged" />.
    /// </remarks>
    public void UnCheckedSubTree(ICascaderOption viewOption)
    {
        if (!CanCheckOption(viewOption))
        {
            return;
        }
        var selected = CreateSelectionSet(SelectedOptions);
        var count = selected.Count;
        var split = !IsCheckStrictly && SplitProjectedSelection(viewOption, selected);
        UncheckBranch(viewOption, selected);
        UpdateAncestors(viewOption, selected);
        if (split && TemplatedParent is Cascader owner && selected.Count > Math.Max(count, owner.MaxCount))
        {
            // A projected parent can represent more siblings than the owner accepts as separate selections.
            CheckBranch(viewOption, null);
            UpdateAncestors(viewOption, null);
            return;
        }
        if (split || selected.Count != count)
        {
            CommitChecks(selected);
        }
    }

    /// <summary>
    /// Unchecks the option and its checkable descendants, updates the check state of their ancestors on the option
    /// data and on the realized item containers, and returns those options without changing
    /// <see cref="SelectedOptions" />.
    /// </summary>
    public ISet<ICascaderOption> DoUnCheckedSubTree(ICascaderOption viewOption)
    {
        var removed = new HashSet<ICascaderOption>(ReferenceEqualityComparer.Instance);
        if (CanCheckOption(viewOption))
        {
            UncheckBranch(viewOption, null, removed);
            UpdateAncestors(viewOption, null, removed);
        }
        return removed;
    }

    private bool TryCheckSubTree(ICascaderOption option)
    {
        if (IsMaxSelectReached || !CanCheckOption(option))
        {
            return false;
        }

        var selected = CreateSelectionSet(SelectedOptions);
        var count = selected.Count;
        if (!IsCheckStrictly && TemplatedParent is Cascader { MaxCount: < int.MaxValue } owner &&
            !FitsSelectionLimit(option, selected, owner.MaxCount))
        {
            return false;
        }
        CheckBranch(option, selected);
        UpdateAncestors(option, selected);
        if (selected.Count != count)
        {
            CommitChecks(selected);
        }
        return true;
    }

    // A parent toggle must fit as a whole, including ancestors that become fully checked.
    private static bool FitsSelectionLimit(ICascaderOption option, HashSet<ICascaderOption> selected, int limit)
    {
        var remaining = limit - selected.Count;
        void CountNewOptions(ICascaderOption node)
        {
            if (!selected.Contains(node))
            {
                remaining--;
            }
            foreach (var child in node.Children)
            {
                if (remaining < 0)
                {
                    return;
                }
                if (child.IsEnabled && child.IsCheckBoxEnabled)
                {
                    CountNewOptions(child);
                }
            }
        }

        CountNewOptions(option);
        while (remaining >= 0 && option.ParentNode is ICascaderOption { IsEnabled: true, IsCheckBoxEnabled: true } parent)
        {
            foreach (var sibling in parent.Children)
            {
                if (!ReferenceEquals(sibling, option) && sibling.IsEnabled && sibling.IsCheckBoxEnabled &&
                    sibling.IsChecked != true)
                {
                    return true;
                }
            }
            if (!selected.Contains(parent))
            {
                remaining--;
            }
            option = parent;
        }
        return remaining >= 0;
    }

    private void HandleCascaderItemCheckedChanged(RoutedEventArgs e)
    {
        if (e.Source is not CascaderViewItem { AttachedOption: { } option } item || item.IsChecked == option.IsChecked)
        {
            return;
        }
        if (item.IsChecked == true)
        {
            if (!item.IsEffectiveCheckable() || !TryCheckSubTree(option))
            {
                item.SetCurrentValue(CascaderViewItem.IsCheckedProperty, option.IsChecked);
            }
        }
        else if (item.IsChecked == false)
        {
            UnCheckedSubTree(item);
        }
    }

    private static HashSet<ICascaderOption> CreateSelectionSet(IList<ICascaderOption>? source)
    {
        return source == null
            ? new HashSet<ICascaderOption>(ReferenceEqualityComparer.Instance)
            : new HashSet<ICascaderOption>(source, ReferenceEqualityComparer.Instance);
    }

    private static bool SplitProjectedSelection(ICascaderOption option, HashSet<ICascaderOption> selected)
    {
        // A bound parent can be the only entry representing an entire checked branch.
        // When it becomes partial, retain the checked siblings along the path to that parent.
        ICascaderOption? ancestor = null;
        for (var node = option.ParentNode as ICascaderOption; node is { IsEnabled: true, IsCheckBoxEnabled: true };
             node = node.ParentNode as ICascaderOption)
        {
            if (selected.Contains(node))
            {
                ancestor = node;
            }
        }
        if (ancestor is null)
        {
            return false;
        }

        var added = false;
        while (!ReferenceEquals(option, ancestor) && option.ParentNode is ICascaderOption parent)
        {
            foreach (var sibling in parent.Children)
            {
                if (!ReferenceEquals(sibling, option) && sibling.IsEnabled && sibling.IsCheckBoxEnabled &&
                    sibling.IsChecked == true)
                {
                    added |= selected.Add(sibling);
                }
            }
            option = parent;
        }
        return added;
    }

    private void RefreshCheckMode()
    {
        // Keep the bound selection intact when changing how its check marks are projected.
        if (IsCheckStrictly)
        {
            var selected = CreateSelectionSet(SelectedOptions);
            foreach (var root in _options.OfType<ICascaderOption>())
            {
                RefreshIndependentChecks(root, selected);
            }
        }
        else if (SelectedOptions is { } options)
        {
            foreach (var option in options)
            {
                if (CanCheckOption(option))
                {
                    CheckBranch(option, null);
                    UpdateAncestors(option, null);
                }
            }
        }
    }

    private void RefreshIndependentChecks(ICascaderOption option, HashSet<ICascaderOption> selected)
    {
        if (!option.IsEnabled || !option.IsCheckBoxEnabled)
        {
            return;
        }

        var state = selected.Contains(option);
        if (option.IsChecked != state)
        {
            SetCheckState(option, state);
        }
        foreach (var child in option.Children)
        {
            RefreshIndependentChecks(child, selected);
        }
    }

    private void ApplySelectedOptions(IList<ICascaderOption>? value)
    {
        var previous = _checkedOptions;
        if (ReferenceEquals(previous, value))
        {
            return;
        }

        if (previous is { Count: > 0 })
        {
            var retained = CreateSelectionSet(value);
            foreach (var option in previous)
            {
                if (!retained.Contains(option) && option.IsChecked != false)
                {
                    UncheckBranch(option, null);
                    UpdateAncestors(option, null);
                }
            }
        }
        if (value != null)
        {
            foreach (var option in value)
            {
                if (option.IsChecked != true && CanCheckOption(option))
                {
                    CheckBranch(option, null);
                    UpdateAncestors(option, null);
                }
            }
        }
        PublishChecks(value);
    }

    private void CommitChecks(HashSet<ICascaderOption> selected)
    {
        var next = selected.ToList();
        PublishChecks(next);
        if (ReferenceEquals(SelectedOptions, next))
        {
            CheckSelectionCommitted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void PublishChecks(IList<ICascaderOption>? value)
    {
        var previous = _checkedOptions;
        if (SetAndRaise(SelectedOptionsProperty, ref _checkedOptions, value) && ReferenceEquals(value, _checkedOptions))
        {
            SelectedOptionsChanged?.Invoke(this, new CascaderOptionsSelectedChangedEventArgs(previous, value));
        }
    }

    private static bool CanCheckOption(ICascaderOption option)
    {
        return option.IsCheckBoxEnabled && IsOptionEnabled(option);
    }

    private void CheckBranch(ICascaderOption option, HashSet<ICascaderOption>? selected)
    {
        SetCheckState(option, true);
        selected?.Add(option);
        if (IsCheckStrictly)
        {
            return;
        }

        foreach (var child in option.Children)
        {
            if (child.IsEnabled && child.IsCheckBoxEnabled)
            {
                CheckBranch(child, selected);
            }
        }
    }

    private void UncheckBranch(ICascaderOption option, HashSet<ICascaderOption>? selected,
                               HashSet<ICascaderOption>? removed = null)
    {
        SetCheckState(option, false);
        selected?.Remove(option);
        removed?.Add(option);
        if (IsCheckStrictly)
        {
            return;
        }

        foreach (var child in option.Children)
        {
            if (child.IsEnabled && child.IsCheckBoxEnabled)
            {
                UncheckBranch(child, selected, removed);
            }
        }
    }

    private void SetCheckState(ICascaderOption option, bool? state)
    {
        option.IsChecked = state;
        if (GetCascaderViewItem(option) is { } item && item.IsChecked != state)
        {
            item.SetCurrentValue(CascaderViewItem.IsCheckedProperty, state);
        }
    }

    private CascaderViewItem? GetCascaderViewItem(ICascaderOption option)
    {
        return _itemsPanel == null ? null : GetLevelListForOption(option)?.ContainerFromItem(option) as CascaderViewItem;
    }

    private void UpdateAncestors(ICascaderOption option, HashSet<ICascaderOption>? selected,
                                 HashSet<ICascaderOption>? removed = null)
    {
        if (IsCheckStrictly)
        {
            return;
        }

        for (var parent = option.ParentNode as ICascaderOption; parent is { IsEnabled: true, IsCheckBoxEnabled: true };
             parent = parent.ParentNode as ICascaderOption)
        {
            var all = true;
            var any = false;
            foreach (var child in parent.Children)
            {
                if (!child.IsEnabled || !child.IsCheckBoxEnabled)
                {
                    continue;
                }
                all &= child.IsChecked == true;
                any |= child.IsChecked != false;
                if (any && !all)
                {
                    break;
                }
            }
            if (all && any)
            {
                selected?.Add(parent);
            }
            else
            {
                selected?.Remove(parent);
                if (parent.IsChecked == true)
                {
                    removed?.Add(parent);
                }
            }
            SetCheckState(parent, !any ? false : all ? true : null);
        }
    }

    private void HandleCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action is NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace
            or NotifyCollectionChangedAction.Reset)
        {
            PruneDetachedOptions();
        }
        InvalidateFilterPaths();
        FilterItems();
        ConfigureEmptyIndicator();
    }

    private void PruneDetachedOptions()
    {
        if (SelectedOption != null && !IsOptionInSource(SelectedOption))
        {
            SelectedOption = null;
        }
        if (SelectedOptions is { Count: > 0 } selected)
        {
            var kept = selected.Where(IsOptionInSource).ToList();
            if (kept.Count != selected.Count)
            {
                SelectedOptions = kept.Count == 0 ? null : kept;
            }
        }
    }
}

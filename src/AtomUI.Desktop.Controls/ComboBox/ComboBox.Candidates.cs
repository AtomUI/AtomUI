using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

public partial class ComboBox
{
    private bool HandleOpenDropDownKeyDown(KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Down:
                SelectCandidateItem(1);
                e.Handled = true;
                return true;

            case Key.Up:
                SelectCandidateItem(-1);
                e.Handled = true;
                return true;

            case Key.Enter:
                CommitSelection(_candidateSelectedIndex);
                e.Handled = true;
                return true;

            case Key.Escape:
                ClearCandidateItemSelection();
                SetCurrentValue(IsDropDownOpenProperty, false);
                e.Handled = true;
                return true;

            default:
                return false;
        }
    }

    private void SelectCandidateItem(int delta)
    {
        if (Items.Count == 0)
        {
            ClearCandidateItemSelection();
            return;
        }

        var startIndex = _candidateSelectedIndex;
        if (startIndex == -1)
        {
            startIndex = SelectedIndex != -1
                ? SelectedIndex
                : (delta > 0 ? -1 : Items.Count);
        }

        var index = FindNextCandidateIndex(startIndex, delta);
        if (SetCandidateSelectedIndex(index) && index >= 0)
        {
            ScrollIntoView(index);
        }
    }

    private int FindNextCandidateIndex(int startIndex, int delta)
    {
        var index = startIndex;
        for (var scanned = 0; scanned < Items.Count; scanned++)
        {
            index += delta;
            if (index >= Items.Count)
            {
                index = 0;
            }
            else if (index < 0)
            {
                index = Items.Count - 1;
            }

            if (IsCandidateItemSelectable(index))
            {
                return index;
            }
        }

        return -1;
    }

    private bool SetCandidateSelectedIndex(int index)
    {
        if (_candidateSelectedIndex == index)
        {
            return false;
        }

        if (_candidateSelectedItem is not null)
        {
            _candidateSelectedItem.SetCurrentValue(ComboBoxItem.IsCandidateSelectedProperty, false);
        }
        _candidateSelectedIndex = index;
        _candidateSelectedItem = index >= 0 ? GetCandidateItemContainer(index) : null;
        _candidateSelectedItem?.SetCurrentValue(ComboBoxItem.IsCandidateSelectedProperty, true);
        return true;
    }

    private void UpdatePointerCandidate(ComboBoxItem comboBoxItem)
    {
        var index = IndexFromContainer(comboBoxItem);
        if (index != _candidateSelectedIndex && IsCandidateItemSelectable(index))
        {
            SetCandidateSelectedIndex(index);
        }
    }

    private void ClearCandidateItemSelection()
    {
        SetCandidateSelectedIndex(-1);
    }

    private void ApplyRowState(ComboBoxItem row, int index)
    {
        row.SetFilterMatch(IsFilterMatch(index));
        var isCandidate = index == _candidateSelectedIndex;
        if (isCandidate)
        {
            _candidateSelectedItem = row;
        }
        if (row.IsCandidateSelected != isCandidate)
        {
            row.SetCurrentValue(ComboBoxItem.IsCandidateSelectedProperty, isCandidate);
        }
    }

    private bool CommitSelection(int index, Control? container = null, RoutedEventArgs? input = null)
    {
        if (!IsEffectivelyEnabled || !IsCandidateItemSelectable(index))
        {
            return false;
        }

        var confirm = IsDropDownOpen && input is null or PointerEventArgs or KeyEventArgs;
        var revision = _itemsRevision;
        _selectionCommitDepth++;
        try
        {
            if (container is null)
            {
                SetCurrentValue(SelectedIndexProperty, index);
            }
            else if (!base.UpdateSelectionFromEvent(container, input!))
            {
                return false;
            }

            if (IsDropDownOpen)
            {
                SetCurrentValue(IsDropDownOpenProperty, false);
            }
        }
        finally
        {
            _selectionCommitDepth--;
            RefreshStaleFilteredItemVisibility();
        }

        // A selection or popup callback can synchronously redirect the selection or replace the
        // source. An index in the new source does not confirm the old candidate.
        if (confirm && revision == _itemsRevision && SelectedIndex == index)
        {
            SelectionCommitted?.Invoke(this, EventArgs.Empty);
        }
        return true;
    }

    private void EnsureCandidateItemSelectionIsValid()
    {
        if (_candidateSelectedIndex != -1 &&
            !IsCandidateItemSelectable(_candidateSelectedIndex))
        {
            ClearCandidateItemSelection();
        }
    }

    private bool IsCandidateItemSelectable(int index)
    {
        if (index < 0 || index >= Items.Count || !IsFilterMatch(index))
        {
            return false;
        }

        var item         = Items[index];
        var comboBoxItem = GetCandidateItemContainer(index);
        if (comboBoxItem != null)
        {
            return comboBoxItem.IsVisible && comboBoxItem.IsEnabled;
        }

        return item is not Control control || (control.IsVisible && control.IsEnabled);
    }

    private ComboBoxItem? GetCandidateItemContainer(int index)
    {
        return ContainerFromIndex(index) as ComboBoxItem ?? Items[index] as ComboBoxItem;
    }
}

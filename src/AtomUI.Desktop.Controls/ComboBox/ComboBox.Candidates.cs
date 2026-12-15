using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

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
                CommitCandidateSelection();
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

    private void CommitCandidateSelection()
    {
        var index = _candidateSelectedIndex;
        if (index == -1 || !IsCandidateItemSelectable(index))
        {
            return;
        }

        _selectionCommitDepth++;
        try
        {
            SetCurrentValue(SelectedIndexProperty, index);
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
            // A virtualizing panel hides the ComboBoxItem items it recycles and shows them again when it realizes
            // them (ContainerFromIndex still returns such an item), so visibility only describes a realized
            // container; filtering is checked from the item.
            return (comboBoxItem.IsVisible || !IsRealizedContainer(comboBoxItem)) &&
                   comboBoxItem.IsEnabled;
        }

        return item is not Control control || (control.IsVisible && control.IsEnabled);
    }

    // Only a container the panel has realized has an index; a recycled ComboBoxItem item has none.
    private bool IsRealizedContainer(Control container) => IndexFromContainer(container) >= 0;

    private ComboBoxItem? GetCandidateItemContainer(int index)
    {
        return ContainerFromIndex(index) as ComboBoxItem ?? Items[index] as ComboBoxItem;
    }
}

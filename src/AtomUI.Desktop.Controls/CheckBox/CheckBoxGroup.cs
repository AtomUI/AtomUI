using AtomUI.Controls.Commons;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Displays a wrapping group of desktop check boxes. Each data item gets a <see cref="CheckBox" />.
/// </summary>
public class CheckBoxGroup : AbstractCheckBoxGroup
{
    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new CheckBox();
    }
}

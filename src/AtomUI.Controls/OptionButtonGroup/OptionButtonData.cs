using Avalonia.Controls;

namespace AtomUI.Controls;

/// <summary>
/// Item data that describes one option of an
/// <see cref="AtomUI.Controls.Commons.AbstractOptionButtonGroup" /> when the options are generated from
/// <see cref="ItemsControl.ItemsSource" /> instead of being declared as option buttons.
/// </summary>
public class OptionButtonData : IHeadered
{
    /// <summary>
    /// Content of the generated button when the group supplies neither an item template nor a display
    /// binding. A template or display binding receives the whole data item.
    /// </summary>
    public object? Header { get; init; }

    /// <summary>
    /// Icon shown to the left of the option text, or <see langword="null" /> for a text-only option.
    /// </summary>
    public PathIcon? Icon { get; init; }

    /// <summary>
    /// Whether the generated option button is enabled; <see langword="true" /> by default.
    /// </summary>
    public bool IsEnabled { get; init; } = true;
}

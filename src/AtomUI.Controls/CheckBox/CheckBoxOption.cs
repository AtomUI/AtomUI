namespace AtomUI.Controls;

/// <summary>
/// Implemented by items whose check box in a check box group takes its label, its enabled state and its initial
/// checked state from the item. The group reads the initial selection as items arrive. Content and availability
/// are read when the container is prepared. Use a bound item template for live label changes.
/// </summary>
public interface ICheckBoxOption
{
    /// <summary>
    /// Whether the check box of the item can be interacted with.
    /// </summary>
    bool IsEnabled { get; }
    /// <summary>
    /// The label of the check box when the group uses its default item template.
    /// </summary>
    object? Content { get; }
    /// <summary>
    /// Supplies the initial selection until the group receives an explicit selection or a user toggle.
    /// </summary>
    bool IsChecked { get; }
}

/// <summary>
/// Ready-to-use <see cref="ICheckBoxOption" />. A new option is enabled, unchecked and has no content.
/// </summary>
public class CheckBoxOption : ICheckBoxOption
{
    /// <inheritdoc />
    public bool IsEnabled { get; set; } = true;
    /// <inheritdoc />
    public object? Content { get; set; }
    /// <inheritdoc />
    public bool IsChecked { get; set; } = false;
}

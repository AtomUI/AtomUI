using Avalonia.Controls.Templates;

namespace AtomUI.Controls;

/// <summary>
/// An input with independently templated content on both sides inside its frame.
/// </summary>
public interface IInputAffixes
{
    /// <summary>
    /// Gets or sets the content to the left of the editable area.
    /// </summary>
    object? InnerLeftContent { get; set; }

    /// <summary>
    /// Gets or sets the template that presents <see cref="InnerLeftContent" />.
    /// </summary>
    IDataTemplate? InnerLeftContentTemplate { get; set; }

    /// <summary>
    /// Gets or sets the content to the right of the editable area.
    /// </summary>
    object? InnerRightContent { get; set; }

    /// <summary>
    /// Gets or sets the template that presents <see cref="InnerRightContent" />.
    /// </summary>
    IDataTemplate? InnerRightContentTemplate { get; set; }
}

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Determines which actions may change the selection in a list.
/// </summary>
public enum SelectionAccess
{
    /// <summary>
    /// The user, bindings and application code can change the selection.
    /// </summary>
    Full,

    /// <summary>
    /// Keeps the selection and accepts changes only from bindings and application code.
    /// </summary>
    ProgrammaticOnly,

    /// <summary>
    /// Clears the selection and suspends all selection, including the always-selected fallback.
    /// </summary>
    None
}

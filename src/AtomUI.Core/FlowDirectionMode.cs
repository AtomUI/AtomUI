namespace AtomUI;

/// <summary>
/// Selects the default reading direction for the windows of an AtomUI application.
/// </summary>
public enum FlowDirectionMode
{
    /// <summary>
    /// Use the text direction of the current application language.
    /// </summary>
    FollowLanguage = 0,

    /// <summary>
    /// Use left-to-right layout across language changes.
    /// </summary>
    LeftToRight = 1,

    /// <summary>
    /// Use right-to-left layout across language changes.
    /// </summary>
    RightToLeft = 2
}

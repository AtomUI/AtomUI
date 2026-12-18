namespace AtomUI.Desktop.Controls;

/// <summary>
/// Optional lifecycle notifications for a control in <see cref="Tour.CustomActions" />.
/// </summary>
public interface ITourAction
{
    /// <summary>
    /// Called when the action enters the footer.
    /// </summary>
    /// <param name="tour">
    /// The tour that owns the footer.
    /// </param>
    void NotifyAttached(Tour tour);

    /// <summary>
    /// Called when the action leaves the footer. Release references to the tour here.
    /// </summary>
    void NotifyDetached();

    /// <summary>
    /// Called after attachment and whenever the current index, step count or effective style changes.
    /// </summary>
    /// <param name="currentIndex">
    /// The zero-based index of the current step.
    /// </param>
    /// <param name="stepCount">
    /// The number of steps in the tour.
    /// </param>
    /// <param name="styleType">
    /// The style of the current step, including any step override.
    /// </param>
    void NotifyStateChanged(int currentIndex, int stepCount, TourStyleType styleType)
    {
    }
}

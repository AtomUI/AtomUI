namespace AtomUI.Desktop.Controls;

/// <summary>
/// Loads the options of a <see cref="Select" /> asynchronously. Set it on <see cref="Select.OptionsLoader" />;
/// the select then calls it when the dropdown is requested and no load has succeeded yet.
/// </summary>
public interface ISelectOptionsAsyncLoader
{
    /// <summary>
    /// Loads one batch of options. The select applies its <see cref="Select.AsyncLoadTimeout" /> to the task.
    /// </summary>
    /// <param name="context">
    /// The <see cref="Select.OptionsAsyncLoadContext" /> of the select, which tells the loader what to request.
    /// </param>
    /// <param name="token">
    /// Canceled on timeout, a close request, template replacement, detach, or a change of source, loader or context.
    /// </param>
    /// <returns>
    /// The outcome of this request. Only a current successful result updates <see cref="Select.OptionsSource" />.
    /// The select reports the current outcome through <see cref="Select.OptionsLoaded" />.
    /// </returns>
    Task<SelectOptionsLoadResult> LoadAsync(object? context, CancellationToken token);
}
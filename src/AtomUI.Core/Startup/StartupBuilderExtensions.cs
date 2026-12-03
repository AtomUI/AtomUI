using Avalonia.Controls;

namespace AtomUI;

/// <summary>
/// Configures the application window factory and the initial window flow direction.
/// </summary>
public static class StartupBuilderExtensions
{
    /// <summary>
    /// Sets the initial window flow direction policy. The last startup setting wins. The default follows
    /// the application language.
    /// </summary>
    /// <param name="builder">
    /// The AtomUI startup builder.
    /// </param>
    /// <param name="mode">
    /// The policy to apply before the main window opens.
    /// </param>
    /// <returns>
    /// The same builder for further configuration.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Startup configuration is frozen or packages are being appended.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The mode is undefined.
    /// </exception>
    public static IAtomUIBuilder WithInitialFlowDirection(this IAtomUIBuilder builder, FlowDirectionMode mode)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ((AtomUIBuilder)builder).SetInitialFlowDirection(mode);
        return builder;
    }

    /// <summary>
    /// Calls <paramref name="factory" /> on the UI thread once the main loop has started. The factory may await
    /// its data loading and report progress meanwhile. The returned window is assigned to
    /// <c>IClassicDesktopStyleApplicationLifetime.MainWindow</c> and shown. This requires the classic desktop
    /// application lifetime, and application code must not assign MainWindow itself at the same time.
    /// </summary>
    /// <param name="builder">
    /// The builder of the AtomUI setup.
    /// </param>
    /// <param name="factory">
    /// Creates the main window. It receives a <see cref="MainWindowContext" /> for reporting progress.
    /// </param>
    /// <returns>
    /// The same <paramref name="builder" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="builder" /> is <see langword="null" />.
    /// </exception>
    public static IAtomUIBuilder UseMainWindow(this IAtomUIBuilder builder,
                                              Func<MainWindowContext, Task<Window>> factory)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ((AtomUIBuilder)builder).SetMainWindowFactory(factory);
        return builder;
    }
}

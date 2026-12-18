using Avalonia.Controls;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

public partial class Dialog
{
    /// <summary>
    /// Shows a modeless dialog, without a mask, that hosts a new instance of <typeparamref name="TView" />, and
    /// completes when the dialog has closed. The method can be called from any thread.
    /// </summary>
    /// <typeparam name="TView">
    /// The type of the view that displays the dialog content. It needs a parameterless constructor.
    /// </typeparam>
    /// <typeparam name="TViewModel">
    /// The type of the data context that the dialog is created with.
    /// </typeparam>
    /// <param name="dataContext">
    /// The data context that the dialog is created with, or <see langword="null" /> to create it without one.
    /// </param>
    /// <param name="options">
    /// The options of the dialog, or <see langword="null" /> to use the defaults.
    /// </param>
    /// <param name="topLevel">
    /// The top level whose overlay layer hosts the dialog when <paramref name="options" /> names no placement
    /// target. Pass <see langword="null" /> to let the overlay layer resolver choose the top level.
    /// </param>
    /// <param name="cancellationToken">
    /// A token that closes the dialog when it is canceled. The close is forced: the
    /// <see cref="Dialog.Closing" /> handlers cannot stop it and <see cref="Dialog.BeforeCloseAsync" /> is not
    /// called. The task then ends as canceled.
    /// </param>
    /// <returns>
    /// The submitted value, or the acceptance or rejection code if no value was supplied.
    /// Other closes without a value return <see langword="null" />.
    /// </returns>
    public static Task<object?> ShowDialogAsync<TView, TViewModel>(
        TViewModel? dataContext,
        DialogOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
        where TView : Control, new()
    {
        return ShowDialogCoreAsync(static () => new TView(), dataContext, options, topLevel,
            isModal: false, cancellationToken);
    }

    /// <summary>
    /// Shows a modal dialog, with its mask, that hosts a new instance of <typeparamref name="TView" />, and
    /// completes when the dialog has closed. The method can be called from any thread.
    /// </summary>
    /// <typeparam name="TView">
    /// The type of the view that displays the dialog content. It needs a parameterless constructor.
    /// </typeparam>
    /// <typeparam name="TViewModel">
    /// The type of the data context that the dialog is created with.
    /// </typeparam>
    /// <param name="dataContext">
    /// The data context that the dialog is created with, or <see langword="null" /> to create it without one.
    /// </param>
    /// <param name="options">
    /// The options of the dialog, or <see langword="null" /> to use the defaults.
    /// </param>
    /// <param name="topLevel">
    /// The top level whose overlay layer hosts the dialog when <paramref name="options" /> names no placement
    /// target. Pass <see langword="null" /> to let the overlay layer resolver choose the top level.
    /// </param>
    /// <param name="cancellationToken">
    /// A token that closes the dialog when it is canceled. The close is forced: the
    /// <see cref="Dialog.Closing" /> handlers cannot stop it and <see cref="Dialog.BeforeCloseAsync" /> is not
    /// called. The task then ends as canceled.
    /// </param>
    /// <returns>
    /// The submitted value, or the acceptance or rejection code if no value was supplied.
    /// Other closes without a value return <see langword="null" />.
    /// </returns>
    public static Task<object?> ShowDialogModalAsync<TView, TViewModel>(
        TViewModel? dataContext,
        DialogOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
        where TView : Control, new()
    {
        return ShowDialogCoreAsync(static () => new TView(), dataContext, options, topLevel,
            isModal: true, cancellationToken);
    }

    /// <summary>
    /// Shows a modeless dialog, without a mask, that hosts <paramref name="content" />, and completes when the
    /// dialog has closed. The method can be called from any thread.
    /// </summary>
    /// <param name="content">
    /// The control that displays the dialog content.
    /// </param>
    /// <param name="dataContext">
    /// The data context that the dialog is created with, or <see langword="null" /> to create it without one.
    /// </param>
    /// <param name="options">
    /// The options of the dialog, or <see langword="null" /> to use the defaults.
    /// </param>
    /// <param name="topLevel">
    /// The top level whose overlay layer hosts the dialog when <paramref name="options" /> names no placement
    /// target. Pass <see langword="null" /> to let the overlay layer resolver choose the top level.
    /// </param>
    /// <param name="cancellationToken">
    /// A token that closes the dialog when it is canceled. The close is forced: the
    /// <see cref="Dialog.Closing" /> handlers cannot stop it and <see cref="Dialog.BeforeCloseAsync" /> is not
    /// called. The task then ends as canceled.
    /// </param>
    /// <returns>
    /// The submitted value, or the acceptance or rejection code if no value was supplied.
    /// Other closes without a value return <see langword="null" />.
    /// </returns>
    public static Task<object?> ShowDialogAsync(
        Control content,
        object? dataContext = null,
        DialogOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
    {
        return ShowDialogCoreAsync(
            () => content,
            dataContext,
            options,
            topLevel,
            isModal: false,
            cancellationToken);
    }

    /// <summary>
    /// Shows a modal dialog, with its mask, that hosts <paramref name="content" />, and completes when the
    /// dialog has closed. The method can be called from any thread.
    /// </summary>
    /// <param name="content">
    /// The control that displays the dialog content.
    /// </param>
    /// <param name="dataContext">
    /// The data context that the dialog is created with, or <see langword="null" /> to create it without one.
    /// </param>
    /// <param name="options">
    /// The options of the dialog, or <see langword="null" /> to use the defaults.
    /// </param>
    /// <param name="topLevel">
    /// The top level whose overlay layer hosts the dialog when <paramref name="options" /> names no placement
    /// target. Pass <see langword="null" /> to let the overlay layer resolver choose the top level.
    /// </param>
    /// <param name="cancellationToken">
    /// A token that closes the dialog when it is canceled. The close is forced: the
    /// <see cref="Dialog.Closing" /> handlers cannot stop it and <see cref="Dialog.BeforeCloseAsync" /> is not
    /// called. The task then ends as canceled.
    /// </param>
    /// <returns>
    /// The submitted value, or the acceptance or rejection code if no value was supplied.
    /// Other closes without a value return <see langword="null" />.
    /// </returns>
    public static Task<object?> ShowDialogModalAsync(
        Control content,
        object? dataContext = null,
        DialogOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
    {
        return ShowDialogCoreAsync(
            () => content,
            dataContext,
            options,
            topLevel,
            isModal: true,
            cancellationToken);
    }

    /// <summary>
    /// Shows a modeless dialog using content created on the UI thread.
    /// </summary>
    /// <param name="createContent">
    /// Creates the view once. A pre-canceled call skips this factory.
    /// </param>
    /// <param name="dataContext">
    /// The view model supplied to the dialog.
    /// </param>
    /// <param name="options">
    /// Optional dialog configuration.
    /// </param>
    /// <param name="topLevel">
    /// The host to use when no placement target is specified.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the session and the returned task.
    /// </param>
    /// <returns>
    /// The submitted value, or the dialog code for acceptance or rejection without a value.
    /// </returns>
    public static Task<object?> ShowDialogAsync(
        Func<Control> createContent,
        object? dataContext = null,
        DialogOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(createContent);
        return ShowDialogCoreAsync(createContent, dataContext, options, topLevel,
            isModal: false, cancellationToken);
    }

    /// <summary>
    /// Shows a modal dialog using content created on the UI thread.
    /// </summary>
    /// <param name="createContent">
    /// Creates the view once. A pre-canceled call skips this factory.
    /// </param>
    /// <param name="dataContext">
    /// The view model supplied to the dialog.
    /// </param>
    /// <param name="options">
    /// Optional dialog configuration.
    /// </param>
    /// <param name="topLevel">
    /// The host to use when no placement target is specified.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the session and the returned task.
    /// </param>
    /// <returns>
    /// The submitted value, or the dialog code for acceptance or rejection without a value.
    /// </returns>
    public static Task<object?> ShowDialogModalAsync(
        Func<Control> createContent,
        object? dataContext = null,
        DialogOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(createContent);
        return ShowDialogCoreAsync(createContent, dataContext, options, topLevel,
            isModal: true, cancellationToken);
    }

    private static async Task<object?> ShowDialogCoreAsync(
        Func<Control> createContent,
        object? dataContext,
        DialogOptions? options,
        TopLevel? topLevel,
        bool isModal,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return await Dispatcher.UIThread.InvokeAsync(() => ShowDialogCoreAsync(
                createContent,
                dataContext,
                options,
                topLevel,
                isModal,
                cancellationToken));
        }

        var layer = OverlayLayerResolver.ResolveOverlayLayer(options?.PlacementTarget, topLevel, nameof(Dialog));
        var content = createContent() ?? throw new InvalidOperationException("The dialog content factory returned null.");
        var dialog = CreateDialog(content, options, layer);
        dialog.IsModal = isModal;
        return await dialog.ShowOnceAsync(layer, dataContext, cancellationToken);
    }

    // A static call owns the declaration for one session. A data context may keep a reference
    // to its owner until detached, and a caller can reuse the same view for its next dialog.
    private protected async Task<object?> ShowOnceAsync(Panel layer, object? dataContext, CancellationToken cancellationToken)
    {
        try
        {
            DataContext = dataContext;
            layer.Children.Add(this);
            var outcome = await OpenAsync(cancellationToken);
            return outcome.Value ?? DialogResult.GetCode(outcome.Reason);
        }
        finally
        {
            layer.Children.Remove(this);
            Content = null;
            TitleIcon = null;
            DataContext = null;
        }
    }

    private static Dialog CreateDialog(
        Control content,
        DialogOptions? options,
        Control placementTarget)
    {
        var dialog = new Dialog
        {
            Content          = content,
            PlacementTarget  = options?.PlacementTarget ?? placementTarget,
            MotionAnchorMode = options?.PlacementTarget is null
                ? DialogMotionAnchorMode.FallbackPlacementTarget
                : DialogMotionAnchorMode.ExplicitPlacementTarget
        };
        if (options is null)
        {
            return dialog;
        }

        dialog.Title = options.Title;
        dialog.TitleIcon = options.TitleIcon;
        dialog.IsResizable = options.IsResizable;
        dialog.IsClosable = options.IsClosable;
        dialog.IsMaskClosable = options.IsMaskClosable;
        dialog.IsMaximizable = options.IsMaximizable;
        dialog.IsMinimizable = options.IsMinimizable;
        dialog.IsDragMovable = options.IsDragMovable;
        dialog.IsFooterVisible = options.IsFooterVisible;
        dialog.HorizontalOffset = options.HorizontalOffset;
        dialog.VerticalOffset = options.VerticalOffset;
        dialog.DialogHostType = options.DialogHostType;
        dialog.StandardButtons = options.StandardButtons;
        dialog.DefaultStandardButton = options.DefaultStandardButton;
        dialog.HorizontalStartupLocation = options.HorizontalStartupLocation;
        dialog.VerticalStartupLocation = options.VerticalStartupLocation;
        dialog.HostWidth = options.HostWidth;
        dialog.HostHeight = options.HostHeight;
        dialog.HostMinWidth = options.HostMinWidth;
        dialog.HostMinHeight = options.HostMinHeight;
        dialog.HostMaxWidth = options.HostMaxWidth;
        dialog.HostMaxHeight = options.HostMaxHeight;
        dialog.BeforeCloseAsync = options.BeforeCloseAsync;
        if (options.IsMotionEnabled is { } motion)
        {
            dialog.IsMotionEnabled = motion;
        }
        if (options.EscapeStandardButton is { } escape)
        {
            dialog.EscapeStandardButton = escape;
        }

        return dialog;
    }
}

using System.Windows.Input;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Tracks whether the command of a node can execute, for one container that shows the node. The container owns one
/// instance, reports every change of the command, of its parameter and of its own activity through
/// <see cref="Update" />, and reads <see cref="CanExecute" /> to disable itself.
/// </summary>
/// <remarks>
/// The command holds the state, and through it the container, by <see cref="ICommand.CanExecuteChanged" /> only while
/// the container is active, so a detached or recycled container is never kept alive by the command. The container
/// decides whether it is active, because inside <c>OnDetachedFromVisualTree</c> the visual tree still reports it as
/// attached.
/// </remarks>
internal sealed class NavCommandState
{
    private readonly Action _canExecuteChanged;
    // The dispatcher of the thread that created the container, as AvaloniaObject.Dispatcher records it.
    private readonly Dispatcher _dispatcher = Dispatcher.CurrentDispatcher;
    private ICommand? _subscribedCommand;
    private object? _parameter;
    private EventHandler? _canExecuteChangedHandler;
    private DispatcherOperation? _pendingCanExecuteUpdate;

    /// <summary>
    /// Creates the state of one container.
    /// </summary>
    /// <param name="canExecuteChanged">
    /// Invoked on the UI thread after <see cref="CanExecute" /> changed, so that the container updates its effective
    /// enabled state.
    /// </param>
    public NavCommandState(Action canExecuteChanged)
    {
        _canExecuteChanged = canExecuteChanged;
    }

    /// <summary>
    /// Whether the tracked command can execute with its parameter. It is <see langword="true" /> while no command is
    /// tracked.
    /// </summary>
    public bool CanExecute { get; private set; } = true;

    /// <summary>
    /// Tracks <paramref name="command" /> with <paramref name="parameter" /> when <paramref name="isActive" /> is set,
    /// and nothing otherwise, then evaluates <see cref="CanExecute" /> again. The previous command is unsubscribed;
    /// at most one command is subscribed at any time.
    /// </summary>
    /// <param name="command">
    /// The command of the node, or <see langword="null" />.
    /// </param>
    /// <param name="parameter">
    /// The parameter of the command.
    /// </param>
    /// <param name="isActive">
    /// Whether the container is attached to a visual tree and bound to a node.
    /// </param>
    public void Update(ICommand? command, object? parameter, bool isActive)
    {
        _parameter = parameter;
        var activeCommand = isActive ? command : null;
        if (!ReferenceEquals(activeCommand, _subscribedCommand))
        {
            _canExecuteChangedHandler ??= HandleCanExecuteChanged;
            if (_subscribedCommand is not null)
            {
                _subscribedCommand.CanExecuteChanged -= _canExecuteChangedHandler;
            }

            _subscribedCommand = activeCommand;
            if (activeCommand is not null)
            {
                activeCommand.CanExecuteChanged += _canExecuteChangedHandler;
            }
        }

        if (_subscribedCommand is null)
        {
            AbortPendingUpdate();
        }

        UpdateCanExecute();
    }

    /// <summary>
    /// Stops tracking: unsubscribes from the command and aborts a queued evaluation.
    /// </summary>
    public void Release() => Update(null, null, isActive: false);

    // A command can raise CanExecuteChanged from any thread and many times in a row; the evaluation is queued once on
    // the UI thread.
    private void HandleCanExecuteChanged(object? sender, EventArgs e)
    {
        if (!_dispatcher.CheckAccess())
        {
            _dispatcher.Post(QueueCanExecuteUpdate, DispatcherPriority.Input);
            return;
        }

        QueueCanExecuteUpdate();
    }

    private void QueueCanExecuteUpdate()
    {
        if (_subscribedCommand is null || _pendingCanExecuteUpdate is not null)
        {
            return;
        }

        _pendingCanExecuteUpdate = _dispatcher.InvokeAsync(() =>
        {
            _pendingCanExecuteUpdate = null;
            UpdateCanExecute();
        }, DispatcherPriority.Input);
    }

    private void AbortPendingUpdate()
    {
        _pendingCanExecuteUpdate?.Abort();
        _pendingCanExecuteUpdate = null;
    }

    private void UpdateCanExecute()
    {
        var canExecute = _subscribedCommand?.CanExecute(_parameter) ?? true;
        if (canExecute != CanExecute)
        {
            CanExecute = canExecute;
            _canExecuteChanged();
        }
    }
}

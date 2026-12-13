using System.ComponentModel;
using System.Windows.Input;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Tracks whether the command of a node can execute, for one container that shows the node. The container owns one
/// instance and supplies its node only while attached. Command and parameter updates share a single observation.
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
    private INavNode? _node;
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

    public void Observe(INavNode? node)
    {
        if (ReferenceEquals(_node, node))
        {
            return;
        }

        if (_node is INotifyPropertyChanged previous)
        {
            previous.PropertyChanged -= HandleNodeChanged;
        }

        _node = node;
        if (node is INotifyPropertyChanged current)
        {
            current.PropertyChanged += HandleNodeChanged;
        }

        UpdateCommand();
    }

    private void HandleNodeChanged(object? sender, PropertyChangedEventArgs change)
    {
        if (change.PropertyName is nameof(INavNode.Command) or nameof(INavNode.CommandParameter) or "" or null)
        {
            UpdateCommand();
        }
    }

    private void UpdateCommand()
    {
        var command = _node?.Command;
        if (!ReferenceEquals(command, _subscribedCommand))
        {
            AbortPendingUpdate();
            _canExecuteChangedHandler ??= HandleCanExecuteChanged;
            if (_subscribedCommand is not null)
            {
                _subscribedCommand.CanExecuteChanged -= _canExecuteChangedHandler;
            }

            _subscribedCommand = command;
            if (command is not null)
            {
                command.CanExecuteChanged += _canExecuteChangedHandler;
            }
        }

        UpdateCanExecute();
    }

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
        var canExecute = _subscribedCommand?.CanExecute(_node?.CommandParameter) ?? true;
        if (canExecute != CanExecute)
        {
            CanExecute = canExecute;
            _canExecuteChanged();
        }
    }
}

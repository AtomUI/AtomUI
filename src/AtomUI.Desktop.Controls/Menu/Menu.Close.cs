using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

public partial class Menu
{
    /// <summary>
    /// Occurs once after the synchronous closed event has returned and the last popup of
    /// that closing operation has left its host. Reopening the menu interrupts the operation.
    /// </summary>
    public event EventHandler? CloseCompleted;

    /// <summary>
    /// Requests a logical close and waits for all submenu popups, including branches already exiting.
    /// Calls made while the menu is closing share the same operation.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancellation before the call prevents the request. Later cancellation stops only this caller's wait.
    /// </param>
    /// <returns>
    /// True after the last popup leaves, or if the menu was already closed. False if the menu is pinned
    /// or reopens before the operation completes.
    /// </returns>
    public Task<bool> CloseAsync(CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<bool>(cancellationToken);
        }

        return RequestClose().WaitAsync(cancellationToken);
    }

    private CloseOperation? _pendingClose;

    private Task<bool> RequestClose()
    {
        if (_pendingClose is { } pending)
        {
            return pending.Task;
        }
        if (IsPopupPinnedOpen && !_isClosingForLifecycle)
        {
            return Task.FromResult(false);
        }

        CancelHover();
        if (!IsOpen)
        {
            return Task.FromResult(true);
        }

        var operation = _pendingClose = new CloseOperation(this);
        try
        {
            operation.TrackPopups(this);
            if (_isClosingForLifecycle)
            {
                MenuContainer.CloseForLifecycle(this);
            }
            else
            {
                MenuContainer.CloseBranches(this);
            }

            HandleMenuClosed();
            operation.EndLogicalClose();
            return operation.Task;
        }
        catch
        {
            operation.Interrupt();
            throw;
        }
    }

    private sealed class CloseOperation(Menu owner)
    {
        private readonly TaskCompletionSource<bool> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private HashSet<Popup>? _popups;
        private bool _logicalCloseEnded;

        internal Task<bool> Task => _completion.Task;

        internal void TrackPopups(ItemsControl branch)
        {
            // A branch switched out just before Close can already have both logical open flags
            // cleared. Only the physical host distinguishes it from one that never opened.
            foreach (var container in branch.GetRealizedContainers())
            {
                if (container is MenuItemGroup group)
                {
                    TrackPopups(group);
                }
                else if (container is MenuItem { SubMenuPopup: { IsHostOpen: true } popup } item)
                {
                    TrackPopups(item);
                    if ((_popups ??= []).Add(popup))
                    {
                        popup.Closed += HandlePopupClosed;
                        popup.PropertyChanged += HandlePopupPropertyChanged;
                    }
                }
            }
        }

        internal void CloseForLifecycle()
        {
            if (_popups is null)
            {
                return;
            }
            foreach (var popup in _popups.ToArray())
            {
                if (_popups.Contains(popup))
                {
                    popup.CloseForLifecycle();
                }
            }
        }

        internal void EndLogicalClose()
        {
            _logicalCloseEnded = true;
            TryComplete();
        }

        internal void Interrupt() => Finish(false);

        private void HandlePopupClosed(object? sender, EventArgs e)
        {
            if (sender is Popup popup && _popups?.Remove(popup) == true)
            {
                Unsubscribe(popup);
                TryComplete();
            }
        }

        private void HandlePopupPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (sender is not Popup popup || !popup.IsHostOpen)
            {
                return;
            }
            if (e.Property == Popup.IsOpenProperty && popup.IsOpen)
            {
                Interrupt();
            }
            else if (e.Property == Popup.IsPlayingCloseMotionProperty && !popup.IsPlayingCloseMotion)
            {
                // Lifecycle teardown can stop a motion just before disposing the host. Check again
                // after that callback so a stopped playback cannot strand a closed branch.
                owner.Dispatcher.Post(() =>
                {
                    if (_popups?.Contains(popup) == true && popup.IsHostOpen &&
                        !popup.IsOpen && !popup.IsPlayingCloseMotion)
                    {
                        popup.CloseForLifecycle();
                    }
                }, DispatcherPriority.Loaded);
            }
        }

        private void TryComplete()
        {
            if (_logicalCloseEnded && _popups is not { Count: > 0 })
            {
                Finish(true);
            }
        }

        private void Finish(bool completed)
        {
            if (owner._pendingClose != this)
            {
                return;
            }

            owner._pendingClose = null;
            if (_popups is not null)
            {
                foreach (var popup in _popups)
                {
                    Unsubscribe(popup);
                }
                _popups.Clear();
            }
            _completion.TrySetResult(completed);
            if (completed)
            {
                owner.CloseCompleted?.Invoke(owner, EventArgs.Empty);
            }
        }

        private void Unsubscribe(Popup popup)
        {
            popup.Closed -= HandlePopupClosed;
            popup.PropertyChanged -= HandlePopupPropertyChanged;
        }
    }
}

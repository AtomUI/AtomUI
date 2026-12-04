using System.Buffers;
using AtomUI.Theme.Compilation;
using AtomUI.Theme.Resources;
using AtomUI.Theme.Schema;

namespace AtomUI.Theme;

internal sealed class ThemeContext
{
    [ThreadStatic]
    private static int t_publishDepth;

    private ThemeSnapshot _snapshot;
    private ThemePublishDelta _lastPublish = ThemePublishDelta.Everything;
    private long _publishVersion;
    private ThemeSnapshot? _ownerSlotSnapshot;
    private Dictionary<ControlTokenIdentity, int>? _ownerSlots;
    private ThemeSnapshotListener? _firstListener;
    private ThemeSnapshotListener? _lastListener;
    private int _listenerCount;

    internal ThemeContext(
        ThemeManager manager,
        ThemeSnapshot snapshot,
        long registrationId)
    {
        ArgumentNullException.ThrowIfNull(manager);
        ArgumentNullException.ThrowIfNull(snapshot);

        Manager         = manager;
        RegistrationId  = registrationId;
        _snapshot       = snapshot;
        ResourceProvider = new ThemeTokenResourceProvider(this);
    }

    internal ThemeManager Manager { get; }
    internal bool IsCompositionSnapshot { get; init; }
    internal long RegistrationId { get; }
    internal ThemeSnapshot Snapshot => Manager.PackageReadUpdate?.GetContextSnapshot(this) ?? Volatile.Read(ref _snapshot);
    internal ThemeAppearance Appearance => Snapshot.Appearance;
    internal ThemeTokenResourceProvider ResourceProvider { get; }

    /// <summary>
    /// True while a context publishes on the current thread, i.e. while the resource/Published notifications of a theme
    /// publish run.
    /// </summary>
    internal static bool IsPublishing => t_publishDepth > 0;

    /// <summary>
    /// Incremented by every <see cref="Publish" />. No binding reads it: a binding recognises the publish a
    /// notification belongs to by snapshot identity, see <see cref="ThemePublishTracker" />.
    /// </summary>
    internal long PublishVersion => Volatile.Read(ref _publishVersion);

    /// <summary>
    /// What the last <see cref="Commit" /> changed relative to the snapshot before it. <see
    /// cref="ThemePublishDelta.Everything" /> when the current snapshot was not installed by that commit (first
    /// snapshot, package read override).
    /// </summary>
    internal ThemePublishDelta LastPublish
    {
        get
        {
            var delta = Volatile.Read(ref _lastPublish);
            return ReferenceEquals(delta.Current, Snapshot) ? delta : ThemePublishDelta.Everything;
        }
    }

    internal event EventHandler? Published;

    /// <summary>
    /// The number of listeners added through <see cref="AddSnapshotListener" />; contract tests pin that
    /// subscriptions release theirs.
    /// </summary>
    internal int SnapshotListenerCount => _listenerCount;

    /// <summary>
    /// Adds a listener that <see cref="Publish" /> notifies after the <see cref="Published" /> handlers, in the order
    /// the listeners were added. Unlike a <see cref="Published" /> handler, a listener is added and removed in constant
    /// time, so controls that subscribe one by one do not copy the list of all the others. UI thread only.
    /// </summary>
    internal void AddSnapshotListener(ThemeSnapshotListener listener)
    {
        ArgumentNullException.ThrowIfNull(listener);
        if (listener.Context is not null)
        {
            throw new InvalidOperationException("The theme snapshot listener is already added to a ThemeContext.");
        }

        listener.Context  = this;
        listener.Previous = _lastListener;
        if (_lastListener is null)
        {
            _firstListener = listener;
        }
        else
        {
            _lastListener.Next = listener;
        }
        _lastListener = listener;
        _listenerCount++;
    }

    /// <summary>
    /// Removes a listener of this context; one that belongs to no context or to another one is left alone. A
    /// listener removed while a publish is running is not notified by that publish any more.
    /// </summary>
    internal void RemoveSnapshotListener(ThemeSnapshotListener listener)
    {
        ArgumentNullException.ThrowIfNull(listener);
        if (!ReferenceEquals(listener.Context, this))
        {
            return;
        }

        if (listener.Previous is null)
        {
            _firstListener = listener.Next;
        }
        else
        {
            listener.Previous.Next = listener.Next;
        }
        if (listener.Next is null)
        {
            _lastListener = listener.Previous;
        }
        else
        {
            listener.Next.Previous = listener.Previous;
        }
        listener.Context  = null;
        listener.Previous = null;
        listener.Next     = null;
        _listenerCount--;
    }

    internal void Commit(ThemeSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var previous = Volatile.Read(ref _snapshot);
        Volatile.Write(ref _lastPublish, ThemePublishDelta.Between(previous, snapshot));
        Volatile.Write(ref _snapshot, snapshot);
    }

    /// <summary>
    /// Registered-owner lookup cached per snapshot for the bindings that refresh on every publish (UI thread only,
    /// like the bindings). Returns <see langword="true" /> when the owner is registered; <paramref name="slot" /> is
    /// then its Control slot and <c>-1</c> otherwise.
    /// </summary>
    internal bool TryGetRegisteredOwnerSlot(ControlTokenIdentity owner, out int slot)
    {
        var snapshot = Snapshot;
        var slots = _ownerSlots;
        if (slots is null || !ReferenceEquals(_ownerSlotSnapshot, snapshot))
        {
            slots = new Dictionary<ControlTokenIdentity, int>();
            _ownerSlots = slots;
            _ownerSlotSnapshot = snapshot;
        }
        if (!slots.TryGetValue(owner, out slot))
        {
            slot = snapshot.Registry.TryGetControl(owner, out var descriptor) ? descriptor.Slot : -1;
            slots.Add(owner, slot);
        }
        return slot >= 0;
    }

    internal IReadOnlyList<ThemeDiagnostic> Publish(bool notifyResources = true)
    {
        var diagnostics = new List<ThemeDiagnostic>();
        Interlocked.Increment(ref _publishVersion);
        t_publishDepth++;
        try
        {
            if (notifyResources)
            {
                ThemePublishBoundary.Dispatch(
                    ResourceProvider.PublishSnapshotChanged,
                    this,
                    diagnostics,
                    $"ThemeContext[{RegistrationId}].Resources");
            }
            ThemeEventDispatcher.Dispatch(
                Published,
                this,
                EventArgs.Empty,
                diagnostics,
                $"ThemeContext[{RegistrationId}]");
            if (_listenerCount != 0)
            {
                NotifySnapshotListeners(diagnostics);
            }
        }
        finally
        {
            t_publishDepth--;
        }
        return diagnostics.AsReadOnly();
    }

    private void NotifySnapshotListeners(List<ThemeDiagnostic> diagnostics)
    {
        // A listener may add or remove listeners, itself included, so the publish walks a copy of the list.
        var count  = _listenerCount;
        var buffer = ArrayPool<ThemeSnapshotListener>.Shared.Rent(count);
        try
        {
            var index = 0;
            for (var listener = _firstListener; listener is not null; listener = listener.Next)
            {
                buffer[index++] = listener;
            }
            for (index = 0; index < count; index++)
            {
                var listener = buffer[index];
                if (!ReferenceEquals(listener.Context, this))
                {
                    continue;
                }
                try
                {
                    listener.OnPublished(this);
                }
                catch (Exception exception)
                {
                    ThemeEventDispatcher.AddObserverFailure(
                        diagnostics,
                        this,
                        $"ThemeContext[{RegistrationId}]",
                        exception);
                }
            }
        }
        finally
        {
            Array.Clear(buffer, 0, count);
            ArrayPool<ThemeSnapshotListener>.Shared.Return(buffer);
        }
    }
}

/// <summary>
/// A listener of the publishes of one <see cref="ThemeContext" />, and its own node in the list that context
/// keeps: see <see cref="ThemeContext.AddSnapshotListener" />.
/// </summary>
internal abstract class ThemeSnapshotListener
{
    /// <summary>
    /// The context the listener is added to, or <see langword="null" />. Written by that context only.
    /// </summary>
    internal ThemeContext? Context { get; set; }

    internal ThemeSnapshotListener? Previous { get; set; }

    internal ThemeSnapshotListener? Next { get; set; }

    /// <summary>
    /// Called by <see cref="ThemeContext.Publish" /> of <paramref name="context" />, the context the listener is
    /// added to. An exception is recorded as a publish diagnostic and does not reach the other listeners.
    /// </summary>
    internal abstract void OnPublished(ThemeContext context);
}

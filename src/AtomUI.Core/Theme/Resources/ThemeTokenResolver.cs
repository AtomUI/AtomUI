using AtomUI.Theme.Compilation;
using AtomUI.Theme.Derivation;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Theme.Resources;

/// <summary>
/// Reads compiled Token values for code that cannot obtain them through a resource binding. A consumer captures
/// the <see cref="ThemeSnapshot" /> that is current for the theme context of an owner, then reads global, control
/// or own Token values from that snapshot: global and control values by slot, own values by resource key.
/// The values are those of the captured snapshot until the consumer captures again, which <c>Subscribe</c>
/// triggers when the context of the owner changes or publishes. Used by the Badge, FloatButton, QRCode and Tag
/// controls of AtomUI.Controls.
/// </summary>
internal sealed class ThemeTokenResolver
{
    internal ThemeSnapshot Capture(AvaloniaObject owner)
    {
        return GetContext(owner).Snapshot;
    }

    internal (ThemeSnapshot Snapshot, int ControlSlot) CaptureControl(Control owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        return CaptureControl(owner, owner.GetType());
    }

    internal (ThemeSnapshot Snapshot, int ControlSlot) CaptureControl(
        Control owner,
        Type controlType)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(controlType);
        var snapshot = GetContext(owner).Snapshot;
        if (!snapshot.Registry.TryGetControl(controlType, out var descriptor))
        {
            throw new InvalidOperationException(
                $"Control type '{controlType.FullName}' is not registered in the captured theme schema.");
        }

        return (snapshot, descriptor.Slot);
    }

    internal T GetGlobal<T>(ThemeSnapshot snapshot, int slot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.GlobalTokenValues.Get<T>(slot);
    }

    internal T GetControl<T>(
        ThemeSnapshot snapshot,
        int controlSlot,
        int tokenSlot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentOutOfRangeException.ThrowIfNegative(controlSlot);
        if ((uint)controlSlot >= (uint)snapshot.Controls.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(controlSlot));
        }
        if ((uint)tokenSlot >= (uint)snapshot.Registry.Controls[controlSlot].OwnTokens.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(tokenSlot));
        }
        snapshot.Registry.NotifyControlFirstUse(controlSlot);
        return snapshot.Controls[controlSlot].ControlTokenValues.Get<T>(tokenSlot);
    }

    internal T GetOwn<T>(
        ThemeSnapshot snapshot,
        int controlSlot,
        object resourceKey)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(resourceKey);
        ArgumentOutOfRangeException.ThrowIfNegative(controlSlot);
        if ((uint)controlSlot >= (uint)snapshot.Controls.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(controlSlot));
        }
        if (!snapshot.Registry.TryGetControlResourceSlot(resourceKey, out var resourceControlSlot) ||
            resourceControlSlot != controlSlot)
        {
            throw new InvalidOperationException(
                $"Own Token resource key '{resourceKey}' does not belong to the captured Control.");
        }

        foreach (var token in snapshot.Registry.Controls[controlSlot].OwnTokens)
        {
            if (Equals(token.ResourceKey, resourceKey))
            {
                snapshot.Registry.NotifyControlFirstUse(controlSlot);
                return snapshot.Controls[controlSlot].ControlTokenValues.Get<T>(token.Slot);
            }
        }

        throw new InvalidOperationException(
            $"Own Token resource key '{resourceKey}' is not registered in the captured Control schema.");
    }

    internal int GetControlSlot(ThemeSnapshot snapshot, Schema.ControlTokenIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!snapshot.Registry.TryGetControl(identity, out var descriptor))
        {
            throw new KeyNotFoundException(
                $"Control Token identity '{identity}' is not registered in the captured theme snapshot.");
        }

        return descriptor.Slot;
    }

    internal T GetEffectiveGlobal<T>(
        ThemeSnapshot snapshot,
        int controlSlot,
        int tokenSlot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentOutOfRangeException.ThrowIfNegative(controlSlot);
        if ((uint)controlSlot >= (uint)snapshot.Controls.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(controlSlot));
        }

        if ((uint)tokenSlot >= (uint)snapshot.Registry.GlobalTokens.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(tokenSlot));
        }
        snapshot.Registry.NotifyControlFirstUse(controlSlot);
        return snapshot.Controls[controlSlot]
                       .GetEffectiveGlobalValue<T>(snapshot.GlobalTokenValues, tokenSlot);
    }

    internal PaletteInfo GetPresetPalette(
        ThemeSnapshot snapshot,
        PresetPrimaryColor primaryColor)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(primaryColor);
        if (!snapshot.PresetColorPalettes.TryGetValue(primaryColor, out var palette))
        {
            throw new KeyNotFoundException(
                $"Preset color palette '{primaryColor}' is not available in the captured theme snapshot.");
        }

        return palette;
    }

    internal IDisposable Subscribe(
        AvaloniaObject owner,
        Action<ThemeSnapshot> changed)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(changed);
        if (owner is not StyledElement styledOwner)
        {
            throw new InvalidOperationException(
                "Theme Token subscriptions require a StyledElement owner.");
        }
        ThemeScope.ResolveContext(styledOwner);
        return new ContextSubscription(styledOwner, changed);
    }

    private static ThemeContext GetContext(AvaloniaObject owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (owner is StyledElement styledOwner &&
            ThemeScope.ResolveContext(styledOwner) is { } context)
        {
            return context;
        }
        throw new InvalidOperationException(
            "The owner has no ThemeContext. Attach it to an AtomUI themed tree or provide an explicit owner context.");
    }

    // The subscription is its own node in the context's listener list and listens to context changes through the
    // class-level observer, so a subscribing control adds no PropertyChanged handler and releases in constant time.
    private sealed class ContextSubscription : ThemeSnapshotListener, IThemeContextListener, IDisposable
    {
        private readonly StyledElement _owner;
        private readonly Action<ThemeSnapshot> _changed;
        private ThemeContext? _context;
        private bool _disposed;

        internal ContextSubscription(
            StyledElement owner,
            Action<ThemeSnapshot> changed)
        {
            _owner   = owner;
            _changed = changed;
            ThemeContextListeners.Add(owner, this);
            _context = owner.GetValue(ThemeScope.ContextProperty);
            _context?.AddSnapshotListener(this);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            ThemeContextListeners.Remove(_owner, this);
            _context?.RemoveSnapshotListener(this);
            _context = null;
        }

        void IThemeContextListener.OnThemeContextChanged(ThemeContext? context)
        {
            if (_disposed || ReferenceEquals(_context, context))
            {
                return;
            }
            _context?.RemoveSnapshotListener(this);
            _context = context;
            if (context is not null)
            {
                context.AddSnapshotListener(this);
                _changed(context.Snapshot);
            }
        }

        internal override void OnPublished(ThemeContext context)
        {
            if (!_disposed)
            {
                _changed(context.Snapshot);
            }
        }
    }
}

using System.Runtime.CompilerServices;
using Avalonia.Threading;

namespace AtomUI.Animations;

/// <summary>
/// Determines how AtomUI combines the application motion policy with the system preference.
/// </summary>
public enum MotionPreference
{
    /// <summary>
    /// Follow the desktop accessibility setting where available.
    /// </summary>
    System,
    /// <summary>
    /// Apply final states without playing animations.
    /// </summary>
    Reduced,
    /// <summary>
    /// Allow animation when the theme and the target also allow it.
    /// </summary>
    Full
}

public sealed partial class Motion
{
    private static MotionPreference _preference;
    private static bool _systemReduced;

    // A callback can reference its own key. Keeping the pair weak lets an unmounted tree die
    // even if its styles are still subscribed to their resource owners.
    private static readonly ConditionalWeakTable<object, Action> PolicyListeners = new();

    /// <summary>
    /// Gets or sets the global motion preference on the UI thread. The default is system policy.
    /// </summary>
    public static MotionPreference Preference
    {
        get => _preference;
        set
        {
            Dispatcher.UIThread.VerifyAccess();
            if (!Enum.IsDefined(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            var previous = IsMotionReduced;
            _preference = value;
            NotifyPolicyChanged(previous);
        }
    }

    /// <summary>
    /// Gets whether the effective global preference requests reduced motion.
    /// </summary>
    public static bool IsMotionReduced => Preference == MotionPreference.Reduced ||
                                           Preference == MotionPreference.System && _systemReduced;

    internal static void SetSystemReducedMotion(bool reduced)
    {
        Dispatcher.UIThread.VerifyAccess();
        var previous = IsMotionReduced;
        _systemReduced = reduced;
        NotifyPolicyChanged(previous);
    }

    internal static void AddPolicyListener(object owner, Action callback)
    {
        PolicyListeners.Add(owner, callback);
    }

    internal static void RemovePolicyListener(object owner)
    {
        PolicyListeners.Remove(owner);
    }

    private static void NotifyPolicyChanged(bool previous)
    {
        if (previous == IsMotionReduced)
        {
            return;
        }

        // A notification can finish an active request and unsubscribe its owner.
        foreach (var entry in PolicyListeners.ToArray())
        {
            if (PolicyListeners.TryGetValue(entry.Key, out var listener))
            {
                listener();
            }
        }
    }
}

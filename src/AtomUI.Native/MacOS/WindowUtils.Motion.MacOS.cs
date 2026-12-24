using System.Diagnostics;
using AtomUI.Native.MacOS;

namespace AtomUI.Native;

internal static partial class WindowUtilsMacOS
{
    internal static IDisposable? ObserveMotionSettings(Action callback)
    {
        var name = WindowUtilsInterop.AccessibilityDisplayOptionsChanged;
        var center = WindowUtilsInterop.objc_msgSend_intptr(
            NativeMotionSettings.SharedWorkspace, WindowUtilsInterop.sel_registerName("notificationCenter"));
        if (name == IntPtr.Zero || center == IntPtr.Zero)
        {
            return null;
        }

        var instance = WindowUtilsInterop.class_createInstance(EnsureNativeNotificationObserverClass(), IntPtr.Zero);
        var observer = WindowUtilsInterop.objc_msgSend_intptr(instance, WindowUtilsInterop.InitSelector);
        if (observer == IntPtr.Zero)
        {
            return null;
        }

        var subscription = new MotionSettingsObserver(center, observer, callback);
        if (!NativeNotificationObservers.TryAdd(observer, subscription))
        {
            WindowUtilsInterop.objc_msgSend_void(observer, WindowUtilsInterop.ReleaseSelector);
            return null;
        }

        // Accessibility changes are posted on the workspace's own notification center.
        WindowUtilsInterop.objc_msgSend_void_intptr_intptr_intptr_intptr(
            center, WindowUtilsInterop.NotificationCenterAddObserverSelector,
            observer, NativeNotificationObserverCallbackSelector, name, IntPtr.Zero);
        return subscription;
    }

    private sealed class MotionSettingsObserver(IntPtr center, IntPtr observer, Action callback)
        : IDisposable, INativeNotificationTarget
    {
        private int _disposed;

        public void Notify(IntPtr notification)
        {
            if (Volatile.Read(ref _disposed) != 0)
            {
                return;
            }
            try
            {
                callback();
            }
            catch (Exception ex)
            {
                // No managed exception can cross the Objective-C callback boundary.
                Debug.WriteLine($"AtomUI macOS motion notification failed: {ex}");
            }
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                NativeNotificationObservers.TryRemove(observer, out _);
                WindowUtilsInterop.objc_msgSend_void_intptr(
                    center, WindowUtilsInterop.NotificationCenterRemoveObserverSelector, observer);
                WindowUtilsInterop.objc_msgSend_void(observer, WindowUtilsInterop.ReleaseSelector);
            }
        }
    }
}

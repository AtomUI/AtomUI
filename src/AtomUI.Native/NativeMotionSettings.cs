using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using AtomUI.Native.MacOS;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AtomUI.Native;

internal static partial class NativeMotionSettings
{
    private const uint GetClientAreaAnimation = 0x1042;

    [LibraryImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
    private static partial int SystemParametersInfo(uint action, uint parameter, out int value, uint flags);

    [SupportedOSPlatform("macos")]
    internal static IntPtr SharedWorkspace => WindowUtilsInterop.objc_msgSend_intptr(
        WindowUtilsInterop.objc_getClass("NSWorkspace"), WindowUtilsInterop.sel_registerName("sharedWorkspace"));

    internal static bool IsReducedMotionRequested()
    {
        if (OperatingSystem.IsWindows())
        {
            return SystemParametersInfo(GetClientAreaAnimation, 0, out var enabled, 0) != 0 && enabled == 0;
        }

        if (OperatingSystem.IsMacOS())
        {
            var workspace = SharedWorkspace;
            return workspace != IntPtr.Zero && WindowUtilsInterop.objc_msgSend_bool(
                workspace, WindowUtilsInterop.sel_registerName("accessibilityDisplayShouldReduceMotion"));
        }
        return false;
    }

    internal static IDisposable Subscribe(Action<bool> apply) => new Subscription(apply);

    private sealed class Subscription : IDisposable
    {
        private const uint SettingChange = 0x001A;
        private readonly Action<bool> _apply;
        private readonly IDisposable _activation;
        private readonly IDisposable? _workspace;
        private WeakReference<Window>? _activeWindow;
        private bool _disposed;

        internal Subscription(Action<bool> apply)
        {
            _apply = apply;
            Refresh();
            if (OperatingSystem.IsMacOS())
            {
                _workspace = WindowUtilsMacOS.ObserveMotionSettings(QueueRefresh);
            }
            _activation = WindowBase.IsActiveProperty.Changed.AddClassHandler<Window>(
                (window, _) => HandleActivation(window));
        }

        private void HandleActivation(Window window)
        {
            if (OperatingSystem.IsWindows())
            {
                if (window.IsActive)
                {
                    DetachWindow();
                    Win32Properties.AddWndProcHookCallback(window, HandleMessage);
                    _activeWindow = new WeakReference<Window>(window);
                }
                else if (_activeWindow?.TryGetTarget(out var active) == true && active == window)
                {
                    DetachWindow();
                }
            }

            if (window.IsActive)
            {
                Refresh();
            }
        }

        private IntPtr HandleMessage(IntPtr handle, uint message, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (message == SettingChange)
            {
                QueueRefresh();
            }
            return IntPtr.Zero;
        }

        private void QueueRefresh() => Dispatcher.UIThread.Post(Refresh);

        private void Refresh()
        {
            if (!_disposed)
            {
                _apply(IsReducedMotionRequested());
            }
        }

        private void DetachWindow()
        {
            if (OperatingSystem.IsWindows() && _activeWindow?.TryGetTarget(out var window) == true)
            {
                Win32Properties.RemoveWndProcHookCallback(window, HandleMessage);
            }
            _activeWindow = null;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            _activation.Dispose();
            _workspace?.Dispose();
            DetachWindow();
        }
    }
}

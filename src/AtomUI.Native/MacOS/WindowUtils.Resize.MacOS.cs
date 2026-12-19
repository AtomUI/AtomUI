using System.Diagnostics;
using System.Runtime.Versioning;
using Avalonia.Controls;
using static AtomUI.Native.MacOS.WindowUtilsInterop;

namespace AtomUI.Native;

internal static partial class WindowUtilsMacOS
{
    /// <summary>
    /// Keeps the last Metal drawable at its original pixel size while the window changes size.
    /// The window chrome manager owns this hook and disposes it on the AppKit thread.
    /// </summary>
    [SupportedOSPlatform("macos")]
    internal sealed class MacOSWindowResizeHook : IDisposable, INativeNotificationTarget
    {
        private static readonly IntPtr NameSelector = sel_registerName("name");
        private static readonly IntPtr IsEqualSelector = sel_registerName("isEqual:");
        private static readonly IntPtr DelegateSelector = sel_registerName("delegate");
        private static readonly IntPtr DisplayIfNeededSelector = sel_registerName("displayIfNeeded");
        private static readonly IntPtr BackingScaleFactorSelector = sel_registerName("backingScaleFactor");
        private static readonly IntPtr ContentsGravitySelector = sel_registerName("contentsGravity");
        private static readonly IntPtr ContentsScaleSelector = sel_registerName("contentsScale");
        private static readonly IntPtr SetContentsGravitySelector = sel_registerName("setContentsGravity:");
        private static readonly IntPtr SetContentsScaleSelector = sel_registerName("setContentsScale:");
        private static readonly IntPtr BeginSelector = sel_registerName("begin");
        private static readonly IntPtr CommitSelector = sel_registerName("commit");
        private static readonly IntPtr SetDisableActionsSelector = sel_registerName("setDisableActions:");
        private static readonly IntPtr Transaction = objc_getClass("CATransaction");
        private static readonly IntPtr MetalLayer = objc_getClass("CAMetalLayer");
        // AppKit resizes the frame from its lower-left origin. Preserve that edge of the drawable so the
        // old image and native title strip move together when a height change precedes presentation.
        private static readonly IntPtr BottomLeft = CreateRetainedNSString("bottomLeft");
        private static readonly IntPtr Resize = CreateRetainedNSString("resize");

        private readonly IntPtr _window;
        private readonly IntPtr _center;
        private IntPtr _observer;
        private IntPtr _layer;
        private IntPtr _originalGravity;
        private double _originalScale;
        private bool _isLiveResize;
        private bool _isDisplaying;

        private MacOSWindowResizeHook(IntPtr window, IntPtr center, IntPtr observer)
        {
            _window = window;
            _center = center;
            _observer = observer;
        }

        internal static MacOSWindowResizeHook? TryAttach(Window window)
        {
            if (window.TryGetPlatformHandle() is not { HandleDescriptor: "NSWindow" } handle ||
                handle.Handle == IntPtr.Zero || Transaction == IntPtr.Zero || MetalLayer == IntPtr.Zero ||
                Resize == IntPtr.Zero || BottomLeft == IntPtr.Zero ||
                NSWindowWillStartLiveResizeNotificationName == IntPtr.Zero ||
                NSWindowDidResizeNotificationName == IntPtr.Zero ||
                NSWindowDidEndLiveResizeNotificationName == IntPtr.Zero)
            {
                return null;
            }

            var center = objc_msgSend_intptr(objc_getClass("NSNotificationCenter"), NotificationCenterDefaultCenterSelector);
            if (center == IntPtr.Zero)
            {
                return null;
            }

            var instance = class_createInstance(EnsureNativeNotificationObserverClass(), IntPtr.Zero);
            var observer = objc_msgSend_intptr(instance, InitSelector);
            if (observer == IntPtr.Zero)
            {
                return null;
            }

            var hook = new MacOSWindowResizeHook(handle.Handle, center, observer);
            if (!NativeNotificationObservers.TryAdd(observer, hook))
            {
                objc_msgSend_void(observer, ReleaseSelector);
                return null;
            }

            try
            {
                hook.Observe(NSWindowWillStartLiveResizeNotificationName);
                hook.Observe(NSWindowDidResizeNotificationName);
                hook.Observe(NSWindowDidEndLiveResizeNotificationName);
                return hook;
            }
            catch
            {
                hook.Dispose();
                throw;
            }
        }

        private void Observe(IntPtr name)
        {
            objc_msgSend_void_intptr_intptr_intptr_intptr(_center, NotificationCenterAddObserverSelector,
                _observer, NativeNotificationObserverCallbackSelector, name, _window);
        }

        public void Notify(IntPtr notification)
        {
            if (_observer == IntPtr.Zero || notification == IntPtr.Zero)
            {
                return;
            }

            try
            {
                var name = objc_msgSend_intptr(notification, NameSelector);
                if (objc_msgSend_bool_intptr(name, IsEqualSelector, NSWindowDidResizeNotificationName))
                {
                    DisplayPendingFrame();
                }
                else if (objc_msgSend_bool_intptr(name, IsEqualSelector, NSWindowWillStartLiveResizeNotificationName))
                {
                    _isLiveResize = true;
                    PrepareFrame();
                }
                else if (objc_msgSend_bool_intptr(name, IsEqualSelector, NSWindowDidEndLiveResizeNotificationName))
                {
                    CancelResize();
                }
            }
            catch (Exception ex)
            {
                // No managed exception may escape through the Objective-C notification callback.
                Debug.WriteLine($"AtomUI macOS resize notification failed: {ex}");
            }
        }

        private void DisplayPendingFrame()
        {
            if (!_isLiveResize || _layer == IntPtr.Zero || _isDisplaying)
            {
                return;
            }

            // Avalonia invalidates the Metal layer before reporting the new view size. Let its delegate
            // draw in the same AppKit transaction so moving the origin cannot expose the old drawable's edge.
            _isDisplaying = true;
            try
            {
                objc_msgSend_void(_layer, DisplayIfNeededSelector);
            }
            finally
            {
                _isDisplaying = false;
            }
        }

        // A programmatic resize has no AppKit end notification. Its caller must finish the frame.
        internal bool PrepareFrame()
        {
            if (_observer == IntPtr.Zero)
            {
                return false;
            }

            if (_layer == IntPtr.Zero)
            {
                var layer = FindDrawingLayer();
                if (layer == IntPtr.Zero)
                {
                    return false;
                }

                var gravity = objc_msgSend_intptr(layer, ContentsGravitySelector);
                var scale = objc_msgSend_double(layer, ContentsScaleSelector);
                if (!objc_msgSend_bool_intptr(gravity, IsEqualSelector, Resize) || !double.IsFinite(scale) || scale <= 0)
                {
                    return false;
                }

                _layer = objc_msgSend_intptr(layer, RetainSelector);
                _originalGravity = objc_msgSend_intptr(gravity, RetainSelector);
                _originalScale = scale;
                UpdateScale();
            }

            return !_isLiveResize;
        }

        internal void UpdateScale()
        {
            if (_layer != IntPtr.Zero)
            {
                var scale = objc_msgSend_double(_window, BackingScaleFactorSelector);
                if (double.IsFinite(scale) && scale > 0)
                {
                    SetPlacement(BottomLeft, scale);
                }
            }
        }

        internal void CancelResize()
        {
            _isLiveResize = false;
            Restore();
        }

        internal void FinishFrame()
        {
            if (!_isLiveResize)
            {
                Restore();
            }
        }

        private IntPtr FindDrawingLayer()
        {
            // Only the window's own rendering view can supply the drawable. Never descend into native hosts.
            var content = objc_msgSend_intptr(_window, ContentViewSelector);
            var views = objc_msgSend_intptr(content, SubviewsSelector);
            var count = (long)objc_msgSend_intptr(views, CountSelector);
            var candidate = IntPtr.Zero;
            for (long i = 0; i < count; i++)
            {
                var view = objc_msgSend_intptr_long(views, ObjectAtIndexSelector, i);
                var layer = objc_msgSend_intptr(view, LayerSelector);
                if (objc_msgSend_bool_intptr(layer, IsKindOfClassSelector, MetalLayer) &&
                    objc_msgSend_intptr(layer, DelegateSelector) == view)
                {
                    // A second direct rendering surface makes ownership ambiguous.
                    if (candidate != IntPtr.Zero)
                    {
                        return IntPtr.Zero;
                    }

                    candidate = layer;
                }
            }

            return candidate;
        }

        private void SetPlacement(IntPtr gravity, double scale)
        {
            objc_msgSend_void(Transaction, BeginSelector);
            try
            {
                objc_msgSend_void_bool(Transaction, SetDisableActionsSelector, true);
                objc_msgSend_void_double(_layer, SetContentsScaleSelector, scale);
                objc_msgSend_void_intptr(_layer, SetContentsGravitySelector, gravity);
            }
            finally
            {
                objc_msgSend_void(Transaction, CommitSelector);
            }
        }

        private void Restore()
        {
            if (_layer == IntPtr.Zero)
            {
                return;
            }

            try
            {
                SetPlacement(_originalGravity, _originalScale);
            }
            finally
            {
                objc_msgSend_void(_originalGravity, ReleaseSelector);
                objc_msgSend_void(_layer, ReleaseSelector);
                _originalGravity = IntPtr.Zero;
                _layer = IntPtr.Zero;
            }
        }

        public void Dispose()
        {
            if (_observer == IntPtr.Zero)
            {
                return;
            }

            NativeNotificationObservers.TryRemove(_observer, out _);
            objc_msgSend_void_intptr(_center, NotificationCenterRemoveObserverSelector, _observer);
            objc_msgSend_void(_observer, ReleaseSelector);
            _observer = IntPtr.Zero;
            CancelResize();
        }
    }
}

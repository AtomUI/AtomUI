using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using Avalonia.Input;
using Avalonia.Input.Raw;

namespace AtomUI.Native;

// Avalonia 12.2.1 synthesizes text from an unhandled printable key after InputManager.ProcessInput returns.
// The Browser package initializer runs before Avalonia starts, so the bridge can identify keys owned by the DOM editor.
[SupportedOSPlatform("browser")]
internal sealed class BrowserInputCompatibility : IObserver<RawInputEventArgs>, IDisposable
{
    private const string BridgeName = "atomuiNativeBrowserInput";

    private readonly JSObject _bridge;
    private IDisposable? _subscription;

    private BrowserInputCompatibility(IInputManager inputManager, JSObject bridge)
    {
        _bridge = bridge;
        _subscription = inputManager.PostProcess.Subscribe(this);
        _bridge.SetProperty("active", true);
    }

    /// <summary>
    /// Activates the Browser IME bridge when its JavaScript initializer has prepared a synchronous input queue.
    /// </summary>
    /// <returns>
    /// A subscription that owns the bridge activation until disposal, or <see langword="null" /> if the bridge
    /// is unavailable or already active.
    /// </returns>
    internal static BrowserInputCompatibility? TrySubscribe(IInputManager inputManager)
    {
        var bridge = JSHost.GlobalThis.GetPropertyAsJSObject(BridgeName);
        if (bridge is null)
        {
            return null;
        }

        if (!bridge.GetPropertyAsBoolean("canActivate"))
        {
            bridge.Dispose();
            return null;
        }

        return new BrowserInputCompatibility(inputManager, bridge);
    }

    void IObserver<RawInputEventArgs>.OnNext(RawInputEventArgs input)
    {
        // Routed KeyDown has already received the original key symbol. Clear only the later fallback input.
        if (input is RawKeyEventArgs { Type: RawKeyEventType.KeyDown, KeySymbol: not null, Handled: false } key &&
            _bridge.GetPropertyAsBoolean("ownsDomText"))
        {
            key.KeySymbol = null;
        }
    }

    void IObserver<RawInputEventArgs>.OnError(Exception error)
    {
        Dispose();
    }

    void IObserver<RawInputEventArgs>.OnCompleted()
    {
        Dispose();
    }

    public void Dispose()
    {
        if (_subscription is not { } subscription)
        {
            return;
        }

        _subscription = null;
        try
        {
            _bridge.SetProperty("active", false);
        }
        finally
        {
            subscription.Dispose();
            _bridge.Dispose();
        }
    }
}

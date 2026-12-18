using Avalonia;
using Avalonia.Controls.Primitives;
using AvaloniaButton = Avalonia.Controls.Button;

namespace AtomUI.Controls.Commons;

// Opened and Closed can run after an anchor change. Read both live properties, including
// when another button takes over the same open flyout.
internal sealed class IconButtonFlyoutState(AvaloniaButton owner, Action<bool> publish)
{
    private FlyoutBase? _flyout;

    internal void Observe(FlyoutBase? flyout)
    {
        if (!ReferenceEquals(_flyout, flyout))
        {
            if (_flyout is not null)
            {
                _flyout.PropertyChanged -= HandleFlyoutChanged;
            }
            _flyout = flyout;
            if (_flyout is not null)
            {
                _flyout.PropertyChanged += HandleFlyoutChanged;
            }
        }
        Update();
    }

    private void HandleFlyoutChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (ReferenceEquals(sender, _flyout) &&
            (e.Property == FlyoutBase.IsOpenProperty || e.Property == FlyoutBase.TargetProperty))
        {
            Update();
        }
    }

    private void Update()
    {
        publish(_flyout is { IsOpen: true } && ReferenceEquals(_flyout.Target, owner));
    }
}

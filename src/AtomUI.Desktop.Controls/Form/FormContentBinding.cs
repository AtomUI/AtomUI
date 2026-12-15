using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Data;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal static class FormContentBinding
{
    // The caller supplies content outside the template. Only the runtime input type determines
    // which properties are available. The item or decorator releases the bindings on replacement or detach.
    internal static IDisposable Bind(AvaloniaObject source, Control target)
    {
        var bindings = new CompositeDisposable(3);
        var size = CustomizableSizeTypeControlProperty.SizeTypeProperty;
        if (target is ICustomizableSizeTypeAware)
        {
            bindings.Add(BindUtils.RelayBind(source, size, target, size));
        }
        else if (target is ISizeTypeAware)
        {
            bindings.Add(BindUtils.RelayBind(source, size, target, SizeTypeControlProperty.SizeTypeProperty, ToLegacySizeType));
        }
        if (target is IMotionAwareControl)
        {
            var motion = MotionAwareControlProperty.IsMotionEnabledProperty;
            bindings.Add(BindUtils.RelayBind(source, motion, target, motion));
        }
        if (target is IInputControlStyleVariantAware)
        {
            var variant = InputControlStyleVariantProperty.StyleVariantProperty;
            bindings.Add(BindUtils.RelayBind(source, variant, target, variant));
        }
        return bindings;
    }

    private static SizeType ToLegacySizeType(CustomizableSizeType sizeType)
    {
        return sizeType switch
        {
            CustomizableSizeType.Large => SizeType.Large,
            CustomizableSizeType.Small => SizeType.Small,
            _                           => SizeType.Middle
        };
    }
}

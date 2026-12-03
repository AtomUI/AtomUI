using System.Reactive.Disposables;
using System.Reactive.Linq;
using AtomUI.Media;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Core;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Utilities;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// Resolves a named foreground against the actual brush supplied by a control instance.
/// </summary>
internal static class SurfaceForegroundBinding
{
    // An AXAML MultiBinding sees only brush values: an equal-color override can change the winner
    // without changing those values. The compiled stream observes the resource before value filtering;
    // Avalonia disposes the stream and its instance-brush subscriptions when the setter deactivates.
    internal static BindingBase ForSelection(object token, StyledProperty<IBrush?> background, double minimum) =>
        Create(token, background, (owner, foreground, fill) => Fit(owner, token, foreground, fill, minimum,
            ColorContrast.FitForeground));

    internal static BindingBase ForSolidLabel(object token, StyledProperty<IBrush?> background) =>
        Create(token, background, (owner, foreground, fill) => Fit(owner, token, foreground, fill, ColorContrast.Text,
            ColorContrast.OnSolid), InputElement.IsEffectivelyEnabledProperty);

    private static BindingBase Create(object token, StyledProperty<IBrush?> background,
        Func<Control, object?, Color?, object?> fit, AvaloniaProperty<bool>? enabled = null)
    {
        var source = new ClrPropertyInfo("SurfaceForeground", target =>
        {
            var owner = (Control)target;
            var fills = owner.GetObservable(background).Select(ObserveFill).Switch();
            var foregrounds = owner.GetResourceObservable(token);
            return enabled is null
                ? foregrounds.CombineLatest(fills, (preferred, fill) => fit(owner, preferred, fill))
                : foregrounds.CombineLatest(fills, owner.GetObservable(enabled),
                    (preferred, fill, active) => active ? fit(owner, preferred, fill) : preferred);
        }, null, typeof(IObservable<object?>));
        var path = new CompiledBindingPathBuilder().Self()
            .Property(source, PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
            .StreamObservable<object?>().Build();
        return new CompiledBinding(path) { Mode = BindingMode.OneWay };
    }

    private static IObservable<Color?> ObserveFill(IBrush? fill)
    {
        static Color VisibleColor(ISolidColorBrush brush) =>
            brush.Color.SetAlphaF(brush.Color.GetAlphaF() * brush.Opacity);

        if (fill is not SolidColorBrush mutable)
        {
            return Observable.Return(fill is ISolidColorBrush solid ? (Color?)VisibleColor(solid) : null);
        }

        // A shared application brush can outlive the entire list, even when an off-tree control
        // keeps its theme setters. Keep the subscription weak and remove it when the brush is replaced.
        return Observable.Create<Color?>(observer =>
        {
            var listener = new WeakEventSubscriber<AvaloniaPropertyChangedEventArgs>();
            listener.Event += (_, _, change) =>
            {
                if (change.Property == SolidColorBrush.ColorProperty || change.Property == Brush.OpacityProperty)
                {
                    observer.OnNext(VisibleColor(mutable));
                }
            };
            WeakEvents.AvaloniaPropertyChanged.Subscribe(mutable, listener);
            observer.OnNext(VisibleColor(mutable));
            return Disposable.Create(() => WeakEvents.AvaloniaPropertyChanged.Unsubscribe(mutable, listener));
        });
    }

    private static object? Fit(Control owner, object token, object? preferred, Color? fill, double minimum,
        Func<Color, Color, double, Color> resolve)
    {
        if (preferred is not ISolidColorBrush ink || fill is not { } background)
        {
            return preferred;
        }
        var foreground = ink.Color.SetAlphaF(ink.Color.GetAlphaF() * ink.Opacity);
        if (foreground.A == 0)
        {
            return preferred;
        }
        if (background.A < byte.MaxValue)
        {
            var key = OwnerTokenBinding.GetResourceKey(ThemeScope.GetTokenOwner(owner), SharedTokenKind.ColorBgContainer);
            if (!owner.TryFindResource(key, owner.ActualThemeVariant, out var value) ||
                value is not ISolidColorBrush { Color.A: byte.MaxValue, Opacity: 1 } backdrop)
            {
                return preferred;
            }
            background = ColorUtils.OnBackground(background, backdrop.Color);
        }
        if (ColorContrast.Readability(foreground, background) >= minimum ||
            ThemeTokenResourceProvider.TryFindExplicitTokenResource(owner, token, out _))
        {
            return preferred;
        }
        return new ImmutableSolidColorBrush(resolve(foreground, background, minimum));
    }
}

using System.Reactive.Disposables;
using System.Reactive.Linq;
using AtomUI.Controls.Primitives;
using AtomUI.Media;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using AtomUI.Theme.Schema;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Core;
using Avalonia.Input;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Utilities;

namespace AtomUI.Controls.Data;

/// <summary>
/// Fits the foreground a ControlTheme setter gives a part to the fill a control instance supplies as a brush, by the
/// rule the design language gives the <see cref="SurfaceUsage" /> (<see cref="InstanceSurface" />). The fill is kept:
/// only an instance that names a color with its scale can move the fill, and it does so in the control before the
/// brush reaches the bound property.
/// </summary>
/// <remarks>
/// A foreground that the current resource scope sets explicitly, and the theme foreground of a disabled part where the
/// factory says so, are kept as they are. A translucent fill is composited over <c>ColorBgContainer</c> of the token
/// owner; a gradient, an image or no fill keeps the foreground.
/// </remarks>
internal static class ContrastAwareForegroundBinding
{
    private static readonly ThemeTokenResolver s_resolver = new();

    // An AXAML MultiBinding sees only brush values: an equal-color override can change the winner without changing
    // those values. The compiled stream observes the resource before value filtering; Avalonia disposes the stream and
    // its instance-brush subscriptions when the setter deactivates.

    /// <summary>
    /// Text or a mark on a fill that is either the theme's own or one the application supplies; only an application
    /// fill is fitted. The theme publishes its fill in <paramref name="themeFill" /> and projects that same brush onto
    /// <paramref name="background" />, so the effective background is the theme's exactly while no application value
    /// replaces it. The theme's own pairing of foreground and fill is never rewritten.
    /// </summary>
    internal static BindingBase OnInstanceFill(object token, StyledProperty<IBrush?> background,
        StyledProperty<IBrush?> themeFill, SurfaceUsage usage) =>
        Create(token, background, usage, themeFill: themeFill);

    /// <summary>
    /// As <see cref="OnInstanceFill" />, for a part whose foreground the control computes into
    /// <paramref name="preferred" /> together with the fill it publishes in <paramref name="themeFill" />, such as a
    /// colored tag or tooltip: while the effective background is that fill, the computed foreground is used as is;
    /// a background the application supplies instead gets a foreground fitted to it. <paramref name="labelToken" />
    /// names, for the control in its current state, the foreground token the computed foreground comes from; when that
    /// token is set explicitly in the current resource scope and the computed foreground is its value, it is kept. A
    /// <see cref="SharedTokenKind" /> is looked up in the scope of the control's token owner.
    /// </summary>
    internal static BindingBase OnInstanceFill(StyledProperty<IBrush?> preferred, StyledProperty<IBrush?> background,
        StyledProperty<IBrush?> themeFill, SurfaceUsage usage, Func<Control, object?>? labelToken = null) =>
        Create(null, background, usage, themeFill: themeFill, preferredProperty: preferred, labelToken: labelToken);

    /// <summary>
    /// A foreground the theme gives in <paramref name="preferred" /> on a fill that only ever comes from the application,
    /// such as a palette swatch: always fitted to the fill by the rule of <paramref name="usage" />.
    /// </summary>
    internal static BindingBase OnApplicationFill(StyledProperty<IBrush?> preferred, StyledProperty<IBrush?> background,
        SurfaceUsage usage) =>
        Create(null, background, usage, preferredProperty: preferred);

    /// <summary>
    /// The label of a part whose fill only the theme or the control's own instance color decision sets, such as a badge
    /// indicator: the label the control fitted together with an instance fill, handed in
    /// <paramref name="instanceLabel" />, otherwise the theme's paired foreground. The binding fits nothing itself, so
    /// the theme's pairing is never rewritten. A label token set explicitly and the theme foreground of a disabled part
    /// are kept.
    /// </summary>
    internal static BindingBase OnSolidFill(object token, StyledProperty<IBrush?> instanceLabel)
    {
        var source = new ClrPropertyInfo("InstanceLabelForeground", target =>
        {
            var owner = (Control)target;
            return owner.GetResourceObservable(token).CombineLatest(owner.GetObservable(instanceLabel),
                owner.GetObservable(InputElement.IsEffectivelyEnabledProperty),
                (preferred, label, active) =>
                    active && label is not null &&
                    !ThemeTokenResourceProvider.TryFindExplicitTokenResource(owner, token, out _)
                        ? label
                        : preferred);
        }, null, typeof(IObservable<object?>));
        var path = new CompiledBindingPathBuilder().Self()
            .Property(source, PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
            .StreamObservable<object?>().Build();
        return new CompiledBinding(path) { Mode = BindingMode.OneWay };
    }

    private static BindingBase Create(object? token, StyledProperty<IBrush?> background, SurfaceUsage usage,
        StyledProperty<IBrush?>? themeFill = null, StyledProperty<IBrush?>? preferredProperty = null,
        Func<Control, object?>? labelToken = null)
    {
        var source = new ClrPropertyInfo("ContrastAwareForeground", target =>
        {
            var owner = (Control)target;
            var settled = owner.GetObservable(background)
                               .Select(_ => SettledFill(owner, background))
                               .DistinctUntilChanged(ReferenceEqualityComparer.Instance);
            var fills = settled.Select(fill => ObserveFill((IBrush?)fill)).Switch();
            var foregrounds = preferredProperty is not null
                ? owner.GetObservable(preferredProperty).Select(static brush => (object?)brush)
                : owner.GetResourceObservable(token!);
            // The fill is the theme's own while the settled background is the very brush the theme published. The
            // theme projects its fill onto the background, so the background can report a new theme fill before the
            // theme fill's own observers run: both are read as they are at evaluation, never from a stale emission.
            var themeChanges = themeFill is null
                ? Observable.Return<object?>(null)
                : owner.GetObservable(themeFill).Select(static brush => (object?)brush);
            // A computed foreground does not change when its label token is set explicitly to the value it already
            // has, or such a value is removed; the resource scope reports both, so the explicit identity is read again.
            var resourceChanges = labelToken is null
                ? Observable.Return<object?>(null)
                : Observable.FromEventPattern<ResourcesChangedEventArgs>(
                                handler => owner.ResourcesChanged += handler,
                                handler => owner.ResourcesChanged -= handler)
                            .Select(static _ => (object?)null)
                            .StartWith((object?)null);
            // The theme fill can also report its new brush before the background it is projected onto: until the
            // projection runs, the background still holds the previous theme brush, which is the theme's too.
            IBrush? currentThemeFill = null;
            IBrush? previousThemeFill = null;
            object? last = null;
            return foregrounds.CombineLatest(fills, themeChanges, resourceChanges, (preferred, fill, _, _) =>
            {
                if (themeFill is not null)
                {
                    var theme = owner.GetValue(themeFill);
                    if (!ReferenceEquals(theme, currentThemeFill))
                    {
                        previousThemeFill = currentThemeFill;
                        currentThemeFill = theme;
                    }
                }
                var label = preferredProperty is not null ? owner.GetValue(preferredProperty) : preferred;
                var result = themeFill is not null && IsThemeFill(owner, background, currentThemeFill, previousThemeFill)
                    ? label
                    : Fit(owner, labelToken?.Invoke(owner) ?? token, usage, label, fill);
                // A fitted brush of the color already published is not published again: descendants inherit the
                // foreground, and a new instance of an equal color would invalidate them for nothing.
                if (result is ImmutableSolidColorBrush fresh && last is ImmutableSolidColorBrush previous &&
                    !ReferenceEquals(fresh, previous) && fresh.Color == previous.Color &&
                    fresh.Opacity.Equals(previous.Opacity))
                {
                    return last;
                }
                last = result;
                return result;
            });
        }, null, typeof(IObservable<object?>));
        var path = new CompiledBindingPathBuilder().Self()
            .Property(source, PropertyInfoAccessorFactory.CreateInpcPropertyAccessor)
            .StreamObservable<object?>().Build();
        return new CompiledBinding(path) { Mode = BindingMode.OneWay };
    }

    private static bool IsThemeFill(Control owner, StyledProperty<IBrush?> background, IBrush? themeFill,
        IBrush? previousThemeFill)
    {
        var settled = SettledFill(owner, background);
        return settled is not null && (ReferenceEquals(settled, themeFill) || ReferenceEquals(settled, previousThemeFill));
    }

    // The fill the part settles on, never a frame of its color transition: the base value, or the effective value when
    // there is no base value (a control writes the fill with SetCurrentValue). While styles re-apply, the base value can
    // be briefly absent during a transition; the frame then shown is not a fill, or a theme fill would be fitted.
    private static IBrush? SettledFill(Control owner, StyledProperty<IBrush?> background) =>
        owner.GetBaseValue(background) is { HasValue: true } value
            ? value.Value
            : owner.IsAnimating(background) ? null : owner.GetValue(background);

    // The label is kept when it is the value of its token set explicitly: for a token-bound foreground that is the token
    // itself, for a computed one only while the control still uses the token's value.
    private static bool IsExplicitLabel(Control owner, ControlTokenIdentity? tokenOwner, object? token,
        ISolidColorBrush ink)
    {
        if (token is null)
        {
            return false;
        }
        var key = token is SharedTokenKind kind ? OwnerTokenBinding.GetResourceKey(tokenOwner, kind) : token;
        return ThemeTokenResourceProvider.TryFindExplicitTokenResource(owner, key, out var value) &&
               value is ISolidColorBrush brush && brush.Color == ink.Color;
    }

    private static IObservable<Color?> ObserveFill(IBrush? fill) => SolidFillObserver.Observe(fill);

    private static object? Fit(Control owner, object? token, SurfaceUsage usage, object? preferred, Color? fill)
    {
        if (preferred is not ISolidColorBrush ink || fill is not { } background)
        {
            return preferred;
        }
        var foreground = ink.Color.SetAlphaF(ink.Color.GetAlphaF() * ink.Opacity);
        var tokenOwner = ThemeScope.GetTokenOwner(owner);
        if (foreground.A == 0 || IsExplicitLabel(owner, tokenOwner, token, ink))
        {
            return preferred;
        }
        var backdropKey = OwnerTokenBinding.GetResourceKey(tokenOwner, SharedTokenKind.ColorBgContainer);
        var backdrop = owner.TryFindResource(backdropKey, owner.ActualThemeVariant, out var value) &&
                       value is ISolidColorBrush { Color.A: byte.MaxValue, Opacity: 1 } surface
            ? surface.Color
            : Colors.Transparent;
        if (background.A < byte.MaxValue && backdrop.A != byte.MaxValue)
        {
            return preferred;
        }

        var snapshot = ThemeScope.ResolveContext(owner)?.Snapshot;
        var light = Colors.White;
        var dark = Colors.Black;
        int? slot = null;
        if (snapshot is not null)
        {
            var inks = SurfaceInks.Read(s_resolver, snapshot, owner, foreground);
            light = inks.Light;
            dark = inks.Dark;
            slot = inks.ViewSlot;
        }
        var result = InstanceSurface.Resolve(snapshot, usage, new SurfaceInks(foreground, light, dark, backdrop, slot),
            new SurfaceColor(background, true), []).Foreground;
        return result == foreground ? preferred : new ImmutableSolidColorBrush(result);
    }
}

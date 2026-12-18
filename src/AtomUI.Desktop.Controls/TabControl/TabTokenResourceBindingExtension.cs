using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Data;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Reads a Tab Token from the instance whose control theme supplied the resource scope.
/// </summary>
internal sealed class TabTokenResourceBindingExtension(string name) : MarkupExtension
{
    #region 公共属性定义

    // Generated items panels and shared part templates have different templated parents.
    // Inherit the resource source from the concrete Tab theme over the same path as its parts.
    public static readonly AttachedProperty<StyledElement?> OwnerProperty =
        AvaloniaProperty.RegisterAttached<StyledElement, StyledElement?>(
            "Owner", typeof(TabTokenResourceBindingExtension), inherits: true);

    public static StyledElement? GetOwner(StyledElement element) => element.GetValue(OwnerProperty);
    public static void SetOwner(StyledElement element, StyledElement? owner) => element.SetValue(OwnerProperty, owner);

    #endregion

    // Reuse one resource listener per active key on a host across all its parts. The observable
    // stops listening when the last part unbinds, and the cache does not keep the host alive.
    private static readonly ConditionalWeakTable<StyledElement, Dictionary<object, TokenResourceObservable>> s_observables = new();
    private static readonly ClrPropertyInfo s_resourceProperty = new("TabTokenResource", null, null, typeof(object));

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var resource = GetResource(name);
        var path = new CompiledBindingPathBuilder()
                   .Self()
                   .Property(s_resourceProperty, (reference, _) => new ResourceAccessor(reference, resource))
                   .Build();
        return new CompiledBinding(path) { Mode = BindingMode.OneWay };
    }

    private static Resource GetResource(string name) => name switch
    {
        "InkBarColor" => new(
            TabControlTokenKey.InkBarColor, TabStripTokenKey.InkBarColor,
            null, null, null),
        "HorizontalItemGutter" => new(
            TabControlTokenKey.HorizontalItemGutter, TabStripTokenKey.HorizontalItemGutter,
            null, null, 0d),
        "VerticalItemGutter" => new(
            TabControlTokenKey.VerticalItemGutter, TabStripTokenKey.VerticalItemGutter,
            null, null, 0d),
        "CardGutter" => new(
            null, null,
            CardTabControlTokenKey.CardGutter, CardTabStripTokenKey.CardGutter, 0d),
        "AddTabButtonMarginHorizontal" => new(
            null, null,
            CardTabControlTokenKey.AddTabButtonMarginHorizontal, CardTabStripTokenKey.AddTabButtonMarginHorizontal, default(Thickness)),
        "AddTabButtonMarginVertical" => new(
            null, null,
            CardTabControlTokenKey.AddTabButtonMarginVertical, CardTabStripTokenKey.AddTabButtonMarginVertical, default(Thickness)),
        // A missing title resource must leave Avalonia's font default intact. Text layout rejects zero.
        "TitleFontSize" => new(
            TabControlTokenKey.TitleFontSize, TabStripTokenKey.TitleFontSize,
            CardTabControlTokenKey.TitleFontSize, CardTabStripTokenKey.TitleFontSize, AvaloniaProperty.UnsetValue,
            Small: new(
                TabControlTokenKey.TitleFontSizeSM, TabStripTokenKey.TitleFontSizeSM,
                CardTabControlTokenKey.TitleFontSizeSM, CardTabStripTokenKey.TitleFontSizeSM, AvaloniaProperty.UnsetValue),
            Large: new(
                TabControlTokenKey.TitleFontSizeLG, TabStripTokenKey.TitleFontSizeLG,
                CardTabControlTokenKey.TitleFontSizeLG, CardTabStripTokenKey.TitleFontSizeLG, AvaloniaProperty.UnsetValue)),
        "TitleFontWeight" => new(
            TabControlTokenKey.TitleFontWeight, TabStripTokenKey.TitleFontWeight,
            CardTabControlTokenKey.TitleFontWeight, CardTabStripTokenKey.TitleFontWeight, FontWeight.Normal),
        "HorizontalItemMargin" => new(
            TabControlTokenKey.HorizontalItemMargin, TabStripTokenKey.HorizontalItemMargin,
            CardTabControlTokenKey.HorizontalItemMargin, CardTabStripTokenKey.HorizontalItemMargin, default(Thickness)),
        "ItemColor" => new(
            TabControlTokenKey.ItemColor, TabStripTokenKey.ItemColor,
            CardTabControlTokenKey.ItemColor, CardTabStripTokenKey.ItemColor, null),
        "ItemHoverColor" => new(
            TabControlTokenKey.ItemHoverColor, TabStripTokenKey.ItemHoverColor,
            CardTabControlTokenKey.ItemHoverColor, CardTabStripTokenKey.ItemHoverColor, null),
        "ItemSelectedColor" => new(
            TabControlTokenKey.ItemSelectedColor, TabStripTokenKey.ItemSelectedColor,
            CardTabControlTokenKey.ItemSelectedColor, CardTabStripTokenKey.ItemSelectedColor, null),
        "ItemIconMargin" => new(
            TabControlTokenKey.ItemIconMargin, TabStripTokenKey.ItemIconMargin,
            CardTabControlTokenKey.ItemIconMargin, CardTabStripTokenKey.ItemIconMargin, default(Thickness)),
        "CloseIconMargin" => new(
            TabControlTokenKey.CloseIconMargin, TabStripTokenKey.CloseIconMargin,
            CardTabControlTokenKey.CloseIconMargin, CardTabStripTokenKey.CloseIconMargin, default(Thickness)),
        "MenuIndicatorPaddingHorizontal" => new(
            TabControlTokenKey.MenuIndicatorPaddingHorizontal, TabStripTokenKey.MenuIndicatorPaddingHorizontal,
            CardTabControlTokenKey.MenuIndicatorPaddingHorizontal, CardTabStripTokenKey.MenuIndicatorPaddingHorizontal, default(Thickness)),
        "MenuIndicatorPaddingVertical" => new(
            TabControlTokenKey.MenuIndicatorPaddingVertical, TabStripTokenKey.MenuIndicatorPaddingVertical,
            CardTabControlTokenKey.MenuIndicatorPaddingVertical, CardTabStripTokenKey.MenuIndicatorPaddingVertical, default(Thickness)),
        "BoxShadowTabsOverflowLeft" => new(
            TabControlTokenKey.BoxShadowTabsOverflowLeft, TabStripTokenKey.BoxShadowTabsOverflowLeft,
            CardTabControlTokenKey.BoxShadowTabsOverflowLeft, CardTabStripTokenKey.BoxShadowTabsOverflowLeft, default(BoxShadows)),
        "BoxShadowTabsOverflowRight" => new(
            TabControlTokenKey.BoxShadowTabsOverflowRight, TabStripTokenKey.BoxShadowTabsOverflowRight,
            CardTabControlTokenKey.BoxShadowTabsOverflowRight, CardTabStripTokenKey.BoxShadowTabsOverflowRight, default(BoxShadows)),
        "BoxShadowTabsOverflowTop" => new(
            TabControlTokenKey.BoxShadowTabsOverflowTop, TabStripTokenKey.BoxShadowTabsOverflowTop,
            CardTabControlTokenKey.BoxShadowTabsOverflowTop, CardTabStripTokenKey.BoxShadowTabsOverflowTop, default(BoxShadows)),
        "BoxShadowTabsOverflowBottom" => new(
            TabControlTokenKey.BoxShadowTabsOverflowBottom, TabStripTokenKey.BoxShadowTabsOverflowBottom,
            CardTabControlTokenKey.BoxShadowTabsOverflowBottom, CardTabStripTokenKey.BoxShadowTabsOverflowBottom, default(BoxShadows)),
        "HorizontalItemPadding" => new(
            TabControlTokenKey.HorizontalItemPadding, TabStripTokenKey.HorizontalItemPadding,
            null, null, default(Thickness),
            Small: new(
                TabControlTokenKey.HorizontalItemPaddingSM, TabStripTokenKey.HorizontalItemPaddingSM,
                null, null, default(Thickness)),
            Large: new(
                TabControlTokenKey.HorizontalItemPaddingLG, TabStripTokenKey.HorizontalItemPaddingLG,
                null, null, default(Thickness))),
        "CardPadding" => new(
            null, null,
            CardTabControlTokenKey.CardPadding, CardTabStripTokenKey.CardPadding, default(Thickness),
            Small: new(
                null, null,
                CardTabControlTokenKey.CardPaddingSM, CardTabStripTokenKey.CardPaddingSM, default(Thickness)),
            Large: new(
                null, null,
                CardTabControlTokenKey.CardPaddingLG, CardTabStripTokenKey.CardPaddingLG, default(Thickness))),
        "CardBg" => new(
            null, null,
            CardTabControlTokenKey.CardBg, CardTabStripTokenKey.CardBg, null),
        "VerticalItemPadding" => new(
            null, null,
            CardTabControlTokenKey.VerticalItemPadding, CardTabStripTokenKey.VerticalItemPadding, default(Thickness)),
        _ => throw new ArgumentException($"Unknown Tab Token: {name}", nameof(name))
    };

    private sealed record Resource(
        object? ControlKey, object? StripKey, object? CardControlKey, object? CardStripKey, object? Fallback,
        Resource? Small = null, Resource? Large = null)
    {
        internal object? GetKey(StyledElement owner) => owner switch
        {
            TabControl or TabItem { Shape: TabSharp.Line } => ControlKey,
            TabStrip or TabStripItem { Shape: TabSharp.Line } => StripKey,
            CardTabControl or TabItem { Shape: TabSharp.Card } => CardControlKey,
            CardTabStrip or TabStripItem { Shape: TabSharp.Card } => CardStripKey,
            _ => null
        };

        internal Resource ForSize(SizeType size) => size switch
        {
            SizeType.Small => Small ?? this,
            SizeType.Large => Large ?? this,
            _ => this
        };
    }

    private static IObservable<object?> Observe(StyledElement? owner, Resource resource)
    {
        if (owner is null)
        {
            return Observable.Return(resource.Fallback);
        }
        if (resource.Small is null)
        {
            return ObserveKey(owner, resource);
        }

        var sizes = owner switch
        {
            BaseTabControl tabs => tabs.GetObservable(BaseTabControl.SizeTypeProperty),
            BaseTabStrip strip => strip.GetObservable(BaseTabStrip.SizeTypeProperty),
            TabItem item => item.GetObservable(TabItem.EffectiveSizeTypeProperty),
            TabStripItem item => item.GetObservable(TabStripItem.EffectiveSizeTypeProperty),
            _ => Observable.Return(SizeType.Middle)
        };
        return sizes.Select(size => ObserveKey(owner, resource.ForSize(size))).Switch();
    }

    private static IObservable<object?> ObserveKey(StyledElement owner, Resource resource)
    {
        if (resource.GetKey(owner) is not { } key)
        {
            return Observable.Return(resource.Fallback);
        }

        var observables = s_observables.GetOrCreateValue(owner);
        if (!observables.TryGetValue(key, out var source))
        {
            source = new TokenResourceObservable(owner, key, null);
            observables.Add(key, source);
        }
        return source;
    }

    private sealed class ResourceAccessor(
        WeakReference<object?> reference, Resource resource) : IPropertyAccessor
    {
        private IDisposable? _ownerSubscription;
        private IDisposable? _valueSubscription;
        private Action<object?>? _listener;

        public Type PropertyType => typeof(object);
        public object? Value { get; private set; } = AvaloniaProperty.UnsetValue;

        public bool SetValue(object? value, BindingPriority priority) => false;

        public void Subscribe(Action<object?> listener)
        {
            Unsubscribe();
            _listener = listener;
            if (reference.TryGetTarget(out var source) && source is StyledElement target)
            {
                // Both observables publish immediately. A setter can remove the style or
                // change the inherited owner before Subscribe returns its disposable.
                var subscription = new SingleAssignmentDisposable();
                _ownerSubscription = subscription;
                subscription.Disposable = target.GetObservable(OwnerProperty).Subscribe(ObserveOwner);
            }
            else
            {
                Publish(resource.Fallback);
            }
        }

        private void ObserveOwner(StyledElement? owner)
        {
            // A standalone item has no inherited tab owner. Resolve its shape tokens in its own
            // scope without making the item a token owner for the content it hosts.
            if (owner is null && reference.TryGetTarget(out var target) && target is StyledElement element)
            {
                var item = element is TabItem or TabStripItem ? element : element.TemplatedParent as StyledElement;
                if (item is TabItem or TabStripItem)
                {
                    owner = item;
                }
            }

            _valueSubscription?.Dispose();
            var subscription = new SingleAssignmentDisposable();
            _valueSubscription = subscription;
            subscription.Disposable = Observe(owner, resource).Subscribe(Publish);
        }

        private void Publish(object? value)
        {
            var effective = ReferenceEquals(value, AvaloniaProperty.UnsetValue) ? resource.Fallback : value;
            if (!Equals(Value, effective))
            {
                Value = effective;
                _listener?.Invoke(effective);
            }
        }

        public void Unsubscribe()
        {
            _listener = null;
            _ownerSubscription?.Dispose();
            _ownerSubscription = null;
            _valueSubscription?.Dispose();
            _valueSubscription = null;
            Value = AvaloniaProperty.UnsetValue;
        }

        public void Dispose() => Unsubscribe();
    }
}

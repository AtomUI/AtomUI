# `AtomUI.Core.dll` · API

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Animations.AbstractMotion`

```diff
- public AtomUI.Theme.Resources.SharedTokenKind? DurationToken { get; set; }
+ public AtomUI.Theme.Resources.SharedTokenKey? DurationToken { get; set; }
- public AtomUI.Theme.Resources.SharedTokenKind? EasingToken { get; set; }
+ public AtomUI.Theme.Resources.SharedTokenKey? EasingToken { get; set; }
```

## `AtomUI.Theme.Resources.BaseControlTheme`

```diff
- public BaseControlTheme()
+ protected BaseControlTheme()
- public BaseControlTheme(System.Type targetType)
+ protected BaseControlTheme(System.Type targetType)
```

## `AtomUI.Theme.Resources.ControlTokenAccessor`

```diff
+ public T GetEffectiveGlobal<T>(AtomUI.Theme.Resources.SharedTokenKey token)
- public T GetEffectiveGlobal<T>(AtomUI.Theme.Resources.SharedTokenKind token)
+ public T GetGlobal<T>(AtomUI.Theme.Resources.SharedTokenKey token)
- public T GetGlobal<T>(AtomUI.Theme.Resources.SharedTokenKind token)
```

## `AtomUI.Theme.Schema.ControlTokenIdentity`

```diff
+ [System.ComponentModel.EditorBrowsableAttribute(System.ComponentModel.EditorBrowsableState.Never)] public static AtomUI.Theme.Schema.ControlTokenIdentity ForControl<TKey>(System.Type controlType, string catalog, string id, int ownTokenCount) where TKey : struct, System.Enum
```

## `AtomUI.Theme.Resources.ControlTokenResourceKey`

```diff
+ public static object Global(AtomUI.Theme.Schema.ControlTokenIdentity identity, AtomUI.Theme.Resources.SharedTokenKey kind)
- public static object Global(AtomUI.Theme.Schema.ControlTokenIdentity identity, AtomUI.Theme.Resources.SharedTokenKind kind)
```

## `AtomUI.Dimension`

```diff
+ public static bool TryParse(string? s, out AtomUI.Dimension dimension)
- public static AtomUI.Dimension operator /(AtomUI.Dimension a, AtomUI.Dimension b)
+ public static double operator /(AtomUI.Dimension a, AtomUI.Dimension b)
- public static AtomUI.Dimension operator /(double a, AtomUI.Dimension b)
```

## `AtomUI.Controls.IconProvider<TIconKind>`

```diff
- public IconProvider()
+ protected IconProvider()
- public IconProvider(TIconKind kind)
+ protected IconProvider(TIconKind kind)
```

## `AtomUI.Theme.IThemeManager`

```diff
+ AtomUI.Theme.ThemeSelectionResult ResolveSelection(AtomUI.Theme.ThemeSelection selection, AtomUI.Theme.ThemeAppearance? systemAppearance = null)
```

## `AtomUI.OutlineEdges`

```diff
+ public enum AtomUI.OutlineEdges : int
+ All = 0
+ Bottom = 1
+ public OutlineEdges()
```

## `AtomUI.OutlineVisibility`

```diff
+ public enum AtomUI.OutlineVisibility : int
+ Always = 0
+ WhenActive = 1
+ WhenHoveredOrActive = 2
+ public OutlineVisibility()
```

## `AtomUI.Theme.Resources.OwnerTokenResourceExtension`

```diff
- public AtomUI.Theme.Resources.SharedTokenKind? Kind { get; set; }
+ public AtomUI.Theme.Resources.SharedTokenKey? Kind { get; set; }
+ public OwnerTokenResourceExtension(AtomUI.Theme.Resources.SharedTokenKey kind)
- public OwnerTokenResourceExtension(AtomUI.Theme.Resources.SharedTokenKind kind)
```

## `AtomUI.Data.TokenResourceBinder`

```diff
+ public static System.IDisposable CreateControlTokenBinding(Avalonia.Controls.Control owner, Avalonia.AvaloniaObject target, Avalonia.AvaloniaProperty targetProperty, AtomUI.Theme.Resources.SharedTokenKey resourceKey, Avalonia.Data.BindingPriority priority = Template, System.Func<object?, object?>? converter = null)
- public static System.IDisposable CreateControlTokenBinding(Avalonia.Controls.Control owner, Avalonia.AvaloniaObject target, Avalonia.AvaloniaProperty targetProperty, AtomUI.Theme.Resources.SharedTokenKind resourceKey, Avalonia.Data.BindingPriority priority = Template, System.Func<object?, object?>? converter = null)
+ public static System.IDisposable CreateControlTokenBinding(Avalonia.Controls.Control target, Avalonia.AvaloniaProperty targetProperty, AtomUI.Theme.Resources.SharedTokenKey resourceKey, Avalonia.Data.BindingPriority priority = Template, System.Func<object?, object?>? converter = null)
- public static System.IDisposable CreateControlTokenBinding(Avalonia.Controls.Control target, Avalonia.AvaloniaProperty targetProperty, AtomUI.Theme.Resources.SharedTokenKind resourceKey, Avalonia.Data.BindingPriority priority = Template, System.Func<object?, object?>? converter = null)
+ public static System.IDisposable CreateGlobalTokenBinding(Avalonia.AvaloniaObject target, Avalonia.AvaloniaProperty targetProperty, AtomUI.Theme.Resources.SharedTokenKey resourceKey, Avalonia.Data.BindingPriority priority = Template, System.Func<object?, object?>? converter = null)
- public static System.IDisposable CreateGlobalTokenBinding(Avalonia.AvaloniaObject target, Avalonia.AvaloniaProperty targetProperty, AtomUI.Theme.Resources.SharedTokenKind resourceKey, Avalonia.Data.BindingPriority priority = Template, System.Func<object?, object?>? converter = null)
```

## `AtomUI.Theme.Resources.TokenResourceExtension<TTokenKind>`

```diff
- public TokenResourceExtension()
+ protected TokenResourceExtension()
- public TokenResourceExtension(TTokenKind kind)
+ protected TokenResourceExtension(TTokenKind kind)
```

## `AtomUI.Theme.Resources.TokenTransitions`

```diff
- public static readonly Avalonia.AttachedProperty<AtomUI.Theme.Resources.SharedTokenKind?> DurationProperty
+ public static readonly Avalonia.AttachedProperty<AtomUI.Theme.Resources.SharedTokenKey?> DurationProperty
- public static readonly Avalonia.AttachedProperty<AtomUI.Theme.Resources.SharedTokenKind?> EasingProperty
+ public static readonly Avalonia.AttachedProperty<AtomUI.Theme.Resources.SharedTokenKey?> EasingProperty
- public static AtomUI.Theme.Resources.SharedTokenKind? GetDuration(Avalonia.Animation.TransitionBase transition)
+ public static AtomUI.Theme.Resources.SharedTokenKey? GetDuration(Avalonia.Animation.TransitionBase transition)
- public static AtomUI.Theme.Resources.SharedTokenKind? GetEasing(Avalonia.Animation.TransitionBase transition)
+ public static AtomUI.Theme.Resources.SharedTokenKey? GetEasing(Avalonia.Animation.TransitionBase transition)
+ public static void SetDuration(Avalonia.Animation.TransitionBase transition, AtomUI.Theme.Resources.SharedTokenKey? kind)
- public static void SetDuration(Avalonia.Animation.TransitionBase transition, AtomUI.Theme.Resources.SharedTokenKind? kind)
+ public static void SetEasing(Avalonia.Animation.TransitionBase transition, AtomUI.Theme.Resources.SharedTokenKey? kind)
- public static void SetEasing(Avalonia.Animation.TransitionBase transition, AtomUI.Theme.Resources.SharedTokenKind? kind)
```

## `AtomUI.Controls.TransitionUtils`

```diff
+ public static Avalonia.Animation.ITransition CreateTransition<T>(Avalonia.AvaloniaProperty targetProperty, AtomUI.Theme.Resources.SharedTokenKey? durationResourceKey = null, Avalonia.Animation.Easings.Easing? easing = null, System.TimeSpan? delay = null) where T : Avalonia.Animation.TransitionBase, new()
- public static Avalonia.Animation.ITransition CreateTransition<T>(Avalonia.AvaloniaProperty targetProperty, AtomUI.Theme.Resources.SharedTokenKind? durationResourceKey = null, Avalonia.Animation.Easings.Easing? easing = null, System.TimeSpan? delay = null) where T : Avalonia.Animation.TransitionBase, new()
```

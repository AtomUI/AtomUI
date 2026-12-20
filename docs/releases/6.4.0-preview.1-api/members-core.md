# AtomUI.Core · CP0002

[Binary compatibility · 二进制兼容性](compatibility.md#cp0002) · [API index · 变更索引](overview.md)

6.3.5 signatures to migrate · 需要迁移的旧签名

```text
AtomUI.Dimension AtomUI.Dimension.operator /(AtomUI.Dimension, AtomUI.Dimension)
AtomUI.Dimension AtomUI.Dimension.operator /(double, AtomUI.Dimension)
AtomUI.Theme.Resources.SharedTokenKind? AtomUI.Animations.AbstractMotion.DurationToken.get
AtomUI.Theme.Resources.SharedTokenKind? AtomUI.Animations.AbstractMotion.EasingToken.get
Avalonia.Animation.ITransition AtomUI.Controls.TransitionUtils.CreateTransition<T>(Avalonia.AvaloniaProperty, AtomUI.Theme.Resources.SharedTokenKind?, Avalonia.Animation.Easings.Easing?, System.TimeSpan?)
System.IDisposable AtomUI.Data.TokenResourceBinder.CreateControlTokenBinding(Avalonia.Controls.Control, Avalonia.AvaloniaObject, Avalonia.AvaloniaProperty, AtomUI.Theme.Resources.SharedTokenKind, Avalonia.Data.BindingPriority, System.Func<object?, object?>?)
System.IDisposable AtomUI.Data.TokenResourceBinder.CreateControlTokenBinding(Avalonia.Controls.Control, Avalonia.AvaloniaProperty, AtomUI.Theme.Resources.SharedTokenKind, Avalonia.Data.BindingPriority, System.Func<object?, object?>?)
System.IDisposable AtomUI.Data.TokenResourceBinder.CreateGlobalTokenBinding(Avalonia.AvaloniaObject, Avalonia.AvaloniaProperty, AtomUI.Theme.Resources.SharedTokenKind, Avalonia.Data.BindingPriority, System.Func<object?, object?>?)
T AtomUI.Theme.Resources.ControlTokenAccessor.GetEffectiveGlobal<T>(AtomUI.Theme.Resources.SharedTokenKind)
T AtomUI.Theme.Resources.ControlTokenAccessor.GetGlobal<T>(AtomUI.Theme.Resources.SharedTokenKind)
object AtomUI.Theme.Resources.ControlTokenResourceKey.Global(AtomUI.Theme.Schema.ControlTokenIdentity, AtomUI.Theme.Resources.SharedTokenKind)
AtomUI.Theme.Resources.SharedTokenKind? AtomUI.Theme.Resources.OwnerTokenResourceExtension.Kind.get
AtomUI.Theme.Resources.OwnerTokenResourceExtension.OwnerTokenResourceExtension(AtomUI.Theme.Resources.SharedTokenKind)
AtomUI.Theme.Resources.SharedTokenResourceExtension.SharedTokenResourceExtension(AtomUI.Theme.Resources.SharedTokenKind)
Avalonia.AttachedProperty<AtomUI.Theme.Resources.SharedTokenKind?> AtomUI.Theme.Resources.TokenTransitions.DurationProperty
Avalonia.AttachedProperty<AtomUI.Theme.Resources.SharedTokenKind?> AtomUI.Theme.Resources.TokenTransitions.EasingProperty
AtomUI.Theme.Resources.SharedTokenKind? AtomUI.Theme.Resources.TokenTransitions.GetDuration(Avalonia.Animation.TransitionBase)
AtomUI.Theme.Resources.SharedTokenKind? AtomUI.Theme.Resources.TokenTransitions.GetEasing(Avalonia.Animation.TransitionBase)
void AtomUI.Theme.Resources.TokenTransitions.SetDuration(Avalonia.Animation.TransitionBase, AtomUI.Theme.Resources.SharedTokenKind?)
void AtomUI.Theme.Resources.TokenTransitions.SetEasing(Avalonia.Animation.TransitionBase, AtomUI.Theme.Resources.SharedTokenKind?)
```

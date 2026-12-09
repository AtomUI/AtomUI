using System.Reactive.Disposables;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.Utilities;
using AtomUI.Media;

namespace AtomUI.Controls.Primitives;

/// <summary>
/// Observes the visible color of a fill an application supplies: a mutable <see cref="SolidColorBrush" /> reports its
/// <c>Color</c> and <c>Opacity</c> changes, an immutable solid brush reports once, and any other brush reports
/// <see langword="null" />.
/// </summary>
internal static class SolidFillObserver
{
    public static IObservable<Color?> Observe(IBrush? fill)
    {
        if (fill is not SolidColorBrush mutable)
        {
            return Observable.Return(fill is ISolidColorBrush solid ? (Color?)VisibleColor(solid) : null);
        }

        // A shared application brush can outlive the control that reads it. Keep the subscription weak and remove it
        // when the observer unsubscribes.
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

    /// <summary>
    /// Calls <paramref name="changed" /> whenever a mutable solid brush among <paramref name="fills" /> changes its
    /// visible color; returns <see langword="null" /> when none of them can change.
    /// </summary>
    public static IDisposable? OnChanged(IEnumerable<IBrush?> fills, Action changed)
    {
        CompositeDisposable? subscriptions = null;
        foreach (var fill in fills.OfType<SolidColorBrush>().Distinct())
        {
            (subscriptions ??= new CompositeDisposable()).Add(Observe(fill).Skip(1).Subscribe(_ => changed()));
        }
        return subscriptions;
    }

    private static Color VisibleColor(ISolidColorBrush brush) =>
        brush.Color.SetAlphaF(brush.Color.GetAlphaF() * brush.Opacity);
}

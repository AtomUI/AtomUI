using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Helpers that bind an item container of a navigation control to its entry.
/// </summary>
internal static class NavEntryBinding
{
    /// <summary>
    /// Runs <paramref name="bindEntry" /> each time <paramref name="host" /> is attached to a visual tree and disposes
    /// what it bound when the host is detached, so that the resources of an entry resolve against the mounted
    /// navigation and the subscriptions do not outlive it. Disposing <paramref name="disposables" /> ends it.
    /// </summary>
    public static void BindWhileAttached(Control host, Action<CompositeDisposable> bindEntry,
                                         CompositeDisposable disposables)
    {
        var attachment = new SerialDisposable();

        void BindCurrentEntry()
        {
            var scope = new CompositeDisposable();
            // Own the scope before publishing values: a callback can recycle the container.
            attachment.Disposable = scope;
            if (!scope.IsDisposed)
            {
                bindEntry(scope);
            }

            if (!host.IsAttachedToVisualTree())
            {
                scope.Dispose();
            }
        }

        void Attach(object? sender, VisualTreeAttachmentEventArgs e) => BindCurrentEntry();
        void Detach(object? sender, VisualTreeAttachmentEventArgs e) => attachment.Disposable = null;

        host.AttachedToVisualTree   += Attach;
        host.DetachedFromVisualTree += Detach;
        disposables.Add(Disposable.Create(() =>
        {
            host.AttachedToVisualTree   -= Attach;
            host.DetachedFromVisualTree -= Detach;
            attachment.Dispose();
        }));
        if (host.IsAttachedToVisualTree())
        {
            BindCurrentEntry();
        }
    }

    // The node and the fallback template come from different runtime owners, possibly across a popup.
    // ControlTheme cannot reach both. The entry scope releases both observations on detach or reuse.
    public static void BindHeaderTemplate(CompositeDisposable scope, ItemsControl navigation, INavNode node,
                                          Control item, AvaloniaProperty<IDataTemplate?> property)
    {
        if (!scope.IsDisposed)
        {
            scope.Add(item.Bind(property, ObserveHeaderTemplate(node).CombineLatest(
                navigation.GetObservable(ItemsControl.ItemTemplateProperty), (template, fallback) => template ?? fallback)));
        }
    }

    /// <summary>
    /// Observes the <c>HeaderTemplate</c> of <paramref name="node" />, starting with its current value.
    /// </summary>
    private static IObservable<IDataTemplate?> ObserveHeaderTemplate(INavNode node)
    {
        return node switch
        {
            NavNode navNode => navNode.GetObservable(NavNode.HeaderTemplateProperty),
            INotifyPropertyChanged observableNode => Observable
                .FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                    handler => observableNode.PropertyChanged += handler,
                    handler => observableNode.PropertyChanged -= handler)
                .Where(change => string.IsNullOrEmpty(change.EventArgs.PropertyName) ||
                                 change.EventArgs.PropertyName == nameof(INavNode.HeaderTemplate))
                .Select(_ => node.HeaderTemplate)
                .StartWith(node.HeaderTemplate),
            _ => Observable.Return(node.HeaderTemplate)
        };
    }
}

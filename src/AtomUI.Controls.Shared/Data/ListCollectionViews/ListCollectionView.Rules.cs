using System.ComponentModel;
using Avalonia.Threading;
using Avalonia.Utilities;

namespace AtomUI.Controls.Data;

internal sealed partial class ListCollectionView
{
    private RuleSubscriptions? _rules;

    private void ObserveRules(ListCollectionViewGroupRoot? grouping)
    {
        var rules = grouping?.Rules;
        if (_filters is not null)
        {
            foreach (var rule in _filters)
            {
                if (rule is INotifyPropertyChanged observable)
                {
                    (rules ??= new(ReferenceEqualityComparer.Instance)).Add(observable);
                }
            }
        }
        if (_sorts is not null)
        {
            foreach (var rule in _sorts)
            {
                if (rule is INotifyPropertyChanged observable)
                {
                    (rules ??= new(ReferenceEqualityComparer.Instance)).Add(observable);
                }
            }
        }
        if (rules is not null)
        {
            _rules ??= new RuleSubscriptions(this);
        }
        _rules?.Synchronize(rules);
    }

    private sealed class RuleSubscriptions : IDisposable
    {
        // Several views may share a rule. Keep one weak channel separate from row bindings.
        private static readonly WeakEvent<INotifyPropertyChanged, PropertyChangedEventArgs> RuleChanged =
            WeakEvent.Register<INotifyPropertyChanged, PropertyChangedEventArgs>((rule, notify) =>
            {
                var subscribed = true;
                void Changed(object? sender, PropertyChangedEventArgs args)
                {
                    if (Dispatcher.UIThread.CheckAccess())
                    {
                        notify(rule, args);
                    }
                    else
                    {
                        Dispatcher.UIThread.Post(() =>
                        {
                            if (subscribed)
                            {
                                notify(rule, args);
                            }
                        });
                    }
                }

                rule.PropertyChanged += Changed;
                return () =>
                {
                    subscribed = false;
                    rule.PropertyChanged -= Changed;
                };
            });

        private readonly HashSet<INotifyPropertyChanged> _active = new(ReferenceEqualityComparer.Instance);
        private readonly WeakEventSubscriber<PropertyChangedEventArgs> _listener = new();

        internal RuleSubscriptions(ListCollectionView view)
        {
            _listener.Event += (sender, _, _) =>
            {
                if (sender is INotifyPropertyChanged rule && _active.Contains(rule))
                {
                    view.VerifyConfigurationChange();
                    var property = rule switch
                    {
                        IListFilterDescription => nameof(FilterDescriptions),
                        IListSortDescription => nameof(SortDescriptions),
                        _ => nameof(GroupDescriptions)
                    };
                    view.Configure(property, firstPage: true);
                }
            };
        }

        internal void Synchronize(HashSet<INotifyPropertyChanged>? rules)
        {
            foreach (var current in _active)
            {
                if (rules?.Contains(current) != true)
                {
                    RuleChanged.Unsubscribe(current, _listener);
                }
            }
            if (rules is null)
            {
                _active.Clear();
                return;
            }
            _active.IntersectWith(rules);
            foreach (var rule in rules)
            {
                if (_active.Add(rule))
                {
                    RuleChanged.Subscribe(rule, _listener);
                }
            }
        }

        public void Dispose() => Synchronize(null);
    }
}

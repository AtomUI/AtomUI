using System.Collections.ObjectModel;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Owns one manager's cards and their deadlines. The collection survives template replacement,
/// and each close operation works on the cards present before user callbacks start.
/// </summary>
internal sealed class FeedbackStack<TCard> : IDisposable where TCard : Control, IFeedbackStackItem
{
    private readonly ObservableCollection<TCard> _cards = new();
    private readonly Func<TCard, Action?> _releaseCard;
    private FeedbackStackPresenter? _presenter;
    private FeedbackLifetimeScheduler? _scheduler;
    private bool _isAttached;
    private bool _pauseOnHover = true;

    internal bool IsDisposed { get; private set; }

    internal FeedbackStack(Func<TCard, Action?> releaseCard)
    {
        _releaseCard = releaseCard;
    }

    internal void SetPresenter(FeedbackStackPresenter? presenter)
    {
        if (_presenter is not null)
        {
            _presenter.StackHoverChanged -= OnStackHoverChanged;
            _presenter.ProgressVisibilityChanged -= RefreshProgress;
            _presenter.ItemsSource = null;
        }

        _presenter = IsDisposed ? null : presenter;
        if (_presenter is not null)
        {
            _presenter.StackHoverChanged += OnStackHoverChanged;
            _presenter.ProgressVisibilityChanged += RefreshProgress;
            _presenter.ItemsSource = _cards;
        }
        UpdatePause();
    }

    internal void Attach()
    {
        _isAttached = true;
        UpdatePause();
    }

    internal void Detach()
    {
        _isAttached = false;
        UpdatePause();
        if (!IsDisposed && _cards.Count != 0)
        {
            // A layer migration can reattach inside the same detach cascade. Removing containers
            // while Avalonia is walking the old visual tree would mutate that walk.
            Dispatcher.UIThread.Post(ReleaseDetachedCards);
        }
    }

    private void ReleaseDetachedCards()
    {
        if (_isAttached || IsDisposed)
        {
            return;
        }
        foreach (var card in _cards.ToArray())
        {
            if (IsDisposed)
            {
                break;
            }
            Close(card);
        }
    }

    internal TimeSpan? GetRemaining(TCard card) => _scheduler?.GetRemaining(card);

    internal void RefreshProgress() => _scheduler?.Refresh();

    internal void UpdateCards<T>(Control manager, StyledProperty<T> source, AvaloniaProperty<T> target)
    {
        if (IsDisposed || _cards.Count == 0)
        {
            return;
        }

        // Show creates cards before a presenter exists. Their configuration must also follow the manager
        // across template changes. Disabling motion can synchronously close cards and reenter the manager.
        foreach (var card in _cards.ToArray())
        {
            if (!IsDisposed && !card.IsClosed)
            {
                card.SetValue(target, manager.GetValue(source));
            }
        }
    }

    internal void SetPauseOnHover(bool enabled)
    {
        _pauseOnHover = enabled;
        UpdatePause();
        UpdateCardPauses();
    }

    internal void SetItemPaused(IFeedbackStackItem item, bool isPointerOver)
    {
        if (_pauseOnHover && _presenter?.IsStackEnabled != true)
        {
            _scheduler?.SetPaused(item, isPointerOver);
        }
    }

    private void OnStackHoverChanged(object? sender, EventArgs e)
    {
        UpdatePause();
        UpdateCardPauses();
    }

    private void UpdatePause()
    {
        _scheduler?.SetAllPaused(!_isAttached || (_pauseOnHover && _presenter?.IsStackInteraction == true));
    }

    private void UpdateCardPauses()
    {
        if (_scheduler is null)
        {
            return;
        }
        var pauseCards = _pauseOnHover && _presenter is { IsStackEnabled: false };
        foreach (var card in _cards)
        {
            _scheduler.SetPaused(card, pauseCards && card.IsPointerOver);
        }
    }

    internal void Add(TCard card, TimeSpan expiration, int maxItems, WindowFeedbackHost? host)
    {
        _cards.Add(card);
        host?.Activate();
        if (expiration > TimeSpan.Zero)
        {
            if (_scheduler is null)
            {
                _scheduler = new FeedbackLifetimeScheduler();
                UpdatePause();
            }
            _scheduler.Register(card, expiration);
        }
        if (maxItems > 0 && _cards.Count > maxItems)
        {
            CloseOldest(maxItems);
        }
    }

    private void CloseOldest(int maxItems)
    {
        var excess = -maxItems;
        TCard? oldest = null;
        foreach (var card in _cards)
        {
            if (!card.IsClosing && !card.IsClosed)
            {
                oldest ??= card;
                excess++;
            }
        }
        if (excess <= 0)
        {
            return;
        }
        if (excess == 1)
        {
            Close(oldest!);
            return;
        }

        var batch = new TCard[excess];
        var count = 0;
        foreach (var card in _cards)
        {
            if (!card.IsClosing && !card.IsClosed)
            {
                batch[count++] = card;
                if (count == excess)
                {
                    break;
                }
            }
        }
        for (var i = 0; i < count && !IsDisposed; i++)
        {
            Close(batch[i]);
        }
    }

    internal void DestroyAll()
    {
        var cards = _cards.ToArray();
        for (var i = cards.Length - 1; i >= 0 && !IsDisposed; i--)
        {
            Close(cards[i]);
        }
    }

    private void Close(TCard card)
    {
        _scheduler?.Remove(card);
        card.RequestClose();
    }

    internal void CompleteClose(TCard card)
    {
        _scheduler?.Remove(card);
        if (IsDisposed || !_cards.Remove(card))
        {
            return;
        }
        var callback = _releaseCard(card);
        try
        {
            callback?.Invoke();
        }
        catch (Exception exception)
        {
            System.Diagnostics.Debug.WriteLine($"Feedback close callback failed: {exception.Message}");
        }
    }

    public void Dispose()
    {
        if (IsDisposed)
        {
            return;
        }
        IsDisposed = true;
        _scheduler?.Dispose();
        _scheduler = null;
        SetPresenter(null);
        foreach (var card in _cards)
        {
            _releaseCard(card);
        }
        _cards.Clear();
    }
}

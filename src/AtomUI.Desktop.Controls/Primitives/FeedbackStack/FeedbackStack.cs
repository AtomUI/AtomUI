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
    private IFeedbackStackItem? _hoveredCard;
    private bool _isAttached;
    private FeedbackHoverPauseMode _hoverPauseMode;

    internal bool IsDisposed { get; private set; }

    internal FeedbackStack(Func<TCard, Action?> releaseCard)
    {
        _releaseCard = releaseCard;
    }

    internal void SetPresenter(FeedbackStackPresenter? presenter)
    {
        if (_presenter is not null)
        {
            _presenter.StackHoverChanged -= HandleStackHoverChanged;
            _presenter.ProgressVisibilityChanged -= RefreshProgress;
            _presenter.ItemsSource = null;
        }

        _presenter = IsDisposed ? null : presenter;
        if (_presenter is not null)
        {
            _presenter.StackHoverChanged += HandleStackHoverChanged;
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

    private FeedbackHoverPauseMode EffectiveHoverPauseMode =>
        _hoverPauseMode != FeedbackHoverPauseMode.Auto
            ? _hoverPauseMode
            : _presenter?.IsStackEnabled == true
                ? FeedbackHoverPauseMode.AllCards
                : FeedbackHoverPauseMode.HoveredCard;

    internal void SetHoverPauseMode(FeedbackHoverPauseMode mode)
    {
        _hoverPauseMode = mode;
        UpdatePause();
    }

    internal void SetItemPaused(IFeedbackStackItem item, bool isPointerOver)
    {
        if (EffectiveHoverPauseMode == FeedbackHoverPauseMode.HoveredCard &&
            (isPointerOver || ReferenceEquals(item, _hoveredCard)))
        {
            SetHoveredCard(isPointerOver ? item : null);
        }
    }

    private void HandleStackHoverChanged(object? sender, EventArgs e) => UpdatePause();

    private void SetHoveredCard(IFeedbackStackItem? card)
    {
        // Layout updates can be frequent. Only the previous and current hits can change their own pause.
        if (ReferenceEquals(_hoveredCard, card))
        {
            return;
        }
        if (_hoveredCard is not null)
        {
            _scheduler?.SetPaused(_hoveredCard, false);
        }
        _hoveredCard = card;
        if (card is not null)
        {
            _scheduler?.SetPaused(card, true);
        }
    }

    private void UpdatePause()
    {
        if (_scheduler is null)
        {
            return;
        }

        var mode = EffectiveHoverPauseMode;
        var pauseAll = !_isAttached ||
                       (mode == FeedbackHoverPauseMode.AllCards && _presenter?.IsListHovered == true);
        if (pauseAll)
        {
            _scheduler.SetAllPaused(true);
        }
        SetHoveredCard(mode == FeedbackHoverPauseMode.HoveredCard ? _presenter?.GetHoveredCard() : null);
        if (!pauseAll)
        {
            _scheduler.SetAllPaused(false);
        }
    }

    internal void UpdateExpiration(TCard card, TimeSpan? expiration)
    {
        // The manager sets Expiration before the card joins the queue.
        if (IsDisposed || card.Request is null || card.IsClosing || card.IsClosed)
        {
            return;
        }
        if (expiration is not { } duration || duration <= TimeSpan.Zero)
        {
            _scheduler?.Remove(card);
            return;
        }

        if (_scheduler is null)
        {
            _scheduler = new FeedbackLifetimeScheduler();
            UpdatePause();
        }
        _scheduler.Register(card, duration, ReferenceEquals(card, _hoveredCard));
    }

    internal void Add(TCard card, object request, TimeSpan expiration, int maxItems, WindowFeedbackHost? host)
    {
        card.Request = request;
        _cards.Add(card);
        host?.Activate();
        UpdateExpiration(card, expiration);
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

    internal void CloseRequest(object request)
    {
        foreach (var card in _cards)
        {
            if (!card.IsClosing && !card.IsClosed && ReferenceEquals(card.Request, request))
            {
                Close(card);
                return;
            }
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
        if (ReferenceEquals(card, _hoveredCard))
        {
            _hoveredCard = null;
        }
        card.Request = null;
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
        _hoveredCard = null;
        foreach (var card in _cards)
        {
            card.Request = null;
            _releaseCard(card);
        }
        _cards.Clear();
    }
}

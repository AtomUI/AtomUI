using System.ComponentModel;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Desktop.Controls.Primitives;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

public abstract partial class AbstractAutoComplete
{
    private void UpdatePopupLayoutTokenSubscription()
    {
        _popupLayoutTokens?.Dispose();
        _popupLayoutTokens = PopupLayoutTokenResourceKeys?.Observe(this, RefreshPopupLayout);
        RefreshPopupLayout();
    }

    private void RefreshPopupLayout()
    {
        var previousRowHeight = _itemHeight;
        _itemHeight = CandidatePopupLayoutTokenResourceKeys.ReadLength(_popupLayoutTokens?.GetValue(0), _itemHeight) ?? 0;
        var padding = CandidatePopupLayoutTokenResourceKeys.ReadPadding(_popupLayoutTokens?.GetValue(1), PopupContentPadding);
        if (padding != PopupContentPadding)
        {
            PopupContentPadding = padding;
        }
        else if (!previousRowHeight.Equals(_itemHeight))
        {
            ConfigureMaxPopupHeight();
        }
    }

    private void UpdatePlacement()
    {
        PopupPlacement = Placement == AutoCompletePlacementMode.Bottom
            ? PlacementMode.BottomEdgeAlignedLeft
            : PlacementMode.TopEdgeAlignedLeft;
        UpdatePopupAnchor();
    }

    /// <summary>
    /// Lets a multiline editor align the popup with the caret. A single-line editor uses the input bounds.
    /// </summary>
    private protected virtual void UpdatePopupAnchor()
    {
    }

    private void UpdateInputPassThrough()
    {
        if (_popup != null)
        {
            _popup.OverlayInputPassThroughElement = IsPopupPinnedOpen ? null : InputBox;
        }
    }

    private bool CanOpen() => IsQueryEnabled && CanEdit();

    private bool CanEdit() => IsEffectivelyEnabled && IsEffectivelyVisible && IsVisible && !IsReadOnly;

    private void HandleDropDownRequest()
    {
        PseudoClasses.Set(AutoCompletePseudoClass.CandidatePopupOpen, IsDropDownOpen);
        if (_popup is not { } popup || !this.IsAttachedToVisualTree())
        {
            return;
        }
        if (IsDropDownOpen)
        {
            if (!CanOpen())
            {
                CloseForLifecycle();
            }
            else if (popup.IsOpen)
            {
                popup.CancelCloseAnimation();
            }
            else if (_queryOrigin is QueryOrigin.Edit or QueryOrigin.Complete && !IsLoading && _view?.Count > 0)
            {
                OpenPopup(popup);
            }
            else
            {
                StartQuery(QueryOrigin.Open, Value);
            }
        }
        else if (popup.IsOpen)
        {
            if (IsPopupPinnedOpen && CanOpen())
            {
                SetCurrentValue(IsDropDownOpenProperty, true);
                return;
            }
            var args = new CancelEventArgs();
            NotifyDropDownClosing(args);
            if (args.Cancel && CanOpen())
            {
                SetCurrentValue(IsDropDownOpenProperty, true);
            }
            else if (!IsDropDownOpen && ReferenceEquals(popup, _popup))
            {
                if (IsLoading || _view?.Count > 0)
                {
                    CancelQuery();
                }
                popup.IsOpen = false;
            }
        }
        else if (IsLoading)
        {
            CancelQuery();
        }
    }

    private void ApplyPopupRequest(bool hasMatches)
    {
        var open = CanOpen() && (hasMatches || IsPopupPinnedOpen);
        if (open != IsDropDownOpen)
        {
            SetCurrentValue(IsDropDownOpenProperty, open);
        }
        else if (open && _popup is { IsOpen: false } popup)
        {
            OpenPopup(popup);
        }
    }

    private void OpenPopup(Popup popup)
    {
        var args = new CancelEventArgs();
        NotifyDropDownOpening(args);
        if (!IsDropDownOpen || !ReferenceEquals(popup, _popup))
        {
            return;
        }
        if (args.Cancel)
        {
            SetCurrentValue(IsDropDownOpenProperty, false);
            return;
        }
        // Read the current scope before the first popup measure. Reopens share the subscription
        // until the template or the visual attachment changes.
        if (_popupLayoutTokens == null)
        {
            UpdatePopupLayoutTokenSubscription();
        }
        ConfigurePopupWidth(Bounds.Width);
        UpdatePopupAnchor();
        popup.IsOpen = true;
    }

    private void Dismiss()
    {
        if (!IsPopupPinnedOpen)
        {
            if (IsDropDownOpen)
            {
                SetCurrentValue(IsDropDownOpenProperty, false);
            }
            if (!IsDropDownOpen)
            {
                CancelQuery();
            }
        }
    }

    private void CloseForLifecycle()
    {
        CancelQuery();
        ReleaseOpenSubscriptions();
        _popup?.CloseForLifecycle();
        SetCurrentValue(IsDropDownOpenProperty, false);
        ClearView();
    }

    private void HandleWindowDeactivated(object? sender, EventArgs e) => Dismiss();

    private void HandlePopupOpened(object? sender, EventArgs e)
    {
        ReleaseOpenSubscriptions();
        var subscriptions = new CompositeDisposable();
        _subscriptionsOnOpen = subscriptions;
        this.SubscribeAncestorIsVisible(HandleAncestorVisibility, subscriptions);
        if (ReferenceEquals(_subscriptionsOnOpen, subscriptions))
        {
            NotifyDropDownOpened(EventArgs.Empty);
        }
    }

    private void HandleAncestorVisibility(bool visible)
    {
        if (!visible)
        {
            CloseForLifecycle();
        }
    }

    private void ReleaseOpenSubscriptions()
    {
        _subscriptionsOnOpen?.Dispose();
        _subscriptionsOnOpen = null;
    }

    private void HandlePopupClosed(object? sender, EventArgs e)
    {
        ReleaseOpenSubscriptions();
        if (IsDropDownOpen)
        {
            CancelQuery();
            SetCurrentValue(IsDropDownOpenProperty, false);
        }
        NotifyDropDownClosed(EventArgs.Empty);
    }
}

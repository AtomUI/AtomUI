using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal enum TourStepPosition
{
    First,
    Middle,
    Last,
    OnePage
}

internal enum TourStepNavType
{
    Previous,
    Next,
    Finished,
}

internal sealed class TourStepsView : ItemsControl
{
    #region 公共属性定义

    public static readonly StyledProperty<TourStyleType> StyleTypeProperty =
        Tour.StyleTypeProperty.AddOwner<TourStepsView>();

    public static readonly StyledProperty<TourIndicator?> IndicatorProperty =
        Tour.IndicatorProperty.AddOwner<TourStepsView>();

    public TourStyleType StyleType
    {
        get => GetValue(StyleTypeProperty);
        set => SetValue(StyleTypeProperty, value);
    }

    public TourIndicator? Indicator
    {
        get => GetValue(IndicatorProperty);
        set => SetValue(IndicatorProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<TourStepPosition> IndexPositionProperty =
        AvaloniaProperty.Register<TourStepsView, TourStepPosition>(nameof(IndexPosition));

    internal TourStepPosition IndexPosition
    {
        get => GetValue(IndexPositionProperty);
        private set => SetValue(IndexPositionProperty, value);
    }

    #endregion

    private Panel? _actionsPanel;
    private Button? _next;
    private Button? _finish;
    private int _actionCount;
    private (int Index, int Count, TourStyleType Style)? _lastActionState;
    private TourStep? _current;

    static TourStepsView()
    {
        Button.ClickEvent.AddClassHandler<TourStepsView>((view, e) => view.HandleButtonClick(e));
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<TourStep>(item, out recycleKey);
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new TourStep();
    }

    protected override void ContainerForItemPreparedOverride(Control container, object? item, int index)
    {
        base.ContainerForItemPreparedOverride(container, item, index);
        if (TemplatedParent is Tour owner && index == owner.CurrentIndex && item is ITourStepOption option)
        {
            ShowStep(owner, (TourStep)container, option);
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ClearActions();
        base.OnApplyTemplate(e);
        _actionsPanel = e.NameScope.Find<Panel>("ActionsLayout");
        _next         = e.NameScope.Find<Button>("NextButton");
        _finish       = e.NameScope.Find<Button>("FinishButton");
        UpdateActions();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateActions();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ClearActions();
        base.OnDetachedFromVisualTree(e);
    }

    #region 内部协作 API

    internal void ReleaseItems()
    {
        ClearActions();
        ClearCurrent();
        ItemsSource = null;
        Indicator = null;
    }

    internal void FocusNavigation()
    {
        var button = IndexPosition is TourStepPosition.Last or TourStepPosition.OnePage ? _finish : _next;
        button?.Focus();
    }

    internal void ClearCurrent()
    {
        if (_current is not null)
        {
            _current.IsCurrent = false;
            _current = null;
        }
    }

    internal void Present(Tour owner, ITourStepOption step)
    {
        var index = owner.CurrentIndex;
        IndexPosition = owner.StepCount == 1 ? TourStepPosition.OnePage :
            index == 0 ? TourStepPosition.First :
            index == owner.StepCount - 1 ? TourStepPosition.Last : TourStepPosition.Middle;

        if (ContainerFromIndex(index) is TourStep card)
        {
            ShowStep(owner, card, step);
        }
        SyncActions(owner);
    }

    internal void UpdateActions()
    {
        if (_actionsPanel is null || TemplatedParent is not Tour owner || !this.IsAttachedToVisualTree())
        {
            return;
        }
        ClearActions();
        foreach (var control in owner.CustomActions)
        {
            _actionsPanel.Children.Insert(_actionCount++, control);
            if (control is ITourAction action)
            {
                action.NotifyAttached(owner);
            }
        }
        SyncActions(owner);
    }

    #endregion

    private void ShowStep(Tour owner, TourStep card, ITourStepOption step)
    {
        if (_current is not null && !ReferenceEquals(_current, card))
        {
            _current.IsCurrent = false;
        }
        _current = card;
        card.Present(owner, step);
    }

    private void ClearActions()
    {
        _lastActionState = null;
        while (_actionsPanel is not null && _actionCount > 0)
        {
            var control = _actionsPanel.Children[--_actionCount];
            _actionsPanel.Children.RemoveAt(_actionCount);
            if (control is ITourAction action)
            {
                action.NotifyDetached();
            }
        }
    }

    private void SyncActions(Tour owner)
    {
        var state = (owner.CurrentIndex, owner.StepCount, owner.CurrentStyleType);
        if (_actionCount == 0 || _lastActionState == state)
        {
            return;
        }

        _lastActionState = state;
        for (var i = 0; i < _actionCount && _lastActionState == state; ++i)
        {
            if (_actionsPanel!.Children[i] is ITourAction action)
            {
                action.NotifyStateChanged(state.CurrentIndex, state.StepCount, state.CurrentStyleType);
            }
        }
    }

    private void HandleButtonClick(RoutedEventArgs args)
    {
        if (TemplatedParent is not Tour owner)
        {
            return;
        }
        if (args.Source is DialogCaptionButton)
        {
            owner.HideTour();
        }
        else if (args.Source is Button { Tag: TourStepNavType action })
        {
            owner.Navigate(action);
        }
    }
}

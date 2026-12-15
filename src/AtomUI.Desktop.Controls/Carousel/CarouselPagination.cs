using AtomUI.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

// One button per position. A page replacement at the same index does not replace its button or its focus.
internal sealed class CarouselPagination : StackPanel
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<CarouselPagination>();

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void Synchronize(Carousel owner)
    {
        _owner = owner;
        var count = owner.IsShowPagination ? owner.ItemCount : 0;
        var index = owner.SelectedIndex;
        if (_selected is not null && (_selected.Index != index || index >= count))
        {
            _selected.SetSelected(false);
            _selected = null;
        }

        if (count < Children.Count)
        {
            Children.RemoveRange(count, Children.Count - count);
        }
        while (Children.Count < count)
        {
            var indicator = new CarouselPageIndicator(Children.Count);
            AutomationProperties.SetName(indicator, (indicator.Index + 1).ToString());
            Children.Add(indicator);
        }
        if (_selected is null && index >= 0 && index < count)
        {
            _selected = (CarouselPageIndicator)Children[index];
            _selected.SetSelected(true);
            UpdateProgress();
        }
    }

    internal void Disconnect()
    {
        _selected?.StopProgress();
        _owner = null;
    }

    internal void Activate(int index) => _owner?.SelectPageFromPagination(index);

    internal void FocusCurrent() => _selected?.Focus(NavigationMethod.Directional);

    internal void UpdateProgress()
    {
        if (_selected is not { } selected)
        {
            return;
        }
        if (_owner is { IsAutoPlayTimerRunning: true, IsShowTransitionProgress: true } owner &&
            IsEffectivelyVisible && this.IsAttachedToVisualTree() && selected.Index == owner.SelectedIndex)
        {
            selected.StartProgress(owner.AutoPlaySpeed, owner.AutoPlayElapsed);
        }
        else
        {
            selected.StopProgress();
        }
    }

    #endregion

    private Carousel? _owner;
    private CarouselPageIndicator? _selected;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateProgress();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _selected?.StopProgress();
        base.OnDetachedFromVisualTree(e);
    }
}

using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

internal class SelectCandidateListItem : ListViewItem
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsActiveCandidateProperty =
        AvaloniaProperty.Register<SelectCandidateListItem, bool>(nameof(IsActiveCandidate));

    public bool IsActiveCandidate
    {
        get => GetValue(IsActiveCandidateProperty);
        set => SetValue(IsActiveCandidateProperty, value);
    }
    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsEnabledProperty ||
            change.Property == IsVisibleProperty ||
            change.Property == IsGroupItemProperty ||
            change.Property == IsSelectedProperty)
        {
            if (ItemsControl.ItemsControlFromItemContainer(this) is SelectCandidateList owner)
            {
                owner.NotifyCandidateContainerAvailabilityChanged(this);
            }
        }
    }

    #region 内部属性定义

    internal static readonly DirectProperty<SelectCandidateListItem, int> OptionPositionProperty =
        AvaloniaProperty.RegisterDirect<SelectCandidateListItem, int>(nameof(OptionPosition), item => item.OptionPosition);

    internal static readonly DirectProperty<SelectCandidateListItem, int> OptionCountProperty =
        AvaloniaProperty.RegisterDirect<SelectCandidateListItem, int>(nameof(OptionCount), item => item.OptionCount);

    internal static readonly DirectProperty<SelectCandidateListItem, bool> IsHideSelectedOptionsProperty =
        AvaloniaProperty.RegisterDirect<SelectCandidateListItem, bool>(
            nameof(IsHideSelectedOptions),
            o => o.IsHideSelectedOptions,
            (o, v) => o.IsHideSelectedOptions = v);

    private int _optionPosition = -1;

    internal int OptionPosition
    {
        get => _optionPosition;
        set => SetAndRaise(OptionPositionProperty, ref _optionPosition, value);
    }

    private int _optionCount = -1;

    internal int OptionCount
    {
        get => _optionCount;
        set => SetAndRaise(OptionCountProperty, ref _optionCount, value);
    }

    private bool _isHideSelectedOptions;

    internal bool IsHideSelectedOptions
    {
        get => _isHideSelectedOptions;
        set => SetAndRaise(IsHideSelectedOptionsProperty, ref _isHideSelectedOptions, value);
    }
    #endregion
}

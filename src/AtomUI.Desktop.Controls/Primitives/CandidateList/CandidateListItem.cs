using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// Item container of a candidate list. Next to the selected state it carries the candidate highlight that marks
/// the item navigation points at before the choice is committed.
/// </summary>
// Token-owner transparent item container (as ListBoxItem): the items read the hosting list's owner globals.
[TokenOwnerTransparent]
public class CandidateListItem : ListBoxItem
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsCandidateSelected" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCandidateSelectedProperty =
        AvaloniaProperty.Register<CandidateListItem, bool>(nameof(IsCandidateSelected));

    /// <summary>
    /// Gets or sets whether this item is the current candidate of the hosting list: the item that navigation points
    /// at before the choice is committed.
    /// The hosting list sets the value together with <see cref="ICandidateList.CandidateSelectedItem" /> without
    /// replacing a binding assigned by the application. The item themes show the candidate highlight while it is
    /// <see langword="true" /> and <c>IsSelected</c> is <see langword="false" />.
    /// </summary>
    public bool IsCandidateSelected
    {
        get => GetValue(IsCandidateSelectedProperty);
        set => SetValue(IsCandidateSelectedProperty, value);
    }
    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<Thickness> CandidateIndicatorMarginProperty =
        AvaloniaProperty.Register<CandidateListItem, Thickness>(nameof(CandidateIndicatorMargin));
    internal static readonly StyledProperty<Thickness> CandidatePaddingProperty =
        AvaloniaProperty.Register<CandidateListItem, Thickness>(nameof(CandidatePadding));
    internal static readonly StyledProperty<IBrush?> ItemColorProperty =
        CandidateList.ItemColorProperty.AddOwner<CandidateListItem>();
    internal static readonly StyledProperty<IBrush?> ItemSelectedColorProperty =
        CandidateList.ItemSelectedColorProperty.AddOwner<CandidateListItem>();

    internal Thickness CandidateIndicatorMargin
    {
        get => GetValue(CandidateIndicatorMarginProperty);
        set => SetValue(CandidateIndicatorMarginProperty, value);
    }

    internal Thickness CandidatePadding
    {
        get => GetValue(CandidatePaddingProperty);
        set => SetValue(CandidatePaddingProperty, value);
    }

    internal IBrush? ItemColor
    {
        get => GetValue(ItemColorProperty);
        set => SetValue(ItemColorProperty, value);
    }

    internal IBrush? ItemSelectedColor
    {
        get => GetValue(ItemSelectedColorProperty);
        set => SetValue(ItemSelectedColorProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void SetBlockedByList(bool blocked)
    {
        if (_blockedByList != blocked)
        {
            _blockedByList = blocked;
            CoerceValue(IsEnabledProperty);
        }
    }

    internal override void ResetRowState()
    {
        base.ResetRowState();
        SetBlockedByList(false);
        SetCurrentValue(IsCandidateSelectedProperty, false);
    }

    #endregion

    private bool _blockedByList;

    static CandidateListItem()
    {
        IsEnabledProperty.OverrideMetadata<CandidateListItem>(new StyledPropertyMetadata<bool>(
            coerce: static (row, enabled) => enabled && !((CandidateListItem)row)._blockedByList));
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if ((change.Property == IsEnabledProperty || change.Property == IsVisibleProperty) &&
            IsCandidateSelected && (!IsEnabled || !IsVisible) && ItemsControl.ItemsControlFromItemContainer(this) is CandidateList list)
        {
            list.InvalidateCandidate(this);
        }
    }
}

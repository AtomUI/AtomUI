using AtomUI.Controls.Commons;
using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Desktop rate control. It adds the per-star tooltips of <see cref="ToolTips" /> to
/// <see cref="AbstractRate" />.
/// </summary>
public class Rate : AbstractRate
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ToolTips" /> property.
    /// </summary>
    public static readonly StyledProperty<IList<string>?> ToolTipsProperty =
        AvaloniaProperty.Register<Rate, IList<string>?>(nameof(ToolTips));

    /// <summary>
    /// Tooltips of the stars, one entry per star in display order: the star at index <c>i</c> shows entry
    /// <c>i</c>. A star whose entry is missing or <see langword="null" /> shows no tooltip, as do all stars when
    /// the value is <see langword="null" />. The list is not observed, so replace the value to apply later changes.
    /// </summary>
    public IList<string>? ToolTips
    {
        get => GetValue(ToolTipsProperty);
        set => SetValue(ToolTipsProperty, value);
    }

    #endregion

    /// <summary>
    /// Reapplies the star tooltips when <see cref="ToolTips" /> changes. The base method runs first; an override
    /// must call it to keep the tooltips in step.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ToolTipsProperty)
        {
            OnRateItemsChanged();
        }
    }

    /// <summary>
    /// Applies the current labels to new and reused stars and closes any tooltip that lost its label.
    /// </summary>
    private protected override void OnRateItemsChanged()
    {
        if (RateItems is not { } host)
        {
            return;
        }

        var tips = ToolTips;
        for (var index = 0; index < host.Items.Count; index++)
        {
            if (host.Items[index] is not RateItem item)
            {
                continue;
            }

            if (tips is not null && index < tips.Count && tips[index] is { } tip)
            {
                ToolTip.SetTip(item, tip);
            }
            else if (item.IsSet(ToolTip.TipProperty))
            {
                if (ToolTip.GetIsOpen(item))
                {
                    item.SetCurrentValue(ToolTip.IsOpenProperty, false);
                }
                item.ClearValue(ToolTip.TipProperty);
            }
        }
    }
}

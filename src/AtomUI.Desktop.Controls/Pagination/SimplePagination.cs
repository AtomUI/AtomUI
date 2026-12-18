using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A pager made of a previous button, an input for the page number, the page count text and a next button.
/// </summary>
public partial class SimplePagination : AbstractPagination
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsReadOnly" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<SimplePagination, bool>(nameof(IsReadOnly), defaultValue: true);

    /// <summary>
    /// Gets or sets whether the pager only displays the page position. With <see langword="true" />, the page number
    /// input is hidden and the page count text reads "current page / page count", while the previous and next
    /// buttons keep working. The default is <see langword="true" />.
    /// </summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    #endregion
    
    private PaginationNavItem? _previousPageItem;
    private PaginationNavItem? _nextPageItem;
    private TextBlock? _infoIndicator;

    static SimplePagination()
    {
        AffectsMeasure<SimplePagination>(IsReadOnlyProperty);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _previousPageItem = e.NameScope.Find<PaginationNavItem>("PART_PreviousNavItem");
        _nextPageItem     = e.NameScope.Find<PaginationNavItem>("PART_NextNavItem");
        _infoIndicator    = e.NameScope.Find<TextBlock>("PART_InfoIndicator");
        RefreshNavigation();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsReadOnlyProperty)
        {
            UpdateIndicator();
        }
    }

    /// <inheritdoc />
    protected override void OnPageStateChanged() => RefreshNavigation();

    private void RefreshNavigation()
    {
        UpdateIndicator();
        _previousPageItem?.SetNavigationTarget(CurrentPage, PageCount);
        _nextPageItem?.SetNavigationTarget(CurrentPage, PageCount);
    }

    private void UpdateIndicator()
    {
        if (_infoIndicator is not null)
        {
            _infoIndicator.Text = PageCount == 0 ? null : IsReadOnly ? $"{CurrentPage} / {PageCount}" : $" / {PageCount}";
        }
    }
}

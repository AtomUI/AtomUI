using AtomUI.Desktop.Controls.Localization;
using AtomUI.Icons.AntDesign;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Horizontal placement of the pager within the width its parent provides. The theme maps each value to the
/// <c>HorizontalAlignment</c> of the pager.
/// </summary>
public enum PaginationAlign
{
    /// <summary>
    /// The pager sits at the left edge of the width its parent provides. This is the default of
    /// <see cref="AbstractPagination.Align" />.
    /// </summary>
    Start,
    /// <summary>
    /// The pager is centered in the width its parent provides.
    /// </summary>
    Center,
    /// <summary>
    /// The pager sits at the right edge of the width its parent provides.
    /// </summary>
    End
}

/// <summary>
/// A pager that lists the pages as numbered items between a previous and a next item.
/// <see cref="IsShowTotalInfo" />, <see cref="IsShowSizeChanger" /> and <see cref="IsShowQuickJumper" /> add a
/// total text before the list, a page-size changer and a quick jumper after it.
/// </summary>
public partial class Pagination : AbstractPagination
{
    #region 公共属性定义
    
    /// <summary>
    /// Identifies the <see cref="IsShowSizeChanger" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowSizeChangerProperty =
        AvaloniaProperty.Register<Pagination, bool>(nameof(IsShowSizeChanger));

    /// <summary>
    /// Identifies the <see cref="SizeChangerTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> SizeChangerTemplateProperty =
        AvaloniaProperty.Register<Pagination, IDataTemplate?>(nameof(SizeChangerTemplate));

    /// <summary>
    /// Identifies the <see cref="PageSizeOptions" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<int>?> PageSizeOptionsProperty =
        AvaloniaProperty.Register<Pagination, IReadOnlyList<int>?>(
            nameof(PageSizeOptions),
            validate: ValidatePageSizeOptions);
    
    /// <summary>
    /// Identifies the <see cref="IsShowQuickJumper" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowQuickJumperProperty =
        AvaloniaProperty.Register<Pagination, bool>(nameof(IsShowQuickJumper));
    
    /// <summary>
    /// Identifies the <see cref="IsShowTotalInfo" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowTotalInfoProperty =
        AvaloniaProperty.Register<Pagination, bool>(nameof(IsShowTotalInfo));

    /// <summary>
    /// Identifies the <see cref="IsShowLessItems" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowLessItemsProperty =
        AvaloniaProperty.Register<Pagination, bool>(nameof(IsShowLessItems));

    /// <summary>
    /// Identifies the <see cref="IsShowPrevNextJumpers" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowPrevNextJumpersProperty =
        AvaloniaProperty.Register<Pagination, bool>(nameof(IsShowPrevNextJumpers), true);

    /// <summary>
    /// Identifies the <see cref="TotalInfoTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TotalInfoTemplateProperty =
        AvaloniaProperty.Register<Pagination, string?>(nameof(TotalInfoTemplate));
    
    /// <summary>
    /// Identifies the <see cref="PageText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> PageTextProperty =
        AvaloniaProperty.Register<Pagination, string?>(nameof(PageText));

    /// <summary>
    /// Identifies the <see cref="TotalInfoText" /> property.
    /// </summary>
    public static readonly DirectProperty<Pagination, string?> TotalInfoTextProperty =
        AvaloniaProperty.RegisterDirect<Pagination, string?>(nameof(TotalInfoText), pager => pager.TotalInfoText);

    /// <summary>
    /// Shows a page-size changer after the page items when set to <see langword="true" />. The changer is the
    /// default page-size ComboBox, or the content built by <see cref="SizeChangerTemplate" /> when that is set.
    /// Setting the property to <see langword="false" /> removes the changer.
    /// </summary>
    public bool IsShowSizeChanger
    {
        get => GetValue(IsShowSizeChangerProperty);
        set => SetValue(IsShowSizeChangerProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that replaces the default page-size ComboBox while
    /// <see cref="IsShowSizeChanger" /> is <see langword="true" />. The template data item is a
    /// <see cref="PaginationSizeChangerContext" />.
    /// </summary>
    public IDataTemplate? SizeChangerTemplate
    {
        get => GetValue(SizeChangerTemplateProperty);
        set => SetValue(SizeChangerTemplateProperty, value);
    }

    /// <summary>
    /// The page sizes offered by the default page-size changer, in the order they are listed.
    /// <see langword="null" /> falls back to 10, 20, 50 and 100.
    /// </summary>
    /// <remarks>
    /// The current <see cref="AbstractPagination.PageSize" />, or <see cref="AbstractPagination.DefaultPageSize" />
    /// while it is not positive, is listed first when the options do not contain it, and duplicate values are
    /// dropped. Setting a list that contains a value of 0 or less throws a <see cref="System.ArgumentException" />.
    /// </remarks>
    public IReadOnlyList<int>? PageSizeOptions
    {
        get => GetValue(PageSizeOptionsProperty);
        set => SetValue(PageSizeOptionsProperty, value);
    }
    
    /// <summary>
    /// Shows a quick jumper after the page items when set to <see langword="true" />. It lets the user enter a
    /// page number and jumps to it, limited to the existing pages. Setting the property to
    /// <see langword="false" /> removes the jumper.
    /// </summary>
    public bool IsShowQuickJumper
    {
        get => GetValue(IsShowQuickJumperProperty);
        set => SetValue(IsShowQuickJumperProperty, value);
    }
    
    /// <summary>
    /// Shows the total text before the page items when set to <see langword="true" />. The text is built from
    /// <see cref="TotalInfoTemplate" /> and stored in <see cref="TotalInfoText" />.
    /// </summary>
    public bool IsShowTotalInfo
    {
        get => GetValue(IsShowTotalInfoProperty);
        set => SetValue(IsShowTotalInfoProperty, value);
    }

    /// <summary>
    /// Shows fewer page items when set to <see langword="true" />: one page number on each side of the
    /// current page instead of two, all page numbers up to 5 pages instead of 7, and jump items that
    /// move 3 pages instead of 5.
    /// </summary>
    public bool IsShowLessItems
    {
        get => GetValue(IsShowLessItemsProperty);
        set => SetValue(IsShowLessItemsProperty, value);
    }

    /// <summary>
    /// Shows jump buttons where pages are hidden. A jump moves three pages when
    /// <see cref="IsShowLessItems" /> is enabled and five pages otherwise.
    /// </summary>
    public bool IsShowPrevNextJumpers
    {
        get => GetValue(IsShowPrevNextJumpersProperty);
        set => SetValue(IsShowPrevNextJumpersProperty, value);
    }
    
    /// <summary>
    /// The text of the total info shown by <see cref="IsShowTotalInfo" />, with the placeholders
    /// <c>${Total}</c>, <c>${RangeStart}</c> and <c>${RangeEnd}</c>.
    /// </summary>
    /// <remarks>
    /// The range is inclusive and starts at 1. The theme supplies a localized default.
    /// An explicit <see langword="null" /> clears the total text.
    /// </remarks>
    public string? TotalInfoTemplate
    {
        get => GetValue(TotalInfoTemplateProperty);
        set => SetValue(TotalInfoTemplateProperty, value);
    }

    /// <summary>
    /// The localized page label used in the size selector, quick jumper and accessible page names.
    /// Clear an override to restore the current language.
    /// </summary>
    public string? PageText
    {
        get => GetValue(PageTextProperty);
        set => SetValue(PageTextProperty, value);
    }

    private string? _totalInfoText;

    /// <summary>
    /// Formatted text for the current range, or <see langword="null" /> when the text is hidden,
    /// the data is empty or no format is set.
    /// </summary>
    public string? TotalInfoText => _totalInfoText;

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<Pagination, object?> EffectiveSizeChangerContentProperty =
        AvaloniaProperty.RegisterDirect<Pagination, object?>(
            nameof(EffectiveSizeChangerContent), pager => pager.EffectiveSizeChangerContent);

    private object? _effectiveSizeChangerContent;

    internal object? EffectiveSizeChangerContent
    {
        get => _effectiveSizeChangerContent;
        private set => SetAndRaise(EffectiveSizeChangerContentProperty, ref _effectiveSizeChangerContent, value);
    }

    #endregion

    #region 内部协作 API

    internal ComboBox? SizeChanger => EffectiveSizeChangerContent as ComboBox;

    internal void InitializeNavigation(PaginationNav nav)
    {
        var previous = nav.GetItem(0);
        previous.PaginationItemType = PaginationItemType.Previous;
        previous.Icon = new LeftOutlined();
        var next = nav.GetItem(nav.ItemCount - 1);
        next.PaginationItemType = PaginationItemType.Next;
        next.Icon = new RightOutlined();
        AutomationProperties.SetName(previous, GetAutomationName(previous));
        AutomationProperties.SetName(next, GetAutomationName(next));
        UpdateNavigation();
    }

    #endregion

    private static readonly int[] DefaultPageSizeOptions = [10, 20, 50, 100];

    private PaginationNav? _paginationNav;
    private ILanguageManager? _subscribedLanguageManager;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        SetupSizeChanger();
        AttachLanguageListener();
        RefreshAutomationNames();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        DetachLanguageListener();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _paginationNav = e.NameScope.Find<PaginationNav>("PART_Nav");
        UpdateNavigation();
    }

    /// <inheritdoc />
    protected override void OnPageStateChanged()
    {
        UpdateNavigation();
        UpdateTotalInfo();
        if (EffectiveSizeChangerContent is PaginationSizeChangerContext context)
        {
            context.Synchronize(EffectivePageSize, SizeType);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == PageSizeProperty && SizeChanger is { } selector)
        {
            SyncSizeChangerItems(selector);
        }
        base.OnPropertyChanged(change);
        if (change.Property == IsShowSizeChangerProperty || change.Property == SizeChangerTemplateProperty)
        {
            if (this.IsAttachedToVisualTree() || EffectiveSizeChangerContent is not null)
            {
                SetupSizeChanger();
            }
        }
        else if (change.Property == IsShowLessItemsProperty || change.Property == IsShowPrevNextJumpersProperty)
        {
            UpdateNavigation();
            if (change.Property == IsShowLessItemsProperty)
            {
                RefreshAutomationNames();
            }
        }
        else if (change.Property == IsShowTotalInfoProperty || change.Property == TotalInfoTemplateProperty)
        {
            UpdateTotalInfo();
        }
        else if (change.Property == PageTextProperty || change.Property == PageSizeOptionsProperty)
        {
            if (SizeChanger is { } combo)
            {
                SyncSizeChangerItems(combo);
            }
            if (change.Property == PageTextProperty)
            {
                RefreshAutomationNames();
            }
        }
        else if (change.Property == SizeTypeProperty && EffectiveSizeChangerContent is PaginationSizeChangerContext context)
        {
            context.Synchronize(EffectivePageSize, SizeType);
        }
    }

    private void UpdateNavigation()
    {
        if (_paginationNav is not { ItemCount: > 0 } nav)
        {
            return;
        }

        nav.GetItem(0).SetNavigationTarget(CurrentPage, PageCount);
        nav.GetItem(nav.ItemCount - 1).SetNavigationTarget(CurrentPage, PageCount);
        Span<PaginationNavigationItem> items = stackalloc PaginationNavigationItem[PaginationNavigationModel.MaxItems];
        var count = PaginationNavigationModel.Build(items, CurrentPage, PageCount, IsShowLessItems, IsShowPrevNextJumpers);
        for (var index = 0; index < count; index++)
        {
            var item = items[index];
            var slot = nav.GetItem(index + 1);
            if (slot.PageNumber != item.PageNumber || slot.PaginationItemType != item.ItemType)
            {
                slot.PaginationItemType = item.ItemType;
                slot.PageNumber = item.PageNumber;
                if (item.ItemType == PaginationItemType.PageIndicator)
                {
                    slot.Content = item.PageNumber.ToString();
                    slot.Icon = null;
                    slot.JumpIcon = null;
                }
                else
                {
                    slot.Content = null;
                    slot.Icon ??= new EllipsisOutlined();
                    slot.JumpIcon = GetOrCreateJumpIcon(slot.JumpIcon, item.ItemType);
                }
                AutomationProperties.SetName(slot, GetAutomationName(slot));
                slot.IsVisible = true;
            }
            if (slot.IsSelected != item.IsActive)
            {
                slot.IsSelected = item.IsActive;
            }
        }

        for (var index = count + 1; index < nav.ItemCount - 1; index++)
        {
            var slot = nav.GetItem(index);
            if (slot.IsVisible)
            {
                slot.IsVisible = false;
                slot.IsSelected = false;
                slot.PageNumber = 0;
                slot.PaginationItemType = PaginationItemType.PageIndicator;
                slot.Content = null;
                slot.Icon = null;
                slot.JumpIcon = null;
                slot.ClearValue(AutomationProperties.NameProperty);
            }
        }
    }

    private static PathIcon GetOrCreateJumpIcon(PathIcon? currentIcon, PaginationItemType itemType) => itemType switch
    {
        PaginationItemType.JumpPrevious => currentIcon as DoubleLeftOutlined ?? new DoubleLeftOutlined(),
        PaginationItemType.JumpNext => currentIcon as DoubleRightOutlined ?? new DoubleRightOutlined(),
        _ => throw new ArgumentOutOfRangeException(nameof(itemType), itemType, null)
    };

    private void UpdateTotalInfo()
    {
        string? text = null;
        if (IsShowTotalInfo && TotalInfoTemplate is { } format && Total > 0)
        {
            var size = EffectivePageSize;
            var end = (long)Math.Min(CurrentPage, PageCount) * size;
            text = format.Replace("${Total}", Total.ToString())
                         .Replace("${RangeStart}", (end - size + 1).ToString())
                         .Replace("${RangeEnd}", Math.Min(end, Total).ToString());
        }
        SetAndRaise(TotalInfoTextProperty, ref _totalInfoText, text);
    }

    private void RefreshAutomationNames()
    {
        if (_paginationNav is not { ItemCount: > 0 } nav)
        {
            return;
        }
        for (var index = 0; index < nav.ItemCount; index++)
        {
            var slot = nav.GetItem(index);
            if (slot.IsVisible)
            {
                AutomationProperties.SetName(slot, GetAutomationName(slot));
            }
        }
    }

    private string GetAutomationName(PaginationNavItem item)
    {
        var step = IsShowLessItems ? 3 : 5;
        return item.PaginationItemType switch
        {
            PaginationItemType.Previous => GetLocalizedText(PaginationLangResourceKind.PreviousPageText, "Previous Page"),
            PaginationItemType.Next => GetLocalizedText(PaginationLangResourceKind.NextPageText, "Next Page"),
            PaginationItemType.JumpPrevious => GetLocalizedText(PaginationLangResourceKind.PreviousPagesTextFormat,
                $"Previous {step} Pages", step),
            PaginationItemType.JumpNext => GetLocalizedText(PaginationLangResourceKind.NextPagesTextFormat,
                $"Next {step} Pages", step),
            _ => $"{PageText} {item.PageNumber}"
        };
    }

    private static string GetLocalizedText(
        PaginationLangResourceKind resourceKind,
        string fallback,
        params object?[] arguments)
    {
        var localizer = Application.Current is { } application
            ? global::AtomUI.ApplicationExtensions.GetLocalizer(application)
            : null;
        if (localizer is null)
        {
            return fallback;
        }

        return arguments.Length == 0
            ? localizer.Get(resourceKind)
            : localizer.Format(resourceKind, arguments);
    }

    private void AttachLanguageListener()
    {
        if (_subscribedLanguageManager is not null)
        {
            return;
        }

        var languageManager = Application.Current is { } application
            ? global::AtomUI.ApplicationExtensions.GetLanguageManager(application)
            : null;
        if (languageManager is null)
        {
            return;
        }

        languageManager.LanguageChanged += HandleLanguageChanged;
        _subscribedLanguageManager = languageManager;
    }

    private void DetachLanguageListener()
    {
        if (_subscribedLanguageManager is null)
        {
            return;
        }

        _subscribedLanguageManager.LanguageChanged -= HandleLanguageChanged;
        _subscribedLanguageManager = null;
    }

    private void HandleLanguageChanged(object? sender, LanguageChangedEventArgs e)
    {
        RefreshAutomationNames();
    }

    private void SetupSizeChanger()
    {
        if (SizeChanger is { } previous)
        {
            if (IsShowSizeChanger && SizeChangerTemplate is null)
            {
                return;
            }
            previous.SelectionChanged -= HandlePageSizeChanged;
        }
        if (!IsShowSizeChanger)
        {
            EffectiveSizeChangerContent = null;
        }
        else if (SizeChangerTemplate is not null)
        {
            var context = new PaginationSizeChangerContext(this);
            context.Synchronize(EffectivePageSize, SizeType);
            EffectiveSizeChangerContent = context;
        }
        else
        {
            var combo = new ComboBox { VerticalAlignment = VerticalAlignment.Center };
            combo.Classes.Add("pagination-size-changer");
            SyncSizeChangerItems(combo);
            EffectiveSizeChangerContent = combo;
        }
    }

    private void SyncSizeChangerItems(ComboBox combo)
    {
        combo.SelectionChanged -= HandlePageSizeChanged;
        try
        {
            var selected = EffectivePageSize;
            var index = 0;
            var selectedIndex = -1;
            foreach (var size in GetEffectivePageSizeOptions())
            {
                if (index >= combo.Items.Count || combo.Items.GetAt(index) is not PageSizeComboBoxItem item ||
                    item.PageSize != size)
                {
                    item = new PageSizeComboBoxItem { PageSize = size };
                    combo.Items.Insert(index, item);
                }
                item.Content = $"{size} / {PageText}";
                if (size == selected)
                {
                    selectedIndex = index;
                }
                index++;
            }
            while (combo.Items.Count > index)
            {
                combo.Items.RemoveAt(combo.Items.Count - 1);
            }
            combo.SelectedIndex = selectedIndex;
        }
        finally
        {
            combo.SelectionChanged += HandlePageSizeChanged;
        }
    }

    private IEnumerable<int> GetEffectivePageSizeOptions()
    {
        var selectedPageSize = EffectivePageSize;
        var pageSizeOptions  = PageSizeOptions ?? DefaultPageSizeOptions;
        var emittedPageSizes = new HashSet<int>();

        if (!pageSizeOptions.Contains(selectedPageSize))
        {
            emittedPageSizes.Add(selectedPageSize);
            yield return selectedPageSize;
        }

        foreach (var pageSize in pageSizeOptions)
        {
            if (emittedPageSizes.Add(pageSize))
            {
                yield return pageSize;
            }
        }
    }

    private void HandlePageSizeChanged(object? sender, SelectionChangedEventArgs? args)
    {
        if (args?.AddedItems.Count >= 1 && args.AddedItems[0] is PageSizeComboBoxItem comboBoxItem)
        {
            SetCurrentValue(PageSizeProperty, comboBoxItem.PageSize);
        }
    }

    private static bool ValidatePageSizeOptions(IReadOnlyList<int>? pageSizeOptions)
    {
        return pageSizeOptions is null || pageSizeOptions.All(pageSize => pageSize > 0);
    }
}

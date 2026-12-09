using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The file list of an <see cref="Upload" />, shared by every list type. It creates the <see cref="UploadListItem" />
/// containers, marks them as the "item" semantic part and hands each its file and the
/// <see cref="Upload.ItemActions" />, <see cref="Upload.IsMotionEnabled" /> and <see cref="Upload.IsListVisible" /> of
/// the owner as plain values: set on prepare and on change, cleared on clear, so no subscription outlives a container.
/// Its theme picks the container theme and, for the picture wall, the items panel by <see cref="ListType" />; the item
/// content comes from ItemTemplate (bound to <see cref="Upload.ItemTemplate" />) or from that container theme.
/// </summary>
internal class UploadList : ItemsControl, IMotionAwareControl
{
    #region 公共属性定义

    public static readonly StyledProperty<UploadListType> ListTypeProperty =
        Upload.ListTypeProperty.AddOwner<UploadList>();

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<UploadList>();

    public static readonly StyledProperty<double> ListMaxHeightProperty =
        Upload.ListMaxHeightProperty.AddOwner<UploadList>();

    public static readonly StyledProperty<ScrollBarVisibility> ListScrollBarVisibilityProperty =
        Upload.ListScrollBarVisibilityProperty.AddOwner<UploadList>();

    /// <summary>
    /// Identifies the <see cref="ItemActions" /> property.
    /// </summary>
    public static readonly StyledProperty<UploadItemActions> ItemActionsProperty =
        Upload.ItemActionsProperty.AddOwner<UploadList>();

    /// <summary>
    /// Identifies the <see cref="IsListVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsListVisibleProperty =
        Upload.IsListVisibleProperty.AddOwner<UploadList>();

    /// <summary>
    /// Identifies the <see cref="HasPreviewHandler" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> HasPreviewHandlerProperty =
        AvaloniaProperty.Register<UploadList, bool>(nameof(HasPreviewHandler));

    /// <summary>
    /// Identifies the <see cref="LeadingSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double> LeadingSpacingProperty =
        AvaloniaProperty.Register<UploadList, double>(nameof(LeadingSpacing));

    /// <summary>
    /// Identifies the <see cref="TrailingContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> TrailingContentProperty =
        UploadPictureWrapPanel.TrailingContentProperty.AddOwner<UploadList>();

    /// <summary>
    /// Identifies the <see cref="TrailingContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TrailingContentTemplateProperty =
        UploadPictureWrapPanel.TrailingContentTemplateProperty.AddOwner<UploadList>();

    public UploadListType ListType
    {
        get => GetValue(ListTypeProperty);
        set => SetValue(ListTypeProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    public double ListMaxHeight
    {
        get => GetValue(ListMaxHeightProperty);
        set => SetValue(ListMaxHeightProperty, value);
    }

    public ScrollBarVisibility ListScrollBarVisibility
    {
        get => GetValue(ListScrollBarVisibilityProperty);
        set => SetValue(ListScrollBarVisibilityProperty, value);
    }

    /// <summary>
    /// Gets or sets the actions the default item content offers, as given by <see cref="Upload.ItemActions" />.
    /// </summary>
    public UploadItemActions ItemActions
    {
        get => GetValue(ItemActionsProperty);
        set => SetValue(ItemActionsProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the file items are shown, as given by <see cref="Upload.IsListVisible" />. The list hides
    /// its containers, not itself, so that trailing content in the picture wall stays visible.
    /// </summary>
    public bool IsListVisible
    {
        get => GetValue(IsListVisibleProperty);
        set => SetValue(IsListVisibleProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the application handles the preview requests of the owner, in which case the default item
    /// templates offer the preview action for every succeeded file.
    /// </summary>
    public bool HasPreviewHandler
    {
        get => GetValue(HasPreviewHandlerProperty);
        set => SetValue(HasPreviewHandlerProperty, value);
    }

    /// <summary>
    /// Gets or sets the space above the list, between it and the trigger of the Text and Picture lists. It applies
    /// only while <see cref="IsListVisible" /> is <see langword="true" />, so that hidden items leave no gap.
    /// </summary>
    public double LeadingSpacing
    {
        get => GetValue(LeadingSpacingProperty);
        set => SetValue(LeadingSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets the content that the picture-wall panel places after the last item, the trigger of the upload.
    /// </summary>
    public object? TrailingContent
    {
        get => GetValue(TrailingContentProperty);
        set => SetValue(TrailingContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the template of <see cref="TrailingContent" />.
    /// </summary>
    public IDataTemplate? TrailingContentTemplate
    {
        get => GetValue(TrailingContentTemplateProperty);
        set => SetValue(TrailingContentTemplateProperty, value);
    }

    #endregion

    #region 内部属性定义

    /// <summary>
    /// Identifies the <see cref="EffectiveLeadingMargin" /> property.
    /// </summary>
    internal static readonly DirectProperty<UploadList, Thickness> EffectiveLeadingMarginProperty =
        AvaloniaProperty.RegisterDirect<UploadList, Thickness>(
            nameof(EffectiveLeadingMargin),
            o => o.EffectiveLeadingMargin);

    private Thickness _effectiveLeadingMargin;

    /// <summary>
    /// Gets the margin of the template root: <see cref="LeadingSpacing" /> on top while the items are shown, none
    /// otherwise.
    /// </summary>
    internal Thickness EffectiveLeadingMargin
    {
        get => _effectiveLeadingMargin;
        private set => SetAndRaise(EffectiveLeadingMarginProperty, ref _effectiveLeadingMargin, value);
    }

    #endregion

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LeadingSpacingProperty || change.Property == IsListVisibleProperty)
        {
            EffectiveLeadingMargin = new Thickness(0, IsListVisible ? LeadingSpacing : 0, 0, 0);
        }

        if (change.Property == ItemActionsProperty || change.Property == HasPreviewHandlerProperty)
        {
            var (itemActions, hasPreviewHandler) = (ItemActions, HasPreviewHandler);
            foreach (var container in GetRealizedContainers())
            {
                if (container is UploadListItem listItem)
                {
                    listItem.SetItemActions(itemActions, hasPreviewHandler);
                }
            }
        }
        else if (change.Property == IsListVisibleProperty)
        {
            var isListVisible = IsListVisible;
            foreach (var container in GetRealizedContainers())
            {
                container.SetValue(IsVisibleProperty, isListVisible);
            }
        }
        else if (change.Property == IsMotionEnabledProperty)
        {
            var isMotionEnabled = IsMotionEnabled;
            foreach (var container in GetRealizedContainers())
            {
                container.SetValue(IsMotionEnabledProperty, isMotionEnabled);
            }
        }
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        var listItem = new UploadListItem();
        listItem.Classes.Add(UploadSemanticParts.ItemClass);
        return listItem;
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is UploadListItem listItem)
        {
            listItem.SetValue(IsMotionEnabledProperty, IsMotionEnabled);
            listItem.SetValue(IsVisibleProperty, IsListVisible);
            listItem.SetItemActions(ItemActions, HasPreviewHandler);
            listItem.SetFile(item as UploadFile);
        }
    }

    // A cleared container may wait in a recycle pool, so it lets go of the file entirely.
    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is UploadListItem listItem)
        {
            listItem.SetFile(null);
            listItem.ClearValue(IsMotionEnabledProperty);
            listItem.ClearValue(IsVisibleProperty);
        }

        base.ClearContainerForItemOverride(container);
        container.ClearValue(DataContextProperty);
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<UploadListItem>(item, out recycleKey);
    }
}

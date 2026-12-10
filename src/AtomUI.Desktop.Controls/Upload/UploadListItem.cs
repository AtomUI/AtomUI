using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The single container of every upload list type. Its DataContext and Content are the <see cref="UploadFile" />. The
/// list picks the container theme by list type; that theme draws the default content of the file and styles it from
/// the status pseudo-classes of the container. When <see cref="Upload.ItemTemplate" /> is set, the container shows that
/// template instead and sets <c>:custom-content</c>. The status subscription exists only while the container is
/// prepared for a file and in the visual tree, so neither a recycled container nor a closed window stays reachable from
/// a file the application holds.
/// </summary>
[PseudoClasses(
    UploadListItemPseudoClass.Ready,
    UploadListItemPseudoClass.Queued,
    UploadListItemPseudoClass.Uploading,
    UploadListItemPseudoClass.Succeeded,
    UploadListItemPseudoClass.Failed,
    UploadListItemPseudoClass.Cancelled,
    UploadListItemPseudoClass.Rejected,
    UploadListItemPseudoClass.Image,
    UploadListItemPseudoClass.CustomContent)]
internal sealed class UploadListItem : ContentControl, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<UploadListItem>();

    /// <summary>
    /// Gets or sets whether the default content animates its state changes. <see cref="UploadList" /> relays its own
    /// value while the container is prepared; otherwise the theme takes it from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    /// <summary>
    /// Identifies the <see cref="ShowPreview" /> property.
    /// </summary>
    internal static readonly DirectProperty<UploadListItem, bool> ShowPreviewProperty =
        AvaloniaProperty.RegisterDirect<UploadListItem, bool>(nameof(ShowPreview), o => o.ShowPreview);

    /// <summary>
    /// Identifies the <see cref="ShowDownload" /> property.
    /// </summary>
    internal static readonly DirectProperty<UploadListItem, bool> ShowDownloadProperty =
        AvaloniaProperty.RegisterDirect<UploadListItem, bool>(nameof(ShowDownload), o => o.ShowDownload);

    /// <summary>
    /// Identifies the <see cref="ShowRemove" /> property.
    /// </summary>
    internal static readonly DirectProperty<UploadListItem, bool> ShowRemoveProperty =
        AvaloniaProperty.RegisterDirect<UploadListItem, bool>(nameof(ShowRemove), o => o.ShowRemove);

    /// <summary>
    /// Identifies the <see cref="ShowRetry" /> property.
    /// </summary>
    internal static readonly DirectProperty<UploadListItem, bool> ShowRetryProperty =
        AvaloniaProperty.RegisterDirect<UploadListItem, bool>(nameof(ShowRetry), o => o.ShowRetry);

    /// <summary>
    /// Identifies the <see cref="HasErrorMessage" /> property.
    /// </summary>
    internal static readonly DirectProperty<UploadListItem, bool> HasErrorMessageProperty =
        AvaloniaProperty.RegisterDirect<UploadListItem, bool>(nameof(HasErrorMessage), o => o.HasErrorMessage);

    private bool _hasErrorMessage;

    /// <summary>
    /// Gets whether the file has an error message of its own. The theme shows the localized generic failure text in
    /// its place for a failed file without one; the file itself is not changed.
    /// </summary>
    internal bool HasErrorMessage
    {
        get => _hasErrorMessage;
        private set => SetAndRaise(HasErrorMessageProperty, ref _hasErrorMessage, value);
    }

    /// <summary>
    /// Identifies the <see cref="RelativeLineHeight" /> property.
    /// </summary>
    internal static readonly StyledProperty<double> RelativeLineHeightProperty =
        AvaloniaProperty.Register<UploadListItem, double>(nameof(RelativeLineHeight));

    /// <summary>
    /// Identifies the <see cref="EffectiveLineHeight" /> property.
    /// </summary>
    internal static readonly DirectProperty<UploadListItem, double> EffectiveLineHeightProperty =
        AvaloniaProperty.RegisterDirect<UploadListItem, double>(nameof(EffectiveLineHeight),
            o => o.EffectiveLineHeight);

    /// <summary>
    /// Gets or sets the line height of the item text as a multiple of its font size. The Text list theme sets it from
    /// the <c>RelativeLineHeight</c> token.
    /// </summary>
    internal double RelativeLineHeight
    {
        get => GetValue(RelativeLineHeightProperty);
        set => SetValue(RelativeLineHeightProperty, value);
    }

    private double _effectiveLineHeight;

    /// <summary>
    /// Gets the line height of the item text: <see cref="RelativeLineHeight" /> times the font size. The Text list
    /// theme gives its row content and the width of its action buttons this height.
    /// </summary>
    internal double EffectiveLineHeight
    {
        get => _effectiveLineHeight;
        private set => SetAndRaise(EffectiveLineHeightProperty, ref _effectiveLineHeight, value);
    }

    private bool _showPreview;

    /// <summary>
    /// Gets whether the default content offers the preview action: the owner allows
    /// <see cref="UploadItemActions.Preview" />, the file succeeded, and either the application handles
    /// <see cref="Upload.PreviewRequested" /> or the built-in preview can open the file. Every list type uses this
    /// rule.
    /// </summary>
    internal bool ShowPreview
    {
        get => _showPreview;
        private set => SetAndRaise(ShowPreviewProperty, ref _showPreview, value);
    }

    private bool _showDownload;

    /// <summary>
    /// Gets whether the default content offers the download action: the owner allows
    /// <see cref="UploadItemActions.Download" /> and the file is succeeded.
    /// </summary>
    internal bool ShowDownload
    {
        get => _showDownload;
        private set => SetAndRaise(ShowDownloadProperty, ref _showDownload, value);
    }

    private bool _showRemove;

    /// <summary>
    /// Gets whether the default content offers the remove action: the owner allows
    /// <see cref="UploadItemActions.Remove" />. The theme decides when the button is shown, for example on hover.
    /// </summary>
    internal bool ShowRemove
    {
        get => _showRemove;
        private set => SetAndRaise(ShowRemoveProperty, ref _showRemove, value);
    }

    private bool _showRetry;

    /// <summary>
    /// Gets whether the default content offers the retry action: the owner allows
    /// <see cref="UploadItemActions.Retry" /> and the file failed or was canceled and can be uploaded again.
    /// </summary>
    internal bool ShowRetry
    {
        get => _showRetry;
        private set => SetAndRaise(ShowRetryProperty, ref _showRetry, value);
    }

    #endregion

    // The file the list prepared the container for; cleared when the list clears or recycles the container.
    private UploadFile? _preparedFile;
    private UploadFile? _observedFile;
    private UploadItemActions _itemActions = UploadItemActions.Default;
    private bool _hasPreviewHandler;

    /// <summary>
    /// Called by <see cref="UploadList" /> when it prepares the container for a file, and with
    /// <see langword="null" /> when it clears the container.
    /// </summary>
    internal void SetFile(UploadFile? file)
    {
        _preparedFile = file;
        ObserveFile(this.IsAttachedToVisualTree() ? file : null);
    }

    /// <summary>
    /// Called by <see cref="UploadList" /> with the <see cref="Upload.ItemActions" /> of its owner, and whether the
    /// application handles <see cref="Upload.PreviewRequested" />, when it prepares the container and whenever either
    /// changes.
    /// </summary>
    internal void SetItemActions(UploadItemActions itemActions, bool hasPreviewHandler)
    {
        _itemActions       = itemActions;
        _hasPreviewHandler = hasPreviewHandler;
        UpdateActions();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveFile(_preparedFile);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ObserveFile(null);
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentTemplateProperty)
        {
            PseudoClasses.Set(UploadListItemPseudoClass.CustomContent, ContentTemplate is not null);
        }
        else if (change.Property == RelativeLineHeightProperty ||
                 change.Property == FontSizeProperty)
        {
            EffectiveLineHeight = RelativeLineHeight * FontSize;
        }
    }

    private void ObserveFile(UploadFile? file)
    {
        if (!ReferenceEquals(_observedFile, file))
        {
            if (_observedFile is not null)
            {
                _observedFile.PropertyChanged -= HandleFilePropertyChanged;
            }

            _observedFile = file;
            if (file is not null)
            {
                file.PropertyChanged += HandleFilePropertyChanged;
            }
        }

        UpdatePseudoClasses();
        UpdateActions();
    }

    private void HandleFilePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == UploadFile.StatusProperty)
        {
            UpdatePseudoClasses();
            UpdateActions();
        }
        else if (e.Property == UploadFile.CanUploadProperty ||
                 e.Property == UploadFile.PreviewUriProperty)
        {
            UpdateActions();
        }
        else if (e.Property == UploadFile.ErrorMessageProperty)
        {
            UpdatePseudoClasses();
        }
    }

    // The same test the built-in preview applies before it opens a file.
    private static bool CanPreviewBuiltIn(UploadFile file) =>
        file.IsImage && UploadThumbnail.ToImageSource(file.PreviewUri) is not null;

    private void UpdatePseudoClasses()
    {
        var file   = _observedFile;
        var status = file?.Status;
        PseudoClasses.Set(UploadListItemPseudoClass.Ready, status == UploadFileStatus.Ready);
        PseudoClasses.Set(UploadListItemPseudoClass.Queued, status == UploadFileStatus.Queued);
        PseudoClasses.Set(UploadListItemPseudoClass.Uploading, status == UploadFileStatus.Uploading);
        PseudoClasses.Set(UploadListItemPseudoClass.Succeeded, status == UploadFileStatus.Succeeded);
        PseudoClasses.Set(UploadListItemPseudoClass.Failed, status == UploadFileStatus.Failed);
        PseudoClasses.Set(UploadListItemPseudoClass.Cancelled, status == UploadFileStatus.Cancelled);
        PseudoClasses.Set(UploadListItemPseudoClass.Rejected, status == UploadFileStatus.Rejected);
        PseudoClasses.Set(UploadListItemPseudoClass.Image, file?.IsImage == true);
        HasErrorMessage = !string.IsNullOrEmpty(file?.ErrorMessage);
    }

    private void UpdateActions()
    {
        var file    = _observedFile;
        var actions = _itemActions;
        ShowPreview = file is { Status: UploadFileStatus.Succeeded } &&
                      actions.HasFlag(UploadItemActions.Preview) &&
                      (_hasPreviewHandler || CanPreviewBuiltIn(file));
        ShowDownload = file is { Status: UploadFileStatus.Succeeded } &&
                       actions.HasFlag(UploadItemActions.Download);
        ShowRemove = file is not null && actions.HasFlag(UploadItemActions.Remove);
        ShowRetry = file is { Status: UploadFileStatus.Failed or UploadFileStatus.Cancelled, CanUpload: true } &&
                    actions.HasFlag(UploadItemActions.Retry);
    }
}

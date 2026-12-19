using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Windows.Input;
using AtomUI.Controls;
using AtomUI.Desktop.Controls.Localization;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using Avalonia.Platform.Storage;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A file upload control. It collects files through a trigger, for example a picker or a drop area, shows them in a
/// list and uploads them through the <see cref="UploadTransport" />. The control owns the list: applications read
/// <see cref="Files" />, bind to the state of each <see cref="UploadFile" /> and change the list only through the
/// methods and commands of the control. The control provides its files as the value of a form item.
/// </summary>
/// <remarks>
/// Like every Avalonia control, the upload belongs to the UI thread; call its methods there. While the control is
/// detached from the visual tree, uploads that are queued or running finish, every other file releases its content
/// source at once, and new input is canceled.
/// </remarks>
public partial class Upload : ContentControl,
                              IMotionAwareControl,
                              IFormItemAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Files" /> property.
    /// </summary>
    public static readonly DirectProperty<Upload, IReadOnlyList<UploadFile>> FilesProperty =
        AvaloniaProperty.RegisterDirect<Upload, IReadOnlyList<UploadFile>>(nameof(Files), o => o.Files);

    /// <summary>
    /// Identifies the <see cref="DefaultFiles" /> property.
    /// </summary>
    public static readonly DirectProperty<Upload, IEnumerable<UploadFile>?> DefaultFilesProperty =
        AvaloniaProperty.RegisterDirect<Upload, IEnumerable<UploadFile>?>(
            nameof(DefaultFiles),
            o => o.DefaultFiles,
            (o, v) => o.DefaultFiles = v);

    /// <summary>
    /// Identifies the <see cref="AllowedFileTypes" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<FilePickerFileType>?> AllowedFileTypesProperty =
        AvaloniaProperty.Register<Upload, IReadOnlyList<FilePickerFileType>?>(nameof(AllowedFileTypes));

    /// <summary>
    /// Identifies the <see cref="CountOverflowBehavior" /> property.
    /// </summary>
    public static readonly StyledProperty<UploadCountOverflowBehavior> CountOverflowBehaviorProperty =
        AvaloniaProperty.Register<Upload, UploadCountOverflowBehavior>(
            nameof(CountOverflowBehavior),
            UploadCountOverflowBehavior.RejectExcess);

    /// <summary>
    /// Identifies the <see cref="AdmissionPolicy" /> property.
    /// </summary>
    public static readonly StyledProperty<IUploadAdmissionPolicy?> AdmissionPolicyProperty =
        AvaloniaProperty.Register<Upload, IUploadAdmissionPolicy?>(nameof(AdmissionPolicy));

    /// <summary>
    /// Identifies the <see cref="MaxFileSize" /> property.
    /// </summary>
    public static readonly StyledProperty<long?> MaxFileSizeProperty =
        AvaloniaProperty.Register<Upload, long?>(nameof(MaxFileSize), validate: value => value is null or >= 0);

    /// <summary>
    /// Identifies the <see cref="MaxCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxCountProperty =
        AvaloniaProperty.Register<Upload, int>(nameof(MaxCount), int.MaxValue);

    /// <summary>
    /// Identifies the <see cref="MaxConcurrentUploads" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxConcurrentUploadsProperty =
        AvaloniaProperty.Register<Upload, int>(nameof(MaxConcurrentUploads), 3, validate: value => value >= 1);

    /// <summary>
    /// Identifies the <see cref="IsAutoUploadEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAutoUploadEnabledProperty =
        AvaloniaProperty.Register<Upload, bool>(nameof(IsAutoUploadEnabled), true);

    /// <summary>
    /// Identifies the <see cref="ListType" /> property.
    /// </summary>
    public static readonly StyledProperty<UploadListType> ListTypeProperty =
        AvaloniaProperty.Register<Upload, UploadListType>(nameof(ListType));

    /// <summary>
    /// Identifies the <see cref="IsMultipleEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMultipleEnabledProperty =
        AvaloniaProperty.Register<Upload, bool>(nameof(IsMultipleEnabled));

    /// <summary>
    /// Identifies the <see cref="IsListVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsListVisibleProperty =
        AvaloniaProperty.Register<Upload, bool>(nameof(IsListVisible), true);

    /// <summary>
    /// Identifies the <see cref="ListMaxHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ListMaxHeightProperty =
        AvaloniaProperty.Register<Upload, double>(
            nameof(ListMaxHeight),
            double.PositiveInfinity);

    /// <summary>
    /// Identifies the <see cref="ListScrollBarVisibility" /> property.
    /// </summary>
    public static readonly StyledProperty<ScrollBarVisibility> ListScrollBarVisibilityProperty =
        AvaloniaProperty.Register<Upload, ScrollBarVisibility>(
            nameof(ListScrollBarVisibility),
            ScrollBarVisibility.Disabled);

    /// <summary>
    /// Identifies the <see cref="ItemTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<Upload, IDataTemplate?>(nameof(ItemTemplate));

    /// <summary>
    /// Identifies the <see cref="ItemActions" /> property.
    /// </summary>
    public static readonly StyledProperty<UploadItemActions> ItemActionsProperty =
        AvaloniaProperty.Register<Upload, UploadItemActions>(nameof(ItemActions), UploadItemActions.Default);

    /// <summary>
    /// Identifies the <see cref="SuccessAutoRemoveDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<TimeSpan?> SuccessAutoRemoveDelayProperty =
        AvaloniaProperty.Register<Upload, TimeSpan?>(
            nameof(SuccessAutoRemoveDelay),
            validate: value => value is null ||
                               (value.Value >= TimeSpan.Zero && value.Value.TotalMilliseconds <= int.MaxValue));

    /// <summary>
    /// Identifies the <see cref="FileValueMode" /> property.
    /// </summary>
    public static readonly StyledProperty<UploadFileValueMode> FileValueModeProperty =
        AvaloniaProperty.Register<Upload, UploadFileValueMode>(
            nameof(FileValueMode),
            UploadFileValueMode.SuccessfulFiles);

    /// <summary>
    /// Identifies the <see cref="TriggerContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> TriggerContentProperty =
        AvaloniaProperty.Register<Upload, object?>(nameof(TriggerContent));

    /// <summary>
    /// Identifies the <see cref="TriggerContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TriggerContentTemplateProperty =
        AvaloniaProperty.Register<Upload, IDataTemplate?>(nameof(TriggerContentTemplate));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Upload>();

    /// <summary>
    /// Identifies the <see cref="UploadTransport" /> property.
    /// </summary>
    public static readonly DirectProperty<Upload, IUploadTransport?> UploadTransportProperty =
        AvaloniaProperty.RegisterDirect<Upload, IUploadTransport?>(
            nameof(UploadTransport),
            o => o.UploadTransport,
            (o, v) => o.UploadTransport = v);

    /// <summary>
    /// Identifies the <see cref="IsUploading" /> property.
    /// </summary>
    public static readonly DirectProperty<Upload, bool> IsUploadingProperty =
        AvaloniaProperty.RegisterDirect<Upload, bool>(nameof(IsUploading), o => o.IsUploading);

    /// <summary>
    /// Gets the files of the control, in list order. The list is owned by the control and is read-only; it raises
    /// <see cref="INotifyCollectionChanged.CollectionChanged" /> when files are added or removed.
    /// </summary>
    public IReadOnlyList<UploadFile> Files => _filesView;

    private IEnumerable<UploadFile>? _defaultFiles;

    /// <summary>
    /// Gets or sets files that replace the content of <see cref="Files" />, for example files restored with
    /// <see cref="UploadFile.Restore" /> from saved data. The sequence is copied when it is assigned and not observed
    /// afterwards; files that are no longer listed are removed as by <see cref="RemoveAsync" />, and
    /// <see langword="null" /> empties the list. Assigning the same sequence again does nothing.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// The sequence contains <see langword="null" />, the same file twice, a file created on another thread, or a file
    /// that is neither in this list nor a restored file that never belonged to an upload control. The list is then
    /// unchanged.
    /// </exception>
    public IEnumerable<UploadFile>? DefaultFiles
    {
        get => _defaultFiles;
        set
        {
            VerifyAccess();
            if (ReferenceEquals(_defaultFiles, value))
            {
                return;
            }

            // The list changes before the property notifies, so that a handler of the notification sees, and can only
            // change, the replaced list.
            var replacement = ValidateReplacement(value);
            var oldValue    = _defaultFiles;
            _defaultFiles = value;
            try
            {
                ObserveInBackground(ApplyReplacement(replacement));
            }
            finally
            {
                RaisePropertyChanged(DefaultFilesProperty, oldValue, value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the file types an incoming file may have. The storage picker offers them as its filter,
    /// and a file from any source that matches none of them is rejected when it is added.
    /// <see langword="null" /> sets no restriction.
    /// </summary>
    public IReadOnlyList<FilePickerFileType>? AllowedFileTypes
    {
        get => GetValue(AllowedFileTypesProperty);
        set => SetValue(AllowedFileTypesProperty, value);
    }

    /// <summary>
    /// Gets or sets how a batch of incoming files is treated when it has more files than the list has room
    /// for under <see cref="MaxCount" />. <see cref="UploadCountOverflowBehavior.RejectExcess" />, the
    /// default, accepts the files that fit and rejects the rest;
    /// <see cref="UploadCountOverflowBehavior.RejectBatch" /> rejects the whole batch;
    /// <see cref="UploadCountOverflowBehavior.ReplaceExisting" /> removes the files in the list and adds the new
    /// ones.
    /// </summary>
    public UploadCountOverflowBehavior CountOverflowBehavior
    {
        get => GetValue(CountOverflowBehaviorProperty);
        set => SetValue(CountOverflowBehaviorProperty, value);
    }

    /// <summary>
    /// Gets or sets a policy that evaluates every incoming file before it is added to the list. It is called
    /// once per file, off the UI thread, with the file and the batch and source the file came with.
    /// <see langword="null" /> runs no custom policy.
    /// </summary>
    public IUploadAdmissionPolicy? AdmissionPolicy
    {
        get => GetValue(AdmissionPolicyProperty);
        set => SetValue(AdmissionPolicyProperty, value);
    }

    /// <summary>
    /// Gets or sets the largest size, in bytes, that an incoming file may have. A larger file is rejected with
    /// <see cref="UploadRejectionReason.FileTooLarge" /> before <see cref="AdmissionPolicy" /> runs; a file of unknown
    /// size is not limited. <see langword="null" />, the default, sets no limit; a negative value is refused.
    /// </summary>
    public long? MaxFileSize
    {
        get => GetValue(MaxFileSizeProperty);
        set => SetValue(MaxFileSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the largest number of files the list holds. Files rejected but kept in the list do not count. A batch with more files than there is room
    /// for is cut down or rejected as <see cref="CountOverflowBehavior" /> says. The default is
    /// <see cref="int.MaxValue" />, which sets no limit; a value of 0 or less accepts no file.
    /// </summary>
    public int MaxCount
    {
        get => GetValue(MaxCountProperty);
        set => SetValue(MaxCountProperty, value);
    }

    /// <summary>
    /// Gets or sets how many uploads run at the same time; at least 1, and 3 by default. Other queued files wait
    /// for a free slot. A change applies at once: raising it starts waiting files, lowering it does not interrupt
    /// running uploads.
    /// </summary>
    public int MaxConcurrentUploads
    {
        get => GetValue(MaxConcurrentUploadsProperty);
        set => SetValue(MaxConcurrentUploadsProperty, value);
    }

    /// <summary>
    /// Gets or sets whether an accepted file is queued for upload as soon as it is added. While it is
    /// <see langword="false" />, or while there is no <see cref="UploadTransport" />, new files stay
    /// <see cref="UploadFileStatus.Ready" /> until <see cref="UploadAsync(CancellationToken)" /> is called. Turning it
    /// on or setting a transport later does not queue existing files. The default is <see langword="true" />.
    /// </summary>
    public bool IsAutoUploadEnabled
    {
        get => GetValue(IsAutoUploadEnabledProperty);
        set => SetValue(IsAutoUploadEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets how the file list and its items are presented.
    /// </summary>
    public UploadListType ListType
    {
        get => GetValue(ListTypeProperty);
        set => SetValue(ListTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether several items can be taken at once. When it is <see langword="true" />, the storage
    /// picker lets the user select several files or folders and every top-level item of a pick or a drop is taken.
    /// When it is <see langword="false" />, only the first top-level item is taken and every further one is reported
    /// as rejected with <see cref="UploadRejectionReason.MultipleSelectionNotAllowed" />; a folder taken this way
    /// still contributes all of its files. <see cref="AddFilesAsync" /> is not limited by this property.
    /// </summary>
    public bool IsMultipleEnabled
    {
        get => GetValue(IsMultipleEnabledProperty);
        set => SetValue(IsMultipleEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the file items are shown. The trigger content stays visible either way. The default is
    /// <see langword="true" />.
    /// </summary>
    public bool IsListVisible
    {
        get => GetValue(IsListVisibleProperty);
        set => SetValue(IsListVisibleProperty, value);
    }

    /// <summary>
    /// Gets or sets the maximum height of the file list area, in device-independent pixels. A longer list is
    /// cut off at that height unless <see cref="ListScrollBarVisibility" /> lets it scroll. The default is
    /// <see cref="double.PositiveInfinity" />, which leaves the height unbounded.
    /// </summary>
    public double ListMaxHeight
    {
        get => GetValue(ListMaxHeightProperty);
        set => SetValue(ListMaxHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets when the file list shows its vertical scroll bar. The default is
    /// <see cref="ScrollBarVisibility.Disabled" />: the list never scrolls, so a list that is taller than
    /// <see cref="ListMaxHeight" /> is cut off.
    /// </summary>
    public ScrollBarVisibility ListScrollBarVisibility
    {
        get => GetValue(ListScrollBarVisibilityProperty);
        set => SetValue(ListScrollBarVisibilityProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the content of each list item; its data context is the
    /// <see cref="UploadFile" />. The commands of the control, such as <see cref="RemoveCommand" />, can be bound from
    /// it with the file as the parameter. <see langword="null" />, the default, uses the default template of the
    /// theme.
    /// </summary>
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the actions that the default item template offers. The default is
    /// <see cref="UploadItemActions.Default" />.
    /// </summary>
    public UploadItemActions ItemActions
    {
        get => GetValue(ItemActionsProperty);
        set => SetValue(ItemActionsProperty, value);
    }

    /// <summary>
    /// Gets or sets how long a file stays in the list after its upload succeeded; then the control removes it as
    /// <see cref="RemoveAsync" /> does. The delay starts when the file becomes <see cref="UploadFileStatus.Succeeded" />.
    /// <see langword="null" />, the default, keeps successful files. The delay must be zero or positive and at most
    /// <see cref="int.MaxValue" /> milliseconds; other values are refused with an <see cref="ArgumentException" />.
    /// </summary>
    public TimeSpan? SuccessAutoRemoveDelay
    {
        get => GetValue(SuccessAutoRemoveDelayProperty);
        set => SetValue(SuccessAutoRemoveDelayProperty, value);
    }

    /// <summary>
    /// Gets or sets what a form reads as the value of the control, see <see cref="NotifyGetFormValue" />.
    /// <see cref="UploadFileValueMode.AllFiles" /> returns every file of the list;
    /// <see cref="UploadFileValueMode.SuccessfulFiles" />, the default, returns the files whose upload
    /// succeeded; <see cref="UploadFileValueMode.Results" /> returns the results of those files.
    /// </summary>
    public UploadFileValueMode FileValueMode
    {
        get => GetValue(FileValueModeProperty);
        set => SetValue(FileValueModeProperty, value);
    }

    /// <summary>
    /// Gets or sets the content of the trigger area, where the user starts adding files. Put an
    /// <c>UploadTrigger</c> here to get the built-in picker button, or an <c>UploadDropZone</c> to accept dropped
    /// files. <see langword="null" /> shows no trigger content.
    /// </summary>
    [DependsOn(nameof(TriggerContentTemplate))]
    public object? TriggerContent
    {
        get => GetValue(TriggerContentProperty);
        set => SetValue(TriggerContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="IDataTemplate" /> used to display <see cref="TriggerContent" />.
    /// </summary>
    public IDataTemplate? TriggerContentTemplate
    {
        get => GetValue(TriggerContentTemplateProperty);
        set => SetValue(TriggerContentTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the control and the items of its file list play their motion.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    private IUploadTransport? _uploadTransport;

    /// <summary>
    /// Gets or sets the transport that performs the uploads. A change applies to uploads that start afterwards; a
    /// running upload keeps the transport it started with. Setting a transport does not queue the files that are
    /// already in the list. The default is <see langword="null" />, in which case files stay
    /// <see cref="UploadFileStatus.Ready" />.
    /// </summary>
    public IUploadTransport? UploadTransport
    {
        get => _uploadTransport;
        set => SetAndRaise(UploadTransportProperty, ref _uploadTransport, value);
    }

    private bool _isUploading;

    /// <summary>
    /// Gets whether a file of the control is queued or uploading.
    /// </summary>
    public bool IsUploading
    {
        get => _isUploading;
        private set => SetAndRaise(IsUploadingProperty, ref _isUploading, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised on the UI thread after the status of a file of the list changed. The file already has the new status
    /// and the values that go with it.
    /// </summary>
    public event EventHandler<UploadFileStatusChangedEventArgs>? FileStatusChanged;

    /// <summary>
    /// Raised on the UI thread after a file left the list, whatever the reason: <see cref="RemoveAsync" />,
    /// <see cref="ClearAsync" />, a replacement through <see cref="DefaultFiles" />, a form or
    /// <see cref="UploadCountOverflowBehavior.ReplaceExisting" />, or the automatic removal of a successful file.
    /// </summary>
    public event EventHandler<UploadFileEventArgs>? FileRemoved;

    /// <summary>
    /// Raised on the UI thread when <see cref="PreviewCommand" /> runs for a file. When no handler sets
    /// <see cref="UploadFileRequestEventArgs.Handled" /> and the file is an image with a
    /// <see cref="UploadFile.PreviewUri" />, the control opens its built-in image preview. Without a handler, the
    /// default item templates offer the preview action only for succeeded images the built-in preview can open; with
    /// one, they offer it for every succeeded file.
    /// </summary>
    public event EventHandler<UploadFileRequestEventArgs>? PreviewRequested
    {
        add
        {
            _previewRequested          += value;
            HasPreviewRequestedHandler =  _previewRequested is not null;
        }
        remove
        {
            _previewRequested          -= value;
            HasPreviewRequestedHandler =  _previewRequested is not null;
        }
    }

    /// <summary>
    /// Raised on the UI thread when <see cref="DownloadCommand" /> runs for a file. The control has no default
    /// download behavior.
    /// </summary>
    public event EventHandler<UploadFileRequestEventArgs>? DownloadRequested;

    /// <summary>
    /// Raised on the UI thread after a batch of incoming files was processed, whatever source it came from.
    /// The arguments report the outcome of the batch, the accepted files and the rejected files.
    /// </summary>
    public event EventHandler<UploadAdmissionResult>? AdmissionCompleted;

    #endregion

    #region 内部属性定义

    /// <summary>
    /// Identifies the <see cref="HasPreviewRequestedHandler" /> property.
    /// </summary>
    internal static readonly DirectProperty<Upload, bool> HasPreviewRequestedHandlerProperty =
        AvaloniaProperty.RegisterDirect<Upload, bool>(
            nameof(HasPreviewRequestedHandler),
            o => o.HasPreviewRequestedHandler);

    private bool _hasPreviewRequestedHandler;

    /// <summary>
    /// Gets whether the application handles <see cref="PreviewRequested" />. The template passes it to the list,
    /// whose default item templates then offer the preview action for every succeeded file.
    /// </summary>
    internal bool HasPreviewRequestedHandler
    {
        get => _hasPreviewRequestedHandler;
        private set => SetAndRaise(HasPreviewRequestedHandlerProperty, ref _hasPreviewRequestedHandler, value);
    }

    #endregion

    /// <summary>
    /// Gets the command that uploads the <see cref="UploadFile" /> given as its parameter, as
    /// <see cref="UploadAsync(UploadFile, CancellationToken)" /> does; for a failed or canceled file this is a retry.
    /// It can execute while the file is in the list, can be uploaded and a transport is set.
    /// </summary>
    public ICommand UploadCommand => _uploadCommand;

    /// <summary>
    /// Gets the command that removes the <see cref="UploadFile" /> given as its parameter, as
    /// <see cref="RemoveAsync" /> does. It can execute while the file is in the list.
    /// </summary>
    public ICommand RemoveCommand => _removeCommand;

    /// <summary>
    /// Gets the command that raises <see cref="PreviewRequested" /> for the <see cref="UploadFile" /> given as its
    /// parameter and, unless a handler handled the request, opens the built-in preview of an image file. It can
    /// execute while the file is in the list.
    /// </summary>
    public ICommand PreviewCommand => _previewCommand;

    /// <summary>
    /// Gets the command that raises <see cref="DownloadRequested" /> for the <see cref="UploadFile" /> given as its
    /// parameter. It can execute while the file is in the list.
    /// </summary>
    public ICommand DownloadCommand => _downloadCommand;

    #region 公共回调函数定义

    /// <summary>
    /// Gets or sets a function that decides whether an added file is an image. It replaces the built-in check,
    /// which looks at a content type that starts with <c>image/</c> and at the extension of the file name. It is
    /// called on the UI thread when the control creates the <see cref="UploadFile" />; an exception fails the batch.
    /// </summary>
    public Func<UploadFileInfo, bool>? ImageFilePredicate { get; set; }

    #endregion

    // Files a control created with a content source. Once such a file left its list it cannot join a control again,
    // because its source may be released; a restored file has no source and can. The table holds the files weakly,
    // so it never keeps one alive.
    private static readonly ConditionalWeakTable<UploadFile, object> s_sourcedFiles = new();
    private static readonly object s_sourcedMarker = new();

    private readonly AvaloniaList<UploadFile> _files = new();

    // The members of _files, for constant-time membership checks; command CanExecute calls run once per bound button.
    // Every change of _files goes through AddToList, RemoveFromList or ClearList, which keep both in step.
    private readonly HashSet<UploadFile> _fileSet = new(ReferenceEqualityComparer.Instance);
    private readonly ReadOnlyUploadFileList _filesView;
    private readonly Dictionary<UploadFile, CancellationTokenSource> _successAutoRemoveDelays =
        new(ReferenceEqualityComparer.Instance);
    private readonly UploadScheduler _scheduler;
    private readonly UploadInputPipeline _inputPipeline;
    private readonly UploadFileCommand _uploadCommand;
    private readonly UploadFileCommand _removeCommand;
    private readonly UploadFileCommand _previewCommand;
    private readonly UploadFileCommand _downloadCommand;
    private readonly WeakReference<Upload> _weakSelf;
    private EventHandler? _formValueChanged;
    private List<UploadFileStatusChangedEventArgs>? _deferredStatusChanges;

    // The dialog host of the built-in image preview, a part of the template. The control subscribes to its
    // DialogClosed event while it is the current part and unsubscribes when the template is replaced.
    private ImagePreviewer? _imagePreviewer;
    private EventHandler<UploadFileRequestEventArgs>? _previewRequested;
    private bool _isDetached;

    // True while the control holds its files loosely: until it is first attached to the visual tree, and again once a
    // detach is confirmed. A settled file then refers to the control only weakly and is not subscribed, so files the
    // application holds cannot keep the control alive. A file the scheduler still works on stays subscribed until it
    // settles, so that the control hears of every stage of its upload.
    private bool _holdsFilesLoosely = true;

    // Counts attach and detach transitions. A scheduled detach check acts only when no transition followed it.
    private int _attachVersion;

    /// <summary>
    /// Creates an upload control with an empty list. Create it on the UI thread.
    /// </summary>
    public Upload()
    {
        _filesView = new ReadOnlyUploadFileList(_files, Dispatcher);
        _weakSelf  = new WeakReference<Upload>(this);
        _scheduler = new UploadScheduler(
            new AvaloniaSynchronizationContext(Dispatcher, DispatcherPriority.Default),
            Dispatcher.CheckAccess,
            MaxConcurrentUploads);
        _scheduler.HasWorkChanged += HandleSchedulerHasWorkChanged;
        _inputPipeline   = new UploadInputPipeline(this);
        _uploadCommand   = new UploadFileCommand(CanStartUpload, file => ObserveInBackground(UploadAsync(file)));
        _removeCommand   = new UploadFileCommand(IsInList, file => ObserveInBackground(RemoveAsync(file)));
        _previewCommand  = new UploadFileCommand(IsInList, RaisePreviewRequested);
        _downloadCommand = new UploadFileCommand(IsInList, RaiseDownloadRequested);
    }

    /// <summary>
    /// Runs files through the same admission, file type and count checks as files the user picked, and adds the
    /// accepted ones to the list. An accepted file is queued for upload at once while <see cref="IsAutoUploadEnabled" /> is
    /// <see langword="true" /> and a transport is set. The task completes when the batch has been processed and
    /// <see cref="AdmissionCompleted" /> was raised; it does not wait for the uploads.
    /// </summary>
    /// <param name="files">
    /// The files to add. The sequence is read once, before any file is processed. The control does not dispose their
    /// sources; the application keeps owning them.
    /// </param>
    /// <param name="cancellationToken">
    /// Stops the batch while its files are still being checked; files that were already added stay in the list.
    /// </param>
    /// <returns>
    /// The batch's admission result, including rejections. It is the same object passed to
    /// <see cref="AdmissionCompleted" />. A canceled or failed batch still raises the event before the task throws.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="files" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="OperationCanceledException">
    /// The batch was canceled, by <paramref name="cancellationToken" />, by <see cref="ClearAsync" /> or because the
    /// control is or became detached from the visual tree.
    /// </exception>
    public Task<UploadAdmissionResult> AddFilesAsync(
        IEnumerable<UploadFileInfo> files,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(files);
        VerifyAccess();
        var materializedFiles = files.ToArray();
        return _inputPipeline.ProcessFilesAsync(
            UploadSource.Programmatic,
            materializedFiles,
            cancellationToken);
    }

    /// <summary>
    /// Requests an upload for each file that is <see cref="UploadFileStatus.Ready" /> at the time of this call.
    /// Use <see cref="UploadAsync(UploadFile, CancellationToken)" /> to retry a failed or canceled file.
    /// </summary>
    /// <param name="cancellationToken">
    /// Cancels only the outstanding uploads of this call.
    /// </param>
    /// <returns>
    /// One outcome per ready file in the original list order, including files that could not be queued.
    /// An empty list means there were no ready files. Inspect each outcome before submitting a form.
    /// </returns>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="cancellationToken" /> canceled this call.
    /// </exception>
    public Task<IReadOnlyList<UploadAttemptResult>> UploadAsync(CancellationToken cancellationToken = default)
    {
        VerifyAccess();
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<IReadOnlyList<UploadAttemptResult>>(cancellationToken);
        }

        // Queuing the first file can synchronously change the list or start a later candidate.
        var files = _files.Where(file => file.Status == UploadFileStatus.Ready).ToArray();
        return UploadReadyFilesAsync(files, cancellationToken);
    }

    /// <summary>
    /// Uploads one file of the list that is <see cref="UploadFileStatus.Ready" />, or uploads a
    /// <see cref="UploadFileStatus.Failed" /> or <see cref="UploadFileStatus.Cancelled" /> file again. The progress,
    /// error and result of the previous attempt are cleared when the new attempt enters the queue.
    /// </summary>
    /// <param name="file">
    /// The file to upload.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the upload that this call queued.
    /// </param>
    /// <returns>
    /// This request's outcome, including the reason when no upload could start. A failed transfer returns
    /// <see cref="UploadAttemptStatus.Failed" />. Canceling or removing the file after it was queued returns
    /// <see cref="UploadAttemptStatus.Cancelled" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="file" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="OperationCanceledException">
    /// <paramref name="cancellationToken" /> canceled the upload of this call.
    /// </exception>
    public Task<UploadAttemptResult> UploadAsync(UploadFile file, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        VerifyAccess();
        return StartUploadAsync(file, allowRetry: true, cancellationToken);
    }

    /// <summary>
    /// Cancels the upload of a file of the list. A queued or uploading file becomes
    /// <see cref="UploadFileStatus.Cancelled" /> at once and stays in the list; other files are left unchanged.
    /// </summary>
    /// <param name="file">
    /// The file whose upload to cancel.
    /// </param>
    /// <returns>
    /// A task that completes when the transport call of the file has exited. It never faults.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="file" /> is <see langword="null" />.
    /// </exception>
    public Task CancelAsync(UploadFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        VerifyAccess();
        return IsInList(file) ? _scheduler.CancelAsync(file) : Task.CompletedTask;
    }

    /// <summary>
    /// Removes a file from the list. The file leaves <see cref="Files" /> and <see cref="FileRemoved" /> is raised
    /// before the method returns; then its upload is canceled. Nothing happens when the file is not in the list.
    /// </summary>
    /// <param name="file">
    /// The file to remove.
    /// </param>
    /// <returns>
    /// A task that completes when the transport call of the file has exited and its content source is released. A
    /// transport that ignores the cancellation delays it, not the list. The task never faults.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="file" /> is <see langword="null" />.
    /// </exception>
    public Task RemoveAsync(UploadFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        VerifyAccess();
        return RemoveFiles([file]);
    }

    /// <summary>
    /// Cancels every input batch and removes every file. The list is empty and <see cref="FileRemoved" /> was raised
    /// for each file before the method returns.
    /// </summary>
    /// <returns>
    /// A task that completes when the canceled batches ended and every transport call of the removed files has exited
    /// and their content sources are released. The task never faults.
    /// </returns>
    public Task ClearAsync()
    {
        VerifyAccess();
        return ClearCore();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        // A replaced template needs no help to let the trigger go: ApplyTemplate clears the templated parent of the old
        // template parts, so the old trigger presenter loses its content and drops the trigger before the new
        // template, or the picture-wall panel, hosts it.
        var imagePreviewer = e.NameScope.Find<ImagePreviewer>("PART_ImagePreviewer");
        if (!ReferenceEquals(_imagePreviewer, imagePreviewer))
        {
            if (_imagePreviewer is { } previousPreviewer)
            {
                previousPreviewer.DialogClosed -= HandleImagePreviewerDialogClosed;
                previousPreviewer.ClearValue(AbstractImagePreviewer.ItemsSourceProperty);
            }

            _imagePreviewer = imagePreviewer;
            if (imagePreviewer is not null)
            {
                imagePreviewer.DialogClosed += HandleImagePreviewerDialogClosed;
            }
        }
    }

    /// <summary>
    /// Cancels a pending detach check, so that moving the control to another parent releases nothing, subscribes to
    /// the files the control held loosely while it was not attached, and resumes taking input after a completed detach.
    /// Files whose sources were released while it was detached stay released. An override must call the base member.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        // Input is taken again before the base member runs, so that anything it triggers can already add files.
        _attachVersion++;
        _isDetached        = false;
        _holdsFilesLoosely = false;
        foreach (var file in _files)
        {
            Hold(file);
        }

        _inputPipeline.Resume();
        base.OnAttachedToVisualTree(e);
        _uploadCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// Schedules a check at <see cref="DispatcherPriority.Background" />: a control that is attached again before then,
    /// as when it moves to another parent, keeps everything. Until the check runs the control works as attached. A
    /// control still detached at the check releases what it no longer needs. Running input batches are canceled and
    /// new input is canceled until the control is attached again. Queued and uploading files finish their upload. A
    /// ready file releases its content source and becomes <see cref="UploadFileStatus.Cancelled" /> with a message
    /// that asks to select it again; every other file releases its content source and keeps its status. A file that
    /// fails or is canceled while the control is detached releases its source at that moment. An override must call
    /// the base member, or the sources are not released.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        // The queued callback holds the control only until the dispatcher runs it, at the first idle.
        var version = ++_attachVersion;
        Dispatcher.Post(() => CompleteDetach(version), DispatcherPriority.Background);
    }

    // Runs the release of a detach, unless the control was attached again, or detached once more, since the check
    // was scheduled; the latest transition decides.
    private void CompleteDetach(int version)
    {
        if (version != _attachVersion || _isDetached)
        {
            return;
        }

        _isDetached        = true;
        _holdsFilesLoosely = true;
        _inputPipeline.Suspend();

        // Status events of the pass are raised after every file is handled, so that no handler of the application
        // runs, and no upload starts, in the middle of the pass.
        var errors  = new HandlerErrors();
        var message = GetLocalizedText(UploadLangResourceKind.SourceReleased, "Select the file again to upload it.");
        _deferredStatusChanges = [];
        List<UploadFileStatusChangedEventArgs> deferred;
        try
        {
            foreach (var file in _files.ToArray())
            {
                if (!IsInList(file))
                {
                    continue;
                }

                switch (file.Status)
                {
                    case UploadFileStatus.Queued or UploadFileStatus.Uploading:
                        // The upload goes on; the status handler releases the file when it settles.
                        continue;
                    case UploadFileStatus.Ready:
                        errors.Run(() => file.ReleaseForDetach(message));
                        break;
                    default:
                        // A canceled attempt that is still running defers the release until its transport call exits.
                        errors.Run(file.ReleaseSource);
                        break;
                }

                LoosenOwnership(file);
            }
        }
        finally
        {
            deferred               = _deferredStatusChanges;
            _deferredStatusChanges = null;
        }

        RaiseStatusChanges(deferred, ref errors);
        errors.Run(_uploadCommand.NotifyCanExecuteChanged);
        errors.Report(Dispatcher);
    }

    /// <summary>
    /// Applies property changes to the state of the control: a new <see cref="UploadTransport" /> or
    /// <see cref="MaxConcurrentUploads" /> is passed to the scheduler. Call the base member first.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == UploadTransportProperty)
        {
            _scheduler.Transport = UploadTransport;
            _uploadCommand.NotifyCanExecuteChanged();
        }
        else if (change.Property == MaxConcurrentUploadsProperty)
        {
            _scheduler.MaxConcurrency = MaxConcurrentUploads;
        }
    }

    #region 实现 FormItem 接口

    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue(value);

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();

    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();

    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    /// <summary>
    /// Notifies the form item that holds the control that its value changed. The control calls it after the list
    /// changed and after a file became or stopped being <see cref="UploadFileStatus.Succeeded" />. An override must
    /// call the base member, or the form is not notified.
    /// </summary>
    /// <param name="value">
    /// The files of the control. The form reads the value through <see cref="NotifyGetFormValue" />.
    /// </param>
    protected virtual void NotifyFormValueChanged(object? value)
    {
        _formValueChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Replaces the content of the list when a form sets the value of the control. The list changes and the form is
    /// notified before the method returns, also when the same sequence is passed again; the uploads of the files that
    /// left are canceled and their sources released afterwards.
    /// </summary>
    /// <param name="value">
    /// The files to show, as an <see cref="IEnumerable{UploadFile}" />, under the same rules as
    /// <see cref="DefaultFiles" />; any other value, including <see langword="null" />, empties the list.
    /// </param>
    /// <exception cref="ArgumentException">
    /// The files break the rules of <see cref="DefaultFiles" />; the list is unchanged.
    /// </exception>
    protected virtual void NotifySetFormValue(object? value)
    {
        VerifyAccess();
        var replacement = ValidateReplacement(value as IEnumerable<UploadFile>);
        ObserveInBackground(ApplyReplacement(replacement));
    }

    /// <summary>
    /// Builds the value that a form reads from the control, selected by <see cref="FileValueMode" />.
    /// </summary>
    /// <returns>
    /// A new <see cref="UploadFile" /> array with every file of the list or with the files whose upload succeeded, or
    /// a new <see cref="UploadResult" /> array with the results of those files.
    /// </returns>
    protected virtual object? NotifyGetFormValue()
    {
        return FileValueMode switch
        {
            UploadFileValueMode.AllFiles => _files.ToArray(),
            UploadFileValueMode.Results => _files
                                           .Where(file => file.Status == UploadFileStatus.Succeeded)
                                           .Select(file => file.Result)
                                           .OfType<UploadResult>()
                                           .ToArray(),
            _ => _files
                 .Where(file => file.Status == UploadFileStatus.Succeeded)
                 .ToArray()
        };
    }

    /// <summary>
    /// Empties the list when a form clears the value of the control, as <see cref="ClearAsync" /> does. The list is
    /// empty and the form is notified before the method returns; cancellation and release finish in the background.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        VerifyAccess();
        ObserveInBackground(ClearCore());
    }

    /// <summary>
    /// Receives the validation status that a form item reports for the control. The upload does nothing with
    /// it; an override can show the status.
    /// </summary>
    /// <param name="status">
    /// The status the form item computed for the control.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
    }

    #endregion

    // Creates the files of an input batch on the UI thread and takes over their content sources from the batch:
    // accepted files under the count rules, and files the admission policy rejected but kept in the list, which are
    // rejected at once and release their source. The files are built before anything changes, so a throwing
    // ImageFilePredicate leaves the list and the batch as they were and the batch releases every source. Returns the
    // files the count rules rejected.
    internal IReadOnlyList<UploadFileInfo> CommitAcceptedFiles(
        IReadOnlyList<UploadCommitCandidate> candidates,
        UploadInputBatchOperation operation,
        UploadInputPipelineOptions options,
        CancellationToken cancellationToken)
    {
        VerifyAccess();
        cancellationToken.ThrowIfCancellationRequested();
        if (_isDetached)
        {
            throw new OperationCanceledException("The upload control is detached from the visual tree.");
        }

        // Rejected files take no place under MaxCount; ReplaceExisting replaces them as well.
        var replace        = options.CountOverflowBehavior == UploadCountOverflowBehavior.ReplaceExisting;
        var existingCount  = replace ? 0 : _files.Count(file => file.Status != UploadFileStatus.Rejected);
        var availableCount = Math.Max(0, Math.Max(0, options.MaxCount) - existingCount);
        var rejectBatch = options.CountOverflowBehavior == UploadCountOverflowBehavior.RejectBatch &&
                          candidates.Count(candidate => candidate.RejectedInListMessage is null) > availableCount;
        var committed     = new List<UploadCommitCandidate>(candidates.Count);
        var rejected      = new List<UploadFileInfo>();
        var acceptedCount = 0;
        foreach (var candidate in candidates)
        {
            if (candidate.RejectedInListMessage is not null)
            {
                committed.Add(candidate);
            }
            else if (!rejectBatch && acceptedCount < availableCount)
            {
                committed.Add(candidate);
                acceptedCount++;
            }
            else
            {
                rejected.Add(candidate.File);
            }
        }

        if (committed.Count == 0)
        {
            return rejected;
        }

        // Every lease here is owned by the batch: the pipeline rejects a lease it does not own before admission.
        var created = new UploadFile[committed.Count];
        for (var i = 0; i < committed.Count; i++)
        {
            var info = committed[i].File;
            created[i] = new UploadFile(info, IsImageFile(info));
        }

        // From here on nothing throws until every file owns its source and is in the list.
        for (var i = 0; i < committed.Count; i++)
        {
            operation.HandOver(committed[i].File);
            s_sourcedFiles.AddOrUpdate(created[i], s_sourcedMarker);
            if (committed[i].RejectedInListMessage is { } message)
            {
                // Rejected before the control subscribes: the file enters the list already rejected and without its
                // source.
                created[i].MarkRejected(message);
            }
            else
            {
                operation.Accept(created[i]);
            }

            Adopt(created[i]);
        }

        var errors          = new HandlerErrors();
        var replaceExisting = replace && acceptedCount > 0;
        var leaving         = replaceExisting ? _files.ToArray() : [];
        var exits           = new List<Task>(leaving.Length);
        if (replaceExisting)
        {
            ClearList();
            foreach (var file in leaving)
            {
                exits.Add(Retire(file, ref errors));
            }
        }

        AddToList(created);
        RaiseListChanged(leaving, ref errors);

        if (IsAutoUploadEnabled && UploadTransport is not null)
        {
            foreach (var file in created)
            {
                if (file.Status == UploadFileStatus.Ready && IsInList(file))
                {
                    // Completes when the file settles; it never faults.
                    ObserveInBackground(Enqueue(file));
                }
            }
        }

        ObserveInBackground(WhenAllExited(exits));

        // The files are committed: a handler error does not fail the batch, it goes to the dispatcher.
        errors.Report(Dispatcher);
        return rejected;
    }

    internal Task RaiseAdmissionCompletedAsync(UploadAdmissionResult args)
    {
        return InvokeOnUiThreadAsync(() => AdmissionCompleted?.Invoke(this, args));
    }

    private Task ClearCore()
    {
        var inputs  = _inputPipeline.CancelAllAsync();
        var removal = RemoveFiles(_files.ToArray());
        return Task.WhenAll(inputs, removal);
    }

    // Takes files out of the list and starts their release, then raises the events. Every file is handled even when
    // a handler throws; the handler exceptions go to the dispatcher afterwards, so the returned task never faults.
    private Task RemoveFiles(IReadOnlyList<UploadFile> files)
    {
        var errors  = new HandlerErrors();
        var removed = new List<UploadFile>(files.Count);
        var exits   = new List<Task>(files.Count);
        foreach (var file in files)
        {
            var index = _files.IndexOf(file);
            if (index < 0)
            {
                continue;
            }

            RemoveFromList(index);
            removed.Add(file);
            exits.Add(Retire(file, ref errors));
        }

        if (removed.Count == 0)
        {
            errors.Report(Dispatcher);
            return Task.CompletedTask;
        }

        var exit = WhenAllExited(exits);
        RaiseListChanged(removed, ref errors);
        errors.Report(Dispatcher);
        return exit;
    }

    // Validates a replacement of the list completely before anything changes.
    private UploadFile[] ValidateReplacement(IEnumerable<UploadFile>? files)
    {
        var replacement = files?.ToArray() ?? [];
        var seen        = new HashSet<UploadFile>(ReferenceEqualityComparer.Instance);
        foreach (var file in replacement)
        {
            if (file is null)
            {
                throw new ArgumentException("The files contain null.", nameof(files));
            }

            if (!seen.Add(file))
            {
                throw new ArgumentException($"The file '{file.Name}' is given more than once.", nameof(files));
            }

            if (!file.CheckAccess())
            {
                throw new ArgumentException(
                    $"The file '{file.Name}' was created on another thread than the upload control.",
                    nameof(files));
            }

            if (IsInList(file))
            {
                continue;
            }

            if (IsOwnedElsewhere(file) || s_sourcedFiles.TryGetValue(file, out _))
            {
                throw new ArgumentException(
                    $"The file '{file.Name}' belongs to another upload control, or it had a content source and left " +
                    "its list. Only restored files that belong to no control, and files that are already in this " +
                    "list, can be set.",
                    nameof(files));
            }
        }

        return replacement;
    }

    private Task ApplyReplacement(UploadFile[] replacement)
    {
        var kept    = new HashSet<UploadFile>(replacement, ReferenceEqualityComparer.Instance);
        var leaving = _files.Where(file => !kept.Contains(file)).ToArray();
        var errors  = new HandlerErrors();
        var exits   = new List<Task>(leaving.Length);
        foreach (var file in replacement)
        {
            if (!IsInList(file))
            {
                Adopt(file);
            }
        }

        ClearList();
        AddToList(replacement);
        foreach (var file in leaving)
        {
            exits.Add(Retire(file, ref errors));
        }

        if (_isDetached)
        {
            foreach (var file in replacement)
            {
                ReleaseWhileDetached(file, ref errors);
            }
        }

        var exit = WhenAllExited(exits);
        RaiseListChanged(leaving, ref errors);
        errors.Report(Dispatcher);
        return exit;
    }

    // Lets a file go that left the list: it no longer refers to the control, its auto-removal stops, a queued or
    // uploading file is canceled, so that whoever still holds it does not see a stalled upload, and its source is
    // released once its transport call has exited. The file is disowned first, so the control raises no status event
    // for a file that already left.
    private Task Retire(UploadFile file, ref HandlerErrors errors)
    {
        Disown(file);
        CancelSuccessAutoRemove(file);
        var exit = _scheduler.CancelAsync(file);

        // While an attempt runs the release is deferred until the scheduler ends the attempt.
        errors.Run(file.ReleaseSource);
        return exit;
    }

    private void ReleaseWhileDetached(UploadFile file, ref HandlerErrors errors)
    {
        if (file.Status is UploadFileStatus.Queued or UploadFileStatus.Uploading)
        {
            return;
        }

        errors.Run(file.ReleaseSource);
        LoosenOwnership(file);
    }

    // Makes a file that enters the list belong to the control, strongly or loosely as the control holds its files.
    private void Adopt(UploadFile file)
    {
        if (_holdsFilesLoosely && !IsInFlight(file))
        {
            LoosenOwnership(file);
        }
        else
        {
            Hold(file);
        }
    }

    // Makes the control the strong owner of a file of the list and subscribes to it, unless it already is.
    private void Hold(UploadFile file)
    {
        if (ReferenceEquals(file.Owner, this))
        {
            return;
        }

        file.Owner           =  this;
        file.PropertyChanged += HandleFilePropertyChanged;
    }

    // Queues a file of the list. The control holds the file strongly while it is in flight; a file that did not get
    // queued, or settled at once, is let go again while the control holds its files loosely.
    private Task<UploadAttemptOutcome> Enqueue(UploadFile file)
    {
        Hold(file);
        var completion = _scheduler.EnqueueAsync(file);
        if (_holdsFilesLoosely && !IsInFlight(file))
        {
            LoosenOwnership(file);
        }

        return completion;
    }

    // Whether the scheduler still works on a file: it is queued or uploading, or its canceled attempt has not exited.
    private static bool IsInFlight(UploadFile file) =>
        file.Status is UploadFileStatus.Queued or UploadFileStatus.Uploading ||
        ((IUploadWorkItem)file).IsAttemptActive;

    // Removes every reference from a file that left the list to the control.
    private void Disown(UploadFile file)
    {
        if (ReferenceEquals(file.Owner, this))
        {
            file.PropertyChanged -= HandleFilePropertyChanged;
        }

        file.Owner = null;
    }

    // Lets a settled file stop referring to the control while it stays in the list, when the control holds its files
    // loosely. A file that had a source is kept out of other controls by the sourced table; a restored file keeps a
    // weak owner for that.
    private void LoosenOwnership(UploadFile file)
    {
        Disown(file);
        if (!s_sourcedFiles.TryGetValue(file, out _))
        {
            file.Owner = _weakSelf;
        }
    }

    private static bool IsOwnedElsewhere(UploadFile file) =>
        file.Owner switch
        {
            null => false,
            WeakReference<Upload> weakOwner => weakOwner.TryGetTarget(out _),
            _ => true
        };

    private void RaiseListChanged(IReadOnlyList<UploadFile> removed, ref HandlerErrors errors)
    {
        foreach (var file in removed)
        {
            errors.Run(() => FileRemoved?.Invoke(this, new UploadFileEventArgs(file)));
        }

        errors.Run(() => NotifyFormValueChanged(Files));
        errors.Run(NotifyCommandsCanExecuteChanged);
    }

    private void HandleFilePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is not UploadFile file)
        {
            return;
        }

        if (e.Property == UploadFile.StatusProperty)
        {
            HandleFileStatusChanged(file, e.GetOldValue<UploadFileStatus>(), e.GetNewValue<UploadFileStatus>());
        }
        else if (e.Property == UploadFile.CanUploadProperty)
        {
            _uploadCommand.NotifyCanExecuteChanged();

            // A canceled attempt of a control that was never attached has exited: its file can be uploaded again and
            // nothing keeps it in flight any longer. While the attempt runs CanUpload stays false, and every other
            // change to true comes with a status the file is still in flight in or the status handler sees.
            if (_holdsFilesLoosely && !_isDetached && file.CanUpload && !IsInFlight(file))
            {
                LoosenOwnership(file);
            }
        }
    }

    // The resource work comes first and runs no handler of the application, so a throwing handler cannot skip it.
    private void HandleFileStatusChanged(UploadFile file, UploadFileStatus oldStatus, UploadFileStatus newStatus)
    {
        var errors = new HandlerErrors();
        if (newStatus == UploadFileStatus.Succeeded)
        {
            ScheduleSuccessAutoRemove(file);
        }
        else if (oldStatus == UploadFileStatus.Succeeded)
        {
            CancelSuccessAutoRemove(file);
        }

        if (_isDetached)
        {
            ReleaseWhileDetached(file, ref errors);
        }
        else if (_holdsFilesLoosely && !IsInFlight(file))
        {
            LoosenOwnership(file);
        }

        errors.Run(UpdateIsUploading);
        errors.Run(_uploadCommand.NotifyCanExecuteChanged);
        var change = new UploadFileStatusChangedEventArgs(file, oldStatus, newStatus);
        if (_deferredStatusChanges is { } deferred)
        {
            deferred.Add(change);
        }
        else
        {
            RaiseStatusChanges([change], ref errors);
        }

        // Rethrowing here would stop the other subscribers of the file, such as its list item, from hearing of the
        // change; the errors go to the dispatcher instead.
        errors.Report(Dispatcher);
    }

    private void RaiseStatusChanges(IReadOnlyList<UploadFileStatusChangedEventArgs> changes, ref HandlerErrors errors)
    {
        var formValueChanged = false;
        foreach (var change in changes)
        {
            errors.Run(() => FileStatusChanged?.Invoke(this, change));
            formValueChanged |= change.NewStatus == UploadFileStatus.Succeeded ||
                                change.OldStatus == UploadFileStatus.Succeeded;
        }

        if (formValueChanged)
        {
            errors.Run(() => NotifyFormValueChanged(Files));
        }
    }

    private void HandleSchedulerHasWorkChanged() => UpdateIsUploading();

    private void UpdateIsUploading() => IsUploading = _scheduler.HasWork;

    private async Task<IReadOnlyList<UploadAttemptResult>> UploadReadyFilesAsync(
        UploadFile[] files,
        CancellationToken cancellationToken)
    {
        if (files.Length == 0)
        {
            return Array.Empty<UploadAttemptResult>();
        }

        var attempts = new Task<UploadAttemptResult>[files.Length];
        for (var i = 0; i < files.Length; i++)
        {
            attempts[i] = StartUploadAsync(files[i], allowRetry: false, cancellationToken);
        }

        return Array.AsReadOnly(await Task.WhenAll(attempts).ConfigureAwait(false));
    }

    private async Task<UploadAttemptResult> StartUploadAsync(
        UploadFile file,
        bool allowRetry,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (GetNotStartedReason(file, allowRetry) is { } reason)
        {
            return new UploadAttemptResult(file, UploadAttemptOutcome.NotStarted(reason));
        }

        var completion = Enqueue(file);
        try
        {
            var outcome = await completion.WaitAsync(cancellationToken).ConfigureAwait(false);
            return new UploadAttemptResult(file, outcome);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // A retry can already own the same file when the dispatcher runs this callback. Match the exact
            // queue entry and leave its transport to release the slot when it exits.
            await InvokeOnUiThreadAsync(() => ObserveInBackground(_scheduler.CancelAsync(file, completion)))
                .ConfigureAwait(false);
            throw;
        }
    }

    private bool IsInList(UploadFile file) => _fileSet.Contains(file);

    // The set changes before the list, so that a handler of the list notification, which may call back into the
    // control, already sees the new membership. None of these throws: the only subscriber of the list is the read-only
    // view, which calls every handler of the application on its own and sends its exceptions to the dispatcher.
    private void AddToList(IReadOnlyList<UploadFile> files)
    {
        _fileSet.UnionWith(files);
        _files.AddRange(files);
    }

    private void RemoveFromList(int index)
    {
        _fileSet.Remove(_files[index]);
        _files.RemoveAt(index);
    }

    private void ClearList()
    {
        _fileSet.Clear();
        _files.Clear();
    }

    private bool CanStartUpload(UploadFile file) => GetNotStartedReason(file, allowRetry: true) is null;

    private UploadNotStartedReason? GetNotStartedReason(UploadFile file, bool allowRetry)
    {
        if (!IsInList(file))
        {
            return UploadNotStartedReason.NotInList;
        }
        if (_isDetached)
        {
            return UploadNotStartedReason.Detached;
        }
        if (_scheduler.GetNotStartedReason(file) is { } reason)
        {
            return reason;
        }
        return allowRetry || file.Status == UploadFileStatus.Ready ? null : UploadNotStartedReason.InvalidStatus;
    }

    private void RaisePreviewRequested(UploadFile file)
    {
        var args = new UploadFileRequestEventArgs(file);
        _previewRequested?.Invoke(this, args);
        if (!args.Handled)
        {
            OpenBuiltInPreview(file);
        }
    }

    // Opens the built-in preview of an image file, unless the file left the list in a handler or the control has no top
    // level. A preview that is already open shows the new image instead and comes to the front. The previewer holds the
    // one image as its items while the dialog is open; a failed open releases them at once. The previewer closes its
    // own dialog when it is detached, and DialogClosed releases the items then.
    private void OpenBuiltInPreview(UploadFile file)
    {
        if (_imagePreviewer is not { } previewer ||
            _isDetached ||
            TopLevel.GetTopLevel(this) is null ||
            !file.IsImage ||
            !IsInList(file) ||
            UploadThumbnail.ToImageSource(file.PreviewUri) is not { } source)
        {
            return;
        }

        var items = new[] { new ImagePreviewItem(source) { Title = file.Name } };
        if (previewer.IsOpen)
        {
            previewer.ItemsSource = items;
            previewer.SetCurrentValue(AbstractImagePreviewer.CurrentIndexProperty, 0);
            foreach (var root in previewer.GetCrossRoots())
            {
                if (root is Avalonia.Controls.Window window)
                {
                    window.Activate();
                }
            }

            return;
        }

        previewer.ItemsSource = items;
        try
        {
            previewer.OpenDialog();
        }
        finally
        {
            if (!previewer.IsOpen)
            {
                previewer.ClearValue(AbstractImagePreviewer.ItemsSourceProperty);
            }
        }
    }

    private void HandleImagePreviewerDialogClosed(object? sender, EventArgs e)
    {
        if (sender is ImagePreviewer previewer)
        {
            previewer.ClearValue(AbstractImagePreviewer.ItemsSourceProperty);
        }
    }

    private void RaiseDownloadRequested(UploadFile file) =>
        DownloadRequested?.Invoke(this, new UploadFileRequestEventArgs(file));

    // Only membership affects all four commands. A change of a file's status or upload capability, of the transport or
    // of the attachment affects only the upload command, which notifies on its own.
    private void NotifyCommandsCanExecuteChanged()
    {
        _uploadCommand.NotifyCanExecuteChanged();
        _removeCommand.NotifyCanExecuteChanged();
        _previewCommand.NotifyCanExecuteChanged();
        _downloadCommand.NotifyCanExecuteChanged();
    }

    private bool IsImageFile(UploadFileInfo file)
    {
        if (ImageFilePredicate is { } predicate)
        {
            return predicate(file);
        }

        return file.ContentType?.StartsWith("image/", StringComparison.OrdinalIgnoreCase) == true ||
               UploadFile.IsImageByName(file.Name);
    }

    private static Task WhenAllExited(List<Task> exits)
    {
        return exits.Count switch
        {
            0 => Task.CompletedTask,
            1 => exits[0],
            _ => Task.WhenAll(exits)
        };
    }

    private static string GetLocalizedText(UploadLangResourceKind resourceKind, string fallback)
    {
        var localizer = Application.Current is { } application
            ? global::AtomUI.ApplicationExtensions.GetLocalizer(application)
            : null;
        var text = localizer?.Get(resourceKind);
        return string.IsNullOrEmpty(text) ? fallback : text;
    }

    // Watches a task of the upload that nobody awaits, so that a failure is written to the debug output instead of
    // going unobserved; a cancellation is an expected outcome. The optional callback runs once the task has ended,
    // whatever its outcome, on the thread that ended it.
    internal static void ObserveInBackground(Task task, Action? ended = null)
    {
        if (task.IsCompletedSuccessfully && ended is null)
        {
            return;
        }

        task.ContinueWith(
            static (completed, state) =>
            {
                if (completed.IsFaulted)
                {
                    Debug.WriteLine($"Upload background operation failed: {completed.Exception?.GetBaseException()}");
                }

                ((Action?)state)?.Invoke();
            },
            ended,
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
    }

    // Collects the exceptions of application handlers, so that every step of an operation runs before they are
    // reported.
    private struct HandlerErrors
    {
        private List<Exception>? _exceptions;

        public void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                (_exceptions ??= []).Add(ex);
            }
        }

        // Rethrows each exception on the dispatcher, where it becomes an unhandled exception of the UI thread, after
        // the control finished its own bookkeeping.
        public readonly void Report(Dispatcher dispatcher)
        {
            if (_exceptions is null)
            {
                return;
            }

            foreach (var exception in _exceptions)
            {
                var info = ExceptionDispatchInfo.Capture(exception);
                dispatcher.Post(info.Throw);
            }
        }
    }

    // The read-only view of the file list that Files returns. It forwards the change notifications of the list, so
    // an ItemsControl can show it, and refuses every change. Each subscriber is called on its own: one that throws
    // cannot keep the others, such as the list view, from hearing of a change; its exception goes to the dispatcher.
    // Changes that subscribers make while a notification is delivered are not delivered one by one, because a
    // subscriber that rereads the list, such as an ItemsControl on a reset, would already see the later state. After
    // the current notification has reached every subscriber, they are folded into one reset.
    private sealed class ReadOnlyUploadFileList : IReadOnlyList<UploadFile>, IList, INotifyCollectionChanged
    {
        private readonly AvaloniaList<UploadFile> _inner;
        private readonly Dispatcher _dispatcher;
        private static readonly NotifyCollectionChangedEventArgs s_reset = new(NotifyCollectionChangedAction.Reset);
        private bool _isDelivering;
        private bool _hasNestedChange;

        public ReadOnlyUploadFileList(AvaloniaList<UploadFile> inner, Dispatcher dispatcher)
        {
            _inner                  =  inner;
            _dispatcher             =  dispatcher;
            inner.CollectionChanged += HandleInnerCollectionChanged;
        }

        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        private void HandleInnerCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (_isDelivering)
            {
                _hasNestedChange = true;
                return;
            }

            _isDelivering = true;
            var errors = new HandlerErrors();
            try
            {
                var next = e;
                while (true)
                {
                    _hasNestedChange = false;
                    if (CollectionChanged is { } handlers)
                    {
                        foreach (var handler in handlers.GetInvocationList())
                        {
                            errors.Run(() => ((NotifyCollectionChangedEventHandler)handler)(this, next));
                        }
                    }

                    if (!_hasNestedChange)
                    {
                        break;
                    }

                    next = s_reset;
                }
            }
            finally
            {
                _isDelivering    = false;
                _hasNestedChange = false;
            }

            errors.Report(_dispatcher);
        }

        public UploadFile this[int index] => _inner[index];

        public int Count => _inner.Count;

        bool IList.IsFixedSize => false;

        bool IList.IsReadOnly => true;

        bool ICollection.IsSynchronized => false;

        object ICollection.SyncRoot => this;

        object? IList.this[int index]
        {
            get => _inner[index];
            set => throw ReadOnly();
        }

        public IEnumerator<UploadFile> GetEnumerator() => _inner.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        bool IList.Contains(object? value) => value is UploadFile file && _inner.Contains(file);

        int IList.IndexOf(object? value) => value is UploadFile file ? _inner.IndexOf(file) : -1;

        void ICollection.CopyTo(Array array, int index) => ((ICollection)_inner).CopyTo(array, index);

        int IList.Add(object? value) => throw ReadOnly();

        void IList.Clear() => throw ReadOnly();

        void IList.Insert(int index, object? value) => throw ReadOnly();

        void IList.Remove(object? value) => throw ReadOnly();

        void IList.RemoveAt(int index) => throw ReadOnly();

        private static NotSupportedException ReadOnly() =>
            new("The files of an upload control change only through the methods of the control.");
    }
}

# Upload Changelog

本文档记录 Upload 控件级设计、API、主题契约、Token 和实现结构的变化。它不替代仓库根目录 `CHANGELOG.md`，也不作为正式版本发布说明。

## 2026-12-23

- 上传队列区分目录同名文件，自定义传输可读取相对路径和源修改时间。路径不合规的目录或文件通过 `InvalidRelativePath` 单独报告。

## 2026-12-18

- `AddFilesAsync` 返回 `Task<UploadAdmissionResult>`。`BatchCompleted` 更名为 `AdmissionCompleted`，参数类型由 `UploadBatchCompletedEventArgs` 改为 `UploadAdmissionResult`。正常完成时，调用者与事件处理器拿到同一份准入结果。准入完成不必等待传输。
- 单文件 `UploadAsync` 返回 `Task<UploadAttemptResult>`。批量重载返回 `Task<IReadOnlyList<UploadAttemptResult>>`，按调用时的 `Ready` 文件顺序排列。检查 `Status` 和 `NotStartedReason` 再决定是否提交。失败响应读取本次 `Result`，即时重试不会覆盖原尝试的结果。
- `IsAutoUploadEnabled` 默认启用。重新启用或稍后设置传输服务只影响后续新增文件，已有 Ready 文件仍可用 `UploadAsync()` 手动上传。

## 2026-12-14

- Upload 的自动上传开关统一采用 `Is` 前缀。`AutoUpload` → `IsAutoUpload`。

## 2026-12-09

发布版本为 `6.3.5`，包含破坏性变更。

- Breaking Changes
  - API: Redesign Upload around a control-owned file list. `Upload.Files` becomes a read-only `IReadOnlyList<UploadFile>`; applications fill the list through `DefaultFiles`, the input methods or a form, and change it only through `UploadAsync`, `CancelAsync`, `RemoveAsync`, `ClearAsync` and the item commands. No forwarding type, alias or `[Obsolete]` member is kept; migrate with the table below.
  - API: Replace `UploadFileItem` with `UploadFile` (`AtomUI.Controls`). Its upload state is read-only; only `UserData` is writable. Display-only files from saved data are created with `UploadFile.Restore(...)`. The `TypeForwardedTo` of `UploadFileItem` in the Desktop assembly is removed.
  - API: Replace `IFileUploadTransport` and `FileUploadResult` with `IUploadTransport`, `UploadRequest`, `UploadProgress`, `UploadResult` and `UploadErrorKind`. Custom transports must take an `UploadRequest`, report progress in bytes and end within bounded time.
  - API: Merge the pre-scheduling interception into `AdmissionPolicy`. Rejections that should stay visible return `UploadAdmissionDecision.RejectInList(message)`.
  - API: Rename the batch types and event: drop `Input` from `UploadInputSource`, `UploadInputBatchStatus`, `UploadInputFailureReason`, `UploadInputBatchCompletedEventArgs` and `InputBatchCompleted`. `AcceptedFiles` now holds `UploadFile` entries.
  - Behavior: Leaving the visual tree no longer cancels queued or running uploads; it releases every other content source. A ready file becomes `Cancelled` with the localized `SourceReleased` message. The release runs at the next idle (`DispatcherPriority.Background`) and only if the control is still detached; a control re-attached by then, as when it moves to a zoom overlay or a docking panel, keeps everything, and until the check runs it works as attached.
  - Localization: Replace the `Pending` resource key of `UploadLangResourceKind` with `Ready` and `Queued`.
- API
  - Add `UploadAsync()`, `UploadAsync(UploadFile)` and `CancelAsync(UploadFile)` for manual upload, retry and per-file cancellation; `UploadAsync` completes when the files it queued reach a final status.
  - Add `DefaultFiles`, `MaxFileSize` with `UploadRejectionReason.FileTooLarge`, `ItemTemplate`, `ItemActions` (`UploadItemActions`), `IsListVisible`, `IsUploading`, `MaxConcurrentUploads` and `ImageFilePredicate`.
  - Add `UploadCommand`, `RemoveCommand`, `PreviewCommand`, `DownloadCommand` and the `FileStatusChanged`, `FileRemoved`, `PreviewRequested`, `DownloadRequested` events.
  - Add `UploadFileStatus.Ready`, `Queued` and `Rejected`, and `UploadFile.IsProgressIndeterminate`, `RemoteUrl`, `PreviewUri` and `CanUpload`.
  - Add the built-in `HttpUploadTransport` with `StallTimeout` (60 s) and `MaxResponseBodySize` (1 MiB).
  - Enforce single ownership: a file belongs to one control at a time, and a file that had a content source cannot join a control again after it left its list; restored files can.
- Behavior
  - Remove and clear change the list at once and release content sources after the transport call exits.
  - Notify the form when a file becomes or stops being succeeded, so required-field validation runs again after an upload succeeds.
  - Without a transport, files stay `Ready`; setting a transport or turning on `AutoUpload` later does not queue existing files.
  - Run the upload scheduler on the UI thread without locks and coalesce progress reports into one pending update.
  - Report exceptions of application handlers through the dispatcher after the control finished its own steps; `RemoveAsync`, `ClearAsync` and form writes never fault because of a handler.
  - Deliver `Files` change notifications to each subscriber separately and fold changes made during a notification into one `Reset`.
- Theme
  - Replace the per-list-type item, content and picture-shape controls with one `UploadListItem` container that maps the file status to `:ready`, `:queued`, `:uploading`, `:succeeded`, `:failed`, `:cancelled`, `:rejected` and `:image`, plus `:custom-content` for `ItemTemplate`.
  - Draw thumbnails with one internal `UploadThumbnail` and host the built-in image preview in one hidden `ImagePreviewer` template part.
  - Keep the `root`, `list` and `item` Semantic Parts and their routes; `list` is the same `UploadList` for every list type and `item` is always an `UploadListItem`.
  - Give PictureCard and PictureCircle their own root template: `UploadPictureWrapPanel` wraps the cards and places the trigger after the last card in the same flow, outside the panel children, so the trigger is never an item.
  - Add keyed item themes `UploadTextListItemTheme`, `UploadPictureListItemTheme`, `UploadPictureCardListItemTheme` and `UploadPictureCircleListItemTheme`; round every picture-wall part through the single `UploadThumbnailCornerRadiusConverter`.
  - `IsListVisible=false` hides the item containers in all four list types; the trigger stays visible, and the Text and Picture layouts leave no gap after the trigger.
  - Make Text rows and preview links focusable and show hover-only actions on `:focus-within`.
  - Show the localized `UploadFailed` text for a failed file without a message of its own.
  - Offer the preview action only for succeeded files that the built-in preview can open or when `PreviewRequested` has a handler; a second preview replaces the open image.
  - Keep the base Text row height: the row content and the action buttons take `RelativeLineHeight` × the item font size (as the old `UploadTextListItemHeader`), not `FontHeight`; Lyra, Mira and Sera default rows are 35 DIP again instead of 38.
  - Draw the keyboard focus outline around the grey Text row (`UploadItemFrame` is the template focus target), without the `TextListItemMargin` above it and with the row's corner radius.
  - Show a Text-list file name in the link color only when it is the preview link; other names use `ColorText`, failed and rejected names the error text color.
  - Draw failed, rejected and cancelled text (file names, the `Rejected` label and the inherited picture-wall text) in the text intent `ColorErrorText` instead of `ColorError`; borders and icons keep `ColorError`. In the Upload view the rules fit `ColorErrorText` once more, in lightness only, to the resting and the hovered Text row, so that error names read at 4.5:1 in both states.
  - Draw the Text-list preview link in `TextListLinkColor`, `TextListLinkHoverColor` and `TextListLinkActiveColor` instead of the shared link colors, which read below 4.5:1 on the row fill in 36 of 48 built-in variants.
  - Tint a hovered Text row with `TextListItemHoverBg`, one fill step stronger than the resting `ColorFillSecondary`, instead of `ControlItemBgHover`, which is lighter than the row fill or within a few levels of it in the light variants; the background transition is kept.
  - Draw the `Ready` and `Queued` labels in `ColorText` on the Text row fill and in `ColorTextSecondary` in the Picture list, replacing `ColorTextDescription`, so that they reach 4.5:1 in every built-in design language.
  - Break picture-wall status text only between words (internal `UploadStatusTextBlock`): it wraps to at most two lines, and a word wider than the card, or text that two lines cannot hold, shows on one line with an ellipsis ("Uploadin…", as before). Avalonia 12.2.1 `WrapWithOverflow` alone still breaks a trailing word inside the word.
  - Lay out the picture-wall file name, status text and progress bar in an internal `UploadPictureStackPanel` beside the content frame instead of inside its clip. In PictureCircle each of them takes the chord of the circle inside the frame border at its own height, less 2 DIP, so labels near the middle stay long ("report.docx", "Uploading...", "Waiting to / upload") and none reaches the border. The hover mask has its own clip frame: in PictureCircle it covers the whole circle inside the border, labels and bar included; the circle frame, the photo and the PictureCard layout and hover are unchanged.
  - Clip the PictureCard and PictureCircle photo once, by the content frame, as before; the thumbnail no longer adds a second rounded clip.
- Token
  - Keep all 13 Upload tokens; all of them are referenced by the new themes.
  - Add `TextListItemHoverBg`, `TextListLinkColor`, `TextListLinkHoverColor` and `TextListLinkActiveColor` (17 tokens). Every design language derives them in its `UploadTokenRule`: the hover fill is `ColorFill` in AntDesign and PrimeNG and `ColorText` at 10% over `ColorFillSecondary` in Shadcn; the link colors are `ColorLink`, `ColorLinkHover` and `ColorLinkActive` with the smallest lightness change that reaches 4.5:1 on both row fills.
- Docs
  - Rewrite `overview.md`, `implementation.md`, `semantic-part.md` and `token.md` for the redesigned control; update names and interfaces in `drag-drop-design.md`.

旧→新对照（文档对照不构成兼容层）：

| 删除或改名的公共成员 | 替代 |
| --- | --- |
| `UploadFileItem`（`AtomUI.Controls`，含 Desktop 程序集中的 `TypeForwardedTo`） | `UploadFile`（`AtomUI.Controls`）；只由控件创建，回填用 `UploadFile.Restore(...)` |
| `UploadFileItem.Id`、`Name`、`Size`（可写；`Size` 为 `long`） | `UploadFile.Id`、`Name`、`Size`（只读；`Size` 为 `long?`） |
| `UploadFileItem.Path` | `UploadFile.LocalPath`；预览地址用 `UploadFile.PreviewUri` |
| `UploadFileItem.Status`、`Progress`、`ErrorMessage`、`Result`（可写） | `UploadFile` 同名只读属性；`Result` 类型为 `UploadResult?` |
| `UploadFileItem.IsImageFile` | `UploadFile.IsImage` |
| `UploadFileItem.UserData` | `UploadFile.UserData`（唯一可写字段，每次尝试开始时随 `UploadRequest.UserData` 交给 transport） |
| `UploadFileItem.PendingText`、`Upload.PendingText` / `PendingTextProperty` | 删除；使用本地化文案 `Ready`、`Queued`，或 `ItemTemplate` |
| `FileUploadStatus`（`Pending`、`Uploading`、`Success`、`Failed`、`Cancelled`） | `UploadFileStatus`（`Ready`、`Queued`、`Uploading`、`Succeeded`、`Failed`、`Cancelled`、`Rejected`）；`Pending` 拆为 `Ready` 与 `Queued` |
| `FileUploadResult`（`SuccessResult`、`FailureResult`、`CancelledResult`、`Status`、`ErrorCode`、`UserFriendlyMessage`、`InternalErrorMessage`、`FileId`、`FileHash`、`FileSize`、`ElapsedTime`、`AverageSpeed`、`ResumableSessionId`、`BytesUploaded`、`Metadata`） | `UploadResult`（`Success(remoteUrl, payload)`、`Failure(kind, message, exception)`、`IsSuccess`、`RemoteUrl`、`Payload`、`ErrorKind`、`ErrorMessage`、`Exception`）；取消由 transport 抛出 `OperationCanceledException` 表达；其余字段删除 |
| `FileUploadErrorCode` | `UploadErrorKind`（`NetworkError`→`Network`、`ServerError`→`Server`、`ClientError`→`Client`、`FileError`→`File`、`Unknown`→`Unknown`）；`ValidationFailed` 由准入表达，`Cancelled` 由文件状态表达 |
| `IFileUploadTransport.UploadAsync(UploadFileInfo, object? context, IProgress<FileUploadProgress>?, CancellationToken)` | `IUploadTransport.UploadAsync(UploadRequest, IProgress<UploadProgress>, CancellationToken)` |
| `FileUploadProgress`（`BytesSent`、`TotalBytes`、`Percentage`） | `UploadProgress(long BytesSent, long? TotalBytes)` |
| `Upload.Files`（`IList<UploadFileItem>?`，双向可写 StyledProperty） | `Upload.Files`（`IReadOnlyList<UploadFile>`，只读 DirectProperty）；初始内容用 `DefaultFiles` |
| `Upload.UploadTransport`（`IFileUploadTransport?`） | `Upload.UploadTransport`（`IUploadTransport?`） |
| `Upload.ExtraContext` / `ExtraContextProperty` | 删除；上下文属于 transport 实例自身的配置，逐文件数据用 `UploadFile.UserData` |
| `Upload.MaxConcurrentTasks` / `MaxConcurrentTasksProperty` | `Upload.MaxConcurrentUploads` / `MaxConcurrentUploadsProperty` |
| `Upload.IsShowUploadList` / `IsShowUploadListProperty` | `Upload.IsListVisible` / `IsListVisibleProperty`（四种列表都只隐藏文件项，不隐藏触发入口） |
| `Upload.IsTaskRunning` / `IsTaskRunningProperty` | `Upload.IsUploading` / `IsUploadingProperty` |
| `Upload.IsImageFilePredicate` | `Upload.ImageFilePredicate` |
| `Upload.EnqueueFilesAsync(IEnumerable<UploadFileInfo>, CancellationToken)` | `Upload.AddFilesAsync(IEnumerable<UploadFileInfo>, CancellationToken)` |
| `Upload.RemoveFileAsync(Guid, CancellationToken)` | `Upload.RemoveAsync(UploadFile)` |
| `Upload.ResetAsync(CancellationToken)`、`Upload.Reset()` | `Upload.ClearAsync()` |
| `Upload.UploadTaskCreated` / `UploadTaskCreatedEventArgs` | `BatchCompleted` 的 `AcceptedFiles` |
| `Upload.UploadTaskAboutToScheduling` / `UploadTaskAboutToSchedulingEventArgs`、`UploadPredicateResult`（`Schedule`、`Cancel`、`CancelWithInTaskList`） | `AdmissionPolicy` 返回 `Accept()`、`Reject(...)` 或 `RejectInList(message)` |
| `Upload.UploadTaskProgress` / `UploadTaskProgressEventArgs` | 绑定 `UploadFile.Progress` 与 `IsProgressIndeterminate` |
| `Upload.UploadTaskCompleted`、`UploadTaskFailed`、`UploadTaskCancelled` 及其 EventArgs | `FileStatusChanged`（`NewStatus` 为 `Succeeded`、`Failed`、`Cancelled`），结果读 `UploadFile.Result` 与 `ErrorMessage` |
| `Upload.UploadTaskRemoved` / `UploadTaskRemovedEventArgs` | `FileRemoved` / `UploadFileEventArgs` |
| `Upload.InputBatchCompleted` / `UploadInputBatchCompletedEventArgs` | `Upload.BatchCompleted` / `UploadBatchCompletedEventArgs`；`AcceptedFiles` 类型由 `IReadOnlyList<UploadFileInfo>` 改为 `IReadOnlyList<UploadFile>` |
| `UploadInputSource` | `UploadSource` |
| `UploadInputBatchStatus` | `UploadBatchStatus` |
| `UploadInputFailureReason` | `UploadBatchFailureReason` |
| `UploadLangResourceKind.Pending` | `UploadLangResourceKind.Ready`、`UploadLangResourceKind.Queued` |

内部类型 `FileUploadScheduler`、`IFileUploadScheduler`、`FileUploadTask`、`UploadQueue`、`UploadImagePreviewer`、`UploadPictureShapeList`、`UploadAppendContentItem`、`AbstractUploadListItem`、`AbstractUploadPictureContent` 及各列表项与内容控件一并删除，由 `UploadScheduler`、`UploadList`、`UploadListItem`、`UploadThumbnail` 和模板中的 `ImagePreviewer` 替代；内部属性 `Upload.EffectivePictureItems` 一并删除。

## 2026-11-10

- Theme
  - Upload 列表、触发器与拖拽区域消费 Upload 的有效全局 Token；进度线厚度变更立即刷新。

## Unreleased

- Design
  - Define the cross-platform drag-and-drop contract in `drag-drop-design.md`.
  - Establish `UploadDropZone` as the sole DragDrop owner and `UploadDefaultDropArea` as a visual-only control.
  - Lock the existing DropZone/DropArea ControlTheme, layout, Token mapping and rendered result as compatibility invariants.
  - Define typed StorageItem/source ownership, validated transfers and full cleanup aggregation for every input batch.
- API
  - `UploadFileItem` 的 CLR 命名空间保留，由 Desktop 程序集转发到 `AtomUI.Controls`。
  - Publish the `root`, `list` and runtime-created `item` Semantic Part contract for `Upload`, including generated `UploadListStyle` and `UploadItemStyle` selectors.
  - Remove `Upload.IsOpenFileDialogOnClick`; click-to-select ownership moves to `UploadDropZone.IsOpenFileDialogOnClick` and `UploadDropZone.SourceKind`.
  - Remove `Upload.Accepts`; replace it with `Upload.AllowedFileTypes` based on `FilePickerFileType`.
  - Add `Upload.CountOverflowBehavior`, `Upload.AdmissionPolicy` and `Upload.InputBatchCompleted` for deterministic batch admission and diagnostics.
  - Add `UploadRejectionReason.MultipleSelectionNotAllowed` for excess top-level user input items.
  - Replace `IsCancelled` and synthetic batch rejection values with `UploadInputBatchStatus` and `UploadInputFailureReason`.
  - Remove raw exceptions from `UploadRejectedItem`, consolidate storage-read failures and distinguish policy rejection from policy execution failure.
  - Replace directly constructed `UploadAdmissionDecision` records with `Accept()` and `Reject(...)` factories.
  - Remove `UploadDefaultDropArea.FilesDropped`, `FilesDroppedEvent` and `UploadFilesDroppedEventArgs`; `UploadDropZone` is the only drag data entry.
  - Replace URI-only `UploadFileInfo` with immutable nullable metadata plus required `IUploadFileSource` stream access.
  - Add `UploadDropZone` directory policies, traversal limits and read-only drag/drop processing state.
  - Redesign Upload around `Files` as the single state owner.
  - Replace directory mode with composable `UploadTrigger.SourceKind`.
- Theme
  - Add static Semantic Part markers to both Upload list templates and runtime item markers to every `UploadList` container while excluding the picture append trigger.
  - Move list scrolling into `UploadList`.
  - Replace picture trigger fake task with append trigger content.
- Behavior
  - 四种列表支持在原文件项上重试传输失败。重试保留任务 ID、列表位置和原内容源。
  - Require explicit Copy/None negotiation, Drop-only data materialization and one shared picker/drop/programmatic input pipeline.
  - Run enumeration, metadata and admission inside one non-UI worker boundary per batch, then evaluate count capacity at the UI commit boundary.
  - Replace generic disposable ownership, boolean lifecycle switches and transfer callbacks with typed batch operations and named replacement paths.
  - Commit `ReplaceExisting` before asynchronously cancelling removed queue entries while retaining their sources until execution exits.
  - Define directory traversal, per-item rejection, cancellation and StorageItem lease ownership.
  - Serialize input batches so type admission, business policy and count overflow commits do not overlap.
  - Delay accepted source lease release until the corresponding upload execution exits for remove/reset, external collection changes, `Files` replacement, Form Set/Clear and detach paths.
  - Observe picker, DropZone and Upload lifecycle tasks through named cancellation/error handlers instead of `async void` or nested dispatcher async delegates.
  - Make scheduler cancellation wait for the transport execution task to finish before reporting completion.
  - Serialize scheduler maintenance operations and preserve pending/running task ownership when cancellation is requested during cleanup.
  - Continue cancellation and source lease release when collection, Form, batch-completion or task callbacks throw, then propagate the cleanup error.
  - Add configurable success auto-remove and pending text.
  - Unify file picker, directory picker and Drop top-level item counts under `Upload.IsMultipleEnabled`; keep directory expansion and explicit programmatic batches independent.
- Fix
  - 共享 `UploadFileItem`，Desktop 与 Mobile 使用同一任务状态模型和文件上传调度器。
  - 在普通列表与卡片列表间切换时释放旧触发器容器，同一个 `TriggerContent` 实例可以继续选择或接收拖入文件。
- Desktop 影响
  - Desktop 继续使用既有上传模板、调度和输入批次流程。
- Tests
  - Upload 定向回归覆盖原队列、租约和异常处理场景。
- Gallery
  - Add the Upload Semantic Part preview, generated Semantic Style example and root/list/item highlight coverage.
- Docs
  - Add `semantic-part.md` and synchronize the Upload overview and implementation documentation with the public Semantic Part contract.

## 2026-06-26

- Docs
  - Add LLMS metadata, semantic parts and export source mapping for `Upload`.
  - Align generated output paths with `controls/upload/index-cn.md` and `controls/upload/semantic-cn.md`.

## 2026-06-24

- Docs
  - Complete Upload desktop architecture and implementation docs with source-derived API groups, template parts, state flow and verification boundaries.
  - Establish Upload desktop architecture documentation under `docs/controls/desktop/data-entry/upload/overview.md`.
  - Add Upload implementation documentation covering source ownership, state flow, lifecycle, resources, AOT boundaries and maintenance invariants.
  - Add Upload control-level changelog.
  - Add Upload Token documentation covering UploadToken.

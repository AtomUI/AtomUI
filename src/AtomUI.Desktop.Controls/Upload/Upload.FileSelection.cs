using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

public partial class Upload
{
    internal IUploadStorageProviderAdapter? StorageProviderAdapter { get; set; }

    /// <summary>
    /// Opens the system file picker and feeds the picked files into the upload. The picker uses
    /// <see cref="AllowedFileTypes" /> as its filter and offers several files only when
    /// <see cref="IsMultipleEnabled" /> is <see langword="true" />. Nothing happens when the platform storage
    /// provider is missing or cannot open files.
    /// </summary>
    /// <param name="cancellationToken">
    /// Passed to the picker and to the processing of the picked files.
    /// </param>
    /// <exception cref="OperationCanceledException">
    /// The picker or the processing was canceled, or the control is or became detached from the visual tree; the
    /// input then ends as a canceled batch.
    /// </exception>
    /// <remarks>
    /// The task completes when the input pipeline has processed the picked files; it does not wait for the
    /// uploads to finish. Call it on the UI thread; the picked files are handed to the pipeline there.
    /// </remarks>
    public async Task SelectFilesAsync(CancellationToken cancellationToken = default)
    {
        VerifyAccess();
        if (_isDetached)
        {
            // Ends as a canceled batch, like any input while the control is detached.
            await ProcessStorageItemsAsync(UploadSource.FilePicker, [], UploadDirectoryDropMode.Reject, 0, 1)
                .ConfigureAwait(false);
            return;
        }

        var storageProvider = ResolveStorageProviderAdapter();
        if (storageProvider is null || !storageProvider.CanOpenFiles)
        {
            return;
        }

        var files = await storageProvider.OpenFilesAsync(new FilePickerOpenOptions
        {
            AllowMultiple = IsMultipleEnabled,
            FileTypeFilter = AllowedFileTypes
        }, cancellationToken).ConfigureAwait(true);

        await ProcessStorageItemsAsync(
            UploadSource.FilePicker,
            files.Cast<IStorageItem>().ToArray(),
            UploadDirectoryDropMode.Reject,
            0,
            10_000,
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Opens the system folder picker and feeds the files found directly inside the picked folders into the
    /// upload. The picker offers several folders only when <see cref="IsMultipleEnabled" /> is
    /// <see langword="true" />. Nested folders are not read, and at most 10,000 items are enumerated. Nothing
    /// happens when the platform storage provider is missing or cannot open folders.
    /// </summary>
    /// <param name="cancellationToken">
    /// Passed to the picker and to the processing of the picked folders.
    /// </param>
    /// <exception cref="OperationCanceledException">
    /// The picker or the processing was canceled, or the control is or became detached from the visual tree; the
    /// input then ends as a canceled batch.
    /// </exception>
    /// <remarks>
    /// The task completes when the input pipeline has processed the picked folders; it does not wait for the
    /// uploads to finish. Call it on the UI thread; the picked folders are handed to the pipeline there.
    /// </remarks>
    public async Task SelectDirectoriesAsync(CancellationToken cancellationToken = default)
    {
        VerifyAccess();
        if (_isDetached)
        {
            // Ends as a canceled batch, like any input while the control is detached.
            await ProcessStorageItemsAsync(
                UploadSource.DirectoryPicker,
                [],
                UploadDirectoryDropMode.TopLevelFiles,
                0,
                1).ConfigureAwait(false);
            return;
        }

        var storageProvider = ResolveStorageProviderAdapter();
        if (storageProvider is null || !storageProvider.CanOpenFolders)
        {
            return;
        }

        var folders = await storageProvider.OpenFoldersAsync(new FolderPickerOpenOptions
        {
            AllowMultiple = IsMultipleEnabled
        }, cancellationToken).ConfigureAwait(true);

        await ProcessStorageItemsAsync(
            UploadSource.DirectoryPicker,
            folders.Cast<IStorageItem>().ToArray(),
            UploadDirectoryDropMode.TopLevelFiles,
            0,
            10_000,
            cancellationToken).ConfigureAwait(false);
    }

    // Opens the picker that a click on an UploadTrigger or an UploadDropZone asks for, on the nearest Upload above the
    // clicked control, and marks the click handled. Nothing happens when no Upload is above it. The selection is not
    // awaited; a failure is written to the debug output.
    internal static void OpenPickerOnClick(Visual clicked, UploadSourceKind sourceKind, RoutedEventArgs e)
    {
        var owner = clicked.FindAncestorOfType<Upload>();
        if (owner is null)
        {
            return;
        }

        e.Handled = true;
        ObserveInBackground(sourceKind == UploadSourceKind.Directories
            ? owner.SelectDirectoriesAsync()
            : owner.SelectFilesAsync());
    }

    private IUploadStorageProviderAdapter? ResolveStorageProviderAdapter()
    {
        if (StorageProviderAdapter is not null)
        {
            return StorageProviderAdapter;
        }

        var topLevel = this.GetOwningTopLevel();
        return topLevel is null
            ? null
            : new AvaloniaUploadStorageProviderAdapter(topLevel.StorageProvider);
    }
}

using System.Diagnostics;
using Avalonia.Platform.Storage;

namespace AtomUI.Desktop.Controls;

internal interface IUploadStorageProviderAdapter
{
    bool CanOpenFiles { get; }
    bool CanOpenFolders { get; }

    Task<IReadOnlyList<IStorageFile>> OpenFilesAsync(
        FilePickerOpenOptions options,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<IStorageFolder>> OpenFoldersAsync(
        FolderPickerOpenOptions options,
        CancellationToken cancellationToken);
}

internal sealed class AvaloniaUploadStorageProviderAdapter : IUploadStorageProviderAdapter
{
    private readonly IStorageProvider _storageProvider;

    internal AvaloniaUploadStorageProviderAdapter(IStorageProvider storageProvider)
    {
        ArgumentNullException.ThrowIfNull(storageProvider);
        _storageProvider = storageProvider;
    }

    public bool CanOpenFiles => _storageProvider.CanOpen;
    public bool CanOpenFolders => _storageProvider.CanOpen;

    public async Task<IReadOnlyList<IStorageFile>> OpenFilesAsync(
        FilePickerOpenOptions options,
        CancellationToken cancellationToken)
    {
        return await WaitForPickerAsync(_storageProvider.OpenFilePickerAsync(options), cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<IStorageFolder>> OpenFoldersAsync(
        FolderPickerOpenOptions options,
        CancellationToken cancellationToken)
    {
        return await WaitForPickerAsync(_storageProvider.OpenFolderPickerAsync(options), cancellationToken)
            .ConfigureAwait(false);
    }

    // Waits for a picker until the token fires. A picker cannot be closed from here, so when the wait is canceled the
    // items it returns later have no taker; they are disposed as soon as they arrive, exactly once.
    private static async Task<IReadOnlyList<TItem>> WaitForPickerAsync<TItem>(
        Task<IReadOnlyList<TItem>> picker,
        CancellationToken cancellationToken)
        where TItem : IStorageItem
    {
        try
        {
            return await picker.WaitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _ = picker.ContinueWith(
                static completed =>
                {
                    if (!completed.IsCompletedSuccessfully)
                    {
                        _ = completed.Exception;
                        return;
                    }

                    foreach (var item in completed.Result)
                    {
                        try
                        {
                            item.Dispose();
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"Upload picker item release failed: {ex.Message}");
                        }
                    }
                },
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
            throw;
        }
    }
}

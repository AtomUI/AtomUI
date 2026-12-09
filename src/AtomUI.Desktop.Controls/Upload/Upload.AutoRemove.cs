using AtomUI.Controls;

namespace AtomUI.Desktop.Controls;

public partial class Upload
{
    // Starts the removal delay of a file that has just succeeded. The delay source lives in the dictionary until the
    // delay ends, the file stops being succeeded or leaves the list; whoever takes it out of the dictionary disposes it.
    private void ScheduleSuccessAutoRemove(UploadFile file)
    {
        if (SuccessAutoRemoveDelay is not { } delay)
        {
            return;
        }

        CancelSuccessAutoRemove(file);
        var cancellation = new CancellationTokenSource();
        _successAutoRemoveDelays[file] = cancellation;
        ObserveInBackground(RunSuccessAutoRemoveAsync(file, delay, cancellation));
    }

    private async Task RunSuccessAutoRemoveAsync(UploadFile file, TimeSpan delay, CancellationTokenSource cancellation)
    {
        try
        {
            await Task.Delay(delay, cancellation.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        Dispatcher.Post(() => CompleteSuccessAutoRemove(file, cancellation));
    }

    private void CompleteSuccessAutoRemove(UploadFile file, CancellationTokenSource cancellation)
    {
        if (!_successAutoRemoveDelays.TryGetValue(file, out var current) || !ReferenceEquals(current, cancellation))
        {
            // The delay was canceled or replaced after it had ended.
            return;
        }

        _successAutoRemoveDelays.Remove(file);
        cancellation.Dispose();
        if (file.Status == UploadFileStatus.Succeeded)
        {
            ObserveInBackground(RemoveFiles([file]));
        }
    }

    private void CancelSuccessAutoRemove(UploadFile file)
    {
        if (!_successAutoRemoveDelays.Remove(file, out var cancellation))
        {
            return;
        }

        cancellation.Cancel();
        cancellation.Dispose();
    }
}

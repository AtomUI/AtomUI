# `AtomUI.Desktop.Controls.dll` · API · Upload – WindowNotificationManager

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Desktop.Controls.Upload`

```diff
- public static readonly Avalonia.StyledProperty<bool> AutoUploadProperty
+ public static readonly Avalonia.StyledProperty<bool> IsAutoUploadEnabledProperty
- public bool AutoUpload { get; set; }
+ public bool IsAutoUploadEnabled { get; set; }
+ public event System.EventHandler<AtomUI.Desktop.Controls.UploadAdmissionResult>? AdmissionCompleted
- public event System.EventHandler<AtomUI.Desktop.Controls.UploadBatchCompletedEventArgs>? BatchCompleted
- public System.Threading.Tasks.Task AddFilesAsync(System.Collections.Generic.IEnumerable<AtomUI.Controls.UploadFileInfo> files, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ public System.Threading.Tasks.Task<AtomUI.Desktop.Controls.UploadAdmissionResult> AddFilesAsync(System.Collections.Generic.IEnumerable<AtomUI.Controls.UploadFileInfo> files, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.Upload.<SelectDirectoriesAsync>d__218))] public System.Threading.Tasks.Task SelectDirectoriesAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.Upload.<SelectDirectoriesAsync>d__219))] public System.Threading.Tasks.Task SelectDirectoriesAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
- [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.Upload.<SelectFilesAsync>d__217))] public System.Threading.Tasks.Task SelectFilesAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ [System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(AtomUI.Desktop.Controls.Upload.<SelectFilesAsync>d__218))] public System.Threading.Tasks.Task SelectFilesAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
- public System.Threading.Tasks.Task UploadAsync(AtomUI.Controls.UploadFile file, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ public System.Threading.Tasks.Task<AtomUI.Controls.UploadAttemptResult> UploadAsync(AtomUI.Controls.UploadFile file, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
- public System.Threading.Tasks.Task UploadAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
+ public System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<AtomUI.Controls.UploadAttemptResult>> UploadAsync(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
```

## `AtomUI.Desktop.Controls.UploadAdmissionResult`

```diff
+ public sealed class AtomUI.Desktop.Controls.UploadAdmissionResult : System.EventArgs
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Controls.UploadFile> AcceptedFiles { get; }
+ public System.Guid BatchId { get; }
+ public AtomUI.Desktop.Controls.UploadBatchFailureReason? FailureReason { get; }
+ public System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.UploadRejectedItem> RejectedItems { get; }
+ public AtomUI.Desktop.Controls.UploadSource Source { get; }
+ public AtomUI.Desktop.Controls.UploadBatchStatus Status { get; }
```

## `AtomUI.Desktop.Controls.UploadBatchCompletedEventArgs`

```diff
- public sealed class AtomUI.Desktop.Controls.UploadBatchCompletedEventArgs : System.EventArgs
- public System.Collections.Generic.IReadOnlyList<AtomUI.Controls.UploadFile> AcceptedFiles { get; }
- public System.Guid BatchId { get; }
- public AtomUI.Desktop.Controls.UploadBatchFailureReason? FailureReason { get; }
- public System.Collections.Generic.IReadOnlyList<AtomUI.Desktop.Controls.UploadRejectedItem> RejectedItems { get; }
- public AtomUI.Desktop.Controls.UploadSource Source { get; }
- public AtomUI.Desktop.Controls.UploadBatchStatus Status { get; }
```

## `AtomUI.Desktop.Controls.Window`

```diff
- public object? ContentFrameLayerTemplate { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? ContentFrameLayerTemplate { get; set; }
- public object? TitleBarFrameLayerTemplate { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? TitleBarFrameLayerTemplate { get; set; }
- public object? WindowFrameLayerTemplate { get; set; }
+ public Avalonia.Controls.Templates.IDataTemplate? WindowFrameLayerTemplate { get; set; }
+ protected override void OnResized(Avalonia.Controls.WindowResizedEventArgs e)
- protected override void OnSizeChanged(Avalonia.Controls.SizeChangedEventArgs e)
```

## `AtomUI.Desktop.Controls.WindowMessageManager`

```diff
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.FeedbackHoverPauseMode> HoverPauseModeProperty
- public static readonly Avalonia.StyledProperty<bool> IsPauseOnHoverProperty
+ public AtomUI.Desktop.Controls.FeedbackHoverPauseMode HoverPauseMode { get; set; }
- public bool IsPauseOnHover { get; set; }
+ public void Close(AtomUI.Desktop.Controls.IMessage message)
```

## `AtomUI.Desktop.Controls.WindowNotificationManager`

```diff
+ public static readonly Avalonia.StyledProperty<AtomUI.Desktop.Controls.FeedbackHoverPauseMode> HoverPauseModeProperty
- public static readonly Avalonia.StyledProperty<bool> IsPauseOnHoverProperty
+ public AtomUI.Desktop.Controls.FeedbackHoverPauseMode HoverPauseMode { get; set; }
- public bool IsPauseOnHover { get; set; }
+ public void Close(AtomUI.Desktop.Controls.INotification notification)
```

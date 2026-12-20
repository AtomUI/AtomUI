# `AtomUI.Controls.Shared.dll` · API

[API index · 变更索引](overview.md)

`-` 6.3.5 · `+` 6.4.0-preview.1 · `net8.0` · `net10.0` · `net11.0`

## `AtomUI.Controls.Data.AbstractListGroupDescription`

```diff
- public AbstractListGroupDescription()
+ protected AbstractListGroupDescription()
```

## `AtomUI.Controls.AsyncLoad.AsyncLoadOutcome<TResult>`

```diff
- public System.Exception? Error { get; init; }
+ public System.Exception? Error { get; }
- public bool IsFaulted { get; }
+ [System.Diagnostics.CodeAnalysis.MemberNotNullWhenAttribute(true, "Error")] [get: System.Diagnostics.CodeAnalysis.MemberNotNullWhenAttribute(true, "Error")] public bool IsFaulted { get; }
- public bool IsSuccess { get; }
+ [System.Diagnostics.CodeAnalysis.MemberNotNullWhenAttribute(true, "Result")] [get: System.Diagnostics.CodeAnalysis.MemberNotNullWhenAttribute(true, "Result")] public bool IsSuccess { get; }
- public TResult? Result { get; init; }
+ public TResult? Result { get; }
- public AtomUI.Controls.AsyncLoad.AsyncLoadStatus Status { get; init; }
+ public AtomUI.Controls.AsyncLoad.AsyncLoadStatus Status { get; }
- public AsyncLoadOutcome()
```

## `AtomUI.Controls.Data.DataMemberAccessorDescriptor<TData>`

```diff
- public sealed class AtomUI.Controls.Data.DataMemberAccessorDescriptor<TData> : AtomUI.Controls.Data.IDataMemberAccessorDescriptor, AtomUI.Controls.Data.IDataMemberAccessorDescriptorMetadataProvider
+ public sealed class AtomUI.Controls.Data.DataMemberAccessorDescriptor<TData> : AtomUI.Controls.Data.IDataMemberAccessorCollectionMatcher, AtomUI.Controls.Data.IDataMemberAccessorDescriptor, AtomUI.Controls.Data.IDataMemberAccessorDescriptorMetadataProvider
```

## `AtomUI.Desktop.Controls.DateTimeRange`

```diff
+ public sealed record AtomUI.Desktop.Controls.DateTimeRange : System.IEquatable<AtomUI.Desktop.Controls.DateTimeRange>
+ public System.DateTime? End { get; init; }
+ public System.DateTime? Start { get; init; }
+ public DateTimeRange(System.DateTime? Start, System.DateTime? End)
+ public void Deconstruct(out System.DateTime? Start, out System.DateTime? End)
+ public bool Equals(AtomUI.Desktop.Controls.DateTimeRange? other)
+ public override bool Equals(object? obj)
+ public override int GetHashCode()
+ public override string ToString()
+ public static bool operator ==(AtomUI.Desktop.Controls.DateTimeRange? left, AtomUI.Desktop.Controls.DateTimeRange? right)
+ public static bool operator !=(AtomUI.Desktop.Controls.DateTimeRange? left, AtomUI.Desktop.Controls.DateTimeRange? right)
+ public AtomUI.Desktop.Controls.DateTimeRange <Clone>$()
```

## `AtomUI.Desktop.Controls.DateViewerRange`

```diff
- public sealed record AtomUI.Desktop.Controls.DateViewerRange : System.IEquatable<AtomUI.Desktop.Controls.DateViewerRange>
- public System.DateTime? End { get; init; }
- public System.DateTime? Start { get; init; }
- public DateViewerRange(System.DateTime? Start, System.DateTime? End)
- public void Deconstruct(out System.DateTime? Start, out System.DateTime? End)
- public bool Equals(AtomUI.Desktop.Controls.DateViewerRange? other)
- public override bool Equals(object? obj)
- public override int GetHashCode()
- public override string ToString()
- public static bool operator ==(AtomUI.Desktop.Controls.DateViewerRange? left, AtomUI.Desktop.Controls.DateViewerRange? right)
- public static bool operator !=(AtomUI.Desktop.Controls.DateViewerRange? left, AtomUI.Desktop.Controls.DateViewerRange? right)
- public AtomUI.Desktop.Controls.DateViewerRange <Clone>$()
```

## `AtomUI.Controls.EntityKey`

```diff
+ public bool Equals(string? other)
- public static bool operator ==(AtomUI.Controls.EntityKey left, string right)
+ public static bool operator ==(AtomUI.Controls.EntityKey left, string? right)
+ public static bool operator ==(string? left, AtomUI.Controls.EntityKey right)
+ public static implicit operator AtomUI.Controls.EntityKey?(string? value)
- public static bool operator !=(AtomUI.Controls.EntityKey left, string right)
+ public static bool operator !=(AtomUI.Controls.EntityKey left, string? right)
+ public static bool operator !=(string? left, AtomUI.Controls.EntityKey right)
```

## `AtomUI.Controls.IInputAffixes`

```diff
+ public interface AtomUI.Controls.IInputAffixes
+ object? InnerLeftContent { get; set; }
+ Avalonia.Controls.Templates.IDataTemplate? InnerLeftContentTemplate { get; set; }
+ object? InnerRightContent { get; set; }
+ Avalonia.Controls.Templates.IDataTemplate? InnerRightContentTemplate { get; set; }
```

## `AtomUI.Controls.IInteractionEffectAwareControl`

```diff
- bool IsInteractionEffectEnabled { get; }
+ bool IsVisualFeedbackEnabled { get; }
```

## `AtomUI.Controls.ImagePreviewItem`

```diff
+ public sealed record AtomUI.Controls.ImagePreviewItem : System.IEquatable<AtomUI.Controls.ImagePreviewItem>
+ public AtomUI.Controls.ImageSource? FallbackSource { get; init; }
+ public AtomUI.Controls.ImageRequestOptions? RequestOptions { get; init; }
+ public AtomUI.Controls.ImageSource Source { get; init; }
+ public object? Tag { get; init; }
+ public AtomUI.Controls.ImageSource? ThumbnailSource { get; init; }
+ public string? Title { get; init; }
+ public ImagePreviewItem(AtomUI.Controls.ImageSource source)
+ public bool Equals(AtomUI.Controls.ImagePreviewItem? other)
+ public override bool Equals(object? obj)
+ public override int GetHashCode()
+ public override string ToString()
+ public static bool operator ==(AtomUI.Controls.ImagePreviewItem? left, AtomUI.Controls.ImagePreviewItem? right)
+ public static bool operator !=(AtomUI.Controls.ImagePreviewItem? left, AtomUI.Controls.ImagePreviewItem? right)
+ public AtomUI.Controls.ImagePreviewItem <Clone>$()
```

## `AtomUI.Controls.ImageSwitchMode`

```diff
+ public enum AtomUI.Controls.ImageSwitchMode : int
+ Immediate = 0
+ WaitForLoaded = 1
+ public ImageSwitchMode()
```

## `AtomUI.Controls.InteractionEffectAwareControlProperty`

```diff
- public static readonly Avalonia.StyledProperty<bool> IsInteractionEffectEnabledProperty
- public const string IsInteractionEffectEnabledPropertyName = "IsInteractionEffectEnabled"
+ public static readonly Avalonia.StyledProperty<bool> IsVisualFeedbackEnabledProperty
+ public const string IsVisualFeedbackEnabledPropertyName = "IsVisualFeedbackEnabled"
```

## `AtomUI.Controls.Data.ListCollectionViewExtensions`

```diff
+ public static class AtomUI.Controls.Data.ListCollectionViewExtensions
+ public static AtomUI.Controls.Data.IListCollectionView CreateListCollectionView(this System.Collections.IEnumerable source, AtomUI.Controls.Data.IDataMemberAccessorDescriptor descriptor)
+ public static AtomUI.Controls.Data.IListCollectionView CreateListCollectionView<TItem>(this System.Collections.IEnumerable source, System.Func<TItem>? newItemFactory = null)
```

## `AtomUI.Controls.MediaBreakGridLength`

```diff
+ public Avalonia.Controls.GridLength ExtraExtraExtraLarge { get; init; }
+ public MediaBreakGridLength(Avalonia.Controls.GridLength extraSmall, Avalonia.Controls.GridLength small, Avalonia.Controls.GridLength medium, Avalonia.Controls.GridLength large, Avalonia.Controls.GridLength extraLarge, Avalonia.Controls.GridLength extraExtraLarge, Avalonia.Controls.GridLength extraExtraExtraLarge)
```

## `AtomUI.Controls.Utils.StringAbstractContainsFilter`

```diff
- public StringAbstractContainsFilter(AtomUI.Controls.Utils.ValueFilterMode mode)
+ protected StringAbstractContainsFilter(AtomUI.Controls.Utils.ValueFilterMode mode)
```

## `AtomUI.Controls.UploadAttemptResult`

```diff
+ public sealed class AtomUI.Controls.UploadAttemptResult
+ public AtomUI.Controls.UploadFile File { get; }
+ public AtomUI.Controls.UploadNotStartedReason? NotStartedReason { get; }
+ public AtomUI.Controls.UploadResult? Result { get; }
+ public AtomUI.Controls.UploadAttemptStatus Status { get; }
```

## `AtomUI.Controls.UploadAttemptStatus`

```diff
+ public enum AtomUI.Controls.UploadAttemptStatus : int
+ Cancelled = 3
+ Failed = 2
+ NotStarted = 0
+ Succeeded = 1
+ public UploadAttemptStatus()
```

## `AtomUI.Controls.UploadNotStartedReason`

```diff
+ public enum AtomUI.Controls.UploadNotStartedReason : int
+ AlreadyInProgress = 3
+ Detached = 1
+ InvalidStatus = 4
+ MissingSource = 5
+ MissingTransport = 2
+ NotInList = 0
+ public UploadNotStartedReason()
```

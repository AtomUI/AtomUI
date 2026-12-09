namespace AtomUI.Desktop.Controls;

/// <summary>
/// The pseudo-classes an upload list item sets from the status of its file, for an image file, and while it shows a
/// custom item template instead of the default content.
/// </summary>
internal static class UploadListItemPseudoClass
{
    internal const string Ready = ":ready";
    internal const string Queued = ":queued";
    internal const string Uploading = ":uploading";
    internal const string Succeeded = ":succeeded";
    internal const string Failed = ":failed";
    internal const string Cancelled = ":cancelled";
    internal const string Rejected = ":rejected";
    internal const string Image = ":image";
    internal const string CustomContent = ":custom-content";
}

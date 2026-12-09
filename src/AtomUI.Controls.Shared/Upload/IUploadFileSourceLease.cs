namespace AtomUI.Controls;

/// <summary>
/// An upload file source that its users hold as a lease and release by disposing it;
/// <c>UploadStorageFileSource</c> in AtomUI.Desktop.Controls implements it.
/// </summary>
/// <remarks>
/// The interface adds no member to <see cref="IDisposable.Dispose" />: disposing the lease releases the source it
/// belongs to. An input batch owns the lease until it creates an <see cref="UploadFile" /> for the file; from then on
/// the file owns it and disposes it once through <see cref="UploadFile.ReleaseSource" />.
/// </remarks>
internal interface IUploadFileSourceLease : IDisposable
{
}

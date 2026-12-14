namespace AtomUI.Controls;

/// <summary>
/// Supplies the box whose layout, border and content surface define the popup geometry.
/// </summary>
internal interface IArrowAwareShadowMaskInfoProvider
{
    /// <summary>
    /// Returns the current box, or <see langword="null" /> before its template part is ready or when the
    /// template omits the part. Hosts use the full shadow without an arrow until a box becomes available.
    /// </summary>
    AbstractArrowDecoratedBox? GetArrowDecoratedBox();
}

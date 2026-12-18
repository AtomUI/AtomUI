using System.Collections;

namespace AtomUI.Controls.Data;

/// <summary>
/// Creates independently configured collection views. The caller owns and disposes the returned view.
/// </summary>
public static class ListCollectionViewExtensions
{
    /// <summary>
    /// Creates a view with an explicit item type, including for an empty or non-generic collection.
    /// </summary>
    /// <typeparam name="TItem">
    /// The item type used for sorting and creating records.
    /// </typeparam>
    /// <param name="source">
    /// The original collection to display and edit.
    /// </param>
    /// <param name="newItemFactory">
    /// An optional factory for this view. It takes precedence over the factory registered for the item type.
    /// </param>
    /// <returns>
    /// A view that retains the source collection and its editing capabilities.
    /// </returns>
    public static IListCollectionView CreateListCollectionView<TItem>(
        this IEnumerable source,
        Func<TItem>? newItemFactory = null)
    {
        return new ListCollectionView(source, new DataMemberAccessorDescriptor<TItem>(newItemFactory, []));
    }

    /// <summary>
    /// Creates a view with a local item descriptor. Its factory and accessors do not affect other views.
    /// </summary>
    /// <param name="source">
    /// The original collection to display and edit.
    /// </param>
    /// <param name="descriptor">
    /// The item type, member accessors and optional factory for this view.
    /// </param>
    /// <returns>
    /// A view that retains the source collection and its editing capabilities.
    /// </returns>
    public static IListCollectionView CreateListCollectionView(
        this IEnumerable source,
        IDataMemberAccessorDescriptor descriptor)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return new ListCollectionView(source, descriptor);
    }
}

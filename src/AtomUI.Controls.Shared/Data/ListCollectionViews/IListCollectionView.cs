using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using Avalonia.Collections;

namespace AtomUI.Controls.Data;

/// <summary>
/// A view over a source collection that applies filtering, sorting, grouping and paging. It exposes the items that
/// pass <see cref="IListCollectionView.Filter" />, ordered by <see cref="SortDescriptions" />, and limits them to the page given by
/// <see cref="IPagedListCollectionView.PageIndex" /> when <see cref="IPagedListCollectionView.PageSize" /> is greater than zero. Indexes are relative to this view,
/// not to the source collection.
/// </summary>
/// <remarks>
/// <para>
/// While the view is grouped, <see cref="IListCollectionView.Count" />, <see cref="IndexOf" /> and enumeration address the leaf items
/// and the headers on the current page.
/// </para>
/// </remarks>
public interface IListCollectionView : IEnumerable, INotifyCollectionChanged, INotifyPropertyChanged, IDisposable,
                                       IEditableListCollectionView, IPagedListCollectionView
{
    /// <summary>
    /// Gets or sets the culture the view passes to group descriptions when it computes group keys.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// The assigned value is <see langword="null" />.
    /// </exception>
    /// <remarks>
    /// Changing the culture rebuilds group membership. Sort descriptions can specify their own culture.
    /// </remarks>
    CultureInfo Culture { get; set; }
    /// <summary>
    /// Returns whether the item is in the current view, that is, it passes the filter and lies on the current page.
    /// </summary>
    /// <param name="item">
    /// The item to find.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when the item is in the view; otherwise <see langword="false" />.
    /// </returns>
    bool Contains(object item);
    /// <summary>
    /// Gets the collection the view was created over, unaffected by the filter, the sort criteria or paging.
    /// </summary>
    IEnumerable SourceCollection { get; }
    /// <summary>
    /// Gets the effective filter or sets the custom predicate. Assigning null clears only the custom predicate.
    /// </summary>
    /// <exception cref="NotSupportedException">
    /// <see cref="CanFilter" /> is <see langword="false" />.
    /// </exception>
    /// <remarks>
    /// Assigning a value rebuilds the view.
    /// </remarks>
    Func<object, bool>? Filter { get; set; }
    /// <summary>
    /// Gets whether the view accepts a predicate through <see cref="IListCollectionView.Filter" />. When it returns
    /// <see langword="false" />, assigning <see cref="IListCollectionView.Filter" /> throws <see cref="NotSupportedException" />.
    /// </summary>
    bool CanFilter { get; }
    /// <summary>
    /// Gets whether the view applies the criteria added to <see cref="SortDescriptions" />.
    /// </summary>
    bool CanSort { get; }
    /// <summary>
    /// Gets whether the view applies <see cref="GroupDescriptions" />. When it returns <see langword="false" />, the
    /// grouping members of the view have no effect.
    /// </summary>
    bool CanGroup { get; }
    /// <summary>
    /// Gets whether the view is grouped, which is the case when <see cref="GroupDescriptions" /> contains a
    /// description. While it is grouped, <see cref="Groups" /> holds the top-level groups.
    /// </summary>
    bool IsGrouping { get; }
    /// <summary>
    /// Gets the maximum active grouping depth.
    /// </summary>
    int GroupingDepth { get; }
    /// <summary>
    /// Number of occurrences in the original source.
    /// </summary>
    int SourceCount { get; }

    /// <summary>
    /// Number of records after filtering, before membership expansion.
    /// </summary>
    int FilteredCount { get; }

    /// <summary>
    /// Number of pageable memberships, including the draft and excluding headers. An ungrouped record
    /// contributes one membership. Grouped records contribute one per matching path.
    /// </summary>
    int TotalItemCount { get; }

    /// <summary>
    /// Gets the top-level groups built from <see cref="GroupDescriptions" />, or <see langword="null" /> when the view
    /// is not grouped. Each group is a <see cref="ListCollectionViewGroup" />. When paging is on, the groups cover
    /// only the current page.
    /// </summary>
    IAvaloniaReadOnlyList<object>? Groups { get; }
    /// <summary>
    /// Gets the group descriptions, one per nesting level: the first entry divides the items into top-level groups, the
    /// next entry divides those groups, and so on. Adding or removing a description rebuilds the groups.
    /// </summary>
    GroupDescriptionList GroupDescriptions { get; }

    /// <summary>
    /// Chooses a descendant grouping rule by parent and level. A null result uses the declared rule at that level.
    /// </summary>
    Func<ListCollectionViewGroup, int, IListGroupDescription?>? GroupBySelector { get; set; }

    /// <summary>
    /// True while projection changes are deferred or a failed update requires recovery.
    /// </summary>
    bool NeedsRefresh { get; }

    /// <summary>
    /// Gets the sort criteria. The view compares items by the first criterion and, when that is equal, by the next
    /// ones.
    /// </summary>
    /// <remarks>
    /// Adding or removing a criterion re-sorts the view and, when paging is on, moves to the first page.
    /// </remarks>
    SortDescriptionList SortDescriptions { get; }
    /// <summary>
    /// Rules applied in addition to the filter predicate. Every rule must match.
    /// </summary>
    FilterDescriptionList FilterDescriptions { get; }
    /// <summary>
    /// True when there are no pageable business memberships.
    /// </summary>
    bool IsEmpty { get; }
    /// <summary>
    /// Rebuilds the view from the source collection with the current filter, sort criteria and groups, and raises
    /// <see cref="INotifyCollectionChanged.CollectionChanged" /> with a reset.
    /// </summary>
    void Refresh();
    /// <summary>
    /// Starts a deferral cycle. Until the returned object is disposed, the rebuilds that changes to
    /// <see cref="IListCollectionView.Filter" /> and to the sort, filter and group descriptions would trigger are merged into a single
    /// rebuild, which runs when the outermost cycle ends.
    /// </summary>
    /// <returns>
    /// An object that ends the cycle when it is disposed.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// An <see cref="IEditableListCollectionView.AddNew" /> transaction is open.
    /// </exception>
    /// <remarks>
    /// While a cycle is active, <see cref="IListCollectionView.Count" />, <see cref="Contains" />, enumeration, <see cref="GetItemAt" />,
    /// <see cref="IndexOf" /> and <see cref="IPagedListCollectionView.PageIndexOf" /> throw <see cref="InvalidOperationException" />, as do
    /// <see cref="IEditableListCollectionView.AddNew" />, <see cref="IEditableListCollectionView.CancelNew" />, <see cref="IEditableListCollectionView.CommitNew" />, <see cref="IEditableListCollectionView.Remove" /> and
    /// <see cref="IEditableListCollectionView.RemoveAt" />.
    /// </remarks>
    IDisposable DeferRefresh();

    /// <summary>
    /// Number of current-page rows, including group headers.
    /// </summary>
    int Count { get; }
    /// <summary>
    /// Returns the first matching position on this page, or -1 when there is no match.
    /// </summary>
    /// <param name="item">
    /// The item to find.
    /// </param>
    /// <returns>
    /// The zero-based index of the item in the view, or -1.
    /// </returns>
    int IndexOf(object? item);

    /// <summary>
    /// Returns the item at the given position in the view.
    /// </summary>
    /// <param name="index">
    /// The zero-based position in the view, after filtering, sorting and paging.
    /// </param>
    /// <returns>
    /// The item at the position, or <see langword="null" /> when the position holds no item.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="index" /> is negative or not less than <see cref="IListCollectionView.Count" />.
    /// </exception>
    object? GetItemAt(int index);

}

/// <summary>
/// Editing through a projected collection. Row positions resolve to source occurrences before the edit.
/// </summary>
public interface IEditableListCollectionView
{
    /// <summary>
    /// True for a resizable source with an available item factory.
    /// </summary>
    bool CanAddNew { get; }

    /// <summary>
    /// True when an item can be removed from the underlying source.
    /// </summary>
    bool CanRemove { get; }

    /// <summary>
    /// True while an added item is being edited.
    /// </summary>
    bool IsAddingNew { get; }

    /// <summary>
    /// The pending item, or null outside an add transaction.
    /// </summary>
    object? CurrentAddItem { get; }

    /// <summary>
    /// Starts an add transaction: it creates a new item of the item type, adds it to the source collection and shows it
    /// at the end of the view, in place of the page's last item when the current page is full. End the transaction with
    /// <see cref="IEditableListCollectionView.CommitNew" /> or <see cref="IEditableListCollectionView.CancelNew" />.
    /// </summary>
    /// <returns>
    /// The new item.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// A new item cannot be created, a refresh is deferred, or a failed source update requires recovery.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The source is not a writable, resizable list.
    /// </exception>
    /// <remarks>
    /// <para>
    /// A transaction that is still open is committed first.
    /// </para>
    /// <para>
    /// While the transaction is open, <see cref="IListCollectionView.Filter" /> cannot be assigned and the sort, filter and group
    /// descriptions cannot be changed: doing so throws <see cref="InvalidOperationException" />.
    /// </para>
    /// </remarks>
    object AddNew();
    /// <summary>
    /// Ends the add transaction by removing the new item from the source collection. It does nothing when no
    /// transaction is open. An item that implements <see cref="IEditableObject" /> receives
    /// <see cref="IEditableObject.CancelEdit" />.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// A <see cref="IListCollectionView.DeferRefresh" /> cycle is active.
    /// </exception>
    void CancelNew();
    /// <summary>
    /// Ends the add transaction and keeps the new item in the source collection. The filter, the sort criteria and
    /// paging are then applied to the item, so it can move to another position or leave the view. It does nothing when
    /// no transaction is open. An item that implements <see cref="IEditableObject" /> receives
    /// <see cref="IEditableObject.EndEdit" />.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// A <see cref="IListCollectionView.DeferRefresh" /> cycle is active.
    /// </exception>
    void CommitNew();
    /// <summary>
    /// Removes the source occurrence of the first equal item on this page. If there is no match, the source is unchanged.
    /// </summary>
    /// <param name="item">
    /// The item to remove.
    /// </param>
    /// <exception cref="InvalidOperationException">
    /// The match is a group header, an add transaction is open, or a refresh is deferred or pending recovery.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// A match was found and the source is not a writable, resizable list.
    /// </exception>
    void Remove(object? item);
    /// <summary>
    /// Removes the source occurrence at the given row, including all of its group memberships.
    /// The view fills the page from subsequent memberships and clamps the page index to the remaining range.
    /// </summary>
    /// <param name="index">
    /// The zero-based position of the item in the view, after filtering, sorting and paging.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="index" /> is negative or not less than <see cref="IListCollectionView.Count" />.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The row is a group header, an add transaction is open, or a refresh is deferred or pending recovery.
    /// </exception>
    /// <exception cref="NotSupportedException">
    /// The source is not a writable, resizable list.
    /// </exception>
    void RemoveAt(int index);
}

/// <summary>
/// Navigates pages of business memberships. Headers do not consume page capacity.
/// </summary>
public interface IPagedListCollectionView
{
    /// <summary>
    /// True when the view allows navigation.
    /// </summary>
    bool CanChangePage { get; }

    /// <summary>
    /// True during a page transition.
    /// </summary>
    bool IsPageChanging { get; }

    /// <summary>
    /// Number of pages or zero when paging is disabled or the result is empty.
    /// </summary>
    int PageCount { get; }

    /// <summary>
    /// Gets or sets the number of business memberships per page. Zero disables paging.
    /// A positive size requests the first page. Cancelling the move keeps the current page within the new range.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The assigned value is negative.
    /// </exception>
    /// <remarks>
    /// Changing the value raises <see cref="INotifyCollectionChanged.CollectionChanged" /> with a reset. While a
    /// <see cref="IListCollectionView.DeferRefresh" /> cycle is active, the value is stored and applied when the cycle ends.
    /// </remarks>
    int PageSize { get; set; }
    /// <summary>
    /// Gets the zero-based current page or -1 when paging is off or there are no pageable records.
    /// </summary>
    int PageIndex { get; }
    /// <summary>
    /// Returns the zero-based index of the page that holds the item. The index is computed over all filtered and sorted
    /// items, so it is also returned for an item that lies outside the current page.
    /// </summary>
    /// <param name="item">
    /// The item to find.
    /// </param>
    /// <returns>
    /// The first matching membership page, or null when paging is off or no record matches.
    /// </returns>
    int? PageIndexOf(object? item);
    /// <summary>
    /// Moves to the page with the given index. <see cref="PageChanging" /> is raised before the move; cancelling it
    /// keeps the current page.
    /// </summary>
    /// <param name="pageIndex">
    /// The zero-based index of the target page.
    /// </param>
    /// <returns>
    /// <see langword="true" /> when the page index changed; otherwise <see langword="false" />.
    /// </returns>
    /// <remarks>
    /// <para>
    /// The method returns <see langword="false" /> without raising an event when the index is out of range, names the
    /// current page, or is -1 while paging is on. While a <see cref="IListCollectionView.DeferRefresh" /> cycle is active, the move is made
    /// when the cycle ends.
    /// </para>
    /// <para>
    /// While an <see cref="IEditableListCollectionView.AddNew" /> transaction is open, the move is abandoned but <see cref="PageChanged" /> is
    /// still raised.
    /// </para>
    /// </remarks>
    bool MoveToPage(int pageIndex);
    /// <summary>
    /// Moves to page 0.
    /// </summary>
    /// <returns>
    /// Whether the page index changed. See <see cref="MoveToPage" /> for when a request is refused.
    /// </returns>
    bool MoveToFirstPage();
    /// <summary>
    /// Moves to the last page, derived from the number of memberships and <see cref="PageSize" />. Nothing happens
    /// when paging is off.
    /// </summary>
    /// <returns>
    /// Whether the page index changed. See <see cref="MoveToPage" /> for when a request is refused.
    /// </returns>
    bool MoveToLastPage();
    /// <summary>
    /// Moves to the page after <see cref="PageIndex" />.
    /// </summary>
    /// <returns>
    /// Whether the page index changed. See <see cref="MoveToPage" /> for when a request is refused.
    /// </returns>
    bool MoveToNextPage();
    /// <summary>
    /// Moves to the page before <see cref="PageIndex" />.
    /// </summary>
    /// <returns>
    /// Whether the page index changed. See <see cref="MoveToPage" /> for when a request is refused.
    /// </returns>
    bool MoveToPreviousPage();
    
    /// <summary>
    /// Occurs after <see cref="PageIndex" /> changed, before the reset of
    /// <see cref="INotifyCollectionChanged.CollectionChanged" /> that reports the new page.
    /// </summary>
    /// <remarks>
    /// It is also raised when a move requested while an <see cref="IEditableListCollectionView.AddNew" /> transaction is open was abandoned,
    /// although the page index did not change.
    /// </remarks>
    event EventHandler<EventArgs>? PageChanged;
    /// <summary>
    /// Occurs before <see cref="PageIndex" /> changes, with the requested page in
    /// <see cref="PageChangingEventArgs.NewPageIndex" />.
    /// </summary>
    /// <remarks>
    /// Setting <see cref="CancelEventArgs.Cancel" /> on the event arguments keeps the current page: the move returns
    /// <see langword="false" /> and <see cref="PageChanged" /> is not raised. A request that is invalid, such as an
    /// index out of range or the current page, is refused without raising this event.
    /// </remarks>
    event EventHandler<PageChangingEventArgs>? PageChanging;
}

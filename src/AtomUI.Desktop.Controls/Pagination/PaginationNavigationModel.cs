namespace AtomUI.Desktop.Controls;

internal readonly record struct PaginationNavigationItem(
    PaginationItemType ItemType,
    int PageNumber,
    bool IsActive = false);

internal static class PaginationNavigationModel
{
    internal const int MaxItems = 7;

    public static int Build(
        Span<PaginationNavigationItem> items,
        int currentPage,
        int pageCount,
        bool showLessItems,
        bool showPrevNextJumpers)
    {
        if (pageCount <= 0)
        {
            return 0;
        }

        currentPage = Math.Clamp(currentPage, 1, pageCount);
        var pageBufferSize = showLessItems ? 1 : 2;
        var count = 0;

        if (pageCount <= 3 + pageBufferSize * 2)
        {
            for (var page = 1; page <= pageCount; page++)
            {
                items[count++] = Page(page, currentPage);
            }

            return count;
        }

        var jumpSize = showLessItems ? 3 : 5;
        var left = Math.Max(1, currentPage - pageBufferSize);
        var right = (int)Math.Min((long)currentPage + pageBufferSize, pageCount);

        if (currentPage - 1 <= pageBufferSize)
        {
            right = 1 + pageBufferSize * 2;
        }

        if (pageCount - currentPage <= pageBufferSize)
        {
            left = pageCount - pageBufferSize * 2;
        }

        var hasJumpPrevious = showPrevNextJumpers &&
                              currentPage - 1 >= pageBufferSize * 2 &&
                              left > 2;
        var hasJumpNext = showPrevNextJumpers &&
                          pageCount - currentPage >= pageBufferSize * 2 &&
                          right < pageCount - 1;

        if (!showLessItems && hasJumpPrevious && right != pageCount)
        {
            left++;
        }

        if (!showLessItems && hasJumpNext && left != 1)
        {
            right--;
        }

        if (left != 1)
        {
            items[count++] = Page(1, currentPage);
        }

        if (hasJumpPrevious)
        {
            items[count++] = new PaginationNavigationItem(
                PaginationItemType.JumpPrevious,
                Math.Max(1, currentPage - jumpSize));
        }

        // Increment the offset so the last page can be int.MaxValue.
        for (var offset = 0; offset <= right - left; offset++)
        {
            items[count++] = Page(left + offset, currentPage);
        }

        if (hasJumpNext)
        {
            items[count++] = new PaginationNavigationItem(
                PaginationItemType.JumpNext,
                (int)Math.Min(pageCount, (long)currentPage + jumpSize));
        }

        if (right != pageCount)
        {
            items[count++] = Page(pageCount, currentPage);
        }

        return count;
    }

    private static PaginationNavigationItem Page(int pageNumber, int currentPage)
    {
        return new PaginationNavigationItem(
            PaginationItemType.PageIndicator,
            pageNumber,
            pageNumber == currentPage);
    }
}

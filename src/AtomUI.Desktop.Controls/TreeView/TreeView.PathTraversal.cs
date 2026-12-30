using System.Collections;
using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

public partial class TreeView
{
    [Flags]
    private enum TreePathTraversalOptions
    {
        None = 0,
        DisableMotion = 1,
        ExpandMatchedNodes = 1 << 1,
        RestoreExpandedState = 1 << 2,
        EnsureContainers = 1 << 3
    }

    private List<TreeViewItem>? TraverseTreeViewPath(
        TreeNodePath treeNodePath,
        TreePathTraversalOptions options,
        Action<TreeViewItem, int>? action = null)
    {
        if (treeNodePath.Length == 0)
        {
            return null;
        }

        var originIsMotionEnabled = IsMotionEnabled;
        var shouldDisableMotion    = (options & TreePathTraversalOptions.DisableMotion) != 0;
        var shouldRestoreExpanded  = (options & TreePathTraversalOptions.RestoreExpandedState) != 0;
        var shouldExpandMatched    = (options & TreePathTraversalOptions.ExpandMatchedNodes) != 0;
        var shouldEnsureContainers = (options & TreePathTraversalOptions.EnsureContainers) != 0;

        try
        {
            if (shouldDisableMotion)
            {
                SetCurrentValue(IsMotionEnabledProperty, false);
            }

            var segments             = treeNodePath.Segments;
            IList items              = Items;
            var pathNodes            = new List<TreeViewItem>(segments.Count);
            var pathNodeExpandStates = shouldRestoreExpanded ? new List<bool>(segments.Count) : null;
            try
            {
                for (var i = 0; i < segments.Count; i++)
                {
                    var treeViewItem = FindPathSegmentItem(items, segments[i]);
                    if (treeViewItem == null)
                    {
                        return null;
                    }

                    if (shouldRestoreExpanded)
                    {
                        pathNodeExpandStates!.Add(treeViewItem.IsExpanded);
                    }

                    if (shouldExpandMatched)
                    {
                        treeViewItem.SetCurrentValue(TreeViewItem.IsExpandedProperty, true);
                    }

                    if (shouldEnsureContainers)
                    {
                        EnsureTreeViewItemContainers(treeViewItem);
                    }

                    items = treeViewItem.Items;
                    pathNodes.Add(treeViewItem);
                    action?.Invoke(treeViewItem, i);
                }

                return pathNodes;
            }
            finally
            {
                if (pathNodeExpandStates != null)
                {
                    RestorePathExpandedStates(pathNodes, pathNodeExpandStates);
                }
            }
        }
        finally
        {
            if (shouldDisableMotion)
            {
                SetCurrentValue(IsMotionEnabledProperty, originIsMotionEnabled);
            }
        }
    }

    private TreeViewItem? FindPathSegmentItem(IList items, string segment)
    {
        // During initial expansion a later sibling may not have a container yet. Its key still takes priority.
        object? match = null;
        var best = PathMatch.None;
        foreach (var item in items)
        {
            if (item == null || (item as ITreeItemNode ?? TreeContainerFromItem(item) as TreeViewItem) is not { } node)
            {
                continue;
            }
            var priority = MatchPathSegment(node, segment);
            if (priority > best)
            {
                match = item;
                best = priority;
                if (best == PathMatch.Key)
                {
                    break;
                }
            }
        }
        return match is null ? null : TreeContainerFromItem(match) as TreeViewItem;
    }

    private enum PathMatch
    {
        None,
        AlternateValue,
        UnkeyedValue,
        Key
    }

    private static PathMatch MatchPathSegment(ITreeItemNode node, string segment)
    {
        if (node.ItemKey is { } key && key == segment)
        {
            return PathMatch.Key;
        }
        if (node.Value?.ToString() != segment)
        {
            return PathMatch.None;
        }
        // Keep existing value paths usable without letting an alias shadow a sibling's identity.
        return node.ItemKey is null ? PathMatch.UnkeyedValue : PathMatch.AlternateValue;
    }

    internal virtual void ApplyInitialExpansion(TreeViewItem item)
    {
        if (!IsLoaded && !item.IsExpanded && MatchesDefaultExpansion(item))
        {
            item.SetCurrentValue(TreeViewItem.IsExpandedProperty, true);
        }
    }

    private protected bool MatchesDefaultExpansion(TreeViewItem item)
    {
        if (IsDefaultExpandAll)
        {
            return true;
        }

        if (DefaultExpandedPaths is { Count: > 0 } paths)
        {
            foreach (var path in paths)
            {
                if (MatchesExpandedPathPrefix(item, path))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private bool MatchesExpandedPathPrefix(TreeViewItem item, TreeNodePath path)
    {
        var index = item.Level;
        if (index < 0 || index >= path.Length)
        {
            return false;
        }

        for (TreeViewItem? current = item; current is not null; current = current.Parent as TreeViewItem)
        {
            var segment = path.Segments[index];
            // Keep the same first matching sibling as the loaded path traversal.
            if (current.Parent is not ItemsControl owner ||
                MatchPathSegment(current, segment) == PathMatch.None ||
                !ReferenceEquals(FindPathSegmentItem(owner.Items, segment), current))
            {
                return false;
            }
            if (index-- == 0)
            {
                return ReferenceEquals(owner, this);
            }
        }
        return false;
    }

    private void EnsureTreeViewItemContainers(TreeViewItem treeViewItem)
    {
        if (treeViewItem.Presenter?.Panel != null)
        {
            return;
        }

        var topLevel = this.GetOwningTopLevel();
        topLevel?.UpdateLayout();
    }

    private static void RestorePathExpandedStates(
        IReadOnlyList<TreeViewItem> pathNodes,
        IReadOnlyList<bool> pathNodeExpandStates)
    {
        for (var i = pathNodes.Count - 1; i >= 0; --i)
        {
            pathNodes[i].SetCurrentValue(TreeViewItem.IsExpandedProperty, pathNodeExpandStates[i]);
        }
    }
}

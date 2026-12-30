using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.Theme.Styling;

/// <summary>
/// TreeSelect node headers at any depth.
/// </summary>
public enum TreeSelectPopupItemState
{
    /// <summary>
    /// An unselected header under the pointer.
    /// </summary>
    Hover,
    /// <summary>
    /// An unselected header reached by keyboard navigation.
    /// </summary>
    KeyboardActive,
    /// <summary>
    /// The header of a selectable, selected node.
    /// </summary>
    Selected,
}

/// <summary>
/// Applies setters to matching TreeSelect node headers at any depth.
/// </summary>
public sealed partial class TreeSelectPopupListItemStyle : Style
{
    /// <summary>
    /// Restricts this style to the specified state. Omit it to keep the complete semantic route.
    /// </summary>
    public TreeSelectPopupItemState State
    {
        init
        {
            // Scope the inherited brushes to this header. Applying them on the row would
            // change the brushes inherited by the entire subtree.
            var header = Selector!.Template().OfType<TreeViewItemHeader>();
            Selector = value switch
            {
                TreeSelectPopupItemState.Hover => header.PropertyEquals(TreeViewItemHeader.IsSelectedProperty, false)
                    .PropertyEquals(TreeViewItemHeader.IsHoverProperty, true),
                TreeSelectPopupItemState.KeyboardActive => header.PropertyEquals(TreeViewItemHeader.IsSelectedProperty, false)
                    .Class(TreeViewPseudoClass.KeyboardActive),
                TreeSelectPopupItemState.Selected => header.PropertyEquals(TreeViewItemHeader.IsSelectableProperty, true)
                    .PropertyEquals(TreeViewItemHeader.IsSelectedProperty, true),
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };
        }
    }

    /// <summary>
    /// Identifies the background of a hovered or keyboard-active node. The header consumes this same inherited brush.
    /// </summary>
    public static readonly AttachedProperty<IBrush?> NodeHoverBackgroundProperty =
        TreeViewItemHeader.NodeHoverBackgroundProperty;

    /// <summary>
    /// Gets the background of a hovered or keyboard-active node.
    /// </summary>
    public static IBrush? GetNodeHoverBackground(StyledElement element) => element.GetValue(NodeHoverBackgroundProperty);

    /// <summary>
    /// Sets the background of a hovered or keyboard-active node.
    /// </summary>
    public static void SetNodeHoverBackground(StyledElement element, IBrush? value) => element.SetValue(NodeHoverBackgroundProperty, value);

    /// <summary>
    /// Identifies the background of a selected node. The header consumes this same inherited brush.
    /// </summary>
    public static readonly AttachedProperty<IBrush?> NodeSelectedBackgroundProperty =
        TreeViewItemHeader.NodeSelectedBackgroundProperty;

    /// <summary>
    /// Gets the background of a selected node.
    /// </summary>
    public static IBrush? GetNodeSelectedBackground(StyledElement element) => element.GetValue(NodeSelectedBackgroundProperty);

    /// <summary>
    /// Sets the background of a selected node.
    /// </summary>
    public static void SetNodeSelectedBackground(StyledElement element, IBrush? value) => element.SetValue(NodeSelectedBackgroundProperty, value);

    /// <summary>
    /// Identifies the foreground of a selected node. The header consumes this same inherited brush.
    /// </summary>
    public static readonly AttachedProperty<IBrush?> NodeSelectedForegroundProperty =
        TreeViewItemHeader.NodeSelectedForegroundProperty;

    /// <summary>
    /// Gets the foreground of a selected node.
    /// </summary>
    public static IBrush? GetNodeSelectedForeground(StyledElement element) => element.GetValue(NodeSelectedForegroundProperty);

    /// <summary>
    /// Sets the foreground of a selected node.
    /// </summary>
    public static void SetNodeSelectedForeground(StyledElement element, IBrush? value) => element.SetValue(NodeSelectedForegroundProperty, value);
}

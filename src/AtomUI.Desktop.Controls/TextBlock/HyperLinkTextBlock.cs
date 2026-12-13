using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Metadata;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// An inline action with link styling. The button base manages focus, pointer capture,
/// command availability and the bubbling Click event.
/// </summary>
// The link label in the control template. HyperLinkTextBlockTextStyle customizes its typography.
[SemanticPart("text", SelectorClass = "semantic-text", SelectorRoute = "/template/ .semantic-text",
    ContractType = typeof(TextBlock), Since = "6.4.0")]
[TemplatePart("PART_Text", typeof(TextBlock))]
public partial class HyperLinkTextBlock : Avalonia.Controls.Button, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Text" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> TextProperty =
        TextBlock.TextProperty.AddOwner<HyperLinkTextBlock>();

    /// <summary>
    /// Identifies the <see cref="TextAlignment" /> property.
    /// </summary>
    public static readonly AttachedProperty<TextAlignment> TextAlignmentProperty =
        TextBlock.TextAlignmentProperty.AddOwner<HyperLinkTextBlock>();

    /// <summary>
    /// Identifies the <see cref="TextWrapping" /> property.
    /// </summary>
    public static readonly AttachedProperty<TextWrapping> TextWrappingProperty =
        TextBlock.TextWrappingProperty.AddOwner<HyperLinkTextBlock>();

    /// <summary>
    /// Identifies the <see cref="TextTrimming" /> property.
    /// </summary>
    public static readonly AttachedProperty<TextTrimming> TextTrimmingProperty =
        TextBlock.TextTrimmingProperty.AddOwner<HyperLinkTextBlock>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<HyperLinkTextBlock>();

    /// <summary>
    /// The displayed link label and default accessible name. A null value displays no text.
    /// </summary>
    [Content]
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// Alignment of the label within the available width.
    /// </summary>
    public TextAlignment TextAlignment
    {
        get => GetValue(TextAlignmentProperty);
        set => SetValue(TextAlignmentProperty, value);
    }

    /// <summary>
    /// Wrapping applied to the link label when its width is constrained.
    /// </summary>
    public TextWrapping TextWrapping
    {
        get => GetValue(TextWrappingProperty);
        set => SetValue(TextWrappingProperty, value);
    }

    /// <summary>
    /// Trimming applied when the label exceeds the available space.
    /// </summary>
    public TextTrimming TextTrimming
    {
        get => GetValue(TextTrimmingProperty);
        set => SetValue(TextTrimmingProperty, value);
    }

    /// <summary>
    /// Enables transitions between link colors. The theme supplies the EnableMotion token by default.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    /// <inheritdoc />
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        // Button checks a non-null command on attach. A command cleared while
        // detached can otherwise leave its previous disabled state on the link.
        if (Command is null && !IsEffectivelyEnabled)
        {
            ((ICommandSource)this).CanExecuteChanged(this, EventArgs.Empty);
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new LinkPeer(this);

    private sealed class LinkPeer(HyperLinkTextBlock link) : ButtonAutomationPeer(link)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Hyperlink;

        protected override string? GetNameCore() => base.GetNameCore() ?? ((HyperLinkTextBlock)Owner).Text;
    }
}

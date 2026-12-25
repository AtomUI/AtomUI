using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal sealed class PopupConfirmContainer : TemplatedControl
{
    #region 公共属性定义

    public static readonly IValueConverter HasTitle =
        new FuncValueConverter<object?, bool>(static title =>
            title is string text ? !string.IsNullOrWhiteSpace(text) : title is not null);

    public static readonly DirectProperty<PopupConfirmContainer, PopupConfirm?> OwnerProperty =
        AvaloniaProperty.RegisterDirect<PopupConfirmContainer, PopupConfirm?>(nameof(Owner), container => container.Owner);

    public static readonly StyledProperty<object?> DescriptionProperty =
        PopupConfirm.DescriptionProperty.AddOwner<PopupConfirmContainer>();

    public static readonly StyledProperty<PopupConfirmStatus> ConfirmStatusProperty =
        PopupConfirm.ConfirmStatusProperty.AddOwner<PopupConfirmContainer>();

    private PopupConfirm? _owner;

    public PopupConfirm? Owner
    {
        get => _owner;
        private set => SetAndRaise(OwnerProperty, ref _owner, value);
    }

    public object? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public PopupConfirmStatus ConfirmStatus
    {
        get => GetValue(ConfirmStatusProperty);
        set => SetValue(ConfirmStatusProperty, value);
    }

    #endregion

    static PopupConfirmContainer()
    {
        Button.ClickEvent.AddClassHandler<PopupConfirmContainer>(
            static (container, args) => container.HandleButtonClick(args));
    }

    // Anchors the popup.icon, popup.title, popup.description and popup.actions routes of PopupConfirm: this container is
    // the content of the flyout presenter that carries semantic-popup-root.
    private const string ScopeClass = "semantic-scope-confirm";

    public PopupConfirmContainer()
    {
        Classes.Add(ScopeClass);
        PseudoClasses.Set(PopupConfirmPseudoClass.EmptyContent, true);
    }

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        Owner = this.FindLogicalAncestorOfType<PopupConfirm>();
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        // An ancestor binding can disappear after the description presenter has detached.
        // End the scope while the presenter can still release its content and data context.
        Owner = null;
        base.OnDetachedFromLogicalTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DescriptionProperty)
        {
            PseudoClasses.Set(PopupConfirmPseudoClass.EmptyContent, Description is null);
        }
    }

    private void HandleButtonClick(RoutedEventArgs args)
    {
        if (Owner is not { } owner ||
            args.Source is not Button { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } button ||
            !ReferenceEquals(button.TemplatedParent, this) || !button.IsAttachedToVisualTree())
        {
            return;
        }

        if (button.Name == "PART_OkButton")
        {
            owner.InvokeAction(this, PopupConfirm.ConfirmedEvent);
        }
        else if (button.Name == "PART_CancelButton" && owner.IsCancelButtonVisible)
        {
            owner.InvokeAction(this, PopupConfirm.CancelledEvent);
        }
    }
}

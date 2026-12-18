using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Metadata;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The status of a <see cref="PopupConfirm" /> popup. It selects the color of the icon of the popup.
/// </summary>
public enum PopupConfirmStatus
{
    /// <summary>
    /// Information. The icon of the popup uses the primary color.
    /// </summary>
    Info,
    /// <summary>
    /// Warning. The icon of the popup uses the warning color.
    /// </summary>
    Warning,
    /// <summary>
    /// Error. The icon of the popup uses the error color.
    /// </summary>
    Error
}

/// <summary>
/// A flyout host whose popup asks the user to confirm or cancel with an icon, a title, a description, an OK
/// button and a Cancel button. The popup opens at the content of this control; the properties of this control
/// provide what it shows. Clicking a button raises <see cref="Confirmed" /> or <see cref="Cancelled" /> on this
/// control and then starts closing the popup.
/// </summary>
public partial class PopupConfirm : FlyoutHost
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="OkText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> OkTextProperty =
        AvaloniaProperty.Register<PopupConfirm, string?>(nameof(OkText),
            coerce: static (owner, value) => string.IsNullOrWhiteSpace(value) ? ((PopupConfirm)owner).DefaultOkText : value);

    /// <summary>
    /// Identifies the <see cref="CancelText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> CancelTextProperty =
        AvaloniaProperty.Register<PopupConfirm, string?>(nameof(CancelText),
            coerce: static (owner, value) => string.IsNullOrWhiteSpace(value) ? ((PopupConfirm)owner).DefaultCancelText : value);

    /// <summary>
    /// Identifies the <see cref="OkButtonType" /> property.
    /// </summary>
    public static readonly StyledProperty<ButtonType> OkButtonTypeProperty =
        AvaloniaProperty.Register<PopupConfirm, ButtonType>(nameof(OkButtonType), ButtonType.Primary);

    /// <summary>
    /// Identifies the <see cref="IsCancelButtonVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCancelButtonVisibleProperty =
        AvaloniaProperty.Register<PopupConfirm, bool>(nameof(IsCancelButtonVisible), true);

    /// <summary>
    /// Identifies the <see cref="Title" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> TitleProperty =
        AvaloniaProperty.Register<PopupConfirm, object?>(nameof(Title));

    /// <summary>
    /// Identifies the <see cref="TitleTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TitleTemplateProperty =
        AvaloniaProperty.Register<PopupConfirm, IDataTemplate?>(nameof(TitleTemplate));

    /// <summary>
    /// Identifies the <see cref="Description" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> DescriptionProperty =
        AvaloniaProperty.Register<PopupConfirm, object?>(nameof(Description));

    /// <summary>
    /// Identifies the <see cref="DescriptionTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> DescriptionTemplateProperty =
        AvaloniaProperty.Register<PopupConfirm, IDataTemplate?>(nameof(DescriptionTemplate));

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<PopupConfirm, PathIcon?>(nameof(Icon));

    /// <summary>
    /// Identifies the <see cref="ConfirmStatus" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupConfirmStatus> ConfirmStatusProperty =
        AvaloniaProperty.Register<PopupConfirm, PopupConfirmStatus>(nameof(ConfirmStatus),
            PopupConfirmStatus.Warning);

    /// <summary>
    /// The text of the OK button of the popup. Null, empty and whitespace values use the localized default.
    /// </summary>
    public string? OkText
    {
        get => GetValue(OkTextProperty);
        set => SetValue(OkTextProperty, value);
    }

    /// <summary>
    /// The text of the Cancel button of the popup, which is shown only while <see cref="IsCancelButtonVisible" /> is
    /// <see langword="true" />. Null, empty and whitespace values use the localized default.
    /// </summary>
    public string? CancelText
    {
        get => GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    /// <summary>
    /// The type of the OK button of the popup. The default is <see cref="ButtonType.Primary" />.
    /// </summary>
    public ButtonType OkButtonType
    {
        get => GetValue(OkButtonTypeProperty);
        set => SetValue(OkButtonTypeProperty, value);
    }

    /// <summary>
    /// Whether the popup shows its Cancel button. <see langword="true" />, the default, shows the button;
    /// <see langword="false" /> hides it and leaves the OK button as the only action button.
    /// </summary>
    public bool IsCancelButtonVisible
    {
        get => GetValue(IsCancelButtonVisibleProperty);
        set => SetValue(IsCancelButtonVisibleProperty, value);
    }

    /// <summary>
    /// The title above the description. A null or empty title takes no space.
    /// </summary>
    [DependsOn(nameof(TitleTemplate))]
    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// The template that presents <see cref="Title" />. A null value uses the default presentation.
    /// </summary>
    public IDataTemplate? TitleTemplate
    {
        get => GetValue(TitleTemplateProperty);
        set => SetValue(TitleTemplateProperty, value);
    }

    /// <summary>
    /// The message below the title. A null value hides the description and shows the title at regular weight.
    /// The inherited Content property supplies the trigger.
    /// </summary>
    [DependsOn(nameof(DescriptionTemplate))]
    public object? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// The template that presents <see cref="Description" /> in the popup. It applies only while that is not
    /// <see langword="null" />; <see langword="null" /> leaves the choice of the template to the content presenter.
    /// </summary>
    public IDataTemplate? DescriptionTemplate
    {
        get => GetValue(DescriptionTemplateProperty);
        set => SetValue(DescriptionTemplateProperty, value);
    }

    /// <summary>
    /// The icon shown at the leading side of the popup, next to the title and the description.
    /// <see langword="null" /> shows a default filled exclamation-circle icon. <see cref="ConfirmStatus" /> selects
    /// the color of the icon.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// The status of the popup. It selects the color of the popup icon, which does not change with the status: the
    /// primary color for <see cref="PopupConfirmStatus.Info" />, the warning color for
    /// <see cref="PopupConfirmStatus.Warning" /> and the error color for <see cref="PopupConfirmStatus.Error" />.
    /// The default is <see cref="PopupConfirmStatus.Warning" />.
    /// </summary>
    public PopupConfirmStatus ConfirmStatus
    {
        get => GetValue(ConfirmStatusProperty);
        set => SetValue(ConfirmStatusProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Identifies the <see cref="Cancelled" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> CancelledEvent =
        RoutedEvent.Register<PopupConfirm, RoutedEventArgs>(nameof(Cancelled), RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="Confirmed" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<RoutedEventArgs> ConfirmedEvent =
        RoutedEvent.Register<PopupConfirm, RoutedEventArgs>(nameof(Confirmed), RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="PopupClick" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<PopupConfirmClickEventArgs> PopupClickEvent =
        RoutedEvent.Register<PopupConfirm, PopupConfirmClickEventArgs>(nameof(PopupClick), RoutingStrategies.Bubble);

    /// <summary>
    /// Raised on this control when the user clicks the Cancel button of the popup, before <see cref="PopupClick" />.
    /// Closing the popup starts after both events have been raised. Marking the event as handled does not keep the
    /// popup open.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Cancelled
    {
        add => AddHandler(CancelledEvent, value);
        remove => RemoveHandler(CancelledEvent, value);
    }

    /// <summary>
    /// Raised on this control when the user clicks the OK button of the popup, before <see cref="PopupClick" />.
    /// Closing the popup starts after both events have been raised. Marking the event as handled does not keep the
    /// popup open.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Confirmed
    {
        add => AddHandler(ConfirmedEvent, value);
        remove => RemoveHandler(ConfirmedEvent, value);
    }

    /// <summary>
    /// Raised on this control after <see cref="Confirmed" /> or <see cref="Cancelled" /> when the user clicks the OK
    /// or the Cancel button of the popup; <see cref="PopupConfirmClickEventArgs.IsConfirmed" /> tells which one.
    /// Closing the popup starts after this event has been raised.
    /// </summary>
    public event EventHandler<PopupConfirmClickEventArgs>? PopupClick
    {
        add => AddHandler(PopupClickEvent, value);
        remove => RemoveHandler(PopupClickEvent, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<string?> DefaultOkTextProperty =
        AvaloniaProperty.Register<PopupConfirm, string?>(nameof(DefaultOkText));

    internal static readonly StyledProperty<string?> DefaultCancelTextProperty =
        AvaloniaProperty.Register<PopupConfirm, string?>(nameof(DefaultCancelText));

    internal string? DefaultOkText
    {
        get => GetValue(DefaultOkTextProperty);
        set => SetValue(DefaultOkTextProperty, value);
    }

    internal string? DefaultCancelText
    {
        get => GetValue(DefaultCancelTextProperty);
        set => SetValue(DefaultCancelTextProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal void InvokeAction(PopupConfirmContainer source, RoutedEvent<RoutedEventArgs> action)
    {
        if (!IsEffectivelyEnabled || Flyout is not PopupConfirmFlyout { IsOpen: true, Popup.IsOpen: true } flyout ||
            !ReferenceEquals(flyout.Content, source) || !ReferenceEquals(flyout.Target, Content))
        {
            return;
        }

        var closeRequest = flyout.CloseRequestId;
        RaiseEvent(new RoutedEventArgs(action));
        RaiseEvent(new PopupConfirmClickEventArgs(PopupClickEvent, action == ConfirmedEvent));

        // A handler can replace the flyout or open the same instance again.
        if (ReferenceEquals(Flyout, flyout) && flyout.IsOpen && closeRequest == flyout.CloseRequestId)
        {
            HideFlyout(true);
        }
    }

    #endregion

    /// <summary>
    /// Re-evaluates localized defaults when the language changes without replacing caller bindings.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DefaultOkTextProperty)
        {
            CoerceValue(OkTextProperty);
        }
        else if (change.Property == DefaultCancelTextProperty)
        {
            CoerceValue(CancelTextProperty);
        }
    }

    /// <summary>
    /// Attaches the trigger and supplies a confirmation flyout if none was provided.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (Flyout is null)
        {
            SetCurrentValue(FlyoutProperty, new PopupConfirmFlyout());
        }
    }
}

/// <summary>
/// Tells which action button of a <see cref="PopupConfirm" /> popup was clicked, for the
/// <see cref="PopupConfirm.PopupClick" /> event.
/// </summary>
public class PopupConfirmClickEventArgs : RoutedEventArgs
{
    /// <summary>
    /// <see langword="true" /> when the OK button was clicked, <see langword="false" /> when the Cancel button was
    /// clicked.
    /// </summary>
    public bool IsConfirmed { get; }

    /// <summary>
    /// Creates an instance that reports which action button of the popup was clicked.
    /// </summary>
    /// <param name="routedEvent">
    /// The routed event that these arguments are raised with.
    /// </param>
    /// <param name="isConfirmed">
    /// Whether the OK button was clicked.
    /// </param>
    public PopupConfirmClickEventArgs(RoutedEvent? routedEvent, bool isConfirmed)
        : base(routedEvent)
    {
        IsConfirmed = isConfirmed;
    }
}

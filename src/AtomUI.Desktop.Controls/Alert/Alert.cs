using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The severity of an alert.
/// </summary>
public enum AlertType
{
    /// <summary>
    /// A completed or successful operation.
    /// </summary>
    Success,
    /// <summary>
    /// General information that is neither a warning nor an error.
    /// </summary>
    Info,
    /// <summary>
    /// A condition the user should check before going on.
    /// </summary>
    Warning,
    /// <summary>
    /// A failure that needs the user's attention.
    /// </summary>
    Error
}

/// <summary>
/// The pseudo-classes that <see cref="Alert" /> sets from its content, for use in style selectors.
/// </summary>
public static class AlertPseudoClass
{
    /// <summary>
    /// Set while the alert has a non-blank message.
    /// </summary>
    internal const string HasMessage = ":has-message";

    /// <summary>
    /// Set while the alert has a non-blank description.
    /// </summary>
    public const string HasDescription = ":has-description";
    /// <summary>
    /// Set on an <see cref="Alert" /> while its <see cref="Alert.ExtraAction" /> is not <see langword="null" />.
    /// </summary>
    public const string HasExtraAction = ":has-extra-action";

    /// <summary>
    /// Set when the caller supplies a <see cref="Alert.CloseIcon" />.
    /// </summary>
    public const string HasCloseIcon = ":has-close-icon";
}

/// <summary>
/// A feedback banner that shows a status message of one of four severities, with an optional status icon,
/// description, action content and close button.
/// The control never hides itself: the close button only raises <see cref="CloseRequest" />.
/// </summary>
[TemplatePart("PART_CloseBtn", typeof(IconButton))]
[PseudoClasses(AlertPseudoClass.HasMessage, AlertPseudoClass.HasDescription, AlertPseudoClass.HasExtraAction, AlertPseudoClass.HasCloseIcon)]
public partial class Alert : TemplatedControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Type" /> property.
    /// </summary>
    public static readonly StyledProperty<AlertType> TypeProperty =
        AvaloniaProperty.Register<Alert, AlertType>(nameof(Type));

    /// <summary>
    /// Identifies the <see cref="IsShowIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowIconProperty =
        AvaloniaProperty.Register<Alert, bool>(nameof(IsShowIcon));

    /// <summary>
    /// Identifies the <see cref="IsMessageMarqueeEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMessageMarqueeEnabledProperty =
        AvaloniaProperty.Register<Alert, bool>(nameof(IsMessageMarqueeEnabled));

    /// <summary>
    /// Identifies the <see cref="IsClosable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClosableProperty =
        AvaloniaProperty.Register<Alert, bool>(nameof(IsClosable));

    /// <summary>
    /// Identifies the <see cref="CloseIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> CloseIconProperty =
        AvaloniaProperty.Register<Alert, PathIcon?>(nameof(CloseIcon));

    /// <summary>
    /// Identifies the <see cref="CloseIconTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IIconTemplate?> CloseIconTemplateProperty =
        AvaloniaProperty.Register<Alert, IIconTemplate?>(nameof(CloseIconTemplate));

    /// <summary>
    /// Identifies the <see cref="Message" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> MessageProperty =
        AvaloniaProperty.Register<Alert, string?>(nameof(Message));

    /// <summary>
    /// Identifies the <see cref="Description" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<Alert, string?>(nameof(Description));

    /// <summary>
    /// Identifies the <see cref="ExtraAction" /> property.
    /// </summary>
    public static readonly StyledProperty<Control?> ExtraActionProperty =
        AvaloniaProperty.Register<Alert, Control?>(nameof(ExtraAction));

    /// <summary>
    /// Identifies the <see cref="StrokeDashArray" /> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> StrokeDashArrayProperty =
        AvaloniaProperty.Register<Alert, IReadOnlyList<double>?>(nameof(StrokeDashArray));

    /// <summary>
    /// The severity of the alert. It selects the background, border, status icon and text color.
    /// The default is <see cref="AlertType.Success" />.
    /// </summary>
    public AlertType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>
    /// Shows the status icon that belongs to <see cref="Type" /> before the content when
    /// <see langword="true" />. The default is <see langword="false" />.
    /// </summary>
    public bool IsShowIcon
    {
        get => GetValue(IsShowIconProperty);
        set => SetValue(IsShowIconProperty, value);
    }

    /// <summary>
    /// Shows <see cref="Message" /> in a <c>MarqueeLabel</c>, which scrolls the text horizontally instead of
    /// wrapping it, when <see langword="true" />. The default is <see langword="false" />.
    /// </summary>
    public bool IsMessageMarqueeEnabled
    {
        get => GetValue(IsMessageMarqueeEnabledProperty);
        set => SetValue(IsMessageMarqueeEnabledProperty, value);
    }

    /// <summary>
    /// Shows a close button at the trailing end of the alert when <see langword="true" />.
    /// Clicking it raises <see cref="CloseRequest" /> and does not hide the alert.
    /// The default is <see langword="false" />.
    /// </summary>
    public bool IsClosable
    {
        get => GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, value);
    }

    /// <summary>
    /// The caller's close icon. When this is <see langword="null" />, the template supplies the default
    /// icon on the visible button without changing this property or its binding.
    /// </summary>
    public PathIcon? CloseIcon
    {
        get => GetValue(CloseIconProperty);
        set => SetValue(CloseIconProperty, value);
    }

    /// <summary>
    /// Template used by a visible close button when no instance icon is supplied. The theme reads
    /// <c>AtomUI.Alert.CloseIconTemplate</c>. Missing and empty templates fall back to <see cref="CloseOutlined" />.
    /// </summary>
    public IIconTemplate? CloseIconTemplate
    {
        get => GetValue(CloseIconTemplateProperty);
        set => SetValue(CloseIconTemplateProperty, value);
    }

    /// <summary>
    /// The title text, initially <see langword="null" />. It wraps unless
    /// <see cref="IsMessageMarqueeEnabled" /> is <see langword="true" />.
    /// It is the XAML content property: a bare text child of an <see cref="Alert" /> element is assigned to it.
    /// </summary>
    [Content]
    public string? Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>
    /// The secondary text below <see cref="Message" />. Blank descriptions occupy no space.
    /// When it is set, the alert switches to the padding, status icon size and message font size of an alert with
    /// a description.
    /// </summary>
    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// The content of the action area at the trailing end of the alert, before the close button.
    /// The area is hidden while the value is <see langword="null" />.
    /// </summary>
    public Control? ExtraAction
    {
        get => GetValue(ExtraActionProperty);
        set => SetValue(ExtraActionProperty, value);
    }

    /// <summary>
    /// The dash pattern of the alert border, as alternating dash and gap lengths in device independent units.
    /// <see langword="null" /> or an empty list paints a solid border.
    /// </summary>
    public IReadOnlyList<double>? StrokeDashArray
    {
        get => GetValue(StrokeDashArrayProperty);
        set => SetValue(StrokeDashArrayProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when the user clicks the close button, which is shown only while <see cref="IsClosable" /> is
    /// <see langword="true" />. The alert keeps its state; hiding it is up to the handler.
    /// </summary>
    public event EventHandler? CloseRequest;

    #endregion

    internal static readonly DirectProperty<Alert, PathIcon?> EffectiveCloseIconProperty =
        AvaloniaProperty.RegisterDirect<Alert, PathIcon?>(nameof(EffectiveCloseIcon), alert => alert.EffectiveCloseIcon);

    internal PathIcon? EffectiveCloseIcon
    {
        get => _effectiveCloseIcon;
        private set => SetAndRaise(EffectiveCloseIconProperty, ref _effectiveCloseIcon, value);
    }

    private PathIcon? _effectiveCloseIcon;
    private INameScope? _parts;

    static Alert()
    {
        IconButton.ClickEvent.AddClassHandler<Alert>(static (alert, e) => alert.HandleButtonClick(e));
    }

    /// <summary>
    /// Keeps the current part names until the template root is removed. Overrides must call the base method.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _parts = e.NameScope;
        VisualChildren.CollectionChanged += HandleTemplateRemoved;
        UpdateCloseIcon();
    }

    /// <summary>
    /// Updates the pseudo-class for the changed content. Overrides must call the base method first.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MessageProperty)
        {
            PseudoClasses.Set(AlertPseudoClass.HasMessage, !string.IsNullOrWhiteSpace(Message));
        }
        else if (change.Property == DescriptionProperty)
        {
            PseudoClasses.Set(AlertPseudoClass.HasDescription, !string.IsNullOrWhiteSpace(Description));
        }
        else if (change.Property == ExtraActionProperty)
        {
            PseudoClasses.Set(AlertPseudoClass.HasExtraAction, ExtraAction is not null);
        }
        else if (change.Property == CloseIconProperty)
        {
            PseudoClasses.Set(AlertPseudoClass.HasCloseIcon, CloseIcon is not null);
            UpdateCloseIcon();
        }
        else if (change.Property == IsClosableProperty ||
                 (change.Property == CloseIconTemplateProperty && CloseIcon is null))
        {
            UpdateCloseIcon();
        }
    }

    private void UpdateCloseIcon()
    {
        EffectiveCloseIcon = IsClosable && _parts?.Find<IconButton>("PART_CloseBtn") is not null
            ? CloseIcon ?? CloseIconTemplate?.Build() ?? new CloseOutlined()
            : null;
    }

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // Detaching can reuse the same template. Only a removed root retires its owner selectors.
        if (e.Action != NotifyCollectionChangedAction.Remove || _parts is null)
        {
            return;
        }

        VisualChildren.CollectionChanged -= HandleTemplateRemoved;
        _parts.Find<Control>("SuccessIcon")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("InfoIcon")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("WarningIcon")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("ErrorIcon")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("MessageLabel")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("DescriptionLabel")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("ExtraActionPresenter")?.ReleaseTemplatedParentTheme();
        _parts.Find<Control>("PART_CloseBtn")?.ReleaseTemplatedParentTheme();
        _parts = null;
        EffectiveCloseIcon = null;
    }

    private void HandleButtonClick(RoutedEventArgs e)
    {
        if (e.Source is IconButton { IsEffectivelyVisible: true, IsEffectivelyEnabled: true } button &&
            IsClosable && this.IsAttachedToVisualTree() &&
            ReferenceEquals(button, _parts?.Find<IconButton>("PART_CloseBtn")))
        {
            CloseRequest?.Invoke(this, EventArgs.Empty);
        }
    }
}

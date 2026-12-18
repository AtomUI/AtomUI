using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Threading;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A dialog that displays a status icon and a configurable set of standard buttons.
/// The default button is OK and dragging is disabled by default.
/// </summary>
public partial class MessageBox : Dialog
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Icon" /> property.
    /// </summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<MessageBox, PathIcon?>(
            nameof(Icon),
            coerce: static (owner, icon) => icon ?? ((MessageBox)owner).GetPresetIcon());

    /// <summary>
    /// Identifies the <see cref="IsIconVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsIconVisibleProperty =
        AvaloniaProperty.Register<MessageBox, bool>(nameof(IsIconVisible), true);

    /// <summary>
    /// Identifies the <see cref="Type" /> property.
    /// </summary>
    public static readonly StyledProperty<MessageBoxKind> TypeProperty =
        AvaloniaProperty.Register<MessageBox, MessageBoxKind>(
            nameof(Type),
            MessageBoxKind.Information,
            validate: static kind => Enum.IsDefined(kind));

    /// <summary>
    /// Identifies the <see cref="OkButtonType" /> property.
    /// </summary>
    public static readonly StyledProperty<ButtonType?> OkButtonTypeProperty =
        AvaloniaProperty.Register<MessageBox, ButtonType?>(nameof(OkButtonType));

    /// <summary>
    /// Identifies the <see cref="OkButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> OkButtonTextProperty =
        AvaloniaProperty.Register<MessageBox, string?>(nameof(OkButtonText));

    /// <summary>
    /// Identifies the <see cref="CancelButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> CancelButtonTextProperty =
        AvaloniaProperty.Register<MessageBox, string?>(nameof(CancelButtonText));

    /// <summary>
    /// Identifies the <see cref="IsCenterOnStartup" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsCenterOnStartupProperty =
        AvaloniaProperty.Register<MessageBox, bool>(nameof(IsCenterOnStartup), true);

    /// <summary>
    /// Gets or sets whether to display the icon. Hiding the icon preserves its value and binding.
    /// </summary>
    public bool IsIconVisible
    {
        get => GetValue(IsIconVisibleProperty);
        set => SetValue(IsIconVisibleProperty, value);
    }

    /// <summary>
    /// Overrides the status icon beside the message. A null value uses the preset for the current
    /// <see cref="Type" />. The preset is created on first presentation.
    /// </summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Selects the preset icon and its color, independently of <see cref="Dialog.StandardButtons" />.
    /// Defaults to <see cref="MessageBoxKind.Information" />.
    /// </summary>
    public MessageBoxKind Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>
    /// Overrides the OK button appearance. A null value follows the standard button rules.
    /// <see cref="Dialog.DefaultStandardButton" /> independently selects the button that Enter activates.
    /// </summary>
    public ButtonType? OkButtonType
    {
        get => GetValue(OkButtonTypeProperty);
        set => SetValue(OkButtonTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the text of the OK button. <see langword="null" /> leaves the localized standard text that the
    /// button box of the dialog provides.
    /// </summary>
    public string? OkButtonText
    {
        get => GetValue(OkButtonTextProperty);
        set => SetValue(OkButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard Cancel button when present.
    /// <see langword="null" /> leaves the localized standard text that the button box of the dialog provides.
    /// </summary>
    public string? CancelButtonText
    {
        get => GetValue(CancelButtonTextProperty);
        set => SetValue(CancelButtonTextProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the message box is centered in the owner area when it is shown. While it is
    /// <see langword="false" />, the message box is placed by <see cref="Dialog.HorizontalOffset" /> and
    /// <see cref="Dialog.VerticalOffset" />. The value is applied to <c>HorizontalStartupLocation</c> and
    /// <c>VerticalStartupLocation</c> at template priority, so a local value on either stays in effect.
    /// </summary>
    public bool IsCenterOnStartup
    {
        get => GetValue(IsCenterOnStartupProperty);
        set => SetValue(IsCenterOnStartupProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal override bool UsesWholeFrameMinimum => true;

    internal override object GetSurfaceContent()
    {
        if (_messageContent is null)
        {
            _messageContent = new MessageBoxContent
            {
                Type            = Type,
                Content         = Content,
                ContentTemplate = ContentTemplate
            };
            CoerceValue(IconProperty);
            _messageContent.StyleIcon = IsIconVisible ? Icon : null;
        }

        return _messageContent;
    }

    internal override IDataTemplate? GetSurfaceContentTemplate()
    {
        return null;
    }

    internal override void ConfigureSurfaceButtons(IReadOnlyList<DialogButton> buttons)
    {
        foreach (var button in buttons)
        {
            switch (button.StandardButtonType)
            {
                case DialogStandardButton.Ok:
                    var primary = DefaultStandardButton ?? DialogButtonBox.ResolveDefaultButton(StandardButtons);
                    button.ButtonType = OkButtonType ?? (primary == DialogStandardButton.Ok
                        ? ButtonType.Primary : ButtonType.Default);
                    ApplyButtonText(button, OkButtonText);
                    break;
                case DialogStandardButton.Cancel:
                    ApplyButtonText(button, CancelButtonText);
                    break;
            }
        }

        base.ConfigureSurfaceButtons(buttons);
    }

    #endregion

    #region 运行时字段

    private MessageBoxContent? _messageContent;
    private PathIcon? _presetIcon;

    #endregion

    static MessageBox()
    {
        IsDragMovableProperty.OverrideDefaultValue<MessageBox>(false);
        StandardButtonsProperty.OverrideDefaultValue<MessageBox>(DialogStandardButton.Ok);
    }

    /// <summary>
    /// Creates an information box with OK as its default action.
    /// </summary>
    public MessageBox()
    {
        // A placement target can host a box that never enters the styled tree. The presenter
        // needs anchor defaults even when no owner ControlTheme is applied.
        Bind(HorizontalStartupLocationProperty, this.GetObservable(IsCenterOnStartupProperty,
            static center => center ? DialogHorizontalAnchor.Center : DialogHorizontalAnchor.Custom),
            BindingPriority.Template);
        Bind(VerticalStartupLocationProperty, this.GetObservable(IsCenterOnStartupProperty,
            static center => center ? DialogVerticalAnchor.Center : DialogVerticalAnchor.Custom),
            BindingPriority.Template);
    }

    /// <summary>
    /// Forwards changes to the current content or buttons.
    /// Overrides must call the base implementation.
    /// </summary>
    /// <param name="change">
    /// The property change to apply.
    /// </param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OkButtonTypeProperty ||
            change.Property == OkButtonTextProperty ||
            change.Property == CancelButtonTextProperty)
        {
            if (SurfaceButtons.Count > 0)
            {
                ConfigureSurfaceButtons(SurfaceButtons);
            }
        }
        else if (_messageContent is { } message)
        {
            if (change.Property == TypeProperty)
            {
                message.Type = Type;
                _presetIcon = null;
                CoerceValue(IconProperty);
            }
            else if (change.Property == IconProperty || change.Property == IsIconVisibleProperty)
            {
                message.StyleIcon = IsIconVisible ? Icon : null;
            }
            else if (change.Property == ContentProperty)
            {
                message.Content = Content;
            }
            else if (change.Property == ContentTemplateProperty)
            {
                message.ContentTemplate = ContentTemplate;
            }
        }
    }

    private static void ApplyButtonText(DialogButton button, string? text)
    {
        if (text is null)
        {
            button.ClearValue(Button.ContentProperty);
        }
        else
        {
            button.Content = text;
        }
    }

    private PathIcon? GetPresetIcon() => _messageContent is null ? null : _presetIcon ??= CreateIcon(Type);

    private static PathIcon? CreateIcon(MessageBoxKind kind) => kind switch
    {
        MessageBoxKind.Normal => null,
        MessageBoxKind.Confirm or MessageBoxKind.Warning => new ExclamationCircleFilled(),
        MessageBoxKind.Information => new InfoCircleFilled(),
        MessageBoxKind.Success => new CheckCircleFilled(),
        MessageBoxKind.Error => new CloseCircleFilled(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    #region 静态方法

    /// <summary>
    /// Shows a message box that is not modal, with a new <typeparamref name="TView" /> as its message. The task
    /// completes when the message box has closed and returns the result of the close. The method can be called
    /// from any thread.
    /// </summary>
    /// <typeparam name="TView">
    /// The type of the control that shows the message. A parameterless constructor creates the instance.
    /// </typeparam>
    /// <typeparam name="TViewModel">
    /// The type of the value assigned to the data context of the message box.
    /// </typeparam>
    /// <param name="dataContext">
    /// The value assigned to <c>DataContext</c> of the message box. May be <see langword="null" />.
    /// </param>
    /// <param name="options">
    /// The initial values of the message box. <see langword="null" /> applies the default of every option.
    /// </param>
    /// <param name="topLevel">
    /// The top level whose overlay layer hosts the message box when
    /// <see cref="MessageBoxOptions.PlacementTarget" /> is <see langword="null" /> or has no overlay layer. When it
    /// is <see langword="null" /> too, the main window or the main view of a single view application is used.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the task and forces an active session to close. A pre-canceled call skips view creation.
    /// </param>
    /// <returns>
    /// The committed result, including a custom value passed to <see cref="Dialog.Done(object)" />,
    /// or <see langword="null" /> after a forced close.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// None of the placement target, the top level, the main window or the main view of a single view application
    /// has an overlay layer.
    /// </exception>
    public static Task<object?> ShowMessageBoxAsync<TView, TViewModel>(
        TViewModel? dataContext,
        MessageBoxOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
        where TView : Control, new()
    {
        return ShowMessageBoxCoreAsync(static () => new TView(), dataContext, options, topLevel,
            isModal: false, cancellationToken);
    }

    /// <summary>
    /// Shows a modal message box, with a new <typeparamref name="TView" /> as its message. The task completes when
    /// the message box has closed and returns the result of the close. The method can be called from any thread.
    /// </summary>
    /// <typeparam name="TView">
    /// The type of the control that shows the message. A parameterless constructor creates the instance.
    /// </typeparam>
    /// <typeparam name="TViewModel">
    /// The type of the value assigned to the data context of the message box.
    /// </typeparam>
    /// <param name="dataContext">
    /// The value assigned to <c>DataContext</c> of the message box. May be <see langword="null" />.
    /// </param>
    /// <param name="options">
    /// The initial values of the message box. <see langword="null" /> applies the default of every option.
    /// </param>
    /// <param name="topLevel">
    /// The top level whose overlay layer hosts the message box when
    /// <see cref="MessageBoxOptions.PlacementTarget" /> is <see langword="null" /> or has no overlay layer. When it
    /// is <see langword="null" /> too, the main window or the main view of a single view application is used.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the task and forces an active session to close. A pre-canceled call skips view creation.
    /// </param>
    /// <returns>
    /// The committed result, including a custom value passed to <see cref="Dialog.Done(object)" />,
    /// or <see langword="null" /> after a forced close.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// None of the placement target, the top level, the main window or the main view of a single view application
    /// has an overlay layer.
    /// </exception>
    public static Task<object?> ShowMessageBoxModalAsync<TView, TViewModel>(
        TViewModel? dataContext,
        MessageBoxOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
        where TView : Control, new()
    {
        return ShowMessageBoxCoreAsync(static () => new TView(), dataContext, options, topLevel,
            isModal: true, cancellationToken);
    }

    /// <summary>
    /// Shows a message box that is not modal, with <paramref name="content" /> as its message. The task completes
    /// when the message box has closed and returns the result of the close. The method can be called from any
    /// thread.
    /// </summary>
    /// <param name="content">
    /// The control shown as the message of the message box.
    /// </param>
    /// <param name="dataContext">
    /// The value assigned to <c>DataContext</c> of the message box. May be <see langword="null" />.
    /// </param>
    /// <param name="options">
    /// The initial values of the message box. <see langword="null" /> applies the default of every option.
    /// </param>
    /// <param name="topLevel">
    /// The top level whose overlay layer hosts the message box when
    /// <see cref="MessageBoxOptions.PlacementTarget" /> is <see langword="null" /> or has no overlay layer. When it
    /// is <see langword="null" /> too, the main window or the main view of a single view application is used.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the task and forces an active session to close. A pre-canceled call skips view creation.
    /// </param>
    /// <returns>
    /// The committed result, including a custom value passed to <see cref="Dialog.Done(object)" />,
    /// or <see langword="null" /> after a forced close.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// None of the placement target, the top level, the main window or the main view of a single view application
    /// has an overlay layer.
    /// </exception>
    public static Task<object?> ShowMessageBoxAsync(
        Control content,
        object? dataContext = null,
        MessageBoxOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
    {
        return ShowMessageBoxCoreAsync(
            () => content,
            dataContext,
            options,
            topLevel,
            isModal: false,
            cancellationToken);
    }

    /// <summary>
    /// Shows a modal message box, with <paramref name="content" /> as its message. The task completes when the
    /// message box has closed and returns the result of the close. The method can be called from any thread.
    /// </summary>
    /// <param name="content">
    /// The control shown as the message of the message box.
    /// </param>
    /// <param name="dataContext">
    /// The value assigned to <c>DataContext</c> of the message box. May be <see langword="null" />.
    /// </param>
    /// <param name="options">
    /// The initial values of the message box. <see langword="null" /> applies the default of every option.
    /// </param>
    /// <param name="topLevel">
    /// The top level whose overlay layer hosts the message box when
    /// <see cref="MessageBoxOptions.PlacementTarget" /> is <see langword="null" /> or has no overlay layer. When it
    /// is <see langword="null" /> too, the main window or the main view of a single view application is used.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the task and forces an active session to close. A pre-canceled call skips view creation.
    /// </param>
    /// <returns>
    /// The committed result, including a custom value passed to <see cref="Dialog.Done(object)" />,
    /// or <see langword="null" /> after a forced close.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// None of the placement target, the top level, the main window or the main view of a single view application
    /// has an overlay layer.
    /// </exception>
    public static Task<object?> ShowMessageBoxModalAsync(
        Control content,
        object? dataContext = null,
        MessageBoxOptions? options = null,
        TopLevel? topLevel = null,
        CancellationToken cancellationToken = default)
    {
        return ShowMessageBoxCoreAsync(
            () => content,
            dataContext,
            options,
            topLevel,
            isModal: true,
            cancellationToken);
    }

    private static async Task<object?> ShowMessageBoxCoreAsync(
        Func<Control> createContent,
        object? dataContext,
        MessageBoxOptions? options,
        TopLevel? topLevel,
        bool isModal,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return await Dispatcher.UIThread.InvokeAsync(() => ShowMessageBoxCoreAsync(
                createContent,
                dataContext,
                options,
                topLevel,
                isModal,
                cancellationToken));
        }

        var overlayLayer = OverlayLayerResolver.ResolveOverlayLayer(options?.PlacementTarget, topLevel, nameof(MessageBox));
        var messageBox = CreateMessageBox(createContent(), options, overlayLayer);
        messageBox.IsModal = isModal;
        try
        {
            return await messageBox.ShowOnceAsync(overlayLayer, dataContext, cancellationToken);
        }
        finally
        {
            messageBox.Icon = null;
        }
    }

    private static MessageBox CreateMessageBox(
        Control content,
        MessageBoxOptions? options,
        Control placementTarget)
    {
        var messageBox = new MessageBox
        {
            Content          = content,
            PlacementTarget  = options?.PlacementTarget ?? placementTarget,
            MotionAnchorMode = options?.PlacementTarget is null
                ? DialogMotionAnchorMode.FallbackPlacementTarget
                : DialogMotionAnchorMode.ExplicitPlacementTarget
        };
        if (options is null)
        {
            return messageBox;
        }

        messageBox.Title                 = options.Title;
        messageBox.IsDragMovable         = options.IsDragMovable;
        messageBox.IsMaskClosable        = options.IsMaskClosable;
        messageBox.Type                  = options.Type;
        messageBox.StandardButtons       = options.StandardButtons;
        messageBox.Icon                  = options.Icon;
        messageBox.IsIconVisible         = options.IsIconVisible;
        messageBox.HorizontalOffset      = options.HorizontalOffset;
        messageBox.VerticalOffset        = options.VerticalOffset;
        messageBox.DialogHostType        = options.HostType;
        messageBox.IsCenterOnStartup     = options.IsCenterOnStartup;
        messageBox.HostWidth             = options.Width;
        messageBox.HostHeight            = options.Height;
        messageBox.HostMinHeight         = options.MinHeight;
        messageBox.HostMaxWidth          = options.MaxWidth;
        messageBox.HostMaxHeight         = options.MaxHeight;
        messageBox.IsConfirmLoading      = options.IsConfirmLoading;
        messageBox.IsLoading             = options.IsLoading;
        messageBox.OkButtonType          = options.OkButtonType;
        messageBox.OkButtonText          = options.OkButtonText;
        messageBox.CancelButtonText      = options.CancelButtonText;
        messageBox.BeforeCloseAsync      = options.BeforeCloseAsync;
        messageBox.DefaultStandardButton = options.DefaultStandardButton;

        messageBox.EscapeStandardButton  = options.EscapeStandardButton;

        if (options.IsMotionEnabled is { } motion)
        {
            messageBox.IsMotionEnabled = motion;
        }
        if (!double.IsNaN(options.MinWidth))
        {
            messageBox.HostMinWidth = options.MinWidth;
        }

        return messageBox;
    }

    #endregion
}

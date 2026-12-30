using AtomUI.Controls;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Controls.Commons;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Logging;
using Avalonia.LogicalTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A float button for desktop applications: an icon button that can carry a description, a badge and a tooltip. An
/// embedded button is laid out by its parent. <see cref="FloatButtonHost" /> creates its own button and floats it in
/// the scoped overlay layer. The description, set through <see cref="Avalonia.Controls.ContentControl" />, is shown
/// only in the Square shape.
/// </summary>
public partial class FloatButton : AbstractFloatButton
{
    /// <summary>
    /// Identifies the <see cref="NavigateUri" /> property.
    /// </summary>
    public static readonly StyledProperty<Uri?> NavigateUriProperty =
        AbstractHyperLinkButton.NavigateUriProperty.AddOwner<FloatButton>();

    /// <summary>
    /// The address to open after an unhandled click. A non-null command takes precedence,
    /// even when it cannot execute. The default is <see langword="null" />.
    /// </summary>
    public Uri? NavigateUri
    {
        get => GetValue(NavigateUriProperty);
        set => SetValue(NavigateUriProperty, value);
    }

    /// <summary>
    /// The label token of the count badge part, <c>TextColor</c> of the count badge, which the fill of an instance
    /// badge color is fitted for.
    /// </summary>
    private protected override object? BadgeLabelTokenKey => CountBadgeTokenKey.TextColor;

    private FloatButtonAppearanceBinding? _themeInputs;

    /// <summary>
    /// Called when the button is attached to a logical tree. It creates the binding that reads the outline tokens of
    /// the active theme and writes the resulting values to the attached properties of
    /// <c>FloatButtonAppearanceBinding</c>, which the theme of the button reads. Overrides must call the base
    /// implementation, otherwise the button ignores the outline look.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        _themeInputs = new FloatButtonAppearanceBinding(this);
    }

    /// <summary>
    /// Called when the button is detached from its logical tree. It disposes the binding created in
    /// <see cref="OnAttachedToLogicalTree" />, which stops the theme subscription and clears the attached values.
    /// Overrides must call the base implementation, otherwise the button stays subscribed to theme changes.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        _themeInputs?.Dispose();
        _themeInputs = null;
        base.OnDetachedFromLogicalTree(e);
    }

    /// <inheritdoc />
    private protected override Control CreateBadge() =>
        IsDotBadge ? new DotBadgeAdorner() : new CountBadgeAdorner();

    private WeakReference<FloatButton>? _navigationTarget;
    private RoutedEventArgs? _activation;
    private bool _isActivatingLink;

    static FloatButton()
    {
        // Avalonia owns the click route and command execution. Keep the args only until
        // OnClick returns so an ancestor can still cancel the default action.
        ClickEvent.AddClassHandler<FloatButton>(static (button, args) =>
        {
            if (button._isActivatingLink && ReferenceEquals(args.Source, button))
            {
                button._activation ??= args;
            }
        });
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == NavigateUriProperty || change.Property == CommandProperty ||
            change.Property == IsEffectivelyEnabledProperty)
        {
            _navigationTarget = null;
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _navigationTarget = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnClick()
    {
        if (!IsEffectivelyEnabled || Command is not null || NavigateUri is not { } uri || this.GetOwningTopLevel() is null)
        {
            base.OnClick();
            return;
        }

        var target = _navigationTarget ??= new WeakReference<FloatButton>(this);
        var previous = _activation;
        var wasActivating = _isActivatingLink;
        _isActivatingLink = true;
        _activation = null;
        try
        {
            base.OnClick();
            if (_activation is { Handled: false } && target == _navigationTarget)
            {
                Dispatcher.Post(() => Launch(target, uri));
            }
        }
        finally
        {
            _activation = previous;
            _isActivatingLink = wasActivating;
        }
    }

    private static void Launch(WeakReference<FloatButton> target, Uri uri)
    {
        if (target.TryGetTarget(out var button) && button._navigationTarget == target &&
            button.GetOwningTopLevel() is { } topLevel)
        {
            _ = LaunchAsync(topLevel, uri);
        }
    }

    private static async Task LaunchAsync(TopLevel topLevel, Uri uri)
    {
        try
        {
            await topLevel.Launcher.LaunchUriAsync(uri);
        }
        catch (Exception exception)
        {
            Logger.TryGet(LogEventLevel.Warning, AtomUILogArea.Control)?.Log(null, "Link launch failed: {Exception}", exception);
        }
    }
}

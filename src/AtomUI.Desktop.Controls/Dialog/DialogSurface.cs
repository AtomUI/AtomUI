using AtomUI.Desktop.Controls.Primitives;
using System.Collections.Specialized;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Rendering.Composition;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

internal sealed class DialogSurfaceCloseRequestedEventArgs : EventArgs
{
    internal object? Result { get; }
    internal DialogCloseReason Reason { get; }
    internal DialogButton SourceButton { get; }

    internal DialogSurfaceCloseRequestedEventArgs(
        object? result,
        DialogCloseReason reason,
        DialogButton sourceButton)
    {
        Result = result;
        Reason = reason;
        SourceButton = sourceButton;
    }
}

internal sealed partial class DialogSurface : ContentControl, IDisposable
{
    #region 内部属性定义

    internal static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<DialogSurface, string?>(nameof(Title));

    internal static readonly StyledProperty<PathIcon?> TitleIconProperty =
        AvaloniaProperty.Register<DialogSurface, PathIcon?>(nameof(TitleIcon));

    internal static readonly StyledProperty<bool> IsHeaderVisibleProperty =
        AvaloniaProperty.Register<DialogSurface, bool>(nameof(IsHeaderVisible), true);

    internal static readonly StyledProperty<bool> IsClosableProperty =
        Dialog.IsClosableProperty.AddOwner<DialogSurface>();

    internal static readonly StyledProperty<bool> IsMaximizableProperty =
        Dialog.IsMaximizableProperty.AddOwner<DialogSurface>();

    internal static readonly StyledProperty<bool> IsResizableProperty =
        Dialog.IsResizableProperty.AddOwner<DialogSurface>();

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        Dialog.IsMotionEnabledProperty.AddOwner<DialogSurface>();

    internal static readonly StyledProperty<bool> IsLoadingProperty =
        Dialog.IsLoadingProperty.AddOwner<DialogSurface>();

    internal static readonly StyledProperty<bool> IsConfirmLoadingProperty =
        Dialog.IsConfirmLoadingProperty.AddOwner<DialogSurface>();

    internal static readonly StyledProperty<bool> IsFooterVisibleProperty =
        Dialog.IsFooterVisibleProperty.AddOwner<DialogSurface>();

    internal static readonly StyledProperty<DialogStandardButton> StandardButtonsProperty =
        Dialog.StandardButtonsProperty.AddOwner<DialogSurface>();

    internal static readonly StyledProperty<DialogStandardButton?> DefaultStandardButtonProperty =
        Dialog.DefaultStandardButtonProperty.AddOwner<DialogSurface>();

    internal static readonly StyledProperty<DialogStandardButton?> EscapeStandardButtonProperty =
        Dialog.EscapeStandardButtonProperty.AddOwner<DialogSurface>();

    internal static readonly DirectProperty<DialogSurface, bool> IsEffectiveFooterVisibleProperty =
        AvaloniaProperty.RegisterDirect<DialogSurface, bool>(
            nameof(IsEffectiveFooterVisible),
            surface => surface.IsEffectiveFooterVisible);

    internal static readonly DirectProperty<DialogSurface, bool> IsDialogMaximizedProperty =
        AvaloniaProperty.RegisterDirect<DialogSurface, bool>(
            nameof(IsDialogMaximized),
            surface => surface.IsDialogMaximized);

    internal static readonly StyledProperty<double> ContentViewportMinWidthProperty =
        AvaloniaProperty.Register<DialogSurface, double>(nameof(ContentViewportMinWidth));

    internal static readonly StyledProperty<double> ContentViewportMinHeightProperty =
        AvaloniaProperty.Register<DialogSurface, double>(nameof(ContentViewportMinHeight));

    internal string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    internal PathIcon? TitleIcon
    {
        get => GetValue(TitleIconProperty);
        set => SetValue(TitleIconProperty, value);
    }

    internal bool IsHeaderVisible
    {
        get => GetValue(IsHeaderVisibleProperty);
        set => SetValue(IsHeaderVisibleProperty, value);
    }

    internal bool IsClosable
    {
        get => GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, value);
    }

    internal bool IsMaximizable
    {
        get => GetValue(IsMaximizableProperty);
        set => SetValue(IsMaximizableProperty, value);
    }

    internal bool IsResizable
    {
        get => GetValue(IsResizableProperty);
        set => SetValue(IsResizableProperty, value);
    }

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal bool IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    internal bool IsConfirmLoading
    {
        get => GetValue(IsConfirmLoadingProperty);
        set => SetValue(IsConfirmLoadingProperty, value);
    }

    internal bool IsFooterVisible
    {
        get => GetValue(IsFooterVisibleProperty);
        set => SetValue(IsFooterVisibleProperty, value);
    }

    internal DialogStandardButton StandardButtons
    {
        get => GetValue(StandardButtonsProperty);
        set => SetValue(StandardButtonsProperty, value);
    }

    internal DialogStandardButton? DefaultStandardButton
    {
        get => GetValue(DefaultStandardButtonProperty);
        set => SetValue(DefaultStandardButtonProperty, value);
    }

    internal DialogStandardButton? EscapeStandardButton
    {
        get => GetValue(EscapeStandardButtonProperty);
        set => SetValue(EscapeStandardButtonProperty, value);
    }

    private bool _isEffectiveFooterVisible;

    internal bool IsEffectiveFooterVisible
    {
        get => _isEffectiveFooterVisible;
        private set => SetAndRaise(IsEffectiveFooterVisibleProperty, ref _isEffectiveFooterVisible, value);
    }

    private bool _isDialogMaximized;

    internal bool IsDialogMaximized
    {
        get => _isDialogMaximized;
        set => SetAndRaise(IsDialogMaximizedProperty, ref _isDialogMaximized, value);
    }

    internal double ContentViewportMinWidth
    {
        get => GetValue(ContentViewportMinWidthProperty);
        set => SetValue(ContentViewportMinWidthProperty, value);
    }

    internal double ContentViewportMinHeight
    {
        get => GetValue(ContentViewportMinHeightProperty);
        set => SetValue(ContentViewportMinHeightProperty, value);
    }

    internal DialogButtonBox? ButtonBox { get; private set; }
    internal OverlayDialogHeader? Header { get; private set; }
    internal OverlayDialogResizer? Resizer { get; private set; }
    internal Control? SurfaceContentLayer { get; private set; }

    #endregion

    #region 内部协作 API

    internal event EventHandler<DialogSurfaceCloseRequestedEventArgs>? CloseRequested;
    internal event EventHandler? HostCloseRequested;
    internal event EventHandler? MaximizeRequested;
    internal event EventHandler? RestoreRequested;
    internal event EventHandler<OverlayDialogResizeEventArgs>? ResizeStarted;
    internal event EventHandler<OverlayDialogResizeEventArgs>? ResizeRequested;
    internal event EventHandler<OverlayDialogResizeEventArgs>? ResizeCompleted;
    internal event EventHandler<PointerPressedEventArgs>? HeaderPointerPressed;
    internal event EventHandler<PointerEventArgs>? HeaderPointerMoved;
    internal event EventHandler<PointerReleasedEventArgs>? HeaderPointerReleased;
    internal event EventHandler? StructuralMinimumChanged;


    internal Size MeasureStructuralMinimum()
    {
        var headerSize = default(Size);
        if (IsHeaderVisible && Header is { IsVisible: true } header)
        {
            header.Measure(Size.Infinity);
            headerSize = header.DesiredSize;
        }

        var footerSize = default(Size);
        if (IsEffectiveFooterVisible)
        {
            var footer = (Control?)_footerFrame ?? ButtonBox;
            if (footer is { IsVisible: true })
            {
                footer.Measure(Size.Infinity);
                footerSize = footer.DesiredSize;
            }
        }

        // Each terminal decides what its MinWidth / MinHeight Tokens size (Dialog.UsesWholeFrameMinimum): the Dialog
        // Tokens are the content viewport baseline (frame = Token + padding + border, 248 by default); MessageBox sizes the
        // whole frame (frame = max(Token, padding + border), 410 by default, like antd's confirm `width` 416).
        var contentPadding = _contentFrame?.Padding ?? default;
        var contentBorder = _contentFrame?.BorderThickness ?? default;
        var horizontalChrome = contentPadding.Left + contentPadding.Right + contentBorder.Left + contentBorder.Right;
        var verticalChrome = contentPadding.Top + contentPadding.Bottom + contentBorder.Top + contentBorder.Bottom;
        var contentWidth = _dialog.UsesWholeFrameMinimum
            ? Math.Max(NormalizeViewportMinimum(ContentViewportMinWidth), horizontalChrome)
            : NormalizeViewportMinimum(ContentViewportMinWidth) + horizontalChrome;
        var contentHeight = _dialog.UsesWholeFrameMinimum
            ? Math.Max(NormalizeViewportMinimum(ContentViewportMinHeight), verticalChrome)
            : NormalizeViewportMinimum(ContentViewportMinHeight) + verticalChrome;

        return new Size(
            Math.Max(contentWidth, Math.Max(headerSize.Width, footerSize.Width)),
            contentHeight + headerSize.Height + footerSize.Height);
    }

    internal bool TryHandleShortcut(Key key)
    {
        if (key is not (Key.Enter or Key.Escape))
        {
            return false;
        }

        // Avalonia registers IsDefault and IsCancel handlers on the input root. Consume even an unassigned
        // shortcut here so it cannot reach a button in a lower dialog or the owner window.
        if (ButtonBox is null || !IsEffectiveFooterVisible || _dialog.IsConfirmLoading)
        {
            return true;
        }

        var enter = key == Key.Enter;
        var configured = enter ? ButtonBox.DefaultStandardButton : ButtonBox.EscapeStandardButton;
        if (configured is null)
        {
            foreach (var button in ButtonBox.EffectiveButtons)
            {
                if (ButtonBox.CustomButtons.Contains(button) && (enter ? button.IsDefault : button.IsCancel) &&
                    CanInvokeShortcut(button))
                {
                    button.InvokeShortcut();
                    return true;
                }
            }
        }

        var standard = enter ? ButtonBox.EffectiveDefaultButton : ButtonBox.EffectiveEscapeButton;
        if (standard != DialogStandardButton.None)
        {
            foreach (var button in ButtonBox.EffectiveButtons)
            {
                if (button.StandardButtonType == standard && !ButtonBox.CustomButtons.Contains(button) &&
                    CanInvokeShortcut(button))
                {
                    button.InvokeShortcut();
                    break;
                }
            }
        }

        return true;
    }

    private static bool CanInvokeShortcut(DialogButton button) =>
        button.IsEffectivelyVisible && button.IsEffectivelyEnabled && !button.IsLoading;

    #endregion

    // The dialog terminals (Dialog, MessageBox) declare these AbstractDialogToken fields; the surface maps them itself
    // because a dialog opened through a placement target is never styled in a tree and cannot pass them down.
    private static PartTokenMapping[]? s_ownerInputs;

    // Built on first use: the input properties live in another partial file, so a static initializer cannot see them as assigned.
    private static PartTokenMapping[] OwnerInputs => s_ownerInputs ??=
    [
        new(HeaderBackgroundProperty, "HeaderBg"),
        new(HeaderBottomMarginProperty, "HeaderMarginBottom"),
        new(LogoSizeProperty, "LogoSize"),
        new(HeaderFontSizeProperty, "HeaderFontSize"),
        new(HeaderForegroundProperty, "HeaderColor"),
        new(ContentBackgroundProperty, "ContentBg"),
        new(HeaderPaddingProperty, "HeaderPadding"),
        new(ContentPaddingProperty, "ContentPadding"),
        new(WindowContentPaddingProperty, "WindowContentPadding"),
        new(FooterBackgroundProperty, "FooterBg"),
        new(FooterPaddingProperty, "FooterPadding"),
        new(FooterTopMarginProperty, "FooterMarginTop"),
        new(CloseButtonSizeProperty, "CloseBtnSize"),
        new(DefaultViewportMinHeightProperty, "MinHeight"),
        new(DefaultViewportMinWidthProperty, "MinWidth"),
        new(ButtonGroupSpacingProperty, "ButtonGroupSpacing"),
        new(LoadingIndicatorMarginProperty, "LoadingIndicatorMargin")
    ];

    private readonly Dialog _dialog;
    private readonly CompositeDisposable _bindings = new();
    private readonly Dictionary<DialogButton, IDisposable> _confirmLoadingBindings = new();
    private IReadOnlyList<DialogButton> _synchronizedButtons = Array.Empty<DialogButton>();
    private Border? _contentFrame;
    private Border? _footerFrame;
    private bool _isStructuralMinimumDirty;
    private Size? _lastStructuralMinimum;

    static DialogSurface()
    {
        AffectsMeasure<DialogSurface>(ContentViewportMinWidthProperty, ContentViewportMinHeightProperty);
    }

    internal DialogSurface(Dialog dialog)
    {
        _dialog = dialog;
        // Presenters create this surface across visual roots at runtime; AXAML cannot reference that Dialog instance.
        // The existing lifetime owner releases this forwarding together with the other presenter bindings.
        _bindings.Add(TokenOwnerForwarding.Forward(dialog, this));
        _bindings.Add(PartTokenBinder.Bind(this, dialog, null, OwnerInputs));
        Focusable = true;
        _bindings.Add(Bind(
            ContentProperty,
            dialog.GetObservable(Dialog.ContentProperty).Select(_ => dialog.GetSurfaceContent())));
        _bindings.Add(Bind(
            ContentTemplateProperty,
            dialog.GetObservable(Dialog.ContentTemplateProperty).Select(_ => dialog.GetSurfaceContentTemplate())));
        _bindings.Add(Bind(TitleProperty, dialog.GetObservable(Dialog.TitleProperty)));
        _bindings.Add(Bind(TitleIconProperty, dialog.GetObservable(Dialog.TitleIconProperty)));
        _bindings.Add(Bind(IsClosableProperty, dialog.GetObservable(Dialog.IsClosableProperty)));
        _bindings.Add(Bind(IsMaximizableProperty, dialog.GetObservable(Dialog.IsMaximizableProperty)));
        _bindings.Add(Bind(IsResizableProperty, dialog.GetObservable(Dialog.IsResizableProperty)));
        _bindings.Add(Bind(IsMotionEnabledProperty, dialog.GetObservable(Dialog.IsMotionEnabledProperty)));
        _bindings.Add(Bind(IsLoadingProperty, dialog.GetObservable(Dialog.IsLoadingProperty)));
        _bindings.Add(Bind(IsConfirmLoadingProperty, dialog.GetObservable(Dialog.IsConfirmLoadingProperty)));
        _bindings.Add(Bind(IsFooterVisibleProperty, dialog.GetObservable(Dialog.IsFooterVisibleProperty)));
        _bindings.Add(Bind(StandardButtonsProperty, dialog.GetObservable(Dialog.StandardButtonsProperty)));
        _bindings.Add(Bind(DefaultStandardButtonProperty, dialog.GetObservable(Dialog.DefaultStandardButtonProperty)));
        _bindings.Add(Bind(EscapeStandardButtonProperty, dialog.GetObservable(Dialog.EscapeStandardButtonProperty)));
        dialog.CustomButtons.CollectionChanged += HandleCustomButtonsChanged;
        _bindings.Add(Disposable.Create(() => dialog.CustomButtons.CollectionChanged -= HandleCustomButtonsChanged));
        UpdateEffectiveFooterVisibility();
    }

    public void Dispose()
    {
        if (_bindings.IsDisposed)
        {
            return;
        }

        try
        {
            // Keep the content mounted until the exit motion ends. Both hosts may also dispose
            // a surface after a failed close, so disconnect its composition tree only once.
            foreach (var visual in this.GetVisualDescendants().Prepend(this))
            {
                if (ElementComposition.GetElementVisual(visual) is CompositionContainerVisual compositionVisual)
                {
                    compositionVisual.Children.RemoveAll();
                }
            }
        }
        finally
        {
            ReleaseTemplateParts();
            _bindings.Dispose();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsKeyboardFocusWithinProperty)
        {
            foreach (var button in _synchronizedButtons)
            {
                button.SetShortcutScopeActive(IsKeyboardFocusWithin);
            }
        }
        if (change.Property == IsLoadingProperty || change.Property == IsFooterVisibleProperty ||
            change.Property == StandardButtonsProperty)
        {
            UpdateEffectiveFooterVisibility();
        }
        if (change.Property == TitleProperty ||
            change.Property == TitleIconProperty ||
            change.Property == IsHeaderVisibleProperty ||
            change.Property == IsClosableProperty ||
            change.Property == IsMaximizableProperty ||
            change.Property == IsEffectiveFooterVisibleProperty ||
            change.Property == ContentViewportMinWidthProperty ||
            change.Property == ContentViewportMinHeightProperty)
        {
            InvalidateStructuralMinimum();
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var measuredSize = base.MeasureOverride(availableSize);
        if (_isStructuralMinimumDirty)
        {
            _isStructuralMinimumDirty = false;
            var structuralMinimum = MeasureStructuralMinimum();
            if (_lastStructuralMinimum != structuralMinimum)
            {
                _lastStructuralMinimum = structuralMinimum;
                StructuralMinimumChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        return measuredSize;
    }

    protected override void OnMeasureInvalidated()
    {
        _isStructuralMinimumDirty = true;
        base.OnMeasureInvalidated();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        VisualChildren.CollectionChanged += HandleTemplateRemoved;
        ButtonBox = e.NameScope.Find<DialogButtonBox>("PART_ButtonBox");
        Header = e.NameScope.Find<OverlayDialogHeader>("PART_Header");
        Resizer = e.NameScope.Find<OverlayDialogResizer>("PART_Resizer");
        SurfaceContentLayer = e.NameScope.Find<Control>("PART_SurfaceContentLayer");
        _contentFrame = e.NameScope.Find<Border>("ContentFrame");
        _footerFrame = e.NameScope.Find<Border>("FooterFrame");
        if (ButtonBox is not null)
        {
            ButtonBox.Clicked += HandleButtonClicked;
            ButtonBox.EffectiveButtonsChanged += HandleEffectiveButtonsChanged;
            ButtonBox.UseCustomButtons(_dialog.CustomButtons);
        }

        if (Header is not null)
        {
            Header.CloseRequest += HandleHeaderCloseRequest;
            Header.MaximizeRequest += HandleHeaderMaximizeRequest;
            Header.NormalizeRequest += HandleHeaderNormalizeRequest;
            Header.PointerPressed += HandleHeaderPointerPressed;
            Header.PointerMoved += HandleHeaderPointerMoved;
            Header.PointerReleased += HandleHeaderPointerReleased;
        }
        if (Resizer is not null)
        {
            Resizer.AboutToResize += HandleResizeStarted;
            Resizer.ResizeRequest += HandleResizeRequest;
            Resizer.ResizeCompleted += HandleResizeCompleted;
        }

        InvalidateStructuralMinimum();
    }

    private void HandleCustomButtonsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UpdateEffectiveFooterVisibility();
    }

    private void HandleButtonClicked(object? sender, DialogButtonClickedEventArgs e)
    {
        if (!_dialog.NotifySurfaceButtonClicked(e.SourceButton))
        {
            return;
        }

        if (e.SourceButton.Role is DialogButtonRole.AcceptRole or
            DialogButtonRole.YesRole or
            DialogButtonRole.ApplyRole or
            DialogButtonRole.ResetRole)
        {
            CloseRequested?.Invoke(this,
                new DialogSurfaceCloseRequestedEventArgs(
                    null,
                    DialogCloseReason.Accepted,
                    e.SourceButton));
        }
        else if (e.SourceButton.Role is DialogButtonRole.RejectRole or DialogButtonRole.NoRole)
        {
            CloseRequested?.Invoke(this,
                new DialogSurfaceCloseRequestedEventArgs(
                    null,
                    DialogCloseReason.Rejected,
                    e.SourceButton));
        }
    }

    private void HandleHeaderCloseRequest(object? sender, EventArgs e)
    {
        HostCloseRequested?.Invoke(this, EventArgs.Empty);
    }

    private void HandleHeaderMaximizeRequest(object? sender, EventArgs e)
    {
        MaximizeRequested?.Invoke(this, EventArgs.Empty);
    }

    private void HandleHeaderNormalizeRequest(object? sender, EventArgs e)
    {
        RestoreRequested?.Invoke(this, EventArgs.Empty);
    }

    private void HandleResizeRequest(object? sender, OverlayDialogResizeEventArgs e)
    {
        ResizeRequested?.Invoke(this, e);
    }

    private void HandleResizeStarted(object? sender, OverlayDialogResizeEventArgs e)
    {
        ResizeStarted?.Invoke(this, e);
    }

    private void HandleResizeCompleted(object? sender, OverlayDialogResizeEventArgs e)
    {
        ResizeCompleted?.Invoke(this, e);
    }

    private void HandleHeaderPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        HeaderPointerPressed?.Invoke(this, e);
    }

    private void HandleHeaderPointerMoved(object? sender, PointerEventArgs e)
    {
        HeaderPointerMoved?.Invoke(this, e);
    }

    private void HandleHeaderPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        HeaderPointerReleased?.Invoke(this, e);
    }

    private void HandleEffectiveButtonsChanged(object? sender, EventArgs e)
    {
        if (ButtonBox is null)
        {
            return;
        }

        var buttons = ButtonBox.EffectiveButtons;
        foreach (var previous in _synchronizedButtons)
        {
            if (!buttons.Contains(previous))
            {
                ReleaseButton(previous);
            }
        }
        foreach (var button in buttons)
        {
            if (!_synchronizedButtons.Contains(button))
            {
                button.SetShortcutScopeActive(IsKeyboardFocusWithin);
                button.PropertyChanged += HandleButtonLayoutChanged;
            }

            if (button.Role is DialogButtonRole.AcceptRole or DialogButtonRole.YesRole or DialogButtonRole.ApplyRole)
            {
                // Role and membership are dynamic. A template selector cannot reach user-supplied
                // buttons across the presenter root. Release the binding on removal or role change.
                if (!_confirmLoadingBindings.ContainsKey(button))
                {
                    _confirmLoadingBindings.Add(button, button.Bind(Button.IsLoadingProperty,
                        this.GetObservable(IsConfirmLoadingProperty), Avalonia.Data.BindingPriority.Template));
                }
            }
            else if (_confirmLoadingBindings.Remove(button, out var binding))
            {
                binding.Dispose();
            }
        }

        if (!buttons.SequenceEqual(_synchronizedButtons))
        {
            _dialog.ReleaseSurfaceButtons(_synchronizedButtons);
            _synchronizedButtons = buttons.ToArray();
        }
        if (_synchronizedButtons.Count != 0)
        {
            _dialog.ConfigureSurfaceButtons(_synchronizedButtons);
        }
        InvalidateStructuralMinimum();
    }

    private void HandleButtonLayoutChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Button.ContentProperty || e.Property == IsVisibleProperty)
        {
            InvalidateStructuralMinimum();
        }
    }

    private void ReleaseButton(DialogButton button)
    {
        button.PropertyChanged -= HandleButtonLayoutChanged;
        button.SetShortcutScopeActive(true);
        if (_confirmLoadingBindings.Remove(button, out var binding))
        {
            binding.Dispose();
        }
    }

    private static double NormalizeViewportMinimum(double value)
    {
        return double.IsFinite(value) ? Math.Max(0, value) : 0;
    }

    private void InvalidateStructuralMinimum()
    {
        _isStructuralMinimumDirty = true;
        InvalidateMeasure();
    }

    private void UpdateEffectiveFooterVisibility()
    {
        IsEffectiveFooterVisible = IsFooterVisible &&
                                   !IsLoading &&
                                   (StandardButtons != DialogStandardButton.None || _dialog.CustomButtons.Count > 0);
    }

    private void ReleaseButtonBox()
    {
        _dialog.ReleaseSurfaceButtons(_synchronizedButtons);
        foreach (var button in _synchronizedButtons)
        {
            ReleaseButton(button);
        }
        _synchronizedButtons = Array.Empty<DialogButton>();
        if (ButtonBox is null)
        {
            return;
        }

        ButtonBox.Clicked -= HandleButtonClicked;
        ButtonBox.EffectiveButtonsChanged -= HandleEffectiveButtonsChanged;
        ButtonBox.ReleaseButtons();
        ButtonBox = null;
    }

    private void ReleaseHeader()
    {
        if (Header is null)
        {
            return;
        }

        Header.CloseRequest -= HandleHeaderCloseRequest;
        Header.MaximizeRequest -= HandleHeaderMaximizeRequest;
        Header.NormalizeRequest -= HandleHeaderNormalizeRequest;
        Header.PointerPressed -= HandleHeaderPointerPressed;
        Header.PointerMoved -= HandleHeaderPointerMoved;
        Header.PointerReleased -= HandleHeaderPointerReleased;
        Header = null;
    }

    private void ReleaseResizer()
    {
        if (Resizer is null)
        {
            return;
        }

        Resizer.AboutToResize -= HandleResizeStarted;
        Resizer.ResizeRequest -= HandleResizeRequest;
        Resizer.ResizeCompleted -= HandleResizeCompleted;
        Resizer = null;
    }

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs change)
    {
        if (change.Action == NotifyCollectionChangedAction.Remove)
        {
            ReleaseTemplateParts();
        }
    }

    private void ReleaseTemplateParts()
    {
        VisualChildren.CollectionChanged -= HandleTemplateRemoved;
        ReleaseButtonBox();
        ReleaseHeader();
        ReleaseResizer();
        SurfaceContentLayer = null;
        _footerFrame = null;
        _contentFrame = null;
    }
}

using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal class OverlayDialogHeader : TemplatedControl, IMotionAwareControl
{
    #region 公共属性定义

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<OverlayDialogHeader, string?>(nameof(Title));

    public static readonly StyledProperty<PathIcon?> LogoProperty =
        AvaloniaProperty.Register<OverlayDialogHeader, PathIcon?>(nameof(Logo));

    public static readonly StyledProperty<double> TitleFontSizeProperty =
        AvaloniaProperty.Register<OverlayDialogHeader, double>(nameof(TitleFontSize), defaultValue: 14);

    public static readonly StyledProperty<FontWeight> TitleFontWeightProperty =
        AvaloniaProperty.Register<OverlayDialogHeader, FontWeight>(nameof(TitleFontWeight), defaultValue: FontWeight.Bold);

    public static readonly StyledProperty<bool> IsMaximizeButtonEnabledProperty =
        AvaloniaProperty.Register<OverlayDialogHeader, bool>(nameof(IsMaximizeButtonEnabled), defaultValue: false);

    public static readonly StyledProperty<bool> IsCloseButtonEnabledProperty =
        AvaloniaProperty.Register<OverlayDialogHeader, bool>(nameof(IsCloseButtonEnabled), defaultValue: true);

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<OverlayDialogHeader>();

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public PathIcon? Logo
    {
        get => GetValue(LogoProperty);
        set => SetValue(LogoProperty, value);
    }

    public double TitleFontSize
    {
        get => GetValue(TitleFontSizeProperty);
        set => SetValue(TitleFontSizeProperty, value);
    }

    public FontWeight TitleFontWeight
    {
        get => GetValue(TitleFontWeightProperty);
        set => SetValue(TitleFontWeightProperty, value);
    }

    public bool IsMaximizeButtonEnabled
    {
        get => GetValue(IsMaximizeButtonEnabledProperty);
        set => SetValue(IsMaximizeButtonEnabledProperty, value);
    }

    public bool IsCloseButtonEnabled
    {
        get => GetValue(IsCloseButtonEnabledProperty);
        set => SetValue(IsCloseButtonEnabledProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<OverlayDialogHeader, bool> IsDialogMaximizedProperty =
        AvaloniaProperty.RegisterDirect<OverlayDialogHeader, bool>(
            nameof(IsDialogMaximized),
            o => o.IsDialogMaximized,
            (o, v) => o.IsDialogMaximized = v);

    private bool _isDialogMaximized;

    internal bool IsDialogMaximized
    {
        get => _isDialogMaximized;
        set => SetAndRaise(IsDialogMaximizedProperty, ref _isDialogMaximized, value);
    }

    #endregion

    #region 内部协作 API

    internal event EventHandler? CloseRequest;
    internal event EventHandler? MaximizeRequest;
    internal event EventHandler? NormalizeRequest;

    #endregion

    private DialogCaptionButton? _maximizeButton;
    private DialogCaptionButton? _closeButton;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_closeButton is not null)
        {
            _closeButton.Click -= HandleCloseButtonClicked;
        }

        if (_maximizeButton is not null)
        {
            _maximizeButton.Click -= HandleMaximizeButtonClicked;
        }

        _closeButton    = e.NameScope.Find<DialogCaptionButton>("PART_CloseButton");
        _maximizeButton = e.NameScope.Find<DialogCaptionButton>("PART_MaximizeButton");

        if (_closeButton is not null)
        {
            _closeButton.Click += HandleCloseButtonClicked;
        }

        if (_maximizeButton is not null)
        {
            _maximizeButton.Click += HandleMaximizeButtonClicked;
        }
    }

    private void HandleMaximizeButtonClicked(object? sender, RoutedEventArgs args)
    {
        if (sender is DialogCaptionButton captionButton)
        {
            if (!captionButton.IsChecked)
            {
                MaximizeRequest?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                NormalizeRequest?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void HandleCloseButtonClicked(object? sender, RoutedEventArgs e)
    {
        CloseRequest?.Invoke(this, EventArgs.Empty);
    }

}

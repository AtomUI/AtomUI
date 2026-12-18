using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Presents the outcome of an operation with a status icon or illustration, optional actions and details.
/// The desktop theme supplies the icon size, color and title typography.
/// </summary>
public partial class Result : AbstractResult
{
    #region 内部属性定义

    internal static readonly StyledProperty<bool> UseStatusIconTokensProperty =
        AvaloniaProperty.Register<Result, bool>(nameof(UseStatusIconTokens));

    internal bool UseStatusIconTokens
    {
        get => GetValue(UseStatusIconTokensProperty);
        set => SetValue(UseStatusIconTokensProperty, value);
    }

    #endregion

    private const int IconSize = 0;
    private const int IconColor = 1;

    private OwnerTokenSet? _iconTokens;
    private ContentPresenter? _statusIconPresenter;
    private (IDisposable? Width, IDisposable? Height) _iconSizeValues;
    private (IDisposable? Foreground, IDisposable? Fill, IDisposable? Stroke) _iconBrushValues;

    /// <summary>
    /// Replaces the icon presenter and releases the previous child's theme values.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleaseIconPresenter();
        base.OnApplyTemplate(e);
        _statusIconPresenter = e.NameScope.Find<ContentPresenter>("PART_StatusIconPresenter");
        if (_statusIconPresenter is not null)
        {
            _statusIconPresenter.PropertyChanged += HandleIconPresenterChanged;
            UpdateStatusIcon();
        }
    }

    /// <summary>
    /// Updates the active color even when two statuses share the same custom icon.
    /// Overrides must call the base implementation.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == UseStatusIconTokensProperty)
        {
            UpdateStatusIcon();
        }
        else if (change.Property == StatusProperty && Icon is not null)
        {
            // The presenter keeps the same child when only the status of a custom icon changes.
            _iconTokens?.SetResourceKey(IconColor, GetIconColorKey());
        }
    }

    /// <summary>
    /// Resolves the current theme for a reused presenter. Overrides must call the base implementation.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateStatusIcon();
    }

    /// <summary>
    /// Releases the icon's resource subscription and template values. Overrides must call the base implementation.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ReleaseIconValues();
        base.OnDetachedFromVisualTree(e);
    }

    private void ReleaseIconPresenter()
    {
        if (_statusIconPresenter is not null)
        {
            _statusIconPresenter.PropertyChanged -= HandleIconPresenterChanged;
            _statusIconPresenter = null;
            ReleaseIconValues();
        }
    }

    private void HandleIconPresenterChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ContentPresenter.ChildProperty)
        {
            UpdateStatusIcon();
        }
        else if (change.Property == TemplatedParentProperty && _statusIconPresenter?.TemplatedParent is null)
        {
            ReleaseIconPresenter();
        }
    }

    private ResultTokenKey GetIconColorKey() => Status switch
    {
        ResultStatus.Success or ResultStatus.Waiting => ResultTokenKey.ResultSuccessIconColor,
        ResultStatus.Warning => ResultTokenKey.ResultWarningIconColor,
        ResultStatus.Error => ResultTokenKey.ResultErrorIconColor,
        _ => ResultTokenKey.ResultInfoIconColor
    };

    private void UpdateStatusIcon()
    {
        if (!UseStatusIconTokens || IsTemplateStatusImage || _statusIconPresenter?.Child is not { } child || !this.IsAttachedToVisualTree())
        {
            ReleaseIconValues();
            return;
        }

        // Only the active child needs these resources. Select both keys before applying either value so that
        // a replacement icon never receives the previous status color while the theme selectors are changing.
        _iconTokens ??= new OwnerTokenSet(this, 2, HandleIconTokenChanged);
        _iconTokens.SelectResourceKeys<ResultTokenKey>(
            [ResultTokenKey.StatusIconSize, GetIconColorKey()], static key => key);
        ApplyIconSize(child);
        ApplyIconBrush(child);
    }

    private void ReleaseIconValues()
    {
        _iconTokens?.Dispose();
        _iconTokens = null;
        ApplyIconSize(null);
        ApplyIconBrush(null);
    }

    private void HandleIconTokenChanged(int index, object? oldValue, object? newValue)
    {
        if (index == IconSize)
        {
            ApplyIconSize(_statusIconPresenter?.Child);
        }
        else
        {
            ApplyIconBrush(_statusIconPresenter?.Child);
        }
    }

    // The presenter creates its child from arbitrary content outside the ControlTheme template route.
    // Template priority keeps the child's own theme below the status values and user overrides above them.
    // Size and color change independently, so a color change must not reset the child's layout properties.
    private void ApplyIconSize(Control? child)
    {
        _iconSizeValues.Width?.Dispose();
        _iconSizeValues.Height?.Dispose();
        _iconSizeValues = default;

        if (child is not null && _iconTokens?.GetValue(IconSize) is double size)
        {
            _iconSizeValues.Width  = child.SetValue(WidthProperty, size, BindingPriority.Template);
            _iconSizeValues.Height = child.SetValue(HeightProperty, size, BindingPriority.Template);
        }
    }

    private void ApplyIconBrush(Control? child)
    {
        _iconBrushValues.Foreground?.Dispose();
        _iconBrushValues.Fill?.Dispose();
        _iconBrushValues.Stroke?.Dispose();
        _iconBrushValues = default;

        var brush = _iconTokens?.GetValue(IconColor) switch
        {
            IBrush value => value,
            Color color => new ImmutableSolidColorBrush(color),
            string text when Color.TryParse(text, out var color) => new ImmutableSolidColorBrush(color),
            _ => null
        };
        if (child is not null && brush is not null)
        {
            _iconBrushValues.Foreground = child.SetValue(ForegroundProperty, brush, BindingPriority.Template);
            if (child is AtomUI.Controls.Icon icon)
            {
                _iconBrushValues.Fill   = icon.SetValue(AtomUI.Controls.Icon.FillBrushProperty, brush, BindingPriority.Template);
                _iconBrushValues.Stroke = icon.SetValue(AtomUI.Controls.Icon.StrokeBrushProperty, brush, BindingPriority.Template);
            }
        }
    }
}

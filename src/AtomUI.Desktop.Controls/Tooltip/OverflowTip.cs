using System.Reactive.Disposables;
using AtomUI.Media;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Presenters;
using Avalonia.Data;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaTextBlock = Avalonia.Controls.TextBlock;
using AvaloniaTextBox = Avalonia.Controls.TextBox;

/// <summary>
/// Shows a tool tip that repeats the full text of an element while that text is wider than the space it has.
/// </summary>
/// <remarks>
/// Set <see cref="IsEnabledProperty" /> on the element to watch. The element is checked when its bounds, font or
/// text change and when it is attached to the visual tree. While the text overflows, it is written to
/// <c>ToolTip.Tip</c> of the element, so the element shows it as its tool tip. That tool tip is removed when the
/// text fits again or when the element is invisible or detached. A tool tip that other code sets on the element
/// is kept and takes the place of this one.
/// </remarks>
public sealed class OverflowTip : AvaloniaObject
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the IsEnabled attached property, which switches the overflow tip of an element on or off.
    /// </summary>
    /// <remarks>
    /// Set it on the element whose text may be clipped. The value is not inherited, so it is read from that element
    /// only. <see langword="true" /> starts the watch described in the class remarks. <see langword="false" />, the
    /// default, stops the watch and removes a tool tip written here.
    /// </remarks>
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<OverflowTip, Control, bool>("IsEnabled");

    /// <summary>
    /// Identifies the Text attached property, which holds the text to measure and to show in the overflow tip.
    /// </summary>
    /// <remarks>
    /// Set it on the watched element. <see langword="null" />, the default, takes the text from the element itself:
    /// the <c>Text</c> of an <c>Avalonia.Controls.TextBlock</c> or an <c>Avalonia.Controls.TextBox</c>, or the
    /// <c>Content</c> of an <c>Avalonia.Controls.Presenters.ContentPresenter</c>. Other elements show no tip unless
    /// this property is set. The value is shown as its <c>ToString()</c> result, and an empty result shows no tip.
    /// </remarks>
    public static readonly AttachedProperty<object?> TextProperty =
        AvaloniaProperty.RegisterAttached<OverflowTip, Control, object?>("Text");

    /// <summary>
    /// Identifies the ShowDelay attached property, which sets how long to wait before the overflow tip appears.
    /// </summary>
    /// <remarks>
    /// A nonnegative delay in milliseconds. The default is 1200. A local
    /// <c>ToolTip.ShowDelay</c> on the element takes precedence.
    /// </remarks>
    public static readonly AttachedProperty<int> ShowDelayProperty =
        AvaloniaProperty.RegisterAttached<OverflowTip, Control, int>("ShowDelay", 1200, validate: static delay => delay >= 0);

    /// <summary>
    /// Identifies the Placement attached property, which sets where the overflow tip appears.
    /// </summary>
    /// <remarks>
    /// Set it on the watched element. The default is
    /// <see cref="Avalonia.Controls.PlacementMode.TopEdgeAlignedLeft" />. The placement applies only
    /// while the text overflows. A local <c>ToolTip.Placement</c> takes precedence.
    /// </remarks>
    public static readonly AttachedProperty<PlacementMode> PlacementProperty =
        AvaloniaProperty.RegisterAttached<OverflowTip, Control, PlacementMode>("Placement", PlacementMode.TopEdgeAlignedLeft);

    /// <summary>
    /// Identifies the PlacementTarget attached property, which sets the control the overflow tip is aligned with.
    /// </summary>
    /// <remarks>
    /// Set it on the watched element; the default is <see langword="null" />. While it names another control, the tip
    /// is shifted so that it aligns with that control instead of the watched element. Use this when the watched
    /// element is only a part of a larger control. <see langword="null" /> or the watched element itself leaves the
    /// tip aligned with the watched element. Local tooltip offsets take precedence over the calculated shift.
    /// </remarks>
    public static readonly AttachedProperty<Control?> PlacementTargetProperty =
        AvaloniaProperty.RegisterAttached<OverflowTip, Control, Control?>("PlacementTarget");

    /// <summary>
    /// Reads whether the overflow tip is switched on for an element.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The value on the element, or <see langword="false" /> when the property is not set on it.
    /// </returns>
    public static bool GetIsEnabled(Control element)
    {
        return element.GetValue(IsEnabledProperty);
    }

    /// <summary>
    /// Switches the overflow tip for an element on or off.
    /// </summary>
    /// <param name="element">
    /// The element whose text may be clipped.
    /// </param>
    /// <param name="value">
    /// Whether the element is watched for clipped text.
    /// </param>
    public static void SetIsEnabled(Control element, bool value)
    {
        element.SetValue(IsEnabledProperty, value);
    }

    /// <summary>
    /// Reads the text that an element shows in its overflow tip.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The value on the element, or <see langword="null" /> when the property is not set on it.
    /// </returns>
    public static object? GetText(Control element)
    {
        return element.GetValue(TextProperty);
    }

    /// <summary>
    /// Sets the text that an element shows in its overflow tip.
    /// </summary>
    /// <param name="element">
    /// The element whose text may be clipped.
    /// </param>
    /// <param name="value">
    /// The text to show, or <see langword="null" /> to take the text from the element.
    /// </param>
    public static void SetText(Control element, object? value)
    {
        element.SetValue(TextProperty, value);
    }

    /// <summary>
    /// Reads how long an element waits before its overflow tip appears.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The value on the element in milliseconds, or 1200 when the property is not set on it.
    /// </returns>
    public static int GetShowDelay(Control element)
    {
        return element.GetValue(ShowDelayProperty);
    }

    /// <summary>
    /// Sets how long an element waits before its overflow tip appears.
    /// </summary>
    /// <param name="element">
    /// The element whose text may be clipped.
    /// </param>
    /// <param name="value">
    /// The wait in milliseconds.
    /// </param>
    public static void SetShowDelay(Control element, int value)
    {
        element.SetValue(ShowDelayProperty, value);
    }

    /// <summary>
    /// Reads where the overflow tip of an element appears.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The value on the element, or <see cref="Avalonia.Controls.PlacementMode.TopEdgeAlignedLeft" /> when the
    /// property is not set on it.
    /// </returns>
    public static PlacementMode GetPlacement(Control element)
    {
        return element.GetValue(PlacementProperty);
    }

    /// <summary>
    /// Sets where the overflow tip of an element appears.
    /// </summary>
    /// <param name="element">
    /// The element whose text may be clipped.
    /// </param>
    /// <param name="value">
    /// The placement, relative to the watched element. <see cref="PlacementTargetProperty" /> shifts the tip so
    /// that it aligns with another control.
    /// </param>
    public static void SetPlacement(Control element, PlacementMode value)
    {
        element.SetValue(PlacementProperty, value);
    }

    /// <summary>
    /// Reads the control that the overflow tip of an element is aligned with.
    /// </summary>
    /// <param name="element">
    /// The element that carries the value.
    /// </param>
    /// <returns>
    /// The value on the element, or <see langword="null" /> when the property is not set on it.
    /// </returns>
    public static Control? GetPlacementTarget(Control element)
    {
        return element.GetValue(PlacementTargetProperty);
    }

    /// <summary>
    /// Sets the control that the overflow tip of an element is aligned with.
    /// </summary>
    /// <param name="element">
    /// The element whose text may be clipped.
    /// </param>
    /// <param name="value">
    /// The control to align with, or <see langword="null" /> to use the element itself.
    /// </param>
    public static void SetPlacementTarget(Control element, Control? value)
    {
        element.SetValue(PlacementTargetProperty, value);
    }

    #endregion

    private static readonly AttachedProperty<OverflowTipState?> StateProperty =
        AvaloniaProperty.RegisterAttached<OverflowTip, Control, OverflowTipState?>("State");

    static OverflowTip()
    {
        IsEnabledProperty.Changed.Subscribe(HandleIsEnabledChanged);
    }

    private OverflowTip()
    {
    }

    private static void HandleIsEnabledChanged(AvaloniaPropertyChangedEventArgs<bool> args)
    {
        if (args.Sender is not Control control)
        {
            return;
        }

        if (control is AbstractTextInput input)
        {
            input.UpdateViewportTracking();
        }

        if (args.NewValue.Value)
        {
            var state = new OverflowTipState(control);
            control.SetValue(StateProperty, state);
            state.Update();
        }
        else if (control.GetValue(StateProperty) is { } state)
        {
            control.ClearValue(StateProperty);
            state.Dispose();
        }
    }

    private sealed class OverflowTipState : IDisposable
    {
        private const double OverflowEpsilon = 0.5;

        private readonly Control _owner;
        private CompositeDisposable? _values;
        private (string Text, int Delay, PlacementMode Placement, Point Offset)? _applied;

        public OverflowTipState(Control owner)
        {
            _owner = owner;
            owner.AttachedToVisualTree += HandleAttachedToVisualTree;
            owner.DetachedFromVisualTree += HandleDetachedFromVisualTree;
            if (owner.IsAttachedToVisualTree())
            {
                owner.PropertyChanged += HandlePropertyChanged;
            }
        }

        public void Dispose()
        {
            _owner.AttachedToVisualTree -= HandleAttachedToVisualTree;
            _owner.DetachedFromVisualTree -= HandleDetachedFromVisualTree;
            _owner.PropertyChanged -= HandlePropertyChanged;
            ClearOwnedTip();
        }

        public void Update()
        {
            if (!_owner.IsAttachedToVisualTree() || !_owner.IsVisible ||
                ToolTip.GetTip(_owner) is { } tip && !ReferenceEquals(tip, _applied?.Text))
            {
                ClearOwnedTip();
                return;
            }

            var text = ResolveText();
            if (string.IsNullOrEmpty(text) || !IsTextOverflowing(text))
            {
                ClearOwnedTip();
                return;
            }

            var delay = GetShowDelay(_owner);
            var placement = GetPlacement(_owner);
            var offset = CalculatePlacementOffset();
            if (_applied == (text, delay, placement, offset))
            {
                return;
            }

            // Install the replacement before retiring the old values so a text edit never
            // publishes an intermediate null tip. Local values and bindings keep priority.
            var previous = _values;
            _applied = (text, delay, placement, offset);
            _values = new CompositeDisposable([
                _owner.SetValue(ToolTip.ShowDelayProperty, delay, BindingPriority.Style)!,
                _owner.SetValue(ToolTip.PlacementProperty, placement, BindingPriority.Style)!,
                _owner.SetValue(ToolTip.HorizontalOffsetProperty, offset.X, BindingPriority.Style)!,
                _owner.SetValue(ToolTip.VerticalOffsetProperty, offset.Y, BindingPriority.Style)!,
                _owner.SetValue(ToolTip.TipProperty, text, BindingPriority.Style)!
            ]);
            previous?.Dispose();
        }

        private void HandleAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
        {
            _owner.PropertyChanged += HandlePropertyChanged;
            Update();
        }

        private void HandleDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
        {
            _owner.PropertyChanged -= HandlePropertyChanged;
            ClearOwnedTip();
        }

        private void HandlePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            var property = e.Property;
            if (property == ToolTip.TipProperty)
            {
                if (e.NewValue is null || !ReferenceEquals(e.NewValue, _applied?.Text))
                {
                    Update();
                }
                return;
            }

            if (property == Visual.IsVisibleProperty || property == Visual.BoundsProperty ||
                property == TextElement.FontSizeProperty || property == TextElement.FontFamilyProperty ||
                property == TextElement.FontStyleProperty || property == TextElement.FontWeightProperty ||
                property == TextProperty || property == ShowDelayProperty ||
                property == PlacementProperty || property == PlacementTargetProperty ||
                property == AvaloniaTextBlock.TextProperty || property == AvaloniaTextBlock.PaddingProperty ||
                property == AvaloniaTextBox.TextProperty || property == AvaloniaTextBox.PaddingProperty ||
                property == AvaloniaTextBox.PasswordCharProperty || property == TextViewportMetrics.ViewportWidthProperty ||
                property == ContentPresenter.ContentProperty)
            {
                Update();
            }
        }

        private void ClearOwnedTip()
        {
            var values = _values;
            _values = null;
            _applied = null;
            values?.Dispose();
        }

        private Point CalculatePlacementOffset()
        {
            var placementTarget = GetPlacementTarget(_owner);
            if (placementTarget is null || placementTarget == _owner)
            {
                return default;
            }

            var ownerOrigin = _owner.TranslatePoint(default, placementTarget);
            if (ownerOrigin is null)
            {
                return default;
            }

            var placement    = GetPlacement(_owner);
            var ownerBounds  = _owner.Bounds;
            var targetBounds = placementTarget.Bounds;
            var offsetX      = 0.0d;
            var offsetY      = 0.0d;

            switch (placement)
            {
                case PlacementMode.Top:
                case PlacementMode.Bottom:
                    offsetX = targetBounds.Width / 2 - (ownerOrigin.Value.X + ownerBounds.Width / 2);
                    break;
                case PlacementMode.TopEdgeAlignedLeft:
                case PlacementMode.BottomEdgeAlignedLeft:
                    offsetX = -ownerOrigin.Value.X;
                    break;
                case PlacementMode.TopEdgeAlignedRight:
                case PlacementMode.BottomEdgeAlignedRight:
                    offsetX = targetBounds.Width - ownerOrigin.Value.X - ownerBounds.Width;
                    break;
                case PlacementMode.Left:
                case PlacementMode.Right:
                    offsetY = targetBounds.Height / 2 - (ownerOrigin.Value.Y + ownerBounds.Height / 2);
                    break;
                case PlacementMode.LeftEdgeAlignedTop:
                case PlacementMode.RightEdgeAlignedTop:
                    offsetY = -ownerOrigin.Value.Y;
                    break;
                case PlacementMode.LeftEdgeAlignedBottom:
                case PlacementMode.RightEdgeAlignedBottom:
                    offsetY = targetBounds.Height - ownerOrigin.Value.Y - ownerBounds.Height;
                    break;
            }

            return new Point(offsetX, offsetY);
        }

        private string? ResolveText()
        {
            var configuredText = GetText(_owner);
            if (configuredText is not null)
            {
                return configuredText.ToString();
            }

            return _owner switch
            {
                AvaloniaTextBlock textBlock => textBlock.Text,
                AvaloniaTextBox textBox when textBox.PasswordChar == default => textBox.Text,
                ContentPresenter presenter  => presenter.Content?.ToString(),
                _                           => null
            };
        }

        private bool IsTextOverflowing(string text)
        {
            var availableWidth = ResolveAvailableWidth();
            if (!IsUsableWidth(availableWidth))
            {
                return false;
            }

            // Shared parts bind FontSize to inherited theme inputs; while a part joins or leaves its owner the
            // inherited value is transiently the 0 default. Text cannot be measured then; the FontSize
            // subscription re-evaluates once the real size arrives.
            var fontSize = TextElement.GetFontSize(_owner);
            if (!IsUsableWidth(fontSize))
            {
                return false;
            }

            var textSize = TextUtils.CalculateTextSize(
                text,
                fontSize,
                TextElement.GetFontFamily(_owner),
                TextElement.GetFontStyle(_owner),
                TextElement.GetFontWeight(_owner));

            return textSize.Width > availableWidth + OverflowEpsilon;
        }

        private double ResolveAvailableWidth()
        {
            if (_owner is AvaloniaTextBox textBox)
            {
                var viewportWidth = TextViewportMetrics.GetViewportWidth(textBox);
                if (viewportWidth.HasValue)
                {
                    return viewportWidth.Value;
                }

                return textBox.Bounds.Width - textBox.Padding.Left - textBox.Padding.Right;
            }

            if (_owner is AvaloniaTextBlock textBlock)
            {
                return textBlock.Bounds.Width - textBlock.Padding.Left - textBlock.Padding.Right;
            }

            return _owner.Bounds.Width;
        }

        private static bool IsUsableWidth(double width)
        {
            return !double.IsNaN(width) && !double.IsInfinity(width) && width > 0;
        }
    }
}

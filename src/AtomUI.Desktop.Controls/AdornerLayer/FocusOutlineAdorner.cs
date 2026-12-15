using System.Globalization;
using AtomUI.Controls.Primitives;
using AtomUI.Controls.Utils;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Draws the themed keyboard focus outline along the outer corners of the focus target.
/// </summary>
internal sealed class FocusOutlineAdorner : Control
{
    #region 公共属性定义

    /// <summary>
    /// Draws the outline inside the focus target when true. The default is an outside stroke.
    /// </summary>
    public static readonly AttachedProperty<bool> IsInsetProperty =
        AvaloniaProperty.RegisterAttached<FocusOutlineAdorner, Visual, bool>("IsInset");

    public IBrush? OutlineBrush => _outline.Brush;
    public double OutlineThickness => _outline.Thickness;
    public double OutlineOffset => _outline.Offset;

    #endregion

    private const int ColorSlot = 0;
    private const int WidthSlot = 1;
    private const int OffsetSlot = 2;
    private const int ErrorSlot = 3;
    private const int BorderWidthSlot = 4;
    private const int ButtonColorSlot = 5;
    private const int ButtonWidthSlot = 6;
    private const int ScopedColorSlot = 7;
    private const int ScopedWidthSlot = 8;

    private static readonly object[] OutlineKeys =
    [
        ControlTokenResourceKey.Global(AdornerLayerTokens.Identity, SharedTokenKind.ColorFocusBorder),
        ControlTokenResourceKey.Global(AdornerLayerTokens.Identity, SharedTokenKind.LineWidthFocus),
        AdornerLayerTokenKind.FocusOutlineOffset
    ];

    private static readonly object[] ExplicitOutlineKeys = OutlineKeys.Select(ExplicitToken).ToArray();

    private Pen? _pen;
    private Pen? _overlapPen;
    private Pen? _borderPen;
    private CornerRadius _renderedCornerRadius;
    private Thickness _renderedBorderThickness;
    private OwnerTokenSet? _outlineTokens;
    private OwnerTokenSet? _adornerOverrides;
    private Button? _recipeButton;
    private (IBrush? Brush, double Thickness, double Offset, IBrush? BorderBrush, double BorderThickness) _outline;


    // The adorned element and, when it borrows its shape from its owner, the owner: shape changes that keep
    // the size (an expander header squaring its bottom corners) re-arrange nothing, so they are watched here.
    private AvaloniaObject? _shapeSource;
    private AvaloniaObject? _shapeOwner;

    private const double ClipEdgeTolerance = 0.5;

    static FocusOutlineAdorner()
    {
        AffectsRender<FocusOutlineAdorner>(AdornerLayer.AdornedElementProperty);
        IsHitTestVisibleProperty.OverrideDefaultValue<FocusOutlineAdorner>(false);
    }

    public FocusOutlineAdorner()
    {
        // The outline sits outside the adorned element, so AdornerLayer clipping, which starts at the element's
        // own bounds (TemplatedControl clips by default), would remove it; Render applies the ancestor clips.
        AdornerLayer.SetIsClipEnabled(this, false);
    }

    public static bool GetIsInset(Visual element) => element.GetValue(IsInsetProperty);

    public static void SetIsInset(Visual element, bool value) => element.SetValue(IsInsetProperty, value);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        SubscribeShapeSources();
        UpdateOutlineTokenSubscription();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        UnsubscribeShapeSources();
        ReleaseOutlineTokens();
        _outline = default;
        _pen = null;
        _overlapPen = null;
        _borderPen = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AdornerLayer.AdornedElementProperty)
        {
            UnsubscribeShapeSources();
            if (this.IsAttachedToVisualTree())
            {
                SubscribeShapeSources();
                UpdateOutlineTokenSubscription();
            }
        }
        else if (change.Property == ParentProperty && change.NewValue is null &&
                 this.GetVisualParent() is AdornerLayer)
        {
            // Removed from AdornerLayer.Children (Control.OnLostFocus does this): Panel drops the logical child
            // before the visual one. AdornerLayer releases its subscriptions on the adorned element and every
            // ancestor only when the adorned element changes while the adorner is still its visual child.
            AdornerLayer.SetAdornedElement(this, null);
        }
    }

    public override void Render(DrawingContext context)
    {
        var adorned   = AdornerLayer.GetAdornedElement(this);
        if (adorned is null)
        {
            return;
        }

        var pen = GetPen(ref _pen, OutlineBrush, OutlineThickness);
        var borderPen = GetPen(ref _borderPen, _outline.BorderBrush, _outline.BorderThickness);
        if (pen is null && borderPen is null)
        {
            return;
        }

        // The pen is centered on the path, so the path runs half a stroke further out than the offset.
        var thickness = pen?.Thickness ?? 0;
        var isInset   = GetIsInset(adorned);
        var offset    = isInset ? -thickness : OutlineOffset;
        var inflate   = offset + thickness / 2;
        var (cornerRadius, borderThickness) = ResolveShapeMetrics(adorned);
        var elementRect = new Rect(Bounds.Size);
        var outerShape  = RoundRectGeometryBuilder.BuildOuterRoundedRect(elementRect, cornerRadius, borderThickness);
        var rect        = elementRect.Inflate(inflate);
        _renderedCornerRadius    = cornerRadius;
        _renderedBorderThickness = borderThickness;
        var clip = CalculateAncestorClip(adorned, elementRect, rect.Inflate(thickness / 2));
        if (clip is { Width: <= 0 } or { Height: <= 0 })
        {
            return;
        }

        using var clipState = clip is { } clipRect ? context.PushClip(clipRect) : default(DrawingContext.PushedState?);
        if (pen is not null)
        {
            // When the outer ring sits flush against an opaque border stroke drawn right after it, tuck the ring's
            // inner edge half a border stroke underneath so Skia does not produce a Porter-Duff AA seam at corners.
            if (!isInset &&
                MathUtils.AreClose(offset, 0.0) &&
                borderPen is not null &&
                IsOpaqueBrush(borderPen.Brush))
            {
                var overlap = Math.Min(0.5, borderPen.Thickness * 0.5);
                var overlapPen = GetPen(ref _overlapPen, pen.Brush, thickness + overlap)!;
                DrawStroke(context, overlapPen, outerShape, (thickness - overlap) * 0.5);
            }
            else
            {
                DrawStroke(context, pen, outerShape, inflate);
            }
        }

        if (borderPen is not null)
        {
            var inset = -borderPen.Thickness / 2;
            DrawStroke(context, borderPen, outerShape, inset);
        }
    }

    private void ReleaseOutlineTokens()
    {
        if (_recipeButton is not null)
        {
            _recipeButton.ActualThemeVariantChanged -= HandleButtonThemeVariantChanged;
            _recipeButton = null;
        }

        _outlineTokens?.Dispose();
        _outlineTokens = null;
        _adornerOverrides?.Dispose();
        _adornerOverrides = null;
    }

    private void UpdateOutlineTokenSubscription()
    {
        var target = AdornerLayer.GetAdornedElement(this);
        var button = target is Button { UsesThemeRecipe: true } recipeButton ? recipeButton : null;

        if (target is null || !ReferenceEquals(_recipeButton, button))
        {
            ReleaseOutlineTokens();
        }
        if (target is not null && _outlineTokens is null)
        {
            if (button is null)
            {
                _outlineTokens = ObserveLayerTokens(OutlineKeys);
            }
            else
            {
                // The template cannot reach a recipe button across visual roots. Its local tokens and
                // explicit overrides on the layer both remain live until the target or recipe changes.
                _recipeButton = button;
                button.ActualThemeVariantChanged += HandleButtonThemeVariantChanged;
                _outlineTokens = ObserveButtonTokens(button);
                _adornerOverrides = ObserveLayerTokens(ExplicitOutlineKeys);
            }
        }
        RefreshOutline();
    }

    private OwnerTokenSet ObserveLayerTokens(object[] keys)
    {
        var tokens = new OwnerTokenSet(this, keys.Length, RefreshOutline);
        for (var index = 0; index < keys.Length; ++index)
        {
            tokens.SetResourceKey(index, keys[index]);
        }
        return tokens;
    }

    private OwnerTokenSet ObserveButtonTokens(Button button)
    {
        var owner = ButtonBehavior.OwnerOf(button);
        var tokens = new OwnerTokenSet(button, ScopedWidthSlot + 1, RefreshOutline);
        tokens.SetKind(ColorSlot, SharedTokenKind.ColorFocusBorder);
        tokens.SetKind(WidthSlot, SharedTokenKind.LineWidthFocus);
        tokens.SetResourceKey(OffsetSlot, ExplicitOutlineKeys[OffsetSlot]);
        tokens.SetKind(ErrorSlot, SharedTokenKind.ColorError);
        tokens.SetKind(BorderWidthSlot, SharedTokenKind.LineWidth);
        tokens.SetResourceKey(ButtonColorSlot, ExplicitToken(ControlTokenResourceKey.Global(owner, SharedTokenKind.ColorFocusBorder)));
        tokens.SetResourceKey(ButtonWidthSlot, ExplicitToken(ControlTokenResourceKey.Global(owner, SharedTokenKind.LineWidthFocus)));
        tokens.SetResourceKey(ScopedColorSlot, ExplicitOutlineKeys[ColorSlot]);
        tokens.SetResourceKey(ScopedWidthSlot, ExplicitOutlineKeys[WidthSlot]);
        return tokens;
    }

    private void RefreshOutline()
    {
        var brush = ReadBrush(_outlineTokens?.GetValue(ColorSlot), _outline.Brush);
        var thickness = ReadNumber(_outlineTokens?.GetValue(WidthSlot), _outline.Thickness);
        var offsetValue = _outlineTokens?.GetValue(OffsetSlot);
        IBrush? borderBrush = null;
        double borderThickness = 0;
        if (_recipeButton is { } button)
        {
            borderThickness = ReadNumber(_outlineTokens!.GetValue(BorderWidthSlot), _outline.BorderThickness);
            if (ReferenceEquals(offsetValue, AvaloniaProperty.UnsetValue))
            {
                offsetValue = _adornerOverrides!.GetValue(OffsetSlot);
            }
            if (TryGetOutlineOverride(ButtonWidthSlot, ScopedWidthSlot, WidthSlot, out var thicknessOverride))
            {
                thickness = ReadNumber(thicknessOverride, _outline.Thickness);
            }
            if (TryGetOutlineOverride(ButtonColorSlot, ScopedColorSlot, ColorSlot, out var brushOverride))
            {
                brush = borderBrush = ReadBrush(brushOverride, _outline.Brush);
            }
            else if (button is { EffectiveColor: ButtonColor.Danger, EffectiveVariant: ButtonVariant.Solid })
            {
                var error = ReadBrush(_outlineTokens.GetValue(ErrorSlot), _outline.BorderBrush);
                borderBrush = WithAlpha(error, 102);
                brush = WithAlpha(error, button.ActualThemeVariant == ThemeVariant.Dark ? (byte)102 : (byte)51);
            }
            else
            {
                borderBrush = WithAlpha(brush, byte.MaxValue);
            }
        }

        var offset = ReadNumber(offsetValue, _outline.Offset);
        var paint = (brush, thickness, offset, borderBrush, borderThickness);
        if (!_outline.Equals(paint))
        {
            _outline = paint;
            InvalidateVisual();
        }
    }

    private static object ExplicitToken(object key) =>
        new ThemeTokenResourceProvider.ExplicitTokenLookup(key, DefaultValue: AvaloniaProperty.UnsetValue);

    private bool TryGetOutlineOverride(int buttonSlot, int scopedAdornerSlot, int adornerSlot, out object? value)
    {
        value = _outlineTokens!.GetValue(buttonSlot);
        if (ReferenceEquals(value, AvaloniaProperty.UnsetValue))
        {
            value = _outlineTokens.GetValue(scopedAdornerSlot);
        }
        if (ReferenceEquals(value, AvaloniaProperty.UnsetValue))
        {
            value = _adornerOverrides!.GetValue(adornerSlot);
        }
        return !ReferenceEquals(value, AvaloniaProperty.UnsetValue);
    }

    private static IBrush? ReadBrush(object? value, IBrush? previous) => value switch
    {
        IBrush brush => brush,
        Color color => new ImmutableSolidColorBrush(color),
        string text when Color.TryParse(text, out var color) => new ImmutableSolidColorBrush(color),
        _ when ReferenceEquals(value, BindingOperations.DoNothing) => previous,
        _ => null
    };

    private static IBrush? WithAlpha(IBrush? brush, byte alpha) => brush is ISolidColorBrush solid
        ? new ImmutableSolidColorBrush(Color.FromArgb(alpha, solid.Color.R, solid.Color.G, solid.Color.B))
        : brush;

    private static double ReadNumber(object? value, double previous)
    {
        if (value is double number)
        {
            return number;
        }
        if (ReferenceEquals(value, BindingOperations.DoNothing))
        {
            return previous;
        }
        try
        {
            return value is IConvertible convertible ? convertible.ToDouble(CultureInfo.CurrentCulture) : 0;
        }
        catch (Exception error) when (error is FormatException or InvalidCastException or OverflowException)
        {
            return 0;
        }
    }

    private static Pen? GetPen(ref Pen? cache, IBrush? brush, double thickness)
    {
        if (brush is null || thickness <= 0)
        {
            return null;
        }

        if (cache is null || !ReferenceEquals(cache.Brush, brush) || !MathUtils.AreClose(cache.Thickness, thickness))
        {
            cache = new Pen(brush, thickness);
        }

        return cache;
    }

    private static void DrawStroke(DrawingContext context, Pen pen, RoundedRect outerShape, double inflate)
    {
        var strokeShape = BoxShadowRenderHelper.Inflate(outerShape, inflate);
        if (strokeShape.Rect.Width <= 0 || strokeShape.Rect.Height <= 0)
        {
            return;
        }

        context.DrawRectangle(null, pen, strokeShape);
    }

    // The clips of the adorned element's ancestors in its own coordinates (what AdornerLayer clipping applies,
    // minus the element's own clip), except that on a side where an ancestor does not cut the element the
    // outline may pass that ancestor's edge: wrappers that hug the element keep the outline, while a viewport
    // the element is scrolled out of hides it. Evaluated on each render, which AdornerLayer triggers whenever
    // the element or an ancestor moves or resizes (it re-arranges the adorner and replaces its transform).
    private static Rect? CalculateAncestorClip(Visual adorned, Rect element, Rect outline)
    {
        Rect? result = null;
        for (var ancestor = adorned.GetVisualParent(); ancestor is not null; ancestor = ancestor.GetVisualParent())
        {
            var geometry = ancestor.Clip;
            if (!ancestor.ClipToBounds && geometry is null)
            {
                continue;
            }

            var clip = ancestor.ClipToBounds ? new Rect(ancestor.Bounds.Size) : geometry!.Bounds;
            if (ancestor.ClipToBounds && geometry is not null)
            {
                clip = clip.Intersect(geometry.Bounds);
            }

            if (ancestor.TransformToVisual(adorned) is not { } transform)
            {
                continue;
            }

            clip = clip.TransformToAABB(transform);
            var left   = element.Left >= clip.Left - ClipEdgeTolerance ? Math.Min(clip.Left, outline.Left) : clip.Left;
            var top    = element.Top >= clip.Top - ClipEdgeTolerance ? Math.Min(clip.Top, outline.Top) : clip.Top;
            var right  = element.Right <= clip.Right + ClipEdgeTolerance ? Math.Max(clip.Right, outline.Right) : clip.Right;
            var bottom = element.Bottom <= clip.Bottom + ClipEdgeTolerance ? Math.Max(clip.Bottom, outline.Bottom) : clip.Bottom;
            if (right <= left || bottom <= top)
            {
                return default(Rect);
            }

            var sideClip = new Rect(left, top, right - left, bottom - top);
            var combined = result is { } current ? current.Intersect(sideClip) : sideClip;
            if (combined.Width <= 0 || combined.Height <= 0)
            {
                return default(Rect);
            }

            result = combined;
        }

        return result;
    }

    private void SubscribeShapeSources()
    {
        if (AdornerLayer.GetAdornedElement(this) is not { } adorned)
        {
            return;
        }

        _shapeSource = adorned;
        _shapeSource.PropertyChanged += HandleShapeSourcePropertyChanged;
        if (adorned is not IFocusOutlineShapeProvider &&
            adorned is Control { TemplatedParent: IFocusOutlineShapeProvider and AvaloniaObject owner })
        {
            _shapeOwner = owner;
            _shapeOwner.PropertyChanged += HandleShapeSourcePropertyChanged;
        }
    }

    private void UnsubscribeShapeSources()
    {
        if (_shapeSource is not null)
        {
            _shapeSource.PropertyChanged -= HandleShapeSourcePropertyChanged;
            _shapeSource = null;
        }

        if (_shapeOwner is not null)
        {
            _shapeOwner.PropertyChanged -= HandleShapeSourcePropertyChanged;
            _shapeOwner = null;
        }
    }

    private void HandleShapeSourcePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == IsInsetProperty)
        {
            InvalidateVisual();
            return;
        }

        if (e.Property == Button.UsesThemeRecipeProperty)
        {
            UpdateOutlineTokenSubscription();
        }
        else if (ReferenceEquals(sender, _recipeButton) &&
                 (e.Property == Button.EffectiveColorProperty || e.Property == Button.EffectiveVariantProperty))
        {
            RefreshOutline();
        }

        if (AdornerLayer.GetAdornedElement(this) is { } adorned)
        {
            var (cornerRadius, borderThickness) = ResolveShapeMetrics(adorned);
            if (cornerRadius != _renderedCornerRadius || borderThickness != _renderedBorderThickness)
            {
                InvalidateVisual();
            }
        }
    }

    private void HandleButtonThemeVariantChanged(object? sender, EventArgs e)
    {
        if (ReferenceEquals(sender, _recipeButton))
        {
            RefreshOutline();
        }
    }

    private static bool IsOpaqueBrush(IBrush? brush) =>
        brush is ISolidColorBrush { Color.A: byte.MaxValue, Opacity: >= 1.0 };

    private static (CornerRadius CornerRadius, Thickness BorderThickness) ResolveShapeMetrics(Visual? adorned)
    {
        return adorned switch
        {
            IFocusOutlineShapeProvider provider => (
                provider.FocusOutlineCornerRadius,
                ResolveRenderThickness(adorned, provider.FocusOutlineBorderThickness)),
            // A template focus target whose visible shape comes from its owner, such as a header clipped by
            // the owner's rounded frame.
            Control { TemplatedParent: IFocusOutlineShapeProvider provider } => (
                provider.FocusOutlineCornerRadius,
                ResolveRenderThickness(adorned, provider.FocusOutlineBorderThickness)),
            TemplatedControl templatedControl => (
                templatedControl.CornerRadius,
                ResolveRenderThickness(templatedControl, templatedControl.BorderThickness)),
            Border border => (border.CornerRadius, border.BorderThickness),
            DashedBorder dashedBorder => (
                dashedBorder.CornerRadius,
                ResolveRenderThickness(dashedBorder, dashedBorder.BorderThickness)),
            _ => default
        };
    }

    private static Thickness ResolveRenderThickness(Visual adorned, Thickness borderThickness)
    {
        if (borderThickness == default || adorned is not Layoutable layoutable)
        {
            return borderThickness;
        }

        return BorderUtils.BuildRenderScaleAwareThickness(layoutable, borderThickness);
    }
}

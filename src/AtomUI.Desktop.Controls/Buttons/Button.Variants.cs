using AtomUI.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.Theme;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.Resources;
using AtomUI.Theme.Schema;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace AtomUI.Desktop.Controls;

// Variant theme variables: the text, background, border and shadow values a Button shows per state, chosen from the
// effective color and variant of the button.
//
// Token-backed variables are read from the same resource keys the ControlTheme's ButtonTokenResource setters use (boxed
// ButtonTokenKind for Own Tokens, the owner's Effective Global key for global Tokens). Application, scoped and
// ThemeConfigProvider resources therefore reach the variant colors exactly as they reach every other Button Token. One
// set observes the active resource slots and refreshes only the values that change. Global keys use the registered
// identity of the instance (DropdownButton has its own), Own Tokens use that same terminal identity. Preset colors are
// not Tokens: they come from the captured snapshot's palettes and are recomputed when the theme publishes.
public partial class Button
{
    private const int PresetBackgroundIndex = 0;
    private const int PresetBackgroundHoverIndex = 1;
    private const int PresetBorderIndex = 2;
    private const int PresetHoverIndex = 4;
    private const int PresetPressedIndex = 6;
    private const double PresetShadowBlurRadius = 3;
    private static readonly IBrush TransparentBrush = new ImmutableSolidColorBrush(Colors.Transparent);
    private static readonly VariantValue TransparentVariant = new(TransparentBrush, false);
    private static readonly VariantValue NoShadowVariant = new(new BoxShadows(), false);
    private static readonly VariantValue NoPressedPaint = new(AvaloniaProperty.UnsetValue, false);

    // Theme reads happen on the UI thread only.
    private static readonly Dictionary<(ControlTokenIdentity Identity, ButtonTokenKind Kind), object> s_ownVariantKeys = new();
    private static readonly Dictionary<(ControlTokenIdentity Identity, ButtonTokenKind Kind, SharedTokenKind? Fallback), object> s_variantOverrideKeys = new();
    private static readonly Dictionary<(ControlTokenIdentity Identity, SharedTokenKind Kind), object> s_globalVariantKeys = new();
    private static readonly Dictionary<object, object> s_explicitPressedKeys = new();

    private readonly VariantValue?[] _variantSlots = new VariantValue?[(int)VariantSlot.Count];
    private OwnerTokenSet? _variantTokens;
    // The scale of a preset color the instance names, read for the button's own appearance; null for every other color,
    // whose fills and labels are pairs the language published.
    private SurfaceScale? _presetScale;
    private static readonly ThemeTokenResolver s_presetResolver = new();
    private bool _switchPaintTogether;

    // The behavior Tokens only change with the theme snapshot, so ConfigureThemeAppearance resolves them and every
    // variant pass reads the cached value.
    private ButtonBehavior _behavior = ButtonBehavior.Default;

    private void ConfigureVariantThemeVariables()
    {
        _presetScale = null;
        var tokens = new VariantTokens(this, _behavior);
        if (EffectiveColor == ButtonColor.Default ||
            (EffectiveColor == ButtonColor.Primary && EffectiveVariant == ButtonVariant.Link &&
             tokens.Behavior.RecipeVariants))
        {
            ConfigureDefaultVariantThemeVariables(tokens);
        }
        else if (EffectiveColor == ButtonColor.Primary && EffectiveVariant == ButtonVariant.Solid)
        {
            var ink = tokens.Own(ButtonTokenKind.PrimaryColor);
            var hoverInk = tokens.StateForeground(ButtonTokenKind.PrimaryHoverColor);
            var activeInk = tokens.StateForeground(ButtonTokenKind.PrimaryActiveColor);
            var rest = tokens.Global(SharedTokenKind.ColorPrimary);
            var hover = tokens.Global(SharedTokenKind.ColorPrimaryHover);
            var pressed = tokens.Global(SharedTokenKind.ColorPrimaryActive);
            SetVariantThemeVariables(ink, hoverInk, activeInk, rest, hover, pressed, rest, hover, pressed,
                EffectiveIsGhost ? NoShadowVariant : tokens.Own(ButtonTokenKind.PrimaryShadow));
        }
        else if (EffectiveColor == ButtonColor.Primary)
        {
            ConfigureSemanticVariantThemeVariables(
                tokens,
                tokens.Global(SharedTokenKind.ColorPrimary),
                tokens.Global(SharedTokenKind.ColorPrimaryHover),
                tokens.Global(SharedTokenKind.ColorPrimaryActive),
                tokens.Global(SharedTokenKind.ColorPrimaryBg),
                tokens.Global(SharedTokenKind.ColorPrimaryBgHover),
                tokens.Global(SharedTokenKind.ColorPrimaryBorder),
                tokens.Own(ButtonTokenKind.PrimaryColor),
                tokens.Own(ButtonTokenKind.PrimaryShadow));
        }
        else if (EffectiveColor == ButtonColor.Danger)
        {
            ConfigureDangerVariantThemeVariables(tokens);
        }
        else if (EffectiveColor == ButtonColor.Success)
        {
            ConfigureStatusVariantThemeVariables(
                tokens,
                SharedTokenKind.ColorSuccess,
                SharedTokenKind.ColorSuccessHover,
                SharedTokenKind.ColorSuccessActive,
                SharedTokenKind.ColorSuccessBg,
                SharedTokenKind.ColorSuccessBgHover,
                SharedTokenKind.ColorSuccessBorder,
                ButtonTokenKind.SuccessColor);
        }
        else if (EffectiveColor == ButtonColor.Warning)
        {
            ConfigureStatusVariantThemeVariables(
                tokens,
                SharedTokenKind.ColorWarning,
                SharedTokenKind.ColorWarningHover,
                SharedTokenKind.ColorWarningActive,
                SharedTokenKind.ColorWarningBg,
                SharedTokenKind.ColorWarningBgHover,
                SharedTokenKind.ColorWarningBorder,
                ButtonTokenKind.WarningColor);
        }
        else if (TryGetPresetPrimaryColor(EffectiveColor, out var presetColor) &&
                 TryCaptureSnapshotTokens(out var snapshotTokens) &&
                 ThemeScope.ResolveContext(this)?.Snapshot is { } snapshot &&
                 PresetColorPalette.TryResolveSequence(snapshot, presetColor, ViewAppearance(snapshot), out var colors) &&
                 colors.Count > PresetPressedIndex)
        {
            // The preset ramp and the shades a fill may move to follow the button's own appearance, which a control
            // configuration can fix apart from its scope.
            _presetScale = SurfaceScale.Resolve(s_presetResolver, snapshot, SurfaceInks.ControlSlot(snapshot, this),
                InstanceColor.FromPreset(presetColor));
            ConfigureSemanticVariantThemeVariables(
                tokens,
                VariantValue.Of(colors[5]),
                VariantValue.Of(colors[PresetHoverIndex]),
                VariantValue.Of(colors[PresetPressedIndex]),
                VariantValue.Of(colors[PresetBackgroundIndex]),
                VariantValue.Of(colors[PresetBackgroundHoverIndex]),
                VariantValue.Of(colors[PresetBorderIndex]),
                tokens.Own(ButtonTokenKind.SolidTextColor),
                !tokens.Behavior.RecipeVariants
                    ? VariantValue.Of(CreatePresetShadow(snapshotTokens, colors[PresetBackgroundIndex]))
                    : NoShadowVariant);
        }
    }

    /// <summary>
    /// Success and Warning follow the semantic variant layout with Global status Tokens. Their solid shadow is derived
    /// from the light status color, so it is a snapshot value recomputed when the theme publishes.
    /// </summary>
    private void ConfigureStatusVariantThemeVariables(
        VariantTokens tokens,
        SharedTokenKind color,
        SharedTokenKind hoverColor,
        SharedTokenKind activeColor,
        SharedTokenKind bgColor,
        SharedTokenKind bgHoverColor,
        SharedTokenKind borderColor,
        ButtonTokenKind solidLabel)
    {
        var shadow = !tokens.Behavior.RecipeVariants && TryCaptureSnapshotTokens(out var snapshotTokens)
            ? VariantValue.Of(CreatePresetShadow(snapshotTokens, snapshotTokens.GetEffectiveGlobal<Color>(bgColor)))
            : NoShadowVariant;
        ConfigureSemanticVariantThemeVariables(
            tokens,
            tokens.Global(color),
            tokens.Global(hoverColor),
            tokens.Global(activeColor),
            tokens.Global(bgColor),
            tokens.Global(bgHoverColor),
            tokens.Global(borderColor),
            tokens.Own(solidLabel),
            shadow);
    }

    private void ConfigureDangerVariantThemeVariables(VariantTokens tokens)
    {
        var dangerColor      = tokens.Own(ButtonTokenKind.DangerColor);
        var dangerShadow     = EffectiveIsGhost ? NoShadowVariant : tokens.Own(ButtonTokenKind.DangerShadow);
        var colorError       = tokens.Own(ButtonTokenKind.DangerAccentColor);
        var colorErrorHover  = tokens.Global(SharedTokenKind.ColorErrorHover);
        var colorErrorActive = tokens.Global(SharedTokenKind.ColorErrorActive);
        switch (EffectiveVariant)
        {
            case ButtonVariant.Solid when tokens.Behavior.RecipeVariants:
                // The recipe's soft danger fill stays soft when pressed; the pressed state shows in the outline.
                SetVariantThemeVariables(
                    dangerColor,
                    dangerColor,
                    dangerColor,
                    tokens.Global(SharedTokenKind.ColorErrorBg),
                    tokens.Global(SharedTokenKind.ColorErrorBgHover),
                    tokens.Global(SharedTokenKind.ColorErrorBgHover),
                    TransparentVariant,
                    TransparentVariant,
                    colorErrorActive,
                    dangerShadow);
                break;
            case ButtonVariant.Solid:
                SetVariantThemeVariables(
                    dangerColor,
                    dangerColor,
                    dangerColor,
                    colorError,
                    colorErrorHover,
                    colorErrorActive,
                    colorError,
                    colorErrorHover,
                    colorErrorActive,
                    dangerShadow);
                break;
            case ButtonVariant.Outlined:
            case ButtonVariant.Dashed:
                SetVariantThemeVariables(
                    colorError,
                    tokens.Global(SharedTokenKind.ColorErrorBorderHover),
                    colorErrorActive,
                    EffectiveIsGhost ? TransparentVariant : tokens.Own(ButtonTokenKind.DefaultBg),
                    EffectiveIsGhost ? TransparentVariant : tokens.Own(ButtonTokenKind.DefaultHoverBg),
                    EffectiveIsGhost ? TransparentVariant : tokens.Own(ButtonTokenKind.DefaultActiveBg),
                    colorError,
                    tokens.Global(SharedTokenKind.ColorErrorBorderHover),
                    colorErrorActive,
                    dangerShadow);
                break;
            case ButtonVariant.Filled:
                SetVariantThemeVariables(
                    colorError,
                    colorError,
                    colorError,
                    tokens.Global(SharedTokenKind.ColorErrorBg),
                    tokens.Global(SharedTokenKind.ColorErrorBgHover),
                    tokens.Global(SharedTokenKind.ColorErrorBgActive),
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    NoShadowVariant);
                break;
            case ButtonVariant.Text:
                SetVariantThemeVariables(
                    colorError,
                    colorErrorHover,
                    colorErrorActive,
                    TransparentVariant,
                    tokens.Global(SharedTokenKind.ColorErrorBg),
                    tokens.Global(SharedTokenKind.ColorErrorBgActive),
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    NoShadowVariant);
                break;
            case ButtonVariant.Link:
                SetVariantThemeVariables(
                    colorError,
                    colorErrorHover,
                    colorErrorActive,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    NoShadowVariant);
                break;
        }
    }

    private void ConfigureDefaultVariantThemeVariables(VariantTokens tokens)
    {
        switch (EffectiveVariant)
        {
            case ButtonVariant.Solid:
            {
                var solidText = tokens.Own(ButtonTokenKind.SolidTextColor);
                SetVariantThemeVariables(
                    solidText,
                    solidText,
                    solidText,
                    tokens.Global(SharedTokenKind.ColorBgSolid),
                    tokens.Global(SharedTokenKind.ColorBgSolidHover),
                    tokens.Global(SharedTokenKind.ColorBgSolidActive),
                    tokens.Global(SharedTokenKind.ColorBgSolid),
                    tokens.Global(SharedTokenKind.ColorBgSolidHover),
                    tokens.Global(SharedTokenKind.ColorBgSolidActive),
                    EffectiveIsGhost ? NoShadowVariant : GetDefaultShadow(tokens));
                break;
            }
            case ButtonVariant.Outlined:
            case ButtonVariant.Dashed:
                if (EffectiveIsGhost)
                {
                    SetVariantThemeVariables(
                        tokens.Own(ButtonTokenKind.DefaultGhostColor),
                        tokens.Own(ButtonTokenKind.DefaultHoverColor),
                        tokens.Own(ButtonTokenKind.DefaultActiveColor),
                        tokens.Own(ButtonTokenKind.GhostBg),
                        tokens.Own(ButtonTokenKind.GhostBg),
                        tokens.Own(ButtonTokenKind.GhostBg),
                        tokens.Own(ButtonTokenKind.DefaultGhostBorderColor),
                        tokens.Own(ButtonTokenKind.DefaultHoverBorderColor),
                        tokens.Own(ButtonTokenKind.DefaultActiveBorderColor),
                        NoShadowVariant);
                }
                else
                {
                    SetVariantThemeVariables(
                        tokens.Own(ButtonTokenKind.DefaultColor),
                        tokens.Own(ButtonTokenKind.DefaultHoverColor),
                        tokens.Own(ButtonTokenKind.DefaultActiveColor),
                        tokens.Own(ButtonTokenKind.DefaultBg),
                        tokens.Own(ButtonTokenKind.DefaultHoverBg),
                        tokens.Own(ButtonTokenKind.DefaultActiveBg),
                        tokens.Own(ButtonTokenKind.DefaultBorderColor),
                        tokens.Own(ButtonTokenKind.DefaultHoverBorderColor),
                        tokens.Own(ButtonTokenKind.DefaultActiveBorderColor),
                        GetDefaultShadow(tokens));
                }
                break;
            case ButtonVariant.Filled:
            {
                var text = !tokens.Behavior.RecipeVariants
                    ? tokens.Own(ButtonTokenKind.DefaultColor)
                    : tokens.OwnOverride(ButtonTokenKind.DefaultColor, SharedTokenKind.ControlItemColorActive);
                SetVariantThemeVariables(
                    text,
                    text,
                    text,
                    tokens.Global(SharedTokenKind.ColorFillTertiary),
                    tokens.Global(SharedTokenKind.ColorFillSecondary),
                    tokens.Global(SharedTokenKind.ColorFill),
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    NoShadowVariant);
                break;
            }
            case ButtonVariant.Text:
                SetVariantThemeVariables(
                    tokens.Own(ButtonTokenKind.TextTextColor),
                    tokens.Own(ButtonTokenKind.TextTextHoverColor),
                    tokens.Own(ButtonTokenKind.TextTextActiveColor),
                    TransparentVariant,
                    tokens.Own(ButtonTokenKind.TextHoverBg),
                    tokens.Global(SharedTokenKind.ColorFill),
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    NoShadowVariant);
                break;
            case ButtonVariant.Link:
                SetVariantThemeVariables(
                    tokens.Own(ButtonTokenKind.LinkColor),
                    tokens.Global(SharedTokenKind.ColorLinkHover),
                    tokens.Global(EffectiveColor == ButtonColor.Primary
                        ? SharedTokenKind.ColorPrimaryActive
                        : SharedTokenKind.ColorLinkActive),
                    TransparentVariant,
                    tokens.Own(ButtonTokenKind.LinkHoverBg),
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    NoShadowVariant);
                break;
        }
    }

    private void ConfigureSemanticVariantThemeVariables(
        VariantTokens tokens,
        VariantValue baseColor,
        VariantValue hoverColor,
        VariantValue activeColor,
        VariantValue lightColor,
        VariantValue lightHoverColor,
        VariantValue lightActiveColor,
        VariantValue solidTextColor,
        VariantValue shadow)
    {
        switch (EffectiveVariant)
        {
            case ButtonVariant.Solid:
                SetVariantThemeVariables(
                    solidTextColor,
                    solidTextColor,
                    solidTextColor,
                    baseColor,
                    hoverColor,
                    activeColor,
                    baseColor,
                    hoverColor,
                    activeColor,
                    EffectiveIsGhost ? NoShadowVariant : shadow);
                break;
            case ButtonVariant.Outlined:
            case ButtonVariant.Dashed:
            {
                var background = EffectiveIsGhost ? TransparentVariant : tokens.Own(ButtonTokenKind.DefaultBg);
                SetVariantThemeVariables(
                    baseColor,
                    hoverColor,
                    activeColor,
                    background,
                    background,
                    background,
                    baseColor,
                    hoverColor,
                    activeColor,
                    EffectiveIsGhost ? NoShadowVariant : shadow);
                break;
            }
            case ButtonVariant.Filled:
                SetVariantThemeVariables(
                    baseColor,
                    baseColor,
                    baseColor,
                    lightColor,
                    lightHoverColor,
                    lightActiveColor,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    NoShadowVariant);
                break;
            case ButtonVariant.Text:
                SetVariantThemeVariables(
                    baseColor,
                    hoverColor,
                    activeColor,
                    TransparentVariant,
                    lightColor,
                    lightActiveColor,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    NoShadowVariant);
                break;
            case ButtonVariant.Link:
                SetVariantThemeVariables(
                    baseColor,
                    hoverColor,
                    activeColor,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    TransparentVariant,
                    NoShadowVariant);
                break;
        }
    }

    private VariantValue GetDefaultShadow(VariantTokens tokens)
    {
        if (EffectiveVariant != ButtonVariant.Outlined && tokens.Behavior.OutlineOnlyDefaultShadow)
        {
            return tokens.OwnOverride(ButtonTokenKind.DefaultShadow);
        }
        return tokens.Own(ButtonTokenKind.DefaultShadow);
    }

    private void SetVariantThemeVariables(
        VariantValue text,
        VariantValue textHover,
        VariantValue textPressed,
        VariantValue background,
        VariantValue backgroundHover,
        VariantValue backgroundPressed,
        VariantValue border,
        VariantValue borderHover,
        VariantValue borderPressed,
        VariantValue shadow)
    {
        // The recipe's press feedback is movement. Keep documented palette states for preset colors
        // and preserve explicit pressed paint on each channel without replacing the other channels.
        if (PressMoves && !TryGetPresetPrimaryColor(EffectiveColor, out _))
        {
            textPressed = ExplicitPressedPaint(textPressed, text, textHover);
            backgroundPressed = ExplicitPressedPaint(backgroundPressed, background, backgroundHover);
            borderPressed = ExplicitPressedPaint(borderPressed, border, borderHover);
        }

        var tokens = new VariantTokens(this, _behavior);
        _variantSlots[(int)VariantSlot.Text] = text;
        _variantSlots[(int)VariantSlot.TextHover] = textHover;
        _variantSlots[(int)VariantSlot.TextPressed] = textPressed;
        _variantSlots[(int)VariantSlot.Background] = background;
        _variantSlots[(int)VariantSlot.BackgroundHover] = backgroundHover;
        _variantSlots[(int)VariantSlot.BackgroundPressed] = backgroundPressed;
        _variantSlots[(int)VariantSlot.Border] = border;
        _variantSlots[(int)VariantSlot.BorderHover] = borderHover;
        _variantSlots[(int)VariantSlot.BorderPressed] = borderPressed;
        _variantSlots[(int)VariantSlot.Shadow] = shadow;
        _variantSlots[(int)VariantSlot.Surface] = tokens.Global(SharedTokenKind.ColorBgContainer);
        _variantSlots[(int)VariantSlot.LightInk] = tokens.Global(SharedTokenKind.ColorWhite);
        _variantSlots[(int)VariantSlot.DarkInk] = tokens.Global(SharedTokenKind.ColorBlack);
        _variantTokens ??= new OwnerTokenSet(this, _variantSlots.Length, ReadVariantResource, PublishVariantAppearance);
        _variantTokens.SelectResourceKeys(_variantSlots, static value => value is { IsResource: true } resource ? resource.Source : null);
        PublishVariantAppearance();
    }

    private static VariantValue ExplicitPressedPaint(VariantValue pressed, VariantValue normal, VariantValue hover)
    {
        if (!pressed.IsResource || pressed == normal || pressed == hover)
        {
            return NoPressedPaint;
        }

        if (!s_explicitPressedKeys.TryGetValue(pressed.Source, out var key))
        {
            key = new ThemeTokenResourceProvider.ExplicitTokenLookup(pressed.Source);
            s_explicitPressedKeys.Add(pressed.Source, key);
        }

        return new VariantValue(key, true, pressed.UpstreamKey);
    }

    // A single publication starts from the selected recipe's current sources. A palette belongs to
    // the instance's named preset; token-backed fills already have their final language values.
    private void PublishVariantAppearance()
    {
        var appearance = new ButtonVariantAppearance(
            BrushFor(VariantSlot.Text), BrushFor(VariantSlot.TextHover), BrushFor(VariantSlot.TextPressed),
            BrushFor(VariantSlot.Background), BrushFor(VariantSlot.BackgroundHover), BrushFor(VariantSlot.BackgroundPressed),
            BrushFor(VariantSlot.Border), BrushFor(VariantSlot.BorderHover), BrushFor(VariantSlot.BorderPressed),
            ValueFor(VariantSlot.Shadow) is BoxShadows shadow ? shadow : default);
        var surface = BrushFor(VariantSlot.Surface) as ISolidColorBrush;
        var paint = EffectiveVariant == ButtonVariant.Solid
            ? ResolveSolid(appearance, surface)
            : ResolveStateText(appearance, surface);
        if (_applicationBackground is { } applicationFill)
        {
            paint = OnApplicationBackground(paint, applicationFill, surface);
        }
        var switchPaintTogether = ChangesContrastPolarity(paint, surface);
        if (switchPaintTogether && !_switchPaintTogether)
        {
            _switchPaintTogether = true;
            CoerceValue(TransitionsProperty);
        }
        VariantAppearance = paint;
        if (!switchPaintTogether && _switchPaintTogether)
        {
            _switchPaintTogether = false;
            CoerceValue(TransitionsProperty);
        }
    }

    // A continuous blend between opposite contrast polarities must pass through equal luminance.
    // Apply the state brushes together in that case. Transforms and other motion still use the theme's transitions.
    private static bool ChangesContrastPolarity(ButtonVariantAppearance paint, ISolidColorBrush? surface)
    {
        var rest = TextPolarity(paint.Text, paint.Background);
        var hover = TextPolarity(paint.TextHover ?? paint.Text, paint.BackgroundHover ?? paint.Background);
        var active = TextPolarity(paint.TextPressed ?? paint.TextHover ?? paint.Text,
            paint.BackgroundPressed ?? paint.BackgroundHover ?? paint.Background);
        return rest * hover < 0 || rest * active < 0 || hover * active < 0;

        int TextPolarity(IBrush? foreground, IBrush? background)
        {
            if (foreground is not ISolidColorBrush ink || GetOpaqueFill(background, surface) is not { } fill)
            {
                return 0;
            }
            var color = ink.Color.SetAlphaF(ink.Color.GetAlphaF() * ink.Opacity);
            return Math.Sign(ColorUtils.OnBackground(color, fill).GetLuminance() - fill.GetLuminance());
        }
    }

    private Transitions? CoercePaintTransitions(Transitions? transitions)
    {
        if (!_switchPaintTogether || transitions is null || !transitions.Any(IsPaintTransition))
        {
            return transitions;
        }

        var otherTransitions = new Transitions();
        foreach (var transition in transitions)
        {
            if (!IsPaintTransition(transition))
            {
                otherTransitions.Add(transition);
            }
        }
        return otherTransitions;
    }

    private static bool IsPaintTransition(ITransition transition) =>
        transition.Property == ForegroundProperty || transition.Property == BackgroundProperty ||
        transition.Property == BorderBrushProperty;

    private ButtonVariantAppearance ResolveSolid(ButtonVariantAppearance source, ISolidColorBrush? surface)
    {
        if (_presetScale is null)
        {
            // Primary, Default and the status colors are pairs the language published, never rewritten. Only a brush
            // the application supplies creates a new pair to resolve for that particular state.
            return source with
            {
                Text = PrimaryLabel(VariantSlot.Text, VariantSlot.Background, source.Text, source.Background, surface),
                TextHover = PrimaryLabel(VariantSlot.TextHover, VariantSlot.BackgroundHover,
                    source.TextHover, source.BackgroundHover, surface),
                TextPressed = PrimaryLabel(VariantSlot.TextPressed, VariantSlot.BackgroundPressed,
                    source.TextPressed, source.BackgroundPressed, surface)
            };
        }
        if (source.Text is not ISolidColorBrush ink || ink.Color.A == 0 ||
            GetOpaqueFill(source.Background, surface) is not { } rest ||
            GetOpaqueFill(source.BackgroundHover ?? source.Background, surface) is not { } hover ||
            GetOpaqueFill(source.BackgroundPressed ?? source.BackgroundHover ?? source.Background, surface) is not { } pressed)
        {
            return ResolveStateText(source, surface);
        }

        var color = ink.Color.SetAlphaF(ink.Color.GetAlphaF() * ink.Opacity);
        // Standard primary states come from the language's published surface and its primary-label rule.
        // Application brush resources can still replace individual members after theme compilation.
        var light = (BrushFor(VariantSlot.LightInk) as ISolidColorBrush)?.Color ?? ink.Color;
        var dark = (BrushFor(VariantSlot.DarkInk) as ISolidColorBrush)?.Color ?? ink.Color;
        var backdrop = surface?.Color ?? Colors.Transparent;
        var inputs = new SurfaceStateInputs(new SurfaceColor(color, IsFixedPaint(VariantSlot.Text)),
            new SurfaceColor(rest, IsFixedPaint(VariantSlot.Background)),
            new SurfaceColor(hover, IsFixedPaint(VariantSlot.BackgroundHover)),
            new SurfaceColor(pressed, IsFixedPaint(VariantSlot.BackgroundPressed)));
        var inks = new SurfaceInks(inputs.Foreground, light, dark, backdrop, ControlViewSlot());
        var snapshot = ThemeScope.ResolveContext(this)?.Snapshot;
        // A preset names an instance color: its states move along the darker side of its scale for the label.
        // ColorFit.Mode = Preserve draws the preset ramp exactly; only the label is chosen.
        var colors = InstanceSurface.Resolve(snapshot, SurfaceUsage.SolidLabelStates, inks,
            ColorFit.Preserves(this) ? Fixed(inputs) : inputs, _presetScale.Value.Shades);
        var label = colors.Foreground == color ? source.Text : ToBrush(colors.Foreground);
        var result = source with
        {
            Text = label,
            TextHover = StateLabel(VariantSlot.TextHover, source.TextHover, label, source.BackgroundHover, surface),
            TextPressed = StateLabel(VariantSlot.TextPressed, source.TextPressed, label, source.BackgroundPressed, surface)
        };
        // A border follows a fitted background only when the recipe used the same source for both.
        var bg = PreserveFill(source.Background, rest, colors.Rest);
        var over = PreserveFill(source.BackgroundHover, hover, colors.Hover);
        var down = PreserveFill(source.BackgroundPressed, pressed, colors.Pressed);
        return result with
        {
            Background = bg, BackgroundHover = over, BackgroundPressed = down,
            Border = SameSource(VariantSlot.Border, VariantSlot.Background) ? bg : source.Border,
            BorderHover = SameSource(VariantSlot.BorderHover, VariantSlot.BackgroundHover) ? over : source.BorderHover,
            BorderPressed = SameSource(VariantSlot.BorderPressed, VariantSlot.BackgroundPressed) ? down : source.BorderPressed
        };
    }

    // A Background the application sets on the button (a local value or an application style) replaces every state
    // fill of the theme: the state labels are chosen for it by the SolidLabel rule; an explicit label slot is kept.
    private ButtonVariantAppearance OnApplicationBackground(ButtonVariantAppearance paint, ISolidColorBrush fill,
        ISolidColorBrush? surface)
    {
        if (GetOpaqueFill(fill, surface) is not { } background)
        {
            return paint;
        }
        return paint with
        {
            Text = ApplicationLabel(VariantSlot.Text, paint.Text, background, surface),
            TextHover = ApplicationLabel(VariantSlot.TextHover, paint.TextHover ?? paint.Text, background, surface),
            TextPressed = ApplicationLabel(VariantSlot.TextPressed, paint.TextPressed ?? paint.TextHover ?? paint.Text,
                background, surface)
        };
    }

    private IBrush? ApplicationLabel(VariantSlot slot, IBrush? text, Color background, ISolidColorBrush? surface)
    {
        if (text is not ISolidColorBrush ink || ink.Color.A == 0)
        {
            return text;
        }
        var preferred = ink.Color.SetAlphaF(ink.Color.GetAlphaF() * ink.Opacity);
        var inks = new SurfaceInks(new SurfaceColor(preferred, IsFixedPaint(slot)), LanguageInk(VariantSlot.LightInk, preferred),
            LanguageInk(VariantSlot.DarkInk, preferred), surface?.Color ?? Colors.Transparent, ControlViewSlot());
        var readable = InstanceSurface.Resolve(ThemeScope.ResolveContext(this)?.Snapshot, SurfaceUsage.SolidLabel, inks,
            new SurfaceColor(background, true), []).Foreground;
        return readable == preferred ? text : ToBrush(readable);
    }

    // A theme state fill that the generated appearance does not carry (disabled fills, an open flyout, a host's add-on
    // or tour button): theme styles publish it here and project it onto Background, so it is never taken for an
    // application fill.
    internal static readonly StyledProperty<IBrush?> ThemeFillProperty =
        AvaloniaProperty.Register<Button, IBrush?>(nameof(ThemeFill));

    internal IBrush? ThemeFill
    {
        get => GetValue(ThemeFillProperty);
        set => SetValue(ThemeFillProperty, value);
    }

    private ISolidColorBrush? _applicationBackground;
    private IDisposable? _applicationBackgroundSubscription;

    // The theme projects the state fills of VariantAppearance, or a published ThemeFill, onto Background; a base value
    // that is none of them comes from the application.
    private void UpdateApplicationBackground()
    {
        var baseValue = this.GetBaseValue(BackgroundProperty);
        var brush = baseValue.HasValue ? baseValue.Value : null;
        var paint = VariantAppearance;
        var themeOwned = brush is null || ReferenceEquals(brush, ThemeFill) || ReferenceEquals(brush, paint.Background) ||
                         ReferenceEquals(brush, paint.BackgroundHover) || ReferenceEquals(brush, paint.BackgroundPressed);
        var applicationFill = themeOwned ? null : brush as ISolidColorBrush;
        if (ReferenceEquals(applicationFill, _applicationBackground))
        {
            return;
        }
        _applicationBackgroundSubscription?.Dispose();
        _applicationBackground = applicationFill;
        _applicationBackgroundSubscription = applicationFill is null
            ? null
            : SolidFillObserver.OnChanged([applicationFill], PublishVariantAppearance);
        PublishVariantAppearance();
    }

    private static SurfaceStateInputs Fixed(SurfaceStateInputs inputs) => inputs with
    {
        Rest = inputs.Rest with { IsFixed = true },
        Hover = inputs.Hover is { } hover ? hover with { IsFixed = true } : null,
        Pressed = inputs.Pressed is { } pressed ? pressed with { IsFixed = true } : null
    };

    // The control view whose variant selects the language's rule, as the compiler used for the Button tokens.
    private int? ControlViewSlot() =>
        ThemeScope.ResolveContext(this)?.Snapshot is { } snapshot ? SurfaceInks.ControlSlot(snapshot, this) : null;

    private ThemeAppearance ViewAppearance(AtomUI.Theme.Compilation.ThemeSnapshot snapshot) =>
        SurfaceInks.ControlSlot(snapshot, this) is { } slot ? snapshot.Controls[slot].Appearance : snapshot.Appearance;

    private static VariantSlot FillSlotOf(VariantSlot text) => text switch
    {
        VariantSlot.TextHover => VariantSlot.BackgroundHover,
        VariantSlot.TextPressed => VariantSlot.BackgroundPressed,
        _ => VariantSlot.Background
    };

    private IBrush? PrimaryLabel(VariantSlot textSlot, VariantSlot fillSlot, IBrush? text, IBrush? fill, ISolidColorBrush? surface)
    {
        if ((!FromApplication(textSlot) && !FromApplication(fillSlot)) || IsFixedPaint(textSlot) ||
            text is not ISolidColorBrush ink || GetOpaqueFill(fill, surface) is not { } background)
        {
            return text;
        }
        var preferred = ink.Color.SetAlphaF(ink.Color.GetAlphaF() * ink.Opacity);
        // The application brush is kept: the label stays where it reads, otherwise takes the language ink.
        var inks = new SurfaceInks(preferred, LanguageInk(VariantSlot.LightInk, preferred),
            LanguageInk(VariantSlot.DarkInk, preferred), surface?.Color ?? Colors.Transparent, ControlViewSlot());
        var readable = InstanceSurface.Resolve(ThemeScope.ResolveContext(this)?.Snapshot, SurfaceUsage.SolidLabel, inks,
            new SurfaceColor(background, true), []).Foreground;
        return readable == preferred ? text : ToBrush(readable);
    }

    private IBrush? StateLabel(VariantSlot slot, IBrush? original, IBrush? shared, IBrush? fill, ISolidColorBrush? surface) =>
        SameSource(slot, VariantSlot.Text) ? shared : ReadableText(slot, original, fill, surface);

    private bool SameSource(VariantSlot left, VariantSlot right) =>
        ReferenceEquals(_variantSlots[(int)left]?.Source, _variantSlots[(int)right]?.Source);

    private ButtonVariantAppearance ResolveStateText(ButtonVariantAppearance source, ISolidColorBrush? surface) =>
        source with
        {
            Text = ReadableText(VariantSlot.Text, source.Text, source.Background, surface),
            TextHover = ReadableText(VariantSlot.TextHover, source.TextHover, source.BackgroundHover, surface),
            TextPressed = ReadableText(VariantSlot.TextPressed, source.TextPressed, source.BackgroundPressed, surface)
        };

    private static IBrush? PreserveFill(IBrush? original, Color originalFill, Color fitted) =>
        original is null || originalFill == fitted ? original : ToBrush(fitted);

    private static Color? GetOpaqueFill(IBrush? background, ISolidColorBrush? surface)
    {
        if (background is not (null or ISolidColorBrush))
        {
            return null;
        }

        var fill = background is ISolidColorBrush solid
            ? solid.Color.SetAlphaF(solid.Color.GetAlphaF() * solid.Opacity)
            : Colors.Transparent;
        if (fill.A == byte.MaxValue)
        {
            return fill;
        }

        return surface is { Color.A: byte.MaxValue, Opacity: 1 } ? ColorUtils.OnBackground(fill, surface.Color) : null;
    }

    private IBrush? ReadableText(VariantSlot slot, IBrush? original, IBrush? background, ISolidColorBrush? surface)
    {
        // A language pair is kept as published; a preset color or an application brush makes a new pair to fit.
        if (original is not ISolidColorBrush ink || ink.Color.A == 0 ||
            GetOpaqueFill(background, surface) is null ||
            (_presetScale is null && !FromApplication(slot) && !FromApplication(FillSlotOf(slot))))
        {
            return original;
        }

        var color = ink.Color.SetAlphaF(ink.Color.GetAlphaF() * ink.Opacity);
        // The fill is passed as painted, so that the rule composites a tint over the surface and keeps its margin for
        // the rounding of the renderer.
        var fill = background is ISolidColorBrush solid
            ? solid.Color.SetAlphaF(solid.Color.GetAlphaF() * solid.Opacity)
            : Colors.Transparent;
        var inks = new SurfaceInks(new SurfaceColor(color, IsFixedPaint(slot)), LanguageInk(VariantSlot.LightInk, color),
            LanguageInk(VariantSlot.DarkInk, color), surface?.Color ?? Colors.Transparent, ControlViewSlot());
        var readable = InstanceSurface.Resolve(ThemeScope.ResolveContext(this)?.Snapshot, SurfaceUsage.LabelOnFill, inks,
            new SurfaceColor(fill, true), []).Foreground;
        return readable == color ? original : ToBrush(readable);
    }

    private Color LanguageInk(VariantSlot slot, Color fallback) =>
        (BrushFor(slot) as ISolidColorBrush)?.Color ?? fallback;

    private object? ValueFor(VariantSlot slot)
    {
        var index = (int)slot;
        if (_variantSlots[index] is not { } value)
        {
            return null;
        }
        return value.IsResource ? ResourceFor(slot).Value : value.Source;
    }

    private IBrush? BrushFor(VariantSlot slot) => ToVariantBrush(ValueFor(slot));

    private ThemeTokenResourceProvider.SourcedResource ResourceFor(VariantSlot slot) =>
        _variantSlots[(int)slot] is { IsResource: true } &&
        _variantTokens?.GetValue((int)slot) is ThemeTokenResourceProvider.SourcedResource resource ? resource : default;

    private bool IsFixedPaint(VariantSlot slot) => ResourceFor(slot).IsFixed;

    private bool FromApplication(VariantSlot slot) =>
        ResourceFor(slot).Origin == ThemeTokenResourceProvider.ResourceOrigin.Application;

    private object ReadVariantResource(int index, object key)
    {
        if (key is ThemeTokenResourceProvider.ExplicitTokenLookup lookup)
        {
            var own = ThemeTokenResourceProvider.FindSource(this, lookup.Key, explicitOnly: true);
            if (own.IsFixed)
            {
                return own;
            }
            if (_variantSlots[index]?.UpstreamKey is { } pressedSource)
            {
                var upstreamState = ThemeTokenResourceProvider.FindSource(this, pressedSource, explicitOnly: true);
                if (upstreamState.IsFixed)
                {
                    return upstreamState.Origin == ThemeTokenResourceProvider.ResourceOrigin.Application
                        ? upstreamState
                        : ThemeTokenResourceProvider.FindSource(this, lookup.Key) with { Origin = upstreamState.Origin };
                }
            }
            return lookup.FallbackResourceKey is { } fallback
                ? ThemeTokenResourceProvider.FindSource(this, fallback)
                : new ThemeTokenResourceProvider.SourcedResource(lookup.DefaultValue, ThemeTokenResourceProvider.ResourceOrigin.Missing);
        }
        var source = ThemeTokenResourceProvider.FindSource(this, key);
        if (source.IsFixed || _variantSlots[index]?.UpstreamKey is not { } upstream)
        {
            return source;
        }
        var shared = ThemeTokenResourceProvider.FindSource(this, upstream, explicitOnly: true);
        // An application dictionary can replace a shared brush after compilation. A configured shared
        // input already participated in the compiled group; only its constraint follows the output.
        return shared.Origin == ThemeTokenResourceProvider.ResourceOrigin.Application
            ? shared : shared.IsFixed ? source with { Origin = shared.Origin } : source;
    }

    private static IBrush? ToVariantBrush(object? value) => value switch
    {
        IBrush brush => brush,
        Color color => ToBrush(color),
        _ => null
    };

    private static IBrush ToBrush(Color color)
    {
        return color == Colors.Transparent
            ? TransparentBrush
            : new ImmutableSolidColorBrush(color);
    }

    private bool TryCaptureSnapshotTokens(out ControlTokenAccessor accessor)
    {
        // Off-tree buttons (no themed root yet) get their preset colors once the theme subscription attaches a context.
        if (ThemeScope.ResolveContext(this) is null)
        {
            accessor = default;
            return false;
        }

        accessor = this switch
        {
            DropdownButton => ControlTokenAccessor.Capture<DropdownButton>(this),
            SubmitButton => ControlTokenAccessor.Capture<SubmitButton>(this),
            ResetButton => ControlTokenAccessor.Capture<ResetButton>(this),
            _ => ControlTokenAccessor.Capture<Button>(this)
        };
        return true;
    }

    private static BoxShadows CreatePresetShadow(ControlTokenAccessor tokens, Color lightColor)
    {
        return new BoxShadows(new BoxShadow
        {
            OffsetX = 0,
            OffsetY = tokens.GetEffectiveGlobal<double>(SharedTokenKind.ControlOutlineWidth),
            Blur    = PresetShadowBlurRadius,
            Spread  = 0,
            Color = ColorUtils.CalculateAlphaColor(
                lightColor,
                tokens.GetEffectiveGlobal<Color>(SharedTokenKind.ColorBgContainer))
        });
    }

    // Keep the resource slots contiguous for OwnerTokenSet.
    private enum VariantSlot
    {
        Text,
        TextHover,
        TextPressed,
        Background,
        BackgroundHover,
        BackgroundPressed,
        Border,
        BorderHover,
        BorderPressed,
        Shadow,
        Surface,
        LightInk,
        DarkInk,
        Count
    }

    /// <summary>
    /// A variant value: a Token resource key to bind, or a fixed value.
    /// </summary>
    private readonly record struct VariantValue(object Source, bool IsResource, object? UpstreamKey = null)
    {
        internal static VariantValue Of(Color color) => new(ToBrush(color), false);

        internal static VariantValue Of(BoxShadows shadows) => new(shadows, false);
    }

    /// <summary>
    /// Resource keys of the Tokens a variant reads, matching the ControlTheme's ButtonTokenResource keys.
    /// </summary>
    private readonly struct VariantTokens
    {
        private readonly ControlTokenIdentity _identity;

        internal VariantTokens(Button owner, ButtonBehavior behavior)
        {
            // Variant globals and Own values use the same terminal identity.
            _identity = ButtonBehavior.OwnerOf(owner);
            Behavior  = behavior;
        }

        internal ButtonBehavior Behavior { get; }

        internal VariantValue Global(SharedTokenKind kind)
        {
            if (!s_globalVariantKeys.TryGetValue((_identity, kind), out var key))
            {
                key = ControlTokenResourceKey.Global(_identity, kind);
                s_globalVariantKeys.Add((_identity, kind), key);
            }

            return new VariantValue(key, true);
        }

        // Existing applications may supply the shared label through Resources after language compilation.
        internal VariantValue StateForeground(ButtonTokenKind state) =>
            Own(state) with { UpstreamKey = Own(ButtonTokenKind.PrimaryColor).Source };

        internal VariantValue OwnOverride(ButtonTokenKind kind, SharedTokenKind? fallback = null)
        {
            var identity = (_identity, kind, fallback);
            if (!s_variantOverrideKeys.TryGetValue(identity, out var key))
            {
                key = new ThemeTokenResourceProvider.ExplicitTokenLookup(
                    Own(kind).Source,
                    fallback is { } global ? Global(global).Source : null);
                s_variantOverrideKeys.Add(identity, key);
            }

            return new VariantValue(key, true);
        }

        internal VariantValue Own(ButtonTokenKind kind)
        {
            if (!s_ownVariantKeys.TryGetValue((_identity, kind), out var key))
            {
                key = _identity == DropdownButtonTokens.Identity ? kind switch
                {
                    ButtonTokenKind.DangerColor => DropdownButtonTokenKind.DangerColor,
                    ButtonTokenKind.SuccessColor => DropdownButtonTokenKind.SuccessColor,
                    ButtonTokenKind.WarningColor => DropdownButtonTokenKind.WarningColor,
                    ButtonTokenKind.DangerShadow => DropdownButtonTokenKind.DangerShadow,
                    ButtonTokenKind.DefaultActiveBg => DropdownButtonTokenKind.DefaultActiveBg,
                    ButtonTokenKind.DefaultActiveBorderColor => DropdownButtonTokenKind.DefaultActiveBorderColor,
                    ButtonTokenKind.DefaultActiveColor => DropdownButtonTokenKind.DefaultActiveColor,
                    ButtonTokenKind.DefaultBg => DropdownButtonTokenKind.DefaultBg,
                    ButtonTokenKind.DefaultBorderColor => DropdownButtonTokenKind.DefaultBorderColor,
                    ButtonTokenKind.DefaultColor => DropdownButtonTokenKind.DefaultColor,
                    ButtonTokenKind.DefaultGhostBorderColor => DropdownButtonTokenKind.DefaultGhostBorderColor,
                    ButtonTokenKind.DefaultGhostColor => DropdownButtonTokenKind.DefaultGhostColor,
                    ButtonTokenKind.DefaultHoverBg => DropdownButtonTokenKind.DefaultHoverBg,
                    ButtonTokenKind.DefaultHoverBorderColor => DropdownButtonTokenKind.DefaultHoverBorderColor,
                    ButtonTokenKind.DefaultHoverColor => DropdownButtonTokenKind.DefaultHoverColor,
                    ButtonTokenKind.DefaultShadow => DropdownButtonTokenKind.DefaultShadow,
                    ButtonTokenKind.GhostBg => DropdownButtonTokenKind.GhostBg,
                    ButtonTokenKind.LinkHoverBg => DropdownButtonTokenKind.LinkHoverBg,
                    ButtonTokenKind.LinkColor => DropdownButtonTokenKind.LinkColor,
                    ButtonTokenKind.DangerAccentColor => DropdownButtonTokenKind.DangerAccentColor,
                    ButtonTokenKind.PrimaryColor => DropdownButtonTokenKind.PrimaryColor,
                    ButtonTokenKind.PrimaryHoverColor => DropdownButtonTokenKind.PrimaryHoverColor,
                    ButtonTokenKind.PrimaryActiveColor => DropdownButtonTokenKind.PrimaryActiveColor,
                    ButtonTokenKind.PrimaryShadow => DropdownButtonTokenKind.PrimaryShadow,
                    ButtonTokenKind.SolidTextColor => DropdownButtonTokenKind.SolidTextColor,
                    ButtonTokenKind.TextHoverBg => DropdownButtonTokenKind.TextHoverBg,
                    ButtonTokenKind.TextTextActiveColor => DropdownButtonTokenKind.TextTextActiveColor,
                    ButtonTokenKind.TextTextColor => DropdownButtonTokenKind.TextTextColor,
                    ButtonTokenKind.TextTextHoverColor => DropdownButtonTokenKind.TextTextHoverColor,
                    _ => throw new ArgumentOutOfRangeException(nameof(kind))
                } : _identity == SubmitButtonTokens.Identity ? kind switch
                {
                    ButtonTokenKind.DangerColor => SubmitButtonTokenKind.DangerColor,
                    ButtonTokenKind.SuccessColor => SubmitButtonTokenKind.SuccessColor,
                    ButtonTokenKind.WarningColor => SubmitButtonTokenKind.WarningColor,
                    ButtonTokenKind.DangerShadow => SubmitButtonTokenKind.DangerShadow,
                    ButtonTokenKind.DefaultActiveBg => SubmitButtonTokenKind.DefaultActiveBg,
                    ButtonTokenKind.DefaultActiveBorderColor => SubmitButtonTokenKind.DefaultActiveBorderColor,
                    ButtonTokenKind.DefaultActiveColor => SubmitButtonTokenKind.DefaultActiveColor,
                    ButtonTokenKind.DefaultBg => SubmitButtonTokenKind.DefaultBg,
                    ButtonTokenKind.DefaultBorderColor => SubmitButtonTokenKind.DefaultBorderColor,
                    ButtonTokenKind.DefaultColor => SubmitButtonTokenKind.DefaultColor,
                    ButtonTokenKind.DefaultGhostBorderColor => SubmitButtonTokenKind.DefaultGhostBorderColor,
                    ButtonTokenKind.DefaultGhostColor => SubmitButtonTokenKind.DefaultGhostColor,
                    ButtonTokenKind.DefaultHoverBg => SubmitButtonTokenKind.DefaultHoverBg,
                    ButtonTokenKind.DefaultHoverBorderColor => SubmitButtonTokenKind.DefaultHoverBorderColor,
                    ButtonTokenKind.DefaultHoverColor => SubmitButtonTokenKind.DefaultHoverColor,
                    ButtonTokenKind.DefaultShadow => SubmitButtonTokenKind.DefaultShadow,
                    ButtonTokenKind.GhostBg => SubmitButtonTokenKind.GhostBg,
                    ButtonTokenKind.LinkHoverBg => SubmitButtonTokenKind.LinkHoverBg,
                    ButtonTokenKind.LinkColor => SubmitButtonTokenKind.LinkColor,
                    ButtonTokenKind.DangerAccentColor => SubmitButtonTokenKind.DangerAccentColor,
                    ButtonTokenKind.PrimaryColor => SubmitButtonTokenKind.PrimaryColor,
                    ButtonTokenKind.PrimaryHoverColor => SubmitButtonTokenKind.PrimaryHoverColor,
                    ButtonTokenKind.PrimaryActiveColor => SubmitButtonTokenKind.PrimaryActiveColor,
                    ButtonTokenKind.PrimaryShadow => SubmitButtonTokenKind.PrimaryShadow,
                    ButtonTokenKind.SolidTextColor => SubmitButtonTokenKind.SolidTextColor,
                    ButtonTokenKind.TextHoverBg => SubmitButtonTokenKind.TextHoverBg,
                    ButtonTokenKind.TextTextActiveColor => SubmitButtonTokenKind.TextTextActiveColor,
                    ButtonTokenKind.TextTextColor => SubmitButtonTokenKind.TextTextColor,
                    ButtonTokenKind.TextTextHoverColor => SubmitButtonTokenKind.TextTextHoverColor,
                    _ => throw new ArgumentOutOfRangeException(nameof(kind))
                } : _identity == ResetButtonTokens.Identity ? kind switch
                {
                    ButtonTokenKind.DangerColor => ResetButtonTokenKind.DangerColor,
                    ButtonTokenKind.SuccessColor => ResetButtonTokenKind.SuccessColor,
                    ButtonTokenKind.WarningColor => ResetButtonTokenKind.WarningColor,
                    ButtonTokenKind.DangerShadow => ResetButtonTokenKind.DangerShadow,
                    ButtonTokenKind.DefaultActiveBg => ResetButtonTokenKind.DefaultActiveBg,
                    ButtonTokenKind.DefaultActiveBorderColor => ResetButtonTokenKind.DefaultActiveBorderColor,
                    ButtonTokenKind.DefaultActiveColor => ResetButtonTokenKind.DefaultActiveColor,
                    ButtonTokenKind.DefaultBg => ResetButtonTokenKind.DefaultBg,
                    ButtonTokenKind.DefaultBorderColor => ResetButtonTokenKind.DefaultBorderColor,
                    ButtonTokenKind.DefaultColor => ResetButtonTokenKind.DefaultColor,
                    ButtonTokenKind.DefaultGhostBorderColor => ResetButtonTokenKind.DefaultGhostBorderColor,
                    ButtonTokenKind.DefaultGhostColor => ResetButtonTokenKind.DefaultGhostColor,
                    ButtonTokenKind.DefaultHoverBg => ResetButtonTokenKind.DefaultHoverBg,
                    ButtonTokenKind.DefaultHoverBorderColor => ResetButtonTokenKind.DefaultHoverBorderColor,
                    ButtonTokenKind.DefaultHoverColor => ResetButtonTokenKind.DefaultHoverColor,
                    ButtonTokenKind.DefaultShadow => ResetButtonTokenKind.DefaultShadow,
                    ButtonTokenKind.GhostBg => ResetButtonTokenKind.GhostBg,
                    ButtonTokenKind.LinkHoverBg => ResetButtonTokenKind.LinkHoverBg,
                    ButtonTokenKind.LinkColor => ResetButtonTokenKind.LinkColor,
                    ButtonTokenKind.DangerAccentColor => ResetButtonTokenKind.DangerAccentColor,
                    ButtonTokenKind.PrimaryColor => ResetButtonTokenKind.PrimaryColor,
                    ButtonTokenKind.PrimaryHoverColor => ResetButtonTokenKind.PrimaryHoverColor,
                    ButtonTokenKind.PrimaryActiveColor => ResetButtonTokenKind.PrimaryActiveColor,
                    ButtonTokenKind.PrimaryShadow => ResetButtonTokenKind.PrimaryShadow,
                    ButtonTokenKind.SolidTextColor => ResetButtonTokenKind.SolidTextColor,
                    ButtonTokenKind.TextHoverBg => ResetButtonTokenKind.TextHoverBg,
                    ButtonTokenKind.TextTextActiveColor => ResetButtonTokenKind.TextTextActiveColor,
                    ButtonTokenKind.TextTextColor => ResetButtonTokenKind.TextTextColor,
                    ButtonTokenKind.TextTextHoverColor => ResetButtonTokenKind.TextTextHoverColor,
                    _ => throw new ArgumentOutOfRangeException(nameof(kind))
                } : kind;
                s_ownVariantKeys.Add((_identity, kind), key);
            }

            return new VariantValue(key, true);
        }
    }
}

internal readonly record struct ButtonVariantAppearance(
    IBrush? Text,
    IBrush? TextHover,
    IBrush? TextPressed,
    IBrush? Background,
    IBrush? BackgroundHover,
    IBrush? BackgroundPressed,
    IBrush? Border,
    IBrush? BorderHover,
    IBrush? BorderPressed,
    BoxShadows Shadow);

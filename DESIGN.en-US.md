---
version: alpha
name: AtomUI
description: Desktop UI design with AtomUI on Avalonia, with visual references and control examples for Ant Design, Shadcn, and PrimeNG.
---

# Designing with AtomUI

[简体中文](DESIGN.md) | [English](DESIGN.en-US.md)

## Overview

AtomUI provides forms, navigation, data views, and feedback controls for Avalonia/.NET applications. **Start with the design language of the page or region, then choose controls and their states.** “Save” is a submit action in every language. Its fill, label weight, radius, and press feedback follow the active language. Ant Design, Shadcn, and PrimeNG are peer design languages. Controls expose the same properties, events, and semantic parts across them, so a page can reuse its fields, validation, and submit logic.

[Choose a control](#choose-a-control-by-task) · [Design form and submission feedback](#field-labels-and-submission-feedback) · [Choose a customization scope](#customize-by-scope)

| Design language | Styles and visual choices | User-adjustable seeds |
| --- | --- | --- |
| Ant Design | One style, `Default`. Daybreak Blue is a named theme in this language. Blue marks primary actions and selection. The page, containers, and overlays have distinct surface roles. | `ColorPrimary`, set to `#1677FF` in Daybreak Blue |
| Shadcn | `Nova` by default, plus Vega, Maia, Lyra, Mira, Luma, Sera, and Rhea. The default palette is neutral. Style sets control geometry too. Nova rounds a medium button, while Lyra gives it square corners. | `ColorPrimary` (default `#171717`) and the language seed `BaseColor` (default `#737373`) |
| PrimeNG | `Aura` by default, plus Lara and Nora. The default primary is a near-black slate. Lara has taller fields. Nora uses small radii and a double focus ring. | `ColorPrimary` (default `#020617`) |

**Style, appearance, density, and idiom** are separate axes. All three languages offer Light / Dark and Default / Compact. Compact is an AtomUI extension for Shadcn and PrimeNG. Ant Design declares Desktop and Mobile idioms. Shadcn and PrimeNG declare Desktop. The values and controls below are desktop examples. Mobile controls are maintained in a separate repository. [Languages and variants](docs/guides/theming/design-language-packages.md) · [Mobile architecture](docs/architecture/systems/mobile/overview.md)

The YAML gives static design tools three visual references. `ant-*`, `nova-*`, and `aura-*` sample **Ant Design / Daybreak Blue, Shadcn / Nova, and PrimeNG / Aura** on desktop in light appearance at default density, without application overrides. For tools that require a single primary, the compatibility key `colors.primary` points to the Ant Design profile used at Gallery startup. Compose a page from the surfaces, text, and controls of the chosen profile. Running applications read values from their current theme scope. Here `px` denotes an Avalonia DIP. Eight-digit colors use CSS `#RRGGBBAA`. Convert them to `#AARRGGBB` in AXAML.

## Colors

Use `ColorBgLayout` for the page, `ColorBgContainer` for content surfaces, and `ColorBgElevated` for overlays. Keep separate resource roles even where a light container and overlay share the same white. Pair a primary action with its language’s solid surface and foreground. Links use `ColorLink`. Focused fields read `InputActiveBorderColor` from their control view. An error should identify the field and explain what needs correcting.

```yaml
colors:
  primary: '{colors.ant-primary}'
  ant-layout: '#F5F5F5'
  ant-surface: '#FFFFFF'
  ant-text: '#000000E0'
  ant-primary: '#126BEE'
  ant-primary-hover: '#2072E9'
  ant-primary-active: '#0958D9'
  ant-on-primary: '#FFFFFF'
  nova-layout: '#FFFFFF'
  nova-surface: '#FFFFFF'
  nova-text: '#0A0A0A'
  nova-primary: '#171717'
  nova-primary-hover: '#454545'
  nova-on-primary: '#FAFAFA'
  aura-layout: '#F8FAFC'
  aura-surface: '#FFFFFF'
  aura-text: '#334155'
  aura-primary: '#020617'
  aura-primary-hover: '#1E293B'
  aura-primary-active: '#334155'
  aura-on-primary: '#FFFFFF'
```

The brand seed feeds the derivation. For example, Daybreak Blue’s `#1677FF` produces the resting primary surface `#126BEE` and hover surface `#2072E9` in this configuration. Brand artwork, link text, tinted selection, and solid buttons each have a role. When changing appearance, read the foreground along with its surface.

| Dark appearance, default density (CSS colors) | Ant Design / Daybreak Blue | Shadcn / Nova | PrimeNG / Aura |
| --- | --- | --- | --- |
| `ColorBgLayout` | `#000000` | `#0A0A0A` | `#09090B` |
| `ColorBgContainer` | `#141414` | `#0A0A0A` | `#09090B` |
| `ColorBgElevated` | `#1F1F1F` | `#171717` | `#18181B` |
| `ColorText` | `#FFFFFFD8` | `#FAFAFA` | `#FFFFFF` |
| `ColorPrimary` | `#1668DC` | `#E5E5E5` | `#FAFAFA` |
| `ColorTextLightSolid` | `#FFFFFF` | `#171717` | `#09090B` |

For success, warning, error, and information, choose the text, border, or tinted surface role from `ColorSuccess*`, `ColorWarning*`, `ColorError*`, or `ColorInfo*`. Use the language’s palette for category labels and chart series so status colors retain their meaning.

Enabled normal text needs at least 4.5∶1 contrast against its actual surface. An independent state indicator such as a check mark or active track needs at least 3∶1. If a foreground spans rest, hover, and press, check it against each background. Composite translucent colors and brush opacity in paint order before measuring. Check disabled states against the language’s disabled treatment. [Control colors and contrast](docs/engineering/development/control-color-contrast-guidelines.md)

## Typography

Use body text for field values, headings for task groups, and supporting text next to the field it explains. Read `FontSize` for body text, `FontSizeSM` for small text, and `FontSizeHeading1..5` for headings. All three references use 14 DIP body text on a 22 DIP line. Small text is 12, 12.8, and 12 DIP respectively. The medium primary button uses weight 400 in Ant Design and 500 in Nova and Aura.

```yaml
typography:
  body-md: { fontFamily: &ui-font 'Alibaba Sans, Segoe UI, Segoe UI Symbol, Helvetica Neue, Noto Sans, Noto Sans CJK SC, 文泉驿正黑, Microsoft YaHei, PingFang SC, sans-serif', fontSize: 14px, fontWeight: 400, lineHeight: 22px }
  headline-md: { fontFamily: *ui-font, fontSize: 24px, fontWeight: 600, lineHeight: 32px }
  label-medium: { fontFamily: *ui-font, fontSize: 14px, fontWeight: 500, lineHeight: 22px }
```

`FontFamily` specifies the fallback chain. An application that needs predictable Latin and CJK glyphs registers the corresponding fonts and configures fallback. Runtime `RelativeLineHeight*` values are multipliers. Multiply by the matching font size for Avalonia’s absolute `TextBlock.LineHeight`. Allow labels, rows, and containers to remeasure when the font or text scale changes. [Font family resolution](docs/architecture/systems/typography/font-family-resolution.md) · [Type scale and line height](docs/architecture/systems/typography/tokens-and-derivation.md)

## Layout

Place labels beside their fields and actions near the content they affect. Use `Form` / `FormItem` to align fields and validation messages, `Space` for gaps within a group, and `FlexPanel` for a wrapping toolbar. In these three profiles, `SpacingXS`, `Spacing`, and `SpacingLG` are 8, 16, and 24 DIP. Read spacing tokens in layouts and select a control size with `SizeType`.

```yaml
spacing:
  ant-control-height: 32px
  nova-control-height: 32px
  aura-control-height: 35px
  SpacingXS: 8px
  Spacing: 16px
  SpacingLG: 24px
```

| Small / medium / large height reference (DIP) | Ant Design / Daybreak Blue | Shadcn / Nova | PrimeNG / Aura |
| --- | --- | --- | --- |
| `ControlHeightSM` / `ControlHeight` / `ControlHeightLG` | 24 / 32 / 40 | 28 / 32 / 36 | 28 / 35 / 42 |

Height tokens establish minimums, alignment, and padding. Multiline inputs, wrapping labels, and custom content can grow taller. YAML padding uses CSS top, right, bottom, left order. AXAML `Thickness` uses left, top, right, bottom. Aura button padding of `5.5px 11px` in CSS is `11,5.5` in AXAML.

| Page | Layout and interaction |
| --- | --- |
| Form or settings | Keep validation beside the field. Retain entered values after failed submission and make the first error reachable by focus or scroll. Show whether settings apply immediately or require saving. |
| Toolbar and grid | Use `Auto,*` rows in a `Grid` so the DataGrid gets the remaining height and owns scrolling. Let the toolbar wrap so filters and the primary action remain reachable. DataGrid takes an `IDataGridSource`. Adapt a local collection with `DataGridLocalSource.Create(...)`. [DataGrid](docs/controls/desktop/data-display/data-grid/overview.md) |
| Master-detail | Show the list and detail side by side in a wide window. Stack them or navigate to detail in a narrow one. Preserve selection, filters, and list scroll position when changing records. |

### Field labels and submission feedback

Give each field a persistent name with `FormItem.LabelText`. In the example, “Display name” identifies the value and “Enter a display name” tells the user how to fix an empty field. Use `PlaceholderText` for a sample format and `FormItem.Help` for instructions users need while typing. Use `LineEdit.IsReadOnly` for an identifier people need to review or copy. For a temporarily unavailable field, explain nearby what makes it available. [LineEdit](docs/controls/desktop/data-entry/line-edit/overview.md) · [Carbon text input guidelines](https://www.carbondesignsystem.com/building-blocks/core/components/text-input/guidelines)

```xml
<atom:Form FormLayout="Vertical" ValidateTrigger="OnSubmit">
    <atom:FormItem LabelText="Display name" FieldName="displayName" IsRequired="True">
        <atom:FormItem.Validators>
            <atom:FormValidatorProvider>
                <atom:FormStringNotEmptyValidator Message="Enter a display name" />
            </atom:FormValidatorProvider>
        </atom:FormItem.Validators>
        <atom:LineEdit Text="{Binding DisplayName, Mode=TwoWay}" />
    </atom:FormItem>
    <atom:FormItem>
        <atom:SubmitButton Content="Save" ButtonType="Primary" />
    </atom:FormItem>
</atom:Form>
```

In a view declaring `xmlns:atom="https://atomui.net"`, the data context supplies `DisplayName`. Declare the view’s `x:DataType` for compiled bindings.

| User action or outcome | Feedback to provide |
| --- | --- |
| The user selects Save with an empty display name | The example’s `OnSubmit` runs the required-field check on submission. Show “Enter a display name” beside the field and retain the other values. |
| Validation succeeds and the save is pending | Start the application’s save from `Form.Submitted`. The submit button can show `IsLoading`. Have the application guard against duplicate submissions while the request is pending. |
| The save completes or the server rejects it | Show “Saved” after success. For a duplicate name, show “This display name is taken. Choose another.” beside the field. For a connection failure, retain the input and offer “Retry save”. |

Use `Form.SubmitFailed` to handle field validation failures. Handle persistence errors when the application receives the save result. [Form submission contract](docs/controls/desktop/data-entry/form/overview.md)

## Elevation & Depth

Place ordinary content on the page or on a container surface. Menus and Select panels anchor to their trigger. A dialog communicates modality through its mask and focus boundary. The active language supplies the control’s shadow, outline, and mask strength. For example, Nova combines a thin outline ring with the menu shadow and uses an inverse surface for ToolTip. The overlay host owns hit-testing, clipping, placement, and dismissal.

Design state transitions separately from the entrance or exit of a control. Shadcn Select panels move slightly along their placement anchor. PrimeNG Select panels scale in. Control authors use the existing motion slots and `MotionScheme` and declare property `Transitions` in ControlTheme style setters. Opening, submitting, closing, and restoring focus should all complete with motion disabled. [Design language motion overrides](docs/architecture/systems/motion/design-language-overrides.md)

## Shapes

Button and field outlines follow the language, style, and size. These are effective radii for the same medium button in each profile. Its template reads `BorderRadiusMD` from the control view. Avatars, circular buttons, and status dots use their own shape contracts.

```yaml
rounded:
  ant-button: 6px
  nova-button: 10px
  aura-button: 6px
```

## Components

### Choose a control by task

| User task | Choice and rationale | Language-specific appearance |
| --- | --- | --- |
| Save a form or run a command | Use `SubmitButton` inside a Form to enter validation. Use `Button` for a standalone command. Emphasize one primary action per decision. | Fill, label, font weight, padding, and press feedback |
| Enter or choose a value | Use `LineEdit` for free text, `RadioButton` for fixed options people need to compare side by side, and `Select` for a longer list. | Field border, focus ring, selection mark, and option fill |
| Select several items or change a setting | Use `CheckBox` for items submitted together. Use `ToggleSwitch` when changing the switch applies the setting immediately. Give it a stable label such as “Desktop notifications”. | Check mark, track, thumb shape, and feedback |
| Move between destinations, views, or records | Use `SideNav` in a sidebar or `TopNav` in a top bar to go to a destination, `TabControl` to switch views in the same context, and DataGrid row selection to indicate the current record. Keep keyboard focus and selection distinguishable. | Navigation indicator, active tab, header, and selected row fill |
| Group content, mark a category, or explain an exception | Group related content in a `Card`, label a category with a `Tag`, and use an `Alert` for feedback that should stay visible. Pair important states with text or an icon. | Heading hierarchy, semantic colors, padding, and outline |
| Explain, act in place, or request a decision | Use `ToolTip` for a short explanation and `Flyout` for actions anchored to a trigger. Use a modal `Dialog` for a decision that blocks the task, or a `Drawer` for longer detail beside the page. | Surface, radius, shadow, and entrance or exit motion |

Label buttons with their outcome, such as “Save changes” or “Delete draft”. Give icon-only actions an accessible name too. A refresh button can use `AutomationProperties.Name="Refresh list"`. A tooltip can provide further explanation. [Fluent 2 button guidance](https://fluent2.microsoft.design/components/web/react/core/button/usage)

Use the window’s `WindowMessageManager` for a brief result and `WindowNotificationManager` for a notification with a title and details. Supply the actual owner when opening feedback from a themed region so a separate window can inherit the trigger’s theme context. [Desktop controls](docs/controls/desktop/overview.md) · [Theme resource hosts](docs/architecture/systems/theming/application-resource-host.md)

### The primary button in three languages

**Use the same AXAML for the same primary action.** The application expresses intent with `Color` and `Variant`. The template and value package supply the foreground, fill, focus treatment, and geometry. The static sample’s `height` represents the baseline. The actual button uses `MinHeight`.

```xml
<atom:Button Content="Save" Color="Primary" Variant="Solid" SizeType="Middle" />
```

```yaml
components:
  ant-page: { backgroundColor: '{colors.ant-layout}', textColor: '{colors.ant-text}', typography: '{typography.body-md}' }
  ant-content-heading: { backgroundColor: '{colors.ant-surface}', textColor: '{colors.ant-text}', typography: '{typography.headline-md}' }
  ant-button-primary: { backgroundColor: '{colors.ant-primary}', textColor: '{colors.ant-on-primary}', typography: '{typography.body-md}', rounded: '{rounded.ant-button}', height: '{spacing.ant-control-height}', padding: 4px 15px }
  ant-button-primary-hover: { backgroundColor: '{colors.ant-primary-hover}', textColor: '{colors.ant-on-primary}' }
  ant-button-primary-active: { backgroundColor: '{colors.ant-primary-active}', textColor: '{colors.ant-on-primary}' }
  nova-page: { backgroundColor: '{colors.nova-layout}', textColor: '{colors.nova-text}', typography: '{typography.body-md}' }
  nova-content-heading: { backgroundColor: '{colors.nova-surface}', textColor: '{colors.nova-text}', typography: '{typography.headline-md}' }
  nova-button-primary: { backgroundColor: '{colors.nova-primary}', textColor: '{colors.nova-on-primary}', typography: '{typography.label-medium}', rounded: '{rounded.nova-button}', height: '{spacing.nova-control-height}', padding: 4px 15px }
  nova-button-primary-hover: { backgroundColor: '{colors.nova-primary-hover}', textColor: '{colors.nova-on-primary}' }
  aura-page: { backgroundColor: '{colors.aura-layout}', textColor: '{colors.aura-text}', typography: '{typography.body-md}' }
  aura-content-heading: { backgroundColor: '{colors.aura-surface}', textColor: '{colors.aura-text}', typography: '{typography.headline-md}' }
  aura-button-primary: { backgroundColor: '{colors.aura-primary}', textColor: '{colors.aura-on-primary}', typography: '{typography.label-medium}', rounded: '{rounded.aura-button}', height: '{spacing.aura-control-height}', padding: 5.5px 11px }
  aura-button-primary-hover: { backgroundColor: '{colors.aura-primary-hover}', textColor: '{colors.aura-on-primary}' }
  aura-button-primary-active: { backgroundColor: '{colors.aura-primary-active}', textColor: '{colors.aura-on-primary}' }
```

An ordinary Nova primary button moves down 1 DIP on press and keeps its current resting or hover fill. Preserve that movement in a pressed frame. Popup triggers follow their own placement rules. [Button values](src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Buttons/ButtonTokenCalculator.cs) · [Button state styles](src/AtomUI.Desktop.Controls/Buttons/Themes/ButtonAppearanceResources.axaml)

## Do's and Don'ts

- Record the language, style, appearance, and density on the design. Complete the task with long labels and enlarged text. Check that a field error is fully readable and that the final action is reachable by scrolling.
- Walk the form with Tab and Shift+Tab. Focus should follow the order of entry. In a single-choice Select, navigate to another candidate and press Esc. The original value should remain selected. Reopen it and press Enter to commit the active candidate. [Select keyboard behavior](docs/controls/desktop/data-entry/select/overview.md)
- Switch between the languages the product supports. Entered values and commands should still work, scoped styles should resolve to the same public parts, and sibling regions should retain their own values. [Multi-language control contracts](docs/engineering/development/multi-language-control-contracts.md)

## Customization

### Customize by scope

| Design need | AtomUI entry point | What it affects |
| --- | --- | --- |
| Emphasize one Save button | Set `Color` and `Variant` on the instance | That button |
| Give one account card more body padding | Use the generated `CardBodyStyle` in that Card’s `Styles` | The card’s public `body` part. See the [part example](#stable-parts-and-templates). |
| Change density or button padding in one toolbar | Wrap it in a `ThemeConfigProvider`. Use `WithDensity` for the region and `WithControl(ButtonTokens.Identity, …)` for Button content padding. | The subtree inherits density. Control token overrides match by identity. `SubmitButton` has its own identity. |
| Reuse a brand palette in an application | Define a named theme for the target language and configure its `ColorPrimary` seed | Scopes using or inheriting that theme. The language derives state colors. |

For a structural change in one language, see [language templates and part contracts](#stable-parts-and-templates). [AtomUI theme customization](docs/guides/theming/customization.md) · [Material UI’s customization guide](https://mui.com/material-ui/customization/how-to-customize/)

### Packages and startup

| Owner | Design responsibility |
| --- | --- |
| Core and control packages | Core declares the global token vocabulary. A control package owns public properties, state, events, default ControlThemes, Own Token declarations, and Semantic Part contracts. |
| `AtomUI.DesignLanguages.<Lang>` | Declares the available axes, seeds, language-specific tokens, and global derivation. Registers the language’s official named themes. |
| `<ControlPackage>.Themes.<Lang>` | References the control and language packages. Supplies Own Tokens and control-specific global values and can contribute a language template, behavior, or motion. |
| Application or brand theme package | Chooses the language and style. Named themes and scoped configuration express brand colors, fonts, and control overrides. An XML v2 named theme belongs to a language and can fix axes and lock adjustable seeds. [Theme XML v2](docs/reference/theming/theme-definition-xml-v2.md) |

Seeds feed the language’s global derivation. Control rules then produce the effective globals and Own Tokens for each control. Explicit Map, Alias, and Own values are preserved at their respective stage. The runtime publishes a theme snapshot for templates to read through resources. For a brand color change, start with the seed so links, focus, and state colors respond according to the active language. [Token evaluation](docs/architecture/systems/theming/language-token-evaluation.md)

A desktop application using the three languages references `AtomUI.Desktop.Controls.Themes.AntDesign`, `AtomUI.Desktop.Controls.Themes.Shadcn`, and `AtomUI.Desktop.Controls.Themes.PrimeNG`. If it uses DataGrid or ColorPicker, it also enables that control package and references its value package for each enabled language. The generated startup image matches referenced values to each control-package/language pair. Each enabled language needs rules for the Own Tokens of the controls in use. Startup reports any missing required rule. Select explicitly with `UseValues(...)` when a pair has multiple candidates. Pass the following method to `appBuilder.UseAtomUI(Configure)`. [Gallery startup configuration](controlgallery/AtomUIGallery.Desktop/GalleryApplication.cs)

```csharp
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.DesignLanguages.Shadcn;

static void Configure(IAtomUIBuilder builder)
{
    builder.UseDesktopControls();
    builder.UseAntDesign(ant => ant.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
    builder.UseShadcn();
    builder.UsePrimeNG();
    builder.WithInitialDesignLanguage<AntDesignLanguage>();
}
```

### Selection and scoped overrides

Use `IThemeManager.Languages` and `Themes` to populate a picker. Shadcn and PrimeNG provide language-default entries named `$Shadcn` and `$PrimeNG`. The following call selects dark, compact Nova in an initialized UI. Use `FollowSystemAppearance()` to track the OS. Styles belong to a language. A named theme’s fixed axes and locked seeds take precedence over user choices.

```csharp
using AtomUI;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using Avalonia;

var manager = Application.Current!.GetThemeManager()!;
var result = await manager.ApplyAsync(
    ThemeSelection.Of<ShadcnLanguage>(ShadcnStyles.Nova)
                  .WithAppearance(ThemeAppearance.Dark)
                  .WithDensity(DesignDensity.Compact));
```

Update the picker according to `result.Status`. A `Committed` or `NoOp` result means the requested theme is in effect.

Nest a `ThemeConfigProvider` to change one region. A local configuration can use `WithLanguage("Shadcn")` to select an enabled language for that region. Appearance and density inherit independently. With a dark parent, the configuration below makes the subtree compact and gives its Buttons custom padding. Replace the immutable `Config` when the setting changes. [Scope merging and publication](docs/architecture/systems/theming/runtime.md)

```csharp
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.Languages;

public ThemeConfig LocalThemeConfig { get; } = new ThemeConfigBuilder()
    .WithDensity(DesignDensity.Compact)
    .WithControl(ButtonTokens.Identity, new ControlThemeConfigBuilder()
        .WithToken(nameof(ButtonToken.ContentPadding), "12,3")
        .Build())
    .Build();
```

```xml
<atom:ThemeConfigProvider Config="{Binding LocalThemeConfig}">
    <atom:Button Content="Save" Color="Primary" Variant="Solid" />
</atom:ThemeConfigProvider>
```

`SharedTokenResource` reads a global value in the current scope. `ButtonTokenResource` reads Button’s effective global values and Own Tokens. A shared template primitive uses `OwnerTokenResource` for its owner’s effective globals. A control override applies to that identity. A `ThemeConfigProvider` establishes the scope for a subtree. [Theme customization](docs/guides/theming/customization.md)

### Stable parts and templates

To change only the body padding of a Card, target its public `body` part with the generated `CardBodyStyle`. This example makes padding follow the spacing of the surrounding scope. The default and language templates must expose the same promised target to that style.

```xml
<atom:Card Header="Account">
    <atom:Card.Styles>
        <Style Selector="atom|Card">
            <atom:CardBodyStyle x:SetterTargetType="Border">
                <Setter Property="Padding" Value="{atom:SharedTokenResource PaddingLG}" />
            </atom:CardBodyStyle>
        </Style>
    </atom:Card.Styles>
    <TextBlock Text="Account details" />
</atom:Card>
```

When a language needs a different template structure, its value package can export a compiled ControlTheme keyed by control type. The framework checks the current language, its registered base languages, and finally the control package’s default theme. Explicit application themes follow Avalonia’s resource and property precedence. [Semantic Part contracts](docs/architecture/systems/theming/semantic-parts.md) · [Theme override registration](docs/architecture/foundations/control-registration-contracts.md)

## Sources & Maintenance

The three profiles were checked on **2026-12-06**. `version: alpha` identifies the DESIGN.md format version. When seeds, control rules, or templates change, read the effective runtime values for the same language, style, appearance, density, and idiom, then check the control state that consumes them. Update the YAML, tables, and examples in both editions and validate the format and links.

- For language ownership, evaluation order, and explicit overrides, see the [design language architecture](docs/architecture/systems/theming/design-languages.md). For new languages, value packages, and derived rules, see [writing a design language](docs/guides/theming/writing-design-languages.md).
- The seeds and styles behind the three references are documented in [Daybreak Blue](src/DesignLanguages/AntDesign/AtomUI.DesignLanguages.AntDesign/Themes/DaybreakBlue.theme.xml), the [Shadcn language package](src/DesignLanguages/Shadcn/AtomUI.DesignLanguages.Shadcn/README.md), and the [PrimeNG language package](src/DesignLanguages/PrimeNG/AtomUI.DesignLanguages.PrimeNG/README.md).
- The static projection uses the fields and units in the [DESIGN.md format specification](https://github.com/google-labs-code/design.md/blob/main/docs/spec.md).

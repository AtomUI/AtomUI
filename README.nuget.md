## AtomUI

AtomUI is an Ant Design 6 component system for Avalonia/.NET desktop applications. It brings Ant Design's enterprise
interaction patterns, visual language, design tokens and theme customization model to native cross-platform apps on
Windows, macOS and Linux.

### Highlights

- Ant Design 6 style desktop controls for layout, navigation, data entry, feedback and data display.
- Token-driven themes built on Avalonia styles, resources and design-token generation.
- Native desktop integration for window chrome, popups, overlays and platform-specific interaction details.
- A production Gallery application for exploring controls, examples and documentation.
- Source generators for theme tokens, localization and control infrastructure.

### Package Areas

- `AtomUI.Desktop.Controls`: the main desktop control library.
- `AtomUI.Desktop.Controls.DataGrid`: advanced table, filtering, sorting and row-detail scenarios.
- `AtomUI.Desktop.Controls.ColorPicker`: desktop color picking controls and supporting primitives.
- `AtomUI.Desktop.Controls.Extras`: stable supplemental controls beyond the Ant Design core set.
- `AtomUI.Icons.AntDesign`: Ant Design icon assets for AtomUI controls and applications.

### Design languages

Enable a design language and register its value packages for the controls used by your application. For desktop
Ant Design, install `AtomUI.Desktop.Controls.Themes.AntDesign` and configure
`UseAntDesign(language => language.AddDesktopControls())` alongside `UseDesktopControls()`.
ColorPicker and DataGrid each have an additional Ant Design value package.
Shadcn and PrimeNG follow the same package structure.

Align control, theme and generator packages at `6.4.0-preview.2`. Review tab close permissions and generated API annotations, then rebuild your app and compiled AXAML.
[Upgrade from preview.1](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.2/docs/releases/6.4.0-preview.2-api-changes.md) · [Start here for 6.3.5](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.2/docs/releases/6.4.0-preview.1-api-changes.md)

The planned 6.4.0 release includes breaking changes for 6.3.5 users. See the [migration paths for 6.3.5 and both previews](https://github.com/AtomUI/AtomUI/blob/release/6.0/docs/releases/6.4.0-api-changes.md).

### Requirements

- .NET 8, .NET 10, or .NET 11.
- Avalonia 12.2.2.
- Windows, macOS or Linux desktop applications.

### Links

- Repository: https://github.com/AtomUI/AtomUI
- Issues: https://github.com/AtomUI/AtomUI/issues
- Samples: https://github.com/AtomUI/AtomUI.Samples

### License

Projects using AtomUI OSS must comply with LGPL v3. Commercial applications, including internal company software,
personal commercial products and outsourced projects, may use AtomUI for free when linking to the published binaries.
If you customize AtomUI from source code, you must either open source the modified code under the license terms or
purchase a commercial license.

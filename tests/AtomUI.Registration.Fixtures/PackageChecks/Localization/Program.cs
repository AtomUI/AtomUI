using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Localization;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Localization;
using Avalonia;
using Avalonia.Headless;

var portuguese = LanguageTag.Parse("pt-BR");
AppBuilder.Configure<LocalizedApp>()
          .UseHeadless(new AvaloniaHeadlessPlatformOptions())
          .UseAtomUI(builder =>
          {
              builder.UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS, LanguageTags.EnGB, portuguese]);
              builder.UseDesktopControls().UseAntDesign(language => language.AddDesktopControls());
          })
          .SetupWithoutStarting();
var localizer = Application.Current!.GetLocalizer()!;
var manager = Application.Current!.GetLanguageManager()!;

Expect(DialogLangResourceKind.Abort, "Abort");
manager.ChangeLanguage(portuguese);
Expect(DialogLangResourceKind.Abort, "Interromper");
Expect(DialogLangResourceKind.Apply, "Aplicar");
// There is no en-GB catalog, so its text comes from en-US.
manager.ChangeLanguage(LanguageTags.EnGB);
Expect(DialogLangResourceKind.Apply, "Apply");
try
{
    manager.ChangeLanguage(LanguageTags.JaJP);
}
catch (LanguageNotSupportedException)
{
    Console.WriteLine($"LOCALIZATION_PASS net{Environment.Version.Major}.0");
    return;
}
throw new InvalidOperationException("Unsupported language accepted.");

void Expect(DialogLangResourceKind key, string expected)
{
    var actual = localizer.Get(key);
    if (actual != expected)
    {
        throw new InvalidOperationException($"Expected '{expected}' for {key}, got '{actual}'.");
    }
}

/// <summary>
/// The generator adds the service registration to this partial class.
/// </summary>
internal sealed partial class LocalizedApp : Application;

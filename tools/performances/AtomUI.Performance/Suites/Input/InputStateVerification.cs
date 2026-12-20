using AtomUI.Theme;
using AtomUI.Theme.Languages;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme.DesignTokens;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using AtomTextBox = AtomUI.Desktop.Controls.TextBox;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunInputStateVerification()
    {
        var failures = new List<string>();
        VerifyInputSelectionTokenMapping(failures);
        VerifyTextBoxRuntimeSlots(failures);
        VerifyTextAreaRuntimeSlots(failures);
        VerifySearchEditRuntimeSlots(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Input state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Input state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }

        return false;
    }

    private static DesignToken DeriveAntDesign(ThemeAppearance appearance, out Color palettePrimary)
    {
        var language = new AntDesignLanguage();
        var variant  = new DesignVariant(AntDesignLanguage.DefaultStyle, appearance, DesignDensity.Default, DesignIdiom.Desktop);
        var token    = new DesignToken();
        var seeds    = new AntDesignToken();
        language.DefineSeeds(variant, token, seeds);
        language.DeriveLanguage(variant, token, seeds);
        // Selection uses the palette swatch. DeriveGlobal subsequently fits solid primary
        // surfaces for contrast, which can change ColorPrimary without changing selection.
        palettePrimary = token.ColorPrimary;
        language.DeriveGlobal(new TokenEvaluationContext<AntDesignToken>(variant, seeds), token);
        return token;
    }

    private static void VerifyInputSelectionTokenMapping(ICollection<string> failures)
    {
        // The Ant Design derivation of the light and dark variants, in the order ThemeCompiler runs it.
        var defaultToken = DeriveAntDesign(ThemeAppearance.Light, out var palettePrimary);

        Expect(defaultToken.SelectionBackground == palettePrimary,
            $"Default SelectionBackground should use the primary palette swatch ({palettePrimary}), actual {defaultToken.SelectionBackground}.",
            failures);
        Expect(defaultToken.SelectionForeground == defaultToken.ColorWhite,
            $"Default SelectionForeground should use ColorWhite ({defaultToken.ColorWhite}), actual {defaultToken.SelectionForeground}.",
            failures);

        var darkToken = DeriveAntDesign(ThemeAppearance.Dark, out _);

        Expect(darkToken.SelectionBackground == darkToken.ColorPrimary,
            $"Dark SelectionBackground should use ColorPrimary ({darkToken.ColorPrimary}), actual {darkToken.SelectionBackground}.",
            failures);
        Expect(darkToken.SelectionForeground == darkToken.ColorWhite,
            $"Dark SelectionForeground should use ColorWhite ({darkToken.ColorWhite}), actual {darkToken.SelectionForeground}.",
            failures);

        VerifyInputSelectionBrushes(new AtomTextBox
        {
            Width = 260,
            Text  = "selection"
        }, defaultToken.SelectionBackground, Colors.White, "TextBox", failures);
        VerifyInputSelectionBrushes(new LineEdit
        {
            Width = 260,
            Text  = "selection"
        }, defaultToken.SelectionBackground, Colors.White, "LineEdit", failures);
        VerifyInputSelectionBrushes(new SearchEdit
        {
            Width = 260,
            Text  = "selection"
        }, defaultToken.SelectionBackground, Colors.White, "SearchEdit", failures);
        VerifyInputSelectionBrushes(new TextArea
        {
            Width = 260,
            Text  = "selection"
        }, defaultToken.SelectionBackground, Colors.White, "TextArea", failures);
        VerifyTextPresenterSelectionForeground(failures);
    }

    private static void VerifyInputSelectionBrushes(Avalonia.Controls.TextBox textBox,
                                                    Color expectedSelectionBackground,
                                                    Color expectedSelectionForeground,
                                                    string label,
                                                    ICollection<string> failures)
    {
        using var realized = RealizeControl(textBox);
        RefreshLayout(realized.Window);

        Expect(GetSolidBrushColor(textBox.SelectionBrush) == expectedSelectionBackground,
            $"{label} SelectionBrush should use the Ant Design primary selection token.",
            failures);
        Expect(GetSolidBrushColor(textBox.SelectionForegroundBrush) == expectedSelectionForeground,
            $"{label} SelectionForegroundBrush should use the Ant Design selected-text foreground token.",
            failures);

        var presenter = FindVisualByName<TextPresenter>(textBox, "PART_TextPresenter");
        Expect(presenter != null,
            $"{label} should realize PART_TextPresenter for text selection rendering.",
            failures);
        Expect(GetSolidBrushColor(presenter?.SelectionBrush) == expectedSelectionBackground,
            $"{label} PART_TextPresenter SelectionBrush should use the Ant Design primary selection token.",
            failures);
        Expect(GetSolidBrushColor(presenter?.SelectionForegroundBrush) == expectedSelectionForeground,
            $"{label} PART_TextPresenter SelectionForegroundBrush should use the Ant Design selected-text foreground.",
            failures);
        if (presenter != null)
        {
            textBox.SetCurrentValue(Avalonia.Controls.TextBox.SelectionStartProperty, 1);
            textBox.SetCurrentValue(Avalonia.Controls.TextBox.SelectionEndProperty, 5);
            presenter.SetCurrentValue(TextPresenter.ShowSelectionHighlightProperty, true);
            Expect(GetTextWithForeground(presenter, expectedSelectionForeground) == "elec",
                $"{label} PART_TextPresenter should render the selected text with the selection foreground token.",
                failures);
        }
    }

    private static void VerifyTextPresenterSelectionForeground(ICollection<string> failures)
    {
        var presenter = new TextPresenter
        {
            Text                     = "selection",
            Foreground               = Brush(Colors.Black),
            SelectionForegroundBrush = Brush(Colors.Red),
            SelectionStart           = 1,
            SelectionEnd             = 5,
            ShowSelectionHighlight   = true
        };
        using var realized = RealizeControl(presenter);
        RefreshLayout(realized.Window);

        VerifySelectedText(Colors.Red, "elec", "initial selection");

        presenter.SetCurrentValue(TextPresenter.SelectionForegroundBrushProperty, Brush(Colors.White));
        VerifySelectedText(Colors.White, "elec", "selection foreground change");

        presenter.SetCurrentValue(TextPresenter.SelectionStartProperty, 2);
        VerifySelectedText(Colors.White, "lec", "selection start change");

        presenter.SetCurrentValue(TextPresenter.SelectionEndProperty, 8);
        VerifySelectedText(Colors.White, "lectio", "selection end change");

        presenter.SetCurrentValue(TextPresenter.ShowSelectionHighlightProperty, false);
        VerifySelectedText(Colors.White, string.Empty, "hidden selection");

        presenter.SetCurrentValue(TextPresenter.ShowSelectionHighlightProperty, true);
        VerifySelectedText(Colors.White, "lectio", "restored selection");

        presenter.SetCurrentValue(TextPresenter.SelectionForegroundBrushProperty, null);
        VerifySelectedText(Colors.Black, "selection", "null selection foreground");

        presenter.SetCurrentValue(TextPresenter.SelectionStartProperty, 3);
        presenter.SetCurrentValue(TextPresenter.SelectionEndProperty, 0);
        VerifySelectedText(Colors.Black, "selection", "reversed selection without foreground override");

        presenter.SetCurrentValue(TextPresenter.SelectionForegroundBrushProperty, Brush(Colors.Red));
        VerifySelectedText(Colors.Red, "sel", "restored foreground on reversed selection");

        void VerifySelectedText(Color color, string expected, string state)
        {
            var actual = GetTextWithForeground(presenter, color);
            Expect(actual == expected,
                $"TextPresenter should render '{expected}' with {color} after {state}, actual '{actual}'.",
                failures);
        }
    }

    private static string GetTextWithForeground(TextPresenter presenter, Color color)
    {
        return string.Concat(presenter.TextLayout.TextLines
            .SelectMany(static line => line.TextRuns)
            .Where(run => GetSolidBrushColor(run.Properties?.ForegroundBrush) == color)
            .Select(static run => run.Text.ToString()));
    }

    private static void VerifyTextBoxRuntimeSlots(ICollection<string> failures)
    {
        var textBox = new AtomTextBox
        {
            Width = 260,
            Text  = "abc"
        };
        using var realized = RealizeControl(textBox);

        Expect(FindVisualByName<InputClearIconButton>(textBox, "PART_ClearButton") == null,
            "TextBox default should not create PART_ClearButton.", failures);
        Expect(FindVisualByName<RevealButton>(textBox, "PART_RevealButton") == null,
            "TextBox default should not create PART_RevealButton.", failures);
        Expect(FindVisualByName<ContentPresenter>(textBox, "FormFeedBack") == null,
            "TextBox default should not create FormFeedBack presenter.", failures);
        Expect(FindVisualByName<ContentPresenter>(textBox, "PART_RightAddOn") == null,
            "TextBox default should not create PART_RightAddOn presenter.", failures);
        Expect(FindVisualByName<Avalonia.Controls.TextBlock>(textBox, "TextCountIndicator") == null,
            "TextBox default should not create TextCountIndicator.", failures);

        textBox.SetCurrentValue(AtomTextBox.IsClearButtonEnabledProperty, true);
        RefreshLayout(realized.Window);
        var clearButton = FindVisualByName<InputClearIconButton>(textBox, "PART_ClearButton");
        Expect(clearButton != null, "TextBox should create PART_ClearButton when clear is visible.", failures);
        Expect(clearButton?.Icon is CloseCircleFilled,
            "TextBox clear button should use the default clear icon when ClearIcon is unset.", failures);
        var customClearIcon = new InfoCircleOutlined();
        textBox.SetCurrentValue(AtomTextBox.ClearIconProperty, customClearIcon);
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(clearButton?.Icon, customClearIcon),
            "TextBox clear button should sync a custom ClearIcon.", failures);
        textBox.SetCurrentValue(AtomTextBox.ClearIconProperty, null);
        RefreshLayout(realized.Window);
        Expect(clearButton?.Icon is CloseCircleFilled,
            "TextBox clear button should restore the default clear icon after ClearIcon is cleared.", failures);
        clearButton?.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent, clearButton));
        RefreshLayout(realized.Window);
        Expect(string.IsNullOrEmpty(textBox.Text), "TextBox clear button should clear Text.", failures);
        Expect(clearButton is { IsVisible: false } && clearButton.GetVisualParent() != null,
            "Clearing the text should hide the reusable clear button.", failures);

        textBox.SetCurrentValue(Avalonia.Controls.TextBox.TextProperty, "secret");
        RefreshLayout(realized.Window);
        Expect(clearButton is { IsVisible: true } &&
               ReferenceEquals(clearButton, FindVisualByName<InputClearIconButton>(textBox, "PART_ClearButton")),
            "Typing again should reuse the same clear button.", failures);
        textBox.SetCurrentValue(AtomTextBox.IsClearButtonEnabledProperty, false);
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<InputClearIconButton>(textBox, "PART_ClearButton") == null,
            "Disabling clear should remove PART_ClearButton.", failures);
        Expect(clearButton?.GetVisualParent() == null,
            "Removed TextBox clear button should not keep a visual parent.", failures);

        textBox.SetCurrentValue(Avalonia.Controls.TextBox.PasswordCharProperty, '*');
        textBox.SetCurrentValue(AtomTextBox.IsRevealButtonEnabledProperty, true);
        RefreshLayout(realized.Window);
        var revealButton = FindVisualByName<RevealButton>(textBox, "PART_RevealButton");
        Expect(revealButton != null, "TextBox should create PART_RevealButton when reveal is enabled.", failures);
        textBox.SetCurrentValue(Avalonia.Controls.TextBox.RevealPasswordProperty, true);
        RefreshLayout(realized.Window);
        Expect(revealButton?.IsChecked == true,
            "TextBox RevealPassword should sync to RevealButton.", failures);
        revealButton?.SetCurrentValue(ToggleButton.IsCheckedProperty, false);
        RefreshLayout(realized.Window);
        Expect(!textBox.RevealPassword,
            "TextBox RevealButton IsChecked should sync back to RevealPassword.", failures);
        textBox.SetCurrentValue(AtomTextBox.IsRevealButtonEnabledProperty, false);
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<RevealButton>(textBox, "PART_RevealButton") == null,
            "TextBox should remove PART_RevealButton when reveal is disabled.", failures);
        Expect(revealButton?.GetVisualParent() == null,
            "Removed TextBox reveal button should not keep a visual parent.", failures);

        textBox.SetCurrentValue(Avalonia.Controls.TextBox.TextProperty, "count");
        textBox.SetCurrentValue(Avalonia.Controls.TextBox.MaxLengthProperty, 20);
        textBox.SetCurrentValue(AtomTextBox.IsShowCountProperty, true);
        RefreshLayout(realized.Window);
        var countIndicator = FindVisualByName<Avalonia.Controls.TextBlock>(textBox, "TextCountIndicator");
        Expect(countIndicator?.Text == "5 / 20",
            $"TextBox count indicator should show '5 / 20', actual '{countIndicator?.Text}'.", failures);
        textBox.SetCurrentValue(Avalonia.Controls.TextBox.MaxLengthProperty, 30);
        RefreshLayout(realized.Window);
        Expect(countIndicator?.Text == "5 / 30",
            $"TextBox count indicator should update after MaxLength changes, actual '{countIndicator?.Text}'.", failures);
        textBox.SetCurrentValue(AtomTextBox.IsShowCountProperty, false);
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<Avalonia.Controls.TextBlock>(textBox, "TextCountIndicator") == null,
            "TextBox should remove TextCountIndicator when count is disabled.", failures);
        Expect(countIndicator?.GetVisualParent() == null,
            "Removed TextBox count indicator should not keep a visual parent.", failures);

        var leftContent = new Avalonia.Controls.TextBlock { Text = "left" };
        textBox.SetCurrentValue(Avalonia.Controls.TextBox.InnerLeftContentProperty, leftContent);
        RefreshLayout(realized.Window);
        var leftPresenter = FindVisualByName<ContentPresenter>(textBox, "InnerLeftContentPresenter");
        Expect(leftPresenter is { IsVisible: true } && ReferenceEquals(leftPresenter.Content, leftContent),
            "TextBox left addon presenter should hold InnerLeftContent.", failures);
        textBox.SetCurrentValue(Avalonia.Controls.TextBox.InnerLeftContentProperty, null);
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<ContentPresenter>(textBox, "PART_LeftAddOn") == null,
            "Clearing InnerLeftContent should not leave a separate add-on presenter.", failures);
        Expect(leftPresenter is { Content: null, IsVisible: false } && leftPresenter.GetVisualParent() != null,
            "TextBox should clear and hide its inner left presenter.", failures);

        var rightContent = new Avalonia.Controls.TextBlock { Text = "right" };
        textBox.SetCurrentValue(Avalonia.Controls.TextBox.InnerRightContentProperty, rightContent);
        RefreshLayout(realized.Window);
        var rightPresenter = FindVisualByName<ContentPresenter>(textBox, "InnerRightContentPresenter");
        Expect(rightPresenter is { IsVisible: true } && ReferenceEquals(rightPresenter.Content, rightContent),
            "TextBox right addon presenter should hold InnerRightContent.", failures);
        textBox.SetCurrentValue(Avalonia.Controls.TextBox.InnerRightContentProperty, null);
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<ContentPresenter>(textBox, "PART_RightAddOn") == null,
            "Clearing InnerRightContent should not leave a separate add-on presenter.", failures);
        Expect(rightPresenter is { Content: null, IsVisible: false } && rightPresenter.GetVisualParent() != null,
            "TextBox should clear and hide its inner right presenter.", failures);
    }

    private static void VerifyTextAreaRuntimeSlots(ICollection<string> failures)
    {
        var textArea = new TextArea
        {
            Width = 260,
            Text  = "abc"
        };
        using var realized = RealizeControl(textArea);

        var initialHandle = FindVisualByName<ResizeHandle>(textArea, "PART_ResizeHandle");
        Expect(initialHandle is { IsVisible: false },
            "The TextArea template should initially hide its resize handle.", failures);
        Expect(FindVisualByName<Avalonia.Controls.TextBlock>(textArea, "TextCountIndicator") == null,
            "TextArea default should not create TextCountIndicator.", failures);

        textArea.SetCurrentValue(TextArea.IsResizableProperty, true);
        RefreshLayout(realized.Window);
        var resizeHandle = FindVisualByName<ResizeHandle>(textArea, "PART_ResizeHandle");
        Expect(resizeHandle != null, "TextArea should create PART_ResizeHandle when IsResizable is true.", failures);
        Expect(resizeHandle is { IsVisible: true } && ReferenceEquals(initialHandle, resizeHandle),
            "TextArea should show its own resize handle when IsResizable is true.", failures);
        textArea.SetCurrentValue(TextArea.IsResizableProperty, false);
        RefreshLayout(realized.Window);
        Expect(resizeHandle is { IsVisible: false } && resizeHandle.GetVisualParent() != null,
            "TextArea should hide the same handle when resizing is disabled.", failures);

        textArea.SetCurrentValue(Avalonia.Controls.TextBox.MaxLengthProperty, 20);
        textArea.SetCurrentValue(TextArea.IsShowCountProperty, true);
        RefreshLayout(realized.Window);
        var countIndicator = FindVisualByName<Avalonia.Controls.TextBlock>(textArea, "TextCountIndicator");
        Expect(countIndicator?.Text == "3 / 20",
            $"TextArea count indicator should show '3 / 20', actual '{countIndicator?.Text}'.", failures);
        textArea.SetCurrentValue(Avalonia.Controls.TextBox.MaxLengthProperty, 30);
        RefreshLayout(realized.Window);
        Expect(countIndicator?.Text == "3 / 30",
            $"TextArea count indicator should update after MaxLength changes, actual '{countIndicator?.Text}'.", failures);
        textArea.SetCurrentValue(TextArea.IsShowCountProperty, false);
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<Avalonia.Controls.TextBlock>(textArea, "TextCountIndicator") == null,
            "TextArea should remove TextCountIndicator when count is disabled.", failures);
        Expect(countIndicator?.GetVisualParent() == null,
            "Removed TextArea count indicator should not keep a visual parent.", failures);

        textArea.SetCurrentValue(Avalonia.Controls.TextBox.TextProperty, "clear");
        textArea.SetCurrentValue(TextArea.IsClearButtonEnabledProperty, true);
        RefreshLayout(realized.Window);
        var clearButton = FindVisualByName<InputClearIconButton>(textArea, "PART_ClearButton");
        Expect(clearButton?.Icon is CloseCircleFilled,
            "TextArea clear button should use the default clear icon when ClearIcon is unset.", failures);
        var customClearIcon = new InfoCircleOutlined();
        textArea.SetCurrentValue(TextArea.ClearIconProperty, customClearIcon);
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(clearButton?.Icon, customClearIcon),
            "TextArea clear button should sync a custom ClearIcon.", failures);
        textArea.SetCurrentValue(TextArea.ClearIconProperty, null);
        RefreshLayout(realized.Window);
        Expect(clearButton?.Icon is CloseCircleFilled,
            "TextArea clear button should restore the default clear icon after ClearIcon is cleared.", failures);
    }

    private static void VerifySearchEditRuntimeSlots(ICollection<string> failures)
    {
        var searchEdit = new SearchEdit
        {
            Width = 260,
            Text  = "search"
        };
        using var realized = RealizeControl(searchEdit);

        // SearchButton 控件类型已移除：搜索按钮现在是 SearchEditDecoratedBox 模板中的 atom:Button#PART_RightAddOn
        Expect(FindVisualByName<Button>(searchEdit, "PART_RightAddOn") != null,
            "SearchEdit should keep its search button.", failures);
        Expect(FindVisualByName<InputClearIconButton>(searchEdit, "PART_ClearButton") == null,
            "SearchEdit default should not create a clear button.", failures);

        var leftAddOn = new Avalonia.Controls.TextBlock { Text = "https://" };
        searchEdit.SetCurrentValue(LineEdit.LeftAddOnProperty, leftAddOn);
        RefreshLayout(realized.Window);
        var leftPresenter = FindVisualByName<ContentPresenter>(searchEdit, "PART_LeftAddOnPresenter");
        Expect(ReferenceEquals(leftPresenter?.Content, leftAddOn),
            "SearchEdit left addon presenter should hold LeftAddOn.", failures);
        searchEdit.SetCurrentValue(LineEdit.LeftAddOnProperty, null);
        RefreshLayout(realized.Window);
        Expect(leftPresenter?.Content == null,
            "SearchEdit static left addon presenter should clear Content after clearing LeftAddOn.", failures);

        searchEdit.SetCurrentValue(AtomTextBox.IsClearButtonEnabledProperty, true);
        RefreshLayout(realized.Window);
        var contentRightPresenter = FindVisualByName<ContentPresenter>(searchEdit, "PART_ContentRightAddOn");
        Expect(contentRightPresenter != null,
            "SearchEdit should create content-right presenter when clear accessory is visible.", failures);
        var clearButton = FindVisualByName<InputClearIconButton>(searchEdit, "PART_ClearButton");
        Expect(clearButton != null,
            "SearchEdit should create clear button in dynamic content-right presenter.", failures);
        Expect(clearButton?.Icon is CloseCircleFilled,
            "SearchEdit clear button should use the default clear icon when ClearIcon is unset.", failures);
        var customClearIcon = new InfoCircleOutlined();
        searchEdit.SetCurrentValue(AtomTextBox.ClearIconProperty, customClearIcon);
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(clearButton?.Icon, customClearIcon),
            "SearchEdit clear button should sync a custom ClearIcon.", failures);
        searchEdit.SetCurrentValue(AtomTextBox.ClearIconProperty, null);
        RefreshLayout(realized.Window);
        Expect(clearButton?.Icon is CloseCircleFilled,
            "SearchEdit clear button should restore the default clear icon after ClearIcon is cleared.", failures);
        searchEdit.SetCurrentValue(AtomTextBox.IsClearButtonEnabledProperty, false);
        RefreshLayout(realized.Window);
        Expect(FindVisualByName<InputClearIconButton>(searchEdit, "PART_ClearButton") == null,
            "SearchEdit should remove clear button after clear accessory is disabled.", failures);
        Expect(contentRightPresenter?.GetVisualParent() != null,
            "SearchEdit keeps the static content-right presenter in the template.", failures);
    }
}

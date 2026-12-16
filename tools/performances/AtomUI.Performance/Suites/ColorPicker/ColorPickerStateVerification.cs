using System.Reflection;
using AtomUI.Desktop.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

using AtomColorPicker = AtomUI.Desktop.Controls.ColorPicker;

internal static partial class Program
{
    private static bool RunColorPickerStateVerification()
    {
        var failures = new List<string>();
        VerifyColorPickerClickTrigger(failures);
        VerifyColorPickerHoverIgnoresClickHandler(failures);
        VerifyColorPickerFocusTrigger(failures);
        VerifyColorPickerTriggerSubscriptionLifecycle(failures);
        VerifyColorPickerWindowDeactivatedSubscriptionLifecycle(failures);
        VerifyGradientColorPickerViewTemplateBindings(failures);
        VerifyColorSpectrumBrushReuse(failures);
        VerifyColorPickerViewHsvBrushReuse(failures);
        VerifyTransparentBgBrushReuse(failures);
        VerifyGradientColorPickerTrackPropertyOwner(failures);
        VerifyPaletteGroupSelectionDoesNotLeakAcrossInstances(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("ColorPicker state verification passed.");
            return true;
        }

        Console.Error.WriteLine("ColorPicker state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyColorPickerClickTrigger(ICollection<string> failures)
    {
        var picker = CreateColorPicker();
        using var realized = RealizeControl(picker);

        Expect(!GetColorPickerIsOpen(picker),
            "Click ColorPicker should start closed.",
            failures);
        Expect(GetColorPickerTriggerSubscriptions(picker) == null,
            "Click ColorPicker should not create per-instance trigger subscriptions.",
            failures);

        Expect(RaisePointerPressedAttemptsColorPickerOpen(picker, realized.Window, failures),
            "Click ColorPicker should attempt to open on anchor pointer press.",
            failures);
    }

    private static void VerifyColorPickerHoverIgnoresClickHandler(ICollection<string> failures)
    {
        var picker = CreateColorPicker();
        picker.TriggerType = FlyoutTriggerType.Hover;

        using var realized = RealizeControl(picker);
        RaisePrimaryPointerPressed(picker, realized.Window);
        RefreshLayout(realized.Window);

        Expect(!GetColorPickerIsOpen(picker),
            "Hover ColorPicker should not be toggled by the click class handler.",
            failures);
    }

    private static void VerifyColorPickerFocusTrigger(ICollection<string> failures)
    {
        var picker = CreateColorPicker();
        picker.TriggerType = FlyoutTriggerType.Focus;

        using var realized = RealizeControl(picker);
        Expect(RaisePointerPressedAttemptsColorPickerOpen(picker, realized.Window, failures),
            "Focus ColorPicker should still open through its focus-mode pointer handler.",
            failures);
    }

    private static void VerifyColorPickerTriggerSubscriptionLifecycle(ICollection<string> failures)
    {
        var picker = CreateColorPicker();
        picker.TriggerType = FlyoutTriggerType.Hover;

        var realized = RealizeControl(picker);
        Expect(GetColorPickerTriggerSubscriptions(picker) != null,
            "Hover ColorPicker should create trigger subscriptions while attached.",
            failures);

        picker.TriggerType = FlyoutTriggerType.Click;
        RefreshLayout(realized.Window);
        Expect(GetColorPickerTriggerSubscriptions(picker) == null,
            "ColorPicker should release trigger subscriptions after switching to Click.",
            failures);

        picker.TriggerType = FlyoutTriggerType.Focus;
        RefreshLayout(realized.Window);
        Expect(GetColorPickerTriggerSubscriptions(picker) != null,
            "Focus ColorPicker should create trigger subscriptions while attached.",
            failures);

        realized.Dispose();
        Expect(GetColorPickerTriggerSubscriptions(picker) == null,
            "Detached ColorPicker should release trigger subscriptions.",
            failures);
    }

    private static void VerifyColorPickerWindowDeactivatedSubscriptionLifecycle(ICollection<string> failures)
    {
        var picker = CreateColorPicker();
        var window = new AtomUI.Desktop.Controls.Window { Width = 800, Height = 600, Content = picker };
        window.Show();
        try
        {
            RefreshLayout(window);
            Expect(GetColorPickerDeactivatedWindow(picker) == null,
                "A closed picker must release its activation owner.", failures);
            RaisePrimaryPointerPressed(picker, window);
            RefreshLayout(window);
            Expect(GetColorPickerIsOpen(picker) && ReferenceEquals(GetColorPickerDeactivatedWindow(picker), window),
                "Opening a picker must track its actual top level.", failures);
            picker.ClosePicker();
            RefreshLayout(window);
            Expect(GetColorPickerDeactivatedWindow(picker) == null,
                "Closing a picker must release its activation owner.", failures);
            picker.IsPopupPinnedOpen = true;
            RefreshLayout(window);
            Expect(ReferenceEquals(GetColorPickerDeactivatedWindow(picker), window),
                "Reopening must acquire the current top level.", failures);
            window.Content = null;
            RefreshLayout(window);
            Expect(GetColorPickerDeactivatedWindow(picker) == null,
                "Detaching must release the activation owner even when pinned.", failures);
        }
        finally
        {
            window.Close();
        }
    }

    private static void VerifyGradientColorPickerTrackPropertyOwner(ICollection<string> failures)
    {
        var trackType = Type.GetType(
            "AtomUI.Desktop.Controls.GradientColorPickerTrack, AtomUI.Desktop.Controls.ColorPicker");
        var property = trackType?
            .GetField("ActivatedThumbProperty", BindingFlags.Public | BindingFlags.Static)?
            .GetValue(null) as Avalonia.AvaloniaProperty;

        Expect(trackType is not null && property?.OwnerType == trackType,
            $"GradientColorPickerTrack.ActivatedThumbProperty should be registered on GradientColorPickerTrack. Actual owner: {property?.OwnerType.FullName ?? "<null>"}.",
            failures);
    }

    private static void VerifyGradientColorPickerViewTemplateBindings(ICollection<string> failures)
    {
        var initialGradient = CreateColorPickerGradient();
        var view = new GradientColorPickerView
        {
            DefaultValue          = initialGradient,
            IsPaletteGroupEnabled = false
        };

        using var realized = RealizeControl(view);
        var slider = FindVisualByName<Control>(view, "PART_GradientColorSlider");
        Expect(slider != null,
            "GradientColorPickerView should create PART_GradientColorSlider.",
            failures);
        if (slider is null)
        {
            return;
        }

        Expect(ReferenceEquals(GetControlProperty<LinearGradientBrush?>(slider, "GradientValue"), view.Value),
            "GradientColorSlider should receive GradientColorPickerView.Value.",
            failures);

        var parentGradient = CreateColorPickerGradient("#ff4d4f", "#722ed1");
        view.Value = parentGradient;
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(GetControlProperty<LinearGradientBrush?>(slider, "GradientValue"), parentGradient),
            "GradientColorSlider should update when GradientColorPickerView.Value changes.",
            failures);

        var childGradient = CreateColorPickerGradient("#52c41a", "#13c2c2");
        SetControlProperty(slider, "GradientValue", childGradient);
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(view.Value, childGradient),
            "GradientColorPickerView.Value should update when GradientColorSlider.GradientValue changes.",
            failures);

        var hsv = Color.Parse("#1677ff").ToHsv();
        SetControlProperty(view, "HsvValue", hsv);
        RefreshLayout(realized.Window);
        Expect(GetControlProperty<HsvColor>(slider, "ActivatedHsvValue").Equals(hsv),
            "GradientColorSlider should receive GradientColorPickerView.HsvValue.",
            failures);

        SetControlProperty(slider, "ActivatedStopIndex", 1);
        RefreshLayout(realized.Window);
        Expect(GetControlProperty<int?>(view, "ActivatedStopIndex") == 1,
            "GradientColorPickerView.ActivatedStopIndex should update from GradientColorSlider.",
            failures);
    }

    private static void VerifyColorSpectrumBrushReuse(ICollection<string> failures)
    {
        var view = CreateColorPickerView();

        using var realized = RealizeControl(view);
        var spectrum = FindVisualByName<Control>(view, "ColorSpectrum");
        var spectrumRectangle = FindVisualByName<Rectangle>(view, "PART_SpectrumRectangle");
        var spectrumOverlayRectangle = FindVisualByName<Rectangle>(view, "PART_SpectrumOverlayRectangle");

        Expect(spectrum != null,
            "ColorPickerView should create ColorSpectrum.",
            failures);
        Expect(spectrumRectangle != null,
            "ColorSpectrum should create PART_SpectrumRectangle.",
            failures);
        Expect(spectrumOverlayRectangle != null,
            "ColorSpectrum should create PART_SpectrumOverlayRectangle.",
            failures);
        if (spectrum is null ||
            spectrumRectangle is null ||
            spectrumOverlayRectangle is null)
        {
            return;
        }

        if (!WaitForColorSpectrumBrushes(realized.Window, spectrumRectangle, spectrumOverlayRectangle))
        {
            failures.Add("ColorSpectrum should create initial spectrum brushes.");
            return;
        }

        var spectrumBrush = spectrumRectangle.Fill;
        var overlay = spectrumOverlayRectangle.Fill;
        foreach (var hue in new[] { 220, 230, 30, 45 })
        {
            SetControlProperty(spectrum, "HsvColor", new HsvColor(1, hue, 0.7, 0.8));
            RefreshLayout(realized.Window);
            Expect(ReferenceEquals(spectrumRectangle.Fill, spectrumBrush) &&
                   ReferenceEquals(spectrumOverlayRectangle.Fill, overlay),
                "The full-range SV plane must reuse both brushes across hue sectors.", failures);
            Expect(spectrumBrush is LinearGradientBrush { GradientStops.Count: 2 } plane &&
                   plane.GradientStops[1].Color == HsvColor.ToRgb(hue, 1, 1) &&
                   overlay is LinearGradientBrush { GradientStops.Count: 2 } shade &&
                   shade.GradientStops[1].Color == Colors.Black && spectrumOverlayRectangle.Opacity == 1,
                $"The saturation endpoint and value overlay must represent hue {hue}.", failures);
        }
    }

    private static void VerifyColorPickerViewHsvBrushReuse(ICollection<string> failures)
    {
        var view = CreateColorPickerView();

        using var realized = RealizeControl(view);
        var colorPreview = FindVisualByName<Control>(view, "ColorPreview");
        var thirdComponentSlider = FindVisualByName<Control>(view, "ColorSpectrumThirdComponentSlider");
        var alphaSlider = FindVisualByName<Control>(view, "ColorSpectrumAlphaSlider");

        Expect(colorPreview != null,
            "ColorPickerView should create ColorPreview.",
            failures);
        Expect(thirdComponentSlider != null,
            "ColorPickerView should create ColorSpectrumThirdComponentSlider.",
            failures);
        Expect(alphaSlider != null,
            "ColorPickerView should create ColorSpectrumAlphaSlider.",
            failures);
        if (colorPreview is null ||
            thirdComponentSlider is null ||
            alphaSlider is null)
        {
            return;
        }

        SetControlProperty(view, "HsvValue", new HsvColor(0.42, 140, 0.65, 0.76));
        RefreshLayout(realized.Window);
        var previewBrush = GetControlProperty<IBrush?>(colorPreview, "Background");
        var thirdSliderBrush = GetControlProperty<IBrush?>(thirdComponentSlider, "ThumbColorValueBrush");
        var alphaSliderBrush = GetControlProperty<IBrush?>(alphaSlider, "ThumbColorValueBrush");

        SetControlProperty(view, "HsvValue", new HsvColor(0.64, 220, 0.71, 0.83));
        RefreshLayout(realized.Window);
        var expectedWithAlpha = new HsvColor(0.64, 220, 0.71, 0.83).ToRgb();
        var expectedWithoutAlpha = HsvColor.ToRgb(220, 0.71, 0.83);

        Expect(ReferenceEquals(GetControlProperty<IBrush?>(colorPreview, "Background"), previewBrush),
            "ColorPreview should reuse its HsvValue brush across HsvValue changes.",
            failures);
        Expect(ReferenceEquals(GetControlProperty<IBrush?>(thirdComponentSlider, "ThumbColorValueBrush"), thirdSliderBrush),
            "Third component slider should reuse its non-alpha thumb brush across HsvValue changes.",
            failures);
        Expect(ReferenceEquals(GetControlProperty<IBrush?>(alphaSlider, "ThumbColorValueBrush"), alphaSliderBrush),
            "Alpha slider should reuse its alpha-aware thumb brush across HsvValue changes.",
            failures);
        Expect(GetSolidBrushColor(GetControlProperty<IBrush?>(colorPreview, "Background")) == expectedWithAlpha,
            "ColorPreview reused brush should still update to the latest alpha-aware color.",
            failures);
        Expect(GetSolidBrushColor(alphaSliderBrush) == expectedWithAlpha,
            "Alpha slider reused brush should still update to the latest alpha-aware color.",
            failures);
        Expect(GetSolidBrushColor(thirdSliderBrush) == expectedWithoutAlpha,
            "Third component slider reused brush should ignore alpha.",
            failures);
    }

    private static void VerifyTransparentBgBrushReuse(ICollection<string> failures)
    {
        var view = CreateColorPickerView();

        using var realized = RealizeControl(view);
        var colorPreview = FindVisualByName<Control>(view, "ColorPreview");
        var thirdComponentSlider = FindVisualByName<Control>(view, "ColorSpectrumThirdComponentSlider");
        var alphaSlider = FindVisualByName<Control>(view, "ColorSpectrumAlphaSlider");

        Expect(colorPreview != null &&
               thirdComponentSlider != null &&
               alphaSlider != null,
            "ColorPickerView should create transparent-background ColorBlock and visible sliders.",
            failures);
        if (colorPreview is null ||
            thirdComponentSlider is null ||
            alphaSlider is null)
        {
            return;
        }

        var previewBrush = GetControlProperty<IBrush?>(colorPreview, "TransparentBgBrush");
        var thirdSliderBrush = GetControlProperty<IBrush?>(thirdComponentSlider, "TransparentBgBrush");
        var alphaSliderBrush = GetControlProperty<IBrush?>(alphaSlider, "TransparentBgBrush");

        Expect(previewBrush != null,
            "ColorBlock should create a transparent-background brush.",
            failures);
        Expect(ReferenceEquals(thirdSliderBrush, previewBrush),
            "Third component ColorSlider should share the token-derived transparent-background brush.",
            failures);
        Expect(ReferenceEquals(alphaSliderBrush, previewBrush),
            "Alpha ColorSlider should share the token-derived transparent-background brush.",
            failures);

        var owner = typeof(AtomColorPicker).Assembly.GetType("AtomUI.Desktop.Controls.ColorPickerAttachedProperties", true)!;
        var tileSize = (Avalonia.AttachedProperty<double>)owner.GetField("CheckerboardTileSizeProperty")!.GetValue(null)!;
        var originalSize = thirdComponentSlider.GetValue(tileSize);
        var originalInterval = GetControlProperty<IBrush?>(thirdComponentSlider, "TransparentBgIntervalColor");
        if (originalInterval is not ISolidColorBrush originalSolidBrush)
        {
            failures.Add("ColorSlider TransparentBgIntervalColor should be a solid brush.");
            return;
        }

        var buildTransparentBgBrush = GetTransparentBgBrushBuildDelegate();
        Expect(ReferenceEquals(buildTransparentBgBrush(originalSize, originalSolidBrush.Color), previewBrush),
            "Direct transparent-background brush build should return the shared token brush.",
            failures);

        thirdComponentSlider.SetValue(tileSize, originalSize + 1);
        RefreshLayout(realized.Window);
        var resizedBrush = GetControlProperty<IBrush?>(thirdComponentSlider, "TransparentBgBrush");
        Expect(!ReferenceEquals(resizedBrush, previewBrush),
            "Different transparent-background size should use a different cached brush.",
            failures);

        thirdComponentSlider.ClearValue(tileSize);
        RefreshLayout(realized.Window);
        Expect(ReferenceEquals(GetControlProperty<IBrush?>(thirdComponentSlider, "TransparentBgBrush"), previewBrush),
            "Restoring transparent-background size should reuse the original cached brush.",
            failures);
    }

    private static void VerifyPaletteGroupSelectionDoesNotLeakAcrossInstances(ICollection<string> failures)
    {
        var firstView = new ColorPickerView
        {
            Value                 = ColorPickerDefaultColor,
            IsPaletteGroupEnabled = true
        };
        var secondView = new ColorPickerView
        {
            Value                 = ColorPickerDefaultColor,
            IsPaletteGroupEnabled = true
        };
        var root = CreateColorPickerVerticalPanel(firstView, secondView);

        using var realized = RealizeControl(root);
        RefreshLayout(realized.Window);

        var firstGroup = FindVisualByName<Control>(firstView, "PART_PaletteGroup");
        var secondGroup = FindVisualByName<Control>(secondView, "PART_PaletteGroup");
        Expect(firstGroup != null && secondGroup != null,
            "Two palette-enabled ColorPickerView instances should create two palette groups.",
            failures);
        if (firstGroup is null || secondGroup is null)
        {
            return;
        }

        var secondGroupItem = secondGroup
            .GetVisualDescendants()
            .OfType<Avalonia.Controls.RadioButton>()
            .FirstOrDefault(item =>
            {
                var color = GetPaletteColorItemColor(item);
                return color.HasValue && color.Value != ColorPickerDefaultColor;
            });
        Expect(secondGroupItem != null,
            "The second palette group should create selectable color items.",
            failures);
        if (secondGroupItem is null)
        {
            return;
        }

        var selectedColor = GetPaletteColorItemColor(secondGroupItem);
        var firstValueChangedCount = 0;
        var secondValueChangedCount = 0;
        firstView.ValueChanged += (_, _) => firstValueChangedCount++;
        secondView.ValueChanged += (_, _) => secondValueChangedCount++;

        secondGroupItem.IsChecked = true;
        RefreshLayout(realized.Window);

        Expect(firstValueChangedCount == 0 && firstView.Value == ColorPickerDefaultColor,
            "Selecting a color in the second palette group should not notify the first group.",
            failures);
        Expect(secondValueChangedCount == 1,
            "Selecting a color in the second palette group should notify that group exactly once.",
            failures);
        Expect(selectedColor.HasValue && secondView.Value == selectedColor.Value,
            "The selected palette color should be forwarded unchanged.",
            failures);
    }

    private static Color? GetPaletteColorItemColor(Avalonia.Controls.RadioButton item)
    {
        if (item.GetType().FullName != "AtomUI.Desktop.Controls.PaletteColorItem")
        {
            return null;
        }

        var property = item.GetType().GetProperty(
            "Color",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        return property?.GetValue(item) as Color?;
    }

    private static Color? GetSolidBrushColor(IBrush? brush)
    {
        return brush is ISolidColorBrush solidColorBrush ? solidColorBrush.Color : null;
    }

    private static bool WaitForColorSpectrumBrushes(Avalonia.Controls.Window window,
                                                    Rectangle spectrumRectangle,
                                                    Rectangle spectrumOverlayRectangle)
    {
        for (var i = 0; i < 50; i++)
        {
            RefreshLayout(window);
            if (spectrumRectangle.Fill != null &&
                spectrumOverlayRectangle.Fill != null)
            {
                return true;
            }
            System.Threading.Thread.Sleep(20);
        }
        return false;
    }

    private static bool GetColorPickerIsOpen(AbstractColorPicker picker)
        => GetColorPickerProperty<bool>(picker, "IsPickerOpen");

    private static object? GetColorPickerPresenter(AbstractColorPicker picker)
        => GetColorPickerProperty<object?>(picker, "PickerPresenter");

    private static object? GetColorPickerTriggerSubscriptions(AbstractColorPicker picker)
        => GetPrivateField(picker, "AtomUI.Desktop.Controls.AbstractColorPicker", "_triggerSubscriptions");

    private static object? GetColorPickerDeactivatedWindow(AbstractColorPicker picker)
        => GetPrivateField(picker, "AtomUI.Desktop.Controls.AbstractColorPicker", "_deactivationTopLevel");

    private static bool RaisePointerPressedAttemptsColorPickerOpen(AtomColorPicker picker,
                                                                   Avalonia.Controls.Window window,
                                                                   ICollection<string> failures)
    {
        try
        {
            RaisePrimaryPointerPressed(picker, window);
            RefreshLayout(window);
            return GetColorPickerIsOpen(picker) || GetColorPickerPresenter(picker) != null;
        }
        catch (InvalidOperationException exception) when (IsMissingPopupHostException(exception))
        {
            return true;
        }
        catch (Exception exception)
        {
            failures.Add($"ColorPicker pointer press should not throw {exception.GetType().Name}: {exception.Message}");
            return false;
        }
    }

    private static T GetColorPickerProperty<T>(AbstractColorPicker picker, string propertyName)
    {
        var property = typeof(AbstractColorPicker).GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.NonPublic);
        return property is null ? default! : (T)property.GetValue(picker)!;
    }

    private static T GetControlProperty<T>(Control control, string propertyName)
    {
        var property = control.GetType().GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        return property is null ? default! : (T)property.GetValue(control)!;
    }

    private static void SetControlProperty(Control control, string propertyName, object? value)
    {
        var property = control.GetType().GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        property?.SetValue(control, value);
    }
}

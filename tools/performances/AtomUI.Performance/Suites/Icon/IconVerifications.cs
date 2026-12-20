using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunAntDesignMetadataVerification()
    {
        var failures = new List<string>();
        var calculateGeometryBounds = typeof(Icon).GetMethod(
            "CalculateGeometryBounds",
            BindingFlags.Instance | BindingFlags.NonPublic);
        var calculateZoomToFit = typeof(AntDesignIcon).GetMethod(
            "CalculateZoomToFit",
            BindingFlags.Static | BindingFlags.NonPublic);
        if (calculateGeometryBounds == null || calculateZoomToFit == null)
        {
            Console.Error.WriteLine("AntDesign metadata verification failed: reflection target not found.");
            return false;
        }

        var iconTypes = typeof(AntDesignIcon).Assembly
                                             .GetTypes()
                                             .Where(type => type is { IsClass: true, IsAbstract: false } &&
                                                            type != typeof(AntDesignIcon) &&
                                                            type.Namespace == typeof(AntDesignIcon).Namespace &&
                                                            type.IsSubclassOf(typeof(AntDesignIcon)))
                                             .OrderBy(type => type.Name, StringComparer.Ordinal)
                                             .ToList();

        foreach (var iconType in iconTypes)
        {
            var icon = (AntDesignIcon)Activator.CreateInstance(iconType)!;
            var hasGeneratedMetadata = GetGeneratedMetadataProperty<bool>(icon, "HasGeneratedGeometryMetadata");
            if (!hasGeneratedMetadata)
            {
                failures.Add($"{iconType.Name}: generated metadata is disabled.");
                continue;
            }

            var calculatedBounds = (Rect)calculateGeometryBounds.Invoke(icon, null)!;
            var generatedBounds  = GetGeneratedMetadataProperty<Rect>(icon, "GeneratedGeometryBounds");
            if (!AreClose(calculatedBounds, generatedBounds))
            {
                failures.Add($"{iconType.Name}: generated bounds {generatedBounds} != calculated bounds {calculatedBounds}.");
            }

            var generatedViewBox = GetGeneratedMetadataProperty<Rect>(icon, "GeneratedViewBox");
            var expectedZoom     = (Matrix)calculateZoomToFit.Invoke(null, [generatedViewBox, calculatedBounds])!;
            var generatedZoom    = GetGeneratedMetadataProperty<Matrix>(icon, "GeneratedZoomMatrix");
            if (!AreClose(expectedZoom, generatedZoom))
            {
                failures.Add($"{iconType.Name}: generated zoom {generatedZoom} != expected zoom {expectedZoom}.");
            }
        }

        if (failures.Count == 0)
        {
            Console.WriteLine($"AntDesign metadata verification passed. Checked {iconTypes.Count} icons.");
            return true;
        }

        Console.Error.WriteLine("AntDesign metadata verification failed:");
        foreach (var failure in failures.Take(20))
        {
            Console.Error.WriteLine($"- {failure}");
        }
        if (failures.Count > 20)
        {
            Console.Error.WriteLine($"- ... {failures.Count - 20} more failures.");
        }
        return false;
    }

    private static bool RunIconHiddenSlotsVerification()
    {
        var failures = new List<string>();
        VerifyMenuItemIndicatorSlot(failures);
        VerifyToggleIconButtonSlot(failures);
        VerifySelectHandleIndicatorSlots(failures);
        VerifyNavIndicatorSlots(failures);
        VerifyButtonLoadingIconSlot(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Icon hidden slot verification passed.");
            return true;
        }

        Console.Error.WriteLine("Icon hidden slot verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static bool RunIconProviderCacheVerification()
    {
        var failures = new List<string>();
        // Ant Design supplies a generated factory. Exercise the base provider separately so a
        // cache hit is observable without depending on its private data structures.
        var generated = new AntDesignIconProvider(AntDesignIconKind.SearchOutlined);
        var search    = new CacheProbeProvider<CacheProbeKind>(CacheProbeKind.Search);
        var close     = new CacheProbeProvider<CacheProbeKind>(CacheProbeKind.Close);
        var other     = new CacheProbeProvider<AntDesignIconKind>(AntDesignIconKind.SearchOutlined);
        AntDesignIconProvider.ClearAllCache();
        try
        {
            var first = generated.ProvideValue(null!);
            Expect(first is SearchOutlined && generated.ProvideValue(null!) is SearchOutlined second &&
                   !ReferenceEquals(first, second),
                "The generated provider should create a fresh SearchOutlined for each request.", failures);

            var cached = search.ProvideValue(null!);
            var peer = new CacheProbeProvider<CacheProbeKind>(CacheProbeKind.Search);
            Expect(cached is SearchOutlined && peer.ProvideValue(null!) is SearchOutlined next &&
                   !ReferenceEquals(cached, next) && search.FactoryCount == 1 && peer.FactoryCount == 0,
                "Providers of the same kind should share a factory but never an icon instance.", failures);
            Expect(close.ProvideValue(null!) is CloseOutlined && close.FactoryCount == 1,
                "A different kind should have its own factory.", failures);
            Expect(other.ProvideValue(null!) is SearchOutlined && other.FactoryCount == 1,
                "A different enumeration should have a separate cache.", failures);

            CacheProbeProvider<CacheProbeKind>.ClearCache();
            Expect(search.ProvideValue(null!) is SearchOutlined && search.FactoryCount == 2 &&
                   close.ProvideValue(null!) is CloseOutlined && close.FactoryCount == 2,
                "ClearCache should discard all creators for the selected enumeration.", failures);
            Expect(other.ProvideValue(null!) is SearchOutlined && other.FactoryCount == 1,
                "ClearCache should preserve creators for other enumerations.", failures);

            AntDesignIconProvider.ClearAllCache();
            Expect(search.ProvideValue(null!) is SearchOutlined && search.FactoryCount == 3 &&
                   other.ProvideValue(null!) is SearchOutlined && other.FactoryCount == 2,
                "ClearAllCache should discard creators across enumerations.", failures);
        }
        finally
        {
            AntDesignIconProvider.ClearAllCache();
        }

        if (failures.Count == 0)
        {
            Console.WriteLine("Icon provider cache verification passed.");
            return true;
        }

        Console.Error.WriteLine("Icon provider cache verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private enum CacheProbeKind
    {
        Search,
        Close
    }

    private sealed class CacheProbeProvider<TKind>(TKind kind) : IconProvider<TKind>(kind)
        where TKind : Enum
    {
        public int FactoryCount { get; private set; }

        [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
        protected override Type GetTypeForKind(TKind value) => value switch
        {
            CacheProbeKind.Search or AntDesignIconKind.SearchOutlined => typeof(SearchOutlined),
            CacheProbeKind.Close => typeof(CloseOutlined),
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };

        protected override Func<Icon> CreateFactory(
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type type)
        {
            FactoryCount++;
            return base.CreateFactory(type);
        }
    }

    private static T GetGeneratedMetadataProperty<T>(AntDesignIcon icon, string propertyName)
    {
        var property = icon.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic) ??
                       typeof(AntDesignIcon).GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic);
        Debug.Assert(property != null);
        return (T)property.GetValue(icon)!;
    }

    private static bool AreClose(Rect left, Rect right)
    {
        return AreClose(left.X, right.X) &&
               AreClose(left.Y, right.Y) &&
               AreClose(left.Width, right.Width) &&
               AreClose(left.Height, right.Height);
    }

    private static bool AreClose(Matrix left, Matrix right)
    {
        return AreClose(left.M11, right.M11) &&
               AreClose(left.M12, right.M12) &&
               AreClose(left.M21, right.M21) &&
               AreClose(left.M22, right.M22) &&
               AreClose(left.M31, right.M31) &&
               AreClose(left.M32, right.M32);
    }

    private static bool AreClose(double left, double right)
    {
        return Math.Abs(left - right) <= 0.000001;
    }

    private static void VerifyMenuItemIndicatorSlot(ICollection<string> failures)
    {
        var menuItem = new AtomUI.Desktop.Controls.MenuItem
        {
            Header = "Leaf item"
        };
        using var realized = RealizeControl(menuItem);
        var indicator = FindVisualByName<RightOutlined>(menuItem, "MenuIndicatorIcon");
        Expect(indicator is { IsVisible: false } && !menuItem.HasSubMenu,
            "A leaf MenuItem should hide its submenu arrow.", failures);

        menuItem.Items.Add(new AtomUI.Desktop.Controls.MenuItem { Header = "Runtime child" });
        RefreshLayout(realized.Window);
        Expect(menuItem.HasSubMenu && indicator is { IsEffectivelyVisible: true } &&
               indicator.Bounds.Width > 0 && indicator.Bounds.Height > 0,
            "Adding a submenu should reveal the arrow and allocate space for it.", failures);

        menuItem.Items.Clear();
        RefreshLayout(realized.Window);
        Expect(!menuItem.HasSubMenu && indicator is { IsVisible: false } &&
               ReferenceEquals(indicator, FindVisualByName<RightOutlined>(menuItem, "MenuIndicatorIcon")),
            "Clearing the submenu should hide the same template arrow.", failures);
    }

    private static void VerifyToggleIconButtonSlot(ICollection<string> failures)
    {
        var button = CreateToggleIconButton();
        using var realized = RealizeControl(button);
        var on = FindVisualByName<IconPresenter>(button, "PART_CheckedIconPresenter");
        var off = FindVisualByName<IconPresenter>(button, "PART_UncheckedIconPresenter");

        foreach (var isChecked in new[] { false, true, false })
        {
            button.SetCurrentValue(ToggleButton.IsCheckedProperty, isChecked);
            RefreshLayout(realized.Window);
            var active = isChecked ? on : off;
            var hidden = isChecked ? off : on;
            var expected = isChecked ? button.CheckedIcon : button.UncheckedIcon;
            Expect(active is { IsEffectivelyVisible: true } && hidden is { IsVisible: false } &&
                   button.GetVisualDescendants().OfType<IconPresenter>().Count(p => p.IsEffectivelyVisible) == 1,
                $"ToggleIconButton should show only the active presenter when IsChecked={isChecked}.", failures);
            Expect(expected is { IsEffectivelyVisible: true } && ReferenceEquals(active?.Icon, expected) &&
                   ReferenceEquals(expected.GetVisualParent(), active) && hidden?.Icon is { IsEffectivelyVisible: false },
                $"ToggleIconButton should display the correct icon when IsChecked={isChecked}.", failures);
        }
    }

    private static void VerifySelectHandleIndicatorSlots(ICollection<string> failures)
    {
        var openIcon = new DownOutlined();
        var handle = new SelectHandle
        {
            OpenIndicator = openIcon,
            LoadingIcon = new LoadingOutlined
            {
                LoadingAnimation = IconAnimation.Spin
            }
        };
        using var realized = RealizeControl(handle);
        var indicator = FindVisualByName<IconPresenter>(handle, "OpenIndicator");
        Expect(indicator != null,
            "SelectHandle should create one shared indicator presenter.", failures);
        Expect(ReferenceEquals(indicator?.Icon, openIcon) && indicator.IsVisible,
            "SelectHandle default state should show OpenIndicator icon.", failures);
        Expect(FindVisualByName<IconPresenter>(handle, "LoadingIndicator") == null,
            "SelectHandle default state should not create LoadingIndicator.", failures);
        Expect(FindVisualByName<SearchOutlined>(handle, "SearchIndicator") == null,
            "SelectHandle default state should not create a dedicated SearchIndicator visual.", failures);
        Expect(FindVisualByName<InputClearIconButton>(handle, "PART_ClearButton") is { IsVisible: false },
            "SelectHandle default state should keep clear button hidden.", failures);

        handle.SetCurrentValue(SelectHandle.IsFilterEnabledProperty, true);
        handle.SetCurrentValue(SelectHandle.IsDropDownOpenProperty, true);
        RefreshLayout(realized.Window);
        indicator = FindVisualByName<IconPresenter>(handle, "OpenIndicator");
        Expect(indicator != null && ReferenceEquals(indicator.Icon, handle.FilterIndicator) && indicator.IsVisible,
            "SelectHandle filter-open state should show FilterIndicator in the shared presenter.", failures);
        Expect(openIcon.GetVisualParent() == null,
            "Detached SelectHandle OpenIndicator icon should not keep a visual parent.", failures);
        Expect(handle.FilterIndicator is SearchOutlined { } searchIcon && searchIcon.GetVisualParent() == indicator,
            "SelectHandle filter-open state should attach the theme SearchOutlined through the shared presenter.", failures);

        handle.SetCurrentValue(SelectHandle.IsLoadingProperty, true);
        RefreshLayout(realized.Window);
        indicator = FindVisualByName<IconPresenter>(handle, "OpenIndicator");
        Expect(indicator != null && ReferenceEquals(indicator.Icon, handle.FilterIndicator),
            "SelectHandle loading plus filter-open state should keep FilterIndicator visible.", failures);

        handle.SetCurrentValue(SelectHandle.IsDropDownOpenProperty, false);
        RefreshLayout(realized.Window);
        indicator = FindVisualByName<IconPresenter>(handle, "OpenIndicator");
        Expect(indicator != null && ReferenceEquals(indicator.Icon, handle.LoadingIcon) && indicator.IsVisible,
            "SelectHandle loading state should show LoadingIcon in the shared presenter.", failures);

        handle.SetCurrentValue(SelectHandle.IsLoadingProperty, false);
        handle.SetCurrentValue(SelectHandle.IsClearButtonEnabledProperty, true);
        handle.SetCurrentValue(SelectHandle.IsSelectionEmptyProperty, false);
        handle.SetCurrentValue(SelectHandle.IsInputHoverProperty, true);
        RefreshLayout(realized.Window);
        var clearButton = FindVisualByName<InputClearIconButton>(handle, "PART_ClearButton");
        var clearRequested = false;
        handle.ClearRequested += (_, _) => clearRequested = true;
        clearButton?.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent, clearButton));
        Expect(clearRequested, "SelectHandle clear button should raise ClearRequested.", failures);
        Expect(clearButton is { IsVisible: true }, "SelectHandle clear state should show clear button.", failures);
        Expect(indicator is { IsVisible: false },
            "SelectHandle clear state should hide the shared indicator presenter.", failures);
        Expect(FindVisualByName<SearchOutlined>(handle, "SearchIndicator") == null,
            "SelectHandle clear state should not create a dedicated SearchIndicator visual.", failures);

        handle.SetCurrentValue(SelectHandle.IsInputHoverProperty, false);
        RefreshLayout(realized.Window);
        indicator = FindVisualByName<IconPresenter>(handle, "OpenIndicator");
        Expect(clearButton is { IsVisible: false },
            "SelectHandle should hide clear button when clear state ends.", failures);
        Expect(indicator is { IsVisible: true },
            "SelectHandle should restore the shared indicator when clear state ends.", failures);
    }

    // The SideNav header template always contains its indicator icon and hides its frame for a leaf, so this checks
    // the visibility of the indicator; the earlier inline navigation menu header created the icon only for a submenu.
    private static void VerifyNavIndicatorSlots(ICollection<string> failures)
    {
        var sideHeader = new SideNavItemHeader
        {
            Header = "Leaf item"
        };
        using var sideRealized = RealizeControl(sideHeader);
        var sideFrame = FindVisualByName<Border>(sideHeader, "MenuIndicatorIconFrame");
        Expect(sideFrame != null, "SideNavItemHeader should create the indicator frame.", failures);
        Expect(sideFrame?.IsVisible == false,
            "Leaf SideNavItemHeader should hide the indicator frame.", failures);

        sideHeader.HasChildren = true;
        RefreshLayout(sideRealized.Window);
        Expect(sideFrame?.IsVisible == true &&
               FindVisualByName<RightOutlined>(sideHeader, "MenuIndicatorIcon") is { IsEffectivelyVisible: true },
            "SideNavItemHeader with children should show MenuIndicatorIcon.", failures);

        sideHeader.HasChildren = false;
        RefreshLayout(sideRealized.Window);
        Expect(sideFrame?.IsVisible == false,
            "SideNavItemHeader should hide the indicator frame when HasChildren becomes false.", failures);

        // A TopNav item shows no indicator; its nested parents are items of the flyout, which belongs to the menu
        // family and creates the indicator of a nested parent.
        var topNav = CreateTopNavWithParent();
        topNav.IsMotionEnabled = false;
        using var topRealized = RealizeControl(CreateOverlayScope(topNav));
        var topParent = topNav.ContainerFromIndex(2) as TopNavItem;
        Expect(topParent != null && topParent.HasChildren,
            "TopNav parent container should be realized.", failures);
        Expect(topParent == null || FindVisualByName<RightOutlined>(topParent, "MenuIndicatorIcon") == null,
            "Top-level TopNavItem should not create MenuIndicatorIcon.", failures);
        if (topParent is null || !topParent.OpenFlyout(focusMenu: false))
        {
            failures.Add("TopNav parent should open its flyout for the nested indicator check.");
            return;
        }

        var presenter = topParent.ItemFlyout?.Flyout.NavPresenter;
        WaitUntil(() => presenter?.ContainerFromIndex(0) is NavFlyoutItem, "TopNav flyout items realized");
        var nestedParent = presenter?.ContainerFromIndex(0) as NavFlyoutItem;
        Expect(nestedParent != null && FindVisualByName<RightOutlined>(nestedParent, "MenuIndicatorIcon") != null,
            "Nested TopNav flyout item with children should create MenuIndicatorIcon.", failures);
        topParent.ItemFlyout?.Close();
    }

    private static void VerifyButtonLoadingIconSlot(ICollection<string> failures)
    {
        var button = new AtomUI.Desktop.Controls.Button
        {
            Content = "Button"
        };
        using var realized = RealizeControl(button);
        var host = FindVisualByName<ContentPresenter>(button, "PART_LoadingIcon");
        Expect(host is { IsVisible: false, Child: null },
            "An idle Button should have an empty, hidden loading presenter.", failures);

        button.SetCurrentValue(AtomUI.Desktop.Controls.Button.IsLoadingProperty, true);
        RefreshLayout(realized.Window);
        var loadingIcon = host?.Child as LoadingOutlined;
        Expect(host is { IsEffectivelyVisible: true } &&
               loadingIcon is { IsEffectivelyVisible: true, LoadingAnimation: IconAnimation.Spin } &&
               ReferenceEquals(loadingIcon.GetVisualParent(), host),
            "A loading Button should present a visible spinning icon.", failures);

        button.SetCurrentValue(AtomUI.Desktop.Controls.Button.IsLoadingProperty, false);
        RefreshLayout(realized.Window);
        Expect(host is { IsVisible: false, Child: null } && loadingIcon?.GetVisualParent() is null,
            "The loading presenter should hide and release its child when loading ends.", failures);
    }
}

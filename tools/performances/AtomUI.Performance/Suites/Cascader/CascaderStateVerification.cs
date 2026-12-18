using AtomUI.Desktop.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;

namespace AtomUI.Performance;

internal static partial class Program
{
    private static bool RunCascaderStateVerification()
    {
        var failures = new List<string>();
        VerifyCascaderPopupLifecycle(failures);
        VerifyCascaderModeSpecificContent(failures);
        VerifyCascaderViewDirectStates(failures);
        VerifyCascaderViewItemStates(failures);

        if (failures.Count == 0)
        {
            Console.WriteLine("Cascader state verification passed.");
            return true;
        }

        Console.Error.WriteLine("Cascader state verification failed:");
        foreach (var failure in failures)
        {
            Console.Error.WriteLine($"- {failure}");
        }
        return false;
    }

    private static void VerifyCascaderPopupLifecycle(ICollection<string> failures)
    {
        var cascader = new Cascader
        {
            IsMotionEnabled = false,
            OptionsSource = CreateCascaderOptions()
        };
        CascaderView? view;
        using (var realized = RealizeSelectPopupHost(cascader))
        {
            view = GetPopupContent<CascaderView>(cascader);
            Expect(view != null && !view.IsAttachedToVisualTree(),
                "The closed popup should keep its template view outside the visual tree.", failures);

            for (var attempt = 0; attempt < 2; attempt++)
            {
                cascader.SetCurrentValue(AbstractSelect.IsDropDownOpenProperty, true);
                RefreshLayout(realized.Window);
                Expect(ReferenceEquals(view, GetPopupContent<CascaderView>(cascader)) &&
                       view != null && view.IsAttachedToVisualTree(),
                    "Opening the popup should attach the same CascaderView.", failures);
                cascader.SetCurrentValue(AbstractSelect.IsDropDownOpenProperty, false);
                RefreshLayout(realized.Window);
                Expect(view != null && !view.IsAttachedToVisualTree(),
                    "Closing the popup should detach its visual subtree.", failures);
            }

            cascader.SetCurrentValue(AbstractSelect.IsDropDownOpenProperty, true);
            RefreshLayout(realized.Window);
        }
        Expect(view != null && !view.IsAttachedToVisualTree(),
            "Detaching the Cascader should also detach an open popup.", failures);
    }

    private static void VerifyCascaderModeSpecificContent(ICollection<string> failures)
    {
        var cascader = new Cascader
        {
            IsMotionEnabled = false,
            OptionsSource = CreateCascaderOptions()
        };
        using var realized = RealizeSelectPopupHost(cascader);
        var input = FindVisualByName<SelectFilterTextBox>(cascader, "PART_SingleFilterInput");
        var tags = FindVisualByName<SelectTagAwareTextBox>(cascader, "SelectedOptionsBox");
        Expect(input is { IsVisible: false }, "A non-filtering Cascader should hide the search field.", failures);
        Expect(tags is { IsVisible: false }, "A single Cascader should hide the tag box.", failures);

        cascader.SetCurrentValue(Cascader.IsFilterEnabledProperty, true);
        RefreshLayout(realized.Window);
        Expect(input is { IsVisible: true }, "Filtering should reveal the single search field.", failures);
        cascader.SetCurrentValue(AbstractSelect.IsDropDownOpenProperty, true);
        RefreshLayout(realized.Window);
        Expect(input is { IsEffectivelyVisible: true } &&
               ReferenceEquals(input, FindVisualByName<SelectFilterTextBox>(cascader, "PART_SingleFilterInput")),
            "Opening should reuse the single input.", failures);
        cascader.SetCurrentValue(AbstractSelect.IsDropDownOpenProperty, false);
        RefreshLayout(realized.Window);
        Expect(input is { IsVisible: true } && string.IsNullOrEmpty(input.Text),
            "Closing should preserve the empty single input.", failures);
        Expect(GetPopupContent<CascaderView>(cascader) is { } closed && !closed.IsAttachedToVisualTree(),
            "The search input should not keep the closed popup attached.", failures);

        cascader.SetCurrentValue(Cascader.IsMultipleProperty, true);
        RefreshLayout(realized.Window);
        Expect(tags is { IsEffectivelyVisible: true }, "Multiple mode should reveal the tag box.", failures);
        Expect(input is { IsVisible: false, IsFocused: false },
            "The single input must be hidden and unfocused during multiple selection.", failures);
        cascader.SetCurrentValue(AbstractSelect.IsDropDownOpenProperty, true);
        RefreshLayout(realized.Window);
        Expect(tags is { IsEffectivelyVisible: true } &&
               ReferenceEquals(tags, FindVisualByName<SelectTagAwareTextBox>(cascader, "SelectedOptionsBox")),
            "Opening in multiple mode should reuse the tag box.", failures);
        cascader.SetCurrentValue(AbstractSelect.IsDropDownOpenProperty, false);
        RefreshLayout(realized.Window);
        Expect(tags is { IsVisible: true } && !cascader.IsDropDownOpen,
            "The selected tags should remain visible after closing.", failures);
        cascader.SetCurrentValue(Cascader.IsMultipleProperty, false);
        RefreshLayout(realized.Window);
        Expect(tags is { IsVisible: false, IsKeyboardFocusWithin: false },
            "Leaving multiple selection should hide the tag box and release its focus.", failures);
        Expect(input is { IsEffectivelyVisible: true } &&
               ReferenceEquals(input, FindVisualByName<SelectFilterTextBox>(cascader, "PART_SingleFilterInput")),
            "Returning to single mode should restore the same search field.", failures);
    }

    private static void VerifyCascaderViewDirectStates(ICollection<string> failures)
    {
        var cascaderView = new CascaderView
        {
            OptionsSource = CreateCascaderOptions()
        };
        using var realized = RealizeControl(cascaderView);
        Expect(FindVisualByTypeName(cascaderView, "CascaderViewLevelList") != null,
            "Direct CascaderView should create the root level list.",
            failures);
        var filterList = FindVisualByTypeName(cascaderView, "CascaderViewFilterList");
        Expect(filterList is { IsVisible: false }, "Results should be hidden before filtering.", failures);
        Expect(FindVisualByName<ContentPresenter>(cascaderView, "EmptyIndicator") is { IsVisible: false },
            "A populated CascaderView should hide its empty indicator.", failures);

        cascaderView.SetCurrentValue(CascaderView.FilterValueProperty, "lake");
        RefreshLayout(realized.Window);
        Expect(filterList is { IsEffectivelyVisible: true } &&
               ReferenceEquals(filterList, FindVisualByTypeName(cascaderView, "CascaderViewFilterList")),
            "Filtering should reveal the existing results list.", failures);
        cascaderView.ClearFilter();
        RefreshLayout(realized.Window);
        Expect(filterList is { IsVisible: false, IsKeyboardFocusWithin: false },
            "Clearing the filter should hide results and release their focus.", failures);
        Expect(!cascaderView.IsFiltering && FindVisualByTypeName(cascaderView, "CascaderViewLevelList") is { IsEffectivelyVisible: true },
            "Clearing the filter should restore the levels.", failures);

        var emptyView = new CascaderView();
        using var emptyRealized = RealizeControl(emptyView);
        var emptyIndicator = FindVisualByName<ContentPresenter>(emptyView, "EmptyIndicator");
        Expect(emptyIndicator is { IsVisible: true }, "An empty CascaderView should show its empty indicator.", failures);
        emptyView.SetCurrentValue(CascaderView.OptionsSourceProperty, CreateCascaderOptions());
        RefreshLayout(emptyRealized.Window);
        Expect(emptyIndicator is { IsVisible: false }, "Populating the view should hide its empty indicator.", failures);
        emptyView.SetCurrentValue(CascaderView.OptionsSourceProperty, null);
        RefreshLayout(emptyRealized.Window);
        Expect(emptyIndicator is { IsVisible: true } &&
               ReferenceEquals(emptyIndicator, FindVisualByName<ContentPresenter>(emptyView, "EmptyIndicator")),
            "Emptying the view should reuse the same indicator.", failures);
    }

    private static void VerifyCascaderViewItemStates(ICollection<string> failures)
    {
        var defaultView = new CascaderView
        {
            OptionsSource = CreateCascaderOptions()
        };
        using var defaultRealized = RealizeControl(defaultView);
        Expect(FindVisualByName<ToggleButton>(defaultView, "ToggleCheckbox") is { IsVisible: false },
            "Non-checkable CascaderViewItem should hide ToggleCheckbox.",
            failures);
        Expect(FindVisualByTypeName(defaultView, "IconTemplatePresenter", "LoadingIconPresenter") is { IsVisible: false },
            "Non-loading CascaderViewItem should hide LoadingIconPresenter.",
            failures);
        var expandIconPresenter = FindVisualByTypeName(defaultView, "IconTemplatePresenter", "ExpandIconPresenter");
        Expect(expandIconPresenter != null,
            "Non-leaf CascaderViewItem should create ExpandIconPresenter.",
            failures);

        var firstItem = FindVisualByTypeName(defaultView, "CascaderViewItem") as CascaderViewItem;
        Expect(firstItem != null,
            "Direct CascaderView should create CascaderViewItem containers.",
            failures);
        if (firstItem != null)
        {
            firstItem.SetCurrentValue(CascaderViewItem.IsLoadingProperty, true);
            RefreshLayout(defaultRealized.Window);
            var loadingIcon = FindVisualByTypeName(defaultView, "IconTemplatePresenter", "LoadingIconPresenter");
            Expect(loadingIcon is { IsVisible: true },
                "Loading CascaderViewItem should reveal LoadingIconPresenter.",
                failures);
            Expect(expandIconPresenter?.IsVisible == false,
                "Loading CascaderViewItem should keep ExpandIconPresenter hidden while loading.",
                failures);

            firstItem.SetCurrentValue(CascaderViewItem.IsLoadingProperty, false);
            RefreshLayout(defaultRealized.Window);
            Expect(FindVisualByTypeName(defaultView, "IconTemplatePresenter", "LoadingIconPresenter") is { IsVisible: false },
                "Leaving loading state should hide LoadingIconPresenter.",
                failures);
            Expect(ReferenceEquals(loadingIcon, FindVisualByTypeName(defaultView, "IconTemplatePresenter", "LoadingIconPresenter")),
                "The row should retain its loading presenter across state changes.",
                failures);
            Expect(expandIconPresenter?.IsVisible == true,
                "Leaving loading state should restore ExpandIconPresenter visibility for non-leaf items.",
                failures);
        }

        var leafView = new CascaderView
        {
            OptionsSource =
            [
                new CascaderOption { Header = "Leaf", Value = "leaf" }
            ]
        };
        using var leafRealized = RealizeControl(leafView);
        var leafExpandIcon = FindVisualByTypeName(leafView, "IconTemplatePresenter", "ExpandIconPresenter");
        Expect(leafExpandIcon?.IsVisible == false,
            "Leaf CascaderViewItem should keep ExpandIconPresenter hidden.",
            failures);

        var checkableView = new CascaderView
        {
            IsCheckable   = true,
            OptionsSource = CreateCascaderOptions()
        };
        using var checkableRealized = RealizeControl(checkableView);
        var toggleCheckbox = FindVisualByName<ToggleButton>(checkableView, "ToggleCheckbox");
        Expect(toggleCheckbox is { IsVisible: true },
            "Checkable CascaderViewItem should reveal ToggleCheckbox.",
            failures);
        checkableView.SetCurrentValue(CascaderView.IsCheckableProperty, false);
        RefreshLayout(checkableRealized.Window);
        Expect(FindVisualByName<ToggleButton>(checkableView, "ToggleCheckbox") is { IsVisible: false },
            "Turning checkable off should hide CascaderViewItem ToggleCheckbox.",
            failures);
        checkableView.SetCurrentValue(CascaderView.IsCheckableProperty, true);
        RefreshLayout(checkableRealized.Window);
        Expect(toggleCheckbox is { IsVisible: true } &&
               ReferenceEquals(toggleCheckbox, FindVisualByName<ToggleButton>(checkableView, "ToggleCheckbox")),
            "Re-enabling checkable mode should reuse the row checkbox.", failures);
    }
}

using AtomUI.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Styling;
using Avalonia.Threading;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests.Input;

/// <summary>
/// Core runtime contracts for <see cref="LogicalFocusWithin" /> and <see cref="LogicalFocusWithinTracker" />:
/// keyboard focus containment spans both a control's visual subtree and any popups it owns without emitting
/// transient <see langword="false" /> transitions when focus crosses a popup host boundary.
/// </summary>
public class LogicalFocusWithinTests
{
    private static Window CreateOverlayCapableWindow(Control content)
    {
        var window = new Window
        {
            Width   = 400,
            Height  = 300,
            Content = content,
            Template = new FuncControlTemplate<Window>((owner, scope) =>
                new VisualLayerManager
                {
                    Name = "PART_VisualLayerManager",
                    Child = new ContentPresenter
                    {
                        Name = "PART_ContentPresenter",
                        [!ContentPresenter.ContentProperty] = owner[!ContentControl.ContentProperty]
                    }.RegisterInNameScope(scope)
                }.RegisterInNameScope(scope))
        };
        var overlayHostTheme = new ControlTheme(typeof(OverlayPopupHost));
        overlayHostTheme.Setters.Add(new Setter(
            TemplatedControl.TemplateProperty,
            new FuncControlTemplate<OverlayPopupHost>((host, scope) =>
                new ContentPresenter
                {
                    Name = "PART_ContentPresenter",
                    [!ContentPresenter.ContentProperty] = host[!ContentControl.ContentProperty]
                }.RegisterInNameScope(scope))));
        window.Resources.Add(typeof(OverlayPopupHost), overlayHostTheme);
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    /// <summary>
    /// Verifies that moving keyboard focus between a host control and a focusable element inside its own
    /// overlay popup never emits a transient <see langword="false" /> notification, while moving focus outside
    /// immediately transitions to <see langword="false" />.
    /// </summary>
    [Fact]
    public void Focus_Crossing_Host_And_Owned_Popup_Never_Pulses_False()
    {
        HeadlessTestApp.Run(() =>
        {
            var hostInput   = new TextBox { Width = 120 };
            var popupButton = new Button { Content = "Popup Action" };
            var popup = new Popup
            {
                ShouldUseOverlayLayer = true,
                Child                 = popupButton
            };
            var host = new Panel();
            host.Children.Add(hostInput);
            host.Children.Add(popup);

            var outsideInput = new TextBox { Width = 120 };
            var root = new StackPanel();
            root.Children.Add(host);
            root.Children.Add(outsideInput);

            var window = CreateOverlayCapableWindow(root);
            try
            {
                var transitions = new List<bool>();
                using var tracker = new LogicalFocusWithinTracker(host, transitions.Add);

                tracker.IsFocusWithin.ShouldBeFalse();
                transitions.ShouldBeEmpty();

                hostInput.Focus();
                Dispatcher.UIThread.RunJobs();
                tracker.IsFocusWithin.ShouldBeTrue();
                transitions.ShouldBe([true]);

                popup.IsOpen = true;
                Dispatcher.UIThread.RunJobs();

                popupButton.Focus();
                Dispatcher.UIThread.RunJobs();
                host.IsKeyboardFocusWithin.ShouldBeFalse();
                tracker.IsFocusWithin.ShouldBeTrue();
                transitions.ShouldBe([true]);

                hostInput.Focus();
                Dispatcher.UIThread.RunJobs();
                tracker.IsFocusWithin.ShouldBeTrue();
                transitions.ShouldBe([true]);

                popupButton.Focus();
                Dispatcher.UIThread.RunJobs();
                tracker.IsFocusWithin.ShouldBeTrue();
                transitions.ShouldBe([true]);

                outsideInput.Focus();
                Dispatcher.UIThread.RunJobs();
                tracker.IsFocusWithin.ShouldBeFalse();
                transitions.ShouldBe([true, false]);
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// Verifies that closing a popup while one of its descendants holds keyboard focus clears logical focus
    /// containment cleanly when focus is cleared on visual detach.
    /// </summary>
    [Fact]
    public void Closing_Popup_While_Child_Focused_Clears_Logical_Focus()
    {
        HeadlessTestApp.Run(() =>
        {
            var popupButton = new Button { Content = "Inside Popup" };
            var popup = new Popup
            {
                ShouldUseOverlayLayer = true,
                Child                 = popupButton
            };
            var host = new Panel();
            host.Children.Add(popup);

            var window = CreateOverlayCapableWindow(host);
            try
            {
                var transitions = new List<bool>();
                using var tracker = new LogicalFocusWithinTracker(host, transitions.Add);

                popup.IsOpen = true;
                Dispatcher.UIThread.RunJobs();

                popupButton.Focus();
                Dispatcher.UIThread.RunJobs();
                tracker.IsFocusWithin.ShouldBeTrue();
                transitions.ShouldBe([true]);

                popup.IsOpen = false;
                Dispatcher.UIThread.RunJobs();
                tracker.IsFocusWithin.ShouldBeFalse();
                transitions.ShouldBe([true, false]);
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// Verifies that logical focus containment traverses nested popups and standalone popups anchored via
    /// <see cref="Popup.PlacementTarget" />, and reconciles focus already held before tracker creation.
    /// </summary>
    [Fact]
    public void Nested_Popup_And_PreExisting_Focus_Are_Recognized()
    {
        HeadlessTestApp.Run(() =>
        {
            var hostInput    = new TextBox { Width = 120 };
            var innerButton  = new Button { Content = "Inner" };
            var innerPopup   = new Popup { ShouldUseOverlayLayer = true, Child = innerButton };
            var outerContent = new StackPanel();
            var outerButton  = new Button { Content = "Outer" };
            outerContent.Children.Add(outerButton);
            outerContent.Children.Add(innerPopup);
            var outerPopup = new Popup
            {
                ShouldUseOverlayLayer = true,
                Child                 = outerContent
            };
            var host = new Panel();
            host.Children.Add(hostInput);
            host.Children.Add(outerPopup);

            var window = CreateOverlayCapableWindow(host);
            try
            {
                hostInput.Focus();
                Dispatcher.UIThread.RunJobs();

                var transitions = new List<bool>();
                using var tracker = new LogicalFocusWithinTracker(host, transitions.Add);
                tracker.IsFocusWithin.ShouldBeTrue();
                transitions.ShouldBe([true]);

                outerPopup.IsOpen = true;
                Dispatcher.UIThread.RunJobs();
                outerButton.Focus();
                Dispatcher.UIThread.RunJobs();
                tracker.IsFocusWithin.ShouldBeTrue();

                innerPopup.IsOpen = true;
                Dispatcher.UIThread.RunJobs();
                innerButton.Focus();
                Dispatcher.UIThread.RunJobs();
                LogicalFocusWithin.IsElementWithinScope(host, innerButton).ShouldBeTrue();
                tracker.IsFocusWithin.ShouldBeTrue();
                transitions.ShouldBe([true]);
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// Verifies that detaching the scope root from the visual tree or disposing the tracker resets state and
    /// stops delivering further notifications.
    /// </summary>
    [Fact]
    public void Detach_And_Dispose_Release_Focus_Tracking()
    {
        HeadlessTestApp.Run(() =>
        {
            var hostInput = new TextBox { Width = 120 };
            var host      = new Panel();
            host.Children.Add(hostInput);

            var root = new StackPanel();
            root.Children.Add(host);

            var window = CreateOverlayCapableWindow(root);
            try
            {
                var transitions = new List<bool>();
                var tracker     = new LogicalFocusWithinTracker(host, transitions.Add);

                hostInput.Focus();
                Dispatcher.UIThread.RunJobs();
                tracker.IsFocusWithin.ShouldBeTrue();

                root.Children.Remove(host);
                Dispatcher.UIThread.RunJobs();
                tracker.IsFocusWithin.ShouldBeFalse();
                transitions.ShouldBe([true, false]);

                root.Children.Add(host);
                Dispatcher.UIThread.RunJobs();
                tracker.Dispose();

                hostInput.Focus();
                Dispatcher.UIThread.RunJobs();
                transitions.ShouldBe([true, false]);
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// Verifies that when a host's <see cref="InputElement.OnGotFocus" /> forwards focus re-entrantly to an
    /// inner input (as editable <c>ComboBox</c> does), the tracker follows the live focused element and clears
    /// cleanly when focus leaves to an outside control.
    /// </summary>
    [Fact]
    public void Reentrant_Focus_Forwarding_Tracks_Live_Element_And_Clears_On_Blur()
    {
        HeadlessTestApp.Run(() =>
        {
            var innerInput   = new TextBox { Width = 120 };
            var host         = new ForwardingFocusHost(innerInput);
            var outsideInput = new TextBox { Width = 120 };
            var root         = new StackPanel();
            root.Children.Add(host);
            root.Children.Add(outsideInput);

            var window = CreateOverlayCapableWindow(root);
            try
            {
                var transitions = new List<bool>();
                using var tracker = new LogicalFocusWithinTracker(host, transitions.Add);

                host.Focus();
                Dispatcher.UIThread.RunJobs();
                innerInput.IsFocused.ShouldBeTrue();
                tracker.IsFocusWithin.ShouldBeTrue();
                transitions.ShouldBe([true]);

                outsideInput.Focus();
                Dispatcher.UIThread.RunJobs();
                outsideInput.IsFocused.ShouldBeTrue();
                tracker.IsFocusWithin.ShouldBeFalse();
                transitions.ShouldBe([true, false]);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private sealed class ForwardingFocusHost : Panel
    {
        private readonly Control _target;

        public ForwardingFocusHost(Control target)
        {
            Focusable = true;
            _target   = target;
            Children.Add(target);
        }

        protected override void OnGotFocus(Avalonia.Input.FocusChangedEventArgs e)
        {
            base.OnGotFocus(e);
            if (!_target.IsFocused)
            {
                _target.Focus();
            }
        }
    }
}

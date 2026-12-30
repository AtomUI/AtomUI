using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using ToolTip = AtomUI.Desktop.Controls.ToolTip;

namespace AtomUIGallery.Workspace.Views;

internal sealed class NavigationToolTip : AvaloniaObject
{
    /// <summary>
    /// Limits a navigation row's tooltip to the time its label is trimmed.
    /// </summary>
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<NavigationToolTip, Button, bool>("IsEnabled");

    static NavigationToolTip()
    {
        IsEnabledProperty.Changed.AddClassHandler<Button>(static (row, change) =>
        {
            if (change.GetNewValue<bool>())
            {
                ToolTip.AddToolTipOpeningHandler(row, HandleOpening);
            }
            else
            {
                ToolTip.RemoveToolTipOpeningHandler(row, HandleOpening);
            }
        });
    }

    private static void HandleOpening(object? sender, CancelRoutedEventArgs args)
    {
        if (sender is not Button row || args.Cancel)
        {
            return;
        }

        // A theme setter cannot tell whether the label still fits after wrapping to its last line.
        var label = row.GetTemplateDescendants().OfType<TextBlock>().FirstOrDefault(text => text.Name == "Label");
        if (label is null || !IsTrimmed(label))
        {
            args.Cancel = true;
            return;
        }

        row.LayoutUpdated += HandleLayoutUpdated;
        ToolTip.AddToolTipClosingHandler(row, HandleClosing);

        void HandleLayoutUpdated(object? sender, EventArgs e)
        {
            if (!IsTrimmed(label))
            {
                row.SetCurrentValue(ToolTip.IsOpenProperty, false);
            }
        }

        void HandleClosing(object? sender, RoutedEventArgs e)
        {
            row.LayoutUpdated -= HandleLayoutUpdated;
            ToolTip.RemoveToolTipClosingHandler(row, HandleClosing);
        }
    }

    private static bool IsTrimmed(TextBlock label) =>
        label.IsEffectivelyVisible && label.TextLayout.TextLines.Any(static line => line.HasCollapsed);
}

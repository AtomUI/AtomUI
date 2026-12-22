using Avalonia;

namespace AtomUI.Desktop.Controls;

// Compute the two defaults once per grid. Recycled cells inherit the current values without
// subscribing to the grid's size or walking up the visual tree on every attachment.
internal static class DataGridContentPadding
{
    public static readonly AttachedProperty<Thickness> RowProperty =
        AvaloniaProperty.RegisterAttached<StyledElement, Thickness>("Row", typeof(DataGridContentPadding), inherits: true);

    public static readonly AttachedProperty<Thickness> HeaderProperty =
        AvaloniaProperty.RegisterAttached<StyledElement, Thickness>("Header", typeof(DataGridContentPadding), inherits: true);

    public static Thickness GetRow(StyledElement element) => element.GetValue(RowProperty);
    public static void SetRow(StyledElement element, Thickness value) => element.SetValue(RowProperty, value);

    public static Thickness GetHeader(StyledElement element) => element.GetValue(HeaderProperty);
    public static void SetHeader(StyledElement element, Thickness value) => element.SetValue(HeaderProperty, value);
}

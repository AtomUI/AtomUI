using System.Reflection;
using AtomUI.Reflection;

namespace AtomUI.Desktop.Controls.Utils;

using AvaloniaTextBox = Avalonia.Controls.TextBox;

internal static class TextBoxReflectionExtensions
{
    // TextArea hosts the scroll viewer inside its decorated box, outside TextBox's template name scope.
    private static readonly Lazy<FieldInfo> ScrollViewerField = new(() =>
        FixedMemberReflection.RequireField(
            typeof(AvaloniaTextBox).GetField("_scrollViewer", BindingFlags.Instance | BindingFlags.NonPublic),
            typeof(AvaloniaTextBox), "_scrollViewer", typeof(Avalonia.Controls.ScrollViewer)));

    private static readonly Lazy<Func<AvaloniaTextBox, double>> VerticalSpace = new(() =>
        FixedMemberReflection.RequireMethod(
            typeof(AvaloniaTextBox).GetMethod("GetVerticalSpaceBetweenScrollViewerAndPresenter",
                BindingFlags.Instance | BindingFlags.NonPublic, Type.EmptyTypes),
            typeof(AvaloniaTextBox), "GetVerticalSpaceBetweenScrollViewerAndPresenter")
            .CreateDelegate<Func<AvaloniaTextBox, double>>());

    private static readonly Lazy<Action<AvaloniaTextBox, bool>> Snapshot = new(() =>
        FixedMemberReflection.RequireMethod(
            typeof(AvaloniaTextBox).GetMethod("SnapshotUndoRedo", BindingFlags.Instance | BindingFlags.NonPublic,
                [typeof(bool)]),
            typeof(AvaloniaTextBox), "SnapshotUndoRedo")
            .CreateDelegate<Action<AvaloniaTextBox, bool>>());

    private static readonly Lazy<Action<AvaloniaTextBox, string?>> InsertText = new(() =>
        FixedMemberReflection.RequireMethod(
            typeof(AvaloniaTextBox).GetMethod("HandleTextInput", BindingFlags.Instance | BindingFlags.NonPublic,
                [typeof(string)]),
            typeof(AvaloniaTextBox), "HandleTextInput")
            .CreateDelegate<Action<AvaloniaTextBox, string?>>());

    public static void SetScrollViewer(this AvaloniaTextBox textBox, ScrollViewer scrollViewer) =>
        ScrollViewerField.Value.SetValue(textBox, scrollViewer);

    public static double GetVerticalSpaceBetweenScrollViewerAndPresenter(this AvaloniaTextBox textBox) =>
        VerticalSpace.Value(textBox);

    public static void SnapshotUndoRedo(this AvaloniaTextBox textBox, bool ignoreChangeCount = true) =>
        Snapshot.Value(textBox, ignoreChangeCount);

    public static void HandleTextInput(this AvaloniaTextBox textBox, string? input) =>
        InsertText.Value(textBox, input);
}

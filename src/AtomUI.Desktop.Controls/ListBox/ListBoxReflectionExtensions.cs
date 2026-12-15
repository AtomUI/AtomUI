using System.Reflection;
using AtomUI.Reflection;
using Avalonia.Controls.Primitives;
using AvaloniaListBox = Avalonia.Controls.ListBox;

namespace AtomUI.Desktop.Controls;

internal static class ListBoxReflectionExtensions
{
    private static readonly Lazy<Action<AvaloniaListBox, IScrollable?>> SetScroll = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(AvaloniaListBox).GetMethod("set_Scroll", BindingFlags.Instance | BindingFlags.NonPublic,
                null, [typeof(IScrollable)], null),
            typeof(AvaloniaListBox), "set_Scroll(IScrollable)").CreateDelegate<Action<AvaloniaListBox, IScrollable?>>());

    internal static void ClearRegisteredScroll(this AvaloniaListBox list) => SetScroll.Value(list, null);
}

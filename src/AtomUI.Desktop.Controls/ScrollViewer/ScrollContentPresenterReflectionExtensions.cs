using System.Reflection;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls.Presenters;

namespace AtomUI.Desktop.Controls;

internal static class ScrollContentPresenterReflectionExtensions
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    // The setters notify the viewer and coerce its offset. Open delegates keep Size unboxed during layout.
    private static readonly Lazy<Action<ScrollContentPresenter, Size>> SetExtent = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(ScrollContentPresenter).GetMethod("set_Extent", Instance, null, [typeof(Size)], null),
            typeof(ScrollContentPresenter), "set_Extent(Size)").CreateDelegate<Action<ScrollContentPresenter, Size>>());

    private static readonly Lazy<Action<ScrollContentPresenter, Size>> SetViewport = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(ScrollContentPresenter).GetMethod("set_Viewport", Instance, null, [typeof(Size)], null),
            typeof(ScrollContentPresenter), "set_Viewport(Size)").CreateDelegate<Action<ScrollContentPresenter, Size>>());

    private static readonly Lazy<FieldInfo> SnapPointsUpdated = new(static () =>
        FixedMemberReflection.RequireField(typeof(ScrollContentPresenter).GetField("_isSnapPointsUpdated", Instance),
            typeof(ScrollContentPresenter), "_isSnapPointsUpdated", typeof(bool)));

    internal static void SetPhysicalExtent(this ScrollContentPresenter presenter, Size size) => SetExtent.Value(presenter, size);

    internal static void SetPhysicalViewport(this ScrollContentPresenter presenter, Size size) => SetViewport.Value(presenter, size);

    internal static void InvalidateSnapPointsCache(this ScrollContentPresenter presenter) =>
        SnapPointsUpdated.Value.SetValue(presenter, false);
}

using System.Reflection;
using AtomUI.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;

namespace AtomUI.Controls;

internal static class ItemsControlReflectionExtensions
{
    #region 反射信息定义

    private static readonly Lazy<PropertyInfo> WrapFocusPropertyInfo = new(() =>
        FixedMemberReflection.RequireProperty(
            typeof(ItemsControl).GetProperty("WrapFocus", BindingFlags.Instance | BindingFlags.NonPublic),
            typeof(ItemsControl),
            "WrapFocus"));
    
    private static readonly Lazy<Action<ItemsControl, ItemsPresenter?>> SetPresenter = new(static () =>
        FixedMemberReflection.RequireMethod(
            typeof(ItemsControl).GetMethod("set_Presenter", BindingFlags.Instance | BindingFlags.NonPublic,
                null, [typeof(ItemsPresenter)], null),
            typeof(ItemsControl), "set_Presenter(ItemsPresenter)").CreateDelegate<Action<ItemsControl, ItemsPresenter?>>());

    #endregion

    internal static void ClearRegisteredPresenter(this ItemsControl control) => SetPresenter.Value(control, null);

    
    public static void SetWrapFocus(this ItemsControl itemsControl, bool value)
    {
        WrapFocusPropertyInfo.Value.SetValue(itemsControl, value);
    }
}

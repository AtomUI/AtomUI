using System.Collections;
using System.Reflection;
using AtomUI.Reflection;
using Avalonia.Controls;

namespace AtomUI.Controls;

internal static class ItemCollectionReflectionExtensions
{
    #region 反射信息定义

    private static readonly Lazy<ConstructorInfo> Constructor = new(static () =>
        FixedMemberReflection.RequireConstructor(
            typeof(ItemCollection).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, Type.EmptyTypes, null),
            typeof(ItemCollection)));

    private static readonly Lazy<MethodInfo> SetItemsSourceMethodInfo = new(() =>
        FixedMemberReflection.RequireMethod(
            typeof(ItemCollection).GetMethod("SetItemsSource", BindingFlags.Instance | BindingFlags.NonPublic,
                null, [typeof(IEnumerable)], null),
            typeof(ItemCollection),
            "SetItemsSource"));
    
    #endregion

    // ItemCollection owns the transition between direct items and a read-only source.
    internal static ItemCollection Create() => (ItemCollection)Constructor.Value.Invoke(null);

    public static void SetItemsSource(this ItemCollection items, IEnumerable? value)
    {
        SetItemsSourceMethodInfo.Value.Invoke(items, [value]);
    }
}

using System.Reflection;
using AtomUI.Reflection;
using Avalonia.Controls;

namespace AtomUI.Controls;

// Avalonia's non-virtual Paste and SelectedText enter CoerceText with the same string a model
// might assign. Only an editor mutation may preserve the suffix at the current selection.
internal static class TextBoxEdit
{
    private static readonly FieldInfo MutationKind = FixedMemberReflection.RequireField(
        typeof(TextBox).GetField("_textMutationKind", BindingFlags.Instance | BindingFlags.NonPublic),
        typeof(TextBox), "_textMutationKind");

    private static readonly object Edit = Enum.Parse(MutationKind.FieldType, "Edit");

    internal static bool IsEdit(TextBox input) => Edit.Equals(MutationKind.GetValue(input));
}

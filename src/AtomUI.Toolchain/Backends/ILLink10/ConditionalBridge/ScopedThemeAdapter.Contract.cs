using System.Runtime.Versioning;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace AtomUI.TypeMap.Linker.ConditionalBridge;

internal static partial class ScopedThemeAdapter
{
    private const string StyledElementType = "Avalonia.StyledElement";
    private const string AvaloniaObjectType = "Avalonia.AvaloniaObject";
    private const string ControlThemeType = "Avalonia.Styling.ControlTheme";
    private const string ResourceChangeType = "Avalonia.Controls.ResourcesChangedEventArgs";
    private const string ValueStoreType = "Avalonia.PropertyStore.ValueStore";

    private static TypeDefinition ValidateRuntimeAssembly(AssemblyDefinition assembly)
    {
        var module = assembly.MainModule;
        Require(assembly.Name.Name == "Avalonia.Base" && assembly.Name.PublicKeyToken is { Length: 8 } token &&
            Convert.ToHexString(token) == "C8D484A7012F9A8B",
            "Expected the Avalonia.Base assembly identity.");
        // Avalonia's ref/ assets retain IL bodies and carry a compiler-only interface marker.
        Require(module.Attributes.HasFlag(ModuleAttributes.ILOnly) &&
                !assembly.CustomAttributes.Any(attribute => attribute.AttributeType.FullName ==
                    "System.Runtime.CompilerServices.ReferenceAssemblyAttribute") &&
                !module.Types.Any(type => type.IsInterface && type.Methods.Any(method =>
                    method.Name == "(This interface or abstract class is -not- implementable by user code !)")),
            "Expected a managed implementation assembly.");
        var frameworkAttribute = FindSingle(assembly.CustomAttributes,
            attribute => attribute.AttributeType.FullName == "System.Runtime.Versioning.TargetFrameworkAttribute",
            "the assembly's target framework attribute");
        var framework = frameworkAttribute.ConstructorArguments is [{ Value: string frameworkName }]
            ? new FrameworkName(frameworkName)
            : null;
        Require(framework is { Identifier: ".NETCoreApp", Version.Major: >= 10 },
            "Expected a runtime asset targeting .NET 10 or later.");
        Require(module.AssemblyReferences.Count(reference => reference.Name == "System.Runtime") == 1,
            "Expected one System.Runtime reference for the callbacks.");
        var element = FindSingle(module.Types, type => type.FullName == StyledElementType &&
            type.IsClass && !type.HasGenericParameters, StyledElementType);
        var baseType = element.BaseType as TypeDefinition;
        while (baseType is not null && baseType.FullName != AvaloniaObjectType)
        {
            baseType = baseType.BaseType as TypeDefinition;
        }
        Require(baseType is not null, "StyledElement must derive from AvaloniaObject.");
        return element;
    }

    private static (Instruction Start, Instruction ResourceCall) FindImplicitLookup(MethodDefinition method, FieldDefinition cache)
    {
        var explicitTheme = FindCall(method, Code.Call, true, StyledElementType, "get_Theme", ControlThemeType);
        var local = explicitTheme.Next;
        var branch = local?.Next?.Next;
        var cacheStart = branch?.Operand as Instruction;
        var cacheRead = cacheStart?.Next;
        var cached = cacheRead?.Next;
        var explicitIndex = LocalIndex(local, store: true);

        // The inserted early return must run only after the explicit Theme check, on an empty stack.
        Require(!method.Body.HasExceptionHandlers && explicitTheme.Previous == method.Body.Instructions[0] &&
            explicitTheme.Previous.OpCode == OpCodes.Ldarg_0 &&
            explicitIndex >= 0 && LocalIndex(local?.Next, store: false) == explicitIndex &&
            IsFalseBranch(branch) && LocalIndex(branch?.Next, store: false) == explicitIndex &&
            branch?.Next?.Next?.OpCode == OpCodes.Ret && branch.Next.Next.Next == cacheStart &&
            cacheStart?.OpCode == OpCodes.Ldarg_0 && IsField(cacheRead, Code.Ldfld, cache) && IsTrueBranch(cached),
            "GetEffectiveTheme must give explicit Theme priority before consulting the implicit cache.");

        var lookup = FindCall(method, Code.Call, false, "Avalonia.Controls.ResourceNodeExtensions", "TryFindResource",
            "System.Boolean", "Avalonia.Controls.IResourceHost", "System.Object", "System.Object&");
        var styleKey = FindCall(method, Code.Call, true, StyledElementType, "get_StyleKey", "System.Type");
        var key = styleKey.Next;
        var keyIndex = LocalIndex(key, store: true);
        var loadOutput = lookup.Previous;
        Require(cached?.Operand is Instruction useCache && useCache.Offset > lookup.Offset &&
            styleKey.Previous?.OpCode == OpCodes.Ldarg_0 && styleKey.Previous == cached.Next &&
            keyIndex >= 0 && key?.Next?.OpCode == OpCodes.Ldarg_0 && key.Next.Next == loadOutput?.Previous &&
            LocalIndex(loadOutput?.Previous, store: false) == keyIndex &&
            loadOutput?.OpCode.Code is Code.Ldloca or Code.Ldloca_S && loadOutput.Operand is VariableDefinition result &&
            IsFalseBranch(lookup.Next) && LocalIndex(lookup.Next.Next, store: false) == result.Index &&
            lookup.Next.Next?.Next?.Operand is TypeReference resourceType && resourceType.FullName == ControlThemeType &&
            lookup.Next.Next.Next.OpCode == OpCodes.Isinst,
            "GetEffectiveTheme must resolve an uncached StyleKey through the ControlTheme resource lookup.");
        return (cacheStart!, lookup);
    }

    private static void ValidateImplicitRefresh(MethodDefinition method, FieldDefinition cache)
    {
        var clear = FindSingle(method.Body.Instructions, instruction => IsField(instruction, Code.Stfld, cache),
            "the implicit cache reset in ReevaluateImplicitTheme");
        var reevaluate = FindCall(method, Code.Call, true, StyledElementType, "GetEffectiveTheme", ControlThemeType);
        Require(clear.Previous?.OpCode == OpCodes.Ldnull && clear.Previous?.Previous?.OpCode == OpCodes.Ldarg_0 &&
            clear.Next?.OpCode == OpCodes.Ldarg_0 && clear.Next.Next == reevaluate,
            "ReevaluateImplicitTheme must clear the cache before resolving it again.");
    }

    private static (MethodReference GetStore, MethodReference Begin, MethodReference End,
        MethodReference ApplyParent, MethodReference ApplyOrdinary) FindStylePreparation(MethodDefinition method,
        FieldDefinition parentApplied, FieldDefinition stylesApplied)
    {
        var begin = FindCall(method, Code.Callvirt, true, ValueStoreType, "BeginStyling", "System.Void");
        var end = FindCall(method, Code.Callvirt, true, ValueStoreType, "EndStyling", "System.Void");
        var parent = FindCall(method, Code.Call, true, StyledElementType, "ApplyTemplatedParentControlTheme", "System.Void");
        var styles = FindCall(method, Code.Call, true, StyledElementType, "ApplyStyles", "System.Void", "Avalonia.Styling.IStyleHost");
        var store = begin.Previous;
        Require(IsCall(store, Code.Call, true, AvaloniaObjectType, "GetValueStore", ValueStoreType, []) &&
            store.Previous?.OpCode == OpCodes.Ldarg_0 &&
            IsCall(end.Previous, Code.Call, true, AvaloniaObjectType, "GetValueStore", ValueStoreType, []) &&
            end.Previous?.Previous?.OpCode == OpCodes.Ldarg_0 && end.Next?.OpCode == OpCodes.Endfinally &&
            method.Body.ExceptionHandlers.Any(handler => handler.HandlerType == ExceptionHandlerType.Finally &&
                handler.TryStart == begin.Next && handler.HandlerStart == end.Previous.Previous &&
                handler.TryStart.Offset < parent.Offset && parent.Offset < styles.Offset && styles.Offset < handler.TryEnd.Offset) &&
            parent.Previous?.OpCode == OpCodes.Ldarg_0 && MarksStylesApplied(parent, parentApplied) &&
            styles.Previous?.OpCode == OpCodes.Ldarg_0 && styles.Previous?.Previous?.OpCode == OpCodes.Ldarg_0 &&
            MarksStylesApplied(styles, stylesApplied),
            "ApplyStyling must apply parent then ordinary styles in a ValueStore styling transaction and set both applied flags.");
        return ((MethodReference)store.Operand, (MethodReference)begin.Operand, (MethodReference)end.Operand,
            (MethodReference)parent.Operand, (MethodReference)styles.Operand);
    }

    private static Instruction FindResourceNotification(MethodDefinition method, FieldDefinition lastChange)
    {
        var store = FindSingle(method.Body.Instructions, instruction => IsField(instruction, Code.Stfld, lastChange),
            "the resource notification stamp in NotifyResourcesChanged");
        var equals = FindCall(method, Code.Call, true, ResourceChangeType, "Equals", "System.Boolean", ResourceChangeType);
        var skipDuplicate = equals.Next;
        var afterStamp = store.Next;
        Require(!method.Body.HasExceptionHandlers && IsField(equals.Previous, Code.Ldfld, lastChange) &&
            IsFalseBranch(skipDuplicate) && skipDuplicate?.Next?.OpCode == OpCodes.Ret &&
            skipDuplicate.Operand == store.Previous?.Previous && store.Previous?.Previous?.OpCode == OpCodes.Ldarg_0 &&
            store.Previous?.OpCode == OpCodes.Ldarg_1 && afterStamp is not null &&
            !method.Body.Instructions.Any(instruction => Targets(instruction, afterStamp)),
            "NotifyResourcesChanged must return for duplicates and stamp new events before entering resource propagation.");
        return afterStamp!;
    }

    private static (MethodReference GetChildren, MethodReference GetChild, MethodReference GetCount)
        FindInheritanceTraversal(MethodDefinition method)
    {
        const string list = "System.Collections.Generic.IReadOnlyList`1<Avalonia.AvaloniaObject>";
        const string collection = "System.Collections.Generic.IReadOnlyCollection`1<Avalonia.AvaloniaObject>";
        var children = FindCall(method, Code.Call, true, AvaloniaObjectType, "GetInheritanceChildren", list);
        var item = FindCall(method, Code.Callvirt, true, list, "get_Item", "!0", "System.Int32");
        var count = FindCall(method, Code.Callvirt, true, collection, "get_Count", "System.Int32");
        return ((MethodReference)children.Operand, (MethodReference)item.Operand, (MethodReference)count.Operand);
    }

    private static (Instruction Start, Instruction Recurse) FindLogicalTraversal(MethodDefinition method)
    {
        var children = FindField(method.DeclaringType, "_logicalChildren",
            "Avalonia.Utilities.SafeEnumerableAvaloniaList`1<Avalonia.LogicalTree.ILogical>");
        var check = FindSingle(method.Body.Instructions, instruction => IsField(instruction, Code.Ldfld, children) &&
            IsFalseBranch(instruction.Next), "the logical children guard in DetachStyles");
        var start = check.Previous;
        var recurse = FindCall(method, Code.Call, true, StyledElementType, method.Name, "System.Void",
            method.Parameters[0].ParameterType.FullName);
        var remove = FindCall(method, Code.Callvirt, true, ValueStoreType, "RemoveFrames", "System.Void",
            "System.Collections.Generic.IReadOnlyList`1<Avalonia.Styling.IStyle>");
        Require(start?.OpCode == OpCodes.Ldarg_0 && start.Previous?.OpCode == OpCodes.Endfinally &&
            recurse.Previous?.OpCode == OpCodes.Ldarg_1 && !method.Body.Instructions.Any(instruction => Targets(instruction, recurse)) &&
            check.Next.Operand is Instruction end && recurse.Offset < end.Offset &&
            method.Body.ExceptionHandlers.Any(handler => handler.HandlerType == ExceptionHandlerType.Finally &&
                handler.HandlerEnd == start && handler.TryStart.Offset <= remove.Offset && remove.Offset < handler.TryEnd.Offset) &&
            !method.Body.Instructions.Any(instruction => instruction.Operand is Instruction[] branches && branches.Contains(start)),
            "DetachStyles must finish removing local style frames before iterating logical children and recursing with the same styles.");
        return (start!, recurse);
    }

    private static bool Targets(Instruction instruction, Instruction target) =>
        instruction.Operand == target || instruction.Operand is Instruction[] branches && branches.Contains(target);

    private static void ValidateShortBranches(MethodDefinition method)
    {
        // Cecil retains existing short opcodes when writing. Insertions can place a target beyond their range.
        var offsets = new Dictionary<Instruction, int>();
        var offset = 0;
        foreach (var instruction in method.Body.Instructions)
        {
            offsets.Add(instruction, offset);
            offset += instruction.GetSize();
        }
        foreach (var instruction in method.Body.Instructions)
        {
            if (instruction.OpCode.OperandType == OperandType.ShortInlineBrTarget && instruction.Operand is Instruction target)
            {
                var displacement = offsets[target] - (offsets[instruction] + instruction.GetSize());
                Require(displacement is >= sbyte.MinValue and <= sbyte.MaxValue,
                    $"The scoped-theme insertion moves a short branch in {method.Name} out of range.");
            }
        }
    }

    private static int LocalIndex(Instruction? instruction, bool store) => (store, instruction?.OpCode.Code) switch
    {
        (true, Code.Stloc_0) or (false, Code.Ldloc_0) => 0,
        (true, Code.Stloc_1) or (false, Code.Ldloc_1) => 1,
        (true, Code.Stloc_2) or (false, Code.Ldloc_2) => 2,
        (true, Code.Stloc_3) or (false, Code.Ldloc_3) => 3,
        (true, Code.Stloc or Code.Stloc_S) or (false, Code.Ldloc or Code.Ldloc_S) => ((VariableDefinition)instruction.Operand).Index,
        _ => -1
    };

    private static bool IsTrueBranch(Instruction? instruction) => instruction?.OpCode.Code is Code.Brtrue or Code.Brtrue_S;

    private static bool IsFalseBranch(Instruction? instruction) => instruction?.OpCode.Code is Code.Brfalse or Code.Brfalse_S;

    private static bool MarksStylesApplied(Instruction instruction, FieldDefinition field) =>
        instruction.Next?.OpCode == OpCodes.Ldarg_0 && instruction.Next.Next?.OpCode == OpCodes.Ldc_I4_1 &&
        IsField(instruction.Next.Next.Next, Code.Stfld, field);

    private static bool IsField(Instruction? instruction, Code opcode, FieldDefinition field) =>
        instruction?.OpCode.Code == opcode && instruction.Operand is FieldReference reference && reference.FullName == field.FullName;

    private static FieldDefinition FindField(TypeDefinition owner, string name, string type) =>
        FindSingle(owner.Fields, field => field.Name == name && !field.IsStatic && field.FieldType.FullName == type,
            $"{type} {owner.Name}.{name}");

    private static MethodDefinition FindMethod(TypeDefinition owner, string name, string result, params string[] parameters) =>
        FindSingle(owner.Methods, method => method.Name == name && method.HasBody && method.IsIL && method.IsManaged &&
            MatchesSignature(method, true, result, parameters), $"{owner.Name}.{name}({string.Join(", ", parameters)})");

    private static Instruction FindCall(MethodDefinition owner, Code opcode, bool instance, string type, string name,
        string result, params string[] parameters) =>
        FindSingle(owner.Body.Instructions, instruction => IsCall(instruction, opcode, instance, type, name, result, parameters),
            $"the call to {type}.{name}({string.Join(", ", parameters)}) in {owner.Name}");

    private static bool IsCall(Instruction? instruction, Code opcode, bool instance, string type, string name,
        string result, string[] parameters) =>
        instruction?.OpCode.Code == opcode && instruction.Operand is MethodReference method &&
        method.DeclaringType.FullName == type && method.Name == name && MatchesSignature(method, instance, result, parameters);

    private static bool MatchesSignature(MethodReference method, bool instance, string result, string[] parameters) =>
        method.HasThis == instance && !method.ExplicitThis && !method.HasGenericParameters &&
        method.CallingConvention == MethodCallingConvention.Default && method.ReturnType.FullName == result &&
        method.Parameters.Select(parameter => parameter.ParameterType.FullName).SequenceEqual(parameters);

    private static T FindSingle<T>(IEnumerable<T> members, Func<T, bool> matches, string description)
    {
        using var candidates = members.Where(matches).GetEnumerator();
        if (candidates.MoveNext())
        {
            var member = candidates.Current;
            if (!candidates.MoveNext())
            {
                return member;
            }
        }
        throw new InvalidDataException($"Expected exactly one match for {description}.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidDataException(message);
        }
    }
}

using Mono.Cecil;
using Mono.Cecil.Cil;

namespace AtomUI.TypeMap.Linker.ConditionalBridge;

/// <summary>
/// Installs the scoped-theme integration into the application-local Avalonia runtime input.
/// </summary>
internal static partial class ScopedThemeAdapter
{
    public static void Prepare(string input, string output)
    {
        if (string.Equals(Path.GetFullPath(input), Path.GetFullPath(output), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("Scoped theme output must be separate from the Avalonia package input.");
        }
        using var source = File.OpenRead(input);
        using var assembly = AssemblyDefinition.ReadAssembly(source);
        try
        {
            Adapt(ValidateRuntimeAssembly(assembly));
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"Incompatible scoped-theme runtime input '{input}' ({assembly.Name.FullName}). {error.Message}", error);
        }

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
        var pending = output + "." + Guid.NewGuid().ToString("N");
        try
        {
            assembly.Write(pending, new WriterParameters { DeterministicMvid = true, Timestamp = 0 });
            File.Move(pending, output, overwrite: true);
        }
        finally
        {
            File.Delete(pending);
        }
    }

    private static void Adapt(TypeDefinition element)
    {
        var module = element.Module;
        var initCount = FindField(element, "_initCount", "System.Int32");
        var implicitTheme = FindField(element, "_implicitTheme", ControlThemeType);
        var apply = FindMethod(element, "ApplyStyling", "System.Boolean");
        var getTheme = FindMethod(element, "GetEffectiveTheme", ControlThemeType);
        var reevaluate = FindMethod(element, "ReevaluateImplicitTheme", "System.Void");

        var eligibility = AddCallback(element, "_atomuiScopedThemeTarget", module.TypeSystem.Boolean);
        var resolver = AddCallback(element, "_atomuiScopedThemeResource", module.TypeSystem.Object, module.TypeSystem.Object);
        var refresh = AddCallback(element, "_atomuiScopedThemeRefresh", module.TypeSystem.Void);
        AddCallbackRegistration(element, eligibility, resolver, refresh);
        var (implicitLookup, resourceCall) = FindImplicitLookup(getTheme, implicitTheme);
        ValidateImplicitRefresh(reevaluate, implicitTheme);
        var canResolve = AddMethod(element, "UsesAtomUIScopedTheme", module.TypeSystem.Boolean);
        var body = canResolve.Body.GetILProcessor();
        var invoke = body.Create(OpCodes.Ldarg_0);
        body.Emit(OpCodes.Ldsfld, eligibility);
        body.Emit(OpCodes.Dup);
        body.Emit(OpCodes.Brtrue, invoke);
        body.Emit(OpCodes.Pop);
        body.Emit(OpCodes.Ldc_I4_0);
        body.Emit(OpCodes.Ret);
        body.Append(invoke);
        body.Emit(OpCodes.Callvirt, GetInvoke(eligibility));
        body.Emit(OpCodes.Ret);

        var prepare = AddMethod(element, "PrepareAtomUIScopedThemeSources", module.TypeSystem.Void);
        EmitStylePreparation(prepare, apply, canResolve, initCount);
        foreach (var entry in new[] { apply, getTheme })
        {
            var il = entry.Body.GetILProcessor();
            var start = entry.Body.Instructions[0];
            il.InsertBefore(start, il.Create(OpCodes.Ldarg_0));
            il.InsertBefore(start, il.Create(OpCodes.Call, prepare));
        }

        DeferImplicitLookupDuringInitialization(getTheme, implicitLookup, canResolve, initCount);
        RouteImplicitLookup(getTheme, resourceCall, canResolve, resolver);
        ValidateShortBranches(getTheme);
        RefreshImplicitThemeOnResourceChange(element, canResolve, refresh, implicitTheme);
        DetachStylesFromStylingChildren(element, eligibility);
    }

    private static void EmitStylePreparation(MethodDefinition prepare, MethodDefinition apply, MethodDefinition canResolve,
        FieldDefinition initCount)
    {
        var element = prepare.DeclaringType;
        var il = prepare.Body.GetILProcessor();
        var done = il.Create(OpCodes.Ret);
        var stylesApplied = FindField(element, "_stylesApplied", "System.Boolean");
        var parentApplied = FindField(element, "_templatedParentThemeApplied", "System.Boolean");
        var (getStore, begin, end, applyParent, applyOrdinary) = FindStylePreparation(apply, parentApplied, stylesApplied);

        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldfld, stylesApplied);
        il.Emit(OpCodes.Brtrue, done);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldfld, initCount);
        il.Emit(OpCodes.Brtrue, done);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Call, canResolve);
        il.Emit(OpCodes.Brfalse, done);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Call, getStore);
        il.Emit(OpCodes.Callvirt, begin);

        // Match the native style order. Both sources must settle before implicit lookup.
        var tryStart = il.Create(OpCodes.Ldarg_0);
        var applyStyles = il.Create(OpCodes.Ldarg_0);
        il.Append(tryStart);
        il.Emit(OpCodes.Ldfld, parentApplied);
        il.Emit(OpCodes.Brtrue, applyStyles);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Call, applyParent);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldc_I4_1);
        il.Emit(OpCodes.Stfld, parentApplied);
        il.Append(applyStyles);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Call, applyOrdinary);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldc_I4_1);
        il.Emit(OpCodes.Stfld, stylesApplied);
        il.Emit(OpCodes.Leave, done);

        var finallyStart = il.Create(OpCodes.Ldarg_0);
        il.Append(finallyStart);
        il.Emit(OpCodes.Call, getStore);
        il.Emit(OpCodes.Callvirt, end);
        il.Emit(OpCodes.Endfinally);
        il.Append(done);
        prepare.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Finally)
        {
            TryStart = tryStart,
            TryEnd = finallyStart,
            HandlerStart = finallyStart,
            HandlerEnd = done,
        });
    }

    private static void DeferImplicitLookupDuringInitialization(MethodDefinition getTheme, Instruction implicitCache,
        MethodDefinition canResolve, FieldDefinition initCount)
    {
        var il = getTheme.Body.GetILProcessor();
        var start = il.Create(OpCodes.Ldarg_0);
        foreach (var op in getTheme.Body.Instructions.Where(op => ReferenceEquals(op.Operand, implicitCache)))
        {
            op.Operand = start;
        }
        il.InsertBefore(implicitCache, start);
        il.InsertBefore(implicitCache, il.Create(OpCodes.Ldfld, initCount));
        il.InsertBefore(implicitCache, il.Create(OpCodes.Brfalse, implicitCache));
        il.InsertBefore(implicitCache, il.Create(OpCodes.Ldarg_0));
        il.InsertBefore(implicitCache, il.Create(OpCodes.Call, canResolve));
        il.InsertBefore(implicitCache, il.Create(OpCodes.Brfalse, implicitCache));
        il.InsertBefore(implicitCache, il.Create(OpCodes.Ldnull));
        il.InsertBefore(implicitCache, il.Create(OpCodes.Ret));
    }

    private static void RouteImplicitLookup(MethodDefinition getTheme, Instruction call, MethodDefinition canResolve, FieldDefinition resolver)
    {
        var element = getTheme.DeclaringType;
        var module = element.Module;
        var nativeFind = (MethodReference)call.Operand;
        var find = AddMethod(element, "FindAtomUIImplicitThemeResource", module.TypeSystem.Boolean, isStatic: true);
        foreach (var parameter in nativeFind.Parameters)
        {
            find.Parameters.Add(new ParameterDefinition(parameter.ParameterType));
        }

        var il = find.Body.GetILProcessor();
        var native = il.Create(OpCodes.Ldarg_0);
        var invoke = il.Create(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Castclass, element);
        il.Emit(OpCodes.Call, canResolve);
        il.Emit(OpCodes.Brfalse, native);
        il.Emit(OpCodes.Ldsfld, resolver);
        il.Emit(OpCodes.Dup);
        il.Emit(OpCodes.Brtrue, invoke);
        il.Emit(OpCodes.Pop);
        il.Emit(OpCodes.Br, native);
        il.Append(invoke);
        // Store the returned object to the native out parameter. Avalonia checks its type.
        var value = new VariableDefinition(module.TypeSystem.Object);
        find.Body.Variables.Add(value);
        il.Emit(OpCodes.Castclass, element);
        il.Emit(OpCodes.Ldarg_1);
        il.Emit(OpCodes.Callvirt, GetInvoke(resolver));
        il.Emit(OpCodes.Stloc, value);
        il.Emit(OpCodes.Ldarg_2);
        il.Emit(OpCodes.Ldloc, value);
        il.Emit(OpCodes.Stind_Ref);
        il.Emit(OpCodes.Ldloc, value);
        il.Emit(OpCodes.Ldnull);
        il.Emit(OpCodes.Cgt_Un);
        il.Emit(OpCodes.Ret);
        il.Append(native);
        il.Emit(OpCodes.Ldarg_1);
        il.Emit(OpCodes.Ldarg_2);
        il.Emit(OpCodes.Call, nativeFind);
        il.Emit(OpCodes.Ret);
        call.Operand = find;
    }

    private static void RefreshImplicitThemeOnResourceChange(TypeDefinition element, MethodDefinition canResolve,
        FieldDefinition refresh, FieldDefinition implicitTheme)
    {
        var notify = FindMethod(element, "NotifyResourcesChanged", "System.Void", ResourceChangeType, "System.Boolean");
        var lastChange = FindField(element, "_lastResourcesChangedEventArgs", ResourceChangeType);
        var logicalRoot = FindField(element, "_logicalRoot", "Avalonia.LogicalTree.ILogicalRoot");
        var afterDeduplication = FindResourceNotification(notify, lastChange);
        var il = notify.Body.GetILProcessor();
        var invoke = il.Create(OpCodes.Ldarg_0);
        void Emit(Instruction instruction) => il.InsertBefore(afterDeduplication, instruction);

        // Initial attach already resolved the theme, and native invalidation clears the cache
        // before looking again. Reentrant notifications cannot restart that lookup.
        Emit(il.Create(OpCodes.Ldarg_2));
        Emit(il.Create(OpCodes.Brfalse, afterDeduplication));
        Emit(il.Create(OpCodes.Ldarg_0));
        Emit(il.Create(OpCodes.Ldfld, logicalRoot));
        Emit(il.Create(OpCodes.Brfalse, afterDeduplication));
        Emit(il.Create(OpCodes.Ldarg_0));
        Emit(il.Create(OpCodes.Ldfld, implicitTheme));
        Emit(il.Create(OpCodes.Brfalse, afterDeduplication));
        Emit(il.Create(OpCodes.Ldarg_0));
        Emit(il.Create(OpCodes.Call, canResolve));
        Emit(il.Create(OpCodes.Brfalse, afterDeduplication));
        Emit(il.Create(OpCodes.Ldsfld, refresh));
        Emit(il.Create(OpCodes.Dup));
        Emit(il.Create(OpCodes.Brtrue, invoke));
        Emit(il.Create(OpCodes.Pop));
        Emit(il.Create(OpCodes.Br, afterDeduplication));
        Emit(invoke);
        Emit(il.Create(OpCodes.Callvirt, GetInvoke(refresh)));
        ValidateShortBranches(notify);
    }

    private static void DetachStylesFromStylingChildren(TypeDefinition element, FieldDefinition eligibility)
    {
        var detach = FindMethod(element, "DetachStyles", "System.Void", "System.Collections.Generic.IReadOnlyList`1<Avalonia.Styling.Style>");
        var invalidate = FindMethod(element, "InvalidateStyles", "System.Void", "System.Boolean");
        var getInheritanceParent = FindMethod(element.Module.GetType(AvaloniaObjectType), "get_InheritanceParent", AvaloniaObjectType);
        var (getChildren, getChild, getCount) = FindInheritanceTraversal(invalidate);
        var (native, nativeCall) = FindLogicalTraversal(detach);

        var detachLogical = AddMethod(element, "DetachAtomUILogicalChildStyles", element.Module.TypeSystem.Void, isStatic: true);
        detachLogical.Parameters.Add(new ParameterDefinition(element));
        detachLogical.Parameters.Add(new ParameterDefinition(detach.Parameters[0].ParameterType));
        detachLogical.Parameters.Add(new ParameterDefinition(element));
        var helperIl = detachLogical.Body.GetILProcessor();
        var callDetach = helperIl.Create(OpCodes.Ldarg_0);
        var skipDetach = helperIl.Create(OpCodes.Ret);
        helperIl.Emit(OpCodes.Ldsfld, eligibility);
        helperIl.Emit(OpCodes.Brfalse, callDetach);
        helperIl.Emit(OpCodes.Ldarg_0);
        helperIl.Emit(OpCodes.Call, getInheritanceParent);
        helperIl.Emit(OpCodes.Ldarg_2);
        helperIl.Emit(OpCodes.Beq, skipDetach);
        helperIl.Append(callDetach);
        helperIl.Emit(OpCodes.Ldarg_1);
        helperIl.Emit(OpCodes.Call, detach);
        helperIl.Append(skipDetach);

        var il = detach.Body.GetILProcessor();
        il.InsertBefore(nativeCall, il.Create(OpCodes.Ldarg_0));
        nativeCall.Operand = detachLogical;

        var entry = il.Create(OpCodes.Ldsfld, eligibility);
        foreach (var instruction in detach.Body.Instructions.Where(instruction => ReferenceEquals(instruction.Operand, native)))
        {
            instruction.Operand = entry;
        }
        foreach (var handler in detach.Body.ExceptionHandlers.Where(handler => ReferenceEquals(handler.HandlerEnd, native)))
        {
            handler.HandlerEnd = entry;
        }
        var index = new VariableDefinition(element.Module.TypeSystem.Int32);
        var condition = il.Create(OpCodes.Ldloc, index);
        var children = new VariableDefinition(getChildren.ReturnType);
        var child = new VariableDefinition(element);
        detach.Body.Variables.Add(index);
        detach.Body.Variables.Add(children);
        detach.Body.Variables.Add(child);
        var start = il.Create(OpCodes.Ldloc, children);
        var next = il.Create(OpCodes.Ldloc, index);
        void Emit(Instruction instruction) => il.InsertBefore(native, instruction);

        // Styling follows InheritanceParent, while reparented hosts can still reside in _logicalChildren
        // with a redirected InheritanceParent. Traverse InheritanceChildren first, then fall through to
        // _logicalChildren and skip children already visited via InheritanceParent == this.
        Emit(entry);
        Emit(il.Create(OpCodes.Brfalse, native));
        Emit(il.Create(OpCodes.Ldarg_0));
        Emit(il.Create(OpCodes.Call, getChildren));
        Emit(il.Create(OpCodes.Stloc, children));
        Emit(il.Create(OpCodes.Ldloc, children));
        Emit(il.Create(OpCodes.Brfalse, native));
        Emit(il.Create(OpCodes.Ldc_I4_0));
        Emit(il.Create(OpCodes.Stloc, index));
        Emit(il.Create(OpCodes.Br, condition));
        Emit(start);
        Emit(il.Create(OpCodes.Ldloc, index));
        Emit(il.Create(OpCodes.Callvirt, getChild));
        Emit(il.Create(OpCodes.Isinst, element));
        Emit(il.Create(OpCodes.Stloc, child));
        Emit(il.Create(OpCodes.Ldloc, child));
        Emit(il.Create(OpCodes.Brfalse, next));
        Emit(il.Create(OpCodes.Ldloc, child));
        Emit(il.Create(OpCodes.Ldarg_1));
        Emit(il.Create(OpCodes.Call, detach));
        Emit(next);
        Emit(il.Create(OpCodes.Ldc_I4_1));
        Emit(il.Create(OpCodes.Add));
        Emit(il.Create(OpCodes.Stloc, index));
        Emit(condition);
        Emit(il.Create(OpCodes.Ldloc, children));
        Emit(il.Create(OpCodes.Callvirt, getCount));
        Emit(il.Create(OpCodes.Blt, start));
        ValidateShortBranches(detach);
    }

    // Keep the storage private to the adapted assembly. The target predicate enables the
    // lookup path, so publish it only after the resolver and the refresh callback are in place.
    private static void AddCallbackRegistration(TypeDefinition element, FieldDefinition target,
                                               FieldDefinition resolver, FieldDefinition refresh)
    {
        var method = AddMethod(element, "RegisterAtomUIScopedTheme", element.Module.TypeSystem.Void, isStatic: true);
        method.Parameters.Add(new ParameterDefinition(target.FieldType));
        method.Parameters.Add(new ParameterDefinition(resolver.FieldType));
        method.Parameters.Add(new ParameterDefinition(refresh.FieldType));
        var il = method.Body.GetILProcessor();
        il.Emit(OpCodes.Ldarg_1);
        il.Emit(OpCodes.Stsfld, resolver);
        il.Emit(OpCodes.Ldarg_2);
        il.Emit(OpCodes.Stsfld, refresh);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Stsfld, target);
        il.Emit(OpCodes.Ret);
    }

    private static FieldDefinition AddCallback(TypeDefinition element, string name, TypeReference result, params TypeReference[] arguments)
    {
        Require(element.Fields.All(field => field.Name != name), $"StyledElement already defines the callback '{name}'.");
        // Reference the same System.Runtime contract used by Avalonia, not the tool's runtime implementation.
        var runtime = element.Module.AssemblyReferences.Single(reference => reference.Name == "System.Runtime");
        var returnsValue = result.MetadataType != MetadataType.Void;
        var arity = arguments.Length + (returnsValue ? 2 : 1);
        var delegateName = returnsValue ? "Func" : "Action";
        var definition = new TypeReference("System", delegateName + "`" + arity, element.Module, runtime);
        for (var index = 0; index < arity; index++)
        {
            definition.GenericParameters.Add(new GenericParameter(definition));
        }
        var signature = new GenericInstanceType(definition);
        signature.GenericArguments.Add(element);
        foreach (var argument in arguments)
        {
            signature.GenericArguments.Add(argument);
        }
        if (returnsValue)
        {
            signature.GenericArguments.Add(result);
        }
        var field = new FieldDefinition(name, FieldAttributes.Private | FieldAttributes.Static, signature);
        element.Fields.Add(field);
        return field;
    }

    private static MethodReference GetInvoke(FieldDefinition callback)
    {
        var signature = (GenericInstanceType)callback.FieldType;
        var parameters = signature.ElementType.GenericParameters;
        var returnsValue = signature.ElementType.Name.StartsWith("Func`", StringComparison.Ordinal);
        var parameterCount = parameters.Count - (returnsValue ? 1 : 0);
        var invoke = new MethodReference("Invoke", returnsValue ? parameters[^1] : callback.Module.TypeSystem.Void, signature) { HasThis = true };
        for (var index = 0; index < parameterCount; index++)
        {
            invoke.Parameters.Add(new ParameterDefinition(parameters[index]));
        }
        return invoke;
    }

    private static MethodDefinition AddMethod(TypeDefinition owner, string name, TypeReference result, bool isStatic = false)
    {
        Require(owner.Methods.All(method => method.Name != name), $"StyledElement already defines the adapter method '{name}'.");
        var flags = MethodAttributes.Private | MethodAttributes.HideBySig;
        if (isStatic)
        {
            flags |= MethodAttributes.Static;
        }
        var method = new MethodDefinition(name, flags, result);
        owner.Methods.Add(method);
        return method;
    }
}

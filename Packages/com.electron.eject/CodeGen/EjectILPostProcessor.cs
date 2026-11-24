using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
using Unity.CompilationPipeline.Common.Diagnostics;
using Unity.CompilationPipeline.Common.ILPostProcessing;

namespace Electron.Eject.CodeGen
{
    // IL Post Processor cho Electron.Eject — PATTERN LAZY-GETTER + BACKING FIELD.
    //
    // Hành vi:
    //   1. Quét tất cả field [Inject] trong assembly + validate constraints
    //   2. Validate IL của user code (reject stfld/stsfld — assignment; ldflda được phép)
    //   3. Mỗi field [Inject] sinh 1 helper method `__InjectGet_<name>`:
    //      - REFERENCE type → lazy-getter + cache (brtrue null-check):
    //          instance:
    //            ldarg.0; ldfld f; brtrue LOADED;
    //            ldarg.0; [load key?]; call EjectService.get_Value/Get; stfld f;
    //            LOADED: ldarg.0; ldfld f; ret
    //          static: tương tự với ldsfld/stsfld.
    //      - VALUE type → eager (KHÔNG lazy-cache được: brtrue không hợp lệ trên struct,
    //        không có sentinel null). Mỗi lần gọi fetch lại + ghi backing field rồi return:
    //          instance:
    //            ldarg.0; [load key?]; call EjectService.get_Value/Get; stfld f;
    //            ldarg.0; ldfld f; ret
    //          static: tương tự với ldsfld/stsfld.
    //      Helper accessibility = field accessibility (cho derived class call inherited).
    //   4. Strip InitOnly khỏi field (vì helper cần stfld). User-facing readonly
    //      vẫn enforce ở Phase 1 (rõ ý đồ "không reassign từ user code").
    //   5. Rewrite access của user trên field [Inject]:
    //        - ldfld/ldsfld (read)  → call helper
    //        - ldflda/ldsflda (addr, vd đọc member của struct field) → call helper để
    //          populate backing field (instance: dup;call;pop — static: call;pop), giữ
    //          nguyên ldflda để lấy địa chỉ ô đã cache.
    //      (skip body của helper vừa generate để tránh recursion).
    //
    // Kết quả: lần đầu access field → helper lookup EjectService.Value, cache vào field,
    // return. Lần sau → trả cached ref. Ref được captured per-instance, không phụ thuộc
    // static EjectService.Value còn registered hay không (vd OnDestroy chạy sau EjectDispose).
    //
    // Validation rules:
    //   EJECT001 — static field [Inject] trong non-static class
    //   EJECT002 — field [Inject] thiếu readonly
    //   EJECT009 — assign field [Inject] trong ctor body / method khác (user code)
    //   EJECT011 — [SerializeField] + [Inject]
    //   EJECT012 — field initializer ([Inject] readonly IFoo _foo = expr)
    //   EJECT013 — const field [Inject]
    public sealed class EjectILPostProcessor : ILPostProcessor
    {
        private const string EjectAssemblyName = "Electron.Eject";
        private const string InjectAttrFullName = "Electron.Eject.InjectAttribute";
        private const string SerializeFieldFullName = "UnityEngine.SerializeField";
        private const string EjectServiceFullName = "Electron.Eject.EjectService`1";
        private const string EjectServiceKeyedFullName = "Electron.Eject.EjectService`2";
        private const string IEjectableFullName = "Electron.Eject.IEjectable";
        private const string EjectScopeFullName = "Electron.Eject.EjectScope";
        private const string MonoBehaviourFullName = "UnityEngine.MonoBehaviour";
        private const string RequireComponentFullName = "UnityEngine.RequireComponent";

        public override ILPostProcessor GetInstance() => this;

        public override bool WillProcess(ICompiledAssembly compiledAssembly)
        {
            if (compiledAssembly.Name == EjectAssemblyName) return false;
            return compiledAssembly.References.Any(r =>
                Path.GetFileNameWithoutExtension(r) == EjectAssemblyName);
        }

        public override ILPostProcessResult Process(ICompiledAssembly compiledAssembly)
        {
            var diagnostics = new List<DiagnosticMessage>();

            var resolver = new PostProcessorAssemblyResolver(compiledAssembly);
            var assembly = LoadAssembly(compiledAssembly, resolver);
            if (assembly == null)
            {
                diagnostics.Add(Error($"[Eject] Cannot read assembly {compiledAssembly.Name}"));
                return new ILPostProcessResult(null, diagnostics);
            }
            resolver.AddSelfAssembly(assembly);

            var module = assembly.MainModule;
            var ctx = ImportContext.Create(module, resolver, diagnostics);
            if (ctx == null) return new ILPostProcessResult(null, diagnostics);

            // Phase 1: Collect [Inject] fields + validate field-level constraints
            var fieldMap = new Dictionary<string, InjectFieldInfo>();
            var hasError = false;
            foreach (var type in module.GetAllTypes())
            {
                CollectInjectFields(type, fieldMap, diagnostics, ref hasError);
            }
            if (hasError) return new ILPostProcessResult(null, diagnostics);

            var modified = false;

            if (fieldMap.Count > 0)
            {
                // Phase 2: Validate user IL — reject stfld/ldflda của user trên field [Inject]
                foreach (var type in module.GetAllTypes())
                {
                    foreach (var method in type.Methods)
                    {
                        if (!method.HasBody) continue;
                        if (!ValidateMethodIL(method, fieldMap, diagnostics))
                            hasError = true;
                    }
                }
                if (hasError) return new ILPostProcessResult(null, diagnostics);

                // Phase 3: Strip InitOnly + generate lazy-getter helper cho mỗi field
                var helperMap = new Dictionary<string, MethodReference>();
                var helperMethods = new HashSet<MethodDefinition>();
                foreach (var kv in fieldMap)
                {
                    kv.Value.Field.IsInitOnly = false;
                    var helper = GenerateLazyGetter(kv.Value, ctx);
                    kv.Value.Field.DeclaringType.Methods.Add(helper);
                    helperMethods.Add(helper);
                    helperMap[kv.Key] = helper;
                }

                // Phase 4: Rewrite ldfld/ldsfld của user → call helper (skip helper bodies)
                foreach (var type in module.GetAllTypes())
                {
                    foreach (var method in type.Methods)
                    {
                        if (!method.HasBody) continue;
                        if (helperMethods.Contains(method)) continue;
                        RewriteAccessesToHelper(method, fieldMap, helperMap);
                    }
                }
                modified = true;
            }

            // Phase 5: Auto add [RequireComponent(typeof(EjectScope))] cho MB implement IEjectable
            foreach (var type in module.GetAllTypes())
            {
                if (TryAddRequireComponentEjectScope(type, ctx))
                    modified = true;
            }

            if (!modified) return null;
            return WriteAssembly(assembly, diagnostics);
        }

        // ---------- Load / Write assembly ----------

        private static AssemblyDefinition LoadAssembly(ICompiledAssembly compiledAssembly, IAssemblyResolver resolver)
        {
            var pe = new MemoryStream(compiledAssembly.InMemoryAssembly.PeData);
            var symbols = compiledAssembly.InMemoryAssembly.PdbData;

            var parameters = new ReaderParameters
            {
                AssemblyResolver = resolver,
                ReadingMode = ReadingMode.Immediate,
                ReadWrite = true,
                ThrowIfSymbolsAreNotMatching = false,
            };

            if (symbols != null && symbols.Length > 0)
            {
                parameters.ReadSymbols = true;
                parameters.SymbolStream = new MemoryStream(symbols);
                parameters.SymbolReaderProvider = new PortablePdbReaderProvider();
            }

            try { return AssemblyDefinition.ReadAssembly(pe, parameters); }
            catch { return null; }
        }

        private static ILPostProcessResult WriteAssembly(AssemblyDefinition assembly, List<DiagnosticMessage> diagnostics)
        {
            var pe = new MemoryStream();
            var pdb = new MemoryStream();
            var writeParams = new WriterParameters
            {
                SymbolWriterProvider = new PortablePdbWriterProvider(),
                SymbolStream = pdb,
                WriteSymbols = true,
            };

            try { assembly.Write(pe, writeParams); }
            catch (Exception ex)
            {
                diagnostics.Add(Error($"[Eject] Failed to write assembly: {ex.Message}"));
                return new ILPostProcessResult(null, diagnostics);
            }

            return new ILPostProcessResult(
                new InMemoryAssembly(pe.ToArray(), pdb.ToArray()),
                diagnostics);
        }

        // ---------- Phase 1: Collect ----------

        private struct InjectFieldInfo
        {
            public FieldDefinition Field;
            public TypeReference KeyType;   // null = default binding
            public object KeyValue;
        }

        private static void CollectInjectFields(TypeDefinition type,
            Dictionary<string, InjectFieldInfo> fieldMap,
            List<DiagnosticMessage> diagnostics, ref bool hasError)
        {
            if (!type.HasFields) return;

            // Static class detection: C# emit như abstract sealed class.
            var isStaticClass = type.IsClass && type.IsAbstract && type.IsSealed;

            foreach (var field in type.Fields)
            {
                if (!field.HasCustomAttributes) continue;

                CustomAttribute injectAttr = null;
                bool hasSerializeField = false;
                foreach (var attr in field.CustomAttributes)
                {
                    var fn = attr.AttributeType.FullName;
                    if (fn == InjectAttrFullName) injectAttr = attr;
                    else if (fn == SerializeFieldFullName) hasSerializeField = true;
                }
                if (injectAttr == null) continue;

                // EJECT013: const field
                if (field.IsLiteral)
                {
                    diagnostics.Add(Error(
                        $"[Eject] EJECT013: Field '{type.FullName}.{field.Name}' is const — cannot be marked [Inject]."));
                    hasError = true;
                    continue;
                }

                // EJECT001: static field trên non-static class
                if (field.IsStatic && !isStaticClass)
                {
                    diagnostics.Add(Error(
                        $"[Eject] EJECT001: Field '{type.FullName}.{field.Name}' is static but '{type.FullName}' is not a static class."));
                    hasError = true;
                    continue;
                }

                // EJECT002: thiếu readonly (initonly) — vẫn enforce ở mức user-facing
                // (rõ ý đồ "field này không reassign trong code"); codegen sẽ strip InitOnly
                // sau ở Phase 3 để helper có thể stfld.
                if (!field.IsInitOnly)
                {
                    diagnostics.Add(Error(
                        $"[Eject] EJECT002: Field '{type.FullName}.{field.Name}' must be declared 'readonly'."));
                    hasError = true;
                    continue;
                }

                // EJECT011: [SerializeField] + [Inject]
                if (hasSerializeField)
                {
                    diagnostics.Add(Error(
                        $"[Eject] EJECT011: Field '{type.FullName}.{field.Name}' cannot combine [SerializeField] with [Inject]."));
                    hasError = true;
                    continue;
                }

                // Parse key (overload Inject(object key = null)).
                // Cecil đại diện boxed object literal qua nested CustomAttributeArgument.
                // Có thể nested nhiều lớp — unwrap đến khi gặp giá trị primitive thật.
                TypeReference keyType = null;
                object keyValue = null;
                if (injectAttr.HasConstructorArguments && injectAttr.ConstructorArguments.Count >= 1)
                {
                    var arg = injectAttr.ConstructorArguments[0];
                    keyType = arg.Type;
                    keyValue = arg.Value;
                    while (keyValue is CustomAttributeArgument inner)
                    {
                        keyType = inner.Type;
                        keyValue = inner.Value;
                    }
                    // Default key = null (no keyed binding)
                    if (keyValue == null) keyType = null;
                }

                var key = $"{type.FullName}::{field.Name}";
                fieldMap[key] = new InjectFieldInfo
                {
                    Field = field,
                    KeyType = keyType,
                    KeyValue = keyValue,
                };
            }
        }

        // ---------- Phase 2: Validate IL ----------

        // Reject user-written stfld/stsfld (assignment) trên field [Inject].
        // Field reads (ldfld/ldsfld) và address-of (ldflda/ldsflda) sẽ bị rewrite ở
        // Phase 4 → cho qua ở đây.
        private static bool ValidateMethodIL(MethodDefinition method,
            Dictionary<string, InjectFieldInfo> fieldMap,
            List<DiagnosticMessage> diagnostics)
        {
            var snapshot = method.Body.Instructions.ToList();
            bool ok = true;

            for (int i = 0; i < snapshot.Count; i++)
            {
                var ins = snapshot[i];
                if (!(ins.Operand is FieldReference fref)) continue;

                // Self-reference trong generic class: Resolve về TypeDefinition để khớp fieldMap key.
                var declTypeDef = fref.DeclaringType.Resolve();
                if (declTypeDef == null) continue;
                var key = $"{declTypeDef.FullName}::{fref.Name}";
                if (!fieldMap.ContainsKey(key)) continue;

                var op = ins.OpCode.Code;

                if (op == Code.Stfld || op == Code.Stsfld)
                {
                    bool isInitializer = IsCtorFieldInitializer(method, snapshot, i);
                    var msg = isInitializer
                        ? $"[Eject] EJECT012: Field '{declTypeDef.FullName}.{fref.Name}' marked [Inject] cannot have initializer."
                        : $"[Eject] EJECT009: Field '{declTypeDef.FullName}.{fref.Name}' marked [Inject] cannot be assigned.";
                    diagnostics.Add(Error(msg));
                    ok = false;
                }
            }

            return ok;
        }

        // Field initializer: stfld nằm TRƯỚC base ctor call trong .ctor body.
        private static bool IsCtorFieldInitializer(MethodDefinition method,
            IList<Instruction> snapshot, int stfldIndex)
        {
            if (!method.IsConstructor || method.IsStatic) return false;
            for (int j = 0; j < snapshot.Count; j++)
            {
                if (j > stfldIndex) return true; // stfld trước base call → initializer
                var ins = snapshot[j];
                if (ins.OpCode == OpCodes.Call && ins.Operand is MethodReference m && m.Name == ".ctor")
                    return false;
            }
            return true;
        }

        // ---------- Phase 3: Generate lazy-getter helper ----------

        // Sinh method `__InjectGet_<fieldName>` trên type chứa field. Body lazy null check + lookup.
        // Accessibility = field accessibility (để derived class call được inherited helper).
        private static MethodDefinition GenerateLazyGetter(InjectFieldInfo info, ImportContext ctx)
        {
            var field = info.Field;
            var fieldType = field.FieldType; // giữ generic param mở của containing type nếu có

            var helperName = "__InjectGet_" + field.Name;
            var attrs = MapFieldAccessibilityToMethod(field) | MethodAttributes.HideBySig;
            if (field.IsStatic) attrs |= MethodAttributes.Static;

            var helper = new MethodDefinition(helperName, attrs, fieldType);
            var processor = helper.Body.GetILProcessor();

            // ldfld/stfld trong generic class cần FieldReference với DeclaringType là
            // GenericInstanceType (Foo`1<!0,!1,!2>) — runtime/JIT yêu cầu field token là
            // MemberRef trên TypeSpec, không phải FieldDef trên TypeDef. Non-generic class
            // dùng FieldDefinition trực tiếp (DeclaringType = TypeDef).
            var fieldRef = MakeSelfFieldReference(field);

            // VALUE type: không lazy-cache được (brtrue không hợp lệ trên struct). Eager —
            // mỗi lần gọi fetch lại từ EjectService + ghi backing field (để ldflda lấy được
            // địa chỉ ô đã populate), rồi return value.
            if (fieldType.IsValueType)
            {
                if (field.IsStatic)
                {
                    // [key?]; call svc; stsfld f; ldsfld f; ret
                    EmitLookupCall(processor, info, ctx);
                    processor.Append(processor.Create(OpCodes.Stsfld, fieldRef));
                    processor.Append(processor.Create(OpCodes.Ldsfld, fieldRef));
                    processor.Append(processor.Create(OpCodes.Ret));
                }
                else
                {
                    // ldarg.0; [key?]; call svc; stfld f; ldarg.0; ldfld f; ret
                    processor.Append(processor.Create(OpCodes.Ldarg_0));
                    EmitLookupCall(processor, info, ctx);
                    processor.Append(processor.Create(OpCodes.Stfld, fieldRef));
                    processor.Append(processor.Create(OpCodes.Ldarg_0));
                    processor.Append(processor.Create(OpCodes.Ldfld, fieldRef));
                    processor.Append(processor.Create(OpCodes.Ret));
                }

                return helper;
            }

            // REFERENCE type: lazy-getter + cache (null-check qua brtrue).
            if (field.IsStatic)
            {
                // ldsfld f; brtrue LOADED; [key?]; call svc; stsfld f; LOADED: ldsfld f; ret
                var loadedTarget = processor.Create(OpCodes.Ldsfld, fieldRef);

                processor.Append(processor.Create(OpCodes.Ldsfld, fieldRef));
                processor.Append(processor.Create(OpCodes.Brtrue_S, loadedTarget));

                EmitLookupCall(processor, info, ctx);
                processor.Append(processor.Create(OpCodes.Stsfld, fieldRef));

                processor.Append(loadedTarget);
                processor.Append(processor.Create(OpCodes.Ret));
            }
            else
            {
                // ldarg.0; ldfld f; brtrue LOADED; ldarg.0; [key?]; call svc; stfld f;
                // LOADED: ldarg.0; ldfld f; ret
                var loadedTarget = processor.Create(OpCodes.Ldarg_0);

                processor.Append(processor.Create(OpCodes.Ldarg_0));
                processor.Append(processor.Create(OpCodes.Ldfld, fieldRef));
                processor.Append(processor.Create(OpCodes.Brtrue_S, loadedTarget));

                processor.Append(processor.Create(OpCodes.Ldarg_0));
                EmitLookupCall(processor, info, ctx);
                processor.Append(processor.Create(OpCodes.Stfld, fieldRef));

                processor.Append(loadedTarget);
                processor.Append(processor.Create(OpCodes.Ldfld, fieldRef));
                processor.Append(processor.Create(OpCodes.Ret));
            }

            return helper;
        }

        // Generic class: tạo FieldReference với DeclaringType = GenericInstanceType<own params>.
        // Non-generic: trả về field gốc (FieldDefinition là FieldReference).
        private static FieldReference MakeSelfFieldReference(FieldDefinition field)
        {
            var declType = field.DeclaringType;
            if (!declType.HasGenericParameters) return field;

            var genericInstance = new GenericInstanceType(declType);
            foreach (var p in declType.GenericParameters)
                genericInstance.GenericArguments.Add(p);
            return new FieldReference(field.Name, field.FieldType, genericInstance);
        }

        // Append IL load EjectService value (with optional key) — phía sau là stfld/stsfld.
        private static void EmitLookupCall(ILProcessor processor, InjectFieldInfo info, ImportContext ctx)
        {
            if (info.KeyType != null)
            {
                EmitKeyLoadAppend(processor, ctx, info.KeyType, info.KeyValue);
                var getKeyed = ctx.GetEjectServiceGetKeyed(info.KeyType, info.Field.FieldType);
                processor.Append(processor.Create(OpCodes.Call, getKeyed));
            }
            else
            {
                var getValue = ctx.GetEjectServiceValueGetter(info.Field.FieldType);
                processor.Append(processor.Create(OpCodes.Call, getValue));
            }
        }

        // Map FieldAttributes accessibility → MethodAttributes accessibility
        private static MethodAttributes MapFieldAccessibilityToMethod(FieldDefinition field)
        {
            if (field.IsPublic) return MethodAttributes.Public;
            if (field.IsFamilyOrAssembly) return MethodAttributes.FamORAssem;       // protected internal
            if (field.IsFamilyAndAssembly) return MethodAttributes.FamANDAssem;     // private protected
            if (field.IsFamily) return MethodAttributes.Family;                     // protected
            if (field.IsAssembly) return MethodAttributes.Assembly;                 // internal
            return MethodAttributes.Private;
        }

        // ---------- Phase 4: Rewrite ldfld/ldsfld → call helper ----------

        private static void RewriteAccessesToHelper(MethodDefinition method,
            Dictionary<string, InjectFieldInfo> fieldMap,
            Dictionary<string, MethodReference> helperMap)
        {
            var body = method.Body;
            var processor = body.GetILProcessor();
            var snapshot = body.Instructions.ToList();

            for (int i = 0; i < snapshot.Count; i++)
            {
                var ins = snapshot[i];
                if (!(ins.Operand is FieldReference fref)) continue;

                // Self-reference trong generic class: fref.DeclaringType là GenericInstanceType
                // (Foo`1<!0,!1,!2>) nhưng helperMap key dùng TypeDefinition.FullName (Foo`1).
                // Resolve về TypeDefinition để khớp.
                var declTypeDef = fref.DeclaringType.Resolve();
                if (declTypeDef == null) continue;
                var key = $"{declTypeDef.FullName}::{fref.Name}";
                if (!helperMap.TryGetValue(key, out var helper)) continue;

                var op = ins.OpCode.Code;
                var isRead = op == Code.Ldfld || op == Code.Ldsfld;
                var isAddr = op == Code.Ldflda || op == Code.Ldsflda;
                if (!isRead && !isAddr) continue;

                // Stack shape: ldfld pops 'this', pushes value; instance call pops 'this', pushes return.
                // ldsfld pushes value; static call pushes return. Tương thích.
                //
                // Generic class: helper call IL phải dùng GenericInstanceType (Foo`1<!0,!1,!2>)
                // làm DeclaringType — runtime/JIT yêu cầu method token trên generic type là TypeSpec,
                // không phải TypeDef. MakeHostInstanceGeneric truyền chính các generic param của class.
                var imported = method.Module.ImportReference(helper);
                if (declTypeDef.HasGenericParameters)
                {
                    var typeArgs = new TypeReference[declTypeDef.GenericParameters.Count];
                    for (var j = 0; j < typeArgs.Length; j++)
                        typeArgs[j] = declTypeDef.GenericParameters[j];
                    imported = imported.MakeHostInstanceGeneric(typeArgs);
                }

                if (isRead)
                {
                    processor.Replace(ins, processor.Create(OpCodes.Call, imported));
                    continue;
                }

                // ldflda/ldsflda: gọi helper (side-effect populate backing field) rồi GIỮ
                // nguyên ldflda để lấy địa chỉ ô đã cache. Instance cần dup 'this' (helper
                // pop nó), static thì không. Return value của helper bị pop bỏ.
                var isStatic = op == Code.Ldsflda;
                if (!isStatic)
                    processor.InsertBefore(ins, processor.Create(OpCodes.Dup));
                processor.InsertBefore(ins, processor.Create(OpCodes.Call, imported));
                processor.InsertBefore(ins, processor.Create(OpCodes.Pop));
            }
        }

        // ---------- Key literal IL ----------

        // Append vào processor (cho Phase 3 helper body).
        private static void EmitKeyLoadAppend(ILProcessor processor, ImportContext ctx, TypeReference keyType, object keyValue)
        {
            // typeof(X) key → ldtoken X ; call System.Type::GetTypeFromHandle(RuntimeTypeHandle)
            if (keyValue is TypeReference typeKey)
            {
                processor.Append(processor.Create(OpCodes.Ldtoken, ctx.Module.ImportReference(typeKey)));
                processor.Append(processor.Create(OpCodes.Call, ctx.GetTypeFromHandle(keyType)));
                return;
            }

            switch (keyValue)
            {
                case string s: processor.Append(processor.Create(OpCodes.Ldstr, s)); return;
                case bool b: processor.Append(processor.Create(b ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0)); return;
                case char c: processor.Append(processor.Create(OpCodes.Ldc_I4, c)); return;
                case sbyte sb: processor.Append(processor.Create(OpCodes.Ldc_I4, (int)sb)); return;
                case byte by: processor.Append(processor.Create(OpCodes.Ldc_I4, (int)by)); return;
                case short sh: processor.Append(processor.Create(OpCodes.Ldc_I4, (int)sh)); return;
                case ushort us: processor.Append(processor.Create(OpCodes.Ldc_I4, (int)us)); return;
                case int i: processor.Append(processor.Create(OpCodes.Ldc_I4, i)); return;
                case uint ui: processor.Append(processor.Create(OpCodes.Ldc_I4, unchecked((int)ui))); return;
                case long l: processor.Append(processor.Create(OpCodes.Ldc_I8, l)); return;
                case ulong ul: processor.Append(processor.Create(OpCodes.Ldc_I8, unchecked((long)ul))); return;
                case float f: processor.Append(processor.Create(OpCodes.Ldc_R4, f)); return;
                case double d: processor.Append(processor.Create(OpCodes.Ldc_R8, d)); return;
            }
            throw new InvalidOperationException(
                $"[Eject] Unsupported key value type for [Inject]: {keyType?.FullName ?? "unknown"} (value: {keyValue})");
        }

        // ---------- Phase 5: RequireComponent injection ----------

        // Trả về true nếu type được modify (thêm attribute mới).
        private static bool TryAddRequireComponentEjectScope(TypeDefinition type, ImportContext ctx)
        {
            if (type.IsInterface) return false;
            if (!type.IsClass) return false;
            if (!type.IsSubclassOf(MonoBehaviourFullName)) return false;
            if (!ImplementsIEjectable(type)) return false;
            if (HasRequireComponentEjectScope(type)) return false;

            // Lấy System.Type ref từ ctor parameter (đã import qua UnityEngine.CoreModule)
            // → tránh ImportReference(typeof(Type)) resolve nhầm sang System.Private.CoreLib
            // (assembly nơi weaver chạy, không tương thích Unity assembly).
            var typeTypeRef = ctx.RequireComponentCtor.Parameters[0].ParameterType;
            var attr = new CustomAttribute(ctx.RequireComponentCtor);
            attr.ConstructorArguments.Add(new CustomAttributeArgument(typeTypeRef, ctx.EjectScopeTypeRef));
            type.CustomAttributes.Add(attr);
            return true;
        }

        // Walk type chain + interface chain để check implement IEjectable.
        private static bool ImplementsIEjectable(TypeDefinition type)
        {
            var current = type;
            while (current != null)
            {
                foreach (var iface in current.Interfaces)
                {
                    if (iface.InterfaceType.FullName == IEjectableFullName) return true;
                }
                if (current.BaseType == null) break;
                current = current.BaseType.Resolve();
            }
            return false;
        }

        private static bool HasRequireComponentEjectScope(TypeDefinition type)
        {
            foreach (var attr in type.CustomAttributes)
            {
                if (attr.AttributeType.FullName != RequireComponentFullName) continue;
                foreach (var arg in attr.ConstructorArguments)
                {
                    if (arg.Value is TypeReference tr && tr.FullName == EjectScopeFullName)
                        return true;
                }
            }
            return false;
        }

        // ---------- Diagnostic helpers ----------

        private static DiagnosticMessage Error(string message) => new()
        {
            DiagnosticType = DiagnosticType.Error,
            MessageData = message,
        };

        // ---------- Import context ----------

        private sealed class ImportContext
        {
            public ModuleDefinition Module { get; private set; }
            public TypeReference EjectScopeTypeRef { get; private set; }
            public MethodReference RequireComponentCtor { get; private set; }

            private MethodDefinition _valueGetter;       // EjectService<T>::get_Value()
            private MethodDefinition _getKeyedMethod;    // EjectService<TKey,TObject>::Get(TKey)

            public static ImportContext Create(ModuleDefinition module, IAssemblyResolver resolver,
                List<DiagnosticMessage> diagnostics)
            {
                var ejectAsm = resolver.Resolve(new AssemblyNameReference(EjectAssemblyName, null));
                if (ejectAsm == null)
                {
                    diagnostics.Add(Error("[Eject] Cannot resolve Electron.Eject assembly."));
                    return null;
                }

                var ejectModule = ejectAsm.MainModule;
                var serviceOpen = ejectModule.GetType(EjectServiceFullName);
                var serviceKeyedOpen = ejectModule.GetType(EjectServiceKeyedFullName);
                var ejectScopeType = ejectModule.GetType(EjectScopeFullName);
                if (serviceOpen == null || serviceKeyedOpen == null || ejectScopeType == null)
                {
                    diagnostics.Add(Error("[Eject] Cannot find EjectService<T> / EjectService<TKey,TObject> / EjectScope."));
                    return null;
                }

                var valueGetter = serviceOpen.Methods.FirstOrDefault(m =>
                    m.Name == "get_Value" && m.Parameters.Count == 0);
                var getKeyed = serviceKeyedOpen.Methods.FirstOrDefault(m =>
                    m.Name == "Get" && m.Parameters.Count == 1);
                if (valueGetter == null || getKeyed == null)
                {
                    diagnostics.Add(Error("[Eject] Cannot find required EjectService get_Value / Get methods."));
                    return null;
                }

                // Resolve UnityEngine.RequireComponent từ UnityEngine.CoreModule.
                var unityCore = resolver.Resolve(new AssemblyNameReference("UnityEngine.CoreModule", null));
                if (unityCore == null)
                {
                    diagnostics.Add(Error("[Eject] Cannot resolve UnityEngine.CoreModule."));
                    return null;
                }

                var requireComponentType = unityCore.MainModule.GetType(RequireComponentFullName);
                if (requireComponentType == null)
                {
                    diagnostics.Add(Error("[Eject] Cannot find UnityEngine.RequireComponent."));
                    return null;
                }

                var requireComponentCtor = requireComponentType.Methods.FirstOrDefault(m =>
                    m.IsConstructor && !m.IsStatic && m.Parameters.Count == 1
                    && m.Parameters[0].ParameterType.FullName == "System.Type");
                if (requireComponentCtor == null)
                {
                    diagnostics.Add(Error("[Eject] Cannot find RequireComponent(Type) constructor."));
                    return null;
                }

                return new ImportContext
                {
                    Module = module,
                    EjectScopeTypeRef = module.ImportReference(ejectScopeType),
                    RequireComponentCtor = module.ImportReference(requireComponentCtor),
                    _valueGetter = valueGetter,
                    _getKeyedMethod = getKeyed,
                };
            }

            public MethodReference GetEjectServiceValueGetter(TypeReference fieldType)
            {
                var imported = Module.ImportReference(_valueGetter);
                return imported.MakeHostInstanceGeneric(Module.ImportReference(fieldType));
            }


            public MethodReference GetEjectServiceGetKeyed(TypeReference keyType, TypeReference fieldType)
            {
                var imported = Module.ImportReference(_getKeyedMethod);
                return imported.MakeHostInstanceGeneric(
                    Module.ImportReference(keyType),
                    Module.ImportReference(fieldType));
            }

            // typeof(X) key: resolve System.Type::GetTypeFromHandle để chuyển RuntimeTypeHandle → Type.
            // systemType là chính TypeReference System.Type của key (lấy từ attribute) nên resolve
            // đúng corlib, tránh typeof(Type) cross-runtime như cảnh báo ở RequireComponent.
            public MethodReference GetTypeFromHandle(TypeReference systemType)
            {
                var method = systemType.Resolve()?.Methods.FirstOrDefault(m =>
                    m.Name == "GetTypeFromHandle" && m.IsStatic && m.Parameters.Count == 1);
                if (method == null)
                    throw new InvalidOperationException(
                        "[Eject] Cannot find System.Type.GetTypeFromHandle for typeof key.");
                return Module.ImportReference(method);
            }
        }
    }
}

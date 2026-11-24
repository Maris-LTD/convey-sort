using System.Collections.Generic;
using Mono.Cecil;
using Mono.Cecil.Rocks;

namespace Electron.Eject.CodeGen
{
    internal static class CecilExtensions
    {
        // Gốc: Cecil có ImportReference(Type) nhưng không hỗ trợ tốt việc tạo
        // MethodReference trên closed generic type khi DefiningType là generic.
        // Helper này "dán" method reference lên closed generic type, giữ nguyên signature.
        //
        // VD: EjectService<T>::get_Value() (open) → EjectService<IFoo>::get_Value() (closed)
        public static MethodReference MakeHostInstanceGeneric(this MethodReference self, params TypeReference[] args)
        {
            var declaringType = self.DeclaringType.MakeGenericInstanceType(args);
            var reference = new MethodReference(self.Name, self.ReturnType, declaringType)
            {
                HasThis = self.HasThis,
                ExplicitThis = self.ExplicitThis,
                CallingConvention = self.CallingConvention,
            };

            foreach (var p in self.Parameters)
                reference.Parameters.Add(new ParameterDefinition(p.Name, p.Attributes, p.ParameterType));

            foreach (var g in self.GenericParameters)
                reference.GenericParameters.Add(new GenericParameter(g.Name, reference));

            return reference;
        }

        // Lấy tất cả type kể cả nested (Cecil's GetTypes() chỉ trả top-level).
        public static IEnumerable<TypeDefinition> GetAllTypes(this ModuleDefinition module)
        {
            var stack = new Stack<TypeDefinition>(module.Types);
            while (stack.Count > 0)
            {
                var t = stack.Pop();
                yield return t;
                foreach (var nested in t.NestedTypes)
                    stack.Push(nested);
            }
        }

        // Check type kế thừa từ baseFullName (bao gồm transitive).
        public static bool IsSubclassOf(this TypeDefinition type, string baseFullName)
        {
            var b = type.BaseType;
            while (b != null)
            {
                if (b.FullName == baseFullName) return true;
                var resolved = b.Resolve();
                if (resolved == null) return false;
                b = resolved.BaseType;
            }
            return false;
        }
    }
}
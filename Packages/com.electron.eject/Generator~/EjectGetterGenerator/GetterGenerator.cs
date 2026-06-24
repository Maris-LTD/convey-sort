using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

namespace Electron.Eject.SourceGenerator
{
    [Generator(LanguageNames.CSharp)]
    public sealed class GetterGenerator : IIncrementalGenerator
    {
        private const string GetterAttrFullName = "Electron.Eject.GetterAttribute";

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            // PROBE: emit marker file luôn để verify Unity load generator OK.
            // Nếu file _EjectGetterGenerator.Probe.g.cs xuất hiện trong build → generator chạy.
            context.RegisterPostInitializationOutput(static pi =>
            {
                pi.AddSource("_EjectGetterGenerator.Probe.g.cs",
                    "// Eject Getter source generator loaded successfully.\n");
            });

            var partialMethods = context.SyntaxProvider
                .CreateSyntaxProvider(
                    predicate: static (node, _) => IsCandidate(node),
                    transform: static (ctx, _) => Extract(ctx))
                .Where(static x => x != null);

            var collected = partialMethods.Collect();

            context.RegisterSourceOutput(collected, static (spc, methods) =>
            {
                if (methods.Length == 0) return;

                var byType = methods.GroupBy(m => m.ContainingTypeQualified);
                foreach (var grp in byType)
                {
                    var src = GenerateForType(grp.ToList());
                    var safeName = grp.Key
                        .Replace('.', '_')
                        .Replace('+', '_')
                        .Replace('<', '_')
                        .Replace('>', '_')
                        .Replace(',', '_');
                    spc.AddSource($"{safeName}.GetterImpl.g.cs", SourceText.From(src, Encoding.UTF8));
                }
            });
        }

        private static bool IsCandidate(SyntaxNode node)
        {
            if (node is not MethodDeclarationSyntax m) return false;
            if (m.AttributeLists.Count == 0) return false;
            foreach (var mod in m.Modifiers)
                if (mod.IsKind(SyntaxKind.PartialKeyword)) return true;
            return false;
        }

        private static GetterInfo Extract(GeneratorSyntaxContext ctx)
        {
            var methodDecl = (MethodDeclarationSyntax)ctx.Node;
            var symbol = ctx.SemanticModel.GetDeclaredSymbol(methodDecl) as IMethodSymbol;
            if (symbol == null) return null;

            bool hasGetter = false;
            foreach (var attr in symbol.GetAttributes())
            {
                if (attr.AttributeClass?.ToDisplayString() == GetterAttrFullName)
                {
                    hasGetter = true;
                    break;
                }
            }
            if (!hasGetter) return null;

            var containing = symbol.ContainingType;
            if (containing == null) return null;

            var ns = (containing.ContainingNamespace == null || containing.ContainingNamespace.IsGlobalNamespace)
                ? null
                : containing.ContainingNamespace.ToDisplayString();

            var typeKind = containing.TypeKind == TypeKind.Struct ? "struct" : "class";
            var access = AccessibilityToString(symbol.DeclaredAccessibility);

            var parameters = new List<ParamInfo>();
            foreach (var p in symbol.Parameters)
            {
                parameters.Add(new ParamInfo(
                    p.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                    p.Name,
                    p.RefKind == RefKind.Out));
            }

            var returnType = symbol.ReturnType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            bool isTryGet = symbol.ReturnType.SpecialType == SpecialType.System_Boolean
                            && parameters.Any(p => p.IsOut);

            return new GetterInfo
            {
                ContainingTypeName = containing.Name,
                ContainingTypeQualified = containing.ToDisplayString(),
                Namespace = ns,
                TypeKind = typeKind,
                MethodName = symbol.Name,
                ReturnType = returnType,
                Parameters = parameters,
                IsTryGet = isTryGet,
                AccessModifier = access,
                IsStatic = symbol.IsStatic,
            };
        }

        private static string AccessibilityToString(Accessibility a)
        {
            switch (a)
            {
                case Accessibility.Public: return "public";
                case Accessibility.Private: return "private";
                case Accessibility.Protected: return "protected";
                case Accessibility.Internal: return "internal";
                case Accessibility.ProtectedAndInternal: return "private protected";
                case Accessibility.ProtectedOrInternal: return "protected internal";
                default: return "private";
            }
        }

        private static string GenerateForType(List<GetterInfo> methods)
        {
            var first = methods[0];
            var sb = new StringBuilder();
            sb.AppendLine("// <auto-generated/>");
            sb.AppendLine("#nullable disable");
            sb.AppendLine();

            string indent = "";
            if (first.Namespace != null)
            {
                sb.Append("namespace ").AppendLine(first.Namespace);
                sb.AppendLine("{");
                indent = "    ";
            }

            sb.Append(indent).Append("partial ").Append(first.TypeKind).Append(' ')
              .AppendLine(first.ContainingTypeName);
            sb.Append(indent).AppendLine("{");

            foreach (var info in methods)
                EmitMethod(sb, info, indent + "    ");

            sb.Append(indent).AppendLine("}");
            if (first.Namespace != null) sb.AppendLine("}");
            return sb.ToString();
        }

        private static void EmitMethod(StringBuilder sb, GetterInfo info, string indent)
        {
            var staticMod = info.IsStatic ? "static " : "";
            var paramList = string.Join(", ", info.Parameters.Select(p =>
                (p.IsOut ? "out " : "") + p.Type + " " + p.Name));

            sb.Append(indent).Append(info.AccessModifier).Append(' ')
              .Append(staticMod).Append("partial ").Append(info.ReturnType).Append(' ')
              .Append(info.MethodName).Append('(').Append(paramList).AppendLine(")");
            sb.Append(indent).AppendLine("{");

            var inner = indent + "    ";
            if (!info.IsTryGet)
            {
                if (info.Parameters.Count == 0)
                {
                    sb.Append(inner).Append("return global::Electron.Eject.EjectService<")
                      .Append(info.ReturnType).AppendLine(">.Value;");
                }
                else
                {
                    var key = info.Parameters[0];
                    sb.Append(inner).Append("return global::Electron.Eject.EjectService<")
                      .Append(key.Type).Append(", ").Append(info.ReturnType).Append(">.Get(")
                      .Append(key.Name).AppendLine(");");
                }
            }
            else
            {
                var outParam = info.Parameters.First(p => p.IsOut);
                var inParams = info.Parameters.Where(p => !p.IsOut).ToList();
                if (inParams.Count == 0)
                {
                    sb.Append(inner).Append(outParam.Name).Append(" = global::Electron.Eject.EjectService<")
                      .Append(outParam.Type).AppendLine(">.Value;");
                }
                else
                {
                    var key = inParams[0];
                    sb.Append(inner).Append(outParam.Name).Append(" = global::Electron.Eject.EjectService<")
                      .Append(key.Type).Append(", ").Append(outParam.Type).Append(">.Get(")
                      .Append(key.Name).AppendLine(");");
                }
                sb.Append(inner).Append("return ").Append(outParam.Name).AppendLine(" != null;");
            }

            sb.Append(indent).AppendLine("}");
            sb.AppendLine();
        }
    }

    internal sealed class GetterInfo
    {
        public string ContainingTypeName;
        public string ContainingTypeQualified;
        public string Namespace;
        public string TypeKind;
        public string MethodName;
        public string ReturnType;
        public List<ParamInfo> Parameters;
        public bool IsTryGet;
        public string AccessModifier;
        public bool IsStatic;
    }

    internal sealed class ParamInfo
    {
        public string Type;
        public string Name;
        public bool IsOut;
        public ParamInfo(string t, string n, bool o) { Type = t; Name = n; IsOut = o; }
    }
}
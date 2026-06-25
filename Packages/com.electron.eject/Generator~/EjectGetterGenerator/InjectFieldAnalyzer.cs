using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Electron.Eject.Analyzer
{
    // Mirror các rule field-level từ EjectILPostProcessor (Phase 1) sang Roslyn để
    // surface trong IDE trước khi weaver chạy. Diagnostic ID khớp 1-1 với weaver.
    //
    // Rule:
    //   EJECT001 — static field [Inject] trên non-static class
    //   EJECT002 — field [Inject] thiếu readonly
    //   EJECT011 — [SerializeField] + [Inject]
    //   EJECT012 — field [Inject] có initializer
    //   EJECT013 — const field [Inject]
    //
    // Các rule IL-level (EJECT009 assign, EJECT010 ldflda) thuộc weaver — analyzer
    // không cover được từ syntax/symbol đơn thuần.
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class InjectFieldAnalyzer : DiagnosticAnalyzer
    {
        private const string InjectAttrFullName = "Electron.Eject.InjectAttribute";
        private const string SerializeFieldFullName = "UnityEngine.SerializeField";
        private const string Category = "Electron.Eject";

        private static readonly DiagnosticDescriptor Eject001 = new DiagnosticDescriptor(
            "EJECT001",
            "Static [Inject] field on non-static class",
            "Field '{0}.{1}' is static but '{0}' is not a static class",
            Category, DiagnosticSeverity.Error, isEnabledByDefault: true,
            description: "[Inject] field can only be static if the declaring type is a static class.");

        private static readonly DiagnosticDescriptor Eject002 = new DiagnosticDescriptor(
            "EJECT002",
            "[Inject] field must be readonly",
            "Field '{0}.{1}' marked [Inject] must be declared 'readonly'",
            Category, DiagnosticSeverity.Error, isEnabledByDefault: true,
            description: "[Inject] enforces single-assignment semantics; weaver rewrites reads to a lazy getter and rejects user-written writes.");

        private static readonly DiagnosticDescriptor Eject011 = new DiagnosticDescriptor(
            "EJECT011",
            "[Inject] cannot combine with [SerializeField]",
            "Field '{0}.{1}' cannot combine [SerializeField] with [Inject]",
            Category, DiagnosticSeverity.Error, isEnabledByDefault: true,
            description: "[Inject] resolves at runtime via EjectService — cannot also be serialized by Unity.");

        private static readonly DiagnosticDescriptor Eject012 = new DiagnosticDescriptor(
            "EJECT012",
            "[Inject] field cannot have initializer",
            "Field '{0}.{1}' marked [Inject] cannot have an initializer",
            Category, DiagnosticSeverity.Error, isEnabledByDefault: true,
            description: "[Inject] field is populated lazily by the weaver-generated getter; user initializer would be overwritten.");

        private static readonly DiagnosticDescriptor Eject013 = new DiagnosticDescriptor(
            "EJECT013",
            "const field cannot be marked [Inject]",
            "Field '{0}.{1}' is const — cannot be marked [Inject]",
            Category, DiagnosticSeverity.Error, isEnabledByDefault: true,
            description: "const fields are compile-time literals; [Inject] requires runtime resolution.");

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
            ImmutableArray.Create(Eject001, Eject002, Eject011, Eject012, Eject013);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSyntaxNodeAction(AnalyzeField, SyntaxKind.FieldDeclaration);
        }

        private static void AnalyzeField(SyntaxNodeAnalysisContext ctx)
        {
            var fieldDecl = (FieldDeclarationSyntax)ctx.Node;
            if (fieldDecl.AttributeLists.Count == 0) return;

            var model = ctx.SemanticModel;

            foreach (var variable in fieldDecl.Declaration.Variables)
            {
                var symbol = model.GetDeclaredSymbol(variable, ctx.CancellationToken) as IFieldSymbol;
                if (symbol == null) continue;

                bool hasInject = false;
                bool hasSerializeField = false;
                foreach (var attr in symbol.GetAttributes())
                {
                    var fn = attr.AttributeClass?.ToDisplayString();
                    if (fn == InjectAttrFullName) hasInject = true;
                    else if (fn == SerializeFieldFullName) hasSerializeField = true;
                }
                if (!hasInject) continue;

                var containing = symbol.ContainingType;
                var typeName = containing.ToDisplayString();
                var fieldName = symbol.Name;
                var fieldLocation = variable.Identifier.GetLocation();

                // EJECT013: const — short-circuit, các rule khác không áp dụng được cho const
                if (symbol.IsConst)
                {
                    ctx.ReportDiagnostic(Diagnostic.Create(Eject013, fieldLocation, typeName, fieldName));
                    continue;
                }

                // EJECT001: static field trên non-static class
                bool isStaticClass = containing.TypeKind == TypeKind.Class && containing.IsStatic;
                if (symbol.IsStatic && !isStaticClass)
                {
                    ctx.ReportDiagnostic(Diagnostic.Create(Eject001, fieldLocation, typeName, fieldName));
                }

                // EJECT002: thiếu readonly
                if (!symbol.IsReadOnly)
                {
                    ctx.ReportDiagnostic(Diagnostic.Create(Eject002, fieldLocation, typeName, fieldName));
                }

                // EJECT011: [SerializeField] + [Inject]
                if (hasSerializeField)
                {
                    ctx.ReportDiagnostic(Diagnostic.Create(Eject011, fieldLocation, typeName, fieldName));
                }

                // EJECT012: có initializer
                if (variable.Initializer != null)
                {
                    ctx.ReportDiagnostic(Diagnostic.Create(
                        Eject012, variable.Initializer.GetLocation(), typeName, fieldName));
                }
            }
        }
    }
}

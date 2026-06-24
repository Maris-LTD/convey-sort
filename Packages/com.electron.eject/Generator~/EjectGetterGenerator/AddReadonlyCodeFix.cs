using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Electron.Eject.Analyzer
{
    // Quick-fix cho EJECT002: thêm modifier 'readonly' vào field declaration.
    // Append vào cuối modifier list — convention C# (access → static → readonly → ...).
    // Khi list rỗng, di chuyển leading trivia của type token sang readonly token để
    // tránh double-space.
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(AddReadonlyCodeFix))]
    [Shared]
    public sealed class AddReadonlyCodeFix : CodeFixProvider
    {
        public override ImmutableArray<string> FixableDiagnosticIds =>
            ImmutableArray.Create("EJECT002");

        public override FixAllProvider GetFixAllProvider() =>
            WellKnownFixAllProviders.BatchFixer;

        public override async Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            var root = await context.Document
                .GetSyntaxRootAsync(context.CancellationToken)
                .ConfigureAwait(false);
            if (root == null) return;

            foreach (var diagnostic in context.Diagnostics)
            {
                var node = root.FindNode(diagnostic.Location.SourceSpan);
                var fieldDecl = node.FirstAncestorOrSelf<FieldDeclarationSyntax>();
                if (fieldDecl == null) continue;

                context.RegisterCodeFix(
                    CodeAction.Create(
                        title: "Add 'readonly' modifier",
                        createChangedDocument: ct => AddReadonlyAsync(context.Document, fieldDecl, ct),
                        equivalenceKey: "EJECT002_AddReadonly"),
                    diagnostic);
            }
        }

        private static async Task<Document> AddReadonlyAsync(
            Document doc, FieldDeclarationSyntax fieldDecl, CancellationToken ct)
        {
            // Idempotent — không add lần 2 nếu đã có (vd 2 diagnostic trên cùng decl).
            foreach (var m in fieldDecl.Modifiers)
                if (m.IsKind(SyntaxKind.ReadOnlyKeyword)) return doc;

            var readonlyToken = SyntaxFactory.Token(SyntaxKind.ReadOnlyKeyword)
                .WithTrailingTrivia(SyntaxFactory.Space);

            FieldDeclarationSyntax newField;
            if (fieldDecl.Modifiers.Count == 0)
            {
                // Empty list — type token nắm leading trivia (space sau ']' của attr).
                // Move trivia đó sang readonly để giữ format gốc, clear leading của type.
                var typeNode = fieldDecl.Declaration.Type;
                readonlyToken = readonlyToken.WithLeadingTrivia(typeNode.GetLeadingTrivia());
                var newDecl = fieldDecl.Declaration.WithType(typeNode.WithoutLeadingTrivia());
                newField = fieldDecl
                    .WithModifiers(SyntaxFactory.TokenList(readonlyToken))
                    .WithDeclaration(newDecl);
            }
            else
            {
                // Có modifier — append readonly vào cuối. Trailing space của modifier cuối
                // vẫn giữ → "private readonly IFoo".
                var newMods = fieldDecl.Modifiers.Add(readonlyToken);
                newField = fieldDecl.WithModifiers(newMods);
            }

            var root = await doc.GetSyntaxRootAsync(ct).ConfigureAwait(false);
            var newRoot = root.ReplaceNode(fieldDecl, newField);
            return doc.WithSyntaxRoot(newRoot);
        }
    }
}

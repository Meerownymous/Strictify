using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports a public type without a doc comment, and passes a test class.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeDocumentationRule() : RuleEnvelope(
    "STRICT1014",
    "A public type carries a doc comment",
    "'{0}' has no doc comment. Say in one sentence what it is and how it behaves.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (type.IsPubliclyVisible() && IsAuthored(type, context.Options) && !type.IsDocumented() && !type.IsTestClass())
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    type.AuthoredLocation(context.Options),
                    type.Name
                )
            );
    }

    /// <summary>Whether an author declared the type by its name.</summary>
    private static bool IsAuthored(INamedTypeSymbol type, AnalyzerOptions options) =>
        // An extension block of C# 14 is a type without a name.
        type.CanBeReferencedByName &&
        type.DeclaringSyntaxReferences
            .Where(part => !part.SyntaxTree.IsGenerated(options))
            // Top-level statements are a part of Program, which the web SDK makes public in a generated file.
            .Any(part =>
                !part.GetSyntax()
                    .IsKind(SyntaxKind.CompilationUnit)
            );
}

using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Testing;

/// <summary>A rule that reports each member of a test class that is no test, whoever can see it.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestClassRule() : RuleEnvelope(
    "STRICT5001",
    "A test class holds only tests",
    "'{0}' is no test. Arrange it within the test that needs it, or give it a class of its own beside the tests.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (type.TypeKind == TypeKind.Class && type.HoldsTests())
            foreach (var member in
                type.GetMembers()
                    .Where(member => !member.IsImplicitlyDeclared && IsDeclaration(member) && !member.IsTest())
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        member.AuthoredLocation(context.Options),
                        member.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)
                    )
                );
    }

    /// <summary>Whether the member is one by itself, which the accessor of a property is not.</summary>
    private static bool IsDeclaration(ISymbol member) =>
        member is not IMethodSymbol method
        || method.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.Ordinary;
}

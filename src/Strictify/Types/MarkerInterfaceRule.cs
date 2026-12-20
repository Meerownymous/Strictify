using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports an interface that declares no method, property or event.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MarkerInterfaceRule() : RuleEnvelope(
    "STRICT1006",
    "An interface declares members",
    "'{0}' declares no member. Give it the methods that its callers use, or remove it.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (type.TypeKind == TypeKind.Interface && !DeclaresBehaviour(type))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    type.AuthoredLocation(context.Options),
                    type.Name
                )
            );
    }

    private static bool DeclaresBehaviour(INamedTypeSymbol type) =>
        type.GetMembers()
            .Any(IsBehaviour);

    /// <summary>Whether the member is a method, property or event that the code declares.</summary>
    private static bool IsBehaviour(ISymbol member) =>
        // A static field brings a constructor that nobody wrote.
        !member.IsImplicitlyDeclared && member is IMethodSymbol or IPropertySymbol or IEventSymbol;
}

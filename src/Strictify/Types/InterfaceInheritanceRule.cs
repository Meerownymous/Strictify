using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports each interface that an interface inherits, the contracts of .NET left out.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceInheritanceRule() : RuleEnvelope(
    "STRICT1004",
    "An interface inherits no interface",
    "'{0}' inherits '{1}'. Declare the members it needs in '{0}' itself.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (type.TypeKind == TypeKind.Interface)
            foreach (var parent in new RoleGivingInterfaces(type.Interfaces))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        type.AuthoredLocation(context.Options),
                        type.Name,
                        parent.Name
                    )
                );
    }
}

using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a class or struct with more than one interface, its base classes in the same project included.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceCountRule() : RuleEnvelope(
    "STRICT1002",
    "A class implements one interface",
    "'{0}' implements {1} interfaces. Split it into one class for each interface, or let one decorate the other.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        var count = new RoleGivingInterfaces(
            ProjectInterfaces(type)
        ).Count();
        if (type.TypeKind is TypeKind.Class or TypeKind.Struct && count > 1)
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    type.AuthoredLocation(context.Options),
                    type.Name,
                    count
                )
            );
    }

    /// <summary>The interfaces that the class and its base classes in the same project declare, each once.</summary>
    private static IEnumerable<INamedTypeSymbol> ProjectInterfaces(INamedTypeSymbol type) =>
        new Lineage(type)
            .TakeWhile(ancestor => SymbolEqualityComparer.Default.Equals(ancestor.ContainingAssembly, type.ContainingAssembly))
            .SelectMany(ancestor => ancestor.Interfaces)
            .Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default);
}

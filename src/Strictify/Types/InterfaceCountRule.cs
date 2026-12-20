using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>Reports a class or struct with more than one interface, its base classes in source included.</summary>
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
        var count = new ChosenInterfaces(
            SourceInterfaces(type)
        ).Count();
        if (type.TypeKind is TypeKind.Class or TypeKind.Struct && count > 1)
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, type.Locations[0], type.Name, count)
            );
    }

    /// <summary>The interfaces that the class and its base classes in source declare, each once.</summary>
    private static IEnumerable<INamedTypeSymbol> SourceInterfaces(INamedTypeSymbol type) =>
        new Lineage(type)
            .TakeWhile(ancestor => ancestor.Locations.Any(location => location.IsInSource))
            .SelectMany(ancestor => ancestor.Interfaces)
            .Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default);
}

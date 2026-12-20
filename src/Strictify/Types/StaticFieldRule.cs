using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>Reports a static field, the one behind a static property included; a const passes.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StaticFieldRule() : RuleEnvelope(
    "STRICT1012",
    "A class has no static field",
    "Every instance shares '{0}'. Hand the instances one object that holds it, or make a value that never changes a const.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        foreach (var member in
            type.GetMembers()
                .OfType<IFieldSymbol>()
                .Where(field => field.IsStatic && !field.IsConst)
                .SelectMany(Written)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    member.AuthoredLocation(context.Options),
                    member.Name
                )
            );
    }

    /// <summary>What an author wrote of the field: the property or the event that it stands behind, else the field.</summary>
    private static IEnumerable<ISymbol> Written(IFieldSymbol field) =>
        new[] { field.AssociatedSymbol, field }
            .OfType<ISymbol>()
            .Take(1);
}

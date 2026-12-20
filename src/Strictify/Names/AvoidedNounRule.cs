using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>
/// A rule that reports a class, an interface or the like whose name ends in Handler, Producer or Factory.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AvoidedNounRule() : RuleEnvelope(
    "STRICT4007",
    "Nothing is named Handler, Producer or Factory",
    "'{0}' ends in '{1}', which leaves open what it is. Name it for that: the noun of its interface, with what sets it apart in front.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        foreach (var noun in
            new[] { "Handler", "Producer", "Factory" }
                .Where(noun => type.Name.EndsWith(noun, StringComparison.Ordinal) && !IsOfEvent(type))
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    type.AuthoredLocation(context.Options),
                    type.Name,
                    noun
                )
            );
    }

    /// <summary>Whether it is the delegate of an event, for which .NET asks for this ending.</summary>
    private static bool IsOfEvent(INamedTypeSymbol type) =>
        type.TypeKind == TypeKind.Delegate && type.Name.EndsWith("EventHandler", StringComparison.Ordinal);
}

using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports a record whose author wrote a method, an operator or a property with a body.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RecordBehaviourRule() : RuleEnvelope(
    "STRICT1009",
    "A record is pure data",
    "'{0}' is a record with behaviour. Move the behaviour into a class with an interface, and leave the record its values.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (
            type.IsRecord &&
            new AuthoredBehaviour(type, context.Options)
                .Any()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    type.AuthoredLocation(context.Options),
                    type.Name
                )
            );
    }
}

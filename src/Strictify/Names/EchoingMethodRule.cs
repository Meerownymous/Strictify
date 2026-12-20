using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>Reports a method that gives back what it is handed and whose name repeats that, the change left out.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EchoingMethodRule() : RuleEnvelope(
    "STRICT4006",
    "A method that gives back what it is handed names the change",
    "'{0}' repeats what its signature says. Name what happens to the argument by a participle, as in moderation.Moderated(posts).",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (IMethodSymbol)symbol.Symbol, descriptor),
        SymbolKind.Method
    )
)
{
    private static void Report(SymbolAnalysisContext context, IMethodSymbol method, DiagnosticDescriptor descriptor)
    {
        var place = method.AuthoredLocation(context.Options);
        if (Echoes(method)
            && !method.IsImposed()
            && !new ListedNames(context.Options, place, "strictify.echoing_methods")
                .Contains(method.Name)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, place, method.Name)
            );
    }

    private static bool Echoes(IMethodSymbol method) =>
        Awaited(method.ReturnType) is var result
        && method.Name == result.BareName()
        && method.Parameters.Any(parameter => SymbolEqualityComparer.Default.Equals(parameter.Type, result));

    /// <summary>What the caller holds once the task is done, the result itself where there is none.</summary>
    private static ITypeSymbol Awaited(ITypeSymbol result) =>
        result is INamedTypeSymbol { Name: "Task" or "ValueTask", Arity: 1 } task
            ? task.TypeArguments[0]
            : result;
}

using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Testing;

/// <summary>A rule that reports a test that asserts more than once.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestAssertionRule() : RuleEnvelope(
    "STRICT5002",
    "A test asserts once",
    "'{0}' asserts {1} times. Split it into one test for each fact, or state the facts as one value and compare that.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(start =>
        start.RegisterSymbolAction(
            symbol => Report(symbol, start.Compilation, descriptor),
            SymbolKind.Method
        )
    )
)
{
    private static void Report(SymbolAnalysisContext context, Compilation compilation, DiagnosticDescriptor descriptor)
    {
        if (context.Symbol.IsTest())
            foreach (var count in
                context.Symbol.DeclaringSyntaxReferences
                    .Select(reference =>
                        new AssertingCalls(
                            compilation,
                            reference.GetSyntax(context.CancellationToken)
                        ).Count()
                    ).Where(count => count > 1)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        context.Symbol.AuthoredLocation(context.Options),
                        context.Symbol.Name,
                        count
                    )
                );
    }
}

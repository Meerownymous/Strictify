using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports every null literal, one in a comparison included.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NullLiteralRule() : RuleEnvelope(
    "STRICT1016",
    "The code holds no null",
    "Answer a missing value with a OneOf in place of 'null'. Where a third-party API needs null, name that API in a comment and wrap the one statement in '#pragma warning disable STRICT1016'.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSyntaxNodeAction(
        literal => Report(literal, descriptor),
        SyntaxKind.NullLiteralExpression
    )
)
{
    private static void Report(SyntaxNodeAnalysisContext context, DiagnosticDescriptor descriptor) =>
        context.ReportDiagnostic(
            Diagnostic.Create(
                descriptor,
                context.Node.GetLocation()
            )
        );
}

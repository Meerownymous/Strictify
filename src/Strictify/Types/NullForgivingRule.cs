using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports every ! that overrules the compiler on a missing value.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NullForgivingRule() : RuleEnvelope(
    "STRICT1024",
    "No ! hides a null",
    "Drop the '!', for it hides a null from the compiler. Check the value where it comes from, and answer a missing one with a OneOf.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSyntaxNodeAction(
        forgiving => Report(forgiving, descriptor),
        SyntaxKind.SuppressNullableWarningExpression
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

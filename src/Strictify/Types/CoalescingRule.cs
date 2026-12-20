using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports every ?? and every ??=.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CoalescingRule() : RuleEnvelope(
    "STRICT1023",
    "No ?? stands in for a missing value",
    "Drop the '{0}', for it hides a null in place of handling it. Answer a missing value with a OneOf where the value comes from.",
    DiagnosticSeverity.Error,
    (context, descriptor) =>
    {
        context.RegisterSyntaxNodeAction(
            expression => Report(expression, "??", descriptor),
            SyntaxKind.CoalesceExpression
        );
        context.RegisterSyntaxNodeAction(
            assignment => Report(assignment, "??=", descriptor),
            SyntaxKind.CoalesceAssignmentExpression
        );
    }
)
{
    private static void Report(SyntaxNodeAnalysisContext context, string sign, DiagnosticDescriptor descriptor) =>
        context.ReportDiagnostic(
            Diagnostic.Create(
                descriptor,
                context.Node.GetLocation(),
                sign
            )
        );
}

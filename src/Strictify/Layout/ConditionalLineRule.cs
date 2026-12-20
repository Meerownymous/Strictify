using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Layout;

/// <summary>
/// Reports a "?" or ":" of a broken conditional unless it begins a line one level deeper, two where the condition is a
/// broken chain.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ConditionalLineRule() : RuleEnvelope(
    "STRICT2003",
    "A broken conditional begins a line with each of its signs",
    "This '{0}' belongs to the conditional starting on line {1}. Begin a line with it, {2} under line {1}.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var conditional in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .OfType<ConditionalExpressionSyntax>()
                .Where(conditional => conditional.SpansLines())
        )
            foreach (var sign in new[] { conditional.QuestionToken, conditional.ColonToken })
                if (!sign.BeginsLine() || !IsBelow(sign, conditional, context.Options))
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            sign.GetLocation(),
                            sign.Text,
                            conditional.GetFirstToken()
                                .LineNumber(),
                            EndsInBrokenChain(conditional, context.Options) ? "two levels" : "one level"
                        )
                    );
    }

    /// <summary>
    /// Whether the sign is as deep as it belongs: a broken chain inside the condition allows two levels, and one that ends
    /// it asks for them.
    /// </summary>
    private static bool IsBelow(SyntaxToken sign, ConditionalExpressionSyntax conditional, AnalyzerOptions options) =>
        HoldsBrokenChain(conditional.Condition) && sign.IsDeeper(conditional.GetFirstToken(), 2, options) ||
        !EndsInBrokenChain(conditional, options) && sign.IsDeeper(conditional.GetFirstToken(), 1, options);

    /// <summary>Whether the condition holds a broken chain and ends at another depth than it begins.</summary>
    private static bool EndsInBrokenChain(ConditionalExpressionSyntax conditional, AnalyzerOptions options) =>
        HoldsBrokenChain(conditional.Condition) &&
        !conditional.Condition
            .GetLastToken()
            .IsDeeper(conditional.GetFirstToken(), 0, options);

    private static bool HoldsBrokenChain(ExpressionSyntax condition) =>
        condition.DescendantNodesAndSelf()
            .OfType<ExpressionSyntax>()
            .Any(end =>
                new ChainLinks(end)
                    .AreBroken()
            );
}

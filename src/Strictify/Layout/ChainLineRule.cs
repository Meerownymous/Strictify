using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Layout;

/// <summary>
/// A rule that reports, in a broken chain, a later call that shares its line, and a "." that is not one level deeper.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ChainLineRule() : RuleEnvelope(
    "STRICT2002",
    "A broken chain takes a line for each further call",
    "This '{0}' belongs to the chain starting on line {1}. Begin a line with it, one level under line {1}.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var chain in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .OfType<ExpressionSyntax>()
                .Select(end => new ChainLinks(end))
                .Where(chain => chain.AreBroken())
        )
            foreach (var (sign, start, isLaterCall) in chain)
                // A sign that drops below a closing line belongs behind it, and ClosingLineRule says so.
                if (
                    sign.BeginsLine()
                        ? !sign.IsBelowClosingLine() && !IsBelow(sign, start, context.Options)
                        : isLaterCall && !sign.FollowsClosingLine()
                )
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            sign.GetLocation(),
                            sign.Text,
                            start.GetFirstToken()
                                .LineNumber()
                        )
                    );
    }

    /// <summary>Whether the sign is one level under the start: at any depth under a string that spans lines.</summary>
    private static bool IsBelow(SyntaxToken sign, ExpressionSyntax start, AnalyzerOptions options) =>
        start is LiteralExpressionSyntax or InterpolatedStringExpressionSyntax && start.SpansLines() ||
        sign.IsDeeper(
            start.GetFirstToken(),
            1,
            options
        );
}

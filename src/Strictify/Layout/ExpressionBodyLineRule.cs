using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Layout;

/// <summary>
/// Reports an expression body whose "=&gt;" begins a line, whose "await" is below its "=&gt;", or whose broken chain or
/// conditional begins behind the "=&gt;".
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ExpressionBodyLineRule() : RuleEnvelope(
    "STRICT2004",
    "A broken expression body begins below its arrow",
    "{0}",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var body in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .OfType<ArrowExpressionClauseSyntax>()
        )
            if (IsDropped(body.ArrowToken))
                Report(context, descriptor, body.ArrowToken, "End the line above with this '=>'.");
            else if (body.Expression is AwaitExpressionSyntax wait && IsDropped(wait.AwaitKeyword))
                Report(context, descriptor, wait.AwaitKeyword, "Put this 'await' behind its '=>'.");
            else if (IsBrokenBehindArrow(body.Expression))
                Report(
                    context,
                    descriptor,
                    Operand(body.Expression)
                        .GetFirstToken(),
                    "This body spans lines. Begin a line with it, under its '=>'."
                );
    }

    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor, SyntaxToken token, string advice) =>
        context.ReportDiagnostic(
            Diagnostic.Create(descriptor, token.GetLocation(), advice)
        );

    /// <summary>Whether the token begins a line that could have been its place at the end of the line above.</summary>
    private static bool IsDropped(SyntaxToken token) =>
        token.BeginsLine() && !token.FollowsDirective();

    /// <summary>Whether the body is a broken chain or conditional that shares its first line with the "=&gt;".</summary>
    private static bool IsBrokenBehindArrow(ExpressionSyntax body) =>
        IsBroken(body) &&
        !Operand(body)
            .BeginsLine();

    private static bool IsBroken(ExpressionSyntax body) =>
        body is ConditionalExpressionSyntax conditional
            ? conditional.SpansLines()
            : new ChainLinks(
                Operand(body)
            ).AreBroken();

    /// <summary>What the body awaits, or the body itself where it awaits nothing.</summary>
    private static ExpressionSyntax Operand(ExpressionSyntax body) =>
        body is AwaitExpressionSyntax wait ? wait.Expression : body;
}

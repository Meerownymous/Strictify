using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Layout;

/// <summary>Reports a "." or "?." that begins a line directly below a closing line.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ClosingLineRule() : RuleEnvelope(
    "STRICT2006",
    "A call follows the closing line before it",
    "The line above ends with closing signs alone. Put this '{0}' behind their '{1}'.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var sign in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantTokens()
                .Where(IsDropped)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    sign.GetLocation(),
                    sign.Text,
                    sign.GetPreviousToken().Text
                )
            );
    }

    /// <summary>Whether the token leads to a member from the line right under a closing line.</summary>
    private static bool IsDropped(SyntaxToken token) =>
        (token.IsKind(SyntaxKind.DotToken) || token.Parent is ConditionalAccessExpressionSyntax) &&
        token.FollowsClosingLine() &&
        token.LineNumber() ==
        token.GetPreviousToken()
            .LineNumber() + 1;
}

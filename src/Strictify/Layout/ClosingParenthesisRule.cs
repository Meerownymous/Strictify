using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Layout;

/// <summary>
/// A rule that reports a ")" of a pair that spans lines, unless it begins its line at the indentation of the line of
/// its "(".
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ClosingParenthesisRule() : RuleEnvelope(
    "STRICT2001",
    "A closing parenthesis is level with its opening line",
    "This ')' closes a pair opened on line {0}. Begin a line with it, at the indentation of line {0}.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var signs in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .Select(node =>
                    node.ChildTokens()
                        .Where(IsParenthesis)
                        .ToList()
                ).Where(signs => signs.Count == 2)
        )
            if (!IsLevel(signs[0], signs[1], context.Options))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        signs[1].GetLocation(),
                        signs[0].LineNumber()
                    )
                );
    }

    private static bool IsParenthesis(SyntaxToken token) =>
        (token.IsKind(SyntaxKind.OpenParenToken) || token.IsKind(SyntaxKind.CloseParenToken)) && !token.IsMissing;

    /// <summary>Whether the pair is on one line, or its ")" begins a line indented as the line of its "(".</summary>
    private static bool IsLevel(SyntaxToken openingSign, SyntaxToken closingSign, AnalyzerOptions options) =>
        openingSign.LineNumber() == closingSign.LineNumber() ||
        closingSign.BeginsClosingLine() && closingSign.IsDeeper(openingSign, 0, options);
}

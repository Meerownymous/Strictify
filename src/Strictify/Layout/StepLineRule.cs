using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Layout;

/// <summary>A rule that reports a step that shares its line with another one.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StepLineRule() : RuleEnvelope(
    "STRICT2005",
    "A line holds one step",
    "A step shares this line with another one. Begin a new line with '{0}'.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxTreeAction(file => Report(file, descriptor))
)
{
    private static void Report(SyntaxTreeAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var token in
            new CrowdedTokens(
                context.Tree.GetRoot(context.CancellationToken)
            )
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    token.GetLocation(),
                    FirstLine(token.Text)
                )
            );
    }

    /// <summary>The text up to its first line break.</summary>
    private static string FirstLine(string text) =>
        text.Split('\r', '\n')
            .First();
}

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>A rule that reports a type test, a pattern that names a type, and a call of GetType.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeTestRule() : RuleEnvelope(
    "STRICT1022",
    "No object is asked for its type",
    "Let the object answer for itself, through a method of its interface, in place of asking for its type. Where it is one of several outcomes, answer a OneOf with Match.",
    DiagnosticSeverity.Error,
    (context, descriptor) =>
    {
        context.RegisterOperationAction(
            test => Report(test, descriptor),
            OperationKind.IsType,
            OperationKind.TypePattern
        );
        context.RegisterOperationAction(
            pattern => ReportDeclaration(pattern, (IDeclarationPatternOperation)pattern.Operation, descriptor),
            OperationKind.DeclarationPattern
        );
        context.RegisterOperationAction(
            call => ReportGetType(call, ((IInvocationOperation)call.Operation).TargetMethod, descriptor),
            OperationKind.Invocation
        );
        context.RegisterSyntaxNodeAction(
            pattern => ReportRecursivePattern(pattern, (RecursivePatternSyntax)pattern.Node, descriptor),
            SyntaxKind.RecursivePattern
        );
    }
)
{
    private static void Report(OperationAnalysisContext context, DiagnosticDescriptor descriptor) =>
        context.ReportDiagnostic(
            Diagnostic.Create(
                descriptor,
                context.Operation.Syntax.GetLocation()
            )
        );

    private static void ReportDeclaration(
        OperationAnalysisContext context,
        IDeclarationPatternOperation pattern,
        DiagnosticDescriptor descriptor
    )
    {
        // A var pattern takes every value, null included, and asks for no type.
        if (!pattern.MatchesNull)
            Report(context, descriptor);
    }

    private static void ReportGetType(OperationAnalysisContext context, IMethodSymbol method, DiagnosticDescriptor descriptor)
    {
        // An exception hides the method of object with one of its own.
        if (method.Name == "GetType" &&
            method.ContainingType.ToDisplayString() is "object" or "System.Exception" or "System.Type"
        )
            Report(context, descriptor);
    }

    private static void ReportRecursivePattern(SyntaxNodeAnalysisContext context, RecursivePatternSyntax pattern, DiagnosticDescriptor descriptor)
    {
        if (pattern.Type is { })
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    pattern.GetLocation()
                )
            );
    }
}

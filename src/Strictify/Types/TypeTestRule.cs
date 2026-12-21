using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a type test, a pattern that names a type, and a call of GetType, the value of a OneOf aside.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeTestRule() : RuleEnvelope(
    "STRICT1022",
    "No object is asked for its type",
    "Let the object answer for itself, through a method of its interface, in place of asking for its type. Where it is one of several outcomes, answer a OneOf with Match.",
    DiagnosticSeverity.Error,
    (context, descriptor) =>
    {
        context.RegisterOperationAction(
            test => ReportTest(test, descriptor),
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
        context.RegisterOperationAction(
            pattern => ReportRecursivePattern(pattern, (RecursivePatternSyntax)pattern.Operation.Syntax, descriptor),
            OperationKind.RecursivePattern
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

    private static void ReportTest(OperationAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (!AsksForACase(context.Operation))
            Report(context, descriptor);
    }

    private static void ReportDeclaration(
        OperationAnalysisContext context,
        IDeclarationPatternOperation pattern,
        DiagnosticDescriptor descriptor
    )
    {
        // A var pattern takes every value, null included, and asks for no type.
        if (!pattern.MatchesNull && !AsksForACase(pattern))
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

    private static void ReportRecursivePattern(
        OperationAnalysisContext context,
        RecursivePatternSyntax pattern,
        DiagnosticDescriptor descriptor
    )
    {
        if (pattern.Type is { } && !AsksForACase(context.Operation))
            Report(context, descriptor);
    }

    /// <summary>Whether the test asks which case the value of a OneOf holds.</summary>
    private static bool AsksForACase(IOperation test) =>
        // The type of a OneOf names every case, so no class comes next unseen.
        test switch
        {
            IIsTypeOperation check => ReadsACase(check.ValueOperand),
            { Parent: IPropertySubpatternOperation property } => ReadsACase(property.Member),
            { Parent: IIsPatternOperation check } => ReadsACase(check.Value),
            { Parent: ISwitchExpressionArmOperation { Parent: ISwitchExpressionOperation choice } } => ReadsACase(choice.Value),
            { Parent: IPatternCaseClauseOperation { Parent: ISwitchCaseOperation { Parent: ISwitchOperation choice } } } =>
                ReadsACase(choice.Value),
            // A case may stand in an or, an and or a not.
            { Parent: (INegatedPatternOperation or IBinaryPatternOperation) and { } combined } => AsksForACase(combined),
            _ => false
        };

    /// <summary>Whether the operation reads the value of a OneOf.</summary>
    private static bool ReadsACase(IOperation read) =>
        read is IPropertyReferenceOperation { Property.Name: "Value" } value && value.Property.ContainingType.IsUnion();
}

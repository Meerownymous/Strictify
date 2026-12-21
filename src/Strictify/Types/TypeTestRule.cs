using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a type test, a pattern that names a type, and a call of GetType, the cases of a OneOf aside.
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
            test => ReportTest(test, ((IIsTypeOperation)test.Operation).TypeOperand, descriptor),
            OperationKind.IsType
        );
        context.RegisterOperationAction(
            pattern => ReportTest(pattern, ((IPatternOperation)pattern.Operation).NarrowedType, descriptor),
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
            pattern => ReportRecursivePattern(pattern, ((IPatternOperation)pattern.Operation).NarrowedType, descriptor),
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

    private static void ReportTest(OperationAnalysisContext context, ITypeSymbol tested, DiagnosticDescriptor descriptor)
    {
        if (!AsksForACase(context.Operation, tested))
            Report(context, descriptor);
    }

    private static void ReportDeclaration(
        OperationAnalysisContext context,
        IDeclarationPatternOperation pattern,
        DiagnosticDescriptor descriptor
    )
    {
        // A var pattern takes every value, null included, and asks for no type.
        if (!pattern.MatchesNull && !AsksForACase(pattern, pattern.NarrowedType))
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

    private static void ReportRecursivePattern(OperationAnalysisContext context, ITypeSymbol tested, DiagnosticDescriptor descriptor)
    {
        // Roslyn makes a pattern without syntax of its own for each step of { Post.Title: 0 }, and it names no type.
        if (context.Operation.Syntax is RecursivePatternSyntax { Type: { } } && !AsksForACase(context.Operation, tested))
            Report(context, descriptor);
    }

    /// <summary>Whether the test asks if the value of a OneOf holds the given case.</summary>
    private static bool AsksForACase(IOperation test, ITypeSymbol tested) =>
        test switch
        {
            IIsTypeOperation check => ReadsTheCase(check.ValueOperand, tested),
            { Parent: IPropertySubpatternOperation property } => ReadsTheCase(property.Member, tested),
            { Parent: IIsPatternOperation check } => ReadsTheCase(check.Value, tested),
            { Parent: ISwitchExpressionArmOperation { Parent: ISwitchExpressionOperation choice } } =>
                ReadsTheCase(choice.Value, tested),
            { Parent: IPatternCaseClauseOperation { Parent: ISwitchCaseOperation { Parent: ISwitchOperation choice } } } =>
                ReadsTheCase(choice.Value, tested),
            // A case may stand in an or, an and or a not.
            { Parent: (INegatedPatternOperation or IBinaryPatternOperation) and { } combined } =>
                AsksForACase(combined, tested),
            _ => false
        };

    /// <summary>Whether the operation reads the value of a OneOf that names the given case.</summary>
    private static bool ReadsTheCase(IOperation read, ITypeSymbol tested) =>
        read is IPropertyReferenceOperation { Property.Name: "Value" } value &&
        value.Property.ContainingType.IsUnion() &&
        // The type of a OneOf names every case, so no class comes next unseen. A class of a case may come next, as
        // anywhere.
        value.Property.ContainingType.TypeArguments
            .Contains(tested, SymbolEqualityComparer.Default);
}

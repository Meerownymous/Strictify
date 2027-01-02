using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Generic;
using System.Linq;

namespace Snippers.Types;

/// <summary>
/// Rule that reports code that asks an object for its class, except for the cases of a OneOf.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ClassQuestionRule() : RuleEnvelope(
    "SNIP1022_ClassQuestion",
    "No object is asked for its type",
    "Let the object answer for itself, through a method of its interface, in place of asking for its type. Where it is one of several outcomes, let each have its own case, as the Match of a OneOf does.",
    DiagnosticSeverity.Error,
    new JoinedInspection(
        new OperationInspection<IIsTypeOperation>(
            (test, operation, descriptor) => ReportTest(test, operation.TypeOperand, descriptor),
            OperationKind.IsType
        ),
        new OperationInspection<IPatternOperation>(
            (pattern, operation, descriptor) => ReportTest(pattern, operation.NarrowedType, descriptor),
            OperationKind.TypePattern
        ),
        new OperationInspection<IDeclarationPatternOperation>(
            ReportDeclaration,
            OperationKind.DeclarationPattern
        ),
        new OperationInspection<IInvocationOperation>(
            ReportCall,
            OperationKind.Invocation
        ),
        new OperationInspection<IPatternOperation>(
            (pattern, operation, descriptor) => ReportRecursivePattern(pattern, operation.NarrowedType, descriptor),
            OperationKind.RecursivePattern
        )
    )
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
        if (!AsksForCase(context.Operation, tested) && !AsksForeignApi(context, tested))
            Report(context, descriptor);
    }

    private static void ReportDeclaration(
        OperationAnalysisContext context,
        IDeclarationPatternOperation pattern,
        DiagnosticDescriptor descriptor
    )
    {
        if (!pattern.MatchesNull && !AsksForCase(pattern, pattern.NarrowedType) && !AsksForeignApi(context, pattern.NarrowedType))
            Report(context, descriptor);
    }

    private static void ReportCall(OperationAnalysisContext context, IInvocationOperation call, DiagnosticDescriptor descriptor)
    {
        if (AsksForClass(call) && !AsksException(call) ||
        new IsLoneObjectFilter(call, context.Compilation, context.Options)
            .Holds()
        )
            Report(context, descriptor);
    }

    private static bool AsksForClass(IInvocationOperation call) =>
        call.TargetMethod.Name == "GetType" &&
        call.TargetMethod.ContainingType.ToDisplayString() is "object" or "System.Exception" or "System.Type";

    private static bool AsksException(IInvocationOperation call) =>
        call.Instance is { Type: { } declared } &&
        new IsException(declared)
            .Holds();

    private static void ReportRecursivePattern(OperationAnalysisContext context, ITypeSymbol tested, DiagnosticDescriptor descriptor)
    {
        if (context.Operation.Syntax is RecursivePatternSyntax { Type: { } })
            ReportTest(context, tested, descriptor);
    }

    private static bool AsksForeignApi(OperationAnalysisContext context, ITypeSymbol tested) =>
        AskedSymbols(context.Operation)
            .Any(declared =>
                new IsForeignQuestion(declared, tested, context.Compilation, context.Options)
                    .Holds()
            );

    private static IEnumerable<ITypeSymbol> AskedSymbols(IOperation test) =>
        test switch
        {
            IIsTypeOperation { ValueOperand.Type: { } declared } => [declared],
            IPatternOperation pattern => [pattern.InputType],
            _ => []
        };

    private static bool AsksForCase(IOperation test, ITypeSymbol tested) =>
        test is IIsTypeOperation check
            ? ReadsCase(check.ValueOperand, tested)
            : new MatchedValues(test)
                .Any(value => ReadsCase(value, tested));

    private static bool ReadsCase(IOperation read, ITypeSymbol tested) =>
        read is IPropertyReferenceOperation { Property.Name: "Value" } value &&
        new IsUnion(value.Property.ContainingType)
            .Holds() &&
        value.Property.ContainingType.TypeArguments
            .Contains(tested, SymbolEqualityComparer.Default);
}

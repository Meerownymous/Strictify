using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>A rule that reports a cast and an as on an object, and passes the conversion of a value.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CastRule() : RuleEnvelope(
    "STRICT1021",
    "No object is cast",
    "Drop the cast to '{0}', for it leaves the type to the run. Let the value arrive as the type it needs, or name the type argument at the call.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterOperationAction(
        conversion => Report(conversion, (IConversionOperation)conversion.Operation, descriptor),
        OperationKind.Conversion
    )
)
{
    private static void Report(OperationAnalysisContext context, IConversionOperation conversion, DiagnosticDescriptor descriptor)
    {
        if (!conversion.IsImplicit && conversion.Type is { } type && (conversion.IsTryCast || IsOfAnObject(conversion)))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    conversion.Syntax.GetLocation(),
                    type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)
                )
            );
    }

    /// <summary>Whether the object stays as it is under another type, where a conversion would make a new value.</summary>
    private static bool IsOfAnObject(IConversionOperation conversion) =>
        // A null literal has no type of its own, and the cast gives it one.
        conversion.Operand.Type is { } &&
        conversion.GetConversion() is { IsReference: true } or { IsUnboxing: true };
}

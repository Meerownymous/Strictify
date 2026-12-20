using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>A rule that reports a call that invokes, reads, assigns or instantiates through reflection.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ReflectionRule() : RuleEnvelope(
    "STRICT1018",
    "Reflection reads types only",
    "'{0}.{1}' acts through reflection, where the compiler checks nothing. Call the member or the constructor itself, through an interface where the type varies.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterOperationAction(
        call => Report(call, ((IInvocationOperation)call.Operation).TargetMethod, descriptor),
        OperationKind.Invocation
    )
)
{
    private static void Report(OperationAnalysisContext context, IMethodSymbol method, DiagnosticDescriptor descriptor)
    {
        if (ActsOnAnInstance(method))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    context.Operation.Syntax.GetLocation(),
                    method.ContainingType.Name,
                    method.Name
                )
            );
    }

    /// <summary>Whether the method goes beyond the shape of a type.</summary>
    private static bool ActsOnAnInstance(IMethodSymbol method) =>
        // The rest of reflection reads the shape of a type.
        method.ContainingType.ToDisplayString() switch
        {
            "System.Reflection.MethodBase" => method.Name is "Invoke",
            "System.Reflection.ConstructorInfo" => method.Name is "Invoke",
            "System.Reflection.MethodInfo" => method.Name is "CreateDelegate" or "MakeGenericMethod",
            "System.Reflection.PropertyInfo" => method.Name is "GetValue" or "SetValue",
            "System.Reflection.FieldInfo" => method.Name is "GetValue" or "SetValue",
            "System.Reflection.Assembly" => method.Name is "CreateInstance",
            "System.Type" => method.Name is "InvokeMember",
            "System.Activator" => method.Name is "CreateInstance",
            "System.Delegate" => method.Name is "DynamicInvoke" or "CreateDelegate",
            _ => false
        };
}

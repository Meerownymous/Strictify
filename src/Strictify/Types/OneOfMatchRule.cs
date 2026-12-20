using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Strictify.Types;

/// <summary>A rule that reports a read of a OneOf through its IsT, AsT or TryPickT members.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class OneOfMatchRule() : RuleEnvelope(
    "STRICT1017",
    "A OneOf is answered with Match",
    "'{0}' reads a OneOf by position and skips its other cases. Answer it with Match, one case for each outcome.",
    DiagnosticSeverity.Error,
    (context, descriptor) =>
    {
        context.RegisterOperationAction(
            read => Report(read, ((IPropertyReferenceOperation)read.Operation).Property, descriptor),
            OperationKind.PropertyReference
        );
        context.RegisterOperationAction(
            call => Report(call, ((IInvocationOperation)call.Operation).TargetMethod, descriptor),
            OperationKind.Invocation
        );
    }
)
{
    private static void Report(OperationAnalysisContext context, ISymbol member, DiagnosticDescriptor descriptor)
    {
        if (IsPositional(member.Name) && IsUnion(member.ContainingType))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    context.Operation.Syntax.GetLocation(),
                    member.Name
                )
            );
    }

    /// <summary>Whether the name is one of the three with the number of a case behind it.</summary>
    private static bool IsPositional(string name) =>
        new[] { "IsT", "AsT", "TryPickT" }
            .Any(access =>
                name.StartsWith(access, StringComparison.Ordinal)
                && name.Length > access.Length
                && name.Skip(access.Length)
                    .All(char.IsDigit)
            );

    /// <summary>Whether the type is one of the two unions of the package OneOf.</summary>
    private static bool IsUnion(INamedTypeSymbol type) =>
        type.Name is "OneOf" or "OneOfBase" && type.ContainingNamespace.ToDisplayString() == "OneOf";
}

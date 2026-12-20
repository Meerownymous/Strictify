using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>Reports a public interface member and a public extension method without a doc comment.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MemberDocumentationRule() : RuleEnvelope(
    "STRICT1015",
    "An interface member and an extension method carry a doc comment",
    "'{0}.{1}' has no doc comment. Say in one sentence what it answers or does, and name the exception it throws.",
    DiagnosticSeverity.Error,
    (context, descriptor) =>
    {
        context.RegisterSymbolAction(
            symbol => ReportMethod(symbol, (IMethodSymbol)symbol.Symbol, descriptor),
            SymbolKind.Method
        );
        context.RegisterSymbolAction(
            symbol => ReportInterfaceMember(symbol, descriptor),
            SymbolKind.Property,
            SymbolKind.Event
        );
    }
)
{
    private static void ReportMethod(SymbolAnalysisContext context, IMethodSymbol method, DiagnosticDescriptor descriptor)
    {
        if (method.MethodKind == MethodKind.Ordinary &&
            (IsOfAnInterface(method) || method.IsExtensionMethod) &&
            !IsPartialBody(method) &&
            !HasDocumentedBody(method)
        )
            Report(context, descriptor);
    }

    private static void ReportInterfaceMember(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (IsOfAnInterface(context.Symbol))
            Report(context, descriptor);
    }

    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (context.Symbol.IsPubliclyVisible() && !context.Symbol.IsImplicitlyDeclared && !context.Symbol.IsDocumented())
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    context.Symbol.AuthoredLocation(context.Options),
                    context.Symbol.ContainingType.Name,
                    context.Symbol.Name
                )
            );
    }

    private static bool IsOfAnInterface(ISymbol member) => member.ContainingType.TypeKind == TypeKind.Interface;

    /// <summary>Whether it is the body of a partial method, whose declaration stands for both.</summary>
    private static bool IsPartialBody(IMethodSymbol method) =>
        method.PartialDefinitionPart is { };

    /// <summary>Whether it is the declaration of a partial method whose body has a doc comment.</summary>
    private static bool HasDocumentedBody(IMethodSymbol method) =>
        method.PartialImplementationPart is { } body && body.IsDocumented();
}

using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>Reports a function that makes one thing of another and whose name leaves out either.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FunctionNameRule() : RuleEnvelope(
    "STRICT4005",
    "A function is named for what it makes of what",
    "'{0}' makes one thing of another. Name both, such as 'ordersAsInvoices' for a Func<IOrders, IInvoices>.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, descriptor),
        SymbolKind.Parameter,
        SymbolKind.Field
    )
)
{
    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (!context.Symbol.IsImplicitlyDeclared
            && !Regex.IsMatch(context.Symbol.Name, @"[\p{Ll}\d]As\p{Lu}")
            && MakesOneOfAnother(Declared(context.Symbol))
            && !context.Symbol.IsImposed()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    context.Symbol.AuthoredLocation(context.Options),
                    context.Symbol.Name
                )
            );
    }

    /// <summary>What the parameter or the field is declared as.</summary>
    private static ITypeSymbol? Declared(ISymbol symbol) =>
        symbol switch
        {
            IParameterSymbol parameter => parameter.Type,
            IFieldSymbol field => field.Type,
            _ => null
        };

    private static bool MakesOneOfAnother(ITypeSymbol? symbol) =>
        symbol is INamedTypeSymbol { Name: "Func", Arity: 2 } function
        && function.ContainingNamespace.ToDisplayString() == "System"
        && IsThing(Awaited(function.TypeArguments[1]));

    /// <summary>Whether a name can tell what is made: a fact, a mere deed and what the caller picks have none.</summary>
    private static bool IsThing(ITypeSymbol made) =>
        made is not ITypeParameterSymbol
        && made.SpecialType != SpecialType.System_Boolean
        && !IsTask(made);

    /// <summary>What the caller holds once the task is done, the result itself where there is none.</summary>
    private static ITypeSymbol Awaited(ITypeSymbol result) =>
        result is INamedTypeSymbol { Arity: 1 } task && IsTask(task)
            ? task.TypeArguments[0]
            : result;

    private static bool IsTask(ITypeSymbol result) =>
        result.Name is "Task" or "ValueTask"
        && result.ContainingNamespace?.ToDisplayString() == "System.Threading.Tasks";
}

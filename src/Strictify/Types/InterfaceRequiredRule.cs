using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a class or struct without an interface that names its role, apart from a record of values, a
/// test class and an analyzer.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceRequiredRule() : RuleEnvelope(
    "STRICT1003",
    "A class implements an interface",
    "'{0}' implements no interface that names its role. Give it one that its callers know it by, or make it a record of values alone.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (CanTakeARole(type) && !HasARole(type) && !CarriesOnlyValues(type, context.Options) && !type.IsTestClass())
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    type.AuthoredLocation(context.Options),
                    type.Name
                )
            );
    }

    /// <summary>Whether the language leaves the class or struct the choice of an interface.</summary>
    private static bool CanTakeARole(INamedTypeSymbol type) =>
        type.TypeKind is TypeKind.Class or TypeKind.Struct &&
        !type.IsStatic && !type.IsImplicitlyDeclared &&
        // A ref struct implements no interface before C# 13.
        !type.IsRefLikeType && !type.IsAttribute() && !type.HoldsEntryPoint() && !IsAnalyzer(type);

    /// <summary>
    /// Whether the compiler loads the class as an analyzer or a suppressor, which it knows by the base class alone.
    /// </summary>
    private static bool IsAnalyzer(INamedTypeSymbol type) =>
        new Lineage(type)
            .Any(ancestor => ancestor.ToDisplayString() == "Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer");

    private static bool HasARole(INamedTypeSymbol type) =>
        new RoleGivingInterfaces(type.AllInterfaces)
            .Any();

    private static bool CarriesOnlyValues(INamedTypeSymbol type, AnalyzerOptions options) =>
        type.IsRecord && !new AuthoredBehaviour(type, options)
            .Any();
}

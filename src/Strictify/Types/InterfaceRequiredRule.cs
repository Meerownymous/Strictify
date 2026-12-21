using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a class or struct without an interface that names its role, apart from a record of values, a
/// test class, a disposable and a class that .NET or Roslyn knows by its base class.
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
        !type.IsRefLikeType && !type.IsAttribute() && !type.HoldsEntryPoint() && !IsAnalyzer(type) && !ExtendsDotNet(type);

    /// <summary>
    /// Whether the compiler loads the class as an analyzer or a suppressor, which it knows by the base class alone.
    /// </summary>
    private static bool IsAnalyzer(INamedTypeSymbol type) =>
        new Lineage(type)
            .Any(ancestor => ancestor.ToDisplayString() == "Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer");

    /// <summary>
    /// Whether a base class of the class is an abstract class of .NET itself, which knows the class by that base class.
    /// </summary>
    private static bool ExtendsDotNet(INamedTypeSymbol type) =>
        // A struct derives from the abstract ValueType, and a struct is held to the rule.
        type.TypeKind == TypeKind.Class &&
        new Lineage(type)
            .Skip(1)
            .Any(ancestor => ancestor.IsAbstract && IsOfDotNet(ancestor.ContainingAssembly));

    /// <summary>Whether Microsoft signed the assembly with a key of the libraries of .NET.</summary>
    private static bool IsOfDotNet(IAssemblySymbol assembly) =>
        // The keys of the runtime's libraries, of netstandard and of .NET Framework. A project of the code holds none,
        // whatever its namespaces.
        string.Concat(
            assembly.Identity.PublicKeyToken
                .Select(part => part.ToString("x2"))
        ) is "b03f5f7f11d50a3a" or "7cec85d7bea7798e" or "cc7b13ffcd2ddd51" or "b77a5c561934e089";

    private static bool HasARole(INamedTypeSymbol type) =>
        new RoleGivingInterfaces(type.AllInterfaces)
            .Any() || IsDisposableAlone(type);

    /// <summary>Whether IDisposable and IAsyncDisposable are the only interfaces of the class.</summary>
    private static bool IsDisposableAlone(INamedTypeSymbol type) =>
        // The class stands for a stretch of code that a using ends.
        type.AllInterfaces.Any() &&
        type.AllInterfaces.All(contract => contract.ToDisplayString() is "System.IDisposable" or "System.IAsyncDisposable");

    private static bool CarriesOnlyValues(INamedTypeSymbol type, AnalyzerOptions options) =>
        type.IsRecord && !new AuthoredBehaviour(type, options)
            .Any();
}

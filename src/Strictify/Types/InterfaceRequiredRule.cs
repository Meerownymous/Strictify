using System.Collections.Generic;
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
    "'{0}' implements no interface that names its role. Take one that stands and tells it apart, such as IEnumerable<T> for a list of things. Else a new one names a concept with room for two more forms, and an envelope is no such form.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (CanTakeARole(type) &&
            !HasARole(type, context.Compilation, context.Options) &&
            !CarriesOnlyValues(type, context.Options) &&
            !type.IsTestClass()
        )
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
    /// Whether the class derives from an abstract class of .NET itself, through abstract classes alone, which .NET
    /// knows the class by.
    /// </summary>
    private static bool ExtendsDotNet(INamedTypeSymbol type) =>
        // A struct derives from the abstract ValueType, and a struct is held to the rule.
        type.TypeKind == TypeKind.Class &&
        new Lineage(type)
            .Skip(1)
            // A concrete class does its work by itself, so a class below it adds a role of its own.
            .TakeWhile(ancestor => ancestor.IsAbstract)
            .Any(ancestor => new IsDotNetSigned(ancestor.ContainingAssembly).Holds());

    private static bool HasARole(INamedTypeSymbol type, Compilation compilation, AnalyzerOptions options) =>
        new RoleGivingInterfaces(type.AllInterfaces)
            .Any() || IsDisposableAlone(type, compilation, options);

    /// <summary>
    /// Whether IDisposable and IAsyncDisposable are the only interfaces that the class or a base class of the code
    /// declares.
    /// </summary>
    private static bool IsDisposableAlone(INamedTypeSymbol type, Compilation compilation, AnalyzerOptions options) =>
        // The class stands for a stretch of code that a using ends. A base class of a library, such as the Hub of
        // SignalR, brings IDisposable beside the role that its framework knows the class by.
        OwnInterfaces(type, compilation, options)
            .Any() &&
        OwnInterfaces(type, compilation, options)
            .All(contract => new IsDisposal(contract).Holds());

    /// <summary>The interfaces of the class that it or a base class of the code declares, with those they bring.</summary>
    private static IEnumerable<INamedTypeSymbol> OwnInterfaces(
        INamedTypeSymbol type,
        Compilation compilation,
        AnalyzerOptions options
    ) =>
        new Lineage(type)
            .Where(ancestor => ancestor.ContainingAssembly.IsOfTheCode(compilation, options))
            .SelectMany(ancestor => ancestor.Interfaces)
            .SelectMany(contract => contract.AllInterfaces.Prepend(contract));

    private static bool CarriesOnlyValues(INamedTypeSymbol type, AnalyzerOptions options) =>
        type.IsRecord && !new AuthoredBehaviour(type, options)
            .Any();
}

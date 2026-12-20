using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>Reports a class that has the bare name of its interface or leaves out the noun of it.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterfaceNounRule() : RuleEnvelope(
    "STRICT4001",
    "A class carries a word of its own and the noun of its interface",
    "'{0}' implements {1}. Give its name the word '{2}', spelled like this, and a word for what is special about it.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        var place = type.AuthoredLocation(context.Options);
        if (type.TypeKind == TypeKind.Class)
            foreach (var contract in
                OutermostInterfaces(type)
                    .Where(contract =>
                        GivesNoun(contract)
                        && !IsNamedAfter(type, contract)
                        && !IsExcusedByPackage(type, contract, context)
                        && !new ListedNames(context.Options, place, "strictify.interfaces_without_noun")
                            .Contains(contract.Name)
                    ).GroupBy(Noun)
                    .Select(sharingNoun => sharingNoun.First())
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        place,
                        type.Name,
                        contract.Name,
                        Noun(contract)
                    )
                );
    }

    /// <summary>The interfaces of the class, less those that another one of them is built on.</summary>
    private static IEnumerable<INamedTypeSymbol> OutermostInterfaces(INamedTypeSymbol type) =>
        type.AllInterfaces
            .Where(contract =>
                // While its author still types, a class may name an interface that nobody declares.
                contract.TypeKind == TypeKind.Interface
                && !type.AllInterfaces.Any(other =>
                    other.AllInterfaces.Contains(contract, SymbolEqualityComparer.Default)
                )
            );

    /// <summary>Whether the interface hands its noun to its classes.</summary>
    private static bool GivesNoun(INamedTypeSymbol contract) =>
        !IsGeneral(contract)
        // A name in -able tells a trait, and the class is whatever has it.
        && !contract.Name.EndsWith("able", StringComparison.Ordinal)
        // These say what something does, so a name does better without them.
        && Noun(contract) is not ("" or "Handler" or "Producer" or "Factory" or "Manager" or "Service" or "Helper");

    /// <summary>Whether the interface is one of System or Xunit, where a class is whatever it holds.</summary>
    private static bool IsGeneral(INamedTypeSymbol contract) =>
        contract.ContainingNamespace
            .ToDisplayString()
            .Split('.')[0] is "System" or "Xunit";

    private static bool IsNamedAfter(INamedTypeSymbol type, INamedTypeSymbol contract) =>
        type.Name != contract.BareName() && HoldsNoun(type, contract);

    /// <summary>Whether the class has the interface from a base class of a package that leaves out the noun itself.</summary>
    private static bool IsExcusedByPackage(INamedTypeSymbol type, INamedTypeSymbol contract, SymbolAnalysisContext context) =>
        !new Lineage(type)
            .TakeWhile(ancestor => ancestor.ContainingAssembly.IsOfTheCode(context.Compilation, context.Options))
            .Any(ancestor => ancestor.Interfaces.Contains(contract, SymbolEqualityComparer.Default))
        && !HoldsNoun(
            new Lineage(type)
                .First(ancestor => !ancestor.ContainingAssembly.IsOfTheCode(context.Compilation, context.Options)),
            contract
        );

    private static bool HoldsNoun(INamedTypeSymbol type, INamedTypeSymbol contract) =>
        new NameWords(type.Name)
            .Contains(Noun(contract));

    /// <summary>The last word of the interface's name, empty where the name holds none.</summary>
    private static string Noun(INamedTypeSymbol contract) =>
        new NameWords(contract.BareName())
            .DefaultIfEmpty(string.Empty)
            .Last();
}

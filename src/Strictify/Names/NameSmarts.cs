using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

namespace Strictify.Names;

/// <summary>Facts about the name of a symbol.</summary>
public static class NameSmarts
{
    /// <summary>The name, an interface's without its leading I.</summary>
    public static string BareName(this ITypeSymbol symbol) =>
        symbol.TypeKind == TypeKind.Interface && Regex.IsMatch(symbol.Name, @"^I\p{Lu}")
            ? symbol.Name.Substring(1)
            : symbol.Name;

    /// <summary>Whether another declaration gives the name: a base class, an interface or the first half of a partial method.</summary>
    public static bool IsImposed(this ISymbol symbol) =>
        symbol switch
        {
            IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType: { IsRecord: true } record } } value =>
                IsImposedValue(record, value.Name),
            IParameterSymbol parameter => Originals(parameter.ContainingSymbol)
                .SelectMany(Parameters)
                .Any(original => original.Ordinal == parameter.Ordinal && original.Name == parameter.Name),
            _ => Originals(symbol)
                .Any()
        };

    /// <summary>Whether an interface or a base record gives the value of a record its name.</summary>
    private static bool IsImposedValue(INamedTypeSymbol record, string name) =>
        record.GetMembers(name)
            .Any(member =>
                Originals(member)
                    .Any()
            )
        || new Lineage(record)
            .Skip(1)
            .SelectMany(ancestor => ancestor.GetMembers(name))
            .Any();

    /// <summary>The members that the member overrides, implements or completes.</summary>
    private static IEnumerable<ISymbol> Originals(ISymbol member) =>
        ExplicitOriginals(member)
            .Concat(
                ImplicitOriginals(member)
            );

    private static IEnumerable<ISymbol> ExplicitOriginals(ISymbol member) =>
        member switch
        {
            IMethodSymbol method => method.ExplicitInterfaceImplementations
                .Concat(
                    new[] { method.OverriddenMethod, method.PartialDefinitionPart }
                        .OfType<ISymbol>()
                ),
            IPropertySymbol property => property.ExplicitInterfaceImplementations
                .Concat(
                    new[] { property.OverriddenProperty }
                        .OfType<ISymbol>()
                ),
            IEventSymbol happening => happening.ExplicitInterfaceImplementations
                .Concat(
                    new[] { happening.OverriddenEvent }
                        .OfType<ISymbol>()
                ),
            _ => Enumerable.Empty<ISymbol>()
        };

    /// <summary>The interface members that the member implements under their own name.</summary>
    private static IEnumerable<ISymbol> ImplicitOriginals(ISymbol member) =>
        member.ContainingType is { } type
            ? type.AllInterfaces
                .SelectMany(contract => contract.GetMembers(member.Name))
                .Where(declared =>
                    SymbolEqualityComparer.Default.Equals(
                        type.FindImplementationForInterfaceMember(declared),
                        member
                    )
                )
            : Enumerable.Empty<ISymbol>();

    /// <summary>The parameters of a method or an indexer.</summary>
    private static IEnumerable<IParameterSymbol> Parameters(ISymbol member) =>
        member switch
        {
            IMethodSymbol method => method.Parameters,
            IPropertySymbol property => property.Parameters,
            _ => Enumerable.Empty<IParameterSymbol>()
        };
}

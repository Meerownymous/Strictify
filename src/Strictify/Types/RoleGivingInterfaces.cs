using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Those of the given interfaces that give a class its role, the plumbing of .NET such as IDisposable left out.</summary>
public sealed class RoleGivingInterfaces(IEnumerable<INamedTypeSymbol> interfaces) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        interfaces.Where(contract => !IsOfDotNet(contract))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Whether the interface is plumbing of the language, which says nothing about a role.</summary>
    private bool IsOfDotNet(INamedTypeSymbol contract) =>
        FullName(contract) switch
        {
            "System.IDisposable" => true,
            "System.IAsyncDisposable" => true,
            "System.IEquatable`1" => true,
            "System.IComparable`1" => true,
            "System.Collections.IEnumerable" => interfaces.Any(BringsGenericEnumerable),
            _ => false
        };

    /// <summary>Whether the interface is the generic IEnumerable or is built on it, as IReadOnlyList is.</summary>
    private static bool BringsGenericEnumerable(INamedTypeSymbol contract) =>
        contract.AllInterfaces.Prepend(contract)
            .Any(brought => FullName(brought) == "System.Collections.Generic.IEnumerable`1");

    private static string FullName(INamedTypeSymbol contract) =>
        $"{contract.ContainingNamespace.ToDisplayString()}.{contract.MetadataName}";
}

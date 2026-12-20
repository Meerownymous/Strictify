using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>The interfaces that give a class its role, without the contracts of .NET.</summary>
public sealed class ChosenInterfaces(IEnumerable<INamedTypeSymbol> interfaces) : IEnumerable<INamedTypeSymbol>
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
            "System.Collections.IEnumerable" => interfaces.Any(other => FullName(other) == "System.Collections.Generic.IEnumerable`1"),
            _ => false
        };

    private static string FullName(INamedTypeSymbol contract) =>
        $"{contract.ContainingNamespace.ToDisplayString()}.{contract.MetadataName}";
}

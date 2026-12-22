using System.Collections;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>A class followed by each of its base classes, nearest first.</summary>
public sealed class Lineage(INamedTypeSymbol type) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator()
    {
        yield return type;
        if (type.BaseType is { } parent)
            foreach (var ancestor in new Lineage(parent))
                yield return ancestor;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

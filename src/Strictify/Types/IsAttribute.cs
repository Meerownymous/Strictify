using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the class is an attribute, which the language makes of one base class alone.</summary>
public sealed class IsAttribute(INamedTypeSymbol type) : IFact
{
    public bool Holds() =>
        new Lineage(type)
            .Any(ancestor => ancestor.ToDisplayString() == "System.Attribute");
}

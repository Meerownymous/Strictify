using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the class is an attribute.</summary>
public sealed class IsAttribute(INamedTypeSymbol type) : FactEnvelope(() =>
    // The language makes an attribute of one base class alone.
    new Lineage(type)
        .Any(ancestor => ancestor.ToDisplayString() == "System.Attribute")
);

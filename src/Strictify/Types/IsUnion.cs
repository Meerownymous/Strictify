using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the type is one of the two unions of the package OneOf, of any number of cases.</summary>
public sealed class IsUnion(INamedTypeSymbol type) : FactEnvelope(() =>
    type.Name is "OneOf" or "OneOfBase" && type.ContainingNamespace.ToDisplayString() == "OneOf"
);

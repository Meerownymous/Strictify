using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Facts about the unions of the package OneOf.</summary>
public static class UnionSmarts
{
    /// <summary>Whether the type is one of the two unions of the package OneOf, of any number of cases.</summary>
    public static bool IsUnion(this INamedTypeSymbol type) =>
        new IsUnion(type)
            .Holds();
}

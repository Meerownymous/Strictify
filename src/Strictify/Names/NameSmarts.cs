using Microsoft.CodeAnalysis;

namespace Strictify.Names;

/// <summary>Facts about the name of a symbol.</summary>
public static class NameSmarts
{
    /// <summary>The name, an interface's without its leading I.</summary>
    public static string BareName(this ITypeSymbol symbol) =>
        new BareName(symbol)
            .Value();

    /// <summary>Whether another declaration gives the name: a base class, an interface or the first half of a partial method.</summary>
    public static bool IsImposed(this ISymbol symbol) =>
        new IsImposed(symbol)
            .Holds();
}

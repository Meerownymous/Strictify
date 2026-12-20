using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Facts about a symbol that has its shape from the language.</summary>
public static class LanguageSmarts
{
    /// <summary>Whether the program starts in the method.</summary>
    public static bool IsEntryPoint(this ISymbol member) =>
        new IsEntryPoint(member)
            .Holds();

    /// <summary>Whether the program starts in the class.</summary>
    public static bool HoldsEntryPoint(this INamedTypeSymbol type) =>
        new HoldsEntryPoint(type)
            .Holds();

    /// <summary>Whether the class is an attribute, which the language makes of one base class alone.</summary>
    public static bool IsAttribute(this INamedTypeSymbol type) =>
        new IsAttribute(type)
            .Holds();
}

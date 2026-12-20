using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Facts about a symbol that has its shape from the language.</summary>
public static class LanguageSmarts
{
    /// <summary>Whether the program starts in the method.</summary>
    public static bool IsEntryPoint(this ISymbol member) =>
        member is IMethodSymbol { IsStatic: true, MethodKind: MethodKind.Ordinary } &&
        // The second name is the one that the compiler gives to top-level statements.
        member.Name is WellKnownMemberNames.EntryPointMethodName or WellKnownMemberNames.TopLevelStatementsEntryPointMethodName;

    /// <summary>Whether the program starts in the class.</summary>
    public static bool HoldsEntryPoint(this INamedTypeSymbol type) =>
        type.GetMembers()
            .Any(member => member.IsEntryPoint());

    /// <summary>Whether the class is an attribute, which the language makes of one base class alone.</summary>
    public static bool IsAttribute(this INamedTypeSymbol type) =>
        new Lineage(type)
            .Any(ancestor => ancestor.ToDisplayString() == "System.Attribute");
}

using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the program starts in the method.</summary>
public sealed class IsEntryPoint(ISymbol member) : IFact
{
    public bool Holds() =>
        member is IMethodSymbol { IsStatic: true, MethodKind: MethodKind.Ordinary } &&
        // The second name is the one that the compiler gives to top-level statements.
        member.Name is WellKnownMemberNames.EntryPointMethodName or WellKnownMemberNames.TopLevelStatementsEntryPointMethodName;
}

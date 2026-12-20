using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether the class declares a test.</summary>
public sealed class HoldsTests(INamedTypeSymbol type) : IFact
{
    public bool Holds() =>
        type.GetMembers()
            .Any(member => member.IsTest());
}

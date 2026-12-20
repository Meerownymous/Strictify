using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether xunit finds tests in the class: its own, inherited ones, or those of a class nested in it.</summary>
public sealed class IsTestClass(INamedTypeSymbol type) : IFact
{
    public bool Holds() =>
        new Lineage(type)
            .Any(ancestor => ancestor.HoldsTests())
        || type.GetTypeMembers()
            .Any(nested => nested.IsTestClass());
}

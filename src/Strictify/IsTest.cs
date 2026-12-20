using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether the symbol is a method that xunit runs as a test.</summary>
public sealed class IsTest(ISymbol member) : IFact
{
    public bool Holds() =>
        member.GetAttributes()
            .Select(attribute => attribute.AttributeClass)
            .OfType<INamedTypeSymbol>()
            .Any(attribute =>
                new Lineage(attribute)
                    .Any(ancestor => ancestor.ToDisplayString() == "Xunit.FactAttribute")
            );
}

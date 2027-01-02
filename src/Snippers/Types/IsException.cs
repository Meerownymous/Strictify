using System.Linq;
using Microsoft.CodeAnalysis;

namespace Snippers.Types;

/// <summary>Whether the class is an exception, or a generic parameter that only accepts exceptions.</summary>
public sealed class IsException(ITypeSymbol asked) : FactEnvelope(() =>
    asked switch
    {
        INamedTypeSymbol named => Inherits(named),
        ITypeParameterSymbol parameter =>
            parameter.ConstraintTypes
                .Any(constraint =>
                    new IsException(constraint)
                        .Holds()
                ),
        _ => false
    }
)
{
    private static bool Inherits(INamedTypeSymbol named) =>
        new Lineage(named)
            .Any(ancestor => ancestor.ToDisplayString() == "System.Exception");
}

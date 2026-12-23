using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether the class itself declares the interface, whatever its type arguments.</summary>
public sealed class ImplementsByItself(INamedTypeSymbol type, INamedTypeSymbol contract) : FactEnvelope(() =>
    type.Interfaces
        .Any(implemented => SymbolEqualityComparer.Default.Equals(implemented.OriginalDefinition, contract.OriginalDefinition))
);

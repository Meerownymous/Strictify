using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether the class is abstract, implements the interface by itself and is named for it.</summary>
public sealed class IsEnvelopeOf(INamedTypeSymbol type, INamedTypeSymbol contract) : FactEnvelope(() =>
    type.IsAbstract
    && $"I{type.Name}" == $"{contract.Name}Envelope"
    && new ImplementsByItself(type, contract).Holds()
);

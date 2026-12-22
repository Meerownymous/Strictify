using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the interface is IDisposable or IAsyncDisposable, which a using calls.</summary>
public sealed class IsDisposal(INamedTypeSymbol contract) : FactEnvelope(() =>
    contract.ToDisplayString() is "System.IDisposable" or "System.IAsyncDisposable"
);

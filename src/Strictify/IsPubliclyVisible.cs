using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Whether the symbol is public, and everything around it too.</summary>
public sealed class IsPubliclyVisible(ISymbol symbol) : FactEnvelope(() =>
    symbol.DeclaredAccessibility == Accessibility.Public &&
    (symbol.ContainingType is not { } surrounding || surrounding.IsPubliclyVisible())
);

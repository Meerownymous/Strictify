using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Types;

/// <summary>Whether the program starts in the class.</summary>
public sealed class HoldsEntryPoint(INamedTypeSymbol type) : FactEnvelope(() =>
    type.GetMembers()
        .Any(member => member.IsEntryPoint())
);

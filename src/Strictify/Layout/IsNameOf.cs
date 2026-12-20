using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>Whether the call gives a name as text.</summary>
public sealed class IsNameOf(InvocationExpressionSyntax call) : IFact
{
    public bool Holds() =>
        // The compiler settles the name.
        call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" };
}

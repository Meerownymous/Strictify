using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>Whether the expression gives a name as text.</summary>
public sealed class IsNameOf(InvocationExpressionSyntax call) : IFact
{
    public bool Holds() => call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" };
}

using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>Whether the expression is called by the one around it.</summary>
public sealed class IsCalled(ExpressionSyntax expression) : IFact
{
    public bool Holds() => expression.Parent is InvocationExpressionSyntax call && call.Expression == expression;
}

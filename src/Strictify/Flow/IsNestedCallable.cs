using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>Whether the node is a lambda, an anonymous method or a local function.</summary>
public sealed class IsNestedCallable(SyntaxNode node) : IFact
{
    public bool Holds() => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax;
}
